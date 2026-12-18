# Kamus Data — Modul Laboratorium

| Field | Value |
|---|---|
| Blueprint ID | `LAB-BP-001` |
| Revision | `17` — 2026-12-16: bagian 27 — koreksi ganti nilai `S6-1`: empat tabel baru, empat kolom pada dua tabel lama, dua index unik diganti (**`approved`** 2026-12-16). Sebelumnya `16` — 2026-12-10: bagian 26 — nilai kritis `S5`: sebelas tabel baru, delapan belas kolom pada empat tabel lama (`approved` 2026-12-10). Sebelumnya `15` — 2026-11-27: bagian 25 — penyerahan hasil `S17-1`: enam tabel baru (`AGG-LAB-04` + dua setelan), nol kolom pada tabel lama (`draft`). Sebelumnya `14` — 2026-11-25: bagian 24 — penjadwalan ulang `S20-1`: kolom `LabOrder.PlannedDate` (`date`, wajib), tabel baru `LabOrderReschedule`, dua index (`draft`). Sebelumnya `13` — 2026-10-20: bagian 23 — dua laporan `S16b`: nol tabel, nol kolom, satu index usulan `LabTransitionHistory (Action, OccurredAt)`; kolom kunci yang dibaca, `MstPatient` dan `ReasonNote` bertanda sensitif. Sebelumnya `12` — 2026-10-09: putaran 28 (`LAB-CONFLICT-019`) — nol tabel, nol kolom; penjelasan `LabExamination.Urgency`, `UrgencyMarkedAt`, dan `LabOrderedProcedure.Urgency` diperjelas (`02-backend-architecture.md` 29.2). Sebelumnya `11` — bagian 22, 2026-10-08: BR-140 Beranda — nol tabel, nol kolom; kolom `LabOrder`, `LabOrderedProcedure`, `LabExamination` yang dibaca dicatat. Sebelumnya `10` — bagian 21, 2026-10-07: BR-139 — nol tabel, nol kolom; `MstDoctor` dibaca empat kolom. Sebelumnya `9` — bagian 20, 2026-10-07: BR-138 — nol tabel, nol kolom. Sebelumnya `8` — bagian 19, 2026-09-25: `S16a` — nol tabel, nol kolom, satu index `LabSpecimen.DecidedAt`. Sebelumnya `7` — bagian 18, 2026-09-25: `S4d-1` — nol tabel, nol kolom. Sebelumnya `6` — bagian 17, 2026-09-25: `S4` — dua tabel baru, 14 kolom baru pada `LabExamination`. Sebelumnya `5` — bagian 16, 2026-09-24: nol tabel, nol kolom |
| Status | `draft` |
| Scope | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15`. **Revision 3 menambah amandemen Penerimaan Sampling/Specimen** — lihat bagian 12 |
| Backend SHA | Revision 1-2: `c87d9c0`. **Revision 3: `466a7127`**, diverifikasi tidak berubah pada `9067fa73` |

Seluruh tabel mewarisi `IdentityModel`, sehingga memiliki kolom audit `CreateDateTime`,
`CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`, `CancelDateTime`,
`CancelBy`, `IsCancel`, dan `IsDelete`. Kolom-kolom itu **tidak** diulang pada tabel di bawah.

Penghapusan bersifat **penandaan** melalui `IsDelete`, bukan penghapusan baris. Desain apa pun
tidak boleh mengandalkan baris benar-benar hilang dari tabel.

Kedalaman dokumentasi mengikuti status tabel: tabel `Baru` dan `Diperbarui` ditulis seluruh
kolomnya; tabel `Sudah ada` cukup kolom kuncinya ditambah rujukan ke berkas model.

---

## 1. `LabOrder` — `Diperbarui`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `EncounterId` | `Guid` | Ya | — | Index | FK ke `TrxPatientEncounter` | `Restrict` | Tidak | Kunjungan pasien tempat pesanan dibuat |
| `ProcedureId` | `Guid` | Ya | — | Index | FK ke `MstProcedure` | `Restrict` | Tidak | Pemeriksaan yang dipesan pertama; bukan lagi satu-satunya komponen |
| `OrderStatus` | `LabOrderStatus` | Ya | `Requested` | Index | — | — | Tidak | Enum disimpan `int` |
| `StatusBeforeHold` | `LabOrderStatus?` | Tidak | — | — | — | — | Tidak | Status sebelum ditahan, agar dapat dilanjutkan tanpa menebak |
| **`Discipline`** | `LabDiscipline` | Ya | — | Index | — | — | Tidak | **Baru.** Patologi Klinik, Patologi Anatomi, atau Mikrobiologi (`LAB-DEC-025`) |
| `RequestedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pesanan dibuat |
| `RequestedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Dokter pemesan |
| `CompletedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pesanan diselesaikan |
| **`ConfirmedByUserId`** | `Guid?` | Tidak | — | — | — | — | Tidak | **Baru `LAB-DEC-061`.** Konfirmator. Diturunkan server dari pengguna yang login, tidak pernah dari badan permintaan. Kosong selama pesanan belum dikonfirmasi |
| **`ConfirmedAt`** | `DateTime?` | Tidak | — | — | — | — | Tidak | **Baru `LAB-DEC-061`.** Waktu konfirmasi. Didenormalisasi dari jejak audit supaya daftar tidak perlu menggabung riwayat per baris |
| **`ExaminerDoctorId`** | `Guid?` | Tidak | — | Index | FK ke `MstDoctor` | `Restrict` | Tidak | **Baru `LAB-DEC-061`.** Dokter pemeriksa, dipilih saat konfirmasi. Nullable karena seluruh pesanan yang sudah ada tidak memilikinya — kolom wajib akan menggagalkan migrationnya |
| `Version` | `int` | Ya | `0` | — | — | — | Tidak | Token konkurensi |

---

## 2. `LabSpecimen` — `Diperbarui`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabSpecimen.cs`

Setelah `LAB-DEC-024`, tabel ini mewakili **wadah fisik**, bukan pemeriksaan.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LabOrderId` | `Guid` | Ya | — | Index | FK ke `LabOrder` | `Restrict` | Tidak | Pesanan induk |
| `SpecimenBarcode` | `string(64)` | Ya | dibangkitkan server | **Unique** | — | — | Tidak | Label wadah. Tidak memuat identitas pasien |
| `SpecimenSequence` | `int` | Ya | — | Index bersama `LabOrderId` | — | — | Tidak | Nomor urut wadah dalam satu pesanan |
| `SpecimenDescription` | `string(200)?` | Tidak | — | — | — | — | Tidak | Keterangan wadah, misalnya jenis tabung |
| `SpecimenStatus` | `LabSpecimenStatus` | Ya | `Planned` | Index | — | — | Tidak | Enum disimpan `int` |
| `StatusBeforeHold` | `LabSpecimenStatus?` | Tidak | — | — | — | — | Tidak | Status sebelum ditahan |
| `CollectedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pengambilan |
| `CollectedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Petugas pengambil |
| `ReceivedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu tiba di laboratorium |
| `ReceivedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Petugas penerima |
| `DecidedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu keputusan layak atau tolak |
| `DecidedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Petugas pemutus |
| `RejectionReasonId` | `Guid?` | Tidak | — | Index | FK ke `MstLabRejectionReason` | `Restrict` | Tidak | Alasan penolakan terkendali |
| `RejectionReasonCode` | `string(50)?` | Tidak | — | — | — | — | Tidak | Salinan kode alasan saat kejadian |
| `RejectionNote` | `string(1000)?` | Tidak | — | — | — | — | **Ya** | Catatan penolakan; dapat memuat keterangan kondisi pasien |
| `SupersededSpecimenId` | `Guid?` | Tidak | — | Index | FK ke `LabSpecimen` | `Restrict` | Tidak | Wadah yang digantikan saat ambil ulang |
| `RecollectionCause` | `LabRecollectionCause?` | Tidak | — | — | — | — | Tidak | Sebab ambil ulang; menentukan siapa menanggung biaya |
| `RecollectionReason` | `string(1000)?` | Tidak | — | — | — | — | **Ya** | Alasan ambil ulang |
| `RecollectionAuthorizedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Pemberi otorisasi ambil ulang |
| `RecollectionAuthorizedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu otorisasi |
| `Version` | `int` | Ya | `0` | — | — | — | Tidak | Token konkurensi |

**Kolom yang dihapus dari tabel ini** dan pindah ke `LabExamination`: `ProcedureId`,
`ProcedureCodeSnapshot`, `ProcedureNameSnapshot`, `TariffId`, `TariffCodeSnapshot`,
`UnitPriceSnapshot`.

---

## 3. `LabExamination` — `Baru`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabExamination.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama. Pada pemindahan data lama, **memakai kembali** identitas sampel lama agar tautan tagihan tidak putus |
| `LabOrderId` | `Guid` | Ya | — | Index | FK ke `LabOrder` | `Restrict` | Tidak | Pesanan induk |
| `SpecimenId` | `Guid` | Ya | — | Index | FK ke `LabSpecimen` | `Restrict` | Tidak | Wadah yang menopang pemeriksaan ini |
| `ProcedureId` | `Guid` | Ya | — | Index | FK ke `MstProcedure` | `Restrict` | Tidak | Jenis pemeriksaan. Wajib berpenanda `IsLaboratory` |
| `ProcedureCodeSnapshot` | `string(50)?` | Tidak | — | — | — | — | Tidak | Salinan kode saat kejadian |
| `ProcedureNameSnapshot` | `string(200)?` | Tidak | — | — | — | — | Tidak | Salinan nama saat kejadian |
| `TariffId` | `Guid?` | Tidak | — | Index | FK ke tarif Master Data | `Restrict` | Tidak | Tarif yang berlaku saat kejadian |
| `TariffCodeSnapshot` | `string(50)?` | Tidak | — | — | — | — | Tidak | Salinan kode tarif |
| `UnitPriceSnapshot` | `decimal(18,2)?` | Tidak | — | — | — | — | Tidak | Salinan harga. **Bukan** tagihan; Billing yang memutuskan |
| `ExaminationStatus` | `LabExaminationStatus` | Ya | `Ordered` | Index | — | — | Tidak | Enum disimpan `int` |
| `ChargeEligibleAt` | `DateTime?` | Tidak | — | Index | — | — | Tidak | Waktu pemeriksaan menjadi sah ditagihkan |
| **`Urgency`** | `LabExaminationUrgency` | Ya | `Routine` | Index | — | — | Tidak | **Dipindahkan dari `LabOrder`** oleh `LAB-DEC-026`. Biasa atau cito, **per pemeriksaan**. Saat lahir mewarisi `LabOrderedProcedure.Urgency` (wadah pertama, `LAB-DEC-226`) atau pemeriksaan yang digantikan (wadah pengganti, `LAB-DEC-227`) |
| **`UrgencyMarkedAt`** | `DateTime?` | Tidak | — | — | — | — | Tidak | Kapan ditandai lewat *Tandai Cito*. **Kosong** bila cito lahir dari permintaan (`LAB-DEC-226`); disalin ke wadah pengganti (`LAB-DEC-227`) |
| **`UrgencyMarkedByUserId`** | `Guid?` | Tidak | — | — | — | — | Tidak | Dokter yang menandai |
| **`IsDuplo`** | `bool` | Ya | `false` | — | — | — | Tidak | **Baru** (`LAB-DEC-026`). Pemeriksaan dikerjakan ganda |
| `Version` | `int` | Ya | `0` | — | — | — | Tidak | Token konkurensi |

**Unik:** kombinasi `SpecimenId` + `ProcedureId` tidak boleh berulang. Satu wadah tidak boleh
menopang jenis pemeriksaan yang sama dua kali.

---

## 4. `LabTransitionHistory` — `Diperbarui`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabTransitionHistory.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LabOrderId` | `Guid` | Ya | — | Index bersama `OccurredAt` | FK ke `LabOrder` | `Restrict` | Tidak | Pesanan yang bersangkutan |
| `LabSpecimenId` | `Guid?` | Tidak | — | Index | FK ke `LabSpecimen` | `Restrict` | Tidak | Terisi bila yang berpindah adalah wadah |
| **`LabExaminationId`** | `Guid?` | Tidak | — | Index | FK ke `LabExamination` | `Restrict` | Tidak | **Baru.** Terisi bila yang berpindah adalah pemeriksaan |
| `EncounterId` | `Guid` | Ya | — | Index | FK ke `TrxPatientEncounter` | `Restrict` | Tidak | Kunjungan pasien |
| `Scope` | `LabTransitionScope` | Ya | — | — | — | — | Tidak | Objek yang berpindah. Nilai baru: `LabExamination` |
| `Action` | `string(100)` | Ya | — | — | — | — | Tidak | Nama tindakan, misalnya `Specimen.Accept` |
| `FromStatus` | `string(50)?` | Tidak | — | — | — | — | Tidak | Status asal |
| `ToStatus` | `string(50)` | Ya | — | — | — | — | Tidak | Status tujuan |
| `ReasonCode` | `string(50)?` | Tidak | — | — | — | — | Tidak | Kode alasan terkendali |
| `ReasonNote` | `string(1000)?` | Tidak | — | — | — | — | **Ya** | Catatan bebas; dapat memuat keterangan kondisi pasien |
| `ActorUserId` | `Guid` | Ya | — | — | — | — | Tidak | Pelaku tindakan |
| `OccurredAt` | `DateTime` | Ya | — | Index bersama `LabOrderId` | — | — | Tidak | Waktu kejadian |
| `CorrelationId` | `Guid?` | Tidak | — | — | — | — | Tidak | Penghubung satu rangkaian tindakan |

---

## 5. `LabValueBound` — `Baru`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabValueBound.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `ProcedureId` | `Guid` | Ya | — | Unique bersama `GenderScope` dan `AgeCategoryId` | FK ke `MstProcedure` | `Restrict` | Tidak | Jenis pemeriksaan |
| `ResultForm` | `LabResultForm` | Ya | `Numeric` | — | — | — | Tidak | Angka atau pilihan terbatas |
| `Unit` | `string(20)?` | Tidak | — | — | — | — | Tidak | Satuan hasil. **Wajib** bila bentuk angka |
| `NormalLow` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Batas normal bawah |
| `NormalHigh` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Batas normal atas |
| `CriticalLow` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Batas kritis bawah. Perubahannya memerlukan persetujuan klinis |
| `CriticalHigh` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Batas kritis atas. Perubahannya memerlukan persetujuan klinis |
| `GenderScope` | `LabGenderScope` | Ya | `All` | Unique bersama | — | — | Tidak | Semua, pria, atau wanita |
| `AgeCategoryId` | `Guid?` | Tidak | — | Unique bersama | FK ke `MstAgeCategory` | `Restrict` | Tidak | Kosong berarti berlaku untuk semua umur |
| `CitoTurnaroundMinutes` | `int?` | Tidak | — | — | — | — | Tidak | Batas waktu penyelesaian cito, dihitung dari wadah dinyatakan layak |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Penanda aktif |
| `SortOrder` | `int` | Ya | `0` | — | — | — | Tidak | Urutan tampil |

---

## 6. `LabValueOption` — `Baru`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabValueOption.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `ValueBoundId` | `Guid` | Ya | — | Unique bersama `OptionCode` | FK ke `LabValueBound` | `Cascade` | Tidak | Batas nilai induk |
| `OptionCode` | `string(20)` | Ya | — | Unique bersama | — | — | Tidak | Kode pilihan, misalnya `P3` |
| `OptionName` | `string(100)` | Ya | — | — | — | — | Tidak | Nama pilihan, misalnya `+3` |
| `IsOutOfReference` | `bool` | Ya | `false` | — | — | — | Tidak | Pilihan ini di luar nilai rujukan |
| `IsCritical` | `bool` | Ya | `false` | — | — | — | Tidak | Pilihan ini kritis. Perubahannya memerlukan persetujuan klinis |
| `SortOrder` | `int` | Ya | `0` | — | — | — | Tidak | Urutan tampil |

`Cascade` dipakai di sini — dan **hanya** di sini — karena pilihan tidak punya makna tanpa
batas nilai induknya, dan keduanya bukan data klinis transaksional.

---

## 7. `LabValueBoundChangeRequest` — `Baru`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabValueBoundChangeRequest.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `ValueBoundId` | `Guid` | Ya | — | Index | FK ke `LabValueBound` | `Restrict` | Tidak | Batas nilai yang diusulkan berubah |
| `RequestStatus` | `LabBoundChangeStatus` | Ya | `Submitted` | Index | — | — | Tidak | Diajukan, berlaku, ditolak, atau ditarik |
| `ProposedCriticalLow` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Usulan batas kritis bawah |
| `ProposedCriticalHigh` | `decimal(18,4)?` | Tidak | — | — | — | — | Tidak | Usulan batas kritis atas |
| `ProposedCriticalOptionCodes` | `string(500)?` | Tidak | — | — | — | — | Tidak | Usulan daftar pilihan kritis, dipisah koma |
| `RequestReason` | `string(1000)` | Ya | — | — | — | — | Tidak | Alasan pengajuan |
| `RequestedByUserId` | `Guid` | Ya | — | — | — | — | Tidak | Pengaju |
| `RequestedAt` | `DateTime` | Ya | — | — | — | — | Tidak | Waktu pengajuan |
| `DecidedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Pemutus dari pihak klinis |
| `DecidedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu keputusan |
| `DecisionNote` | `string(1000)?` | Tidak | — | — | — | — | Tidak | Catatan keputusan |

---

## 8. `LabValueBoundHistory` — `Baru`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/LabValueBoundHistory.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `ValueBoundId` | `Guid` | Ya | — | Index bersama `OccurredAt` | FK ke `LabValueBound` | `Restrict` | Tidak | Batas nilai yang berubah |
| `ChangedField` | `string(100)` | Ya | — | — | — | — | Tidak | Nama kolom yang berubah |
| `OldValue` | `string(200)?` | Tidak | — | — | — | — | Tidak | Nilai lama |
| `NewValue` | `string(200)?` | Tidak | — | — | — | — | Tidak | Nilai baru |
| `ActorUserId` | `Guid` | Ya | — | — | — | — | Tidak | Pelaku perubahan |
| `ApprovedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Penyetuju, terisi bila yang berubah batas kritis |
| `ChangeReason` | `string(1000)?` | Tidak | — | — | — | — | Tidak | Alasan perubahan |
| `OccurredAt` | `DateTime` | Ya | — | Index bersama | — | — | Tidak | Waktu perubahan |

---

## 9. `MstLabRejectionReason` — `Sudah ada`

Berkas model: `Areas/HealthServices/LaboratoryManagement/Models/MstLabRejectionReason.cs`

Hanya kolom kunci yang ditulis. Sumber lengkapnya adalah berkas model di atas.

| Kolom | Tipe | Wajib | Index | Sensitif | Keterangan |
|---|---|:---:|---|:---:|---|
| `Id` | `Guid` | Ya | PK | Tidak | Kunci utama |
| `ReasonCode` | `string(50)` | Ya | **Unique** dengan filter `IsDelete = false` | Tidak | Kode alasan |
| `IsInternalHospitalError` | `bool` | Ya | — | Tidak | Menentukan siapa menanggung biaya ambil ulang. **Terkunci** bagi pengelola Laboratorium |
| `RequiresNote` | `bool` | Ya | — | Tidak | Mewajibkan catatan saat dipakai. **Terkunci** bagi pengelola Laboratorium |
| `IsActive` | `bool` | Ya | — | Tidak | Penanda aktif |

---

## 9b. Tabel Milik Modul Lain yang Berubah

Keempat tabel di bawah **bukan milik Laboratorium**. Perubahannya dikerjakan modul pemiliknya,
disetujui `andryzainhome` dan `sukmagp` pada 2026-09-01 lewat `LAB-REQ-001`.

Yang didokumentasikan di sini **hanya kolom yang dipakai Laboratorium**. Bentuk lengkapnya
tetap kewenangan modul pemiliknya, dan boleh lebih kaya daripada ini.

### 9b.1 `MstProcedure` — `Diperbarui` oleh Master Data

Berkas model: `Areas/HealthServices/MasterData/Models/MstProcedure.cs`

| Kolom | Tipe | Wajib | Index | Sensitif | Keterangan |
|---|---|:---:|---|:---:|---|
| `Id` | `Guid` | Ya | PK | Tidak | Kunci utama |
| `ProcedureCode` | `string` | Ya | **Unique** | Tidak | Kode tindakan |
| `IsLaboratory` | `bool` | Ya | — | Tidak | Penyaring pertama katalog laboratorium |
| **`LabDiscipline`** | `LabDiscipline?` | Tidak | Index | Tidak | **Baru.** Patologi Klinik, Patologi Anatomi, atau Mikrobiologi. Hanya bermakna bila `IsLaboratory` bernilai benar |
| `IsCoveredByInsuranceDefault` | `bool` | Ya | — | Tidak | Penanda bawaan tercakup penjamin |

**Satu-satunya kolom yang ditambahkan Laboratorium.** Satuan hasil, batas nilai, dan jenis wadah
**tetap dilarang** masuk ke sini — seluruhnya berada di tabel milik Laboratorium (`LAB-DEC-036`).

### 9b.2 `MstReferralInstitution` — `Baru`, milik Master Data

Berkas model: `Areas/HealthServices/MasterData/Models/MstReferralInstitution.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | Tidak | Kunci utama |
| `InstitutionCode` | `string(50)` | Ya | — | **Unique** | Tidak | Kode instansi perujuk |
| `InstitutionName` | `string(200)` | Ya | — | Index | Tidak | Nama klinik atau rumah sakit perujuk |
| `Address` | `string(500)?` | Tidak | — | — | Tidak | Alamat instansi |
| `PhoneNumber` | `string(50)?` | Tidak | — | — | Tidak | Telepon instansi |
| `IsActive` | `bool` | Ya | `true` | — | Tidak | Penanda aktif |

### 9b.3 `MstReferralDoctor` — `Baru`, milik Master Data

Berkas model: `Areas/HealthServices/MasterData/Models/MstReferralDoctor.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Sensitif | Keterangan |
|---|---|:---:|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | Tidak | Kunci utama |
| `ReferralInstitutionId` | `Guid` | Ya | — | Index | FK ke `MstReferralInstitution` | Tidak | Instansi tempat dokter berpraktik |
| `DoctorName` | `string(200)` | Ya | — | Index | — | Tidak | Nama dokter perujuk |
| `IsActive` | `bool` | Ya | `true` | — | — | Tidak | Penanda aktif |

**Kenapa dokter perujuk tidak memakai data induk dokter yang sudah ada.** Dokter pada
`master-data` adalah dokter **rumah sakit ini**. Dokter perujuk adalah dokter **di luar** rumah
sakit — ia tidak punya jadwal praktik, tidak menerima jasa medis, dan tidak dapat menjadi DPJP.
Menyatukan keduanya akan membuat daftar dokter internal tercemar nama dari luar.

### 9b.4 `TrxPatientEncounter` — `Diperbarui` oleh Registration Management

Berkas model: `Areas/HealthServices/RegistrationManagement/Models/TrxPatientEncounter.cs`

| Kolom | Tipe | Wajib | Index | Relasi | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `Guid` | Ya | PK | — | Tidak | Kunci utama |
| `IsWalkIn` | `bool` | Ya | — | — | Tidak | **Sudah ada.** Penanda pasien datang langsung |
| `RegistrationSource` | `EncounterRegistrationSource` | Ya | — | — | Tidak | **Sudah ada.** Bernilai `WalkIn` untuk pendaftaran dari laboratorium |
| `IsReferral` | `bool` | Ya | — | — | Tidak | **Sudah ada.** Penanda pasien rujukan |
| `ReferralNumber` | `string?` | Tidak | — | — | Tidak | **Sudah ada.** Nomor surat rujukan |
| **`ReferralInstitutionId`** | `Guid?` | Tidak | Index | FK ke `MstReferralInstitution` | Tidak | **Baru.** Instansi perujuk |
| **`ReferralDoctorId`** | `Guid?` | Tidak | Index | FK ke `MstReferralDoctor` | Tidak | **Baru.** Dokter perujuk |

**Yang wajib dipegang implementer Laboratorium.** Keempat tabel di atas **tidak boleh ditulis**
dari kode Laboratorium. Kolom perujuk diisi Registrasi lewat permintaan `INT-05`; Laboratorium
hanya mengirim penunjuknya dan membacanya kembali.

### 9b.5 Bentuk DDL — dokumentasi, bukan skrip

> Peringatan yang sama berlaku: ini **dokumentasi bentuk**, bukan skrip untuk dijalankan.
> Migration-nya dibuat modul pemiliknya, bukan Laboratorium.

```sql
-- Dikerjakan Master Data. Bukan skrip untuk dijalankan.
ALTER TABLE public."MstProcedure" ADD COLUMN "LabDiscipline" integer;  -- enum, boleh kosong
CREATE INDEX "IX_MstProcedure_LabDiscipline" ON public."MstProcedure" ("LabDiscipline");

CREATE TABLE public."MstReferralInstitution" (
    "Id"                uuid          NOT NULL,
    "InstitutionCode"   varchar(50)   NOT NULL,
    "InstitutionName"   varchar(200)  NOT NULL,
    "Address"           varchar(500),
    "PhoneNumber"       varchar(50),
    "IsActive"          boolean       NOT NULL DEFAULT true,
    -- kolom audit IdentityModel tidak ditulis ulang di sini
    CONSTRAINT "PK_MstReferralInstitution" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_MstReferralInstitution_InstitutionCode"
    ON public."MstReferralInstitution" ("InstitutionCode") WHERE "IsDelete" = false;

CREATE TABLE public."MstReferralDoctor" (
    "Id"                      uuid          NOT NULL,
    "ReferralInstitutionId"   uuid          NOT NULL,
    "DoctorName"              varchar(200)  NOT NULL,
    "IsActive"                boolean       NOT NULL DEFAULT true,
    -- kolom audit IdentityModel tidak ditulis ulang di sini
    CONSTRAINT "PK_MstReferralDoctor" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MstReferralDoctor_MstReferralInstitution_ReferralInstitutionId"
        FOREIGN KEY ("ReferralInstitutionId")
        REFERENCES public."MstReferralInstitution" ("Id") ON DELETE RESTRICT
);

-- Dikerjakan Registration Management. Bukan skrip untuk dijalankan.
ALTER TABLE public."TrxPatientEncounter" ADD COLUMN "ReferralInstitutionId" uuid;
ALTER TABLE public."TrxPatientEncounter" ADD COLUMN "ReferralDoctorId" uuid;
```

---

## 10. Kolom Sensitif

Kolom bertanda **Ya** pada tabel di atas:

| Tabel | Kolom |
|---|---|
| `LabSpecimen` | `RejectionNote`, `RecollectionReason` |
| `LabTransitionHistory` | `ReasonNote` |

Aturan yang berlaku bagi ketiganya:

- **Tidak boleh** masuk ke custom logger;
- **Tidak boleh** dipakai sebagai contoh berisi data asli di dokumentasi;
- perlu ditinjau kebutuhan penyamarannya pada DTO response yang dilihat pengguna non-klinis.

---

## 11. Bentuk DDL

> **Peringatan.** Basis data project ini dibentuk EF Core Migrations, bukan skrip SQL manual.
> DDL di bawah adalah **dokumentasi bentuk tabel**, bukan skrip yang dijalankan. Menjalankannya
> akan berbenturan dengan migration. Kolom audit `IdentityModel` tidak ditulis ulang di sini.

### 11.1 `LabExamination` — Baru

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."LabExamination" (
    "Id"                      uuid           NOT NULL,
    "LabOrderId"              uuid           NOT NULL,
    "SpecimenId"              uuid           NOT NULL,
    "ProcedureId"             uuid           NOT NULL,
    "ProcedureCodeSnapshot"   varchar(50),
    "ProcedureNameSnapshot"   varchar(200),
    "TariffId"                uuid,
    "TariffCodeSnapshot"      varchar(50),
    "UnitPriceSnapshot"       numeric(18,2),
    "ExaminationStatus"       integer        NOT NULL,  -- enum, HasConversion<int>
    "ChargeEligibleAt"        timestamp,
    "Urgency"                 integer        NOT NULL,  -- enum, LAB-DEC-026
    "UrgencyMarkedAt"         timestamp,
    "UrgencyMarkedByUserId"   uuid,
    "IsDuplo"                 boolean        NOT NULL DEFAULT false,
    "Version"                 integer        NOT NULL,
    -- kolom audit IdentityModel tidak ditulis ulang di sini

    CONSTRAINT "PK_LabExamination" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabExamination_LabOrder_LabOrderId"
        FOREIGN KEY ("LabOrderId") REFERENCES public."LabOrder" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LabExamination_LabSpecimen_SpecimenId"
        FOREIGN KEY ("SpecimenId") REFERENCES public."LabSpecimen" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LabExamination_MstProcedure_ProcedureId"
        FOREIGN KEY ("ProcedureId") REFERENCES public."MstProcedure" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_LabExamination_LabOrderId" ON public."LabExamination" ("LabOrderId");
CREATE INDEX "IX_LabExamination_ExaminationStatus" ON public."LabExamination" ("ExaminationStatus");
CREATE INDEX "IX_LabExamination_ChargeEligibleAt" ON public."LabExamination" ("ChargeEligibleAt");
CREATE INDEX "IX_LabExamination_Urgency" ON public."LabExamination" ("Urgency");
CREATE UNIQUE INDEX "IX_LabExamination_SpecimenId_ProcedureId"
    ON public."LabExamination" ("SpecimenId", "ProcedureId")
    WHERE "IsDelete" = false;
```

### 11.2 `LabValueBound` — Baru

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."LabValueBound" (
    "Id"                      uuid           NOT NULL,
    "ProcedureId"             uuid           NOT NULL,
    "ResultForm"              integer        NOT NULL,  -- enum, HasConversion<int>
    "Unit"                    varchar(20),
    "NormalLow"               numeric(18,4),
    "NormalHigh"              numeric(18,4),
    "CriticalLow"             numeric(18,4),
    "CriticalHigh"            numeric(18,4),
    "GenderScope"             integer        NOT NULL,  -- enum, HasConversion<int>
    "AgeCategoryId"           uuid,
    "CitoTurnaroundMinutes"   integer,
    "IsActive"                boolean        NOT NULL DEFAULT true,
    "SortOrder"               integer        NOT NULL DEFAULT 0,
    -- kolom audit IdentityModel tidak ditulis ulang di sini

    CONSTRAINT "PK_LabValueBound" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabValueBound_MstProcedure_ProcedureId"
        FOREIGN KEY ("ProcedureId") REFERENCES public."MstProcedure" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LabValueBound_MstAgeCategory_AgeCategoryId"
        FOREIGN KEY ("AgeCategoryId") REFERENCES public."MstAgeCategory" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_LabValueBound_Procedure_Gender_AgeCategory"
    ON public."LabValueBound" ("ProcedureId", "GenderScope", "AgeCategoryId")
    WHERE "IsDelete" = false;
```

### 11.3 `LabValueOption` — Baru

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."LabValueOption" (
    "Id"                 uuid          NOT NULL,
    "ValueBoundId"       uuid          NOT NULL,
    "OptionCode"         varchar(20)   NOT NULL,
    "OptionName"         varchar(100)  NOT NULL,
    "IsOutOfReference"   boolean       NOT NULL DEFAULT false,
    "IsCritical"         boolean       NOT NULL DEFAULT false,
    "SortOrder"          integer       NOT NULL DEFAULT 0,
    -- kolom audit IdentityModel tidak ditulis ulang di sini

    CONSTRAINT "PK_LabValueOption" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabValueOption_LabValueBound_ValueBoundId"
        FOREIGN KEY ("ValueBoundId") REFERENCES public."LabValueBound" ("Id") ON DELETE CASCADE
);

CREATE UNIQUE INDEX "IX_LabValueOption_ValueBoundId_OptionCode"
    ON public."LabValueOption" ("ValueBoundId", "OptionCode")
    WHERE "IsDelete" = false;
```

### 11.4 `LabValueBoundChangeRequest` — Baru

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."LabValueBoundChangeRequest" (
    "Id"                            uuid           NOT NULL,
    "ValueBoundId"                  uuid           NOT NULL,
    "RequestStatus"                 integer        NOT NULL,  -- enum, HasConversion<int>
    "ProposedCriticalLow"           numeric(18,4),
    "ProposedCriticalHigh"          numeric(18,4),
    "ProposedCriticalOptionCodes"   varchar(500),
    "RequestReason"                 varchar(1000)  NOT NULL,
    "RequestedByUserId"             uuid           NOT NULL,
    "RequestedAt"                   timestamp      NOT NULL,
    "DecidedByUserId"               uuid,
    "DecidedAt"                     timestamp,
    "DecisionNote"                  varchar(1000),
    -- kolom audit IdentityModel tidak ditulis ulang di sini

    CONSTRAINT "PK_LabValueBoundChangeRequest" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabValueBoundChangeRequest_LabValueBound_ValueBoundId"
        FOREIGN KEY ("ValueBoundId") REFERENCES public."LabValueBound" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_LabValueBoundChangeRequest_ValueBoundId" ON public."LabValueBoundChangeRequest" ("ValueBoundId");
CREATE INDEX "IX_LabValueBoundChangeRequest_RequestStatus" ON public."LabValueBoundChangeRequest" ("RequestStatus");
```

### 11.5 `LabValueBoundHistory` — Baru

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."LabValueBoundHistory" (
    "Id"                  uuid           NOT NULL,
    "ValueBoundId"        uuid           NOT NULL,
    "ChangedField"        varchar(100)   NOT NULL,
    "OldValue"            varchar(200),
    "NewValue"            varchar(200),
    "ActorUserId"         uuid           NOT NULL,
    "ApprovedByUserId"    uuid,
    "ChangeReason"        varchar(1000),
    "OccurredAt"          timestamp      NOT NULL,
    -- kolom audit IdentityModel tidak ditulis ulang di sini

    CONSTRAINT "PK_LabValueBoundHistory" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabValueBoundHistory_LabValueBound_ValueBoundId"
        FOREIGN KEY ("ValueBoundId") REFERENCES public."LabValueBound" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_LabValueBoundHistory_ValueBoundId_OccurredAt"
    ON public."LabValueBoundHistory" ("ValueBoundId", "OccurredAt");
```

### 11.6 `LabOrder` — Diperbarui

```sql
-- Hanya kolom yang ditambahkan. Bukan skrip untuk dijalankan.
-- LAB-DEC-026: kolom kesegeraan TIDAK lagi di sini, melainkan di LabExamination.
ALTER TABLE public."LabOrder" ADD COLUMN "Discipline" integer NOT NULL DEFAULT 1;  -- enum

CREATE INDEX "IX_LabOrder_Discipline" ON public."LabOrder" ("Discipline");
```

### 11.7 `LabSpecimen` — Diperbarui

```sql
-- Perubahan struktur. Bukan skrip untuk dijalankan.
-- Kolom di bawah dihapus SETELAH datanya dipindahkan ke LabExamination.
ALTER TABLE public."LabSpecimen" DROP COLUMN "ProcedureId";
ALTER TABLE public."LabSpecimen" DROP COLUMN "ProcedureCodeSnapshot";
ALTER TABLE public."LabSpecimen" DROP COLUMN "ProcedureNameSnapshot";
ALTER TABLE public."LabSpecimen" DROP COLUMN "TariffId";
ALTER TABLE public."LabSpecimen" DROP COLUMN "TariffCodeSnapshot";
ALTER TABLE public."LabSpecimen" DROP COLUMN "UnitPriceSnapshot";
```

### 11.8 `LabTransitionHistory` — Diperbarui

```sql
-- Hanya kolom yang ditambahkan. Bukan skrip untuk dijalankan.
ALTER TABLE public."LabTransitionHistory" ADD COLUMN "LabExaminationId" uuid;

ALTER TABLE public."LabTransitionHistory"
    ADD CONSTRAINT "FK_LabTransitionHistory_LabExamination_LabExaminationId"
    FOREIGN KEY ("LabExaminationId") REFERENCES public."LabExamination" ("Id") ON DELETE RESTRICT;

CREATE INDEX "IX_LabTransitionHistory_LabExaminationId"
    ON public."LabTransitionHistory" ("LabExaminationId");
```

### 11.9 Tabel `Sudah ada` yang tidak berubah

| Tabel | Berkas configuration |
|---|---|
| `MstLabRejectionReason` | `Areas/HealthServices/LaboratoryManagement/Configurations/LaboratoryManagementConfigurations.cs` — utang teknis lokasi, lihat `02-backend-architecture.md` bagian 5 |

---

## 12. Amandemen 2026-09-14 — Penerimaan Sampling/Specimen

Menurunkan `LAB-DEC-040`, `LAB-DEC-041`, dan `LAB-DEC-042` dari decision log revision 26.
Diaudit pada backend `466a7127`, diverifikasi tidak berubah pada `9067fa73`.

Sepuluh kolom warisan `IdentityModel` tidak diulang di sini; lihat kepala dokumen.

### 12.1 `LabSpecimenType` — `Baru`, milik Laboratorium

Prefix `Lab`, bukan `Mst`. Dasarnya baris riwayat `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`
tertanggal 2026-09-02: data induk milik Laboratorium memakai prefix `Lab`, sebagaimana
`LabValueBound` dan `LabValueOption`.

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `SpecimenTypeCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | Kode yang dipakai seeder dan integrasi |
| `SpecimenTypeName` | `varchar(128)` | tidak | — | — | tidak | Nama yang dilihat petugas |
| `IsOtherBucket` | `boolean` | tidak | `false` | Unique parsial bila `true` dan `IsActive` | tidak | Penanda baris `Lainnya`; hanya satu boleh aktif |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan tampil |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Dinonaktifkan, tidak dihapus |
| `Description` | `varchar(256)` | ya | `null` | — | tidak | Keterangan bagi petugas |

**Perilaku hapus.** `DeleteBehavior.Restrict` dari `LabSpecimen`. Jenis yang sudah menempel
pada wadah tidak dapat dihapus — riwayat penerimaan lama harus tetap terbaca.

### 12.2 `LabSpecimen` — `Diperbarui`

**Lima kolom ditambahkan. Tidak satu pun kolom lama diubah, dinamai ulang, atau dihapus.**

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `SpecimenTypeId` | `uuid` | ya | `null` | Index; FK ke `LabSpecimenType` | tidak | Wajib pada API untuk wadah baru; nullable agar baris lama tidak menghalangi migration |
| `SpecimenTypeOtherNote` | `varchar(128)` | ya | `null` | — | tidak | Wajib bila jenisnya ber-`IsOtherBucket` |
| `VolumeAmount` | `numeric(12,3)` | ya | `null` | — | tidak | Tanpa batas minimum maupun maksimum (`RULE-021`) |
| `VolumeUnitId` | `uuid` | ya | `null` | Index; FK ke `MstMeasurement` | tidak | Wajib bila `VolumeAmount` terisi |
| `PhysicallyReceivedAt` | `timestamp` | ya | `null` | Index | tidak | Kapan wadah sampai di meja penerimaan, diisi petugas |

**Kolom lama yang maknanya dipertegas, tanpa perubahan tipe maupun nullability:**

| Kolom | Makna yang berlaku sejak amandemen ini |
|---|---|
| `ReceivedAt` | **Kapan datanya masuk ke sistem.** Diisi server, tidak dapat diubah endpoint mana pun (`AC-65`) |
| `SpecimenDescription` | **Keterangan operasional bebas** — misalnya "lengan kiri, tabung kedua". Berhenti menjadi tempat menyimpan jenis specimen (`AC-61`) |

**Perilaku hapus kedua FK baru.** `DeleteBehavior.Restrict`.

### 12.3 Tabel milik modul lain yang dipakai — `MstMeasurement`

| Field | Isi |
|---|---|
| **Status** | `Sudah ada` — **tidak berubah** |
| **Pemilik** | `master-data` |
| **Berkas model** | `Areas/HealthServices/MasterData/Models/MstMeasurement.cs` |

Kolom kunci yang dipakai modul ini:

| Kolom | Kenapa dipakai |
|---|---|
| `Id` | Ditunjuk `LabSpecimen.VolumeUnitId` |
| `MeasurementSymbol` | Ditampilkan di samping angka volume |
| `IsForLaboratory` | **Penyaring daftar satuan** yang boleh dipilih petugas lab |
| `IsDecimalAllowed`, `DecimalPrecision` | Menentukan apakah volume boleh berkoma |
| `IsActive` | Satuan nonaktif tidak muncul sebagai pilihan |

**Tidak ada kolom yang ditambahkan ke `MstMeasurement`.** Yang dibutuhkan hanya **lima baris
data** ber-`IsForLaboratory = true`, dan pengisiannya adalah pekerjaan Master Data — lihat
`02-backend-architecture.md` bagian 11.10 beserta alasannya pada `LAB-DEBT-001`.

### 12.4 Bentuk DDL — dokumentasi, bukan skrip

```sql
CREATE TABLE public."LabSpecimenType" (
    "Id"                uuid         NOT NULL,
    "SpecimenTypeCode"  varchar(32)  NOT NULL,
    "SpecimenTypeName"  varchar(128) NOT NULL,
    "IsOtherBucket"     boolean      NOT NULL DEFAULT false,
    "SortOrder"         integer      NOT NULL DEFAULT 0,
    "IsActive"          boolean      NOT NULL DEFAULT true,
    "Description"       varchar(256) NULL,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabSpecimenType" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_LabSpecimenType_SpecimenTypeCode"
    ON public."LabSpecimenType" ("SpecimenTypeCode")
    WHERE "IsDelete" = false;

-- Menegakkan "hanya satu jenis Lainnya yang aktif" di tingkat basis data,
-- bukan hanya di service. Dasar: VAL-62.
CREATE UNIQUE INDEX "IX_LabSpecimenType_SingleOtherBucket"
    ON public."LabSpecimenType" (("IsOtherBucket"))
    WHERE "IsOtherBucket" = true AND "IsActive" = true AND "IsDelete" = false;

CREATE INDEX "IX_LabSpecimenType_IsActive_SortOrder"
    ON public."LabSpecimenType" ("IsActive", "SortOrder");

ALTER TABLE public."LabSpecimen"
    ADD COLUMN "SpecimenTypeId"        uuid          NULL,
    ADD COLUMN "SpecimenTypeOtherNote" varchar(128)  NULL,
    ADD COLUMN "VolumeAmount"          numeric(12,3) NULL,
    ADD COLUMN "VolumeUnitId"          uuid          NULL,
    ADD COLUMN "PhysicallyReceivedAt"  timestamp     NULL;

ALTER TABLE public."LabSpecimen"
    ADD CONSTRAINT "FK_LabSpecimen_LabSpecimenType_SpecimenTypeId"
    FOREIGN KEY ("SpecimenTypeId") REFERENCES public."LabSpecimenType" ("Id") ON DELETE RESTRICT;

ALTER TABLE public."LabSpecimen"
    ADD CONSTRAINT "FK_LabSpecimen_MstMeasurement_VolumeUnitId"
    FOREIGN KEY ("VolumeUnitId") REFERENCES public."MstMeasurement" ("Id") ON DELETE RESTRICT;

CREATE INDEX "IX_LabSpecimen_SpecimenTypeId"       ON public."LabSpecimen" ("SpecimenTypeId");
CREATE INDEX "IX_LabSpecimen_VolumeUnitId"         ON public."LabSpecimen" ("VolumeUnitId");
CREATE INDEX "IX_LabSpecimen_PhysicallyReceivedAt" ON public."LabSpecimen" ("PhysicallyReceivedAt");
```

**Seluruh kolom baru nullable**, sehingga `ALTER TABLE` di atas tidak menulis ulang satu baris
pun dan tidak mengunci tabel yang sudah berisi data.

### 12.5 Yang tidak ada di kamus ini

| Yang dicari pembaca | Kenapa tidak ada |
|---|---|
| Kolom `Qty` pada `LabExamination` | `LAB-DEC-038` — Qty memperbanyak baris, tidak disimpan sebagai kolom |
| Tabel rekap pemakaian `Lainnya` | Diturunkan dari `LabSpecimen`; lihat `GET /lab-specimen-types/other-usage` |
| Kolom usulan instansi perujuk | Milik Master Data, menunggu `LAB-REQ-005` |
| Kolom metode pembayaran pada tabel Laboratorium | Milik Registrasi. Laboratorium tidak menyalinnya |

---

## 13. Amandemen 2026-09-15 — Pemesanan per disiplin

Menurunkan `LAB-DEC-055`, `LAB-DEC-056`, dan `LAB-DEC-057` dari decision log revision 29.
Diaudit pada backend `e2152709`.

**Satu tabel baru. `LabOrder`, `LabExamination`, dan `LabSpecimen` tidak berubah sama sekali.**

### 13.1 `LabOrderedProcedure` — `Baru`, milik Laboratorium

Prefix `Lab`, sesuai baris registry 2026-09-02. Sepuluh kolom warisan `IdentityModel` tidak
diulang di sini.

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabOrderId` | `uuid` | tidak | — | Index; FK ke `LabOrder` | tidak | Pesanan yang memuat permintaan ini |
| `ProcedureId` | `uuid` | tidak | — | FK ke `MstProcedure` | tidak | Jenis pemeriksaan yang diminta |
| `ProcedureCodeSnapshot` | `varchar(50)` | tidak | — | — | tidak | Salinan saat dipesan |
| `ProcedureNameSnapshot` | `varchar(200)` | tidak | — | — | tidak | Salinan saat dipesan |
| `DisciplineSnapshot` | `integer` | ya | `null` | — | tidak | Disiplin **saat dipesan**; penggolongan katalog yang berubah kemudian tidak mengubah riwayat |
| `Urgency` | `integer` | tidak | `1` (`Routine`) | — | tidak | Penanda cito melekat pada pemeriksaan (`LAB-DEC-026`); diwariskan ke `LabExamination.Urgency` saat wadah direncanakan (`LAB-DEC-226`) |
| `OrderedStatus` | `integer` | tidak | `1` (`Ordered`) | Index | tidak | `Ordered` \| `Fulfilled` \| `Cancelled` |
| `FulfilledExaminationId` | `uuid` | ya | `null` | FK ke `LabExamination` | tidak | Baris pemeriksaan yang akhirnya mengerjakan permintaan ini |

**Perilaku hapus.** Ketiga foreign key `Restrict`. Pesanan, katalog, maupun baris pemeriksaan
yang sudah tertaut tidak dapat dihapus selama permintaannya masih tercatat.

**Unique.** `(LabOrderId, ProcedureId)` bila `IsDelete = false` — satu jenis pemeriksaan
dipesan sekali per pesanan (`VAL-65`). Pengerjaan ganda tetap dinyatakan `IsDuplo` pada
`LabExamination`, bukan dengan memesan dua kali.

### 13.2 Bentuk DDL — dokumentasi, bukan skrip

```sql
CREATE TABLE public."LabOrderedProcedure" (
    "Id"                     uuid         NOT NULL,
    "LabOrderId"             uuid         NOT NULL,
    "ProcedureId"            uuid         NOT NULL,
    "ProcedureCodeSnapshot"  varchar(50)  NOT NULL,
    "ProcedureNameSnapshot"  varchar(200) NOT NULL,
    "DisciplineSnapshot"     integer      NULL,
    "Urgency"                integer      NOT NULL DEFAULT 1,
    "OrderedStatus"          integer      NOT NULL DEFAULT 1,
    "FulfilledExaminationId" uuid         NULL,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabOrderedProcedure" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_LabOrderedProcedure_LabOrderId_ProcedureId"
    ON public."LabOrderedProcedure" ("LabOrderId", "ProcedureId")
    WHERE "IsDelete" = false;

CREATE INDEX "IX_LabOrderedProcedure_LabOrderId"    ON public."LabOrderedProcedure" ("LabOrderId");
CREATE INDEX "IX_LabOrderedProcedure_OrderedStatus" ON public."LabOrderedProcedure" ("OrderedStatus");

ALTER TABLE public."LabOrderedProcedure"
    ADD CONSTRAINT "FK_LabOrderedProcedure_LabOrder_LabOrderId"
    FOREIGN KEY ("LabOrderId") REFERENCES public."LabOrder" ("Id") ON DELETE RESTRICT;

ALTER TABLE public."LabOrderedProcedure"
    ADD CONSTRAINT "FK_LabOrderedProcedure_MstProcedure_ProcedureId"
    FOREIGN KEY ("ProcedureId") REFERENCES public."MstProcedure" ("Id") ON DELETE RESTRICT;

ALTER TABLE public."LabOrderedProcedure"
    ADD CONSTRAINT "FK_LabOrderedProcedure_LabExamination_FulfilledExaminationId"
    FOREIGN KEY ("FulfilledExaminationId") REFERENCES public."LabExamination" ("Id") ON DELETE RESTRICT;
```

**Tabel baru tanpa satu pun yang menunjuk padanya**, sehingga migrationnya tidak mengunci tabel
mana pun dan jalur `Down`-nya cukup `DROP TABLE`.

### 13.3 Dua konsep yang selama ini menumpang pada satu tabel

| Tabel | Menjawab | Umurnya | Akibat finansial |
|---|---|---|---|
| `LabOrderedProcedure` | **Apa yang diminta** untuk pasien ini | Lahir saat pendaftaran | Tidak ada |
| `LabExamination` | **Apa yang dikerjakan** dari sebuah wadah | Lahir saat wadah dicatat | Menerbitkan fakta kelayakan tagih per baris (`AC-37`) |

Sebelum amandemen ini keduanya dipaksa berbagi satu tabel, dan karena `LabExamination.SpecimenId`
wajib, permintaan pemeriksaan tidak dapat hidup sebelum ada wadah fisiknya. Itulah sebab
`LAB-DEC-056` sempat tidak dapat dilaksanakan.

### 13.4 Yang tidak ada di kamus ini

| Yang dicari pembaca | Kenapa tidak ada |
|---|---|
| Kolom tujuan layanan pada sesi kiosk | Milik `registration-management`, tertahan `LAB-COORD-008` |
| Kolom jalur permintaan dokter | Milik `registration-management`, tertahan `LAB-COORD-008` |
| Kolom kedaluwarsa kunjungan kiosk | Milik Registrasi, tertahan `LAB-COORD-009`. `AC-45` melarang Laboratorium menyentuh kunjungan |
| Perubahan pada `LabExamination` | Disengaja. Unique index `(SpecimenId, ProcedureId)` tidak disentuh |

---

## 14. Amandemen 2026-09-18 — Hasil Mikrobiologi dan Patologi Anatomi (`S4b`, `S4c`)

Menurunkan `LAB-DEC-027` (BR-23), `LAB-DEC-080`, `LAB-DEC-081`, dan `LAB-DEC-084` dari decision
log revision 44; arsitektur domain `LAB-DA-001` revision 6. Diaudit pada backend `5ee03294`.

**Empat tabel baru, empat kolom baru pada `LabExamination`.** Sepuluh kolom warisan
`IdentityModel` tidak diulang; lihat kepala dokumen.

### 14.1 `LabOrganism` — `Baru`, milik Laboratorium

Prefix `Lab`, bukan `Mst` — mengikuti baris registry 2026-09-02 yang sama dengan `LabValueBound`
dan `LabSpecimenType`.

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `OrganismCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | Kode organisme, dipakai integrasi dan pelaporan |
| `OrganismName` | `varchar(200)` | tidak | — | Index | tidak | Nama kuman yang dilihat analis, misalnya `Escherichia coli` |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Dinonaktifkan, **tidak** dihapus |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan tampil |
| `Description` | `varchar(256)` | ya | `null` | — | tidak | Keterangan bagi analis |

### 14.2 `LabAntibiotic` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `AntibioticCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | Kode antibiotik pada panel uji |
| `AntibioticName` | `varchar(200)` | tidak | — | Index | tidak | Nama antibiotik, misalnya `Ceftriaxone` |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Dinonaktifkan, **tidak** dihapus |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan tampil |
| `Description` | `varchar(256)` | ya | `null` | — | tidak | Keterangan bagi analis |

> **Tabel ini bukan data induk obat.** Ia panel uji kepekaan milik laboratorium. Menautkannya ke
> formularium farmasi adalah keputusan tersendiri yang **belum** diambil, dan tidak boleh
> disimpulkan dari kemiripan nama.

### 14.3 `LabMicrobiologyIsolate` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabExaminationId` | `uuid` | tidak | — | Index; FK ke `LabExamination` | tidak | Pemeriksaan tempat kuman ini ditemukan |
| `LabOrganismId` | `uuid` | tidak | — | Index; FK ke `LabOrganism` | tidak | Organisme dari data induk. **Pengetikan bebas ditolak** (`INV-30`) |
| `OrganismNameSnapshot` | `varchar(200)` | tidak | — | — | tidak | Salinan nama **saat hasil diisi**. Nama data induk yang diperbarui tidak berlaku surut |
| `Note` | `varchar(500)` | ya | `null` | — | **ya** | Catatan analis atas isolat ini; dapat memuat keterangan kondisi pasien |
| `SortOrder` | `integer` | tidak | `0` | — | tidak | Urutan tampil pada laporan |

**Perilaku hapus.** Kedua FK `Restrict`. Menonaktifkan organisme **tidak** menghapus isolat lama
(`INV-31`); penghapusan isolat oleh analis dilakukan lewat penandaan `IsDelete`.

### 14.4 `LabIsolateSusceptibility` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabMicrobiologyIsolateId` | `uuid` | tidak | — | Index; FK ke `LabMicrobiologyIsolate` | tidak | Isolat yang diuji. **Tidak dapat berpindah** (`INV-27`) |
| `LabAntibioticId` | `uuid` | tidak | — | FK ke `LabAntibiotic` | tidak | Antibiotik dari data induk |
| `AntibioticNameSnapshot` | `varchar(200)` | tidak | — | — | tidak | Salinan nama saat hasil diisi |
| `Concentration` | `numeric(18,4)` | ya | `null` | — | tidak | Kadar antibiotik pada cakram uji |
| `ZoneDiameterMm` | `integer` | ya | `null` | — | tidak | Lebar zona hambat dalam milimeter. Bila diisi wajib lebih besar dari nol (`VAL-90`) |
| `Result` | `integer` | tidak | — | — | tidak | Enum `LabSusceptibilityResult`: `Resistant`/`Intermediate`/`Sensitive`. **Wajib** |
| `SortOrder` | `integer` | tidak | `0` | — | tidak | Urutan tampil |

**Unique parsial.** `(LabMicrobiologyIsolateId, LabAntibioticId)` bila `IsDelete = false`. Satu
antibiotik diuji sekali per isolat. **Pembatas `IsDelete = false` wajib** — tanpanya, baris yang
sudah ditandai hapus tetap menempati kunci dan analis tidak dapat memilih ulang antibiotik yang
sama. Pola yang sama sudah dipakai `LabExamination`, `LabValueOption`, dan `LabOrderedProcedure`.

### 14.5 `LabExamination` — `Diperbarui`

**Empat kolom ditambahkan. Tidak satu pun kolom lama diubah, dinamai ulang, atau dihapus.**

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `MicrobiologyFinding` | `integer` | ya | `null` | — | tidak | Enum `LabMicrobiologyFinding`: `Normal`/`Positive`/`Negative`. **Status TEMUAN — nilai hasil, bukan status lifecycle** |
| `PathologyMacroscopic` | `varchar(4000)` | ya | `null` | — | **ya** | Uraian jaringan sebagaimana terlihat mata telanjang |
| `PathologyMicroscopic` | `varchar(4000)` | ya | `null` | — | **ya** | Uraian jaringan di bawah mikroskop |
| `PathologyConclusion` | `varchar(4000)` | ya | `null` | — | **ya** | Diagnosis patolog |

> **Keempatnya nullable, dan itu bukan kelonggaran.** Satu pemeriksaan memakai **tepat satu**
> bentuk hasil (`INV-24`): pemeriksaan berbentuk angka nol mengisi keempatnya, pemeriksaan
> Patologi Anatomi nol mengisi `MicrobiologyFinding`. Kewajiban ketiga ruas narasi ditegakkan
> **pada tingkat aturan bisnis** (`INV-25`, `VAL-88`), bukan pada tingkat kolom — sebab kolom
> `NOT NULL` akan menggagalkan seluruh baris pemeriksaan yang sudah ada.

**Yang sengaja TIDAK ditambahkan:** kolom status hasil dalam bentuk apa pun (`INV-29`,
`LAB-DEC-080`), penanda `Definitif` (`LAB-DEC-081`), dan ruas waktu baru — `ExaminedAt` serta
`ResultEnteredAt` sudah ada dan dipakai apa adanya.

### 14.6 Kolom sensitif yang bertambah

| Tabel | Kolom |
|---|---|
| `LabMicrobiologyIsolate` | `Note` |
| `LabExamination` | `PathologyMacroscopic`, `PathologyMicroscopic`, `PathologyConclusion` |

Ketiga ruas narasi Patologi Anatomi adalah **diagnosis pasien**. Aturan yang berlaku bagi kolom
sensitif — dilarang masuk custom logger, dilarang dipakai sebagai contoh berisi data asli —
berlaku penuh, dan di sini konsekuensinya lebih berat daripada catatan penolakan sampel.

### 14.7 Bentuk DDL — dokumentasi, bukan skrip

```sql
CREATE TABLE public."LabOrganism" (
    "Id"            uuid          NOT NULL,
    "OrganismCode"  varchar(32)   NOT NULL,
    "OrganismName"  varchar(200)  NOT NULL,
    "IsActive"      boolean       NOT NULL DEFAULT true,
    "SortOrder"     integer       NOT NULL DEFAULT 0,
    "Description"   varchar(256)  NULL,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabOrganism" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabOrganism_OrganismCode"
    ON public."LabOrganism" ("OrganismCode") WHERE "IsDelete" = false;
CREATE INDEX "IX_LabOrganism_IsActive_SortOrder" ON public."LabOrganism" ("IsActive", "SortOrder");

CREATE TABLE public."LabAntibiotic" (
    "Id"              uuid          NOT NULL,
    "AntibioticCode"  varchar(32)   NOT NULL,
    "AntibioticName"  varchar(200)  NOT NULL,
    "IsActive"        boolean       NOT NULL DEFAULT true,
    "SortOrder"       integer       NOT NULL DEFAULT 0,
    "Description"     varchar(256)  NULL,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabAntibiotic" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabAntibiotic_AntibioticCode"
    ON public."LabAntibiotic" ("AntibioticCode") WHERE "IsDelete" = false;

CREATE TABLE public."LabMicrobiologyIsolate" (
    "Id"                    uuid          NOT NULL,
    "LabExaminationId"      uuid          NOT NULL,
    "LabOrganismId"         uuid          NOT NULL,
    "OrganismNameSnapshot"  varchar(200)  NOT NULL,
    "Note"                  varchar(500)  NULL,
    "SortOrder"             integer       NOT NULL DEFAULT 0,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabMicrobiologyIsolate" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabMicrobiologyIsolate_LabExamination_LabExaminationId"
        FOREIGN KEY ("LabExaminationId") REFERENCES public."LabExamination" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LabMicrobiologyIsolate_LabOrganism_LabOrganismId"
        FOREIGN KEY ("LabOrganismId") REFERENCES public."LabOrganism" ("Id") ON DELETE RESTRICT
);
CREATE INDEX "IX_LabMicrobiologyIsolate_LabExaminationId"
    ON public."LabMicrobiologyIsolate" ("LabExaminationId");

CREATE TABLE public."LabIsolateSusceptibility" (
    "Id"                        uuid           NOT NULL,
    "LabMicrobiologyIsolateId"  uuid           NOT NULL,
    "LabAntibioticId"           uuid           NOT NULL,
    "AntibioticNameSnapshot"    varchar(200)   NOT NULL,
    "Concentration"             numeric(18,4)  NULL,
    "ZoneDiameterMm"            integer        NULL,
    "Result"                    integer        NOT NULL,
    "SortOrder"                 integer        NOT NULL DEFAULT 0,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabIsolateSusceptibility" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LabIsolateSusceptibility_LabMicrobiologyIsolate_IsolateId"
        FOREIGN KEY ("LabMicrobiologyIsolateId")
        REFERENCES public."LabMicrobiologyIsolate" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LabIsolateSusceptibility_LabAntibiotic_LabAntibioticId"
        FOREIGN KEY ("LabAntibioticId") REFERENCES public."LabAntibiotic" ("Id") ON DELETE RESTRICT
);
CREATE INDEX "IX_LabIsolateSusceptibility_IsolateId"
    ON public."LabIsolateSusceptibility" ("LabMicrobiologyIsolateId");
CREATE UNIQUE INDEX "IX_LabIsolateSusceptibility_Isolate_Antibiotic"
    ON public."LabIsolateSusceptibility" ("LabMicrobiologyIsolateId", "LabAntibioticId")
    WHERE "IsDelete" = false;

-- LabExamination: empat kolom, seluruhnya nullable sehingga nol baris ditulis ulang.
ALTER TABLE public."LabExamination"
    ADD COLUMN "MicrobiologyFinding"   integer        NULL,
    ADD COLUMN "PathologyMacroscopic"  varchar(4000)  NULL,
    ADD COLUMN "PathologyMicroscopic"  varchar(4000)  NULL,
    ADD COLUMN "PathologyConclusion"   varchar(4000)  NULL;
```

### 14.8 Yang tidak ada di kamus ini

| Yang dicari pembaca | Kenapa tidak ada |
|---|---|
| Tabel gambar hasil Patologi Anatomi | Menunggu `DEC-LAB-016` — privasi penyimpanan berkas klinis belum diputuskan |
| Kolom `IsDefinitive` pada hasil Mikrobiologi | `LAB-DEC-081` mengeluarkannya dari Rilis 1 |
| Kolom status hasil | `LAB-DEC-080` dan `INV-29`. **Ditolak secara eksplisit**, bukan terlupa |
| Tabel `LabPathologyReport` | Laporan PA adalah `VALUE_OBJECT`; ia tiga kolom pada `LabExamination` |
| Kolom penanda kritis pada hasil Mikrobiologi dan PA | `INV-28`. Keduanya tidak dapat dinilai lewat perbandingan angka; percabangannya milik `S5` |

---

## 15. Amandemen 2026-09-18 sore — Laporan Patologi Anatomi per pesanan

> **Bagian 14.5 DICABUT sejauh menyangkut ketiga kolom `Pathology*`.** `LAB-DEC-085` memindahkan
> hasil PA ke tingkat pesanan, sehingga `PathologyMacroscopic`, `PathologyMicroscopic`, dan
> `PathologyConclusion` **tidak jadi ditambahkan** ke `LabExamination`. `MicrobiologyFinding`
> **tetap**.

Menurunkan `LAB-DEC-085` sampai `LAB-DEC-094` dan `LAB-DA-001` rev 7. **Tujuh tabel baru, nol
kolom ditambahkan ke tabel yang sudah berisi data.** Sepuluh kolom `IdentityModel` tidak diulang.

### 15.1 `LabPathologyCategory` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `CategoryCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | `HISTO`, `SITO_GIN`, `SITO_NONGIN`, `IHK` |
| `CategoryName` | `varchar(128)` | tidak | — | — | tidak | Nama yang dilihat petugas |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan tampil |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Dinonaktifkan, **tidak** dihapus |

### 15.2 `LabPathologyParameter` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `ParameterCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | `MAKROSKOPIK`, `ER`, `HER2`, … |
| `ParameterName` | `varchar(200)` | tidak | — | Index | tidak | Label yang dilihat patolog |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan ruas pada formulir |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Nonaktif nol dapat dipakai pada nilai **baru** (`INV-37`) |

### 15.3 `LabPathologyParameterCategory` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabPathologyParameterId` | `uuid` | tidak | — | Unique bersama; FK | tidak | Parameter |
| `LabPathologyCategoryId` | `uuid` | tidak | — | Unique bersama; FK | tidak | Kategori |
| `IsRequired` | `boolean` | tidak | `true` | — | tidak | **Inilah yang menegakkan `INV-34`** — kelengkapan diuji saat finalisasi |

**Unique parsial** `(LabPathologyParameterId, LabPathologyCategoryId)` bila `IsDelete = false`.

### 15.4 `LabProcedurePathologyCategory` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `ProcedureId` | `uuid` | tidak | — | **Unique** bila `IsDelete = false`; FK ke `MstProcedure` | tidak | Satu jenis pemeriksaan **tepat satu** kategori |
| `LabPathologyCategoryId` | `uuid` | tidak | — | Index; FK | tidak | Kategori PA-nya |

**`MstProcedure` nol disentuh.** Tabel ini milik Laboratorium dan hanya **menunjuk** katalog.
Jenis pemeriksaan yang **tidak** punya baris di sini nol menyumbang parameter (`INV-39`).

### 15.5 `LabPathologyOrderContext` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabOrderId` | `uuid` | tidak | — | **Unique** bila `IsDelete = false`; FK | tidak | Satu konteks per pesanan |
| `InitialDiagnosis` | `text` | ya | `null` | — | **ya** | Diagnosa Awal. Menjadi sumber auto-fill `Diagnosa Klinis` pada IHK |
| `RelevantHistory` | `text` | ya | `null` | — | **ya** | Riwayat Penyakit Relevan |
| `LastMenstrualPeriod` | `date` | ya | `null` | — | **ya** | Masa Terakhir Haid. Hanya bermakna bagi sitologi ginekologi |
| `ClinicalNote` | `text` | ya | `null` | — | **ya** | Keterangan Klinis |

**Seluruhnya nullable pada tingkat kolom, dan itu disengaja** (`ARCH-GAP-LAB-07`): alur pemesanan
sudah berjalan, sehingga pesanan lama nol terdampak. Kewajiban isinya ditegakkan **aturan bisnis**
pada jalur pemesanan PA, bukan pada kolom.

### 15.6 `LabPathologyReport` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabOrderId` | `uuid` | tidak | — | **Unique** bila `IsDelete = false`; FK | tidak | `INV-32` — satu laporan per pesanan |
| `FindingStatus` | `integer` | ya | `null` | — | **ya** | Enum `LabPathologyFindingStatus`. **Nilai temuan**, bukan status lifecycle. Menyatakan tingkat bahaya pasien |
| `AnalystUserId` | `uuid` | ya | `null` | — | tidak | Penanggung jawab analis. **Sengaja tanpa foreign key**, mengikuti `UrgencyMarkedByUserId` dan peringatan `REG-ACTOR-FK` |
| `FinalizedAt` | `timestamp` | ya | `null` | Index | tidak | **Patolog selesai menulis — BUKAN rilis** |
| `FinalizedByUserId` | `uuid` | ya | `null` | — | tidak | Nullable, tanpa FK. Tulis `null` bila pelakunya bukan orang |
| `ReopenCount` | `integer` | tidak | `0` | — | tidak | Berapa kali dibuka kembali. **Riwayat per kejadian disimpan terpisah**, bukan di sini |

**Yang sengaja TIDAK ada:** kolom status lifecycle apa pun (`INV-36`); `IssuedAt` dan
`EffectiveAt` (`INV-38`, keduanya diturunkan); kolom gambar (`DEC-LAB-016`).

### 15.7 `LabPathologyReportValue` — `Baru`, milik Laboratorium

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `LabPathologyReportId` | `uuid` | tidak | — | Index; Unique bersama; FK | tidak | Laporan induk |
| `LabPathologyParameterId` | `uuid` | tidak | — | Unique bersama; FK | tidak | Parameter dari data induk |
| `ParameterNameSnapshot` | `varchar(200)` | tidak | — | — | tidak | Salinan nama **saat nilai diisi**. Nama data induk yang diperbarui nol berlaku surut |
| `Value` | `text` | tidak | — | — | **ya** | **Isi diagnosis.** Bertipe `text`, bukan `varchar(n)` — `RULE-011` menyatakan nol batas panjang, dan makroskopik patologi memang dapat panjang |

**Unique parsial** `(LabPathologyReportId, LabPathologyParameterId)` bila `IsDelete = false`.

### 15.8 Kolom sensitif yang bertambah

| Tabel | Kolom |
|---|---|
| `LabPathologyReportValue` | `Value` |
| `LabPathologyReport` | `FindingStatus` |
| `LabPathologyOrderContext` | `InitialDiagnosis`, `RelevantHistory`, `LastMenstrualPeriod`, `ClinicalNote` |

**Keenamnya isi rekam medis, bukan catatan operasional.** Aturannya lebih berat daripada kolom
sensitif mana pun yang sudah ada pada modul ini: dilarang masuk logger, dilarang dipakai sebagai
contoh berisi data asli, dan **dilarang muncul pada DTO yang dipakai layar non-klinis**.

### 15.9 Bentuk DDL — dokumentasi, bukan skrip

```sql
CREATE TABLE public."LabPathologyCategory" (
    "Id"            uuid          NOT NULL,
    "CategoryCode"  varchar(32)   NOT NULL,
    "CategoryName"  varchar(128)  NOT NULL,
    "SortOrder"     integer       NOT NULL DEFAULT 0,
    "IsActive"      boolean       NOT NULL DEFAULT true,
    CONSTRAINT "PK_LabPathologyCategory" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabPathologyCategory_CategoryCode"
    ON public."LabPathologyCategory" ("CategoryCode") WHERE "IsDelete" = false;

CREATE TABLE public."LabPathologyParameter" (
    "Id"             uuid          NOT NULL,
    "ParameterCode"  varchar(32)   NOT NULL,
    "ParameterName"  varchar(200)  NOT NULL,
    "SortOrder"      integer       NOT NULL DEFAULT 0,
    "IsActive"       boolean       NOT NULL DEFAULT true,
    CONSTRAINT "PK_LabPathologyParameter" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabPathologyParameter_ParameterCode"
    ON public."LabPathologyParameter" ("ParameterCode") WHERE "IsDelete" = false;

CREATE TABLE public."LabPathologyParameterCategory" (
    "Id"                       uuid     NOT NULL,
    "LabPathologyParameterId"  uuid     NOT NULL,
    "LabPathologyCategoryId"   uuid     NOT NULL,
    "IsRequired"               boolean  NOT NULL DEFAULT true,
    CONSTRAINT "PK_LabPathologyParameterCategory" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LPPC_Parameter" FOREIGN KEY ("LabPathologyParameterId")
        REFERENCES public."LabPathologyParameter" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LPPC_Category" FOREIGN KEY ("LabPathologyCategoryId")
        REFERENCES public."LabPathologyCategory" ("Id") ON DELETE RESTRICT
);
CREATE UNIQUE INDEX "IX_LPPC_Parameter_Category"
    ON public."LabPathologyParameterCategory"
       ("LabPathologyParameterId", "LabPathologyCategoryId")
    WHERE "IsDelete" = false;

CREATE TABLE public."LabProcedurePathologyCategory" (
    "Id"                      uuid  NOT NULL,
    "ProcedureId"             uuid  NOT NULL,
    "LabPathologyCategoryId"  uuid  NOT NULL,
    CONSTRAINT "PK_LabProcedurePathologyCategory" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LPPCat_Procedure" FOREIGN KEY ("ProcedureId")
        REFERENCES public."MstProcedure" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LPPCat_Category" FOREIGN KEY ("LabPathologyCategoryId")
        REFERENCES public."LabPathologyCategory" ("Id") ON DELETE RESTRICT
);
CREATE UNIQUE INDEX "IX_LPPCat_ProcedureId"
    ON public."LabProcedurePathologyCategory" ("ProcedureId") WHERE "IsDelete" = false;

CREATE TABLE public."LabPathologyOrderContext" (
    "Id"                   uuid  NOT NULL,
    "LabOrderId"           uuid  NOT NULL,
    "InitialDiagnosis"     text  NULL,
    "RelevantHistory"      text  NULL,
    "LastMenstrualPeriod"  date  NULL,
    "ClinicalNote"         text  NULL,
    CONSTRAINT "PK_LabPathologyOrderContext" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LPOC_LabOrder" FOREIGN KEY ("LabOrderId")
        REFERENCES public."LabOrder" ("Id") ON DELETE RESTRICT
);
CREATE UNIQUE INDEX "IX_LPOC_LabOrderId"
    ON public."LabPathologyOrderContext" ("LabOrderId") WHERE "IsDelete" = false;

CREATE TABLE public."LabPathologyReport" (
    "Id"                 uuid       NOT NULL,
    "LabOrderId"         uuid       NOT NULL,
    "FindingStatus"      integer    NULL,
    "AnalystUserId"      uuid       NULL,
    "FinalizedAt"        timestamp  NULL,
    "FinalizedByUserId"  uuid       NULL,
    "ReopenCount"        integer    NOT NULL DEFAULT 0,
    CONSTRAINT "PK_LabPathologyReport" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LPR_LabOrder" FOREIGN KEY ("LabOrderId")
        REFERENCES public."LabOrder" ("Id") ON DELETE RESTRICT
);
CREATE UNIQUE INDEX "IX_LPR_LabOrderId"
    ON public."LabPathologyReport" ("LabOrderId") WHERE "IsDelete" = false;
CREATE INDEX "IX_LPR_FinalizedAt" ON public."LabPathologyReport" ("FinalizedAt");

CREATE TABLE public."LabPathologyReportValue" (
    "Id"                       uuid          NOT NULL,
    "LabPathologyReportId"     uuid          NOT NULL,
    "LabPathologyParameterId"  uuid          NOT NULL,
    "ParameterNameSnapshot"    varchar(200)  NOT NULL,
    "Value"                    text          NOT NULL,
    CONSTRAINT "PK_LabPathologyReportValue" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LPRV_Report" FOREIGN KEY ("LabPathologyReportId")
        REFERENCES public."LabPathologyReport" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_LPRV_Parameter" FOREIGN KEY ("LabPathologyParameterId")
        REFERENCES public."LabPathologyParameter" ("Id") ON DELETE RESTRICT
);
CREATE INDEX "IX_LPRV_ReportId" ON public."LabPathologyReportValue" ("LabPathologyReportId");
CREATE UNIQUE INDEX "IX_LPRV_Report_Parameter"
    ON public."LabPathologyReportValue"
       ("LabPathologyReportId", "LabPathologyParameterId")
    WHERE "IsDelete" = false;
```

**Tujuh tabel baru, nol `ALTER TABLE`.** Tidak satu pun tabel yang sudah berisi data disentuh —
termasuk `LabOrder` dan `LabExamination`.

### 15.10 Yang tidak ada di kamus ini

| Yang dicari pembaca | Kenapa tidak ada |
|---|---|
| Kolom `Pathology*` pada `LabExamination` | **Dicabut** dari bagian 14.5 oleh `LAB-DEC-085` |
| Kolom `IssuedAt` dan `EffectiveAt` | `INV-38` — keduanya **diturunkan**, bukan disimpan |
| Kolom status `Draft`/`Final` | `INV-36` — dibaca dari `FinalizedAt` |
| Tabel riwayat `Reopen` | **Bentuknya sengaja belum ditetapkan** — `LAB-DA-001` A4.9 menetapkan bahwa ia wajib dapat ditelusuri per kejadian, dan bentuknya keputusan perancangan blueprint berikutnya |
| Tabel gambar laporan | `DEC-LAB-016` |
| Kolom kategori pada `MstProcedure` | `LAB-DEC-087` — pemetaannya milik Laboratorium |

---

## 16. Amandemen 2026-09-24 — Perluasan hasil Patologi Klinik: nol tabel, nol kolom

`02-backend-architecture.md` bagian 19 **tidak menambah maupun mengubah** tabel atau kolom apa
pun. Yang berubah adalah **siapa yang memakai** kolom yang sudah ada:

| Tabel | Kolom | Sebelumnya dipakai | Kini dipakai juga | Sensitif |
|---|---|---|---|:---:|
| `LabExamination` | `FinalizedAt`, `FinalizedByUserId`, `ReopenCount` | Mikrobiologi (`LAB-DEC-097`) | **Patologi Klinik** (`LAB-DEC-135`) | Tidak |
| `LabExamination` | `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt` | Mikrobiologi (`LAB-DEC-106`) | **Patologi Klinik** (`LAB-DEC-141`) | `ConsultedToName` — **Ya**, nama orang; tidak masuk log |

**`LabReferenceFlag` tidak dicatat di sini** karena ia **tidak disimpan**: nilainya dihitung
setiap kali dibaca dari `ResultNumeric` atau `ResultOptionId` terhadap batas nilai snapshot
`ResultValueBoundId`. Bentuknya ada pada `02-backend-architecture.md` 19.4.

**Catatan lokasi.** `AGENTS.md` backend menyatakan folder `erd/` sudah **RETIRED** dan kamus data
canonical berada di `data/data-dictionary.md`. Berkas ini belum dipindahkan; pemindahannya
pekerjaan pembukuan tersendiri, bukan bagian amandemen ini.

---

## 17. Amandemen 2026-09-25 — Validasi dan rilis hasil Patologi Klinik (`S4`)

Menurunkan `02-backend-architecture.md` bagian 20, arsitektur domain `LAB-DA-001` revision 8
bagian A5, dan decision log revision 74. Diaudit pada backend `ddeb5ed8`.

**Dua tabel baru dan 14 kolom baru pada `LabExamination`. Nol kolom lama berubah, nol status
baru.** Sepuluh kolom warisan `IdentityModel` tidak diulang; lihat kepala dokumen.

**Catatan lokasi.** Sama dengan bagian 16: kamus ini seharusnya berada di `data/data-dictionary.md`
menurut `AGENTS.md`. Bagian ini ditulis di sini supaya kamus Laboratorium tidak terbelah di dua
tempat. **Nol berkas ERD baru**; relasi tabel baru digambar di 17.5.

### 17.1 `LabResultCorrectionReason` — `Baru`, milik Laboratorium

Daftar terkendali alasan **mengubah hasil** — dipakai *Kembalikan ke analis* (`LAB-DEC-138`) dan
kelak koreksi sesudah rilis (`LAB-DEC-082`, `S6`). **Satu daftar untuk keduanya**, supaya
*"berapa kali sampel tertukar bulan ini"* terhitung dengan satu nama.

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `ReasonCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | Kode alasan, misalnya `SAMPEL-TERTUKAR`. Tidak dapat diubah sesudah dibuat — laporan mutu menghitung per kode |
| `ReasonName` | `varchar(200)` | tidak | — | — | tidak | Nama yang dilihat petugas, misalnya *Sampel tertukar* |
| `Description` | `varchar(256)` | ya | `null` | — | tidak | Keterangan kapan alasan ini dipakai |
| `RequiresNote` | `boolean` | tidak | `false` | — | tidak | Bila `true`, catatan bebas wajib diisi. **Hanya admin sistem** yang menyetelnya (pola `LAB-DEC-019`, diadopsi `LAB-DEC-082`) |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Dinonaktifkan, **tidak** dihapus. Alasan nonaktif tidak dapat dipilih pada tindakan **baru**, tetapi tetap terbaca pada riwayat lama |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | Urutan tampil pada pilihan |

### 17.2 `LabFourEyesExceptionReason` — `Baru`, milik Laboratorium

Daftar terkendali alasan **merangkap peran** pada hasil yang sama (`LAB-DEC-003`, `LAB-DC-058`).
Bentuk kolomnya sama dengan 17.1; **tabelnya sengaja terpisah** (`02-backend-architecture.md`
20.4).

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | tidak | — | PK | tidak | — |
| `ReasonCode` | `varchar(32)` | tidak | — | Unique bila `IsDelete = false` | tidak | Misalnya `SHIFT-TUNGGAL` |
| `ReasonName` | `varchar(200)` | tidak | — | — | tidak | Misalnya *Shift tunggal, tidak ada dokter lain bertugas*. **Ikut tercetak** pada penanda pengecualian |
| `Description` | `varchar(256)` | ya | `null` | — | tidak | — |
| `RequiresNote` | `boolean` | tidak | `false` | — | tidak | Sama dengan 17.1 — **usulan** `ARCH-GAP-LAB-08` butir 4 |
| `IsActive` | `boolean` | tidak | `true` | Index bersama `SortOrder` | tidak | Sama dengan 17.1 |
| `SortOrder` | `integer` | tidak | `0` | Index bersama `IsActive` | tidak | — |

### 17.3 `LabExamination` — `Diperbarui`

**Empat belas kolom ditambahkan, seluruhnya nullable.** Nilai kosong berarti *belum terjadi*:
seluruh baris yang sudah ada memang belum pernah divalidasi maupun dirilis, jadi nol pengisian
data lama.

| Kolom | Tipe | Null | Bawaan | Unique/Index | Sensitif | Keterangan |
|---|---|:---:|---|---|:---:|---|
| `ValidatedAt` | `timestamptz` | ya | `null` | Index bersama `FinalizedAt` | tidak | Kapan hasil divalidasi (`LAB-DEC-080`). **Dikosongkan** oleh *Kembalikan ke analis*; jejaknya tetap pada `LabTransitionHistory` |
| `ValidatedByUserId` | `uuid` | ya | `null` | — | tidak | Pemvalidasi. **Tanpa FK**, mengikuti `ResultEnteredByUserId`; `null` — bukan `Guid.Empty` — bila tidak diketahui |
| `ValidatedByPositionId` | `uuid` | ya | `null` | — | tidak | Jabatan pemvalidasi **saat itu** — penempatan yang memberinya aksi `Validate`. Tanpa FK |
| `ValidatedByPositionNameSnapshot` | `varchar(200)` | ya | `null` | — | tidak | Nama jabatan itu, disalin. Tidak ikut berubah bila jabatannya kelak dinamai ulang atau orangnya pindah jabatan (`LAB-DEC-150` butir 4, `AC-239`) |
| `ValidatedByPrivilegeId` | `uuid` | ya | `null` | — | tidak | **Dasar kewenangan** — baris `WfpClinicalPrivilege` milik Human Resource yang berlaku saat memvalidasi. Tanpa FK lintas modul. **Usulan** `ARCH-GAP-LAB-08` butir 2 |
| `ValidationExceptionReasonId` | `uuid` | ya | `null` | FK ke `LabFourEyesExceptionReason` | tidak | Terisi **hanya** bila pemvalidasi juga pengisi hasil (`INV-42`) |
| `ValidationExceptionReasonNameSnapshot` | `varchar(200)` | ya | `null` | — | tidak | Nama alasan saat itu — bunyi penanda yang tercetak tidak boleh berubah surut |
| `ReleasedAt` | `timestamptz` | ya | `null` | Index | tidak | Kapan hasil dirilis. **Tidak pernah dikosongkan** oleh `S4`; perubahan sesudahnya lewat koreksi `S6` |
| `ReleasedByUserId` | `uuid` | ya | `null` | — | tidak | Perilis — baris *Otorisasi oleh* pada cetakan (`LAB-DEC-120`). Tanpa FK |
| `ReleasedByPositionId` | `uuid` | ya | `null` | — | tidak | Jabatan perilis saat itu. **Usulan** `ARCH-GAP-LAB-08` butir 1 |
| `ReleasedByPositionNameSnapshot` | `varchar(200)` | ya | `null` | — | tidak | Nama jabatan itu, disalin. **Usulan** butir 1 |
| `ReleasedByPrivilegeId` | `uuid` | ya | `null` | — | tidak | Dasar kewenangan perilis. **Usulan** butir 2 |
| `ReleaseExceptionReasonId` | `uuid` | ya | `null` | FK ke `LabFourEyesExceptionReason` | tidak | Terisi **hanya** bila perilis juga pemvalidasi (`INV-43`) — jalur pengecualian yang nyata pada Patologi Klinik |
| `ReleaseExceptionReasonNameSnapshot` | `varchar(200)` | ya | `null` | — | tidak | Sama dengan kolom padanannya pada validasi |

**Perilaku hapus.** Kedua FK `Restrict`. Menonaktifkan alasan **tidak** menyentuh hasil yang sudah
memakainya.

**Yang sengaja TIDAK ditambahkan:** kolom status hasil (`LAB-DEC-080`), kolom catatan pengecualian
(catatannya tinggal pada `LabTransitionHistory.ReasonNote`), `ReturnCount` (diturunkan dari
riwayat), dan snapshot departemen (`LAB-DEC-150` meminta jabatan).

### 17.4 Tabel yang dipakai tanpa berubah

| Tabel | Pemilik | Kolom kunci yang dipakai | Berkas model |
|---|---|---|---|
| `LabTransitionHistory` | Laboratorium | `LabExaminationId`, `Action`, `FromStatus`, `ToStatus`, `ReasonCode`, `ReasonNote`, `ActorUserId`, `OccurredAt`. **Tiga nilai `Action` baru**: `LabExamination.ValidateResult`, `LabExamination.ReleaseResult`, `LabExamination.ReturnResultToAnalyst` | `Areas/HealthServices/LaboratoryManagement/Models/LabTransitionHistory.cs` |
| `WfpClinicalPrivilege` | **Human Resource** — dibaca saja | `WorkforceProfileId`, `PrivilegeCode`, `PrivilegeStatus`, `EffectiveStartDate`, `EffectiveEndDate`, `IsClinicalServiceBlocked`, `IsActive` | `Areas/Corporate/HumanResource/CredentialingManagement/Models/WfpClinicalPrivilege.cs` |
| `AspNetUserOrganization` | Platform — dibaca saja | `UserId`, `DepartmentId`, `PositionId`, `IsPrimary`, `IsActive`, `EffectiveStartDate`, `EffectiveEndDate` | `Models/ApplicationUserOrganization.cs` |
| `MrcClinicalDocumentIntegrity` | **Rekam Medis** — ditulis lewat service pemiliknya | `DocumentKind` (nilai baru `15` = `LaboratoryResult` — semula `14`, yang sudah diambil `HemodialysisSession`; dikoreksi 2026-09-29), `DocumentId` = `LabExamination.Id`, `PatientId`, `EncounterId`, `AuthorUserId`, `SignedAt`, `LockedAt`. Unique `(DocumentKind, DocumentId)` | `Areas/HealthServices/MedicalRecordManagement/Models/MrcClinicalDocumentIntegrity.cs` |

**Kolom sensitif pada tabel yang dipakai:** `LabTransitionHistory.ReasonNote` pada baris validasi,
rilis, dan pengembalian ditandai **sensitif** — catatan bebas dapat memuat keadaan pasien. Tidak
masuk custom logger.

### 17.5 Relasi

```mermaid
erDiagram
    LabExamination }o--o| LabFourEyesExceptionReason : "ValidationExceptionReasonId"
    LabExamination }o--o| LabFourEyesExceptionReason : "ReleaseExceptionReasonId"
    LabExamination ||--o{ LabTransitionHistory : "LabExaminationId"
    LabTransitionHistory }o..o| LabResultCorrectionReason : "ReasonCode, tanpa FK"
    LabExamination ||..o| MrcClinicalDocumentIntegrity : "DocumentId, tanpa FK"
    LabExamination }o..o| WfpClinicalPrivilege : "PrivilegeId, tanpa FK"

    LabExamination {
        uuid Id PK
        timestamptz FinalizedAt
        timestamptz ValidatedAt
        uuid ValidatedByUserId
        uuid ValidationExceptionReasonId FK
        timestamptz ReleasedAt
        uuid ReleasedByUserId
        uuid ReleaseExceptionReasonId FK
        int Version
    }
    LabFourEyesExceptionReason {
        uuid Id PK
        varchar ReasonCode UK
        varchar ReasonName
        boolean RequiresNote
        boolean IsActive
    }
    LabResultCorrectionReason {
        uuid Id PK
        varchar ReasonCode UK
        varchar ReasonName
        boolean RequiresNote
        boolean IsActive
    }
    LabTransitionHistory {
        uuid Id PK
        uuid LabExaminationId FK
        varchar Action
        varchar ReasonCode
    }
    MrcClinicalDocumentIntegrity {
        uuid Id PK
        int DocumentKind UK
        uuid DocumentId UK
    }
    WfpClinicalPrivilege {
        uuid Id PK
        varchar PrivilegeCode
        int PrivilegeStatus
    }
```

**Kenapa pengembalian menunjuk alasan lewat kode, bukan FK.** `LabTransitionHistory.ReasonCode`
sudah dipakai alasan penolakan wadah dengan cara yang sama: riwayat menyimpan **kode yang dipilih
saat itu** sebagai teks. Menambah FK pada tabel riwayat bersama akan memaksa setiap baris riwayat
lain — pesanan, wadah — ikut punya kolom yang nol dipakainya.

### 17.6 Bentuk DDL — dokumentasi, bukan skrip

> Isi di bawah menggambarkan **bentuk** yang dihasilkan configuration EF Core. Ia **bukan** skrip
> yang dijalankan; migration yang dibangkitkan EF Core adalah satu-satunya sumber perubahan skema.

```sql
CREATE TABLE public."LabResultCorrectionReason" (
    "Id"            uuid          NOT NULL,
    "ReasonCode"    varchar(32)   NOT NULL,
    "ReasonName"    varchar(200)  NOT NULL,
    "Description"   varchar(256)  NULL,
    "RequiresNote"  boolean       NOT NULL DEFAULT false,
    "IsActive"      boolean       NOT NULL DEFAULT true,
    "SortOrder"     integer       NOT NULL DEFAULT 0,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabResultCorrectionReason" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabResultCorrectionReason_ReasonCode"
    ON public."LabResultCorrectionReason" ("ReasonCode") WHERE "IsDelete" = false;
CREATE INDEX "IX_LabResultCorrectionReason_IsActive_SortOrder"
    ON public."LabResultCorrectionReason" ("IsActive", "SortOrder");

CREATE TABLE public."LabFourEyesExceptionReason" (
    "Id"            uuid          NOT NULL,
    "ReasonCode"    varchar(32)   NOT NULL,
    "ReasonName"    varchar(200)  NOT NULL,
    "Description"   varchar(256)  NULL,
    "RequiresNote"  boolean       NOT NULL DEFAULT false,
    "IsActive"      boolean       NOT NULL DEFAULT true,
    "SortOrder"     integer       NOT NULL DEFAULT 0,
    -- sepuluh kolom IdentityModel menyusul di sini
    CONSTRAINT "PK_LabFourEyesExceptionReason" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_LabFourEyesExceptionReason_ReasonCode"
    ON public."LabFourEyesExceptionReason" ("ReasonCode") WHERE "IsDelete" = false;
CREATE INDEX "IX_LabFourEyesExceptionReason_IsActive_SortOrder"
    ON public."LabFourEyesExceptionReason" ("IsActive", "SortOrder");

-- LabExamination: empat belas kolom, seluruhnya nullable tanpa nilai bawaan,
-- sehingga nol baris ditulis ulang.
ALTER TABLE public."LabExamination"
    ADD COLUMN "ValidatedAt"                            timestamptz   NULL,
    ADD COLUMN "ValidatedByUserId"                      uuid          NULL,
    ADD COLUMN "ValidatedByPositionId"                  uuid          NULL,
    ADD COLUMN "ValidatedByPositionNameSnapshot"        varchar(200)  NULL,
    ADD COLUMN "ValidatedByPrivilegeId"                 uuid          NULL,
    ADD COLUMN "ValidationExceptionReasonId"            uuid          NULL,
    ADD COLUMN "ValidationExceptionReasonNameSnapshot"  varchar(200)  NULL,
    ADD COLUMN "ReleasedAt"                             timestamptz   NULL,
    ADD COLUMN "ReleasedByUserId"                       uuid          NULL,
    ADD COLUMN "ReleasedByPositionId"                   uuid          NULL,
    ADD COLUMN "ReleasedByPositionNameSnapshot"         varchar(200)  NULL,
    ADD COLUMN "ReleasedByPrivilegeId"                  uuid          NULL,
    ADD COLUMN "ReleaseExceptionReasonId"               uuid          NULL,
    ADD COLUMN "ReleaseExceptionReasonNameSnapshot"     varchar(200)  NULL;
ALTER TABLE public."LabExamination"
    ADD CONSTRAINT "FK_LabExamination_LabFourEyesExceptionReason_ValidationExceptionReasonId"
        FOREIGN KEY ("ValidationExceptionReasonId")
        REFERENCES public."LabFourEyesExceptionReason" ("Id") ON DELETE RESTRICT,
    ADD CONSTRAINT "FK_LabExamination_LabFourEyesExceptionReason_ReleaseExceptionReasonId"
        FOREIGN KEY ("ReleaseExceptionReasonId")
        REFERENCES public."LabFourEyesExceptionReason" ("Id") ON DELETE RESTRICT;
CREATE INDEX "IX_LabExamination_FinalizedAt_ValidatedAt"
    ON public."LabExamination" ("FinalizedAt", "ValidatedAt");
CREATE INDEX "IX_LabExamination_ReleasedAt" ON public."LabExamination" ("ReleasedAt");
```

### 17.7 Yang tidak ada di kamus ini

| Yang dicari pembaca | Kenapa tidak ada |
|---|---|
| Tabel penunjukan pemvalidasi | `LAB-DEC-148` — penunjukan tinggal di kredensial Human Resource |
| Kolom status hasil `Validated`/`Released` | `LAB-DEC-080`. **Ditolak secara eksplisit** |
| Kolom label order *Selesai* | `LAB-DEC-135`, `AC-199` — diturunkan setiap kali dibaca |
| Kolom kode kewenangan pada pengaturan disiplin | Kode kewenangan adalah konstanta (`02-backend-architecture.md` 20.9) |
| Tabel jadwal jaga pemvalidasi | Peringatan satu pemegang per shift ditunda (`02-backend-architecture.md` 20.9) |

---

## 18. Amandemen 2026-09-25 (kedua) — Validasi dan rilis Mikrobiologi (`S4d-1`): nol tabel, nol kolom

`02-backend-architecture.md` bagian 21 **tidak menambah maupun mengubah** tabel atau kolom. Yang
berubah adalah **siapa yang memakai** kolom yang sudah ada:

| Tabel | Kolom | Sebelumnya dipakai | Kini dipakai juga | Sensitif |
|---|---|---|---|:---:|
| `LabExamination` | Ke-14 kolom validasi dan rilis bagian 17.3 | Patologi Klinik (`S4`) | **Mikrobiologi** (`S4d-1`) | Tidak |
| `LabExamination` | `ResultQualifier` (`LAB-DEC-114`) | Cetakan Mikrobiologi | **Penjaga `VAL-144`** — nilai `Preliminary` menolak validasi dan rilis; kosong diterima | Tidak |
| `MrcClinicalDocumentIntegrity` | `DocumentKind = 15` | Pemeriksaan Patologi Klinik yang dirilis | **Pemeriksaan Mikrobiologi** yang dirilis | Tidak |

**Isolat dan antibiogram** (`LabMicrobiologyIsolate`, `LabIsolateSusceptibility`, bagian 14.3-14.4)
**tidak** memperoleh kolom validasi sendiri — mereka disahkan lewat pemeriksaannya (`INV-53`).

## 19. Amandemen 2026-09-25 (keempat) — Laporan operasional `S16a`: nol tabel, nol kolom, satu index

`02-backend-architecture.md` bagian 23. Ketiga laporan **membaca** kolom yang sudah ada; ringkasan per
periode **tidak disimpan** (`LAB-DA-001` A7.5).

### 19.1 Kolom yang dibaca laporan

| Tabel | Kolom | Dipakai sebagai | Sensitif |
|---|---|---|:---:|
| `LabExamination` | `ReleasedAt` (`BE-LAB-70`) | Tanggal hitung jumlah pemeriksaan; akhir TAT | Tidak |
| `LabExamination` | `ChargeEligibleAt` | Awal TAT — nilainya sama dengan `LabSpecimen.DecidedAt` wadah yang diterima | Tidak |
| `LabExamination` | `Urgency`, `ExaminationStatus`, `ProcedureId`, `ProcedureNameSnapshot` | Pemisah cito/rutin; pengecualian batal/gugur; rincian per jenis pemeriksaan | Tidak |
| `LabSpecimen` | `DecidedAt`, `RejectionReasonCode`, `RejectionReasonId` | Tanggal keputusan kelayakan; tidak layak bila kode alasan terisi | Tidak |
| `LabOrder` | `Discipline` | Pengelompokan; kosong → *Belum tergolong* | Tidak |
| `LabValueBound` | Batas waktu cito per jenis pemeriksaan | Penilaian *terlambat* — lewat fungsi yang sama dengan daftar pantau | Tidak |

**Nol kolom sensitif dibaca.** Laporan tidak menyentuh identitas pasien, nilai hasil, maupun nama petugas.

### 19.2 Index yang ditambahkan

| Tabel | Index | Unik | Alasan |
|---|---|:---:|---|
| `LabSpecimen` | `IX_LabSpecimen_DecidedAt` pada `DecidedAt` | Tidak | Laporan penolakan menyaring rentang `DecidedAt`; hari ini kolom itu tidak ber-index (`LabSpecimenConfiguration.cs:38-45` hanya memuat barcode, pesanan+urutan, status, dan waktu tiba fisik) |

> **DDL berikut dokumentasi bentuk, bukan skrip yang dijalankan.** Migration dibangkitkan EF Core dari
> `LabSpecimenConfiguration.cs`.

```sql
CREATE INDEX "IX_LabSpecimen_DecidedAt" ON public."LabSpecimen" ("DecidedAt");
```

## 20. Amandemen 2026-10-07 — Urutan Konfirmasi v1 (BR-138): nol tabel, nol kolom

BR-138 (`LAB-DEC-193`..`LAB-DEC-197`) **tidak** menambah atau mengubah tabel, kolom, index, maupun enum.
Kolom yang dipakai aturan barunya sudah ada sejak `BE-LAB-31`:

| Tabel | Kolom | Dipakai untuk | Sensitif |
|---|---|---|:---:|
| `LabOrder` | `ConfirmedAt` (`timestamp`, boleh kosong) | Penanda *sudah dikonfirmasi* — `VAL-70` dan `VAL-151` | Tidak |
| `LabOrder` | `ConfirmedByUserId` (`uuid`, boleh kosong) | Konfirmator | Tidak |
| `LabOrder` | `ExaminerDoctorId` (`uuid`, boleh kosong, FK `MstDoctor`) | Dokter pemeriksa | Tidak |
| `LabOrder` | `OrderStatus` | **Tidak** berubah saat konfirmasi pada `Accepted` (`LAB-DEC-195`) | Tidak |

Satu baris **data** platform bertambah otomatis saat aplikasi menyala: `SysActionAccess` untuk
`LabOrder : Confirm` (`AccessMenuSeeder`). Itu data otorisasi milik platform, bukan skema Laboratorium.

## 21. Amandemen 2026-10-07 (kedua) — Daftar dokter pemeriksa (BR-139): nol tabel, nol kolom

BR-139 (`LAB-DEC-200`..`LAB-DEC-203`) **tidak** menambah atau mengubah tabel, kolom, index, maupun enum. Daftar
dokter pemeriksa **membaca** tabel milik Master Data SDM; perbaikan jejak konfirmasi membaca kolom `LabOrder` yang
sudah dicatat bagian 20.

**`MstDoctor`** — `Sudah ada`, pemilik Master Data SDM, model
`Areas/Corporate/HumanResource/MasterData/Workforce/Models/MstDoctor.cs`. Kolom yang dipakai:

| Kolom | Tipe | Dipakai untuk | Keluar ke layar? | Sensitif |
|---|---|---|:---:|:---:|
| `Id` | `uuid`, PK | Nilai `examinerDoctorId` | Ya | Tidak |
| `DoctorCode` | `text` | Tampil dan pencarian | Ya | Tidak |
| `FullName` | `text` | Tampil, pencarian, urutan | Ya | Tidak |
| `SpecialistName` | `text`, boleh kosong | Tampil dan pencarian | Ya | Tidak |
| `IsActive` | `boolean` | Syarat dapat dipilih (`VAL-73`) | Tidak | Tidak |
| `IsDelete` | `boolean` | Syarat dapat dipilih (`VAL-73`) | Tidak | Tidak |
| `PhoneNumber`, `WhatsAppNumber`, `Email`, `Address`, `BirthPlace`, data pribadi lain | — | **Tidak dibaca** daftar ini | **Tidak** | **Ya** |

Kolom `LabOrder` yang kini ikut keluar pada rincian pesanan (`ConfirmedAt`, `ConfirmedByUserId`,
`ExaminerDoctorId`) sudah dicatat bagian 20 — nol perubahan.

## 22. Amandemen 2026-10-08 — Ringkasan Beranda Lab (BR-140): nol tabel, nol kolom

BR-140 (`LAB-DEC-204`..`LAB-DEC-211`) **tidak** menambah atau mengubah tabel, kolom, index, maupun enum. Ketiga endpoint
Beranda (`LAB-API-v1` `r44`) hanya **membaca** kolom di bawah. Seluruh tabel mewarisi `IdentityModel`; dari sepuluh
kolom warisannya hanya `IsDelete` dan `CreateDateTime` yang dipakai di sini.

**`LabOrder`** — `Sudah ada`, pemilik Laboratorium, model `Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs`.

| Kolom | Tipe | Dipakai untuk | Keluar ke layar? | Sensitif |
|---|---|---|:---:|:---:|
| `Id` | `uuid`, PK | `labOrderId` tabel terbaru | Ya | Tidak |
| `OrderNumber` | `varchar(32)` | Tabel terbaru | Ya | Tidak |
| `EncounterId` | `uuid`, FK `RegPatientEncounter` | Jalan ke pasien (tabel terbaru) | Tidak | Tidak |
| `ProcedureId` | `uuid`, FK `MstProcedure` | Nama pemeriksaan bagi pesanan lama tanpa permintaan; disiplin jatuhan | Tidak | Tidak |
| `Discipline` | `int` enum, boleh kosong | Grafik per disiplin; tabel terbaru | Ya | Tidak |
| `OrderStatus` | `int` enum | Menunggu, Selesai, pengecualian batal/draft | Ya (tabel terbaru) | Tidak |
| `RequestedAt` | `timestamptz`, boleh kosong | **Waktu acuan** hari ini, tahun, bulan, dan urutan terbaru | Ya | Tidak |
| `CreateDateTime` | `timestamptz` (warisan) | Jatuhan waktu acuan bila `RequestedAt` kosong; urutan kedua | Tidak | Tidak |
| `IsDelete` | `boolean` (warisan) | Baris terhapus tidak dihitung | Tidak | Tidak |

Index yang ada: `OrderStatus`, `Discipline`. **Nol** index pada `RequestedAt`/`CreateDateTime` — sengaja tidak
ditambah (`02-backend-architecture.md` 28.7).

**`LabOrderedProcedure`** — `Sudah ada`, pemilik Laboratorium, model `.../Models/LabOrderedProcedure.cs`.

| Kolom | Tipe | Dipakai untuk | Keluar ke layar? | Sensitif |
|---|---|---|:---:|:---:|
| `LabOrderId` | `uuid`, FK `LabOrder` | Pengelompokan per pesanan | Tidak | Tidak |
| `ProcedureNameSnapshot` | `text` | `procedureNames` tabel terbaru | Ya | Tidak |
| `DisciplineSnapshot` | `int` enum, boleh kosong | **Tidak** dipakai — disiplin dibaca dari pesanan lalu katalog, sama dengan `VAL-126` | Tidak | Tidak |
| `Urgency` | `int` enum | Sumber (a) CITO pesanan | Tidak (hanya hitungan) | Tidak |
| `OrderedStatus` | `int` enum | `Cancelled` keluar dari CITO; `Ordered` dihitung pada grafik tahunan | Tidak | Tidak |

**`LabExamination`** — `Sudah ada`, pemilik Laboratorium, model `.../Models/LabExamination.cs`.

| Kolom | Tipe | Dipakai untuk | Keluar ke layar? | Sensitif |
|---|---|---|:---:|:---:|
| `LabOrderId` | `uuid`, FK `LabOrder` | Pengelompokan per pesanan | Tidak | Tidak |
| `ProcedureId` | `uuid`, FK `MstProcedure` | Disiplin jatuhan bagi pesanan lama | Tidak | Tidak |
| `ExaminationStatus` | `int` enum | `Voided`/`Cancelled` keluar dari hitungan | Tidak | Tidak |
| `Urgency` | `int` enum | Sumber (b) CITO pesanan | Tidak | Tidak |
| `ResultQualifier` | `int` enum, boleh kosong | Hasil Mikro *Sementara* keluar dari *menunggu validasi* | Tidak | Tidak |
| `FinalizedAt`, `ValidatedAt`, `ReleasedAt` | `timestamptz`, boleh kosong | Status hasil *Final* (`HasResultStatus`) | Tidak | Tidak |

Nilai hasil (`ResultNumeric`, `ResultOptionId`, temuan Mikro) **tidak dibaca**.

**`RegPatientEncounter`** (Registrasi) dan **`MstPatient`** (master pasien) — `Sudah ada`, hanya untuk tabel terbaru:
`RegPatientEncounter.PatientId` (jalan), `MstPatient.FullName` (**Sensitif**), `MstPatient.MedicalRecordNumber`
(**Sensitif**). NIK, tanggal lahir, alamat, dan telepon **tidak dibaca**.

**`MstProcedure`** (master data) — `Sudah ada`: `LabDiscipline` (disiplin jatuhan) dan `ProcedureName` (nama bagi
pesanan lama).

## 23. Amandemen 2026-10-20 — Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`): nol tabel, nol kolom, satu index

Menurunkan `02-backend-architecture.md` bagian 32. **Nol tabel baru, nol kolom baru.** Kedua laporan membaca tabel yang
sudah ada; yang didokumentasikan di sini hanya kolom kunci yang dipakai aturan laporan (kamus bertingkat, tabel
`Sudah ada`).

### 23.1 Index yang diusulkan

| Tabel | Index | Kolom | Unique | Alasan | Status |
|---|---|---|:---:|---|---|
| `public.LabTransitionHistory` | `IX_LabTransitionHistory_Action_OccurredAt` | `Action`, `OccurredAt` | Tidak | Laporan Pembatalan menyaring aksi `Order.Cancel`/`Examination.Cancel` dalam rentang waktu | **Usulan** — `02-backend-architecture.md` 32.10 no. 3 |

### 23.2 Kolom yang dibaca kedua laporan

| Tabel (pemilik) | Kolom | Dipakai untuk | Sensitif |
|---|---|---|:---:|
| `LabTransitionHistory` (Lab) — `Models/LabTransitionHistory.cs` | `Id` (PK), `LabOrderId` (FK), `LabExaminationId` (FK, kosong bagi baris order), `Action`, `FromStatus`, `ToStatus`, `ReasonNote`, `ActorUserId`, `OccurredAt` | Satu baris per peristiwa (`INV-58`); *Alasan tidak dicatat* bila `ReasonNote` kosong; *Sudah layak tagih* bila `FromStatus` = `ChargeEligible` | `ReasonNote` **Ya** — dapat menyebut kondisi pasien; tidak boleh masuk log |
| `LabOrder` (Lab) | `Id`, `OrderNumber`, `OrderStatus`, `Discipline`, `EncounterId` (FK), `RequestedAt`, `CreateDateTime` | Waktu diminta, status, disiplin, kunjungan | Tidak |
| `LabExamination` (Lab) | `Id`, `LabOrderId`, `ProcedureId`, `ProcedureNameSnapshot`, `ExaminationStatus` | Hitung pemeriksaan (`INV-59`); nama pada detail | Tidak |
| `LabOrderedProcedure` (Lab) | `LabOrderId`, `ProcedureId`, `OrderedStatus` | Permintaan belum masuk wadah (`LAB-DC-065`) | Tidak |
| `LabSpecimen` (Lab) | `Id`, `LabOrderId`, `SpecimenBarcode`, `SpecimenStatus` | Detail baris order | Tidak |
| `RegPatientEncounter` (Registrasi) | `Id`, `PatientId`, `ServiceUnitId` (wajib), `EncounterType` | Pengelompokan dan kolom unit | Tidak |
| `MstServiceUnit` (Master Data) | `Id`, `ServiceUnitName`, `IsActive` | Nama unit; pilihan penyaring | Tidak |
| `MstPatient` (data induk pasien) | `Id`, `MedicalRecordNumber`, `FullName` | Kolom No. RM dan nama — **Laporan Pembatalan saja** | **Ya** — tidak disalin, tidak masuk log, tidak dipakai sebagai contoh berisi data asli |
| `Users` (Platform) | `Id`, `DisplayName` (cadangan `UserName`/`Email`/`UserCode`) | Nama pembatal | Tidak |

## 24. Amandemen 2026-11-25 — Penjadwalan ulang pemeriksaan (`S20-1`): satu kolom, satu tabel, dua index

Menurunkan `02-backend-architecture.md` bagian 33 (`draft`). **`LabOrder` Diperbarui** (satu kolom) dan **`LabOrderReschedule`
Baru**. Kamus bertingkat: kedua tabel itu ditulis lengkap; tabel `Sudah ada` hanya kolom kunci yang dipakai aturan jadwal
ulang. Seluruh tabel mewarisi `IdentityModel` (kepala dokumen).

### 24.1 ERD bagian ini

```mermaid
erDiagram
    LabOrder ||--o{ LabOrderReschedule : "riwayat jadwal ulang"
    LabOrder ||--o{ LabSpecimen : "wadah"
    LabOrder ||--|{ LabOrderedProcedure : "permintaan"
    LabOrder ||--o{ LabExamination : "pemeriksaan"
    RegPatientEncounter ||--o{ LabOrder : "kunjungan (baca status)"
    McuOrderComponent }o--o| LabOrder : "tautan MCU (baca)"
    LabOrder {
        uuid Id PK
        uuid EncounterId FK
        int OrderStatus
        int StatusBeforeHold "nullable"
        date PlannedDate "BARU, NOT NULL"
        int Version "token konkurensi"
    }
    LabOrderReschedule {
        uuid Id PK
        uuid LabOrderId FK "Restrict"
        date PreviousPlannedDate
        date NewPlannedDate
        varchar Reason "1000"
        uuid ActorUserId
        timestamptz OccurredAt
    }
```

| Entity | Status | Owner |
|---|---|---|
| `LabOrder` | **Extend** (Diperbarui) | Laboratorium |
| `LabOrderReschedule` | **New** (Baru) | Laboratorium |
| `LabSpecimen`, `LabOrderedProcedure`, `LabExamination` | Existing | Laboratorium |
| `RegPatientEncounter` | Existing — baca | Registrasi |
| `McuOrderComponent` | Existing — baca | MCU |

### 24.2 `public.LabOrder` — Diperbarui

Model: `Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs`. Configuration:
`Repositories/Configurations/HealthServices/LabOrderConfiguration.cs`. **Hanya kolom yang berubah:**

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `PlannedDate` | `date` (`DateOnly`) | **Ya** | **Tanpa** bawaan basis data — diisi aplikasi: `plannedDate` permintaan atau hari ini WIB | ≥ hari ini WIB saat pesanan lahir (`VAL-166`) dan saat jadwal ulang (`VAL-157`); **tidak** dibatasi atas | Tidak | Tanggal rencana pemeriksaan (`LAB-DC-066`). Tanggal murni — bukan waktu tengah malam UTC |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabOrder_PlannedDate` | `PlannedDate` | Tidak | Daftar pantau `dateCategory=PlannedDate` dan `includeOverdue` |

**Isi data lama** (migration langkah 2): `PlannedDate = (COALESCE(RequestedAt, CreateDateTime) AT TIME ZONE 'Asia/Jakarta')::date`.
*Contoh:* diminta `2026-10-08 18:30 UTC` → `2026-10-09`.

### 24.3 `public.LabOrderReschedule` — Baru

Model: `Areas/HealthServices/LaboratoryManagement/Models/LabOrderReschedule.cs`.
Configuration: `Repositories/Configurations/HealthServices/LaboratoryManagement/LabOrderRescheduleConfiguration.cs`.
Satu baris per jadwal ulang **yang berhasil**; tidak pernah diubah; tidak dihapus (penghapusan lunak `IsDelete` tidak dipakai
alur mana pun).

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | Identitas peristiwa |
| `LabOrderId` | `uuid` | Ya | — | FK → `LabOrder.Id`, `DeleteBehavior.Restrict` | Tidak | Pesanan yang dipindah |
| `PreviousPlannedDate` | `date` | Ya | — | Sama dengan `LabOrder.PlannedDate` sebelum tulis | Tidak | Tanggal lama |
| `NewPlannedDate` | `date` | Ya | — | ≥ hari ini WIB; ≠ `PreviousPlannedDate` | Tidak | Tanggal baru |
| `Reason` | `varchar(1000)` | Ya | — | Tidak kosong sesudah *trim* (`VAL-159`) | **Ya** — dapat menyebut kondisi pasien; **tidak** masuk log, **tidak** dikirim ke kiosk | Alasan jadwal ulang |
| `ActorUserId` | `uuid` | Ya | Pengguna terautentikasi | Tidak diterima dari permintaan | Tidak | Pelaku |
| `OccurredAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` saat simpan | UTC | Tidak | Waktu jadwal ulang |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabOrderReschedule_LabOrderId_OccurredAt` | `LabOrderId`, `OccurredAt` | Tidak | Riwayat per pesanan terbaru di atas; `rescheduleCount` |

**Contoh baris** (data samaran): `LabOrderId` = pesanan `LAB-RSMMC-900031`; `PreviousPlannedDate` `2026-12-02`;
`NewPlannedDate` `2026-12-03`; `Reason` *pasien belum puasa*; `OccurredAt` `2026-12-02 00:40 UTC` (07.40 WIB).

### 24.4 Kolom yang dibaca aturan kelayakan (tabel `Sudah ada`)

| Tabel (pemilik) | Kolom | Dipakai untuk | Sensitif |
|---|---|---|:---:|
| `LabOrder` (Lab) | `OrderStatus`, `StatusBeforeHold`, `Version`, `EncounterId` | `VAL-160`, `VAL-165`, `VAL-162` | Tidak |
| `LabSpecimen` (Lab) — `Models/LabSpecimen.cs` | `LabOrderId`, `SpecimenStatus`, `StatusBeforeHold`, `IsDelete` | `VAL-161` | Tidak |
| `LabOrderedProcedure` (Lab) | `LabOrderId`, `Urgency`, `OrderedStatus` | `VAL-163` (CITO permintaan) | Tidak |
| `LabExamination` (Lab) | `LabOrderId`, `Urgency`, `ExaminationStatus` | `VAL-163` (CITO pemeriksaan) | Tidak |
| `RegPatientEncounter` (Registrasi) | `Id`, `EncounterStatus` | `VAL-162` | Tidak |
| `McuOrderComponent` (MCU) — `MedicalCheckupManagement/Models/McuOrderComponent.cs` | `LabOrderId`, `IsDelete` | `VAL-164` | Tidak |
| `Users` (Platform) | `Id`, `DisplayName` (cadangan `UserName`/`Email`/`UserCode`) | `actorName` riwayat | Tidak |

## 25. Amandemen 2026-11-27 — Penyerahan hasil kepada pasien (`S17-1`): enam tabel baru, nol kolom pada tabel lama

Menurunkan `02-backend-architecture.md` bagian 34 (`draft`) dan `LAB-DA-001` A10 (`AGG-LAB-04`). Keenam tabel **Baru**
ditulis lengkap; tabel `Sudah ada` hanya kolom kunci yang dipakai aturan penyerahan. Seluruh tabel mewarisi
`IdentityModel` (kepala dokumen). Penghapusan bersifat penandaan, sehingga **setiap index unik wajib tersaring**
`WHERE "IsDelete" = false` (pelajaran `LAB-CONFLICT-005`).

### 25.0 ERD bagian ini

**Diagram 1 — aggregate `AGG-LAB-04` Dokumen Hasil untuk Pasien.**

```mermaid
erDiagram
    LabOrder ||--o| LabPatientResultDocument : "dokumen hasil pasien"
    LabPatientResultDocument ||--|{ LabPatientResultVersion : "versi"
    LabPatientResultVersion ||--o{ LabPatientResultApproval : "persetujuan kedua"
    LabPatientResultVersion ||--o{ LabPatientResultDelivery : "catatan kirim"
    LabPatientResultDocument ||--o{ LabPatientResultDelivery : "catatan kirim"
    LabPatientResultDocument {
        uuid Id PK
        uuid LabOrderId FK "unik tersaring, Restrict"
        int Discipline
        int CurrentVersionNumber
        int Version "token konkurensi"
    }
    LabPatientResultVersion {
        uuid Id PK
        uuid DocumentId FK "Restrict"
        int VersionNumber "unik per dokumen"
        varchar DocumentNumber "60"
        int Status
        timestamptz IssuedAt
        varchar VerificationToken "64, unik"
        timestamptz TokenRevokedAt "nullable"
        varchar StoragePath "500"
        char FileSha256 "64"
    }
    LabPatientResultApproval {
        uuid Id PK
        uuid VersionId FK "Restrict"
        int Decision
        varchar Reason "1000, nullable"
        uuid DecidedByUserId FK
        timestamptz DecidedAt
    }
    LabPatientResultDelivery {
        uuid Id PK
        uuid DocumentId FK "Restrict"
        uuid VersionId FK "Restrict"
        int Outcome
        int FailureReason "nullable"
        varchar DestinationSnapshot "20, sensitif"
        uuid RecordedByUserId FK
        uuid ClientRequestId "unik"
    }
```

**Diagram 2 — setelan Laboratorium.**

```mermaid
erDiagram
    MstProcedure ||--o| LabSensitiveProcedure : "ditandai sensitif (baca)"
    LabPatientDeliveryActivation {
        uuid Id PK
        int Discipline
        bool Enabled
        varchar Reason "500"
        bool SensitiveListConfirmed
        uuid ChangedByUserId FK
        timestamptz ChangedAt
    }
    LabSensitiveProcedure {
        uuid Id PK
        uuid ProcedureId FK "unik tersaring, Restrict"
        varchar Note "500, nullable"
        varchar RemovalReason "500, nullable"
    }
```

| Entity | Status | Owner |
|---|---|---|
| `LabPatientResultDocument`, `LabPatientResultVersion`, `LabPatientResultApproval`, `LabPatientResultDelivery` | **New** (Baru) | Laboratorium — `AGG-LAB-04` |
| `LabPatientDeliveryActivation`, `LabSensitiveProcedure` | **New** (Baru) | Laboratorium — setelan |
| `LabOrder`, `LabExamination`, `LabDisciplineSetting` | Existing — baca | Laboratorium |
| `MstPatient` | Existing — baca | Manajemen Pasien |
| `MstProcedure` | Existing — baca | Master Data |

### 25.1 `public.LabPatientResultDocument` — Baru

Model: `Areas/HealthServices/LaboratoryManagement/Models/LabPatientResultDocument.cs`. Configuration:
`Repositories/Configurations/HealthServices/LaboratoryManagement/LabPatientResultDocumentConfiguration.cs`.

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `LabOrderId` | `uuid` | Ya | — | FK → `LabOrder.Id` `Restrict`; satu per order (`INV-70`) | Tidak | Order pemilik dokumen |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | Disalin dari order saat terbit; hanya PK (1) atau Mikrobiologi (3) (`LAB-DEC-288`) | Tidak | Kunci aktivasi tanpa join |
| `CurrentVersionNumber` | `integer` | Ya | `1` | ≥ 1; = nomor versi `Current` | Tidak | Pembacaan versi berlaku tanpa sub-kueri |
| `Version` | `integer` | Ya | `0` | Token konkurensi (`IsConcurrencyToken`) | Tidak | Menjaga pergantian versi kelak |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabPatientResultDocument_LabOrderId` | `LabOrderId` | **Ya**, tersaring `IsDelete = false` | `INV-70`; terbit ganda |

### 25.2 `public.LabPatientResultVersion` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `DocumentId` | `uuid` | Ya | — | FK → `LabPatientResultDocument.Id` `Restrict` | Tidak | — |
| `VersionNumber` | `integer` | Ya | — | ≥ 1, berurutan per dokumen | Tidak | — |
| `DocumentNumber` | `varchar(60)` | Ya | — | `{nomor cetak}-V{n}`, cadangan `{OrderNumber}-V{n}` (34.10 no. 7) | Tidak | Nomor tercetak, mis. `PK-26-000123-V1` |
| `Status` | `integer` (`LabPatientResultVersionStatus`) | Ya | — | `Current`/`Superseded` | Tidak | `INV-72` |
| `IssuedAt` | `timestamptz` | Ya | — | UTC | Tidak | Waktu terbit sebenarnya |
| `SupersededAt` | `timestamptz` | Tidak | `null` | Terisi bersama `Status = Superseded` | Tidak | — |
| `VerificationToken` | `varchar(64)` | Ya | — | 32 byte acak, base64url; tidak pernah dicatat log | **Ya** — rahasia akses | Isi QR (`INV-79`) |
| `TokenRevokedAt` | `timestamptz` | Tidak | `null` | Terisi saat versi digantikan | Tidak | — |
| `StoragePath` | `varchar(500)` | Ya | — | Relatif terhadap `FileStorage:PrivateRootPath`; tanpa nama pasien | Tidak | `lab-patient-results/2026/12/{guid}.pdf` |
| `FileSha256` | `char(64)` | Ya | — | Heksadesimal huruf kecil | Tidak | Keutuhan berkas |
| `FileSizeBytes` | `bigint` | Ya | — | > 0 | Tidak | — |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabPatientResultVersion_DocumentId_VersionNumber` | `DocumentId`, `VersionNumber` | **Ya**, tersaring | `INV-70` |
| `IX_LabPatientResultVersion_VerificationToken` | `VerificationToken` | **Ya**, tersaring | Halaman verifikasi kelak (`S17-2`) |

### 25.3 `public.LabPatientResultApproval` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `VersionId` | `uuid` | Ya | — | FK → `LabPatientResultVersion.Id` `Restrict` | Tidak | Persetujuan per versi (`INV-74`) |
| `Decision` | `integer` (`LabPatientResultApprovalDecision`) | Ya | — | `Approved`/`Rejected` (`VAL-175`, `VAL-177`) | Tidak | — |
| `Reason` | `varchar(1000)` | Bila `Rejected` | `null` | Di-*trim* | **Ya** — dapat menyebut kondisi klinis | Alasan |
| `DecidedByUserId` | `uuid` | Ya | — | FK → `AspNetUsers.Id` `Restrict`; **selalu orang** (13.7); bukan perilis order (`VAL-174`) | Tidak | — |
| `DecidedAt` | `timestamptz` | Ya | — | UTC | Tidak | — |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabPatientResultApproval_VersionId_DecidedAt` | `VersionId`, `DecidedAt` | Tidak | Keputusan terbaru per versi |

### 25.4 `public.LabPatientResultDelivery` — Baru (menggantikan rancangan `LabResultDelivery` bagian 13)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `DocumentId` | `uuid` | Ya | — | FK → `LabPatientResultDocument.Id` `Restrict` | Tidak | Hitung per order tanpa join versi |
| `VersionId` | `uuid` | Ya | — | FK → `LabPatientResultVersion.Id` `Restrict`; versi `Current` saat dicatat (`VAL-170`) | Tidak | — |
| `Channel` | `integer` (`LabPatientResultDeliveryChannel`) | Ya | — | Hanya `WhatsAppManual = 1` | Tidak | — |
| `Outcome` | `integer` (`LabPatientResultDeliveryOutcome`) | Ya | — | `Sent`/`Failed` (`VAL-171`) | Tidak | Hanya `Sent` menambah angka |
| `FailureReason` | `integer` (`LabPatientResultDeliveryFailureReason`) | Bila `Failed` | `null` | Dilarang bila `Sent` | Tidak | — |
| `FailureNote` | `varchar(500)` | Bila `Other` | `null` | Di-*trim* | **Ya** — teks bebas | Keterangan *Lainnya* |
| `DestinationSnapshot` | `varchar(20)` | Ya | — | Ternormalkan `628…`, 10–15 angka (`VAL-168`) | **Ya** | Nomor tujuan saat dikirim — tidak ikut berubah |
| `RecordedByUserId` | `uuid` | Ya | — | FK → `AspNetUsers.Id` `Restrict`; **selalu orang** | Tidak | — |
| `RecordedAt` | `timestamptz` | Ya | — | UTC | Tidak | — |
| `ClientRequestId` | `uuid` | Ya | — | ≠ GUID kosong (`VAL-172`) | Tidak | Penangkal klik ganda |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabPatientResultDelivery_DocumentId_Outcome` | `DocumentId`, `Outcome` | Tidak | Angka *Terkirim* per baris daftar (bagian 13.1) |
| `IX_LabPatientResultDelivery_ClientRequestId` | `ClientRequestId` | **Ya**, tersaring | `VAL-172` |

### 25.5 `public.LabPatientDeliveryActivation` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | PK (1) atau Mikrobiologi (3) (`VAL-178`) | Tidak | — |
| `Enabled` | `boolean` | Ya | — | ≠ keadaan kini (`VAL-178`) | Tidak | Keadaan sesudah perubahan |
| `Reason` | `varchar(500)` | Ya | — | Di-*trim*, tidak kosong | Tidak | Mis. rujukan konfirmasi `LAB-SIGN-002` |
| `SensitiveListConfirmed` | `boolean` | Ya | `false` | Wajib `true` bila `Enabled = true` | Tidak | Penegasan daftar sensitif |
| `ChangedByUserId` | `uuid` | Ya | — | FK → `AspNetUsers.Id` `Restrict` | Tidak | — |
| `ChangedAt` | `timestamptz` | Ya | — | UTC | Tidak | — |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabPatientDeliveryActivation_Discipline_ChangedAt` | `Discipline`, `ChangedAt` | Tidak | Keadaan kini = baris terbaru per disiplin |

Baris **tidak pernah diubah atau dihapus**. Tanpa baris = nonaktif.

### 25.6 `public.LabSensitiveProcedure` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `ProcedureId` | `uuid` | Ya | — | FK → `MstProcedure.Id` `Restrict` (`VAL-179`) | Tidak | Jenis pemeriksaan yang ditandai |
| `Note` | `varchar(500)` | Tidak | `null` | — | Tidak | Catatan Kepala Instalasi |
| `RemovalReason` | `varchar(500)` | Bila dicabut | `null` | Terisi bersama `IsDelete = true` | Tidak | Alasan pencabutan |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabSensitiveProcedure_ProcedureId` | `ProcedureId` | **Ya**, tersaring | Satu penanda aktif per pemeriksaan |

Penanda dibuat (`CreateBy`, `CreateDateTime`) dan dicabut (`IsDelete`, `DeleteBy`, `DeleteDateTime` + `RemovalReason`)
memakai kolom warisan `IdentityModel`; penandaan ulang = baris baru.

### 25.7 Tabel `Sudah ada` — kolom kunci yang dibaca

| Tabel | Kolom | Dipakai untuk | Model |
|---|---|---|---|
| `LabOrder` | `Id`, `OrderStatus`, `Discipline`, `LabReportNumber`, `OrderNumber`, `EncounterId` | Gerbang syarat 1–2, nomor dokumen, jalan ke pasien | `Models/LabOrder.cs` |
| `LabExamination` | `LabOrderId`, `ProcedureId`, `ExaminationStatus`, pelaku rilis | Isi dokumen, pemeriksaan sensitif, `VAL-174` | `Models/LabExamination.cs` |
| `LabDisciplineSetting` | `Discipline`, `ConsultantLabel`, `ConsultantName`, `StandingNote` | Kepala dokumen | `Models/LabDisciplineSetting.cs` |
| `MstPatient` | `WhatsAppNumber`, `BirthDate`, No. RM, nama | Nomor tujuan, sandi, isi | `PatientManagement/MasterData/Models/MstPatient.cs` |
| `MstProcedure` | `Id`, kode, nama | Daftar sensitif | Master Data |

## 26. Amandemen 2026-12-10 — Nilai kritis dan pelaporannya (`S5`): sebelas tabel baru, delapan belas kolom pada empat tabel lama

Menurunkan `02-backend-architecture.md` bagian 37 (`approved` 2026-12-10) dan `LAB-DA-001` A12 (`AGG-LAB-05`). Tabel **Baru** dan
kolom tambahan ditulis lengkap; seluruh tabel mewarisi `IdentityModel` (kepala dokumen); setiap index unik tersaring
`WHERE "IsDelete" = false`; setiap FK `Restrict`. Contoh di bawah memakai data samaran.

### 26.0 ERD bagian ini

**Diagram 1 — aggregate `AGG-LAB-05` Kejadian Kritis.**

```mermaid
erDiagram
    LabOrder ||--o{ LabCriticalEvent : "kejadian per pesanan"
    LabExamination ||--o| LabCriticalEvent : "sumber PK/MB"
    LabPathologyReport ||--o| LabCriticalEvent : "sumber PA"
    LabCriticalSlaVersion |o--o{ LabCriticalEvent : "setelan saat rilis"
    LabCriticalEvent ||--o{ LabCriticalEventLevel : "salinan tingkat"
    LabCriticalEvent ||--o{ LabCriticalNotificationAttempt : "percobaan"
    LabCriticalEvent ||--o| LabCriticalReadBackReport : "laporan baca ulang"
    LabCriticalReadBackReport ||--o{ LabCriticalReadBackAddendum : "catatan tambahan"
    LabCriticalEvent ||--o{ LabCriticalEscalation : "eskalasi"
    LabCriticalEvent {
        uuid Id PK
        uuid LabOrderId FK
        uuid LabExaminationId FK "unik tersaring, nullable"
        uuid LabPathologyReportId FK "unik tersaring, nullable"
        int Discipline
        timestamptz OpenedAt
        varchar CriticalSummarySnapshot "500, sensitif"
        uuid SlaVersionId FK "nullable"
        int Version "token"
    }
    LabCriticalEventLevel {
        uuid Id PK
        uuid LabCriticalEventId FK
        int LevelNumber "unik per kejadian"
        int DelayMinutes
        timestamptz DueAt
        text RecipientsSnapshot
    }
    LabCriticalNotificationAttempt {
        uuid Id PK
        uuid LabCriticalEventId FK
        int RecipientRole
        int LevelNumber "nullable"
        uuid RecipientUserId "nullable"
        int Channel
        int Outcome
        int AttemptCount
        varchar DedupKey "150, unik tersaring"
    }
    LabCriticalReadBackReport {
        uuid Id PK
        uuid LabCriticalEventId FK "unik"
        uuid ReporterUserId FK
        varchar RecipientNameSnapshot "200"
        timestamptz ReportedAt
        int Channel
        bool ReadBackConfirmed
        varchar ReadBackText "500, sensitif"
    }
    LabCriticalReadBackAddendum {
        uuid Id PK
        uuid ReadBackReportId FK
        varchar Content "1000, sensitif"
        varchar Reason "500"
    }
    LabCriticalEscalation {
        uuid Id PK
        uuid LabCriticalEventId FK
        int LevelNumber "unik per kejadian"
        timestamptz RecordedAt
    }
```

**Diagram 2 — nilai keselamatan berpengajuan.**

```mermaid
erDiagram
    LabCriticalSlaVersion ||--|{ LabCriticalSlaLevel : "tingkat"
    LabCriticalSlaLevel ||--|{ LabCriticalSlaRecipient : "penerima"
    LabPathologyReport ||--o{ LabPathologyReportCriticalCondition : "kondisi terpilih"
    LabPathologyCriticalCondition ||--o{ LabPathologyReportCriticalCondition : "dipilih"
    LabMicrobiologyCriticalRule |o--o{ LabMicrobiologyCriticalRule : "menggantikan"
    LabValueBound ||--o{ LabValueBoundChangeRequest : "pengajuan"
    LabValueBound ||--o{ LabValueBoundHistory : "riwayat"
    LabCriticalSlaVersion {
        uuid Id PK
        int Discipline
        int VersionNumber
        int RequestStatus
        int ChangeKind
        timestamptz EffectiveFrom "nullable"
        timestamptz EffectiveUntil "nullable"
    }
    LabCriticalSlaLevel {
        uuid Id PK
        uuid SlaVersionId FK
        int LevelNumber
        int DelayMinutes
    }
    LabCriticalSlaRecipient {
        uuid Id PK
        uuid SlaLevelId FK
        int RecipientKind
        uuid DepartmentId "nullable"
        uuid PositionId "nullable"
        uuid UserId "nullable"
    }
    LabPathologyCriticalCondition {
        uuid Id PK
        varchar ConditionCode "30"
        varchar Name "200"
        int RequestStatus
        timestamptz EffectiveUntil "nullable"
    }
    LabMicrobiologyCriticalRule {
        uuid Id PK
        int RequestStatus "baru"
        int ChangeKind "baru"
        uuid SupersedesRuleId FK "baru, nullable"
        timestamptz EffectiveFrom "baru"
    }
    LabValueBoundChangeRequest {
        uuid Id PK
        timestamptz EffectiveFrom "baru"
        timestamptz AppliedAt "baru"
    }
    LabValueBoundHistory {
        uuid Id PK
        timestamptz EffectiveAt "baru"
    }
```

| Entity | Status | Owner |
|---|---|---|
| `LabCriticalEvent`, `LabCriticalEventLevel`, `LabCriticalNotificationAttempt`, `LabCriticalReadBackReport`, `LabCriticalReadBackAddendum`, `LabCriticalEscalation` | **New** (Baru) | Laboratorium — `AGG-LAB-05` |
| `LabCriticalSlaVersion`, `LabCriticalSlaLevel`, `LabCriticalSlaRecipient`, `LabPathologyCriticalCondition`, `LabPathologyReportCriticalCondition` | **New** (Baru) | Laboratorium — nilai keselamatan |
| `LabExamination`, `LabValueBoundChangeRequest`, `LabValueBoundHistory`, `LabMicrobiologyCriticalRule` | **Extend** (Diperbarui) | Laboratorium |
| `LabOrder`, `LabPathologyReport`, `LabValueBound`, `LabValueOption`, `LabMicrobiologyIsolate`, `LabIsolateSusceptibility` | Existing — baca | Laboratorium |
| `HrdNotification` | Existing — tulis lewat service pemilik, baca `IsRead`/`ReadAt` | Human Resource |
| `InpEpisode`, `InpDoctorAssignment` | Existing — baca | Rawat Inap |
| `MstDoctor`, `AspNetUsers`, `ApplicationUserOrganization` | Existing — baca | Master / Identitas / HR |

### 26.1 `public.LabCriticalEvent` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `LabOrderId` | `uuid` | Ya | — | FK → `LabOrder.Id` | Tidak | Pesanan |
| `LabExaminationId` | `uuid` | Bila PK/MB | `null` | FK → `LabExamination.Id`; CHECK tepat satu sumber | Tidak | Sumber PK/MB |
| `LabPathologyReportId` | `uuid` | Bila PA | `null` | FK → `LabPathologyReport.Id` | Tidak | Sumber PA |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | Disalin dari pesanan | Tidak | Penyaring daftar pantau |
| `OpenedAt` | `timestamptz` | Ya | — | = waktu rilis | Tidak | Awal jam batas waktu |
| `CriticalSummarySnapshot` | `varchar(500)` | Ya | — | Dibekukan saat rilis | **Ya** — nilai klinis | *"Kalium 7,2 mmol/L — di atas batas kritis 6,5"* |
| `SlaVersionId` | `uuid` | Tidak | `null` | FK → `LabCriticalSlaVersion.Id`; kosong = *tanpa batas waktu* | Tidak | `INV-91` |
| `Version` | `integer` | Ya | `0` | Token konkurensi | Tidak | Mengunci laporan vs eskalasi |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabCriticalEvent_LabExaminationId` | `LabExaminationId` | **Ya**, tersaring `IS NOT NULL` | `INV-89` |
| `IX_LabCriticalEvent_LabPathologyReportId` | `LabPathologyReportId` | **Ya**, tersaring `IS NOT NULL` | `INV-89` |
| `IX_LabCriticalEvent_LabOrderId` | `LabOrderId` | Tidak | Penjaga order, per pesanan |
| `IX_LabCriticalEvent_Discipline_OpenedAt` | `Discipline`, `OpenedAt` | Tidak | Daftar pantau |
| `CK_LabCriticalEvent_OneSource` | `num_nonnulls("LabExaminationId", "LabPathologyReportId") = 1` | — | Satu sumber |

### 26.2 `public.LabCriticalEventLevel` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | — | PK | Tidak | — |
| `LabCriticalEventId` | `uuid` | Ya | — | FK | Tidak | — |
| `LevelNumber` | `integer` | Ya | — | 1..5; unik per kejadian | Tidak | — |
| `DelayMinutes` | `integer` | Ya | — | 1..1440 | Tidak | Menit dari tingkat sebelumnya |
| `DueAt` | `timestamptz` | Ya | — | `OpenedAt` + jumlah menit 1..*n* | Tidak | Batas waktu tingkat |
| `RecipientsSnapshot` | `text` (JSON) | Ya | — | `[{kind, departmentId, positionId, userId, name}]` | Tidak | Salinan penerima setelan |

Index: unik `(LabCriticalEventId, LevelNumber)`; `DueAt`.

### 26.3 `public.LabCriticalNotificationAttempt` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | — | PK | Tidak | — |
| `LabCriticalEventId` | `uuid` | Ya | — | FK | Tidak | — |
| `RecipientRole` | `integer` (`LabCriticalRecipientRole`) | Ya | — | — | Tidak | Dokter pemesan / DPJP / tingkat / WhatsApp manual |
| `LevelNumber` | `integer` | Bila tingkat | `null` | — | Tidak | — |
| `RecipientUserId` | `uuid` | Tidak | `null` | Tanpa FK (`REG-ACTOR-FK`) | Tidak | Akun penerima |
| `RecipientDoctorId` | `uuid` | Tidak | `null` | FK → `MstDoctor.Id` | Tidak | — |
| `RecipientNameSnapshot` | `varchar(200)` | Ya | — | — | Tidak | Nama atau nama jabatan |
| `Channel` | `integer` | Ya | — | `InApp`/`WhatsAppManual` | Tidak | — |
| `Outcome` | `integer` | Ya | `0` | `Pending`, `Sent`, `NoAccount`, `Failed`, `GaveUp` | Tidak | — |
| `AttemptCount` | `integer` | Ya | `0` | ≤ 5 | Tidak | — |
| `LastAttemptAt`, `NextAttemptAt` | `timestamptz` | Tidak | `null` | — | Tidak | Jadwal kirim ulang |
| `FailureCode` | `varchar(60)` | Tidak | `null` | Kode, tanpa isi pesan | Tidak | — |
| `HrdNotificationId` | `uuid` | Tidak | `null` | Tanpa FK lintas modul | Tidak | Membaca tanda *dibaca* |
| `WhatsAppNumberSnapshot` | `varchar(30)` | Tidak | `null` | Hanya saluran WhatsApp | **Ya** — kontak | — |
| `RecordedByUserId` | `uuid` | Tidak | `null` | Petugas WhatsApp manual | Tidak | — |
| `Note` | `varchar(200)` | Tidak | `null` | Tanpa data klinis | Tidak | — |
| `DedupKey` | `varchar(150)` | Bila `InApp` | `null` | `{eventId}:{role}:{level}:{userId}` | Tidak | Satu (kejadian, penerima, tingkat) |

Index: unik tersaring `DedupKey IS NOT NULL`; `(Channel, Outcome, NextAttemptAt)` untuk pekerja.

### 26.4 `public.LabCriticalReadBackReport` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | — | PK | Tidak | — |
| `LabCriticalEventId` | `uuid` | Ya | — | FK; **unik** (`INV-93`) | Tidak | — |
| `ReporterUserId` | `uuid` | Ya | — | = akun login | Tidak | Pelapor |
| `ReporterNameSnapshot` | `varchar(200)` | Ya | — | — | Tidak | — |
| `ReporterPositionNameSnapshot` | `varchar(200)` | Tidak | `null` | — | Tidak | — |
| `RecipientDoctorId` | `uuid` | Tidak | `null` | FK → `MstDoctor.Id` | Tidak | Penerima terpilih |
| `RecipientUserId` | `uuid` | Tidak | `null` | Tanpa FK | Tidak | Penerima pengguna |
| `RecipientNameSnapshot` | `varchar(200)` | Ya | — | Disalin atau diketik | Tidak | — |
| `RecipientRoleText` | `varchar(100)` | Ya | — | — | Tidak | *DPJP*, *Perawat ruangan* |
| `ReportedAt` | `timestamptz` | Ya | — | `VAL-195` | Tidak | Waktu pelaporan |
| `RecordedAt` | `timestamptz` | Ya | — | Saat simpan | Tidak | = saat tuntas |
| `Channel` | `integer` (`LabCriticalReportChannel`) | Ya | — | — | Tidak | — |
| `ChannelNote` | `varchar(200)` | Bila `Other` | `null` | — | Tidak | — |
| `ReadBackConfirmed` | `boolean` | Ya | — | CHECK `= true` | Tidak | — |
| `ReadBackText` | `varchar(500)` | Ya | — | — | **Ya** — nilai klinis | *"K 7,2"* |
| `RecordingBatchId` | `uuid` | Tidak | `null` | Sama untuk laporan sekelompok | Tidak | 37.10 butir 5 |

### 26.5 `public.LabCriticalReadBackAddendum` — Baru

| Kolom | Tipe | Wajib | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|:---:|---|
| `Id` | `uuid` | Ya | PK | Tidak | — |
| `ReadBackReportId` | `uuid` | Ya | FK | Tidak | — |
| `Content` | `varchar(1000)` | Ya | — | **Ya** | *"waktu benar 00.05"* |
| `Reason` | `varchar(500)` | Ya | — | Tidak | — |
| `ActorUserId`, `ActorNameSnapshot` | `uuid`, `varchar(200)` | Ya | — | Tidak | — |
| `RecordedAt` | `timestamptz` | Ya | — | Tidak | — |

### 26.6 `public.LabCriticalEscalation` — Baru

| Kolom | Tipe | Wajib | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|:---:|---|
| `Id` | `uuid` | Ya | PK | Tidak | — |
| `LabCriticalEventId` | `uuid` | Ya | FK | Tidak | — |
| `LevelNumber` | `integer` | Ya | unik `(LabCriticalEventId, LevelNumber)` | Tidak | `INV-94` |
| `DueAt` | `timestamptz` | Ya | Disalin dari tingkat | Tidak | — |
| `RecordedAt` | `timestamptz` | Ya | — | Tidak | — |
| `RecipientsResolvedSnapshot` | `text` (JSON) | Ya | `[{userId, name}]` saat itu | Tidak | — |
| `RecipientCount` | `integer` | Ya | ≥ 0 | Tidak | 0 = jabatan tanpa pemegang |

### 26.7 Setelan batas waktu — `LabCriticalSlaVersion`, `LabCriticalSlaLevel`, `LabCriticalSlaRecipient` — Baru

| Tabel | Kolom khusus | Index / constraint |
|---|---|---|
| `LabCriticalSlaVersion` | `Discipline` `integer`; `VersionNumber` `integer` (berurutan per disiplin) + **pola pengajuan** 26.9 | Unik `(Discipline, VersionNumber)`; unik tersaring `Discipline` `WHERE "RequestStatus" = 1` |
| `LabCriticalSlaLevel` | `SlaVersionId` FK; `LevelNumber` 1..5; `DelayMinutes` 1..1440 | Unik `(SlaVersionId, LevelNumber)` |
| `LabCriticalSlaRecipient` | `SlaLevelId` FK; `RecipientKind` (`Position`/`User`); `DepartmentId`, `PositionId`, `UserId` (`uuid`, tanpa FK lintas modul); `NameSnapshot` `varchar(200)` | CHECK kecocokan jenis; unik tersaring `(SlaLevelId, RecipientKind, DepartmentId, PositionId, UserId)` |

### 26.8 Kondisi kritis PA — `LabPathologyCriticalCondition`, `LabPathologyReportCriticalCondition` — Baru

| Tabel | Kolom khusus | Index / constraint |
|---|---|---|
| `LabPathologyCriticalCondition` | `ConditionCode` `varchar(30)`; `Name` `varchar(200)`; `Description` `varchar(500)?`; `SupersedesConditionId` FK diri? + **pola pengajuan** 26.9 | Unik tersaring `SupersedesConditionId` `WHERE "RequestStatus" = 1`; index `ConditionCode` |
| `LabPathologyReportCriticalCondition` | `LabPathologyReportId` FK; `LabPathologyCriticalConditionId` FK (baris versi yang berlaku saat simpan) | Unik tersaring pasangan |

### 26.9 Pola pengajuan bersama (pada `LabCriticalSlaVersion`, `LabPathologyCriticalCondition`, tambahan `LabMicrobiologyCriticalRule`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif |
|---|---|:---:|---|---|:---:|
| `RequestStatus` | `integer` (`LabBoundChangeStatus`) | Ya | `1` `Submitted` | — | Tidak |
| `ChangeKind` | `integer` (`LabSafetyChangeKind`) | Ya | — | `Add`/`Replace`/`Retire` | Tidak |
| `Supersedes…Id` | `uuid` | Bila `Replace`/`Retire` | `null` | FK diri sendiri; baris berlaku | Tidak |
| `ProposalReason` | `varchar(500)` | Ya | — | `VAL-31` | Tidak |
| `ProposedByUserId`, `ProposedAt` | `uuid`, `timestamptz` | Ya | — | — | Tidak |
| `EffectiveFrom` | `timestamptz` | Tidak | `null` | ≥ sekarang − 1 menit (`VAL-190`) | Tidak |
| `EffectiveUntil` | `timestamptz` | Tidak | `null` | Diisi saat pengganti/pensiun disetujui | Tidak |
| `DecidedByUserId`, `DecidedAt` | `uuid`, `timestamptz` | Bila diputus | `null` | ≠ pengusul (`VAL-33`) | Tidak |
| `DecisionNote` | `varchar(500)` | Tidak | `null` | — | Tidak |
| `Version` | `integer` | Ya | `0` | Token | Tidak |

### 26.10 Kolom yang ditambahkan pada tabel lama

| Tabel | Kolom | Tipe | Wajib | Bawaan | Sensitif | Arti |
|---|---|---|:---:|---|:---:|---|
| `LabExamination` | `IsCritical` | `boolean` | Ya | `false` | Tidak | `LAB-DC-088` |
| | `CriticalSource` | `integer` (`LabCriticalFlagSource`) | Ya | `0` | Tidak | Dasar penanda |
| | `CriticalEvaluatedAt` | `timestamptz` | Tidak | `null` | Tidak | Saat simpan yang dinilai |
| `LabValueBoundChangeRequest` | `EffectiveFrom` | `timestamptz` | Tidak | `null` | Tidak | `LAB-DEC-335` |
| | `AppliedAt` | `timestamptz` | Tidak | `null` | Tidak | Disalin ke kolom batas |
| `LabValueBoundHistory` | `EffectiveAt` | `timestamptz` | Tidak | `null` (= `OccurredAt`) | Tidak | Index baru `(ValueBoundId, ChangedField, EffectiveAt)` |
| `LabMicrobiologyCriticalRule` | 12 kolom 26.9 (`SupersedesRuleId`) | — | — | Data lama 37.6 | Tidak | `IsActive` tidak lagi dibaca penilai |

## 27. Amandemen 2026-12-16 — Koreksi ganti nilai sesudah rilis (`S6-1`): empat tabel baru, empat kolom pada dua tabel lama

> **Status: `approved`** 2026-12-16 — disetujui Yoga Aji Pratama bersama `LAB-API-v1` `r55` (*"saya setujui lanjutkan"*).

Menurunkan `02-backend-architecture.md` bagian 38 dan `LAB-DA-001` rev 16 A13 (`AGG-LAB-06`, `LAB-DC-100`..`105`). Tabel
**Baru** dan kolom tambahan ditulis lengkap; seluruh tabel mewarisi `IdentityModel` (kepala dokumen); setiap index unik
tersaring `WHERE "IsDelete" = false`; setiap FK `Restrict`. Contoh di bawah memakai data samaran.

### 27.0 ERD bagian ini

**Diagram 1 — aggregate `AGG-LAB-06` Pengajuan Koreksi Hasil dan Versi Hasil.**

```mermaid
erDiagram
    LabOrder ||--o{ LabResultCorrectionRequest : "pengajuan per pesanan"
    LabExamination ||--o{ LabResultCorrectionRequest : "sasaran PK/MB"
    LabPathologyReport ||--o{ LabResultCorrectionRequest : "sasaran PA"
    LabResultCorrectionReason ||--o{ LabResultCorrectionRequest : "alasan"
    LabFourEyesExceptionReason |o--o{ LabResultCorrectionRequest : "alasan rangkap"
    LabResultCorrectionRequest ||--o{ LabResultCorrectionNotificationAttempt : "lonceng tidak kritis"
    LabExamination ||--o{ LabResultVersion : "versi PK/MB"
    LabPathologyReport ||--o{ LabResultVersion : "versi PA"
    LabResultCorrectionRequest |o--o| LabResultVersion : "melahirkan versi"
    LabResultCorrectionRequest {
        uuid Id PK
        uuid LabOrderId FK
        uuid LabExaminationId FK "nullable"
        uuid LabPathologyReportId FK "nullable"
        int Discipline
        int RequestStatus "unik tersaring Submitted per sasaran"
        int BaseVersionNumber
        text ProposedContentSnapshot "sensitif"
        uuid ReasonId FK
        uuid ProposedByUserId
        timestamptz ProposedAt
        uuid DecidedByUserId "nullable"
        timestamptz DecidedAt "nullable"
        bool IsSelfApproval
        int ResultingVersionNumber "nullable"
        int Version "token"
    }
    LabResultVersion {
        uuid Id PK
        uuid LabExaminationId FK "nullable"
        uuid LabPathologyReportId FK "nullable"
        int VersionNumber "unik per sasaran"
        int Status "unik tersaring Current per sasaran"
        int Origin
        text ContentSnapshot "sensitif"
        bool IsCritical
        timestamptz EffectiveAt
        uuid LabResultCorrectionRequestId FK "nullable"
    }
    LabResultCorrectionNotificationAttempt {
        uuid Id PK
        uuid LabResultCorrectionRequestId FK
        int RecipientRole
        uuid RecipientUserId "nullable"
        int Outcome
        int AttemptCount
        varchar DedupKey "150, unik tersaring"
    }
```

**Diagram 2 — aktivasi dan titik sentuh `S5`/`S17-1`.**

```mermaid
erDiagram
    LabResultCorrectionRequest |o--o{ LabCriticalEvent : "menutup — digantikan koreksi"
    LabResultCorrectionRequest |o--o{ LabPatientResultVersion : "memicu versi dokumen"
    LabResultCorrectionActivation {
        uuid Id PK
        int Discipline
        bool Enabled
        varchar Reason "500"
        bool ClinicalSignOffConfirmed
        varchar ClinicalSignOffReference "200, nullable"
        uuid ChangedByUserId
        timestamptz ChangedAt
    }
    LabCriticalEvent {
        uuid Id PK
        int ResultVersionNumber "baru, bawaan 1"
        timestamptz SupersededAt "baru, nullable"
        uuid SupersededByCorrectionRequestId FK "baru, nullable"
    }
    LabPatientResultVersion {
        uuid Id PK
        uuid LabResultCorrectionRequestId FK "baru, nullable"
    }
```

| Entity | Status | Owner |
|---|---|---|
| `LabResultCorrectionRequest`, `LabResultCorrectionNotificationAttempt` | **New** (Baru) | Laboratorium — `AGG-LAB-06` |
| `LabResultVersion` | **New** (Baru) | Laboratorium — anggota `AGG-LAB-01` |
| `LabResultCorrectionActivation` | **New** (Baru) | Laboratorium — setelan per disiplin |
| `LabCriticalEvent`, `LabPatientResultVersion` | **Extend** (Diperbarui) | Laboratorium |
| `LabExamination`, `LabMicrobiologyIsolate`, `LabIsolateSusceptibility`, `LabPathologyReport`, `LabPathologyReportValue`, `LabPathologyReportCriticalCondition` | Existing — tulis kolom yang ada saat disetujui, **nol kolom baru** | Laboratorium |
| `LabResultCorrectionReason`, `LabFourEyesExceptionReason`, `LabTransitionHistory` | Existing — baca / tulis baris | Laboratorium |
| `HrdNotification` | Existing — tulis lewat service pemilik | Human Resource |
| `WfpClinicalPrivilege` | Existing — baca lewat `LabClinicalPrivilegeResolver` | Human Resource — Credentialing |
| *Keterangan Revisi* (`LAB-DC-102`), *Daftar Koreksi Menunggu* (`LAB-DC-105`) | **Adapter/View** — diturunkan, tidak disimpan | Laboratorium |

### 27.1 `public.LabResultCorrectionRequest` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `LabOrderId` | `uuid` | Ya | — | FK → `LabOrder.Id`; disalin dari sasaran | Tidak | Penjaga order, gerbang |
| `LabExaminationId` | `uuid` | Bila PK/MB | `null` | FK → `LabExamination.Id`; CHECK tepat satu sasaran | Tidak | Sasaran PK/MB |
| `LabPathologyReportId` | `uuid` | Bila PA | `null` | FK → `LabPathologyReport.Id` | Tidak | Sasaran PA |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | Diturunkan dari sasaran | Tidak | Aktivasi, kode klinis, penyaring |
| `RequestStatus` | `integer` (`LabBoundChangeStatus`) | Ya | `1` `Submitted` | `Submitted`/`Approved`/`Rejected`/`Withdrawn`; terminal tidak berubah | Tidak | Lifecycle (`LAB-STATE-v1` 18) |
| `BaseVersionNumber` | `integer` | Ya | — | ≥ 1; = versi berlaku saat diajukan | Tidak | *Versi lama* (`LAB-DEC-348`) |
| `ProposedContentSnapshot` | `text` | Ya | — | JSON `LabResultContent` skema 1 (`api-contract.md` 50.3) | **Ya** — nilai klinis | Isi usulan lengkap |
| `ContentSchemaVersion` | `integer` | Ya | `1` | — | Tidak | Membaca JSON lama kelak |
| `ReasonId` | `uuid` | Ya | — | FK → `LabResultCorrectionReason.Id`; aktif saat diajukan | Tidak | `LAB-DEC-178` |
| `ReasonCodeSnapshot` | `varchar(50)` | Ya | — | Disalin | Tidak | Laporan kelak; `LabTransitionHistory.ReasonCode` |
| `ReasonNameSnapshot` | `varchar(200)` | Ya | — | Disalin | Tidak | Tampilan |
| `ReasonNote` | `varchar(500)` | Bila alasan menuntut | `null` | Wajib bila `RequiresNote` | **Ya** — dapat berisi keterangan klinis | *"Hemolisis, diulang dari sampel kedua"* |
| `ProposedByUserId` | `uuid` | Ya | — | Akun login; bukan dari body | Tidak | Pengaju |
| `ProposedByPositionId` | `uuid` | Tidak | `null` | Jabatan pada penunjukan | Tidak | Potret |
| `ProposedByPositionNameSnapshot` | `varchar(200)` | Tidak | `null` | — | Tidak | Potret |
| `ProposedByPrivilegeId` | `uuid` | Ya | — | Penunjukan `LAB-VAL-{disiplin}` berlaku | Tidak | `INV-104` |
| `ProposedAt` | `timestamptz` | Ya | — | UTC | Tidak | Lama menunggu |
| `DecidedByUserId` | `uuid` | Bila terminal | `null` | Penyetuju/penolak; pada `Withdrawn` = pengaju | Tidak | — |
| `DecidedByPositionId`, `DecidedByPositionNameSnapshot` | `uuid` / `varchar(200)` | Tidak | `null` | — | Tidak | Potret |
| `DecidedByPrivilegeId` | `uuid` | Bila `Approved`/`Rejected` | `null` | Penunjukan `LAB-REL-{disiplin}` berlaku | Tidak | `INV-104` |
| `DecidedAt` | `timestamptz` | Bila terminal | `null` | — | Tidak | Saat revisi (`LAB-DEC-347`) |
| `DecisionNote` | `varchar(500)` | Bila `Rejected` | `null` | Wajib saat menolak (`VAL-215`); opsional saat menarik | **Ya** | Alasan penolakan |
| `IsSelfApproval` | `boolean` | Ya | `false` | Hanya PK/MB; CHECK → alasan pengecualian terisi | Tidak | Rangkap (`LAB-DEC-346`) |
| `SelfApprovalExceptionReasonId` | `uuid` | Bila rangkap | `null` | FK → `LabFourEyesExceptionReason.Id`, aktif | Tidak | — |
| `SelfApprovalExceptionReasonNameSnapshot` | `varchar(200)` | Bila rangkap | `null` | Disalin | Tidak | — |
| `SelfApprovalExceptionNote` | `varchar(500)` | Bila alasan menuntut | `null` | — | **Ya** | — |
| `ResultingVersionNumber` | `integer` | Bila `Approved` | `null` | = `BaseVersionNumber + 1` | Tidak | *Versi baru* (`LAB-DEC-348`) |
| `Version` | `integer` | Ya | `0` | Token konkurensi | Tidak | Setujui/Tolak/Tarik serentak |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabResultCorrectionRequest_OpenPerExamination` | `LabExaminationId` | **Ya**, tersaring `RequestStatus = 1 AND LabExaminationId IS NOT NULL` | `INV-103` |
| `IX_LabResultCorrectionRequest_OpenPerReport` | `LabPathologyReportId` | **Ya**, tersaring `RequestStatus = 1 AND LabPathologyReportId IS NOT NULL` | `INV-103` |
| `IX_LabResultCorrectionRequest_LabOrderId` | `LabOrderId` | Tidak | Gerbang, penjaga order, riwayat per order |
| `IX_LabResultCorrectionRequest_Queue` | `Discipline`, `RequestStatus`, `ProposedAt` | Tidak | Daftar *Koreksi Menunggu*, kartu Beranda |
| `IX_LabResultCorrectionRequest_Decided` | `RequestStatus`, `DecidedAt` | Tidak | Kueri per rentang tanggal (`AC-424`) |
| `CK_LabResultCorrectionRequest_OneTarget` | `num_nonnulls("LabExaminationId", "LabPathologyReportId") = 1` | — | Satu sasaran |
| `CK_LabResultCorrectionRequest_SelfApproval` | `NOT "IsSelfApproval" OR "SelfApprovalExceptionReasonId" IS NOT NULL` | — | `LAB-DEC-346` |

**Contoh (samaran).** Pengajuan atas Kalium order `LAB-RSMMC-000041`: `BaseVersionNumber = 1`, alasan `SALAH-KETIK`,
isi usulan `{"schema":1,"clinicalPathology":{"resultNumeric":4.2,…}}`, `Submitted`. Disetujui orang kedua 10.15 →
`Approved`, `ResultingVersionNumber = 2`, `IsSelfApproval = false`.

### 27.2 `public.LabResultVersion` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `LabOrderId` | `uuid` | Ya | — | FK → `LabOrder.Id` | Tidak | Riwayat per order |
| `LabExaminationId` | `uuid` | Bila PK/MB | `null` | FK; CHECK tepat satu sasaran | Tidak | — |
| `LabPathologyReportId` | `uuid` | Bila PA | `null` | FK | Tidak | — |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | — | Tidak | — |
| `VersionNumber` | `integer` | Ya | — | ≥ 1; berurut tanpa lompatan | Tidak | `INV-107` |
| `Status` | `integer` (`LabResultVersionStatus`) | Ya | `1` `Current` | `Current` → `Superseded` satu arah | Tidak | — |
| `Origin` | `integer` (`LabResultVersionOrigin`) | Ya | — | `FirstRelease` hanya untuk versi 1 | Tidak | — |
| `ContentSnapshot` | `text` | Ya | — | JSON `LabResultContent` skema 1 | **Ya** — nilai klinis | Isi beku |
| `ContentSchemaVersion` | `integer` | Ya | `1` | — | Tidak | — |
| `IsCritical` | `boolean` | Ya | `false` | Hasil penilai saat versi berlaku | Tidak | `LAB-DC-088` per versi |
| `CriticalSource` | `integer` (`LabCriticalFlagSource`) | Ya | `0` | PA selalu `None` (kritis dari tingkat temuan) | Tidak | — |
| `CriticalEvaluatedAt` | `timestamptz` | Tidak | `null` | Versi koreksi = saat persetujuan | Tidak | Dasar penilaian ulang per baris MB |
| `EffectiveAt` | `timestamptz` | Ya | — | Versi 1 = `ReleasedAt`; versi ≥ 2 = `DecidedAt` pengajuan | Tidak | *Hasil revisi* + tanggal (`LAB-DEC-351`) |
| `ApprovedByUserId` | `uuid` | Ya | — | Versi 1 = perilis; ≥ 2 = penyetuju koreksi | Tidak | — |
| `LabResultCorrectionRequestId` | `uuid` | Bila `Correction` | `null` | FK → `LabResultCorrectionRequest.Id` | Tidak | Jejak asal |
| `SupersededAt` | `timestamptz` | Bila `Superseded` | `null` | — | Tidak | — |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabResultVersion_Examination_Number` | `LabExaminationId`, `VersionNumber` | **Ya**, tersaring `LabExaminationId IS NOT NULL` | `INV-107` |
| `IX_LabResultVersion_Report_Number` | `LabPathologyReportId`, `VersionNumber` | **Ya**, tersaring `LabPathologyReportId IS NOT NULL` | `INV-107` |
| `IX_LabResultVersion_CurrentPerExamination` | `LabExaminationId` | **Ya**, tersaring `Status = 1 AND LabExaminationId IS NOT NULL` | Tepat satu berlaku |
| `IX_LabResultVersion_CurrentPerReport` | `LabPathologyReportId` | **Ya**, tersaring `Status = 1 AND LabPathologyReportId IS NOT NULL` | Tepat satu berlaku |
| `IX_LabResultVersion_LabOrderId` | `LabOrderId` | Tidak | Gerbang (`DocumentNotReady`), isi PDF, rekam medis |
| `CK_LabResultVersion_OneTarget` | `num_nonnulls(...) = 1` | — | — |
| `CK_LabResultVersion_Origin` | `("Origin" = 1 AND "VersionNumber" = 1 AND "LabResultCorrectionRequestId" IS NULL) OR ("Origin" = 2 AND "VersionNumber" >= 2 AND "LabResultCorrectionRequestId" IS NOT NULL)` | — | Asal versi konsisten |

**Hasil yang tidak pernah dikoreksi tidak punya baris di sini** (`ARCH-GAP-LAB-37`); pembaca memperlakukannya sebagai
*versi 1, tidak pernah dikoreksi*.

### 27.3 `public.LabResultCorrectionActivation` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `Discipline` | `integer` (`LabDiscipline`) | Ya | — | PK, MB, PA | Tidak | — |
| `Enabled` | `boolean` | Ya | — | Harus berbeda dari keadaan terakhir (`VAL-219`) | Tidak | Keadaan sesudah perubahan |
| `Reason` | `varchar(500)` | Ya | — | Wajib | Tidak | Jejak keputusan |
| `ClinicalSignOffConfirmed` | `boolean` | Ya | `false` | PK/MB + `Enabled` → wajib `true` (CHECK + `VAL-219`) | Tidak | `LAB-SIGN-002` sudah diteken (`LAB-DEC-350`) |
| `ClinicalSignOffReference` | `varchar(200)` | Bila dikonfirmasi | `null` | Mis. nomor/tanggal dokumen teken | Tidak | Rujukan audit |
| `ChangedByUserId` | `uuid` | Ya | — | Akun login | Tidak | — |
| `ChangedAt` | `timestamptz` | Ya | — | — | Tidak | Baris terbaru per disiplin = keadaan berlaku |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabResultCorrectionActivation_Discipline_ChangedAt` | `Discipline`, `ChangedAt` | Tidak | Keadaan berlaku dan riwayat |
| `CK_LabResultCorrectionActivation_SignOff` | `NOT ("Enabled" AND "Discipline" IN (1, 3)) OR "ClinicalSignOffConfirmed"` | — | `LAB-DEC-350` (1 = PK, 3 = MB) |

### 27.4 `public.LabResultCorrectionNotificationAttempt` — Baru

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Sensitif | Arti |
|---|---|:---:|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `LabResultCorrectionRequestId` | `uuid` | Ya | — | FK; hanya pengajuan `Approved` yang versi barunya tidak kritis | Tidak | — |
| `RecipientRole` | `integer` (`LabCriticalRecipientRole`) | Ya | — | `OrderingDoctor`, `Dpjp` | Tidak | — |
| `RecipientUserId` | `uuid` | Tidak | `null` | Kosong → `NoAccount` | Tidak | — |
| `RecipientDoctorId` | `uuid` | Tidak | `null` | FK → `MstDoctor.Id` | Tidak | — |
| `RecipientNameSnapshot` | `varchar(200)` | Ya | — | — | Tidak | Tampilan riwayat |
| `Outcome` | `integer` (`LabCriticalNotificationOutcome`) | Ya | `0` `Pending` | `Pending`/`Sent`/`NoAccount`/`Failed`/`GaveUp` | Tidak | — |
| `AttemptCount` | `integer` | Ya | `0` | ≤ 5 | Tidak | — |
| `LastAttemptAt`, `NextAttemptAt` | `timestamptz` | Tidak | `null` | Jeda 1, 2, 4, 8 menit | Tidak | — |
| `FailureCode` | `varchar(100)` | Tidak | `null` | — | Tidak | — |
| `HrdNotificationId` | `uuid` | Tidak | `null` | Tanpa FK (milik HR) | Tidak | Tanda dibaca |
| `DedupKey` | `varchar(150)` | Tidak | `null` | `LAB-CORR:{Id}` | Tidak | Kirim ulang tidak menggandakan |

| Index | Kolom | Unique | Alasan |
|---|---|:---:|---|
| `IX_LabResultCorrectionNotificationAttempt_DedupKey` | `DedupKey` | **Ya**, tersaring `IS NOT NULL` | Pola `INV-96` |
| `IX_LabResultCorrectionNotificationAttempt_PerRecipient` | `LabResultCorrectionRequestId`, `RecipientUserId` | **Ya**, tersaring `RecipientUserId IS NOT NULL` | Satu lonceng per akun |
| `IX_LabResultCorrectionNotificationAttempt_Due` | `Outcome`, `NextAttemptAt` | Tidak | Pekerja |

### 27.5 Kolom tambahan pada tabel yang ada

| Tabel | Kolom | Tipe | Wajib | Bawaan | Sensitif | Keterangan |
|---|---|---|:---:|---|:---:|---|
| `LabCriticalEvent` | `ResultVersionNumber` | `integer` | Ya | `1` | Tidak | Versi hasil sumber; data lama terisi `1` lewat bawaan |
| | `SupersededAt` | `timestamptz` | Tidak | `null` | Tidak | Ditutup *digantikan koreksi* |
| | `SupersededByCorrectionRequestId` | `uuid` | Tidak | `null` | Tidak | FK → `LabResultCorrectionRequest.Id`; CHECK `CK_LabCriticalEvent_Superseded`: keduanya kosong atau keduanya terisi |
| `LabPatientResultVersion` | `LabResultCorrectionRequestId` | `uuid` | Tidak | `null` | Tidak | FK → `LabResultCorrectionRequest.Id`; koreksi pemicu versi dokumen |

| Index diganti | Lama | Baru | Alasan |
|---|---|---|---|
| `LabCriticalEvent` sumber PK/MB | Unik `LabExaminationId` | Unik `(LabExaminationId, ResultVersionNumber)` tersaring `IS NOT NULL` | `INV-110` mengamandemen `INV-89` |
| `LabCriticalEvent` sumber PA | Unik `LabPathologyReportId` | Unik `(LabPathologyReportId, ResultVersionNumber)` tersaring `IS NOT NULL` | Idem |

**Nilai enum tambahan:** `LabCriticalNotificationOutcome.Superseded = 5` (percobaan kejadian yang digantikan koreksi
dihentikan). **Tabel yang ditulis tanpa kolom baru:** `LabExamination` (kolom hasil + `IsCritical`, `CriticalSource`,
`CriticalEvaluatedAt`, `Version`), `LabMicrobiologyIsolate`/`LabIsolateSusceptibility` (diganti utuh),
`LabPathologyReport` (`FindingStatus`, `Version`), `LabPathologyReportValue`, `LabPathologyReportCriticalCondition`,
`LabTransitionHistory` (`Action = "CorrectResult"`).
