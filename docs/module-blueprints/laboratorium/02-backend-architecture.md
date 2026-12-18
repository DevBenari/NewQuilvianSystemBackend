# Laboratorium — Arsitektur Backend

| Field | Value |
|---|---|
| Blueprint ID | `LAB-BP-001` |
| Revision | `32` — 2026-12-16: bagian 38 — `S6-1` koreksi ganti nilai sesudah rilis (**`approved`** 2026-12-16). `31` — 2026-12-10: bagian 37 — `S5` nilai kritis dan pelaporannya (**`approved`** 2026-12-10). `30` — 2026-12-10: bagian 36 — `S4e` validasi dan rilis Patologi Anatomi (`approved` 2026-12-10). `29` — 2026-12-08: persetujuan bagian 35 dibukukan. `28` — 2026-12-08: bagian 35 — `S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan; **nol perubahan backend** (`draft`). `27` — 2026-11-27: persetujuan bagian 34 dibukukan. `26` — 2026-11-27: bagian 34 — rancangan `S17-1` penyerahan hasil kepada pasien (`draft`). Sebelumnya `25` — 2026-11-25: persetujuan bagian 33 dibukukan. `24` — bagian 33, 2026-11-25: rancangan `S20-1` penjadwalan ulang pemeriksaan. Sebelumnya `23` — 2026-10-20: persetujuan bagian 32 dibukukan. `22` — bagian 32, 2026-10-20: rancangan `S16b-1` Laporan Pembatalan dan `S16b-2` Statistik Pesanan (`draft`). Sebelumnya `21` — bagian 31, 2026-10-14: pencatatan susulan ruas baca v1 `r47`/`r48` (kontrak `approved` lewat `LAB-REQ-024` dan `LAB-REQ-025`). Sebelumnya `20` — bagian 30, 2026-10-09: rencana ulang sesudah wadah dibatalkan (putaran 29, temuan T1), kontrak usulan `LAB-REQ-023`. Sebelumnya `19` — bagian 29, 2026-10-09: CITO dari pemesanan sampai ke pemeriksaan (putaran 28, `LAB-CONFLICT-019`), kontrak usulan `LAB-REQ-022`. Sebelumnya `18` — bagian 28, 2026-10-08: data ringkasan Beranda Lab mengikuti susunan v1 (BR-140), kontrak usulan `LAB-REQ-021`. Sebelumnya `17` — bagian 27, 2026-10-08: lingkup kunci Lunas — rawat inap dan IGD *Ditagih Kemudian* (putaran 27), kontrak usulan `LAB-REQ-020`. Sebelumnya `16` — bagian 26, 2026-10-08: alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141), kontrak usulan `LAB-REQ-019`. Sebelumnya `15` — bagian 25, 2026-10-07: daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian (BR-139), kontrak usulan `LAB-REQ-017`. Sebelumnya `14` — bagian 24, 2026-10-07: Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1 (BR-138), kontrak usulan `LAB-REQ-016`. Sebelumnya `13` — bagian 23, 2026-09-25: `S16a` tiga laporan operasional. Sebelumnya `12` — bagian 22, 2026-09-25: penjaga penyelesaian order (`LAB-DEC-154`). Sebelumnya `11` — bagian 21, 2026-09-25: `S4d-1` validasi dan rilis Mikrobiologi. Sebelumnya `10` — bagian 20, 2026-09-25: `S4` validasi dan rilis Patologi Klinik. Sebelumnya `9` — bagian 19, 2026-09-24 |
| Status | `draft` |
| Scope | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15`. **Revision 4 menambah amandemen Penerimaan Sampling/Specimen** — lihat bagian 11 |
| Backend SHA | Revision 1-3: `c87d9c0`. **Revision 4: `466a7127`**, diverifikasi tidak berubah pada `9067fa73` |
| Frontend SHA | Revision 1-3: `688daff90`. **Revision 4: `9cd4cd03f`** |
| Masukan | Revision 1-3: decisions rev 20; capability map rev 2; `LAB-RCG-001` rev 5; `LAB-DA-001` rev 4; `LAB-REC-001` rev 2. **Revision 4: decisions rev 26; capability map rev 3** |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk kesepuluh slice |

> **Perubahan revision 2.** Analisis konsolidasi bukti lapangan diadopsi lewat `LAB-DEC-025`
> sampai `LAB-DEC-031`:
>
> 1. `LabOrder` mendapat kolom `Discipline` (`LAB-DEC-025`).
> 2. Kolom kesegeraan **tidak jadi** ditambahkan ke `LabOrder`. Cito dan Duplo pindah ke
>    `LabExamination` (`LAB-DEC-026`).

> **Perubahan revision 3.** Empat slice ditambahkan setelah gerbangnya terbuka:
>
> 1. **`S13a` dan `S13b`** — pendaftaran pasien datang langsung dan rujukan luar. Laboratorium
>    **memanggil** Registrasi, tidak menulis kunjungan (`LAB-DEC-032`, `LAB-DEC-035`).
> 2. **`S14`** — katalog, harga, dan cakupan penjamin. **Baca saja**, tanpa tabel baru
>    (`LAB-DEC-029`, `LAB-DEC-033`).
> 3. **`S15`** — monitoring per disiplin, diturunkan dari `LabOrder.Discipline`.
> 4. Penempatan data induk backend mengikuti cakupan pemakaian (`LAB-DEC-034`).
> 5. Tiga perubahan pada tabel milik modul lain dicatat pada bagian 2.
>
> **Nol tabel baru milik Laboratorium** ditambahkan oleh keempat slice ini.
>
> Yang **masih belum** dirancang: bentuk hasil mikrobiologi dan patologi anatomi
> (`LAB-DEC-027`), karena slice hasil tertahan `LAB-SIGN-001` dan `LAB-P0-001`.

> **Batas dokumen ini.** Ini rancangan, bukan izin menulis kode. Tidak ada migration yang
> dibuat, tidak ada endpoint yang dibangun, dan tidak ada source yang disentuh. Approval tetap
> tindakan manusia.
>
> **Yang tidak dirancang di sini:** hasil pemeriksaan, nilai kritis, koreksi hasil,
> pemberitahuan, pendaftaran ke rekam medis, dan penghapusan status `Draft`. Keenamnya masih
> terblokir dan **tidak boleh** diselundupkan masuk.

---

## 1. Bounded Context dan Ownership

| Bounded context | Peran modul ini | Aggregate root | Transaction boundary |
|---|---|---|---|
| `BC-LAB` Operasional Laboratorium | **Pemilik** | `LabOrder`, `LabValueBound`, `MstLabRejectionReason` | Satu transaksi per perintah bisnis atas satu aggregate |
| `BC-REG` Registrasi | Pemakai | — | Dibaca saja |
| `BC-MD` Data Induk | Pemakai | — | Dibaca saja, disalin sesaat |
| `BC-BIL` Billing | Penerima fakta | — | Fakta terbit di dalam transaksi yang sama dengan perpindahan status |
| `BC-PLAT` Platform | Pemakai | — | Pemeriksaan kewenangan di luar transaksi |

### Invariant yang dijaga transaction boundary

| ID | Invariant | Cara dijaga |
|---|---|---|
| `INV-02` | Wadah tidak dapat dinyatakan layak tanpa melewati penerimaan | Pemeriksaan status di dalam transaksi |
| `INV-05` | Dua petugas menyatakan layak bersamaan, hanya satu berhasil | `Version` sebagai concurrency token |
| `INV-06` | Penetapan layak berulang tidak menggandakan kelayakan tagih | Idempotensi pada penerbitan fakta |
| `INV-13` | Perubahan batas kritis tidak berlaku sebelum disetujui | Perubahan ditulis ke tabel pengajuan, bukan ke tabel batas |
| `INV-20` | Penolakan wadah menggugurkan seluruh pemeriksaan yang ditopangnya | Satu transaksi menyentuh wadah beserta seluruh pemeriksaannya |

---

## 2. Tabel Kepemilikan Data

Ini pertahanan langsung terhadap duplikasi entity.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Pasien | Patient Management | Ya, lewat kunjungan | **Tidak** |
| Dokter dan tenaga kerja | HR / Master Data | Ya, lewat kunjungan | **Tidak** |
| Kunjungan pasien (*encounter*) | Registration Management | Ya | **Tidak** |
| Jenis pemeriksaan (`MstProcedure`) | Health Services Master Data | Ya | **Tidak** |
| Tarif pemeriksaan | Health Services Master Data | Ya | **Tidak** — hanya disalin sesaat ke baris pemeriksaan |
| Identitas pengguna dan kewenangan | Platform / Security | Ya | **Tidak** |
| Tagihan, invoice, pembayaran | Billing dan Kasir | **Tidak** | **Tidak** — Laboratorium hanya mengirim fakta |
| Pesanan laboratorium | **Laboratorium** | Ya | Ya, sudah ada |
| Wadah fisik sampel | **Laboratorium** | Ya | Ya, sudah ada, **diperbarui** |
| Pemeriksaan terpesan | **Laboratorium** | Ya | Ya, **baru** — dipisahkan dari wadah oleh `LAB-DEC-024` |
| Batas nilai pemeriksaan | **Laboratorium** | Ya | Ya, **baru** |
| Alasan penolakan sampel | **Laboratorium** | Ya | Ya, sudah ada |
| Riwayat perpindahan status | **Laboratorium** | Ya | Ya, sudah ada |
| Dokumen rekam medis | Medical Record Management | **Tidak pada rilis ini** | **Tidak** |
| Pemberitahuan pengguna | Platform (belum ada) | **Tidak pada rilis ini** | **Tidak** |
| **Instansi perujuk** | Health Services Master Data | Ya | **Tidak** — data induk **baru milik Master Data** (`LAB-DEC-035`) |
| **Dokter perujuk** | Health Services Master Data | Ya | **Tidak** — data induk **baru milik Master Data** (`LAB-DEC-035`) |
| **Cakupan penjamin** | Health Services Master Data | Ya | **Tidak** — `MstInsuranceTariff` dibaca apa adanya |

### Perubahan pada tabel milik modul lain

Tiga perubahan berikut menyentuh tabel yang **bukan milik Laboratorium**. Seluruhnya
memerlukan izin pemiliknya dan **tidak boleh** dikerjakan sebagai bagian task Laboratorium.

| Perubahan | Tabel | Pemilik | Koordinasi |
|---|---|---|---|
| Tambah kolom klasifikasi disiplin | `MstProcedure` | Health Services Master Data | `LAB-COORD-005` |
| Dua data induk baru: instansi dan dokter perujuk | — | Health Services Master Data | `LAB-COORD-004` |
| Kolom penunjuk instansi dan dokter perujuk | `TrxPatientEncounter` | Registration Management | `LAB-COORD-004` |

**Yang Laboratorium kerjakan sendiri:** memanggil, membaca, dan menyajikan. Tidak menulis.

---

## 3. Class Diagram

Dipecah per kelompok proses agar tiap diagram muat dibaca dalam satu layar.

### 3.1 Pesanan, wadah, dan pemeriksaan

```mermaid
classDiagram
    class LabOrder {
        +Guid Id
        +Guid EncounterId
        +Guid ProcedureId
        +LabOrderStatus OrderStatus
        +LabDiscipline Discipline
        +int Version
    }
    class LabSpecimen {
        +Guid Id
        +Guid LabOrderId
        +string SpecimenBarcode
        +int SpecimenSequence
        +LabSpecimenStatus SpecimenStatus
        +Guid~?~ RejectionReasonId
        +Guid~?~ SupersededSpecimenId
        +int Version
    }
    class LabExamination {
        +Guid Id
        +Guid LabOrderId
        +Guid SpecimenId
        +Guid ProcedureId
        +decimal~?~ UnitPriceSnapshot
        +LabExaminationStatus ExaminationStatus
        +LabExaminationUrgency Urgency
        +bool IsDuplo
        +int Version
    }
    class LabTransitionHistory {
        +Guid Id
        +Guid LabOrderId
        +LabTransitionScope Scope
        +string Action
        +string ToStatus
        +Guid ActorUserId
    }
    LabOrder "1" --> "0..*" LabSpecimen : memuat wadah
    LabOrder "1" --> "1..*" LabExamination : memuat pemeriksaan
    LabSpecimen "1" --> "1..*" LabExamination : menopang
    LabSpecimen "0..1" --> "0..1" LabSpecimen : menggantikan
    LabOrder "1" --> "0..*" LabTransitionHistory : mencatat
```

### 3.2 Batas nilai dan persetujuan klinis

```mermaid
classDiagram
    class LabValueBound {
        +Guid Id
        +Guid ProcedureId
        +LabResultForm ResultForm
        +string~?~ Unit
        +decimal~?~ NormalLow
        +decimal~?~ NormalHigh
        +decimal~?~ CriticalLow
        +decimal~?~ CriticalHigh
        +LabGenderScope GenderScope
        +Guid~?~ AgeCategoryId
        +int~?~ CitoTurnaroundMinutes
    }
    class LabValueOption {
        +Guid Id
        +Guid ValueBoundId
        +string OptionCode
        +bool IsOutOfReference
        +bool IsCritical
        +int SortOrder
    }
    class LabValueBoundChangeRequest {
        +Guid Id
        +Guid ValueBoundId
        +LabBoundChangeStatus RequestStatus
        +Guid RequestedByUserId
        +Guid~?~ DecidedByUserId
        +string RequestReason
    }
    class LabValueBoundHistory {
        +Guid Id
        +Guid ValueBoundId
        +string ChangedField
        +string~?~ OldValue
        +string~?~ NewValue
        +Guid ActorUserId
    }
    LabValueBound "1" --> "0..*" LabValueOption : pilihan sah
    LabValueBound "1" --> "0..*" LabValueBoundChangeRequest : pengajuan
    LabValueBound "1" --> "0..*" LabValueBoundHistory : riwayat
```

### 3.3 Alasan penolakan

```mermaid
classDiagram
    class MstLabRejectionReason {
        +Guid Id
        +string ReasonCode
        +string ReasonName
        +bool IsInternalHospitalError
        +bool RequiresNote
        +bool IsActive
        +int SortOrder
    }
    class LabSpecimen {
        +Guid Id
        +Guid~?~ RejectionReasonId
        +string~?~ RejectionNote
    }
    MstLabRejectionReason "1" --> "0..*" LabSpecimen : dipakai saat menolak
```

---

## 4. Penjelasan Setiap Class

### 4.1 `LabOrder`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan satu permintaan pemeriksaan dari dokter untuk satu kunjungan pasien, beserta keadaan operasionalnya. Tidak menyimpan satu pun angka uang |
| Field penting | `EncounterId`, `ProcedureId`, `OrderStatus`, `StatusBeforeHold`, **`Discipline` (baru)**, `Version` |
| Kolom yang ditambahkan | `Discipline` — Patologi Klinik, Patologi Anatomi, atau Mikrobiologi (`LAB-DEC-025`) |
| Kolom yang **tidak jadi** ditambahkan | `Urgency`, `UrgencyMarkedAt`, `UrgencyMarkedByUserId` — dipindahkan ke `LabExamination` oleh `LAB-DEC-026` |
| Navigation property dan relasi | Menunjuk `TrxPatientEncounter` dan `MstProcedure`; memiliki banyak `LabSpecimen` dan banyak `LabExamination` |
| Pemakaian dalam alur bisnis | Dibuat dokter saat memesan pemeriksaan. Ditandai cito pada saat yang sama bila perlu |
| Catatan desain | `ProcedureId` dipertahankan sebagai pemeriksaan yang dipesan pertama dan **tidak** lagi menjadi satu-satunya sumber komponen. Jangan menambahkan kolom finansial apa pun |
| Ekuivalen model lama | — |

### 4.2 `LabSpecimen`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` — perubahan besar |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabSpecimen.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Mewakili **satu wadah nyata** berisi bahan dari pasien: satu tabung atau satu pot, satu barcode, satu peristiwa pengambilan, dan satu keputusan layak atau tolak |
| Field penting | `LabOrderId`, `SpecimenBarcode`, `SpecimenSequence`, `SpecimenStatus`, `StatusBeforeHold`, jejak `Collected/Received/Decided`, `RejectionReasonId`, `SupersededSpecimenId`, `RecollectionCause`, `Version` |
| Kolom yang **dipindahkan keluar** | `ProcedureId`, `ProcedureCodeSnapshot`, `ProcedureNameSnapshot`, `TariffId`, `TariffCodeSnapshot`, `UnitPriceSnapshot` — seluruhnya pindah ke `LabExamination` |
| Navigation property dan relasi | Milik `LabOrder`; menunjuk `MstLabRejectionReason` dan wadah yang digantikan; **menopang banyak** `LabExamination` |
| Pemakaian dalam alur bisnis | Dibuat saat merencanakan pengambilan, lalu berjalan sampai dinyatakan layak atau ditolak |
| Catatan desain | Setelah `LAB-DEC-024`, wadah **tidak lagi** membawa jenis pemeriksaan maupun tarif. Menolak wadah menggugurkan seluruh pemeriksaan yang ditopangnya — tidak boleh ada jalur menolak sebagian |
| Ekuivalen model lama | Dirinya sendiri sebelum pemisahan |

### 4.3 `LabExamination`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabExamination.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Mewakili **satu jenis pemeriksaan yang dipesan**. Inilah satuan yang ditagihkan, dan kelak satuan yang punya hasil |
| Field penting | `LabOrderId`, `SpecimenId`, `ProcedureId`, `ProcedureCodeSnapshot`, `ProcedureNameSnapshot`, `TariffId`, `TariffCodeSnapshot`, `UnitPriceSnapshot`, `ExaminationStatus`, `ChargeEligibleAt`, **`Urgency`**, **`UrgencyMarkedAt`**, **`UrgencyMarkedByUserId`**, **`IsDuplo`**, `Version` |
| Kolom kesegeraan | Cito dan Duplo melekat di sini, **bukan** pada pesanan (`LAB-DEC-026`). Satu pesanan boleh memuat pemeriksaan cito dan biasa sekaligus |
| Navigation property dan relasi | Milik `LabOrder`; ditopang tepat satu `LabSpecimen`; menunjuk `MstProcedure` |
| Pemakaian dalam alur bisnis | Dibuat bersamaan dengan rencana wadah. Menjadi layak tagih ketika wadah penopangnya dinyatakan layak |
| Catatan desain | Salinan tarif disimpan di sini, bukan di wadah. Satu wadah boleh menopang beberapa baris ini. Kolom hasil **tidak** ditambahkan pada rilis ini karena slice hasil masih terblokir |
| Ekuivalen model lama | Bagian dari `LabSpecimen` sebelum pemisahan |

### 4.4 `LabValueBound`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabValueBound.cs` |
| Kategori | Data induk khusus Laboratorium |
| Tanggung jawab utama | Menyimpan batas nilai satu jenis pemeriksaan untuk satu kelompok pasien: satuan, batas normal, batas kritis, dan batas waktu cito |
| Field penting | `ProcedureId`, `ResultForm`, `Unit`, `NormalLow`, `NormalHigh`, `CriticalLow`, `CriticalHigh`, `GenderScope`, `AgeCategoryId`, `CitoTurnaroundMinutes`, `IsActive` |
| Navigation property dan relasi | Menunjuk `MstProcedure` dan `MstAgeCategory`; memiliki banyak `LabValueOption`, `LabValueBoundChangeRequest`, dan `LabValueBoundHistory` |
| Pemakaian dalam alur bisnis | Dipakai saat menilai hasil dan saat menghitung keterlambatan cito |
| Catatan desain | Satu jenis pemeriksaan boleh punya beberapa baris. Kombinasi `ProcedureId` + `GenderScope` + `AgeCategoryId` wajib unik. Batas kritis **tidak boleh** diubah langsung — perubahannya lewat pengajuan |
| Ekuivalen model lama | — |

### 4.5 `LabValueOption`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabValueOption.cs` |
| Kategori | Data induk khusus Laboratorium |
| Tanggung jawab utama | Menyimpan satu pilihan sah untuk pemeriksaan berbentuk pilihan, misalnya `+3` pada protein urin, beserta penanda apakah pilihan itu di luar rujukan atau kritis |
| Field penting | `ValueBoundId`, `OptionCode`, `OptionName`, `IsOutOfReference`, `IsCritical`, `SortOrder` |
| Navigation property dan relasi | Milik `LabValueBound` |
| Pemakaian dalam alur bisnis | Menjadi daftar pilihan yang boleh diisi analis, dan dasar penilaian kritis |
| Catatan desain | Hanya diisi bila `ResultForm` bernilai pilihan. Penanda `IsCritical` mengikuti aturan persetujuan yang sama dengan batas kritis angka |
| Ekuivalen model lama | — |

### 4.6 `LabValueBoundChangeRequest`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabValueBoundChangeRequest.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menampung usulan perubahan batas kritis sampai pihak klinis memutuskan. Selama berstatus diajukan, batas yang berlaku **tidak** berubah |
| Field penting | `ValueBoundId`, `RequestStatus`, `ProposedCriticalLow`, `ProposedCriticalHigh`, `ProposedCriticalOptionCodes`, `RequestReason`, `RequestedByUserId`, `DecidedByUserId`, `DecisionNote` |
| Navigation property dan relasi | Milik `LabValueBound` |
| Pemakaian dalam alur bisnis | Dibuat kepala instalasi, diputuskan pihak klinis |
| Catatan desain | Jangan menerapkan perubahan langsung ke `LabValueBound` sebelum berstatus disetujui |
| Ekuivalen model lama | — |

### 4.7 `LabValueBoundHistory`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabValueBoundHistory.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan setiap perubahan batas nilai secara permanen: kolom apa, dari berapa ke berapa, oleh siapa, disetujui siapa, kapan, dan alasannya |
| Field penting | `ValueBoundId`, `ChangedField`, `OldValue`, `NewValue`, `ActorUserId`, `ApprovedByUserId`, `ChangeReason`, `OccurredAt` |
| Navigation property dan relasi | Milik `LabValueBound` |
| Pemakaian dalam alur bisnis | Terisi otomatis setiap kali batas berubah, baik batas normal maupun batas kritis |
| Catatan desain | Tidak pernah diubah dan tidak pernah dihapus |
| Ekuivalen model lama | — |

### 4.8 `MstLabRejectionReason`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Sudah ada` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/MstLabRejectionReason.cs` |
| Kategori | Data induk Laboratorium |
| Tanggung jawab utama | Daftar alasan penolakan sampel yang terkendali |
| Field penting | `ReasonCode`, `ReasonName`, `Description`, `IsInternalHospitalError`, `RequiresNote`, `IsActive`, `SortOrder` |
| Navigation property dan relasi | Dipakai banyak `LabSpecimen` |
| Pemakaian dalam alur bisnis | Dipilih petugas saat menolak wadah |
| Catatan desain | `IsInternalHospitalError` dan `RequiresNote` **tidak boleh** diubah lewat endpoint pengelolaan Laboratorium. Lokasi file menyimpang dari pola standar — lihat bagian 5 |
| Ekuivalen model lama | — |

### 4.9 `LabTransitionHistory`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabTransitionHistory.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan setiap perpindahan status yang penting, secara permanen |
| Kolom yang ditambahkan | `LabExaminationId` — agar perpindahan status pemeriksaan ikut terlacak |
| Field penting | `LabOrderId`, `LabSpecimenId`, **`LabExaminationId` (baru)**, `EncounterId`, `Scope`, `Action`, `FromStatus`, `ToStatus`, `ReasonCode`, `ReasonNote`, `ActorUserId`, `OccurredAt`, `CorrelationId` |
| Catatan desain | Nilai baru `LabExamination` ditambahkan pada `LabTransitionScope`. Baris riwayat tidak pernah diubah |
| Ekuivalen model lama | — |

### 4.10 Service

| Service | Status | Lokasi file | Fungsi utama | Dipanggil oleh | Membuka transaksi |
|---|---|---|---|---|:---:|
| `LabOrderService` | `Diperbarui` | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs` | Membuat pesanan, memindahkan status pesanan, menandai cito | `LabOrderController` | Ya |
| `LabSpecimenService` | `Diperbarui` | `.../Services/LabSpecimenService.cs` | Siklus hidup wadah; menerbitkan fakta per pemeriksaan yang ditopang | `LabSpecimenController` | Ya |
| `LabExaminationService` | `Baru` | `.../Services/LabExaminationService.cs` | Menambah dan membatalkan pemeriksaan terpesan, menautkannya ke wadah, menyalin tarif | `LabExaminationController` | Ya |
| `LabValueBoundService` | `Baru` | `.../Services/LabValueBoundService.cs` | Mengelola batas nilai, menampung pengajuan perubahan batas kritis, menulis riwayat | `LabValueBoundController` | Ya |
| `LabWorklistService` | `Baru` | `.../Services/LabWorklistService.cs` | Menyusun daftar kerja dan daftar pantau keterlambatan cito | `LabWorklistController` | **Tidak** — hanya membaca |
| `LabRejectionReasonService` | `Baru` | `.../Services/LabRejectionReasonService.cs` | Mengelola alasan penolakan dengan dua tingkat kewenangan | `LabRejectionReasonController` | Ya |
| `LabPatientRegistrationService` | `Baru` | `.../Services/LabPatientRegistrationService.cs` | Menerima isian pendaftaran dari layar Laboratorium, memanggil Registrasi untuk membuat kunjungan, lalu mengembalikan penunjuknya. **Tidak menulis** ke tabel kunjungan maupun pasien | `LabPatientRegistrationController` | Ya — untuk pesanan yang menyusul; pembuatan kunjungan tetap transaksi milik Registrasi |
| `LabCatalogService` | `Baru` | `.../Services/LabCatalogService.cs` | Menyajikan katalog pemeriksaan laboratorium, harga berlaku, dan cakupan penjamin. **Baca saja** | `LabCatalogController` | **Tidak** |

### Catatan penting tentang `LabPatientRegistrationService`

Service ini **bukan** service pendaftaran. Ia adalah **penerus permintaan**. Tanggung jawabnya
hanya tiga:

1. Memeriksa kelengkapan isian sebelum diteruskan.
2. Memanggil Registrasi dan menunggu jawabannya.
3. Menyimpan penunjuk kunjungan pada pesanan yang menyusul.

Bila Registrasi menolak, service ini **meneruskan penolakan apa adanya** dan tidak membuat data
apa pun. Tidak ada kunjungan setengah jadi yang disimpan Laboratorium.

### Catatan penting tentang `LabCatalogService`

Service ini **tidak membuka transaksi** karena hanya membaca. Ia menggabungkan tiga sumber
milik Master Data:

| Yang dibaca | Dari | Untuk |
|---|---|---|
| Jenis pemeriksaan berpenanda `IsLaboratory` dan disiplinnya | `MstProcedure` | Daftar pemeriksaan yang dapat dipesan |
| Harga berlaku pada tanggal kejadian | `MstTariff` | Kolom harga satuan |
| Kontrak penjamin | `MstInsuranceTariff` | Penanda tercakup atau tidak |

Bila cakupan tidak ditemukan untuk penjamin pasien, pemeriksaan ditampilkan **tidak tercakup** —
itu jawaban yang sah, bukan kesalahan.

### 4.11 Controller

| Controller | Status | Lokasi file | Service yang dipakai | Endpoint yang diurus |
|---|---|---|---|---|
| `LabOrderController` | `Diperbarui` | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOrderController.cs` | `LabOrderService` | Pesanan dan penandaan cito |
| `LabSpecimenController` | `Diperbarui` | `.../Controllers/LabSpecimenController.cs` | `LabSpecimenService` | Siklus hidup wadah |
| `LabExaminationController` | `Baru` | `.../Controllers/LabExaminationController.cs` | `LabExaminationService` | Pemeriksaan terpesan |
| `LabValueBoundController` | `Baru` | `.../Controllers/LabValueBoundController.cs` | `LabValueBoundService` | Batas nilai dan pengajuan perubahan |
| `LabWorklistController` | `Baru` | `.../Controllers/LabWorklistController.cs` | `LabWorklistService` | Daftar kerja dan daftar pantau keterlambatan |
| `LabRejectionReasonController` | `Baru` | `.../Controllers/LabRejectionReasonController.cs` | `LabRejectionReasonService` | Pengelolaan alasan penolakan |
| `LabPatientRegistrationController` | `Baru` | `.../Controllers/LabPatientRegistrationController.cs` | `LabPatientRegistrationService` | Pendaftaran pasien datang langsung dan rujukan luar |
| `LabCatalogController` | `Baru` | `.../Controllers/LabCatalogController.cs` | `LabCatalogService` | Katalog pemeriksaan, harga berlaku, dan cakupan penjamin |

Tidak ada controller pada modul ini yang mengakses `ApplicationDbContext` langsung. Seluruhnya
memakai service, karena seluruh operasinya menyentuh aturan bisnis atau perpindahan status.

---

## 5. Arsitektur Folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/
│   ├── LabOrderController.cs                    # Diperbarui
│   ├── LabSpecimenController.cs                 # Diperbarui
│   ├── LabExaminationController.cs              # Baru
│   ├── LabValueBoundController.cs               # Baru
│   ├── LabWorklistController.cs                 # Baru
│   ├── LabRejectionReasonController.cs          # Baru
│   ├── LabPatientRegistrationController.cs      # Baru
│   └── LabCatalogController.cs                  # Baru
├── DTOs/
│   ├── LabOrderDtos.cs                          # Diperbarui
│   ├── LabSpecimenDtos.cs                       # Diperbarui
│   ├── LabExaminationDtos.cs                    # Baru
│   ├── LabValueBoundDtos.cs                     # Baru
│   ├── LabWorklistDtos.cs                       # Baru
│   ├── LabRejectionReasonDtos.cs                # Baru
│   ├── LabPatientRegistrationDtos.cs            # Baru
│   └── LabCatalogDtos.cs                        # Baru
├── Enums/
│   └── LaboratoryEnums.cs                       # Diperbarui
├── Models/
│   ├── LabOrder.cs                              # Diperbarui
│   ├── LabSpecimen.cs                        # Diperbarui
│   ├── LabExamination.cs                     # Baru
│   ├── LabTransitionHistory.cs               # Diperbarui
│   ├── LabValueBoundChangeRequest.cs         # Baru
│   ├── LabValueBoundHistory.cs               # Baru
│   ├── MstLabRejectionReason.cs                 # Sudah ada — BENAR di sini, khusus Laboratorium
│   ├── LabValueBound.cs                      # Baru — khusus Laboratorium (LAB-DEC-034)
│   └── LabValueOption.cs                     # Baru — khusus Laboratorium (LAB-DEC-034)
├── Services/
│   ├── LabOrderService.cs                       # Diperbarui
│   ├── LabSpecimenService.cs                    # Diperbarui
│   ├── LabExaminationService.cs                 # Baru
│   ├── LabValueBoundService.cs                  # Baru
│   ├── LabWorklistService.cs                    # Baru
│   ├── LabRejectionReasonService.cs             # Baru
│   ├── LabPatientRegistrationService.cs         # Baru
│   └── LabCatalogService.cs                     # Baru

# Catatan: folder Configurations/ di dalam Areas SUDAH DIHAPUS pada c87d9c0.
# Seluruh configuration kini berada di Repositories/Configurations/ — lihat di bawah.

Areas/HealthServices/MasterData/Models/
└── (tidak ada berkas baru — MstProcedure, MstTariff, MstInsuranceTariff,
     dan MstAgeCategory dipakai apa adanya, tidak disentuh)

Repositories/Configurations/HealthServices/
├── LabOrderConfiguration.cs                     # Sudah ada — utang teknis tersisa, di luar folder submodul
└── LaboratoryManagement/                        # SUDAH ADA sejak c87d9c0
    ├── LabExaminationConfiguration.cs        # Baru
    ├── LabValueBoundChangeRequestConfiguration.cs  # Baru
    ├── LabValueBoundHistoryConfiguration.cs  # Baru
    ├── LabValueBoundConfiguration.cs         # Baru
    └── LabValueOptionConfiguration.cs        # Baru

Migrations/
└── <timestamp>_SplitLabSpecimenIntoExamination.cs   # Baru
└── <timestamp>_AddLabOrderDiscipline.cs             # Baru
└── <timestamp>_AddLabValueBound.cs                  # Baru
```

### Kepatuhan terhadap kontrak engineering canonical

Dokumen tata kelola yang selama ini dianggap hilang **ternyata ada**. Rinciannya pada
`LAB-OPEN-002`. Setelah dibaca, rancangan revision 1 dan 2 ternyata **melanggar dua aturan**.
Keduanya sudah diperbaiki pada revision 3.

#### Pelanggaran `QBE-NAM-001` — sudah diperbaiki

`BACKEND_ENGINEERING_CONTRACT.md` menyatakan: *"MUST NOT / NEW CODE: memakai `Trx*` untuk
entity, file, configuration, atau DbSet operasional."*

Nama entity baru berbentuk `<PrefixPemilikDisetujui><KonsepBisnis>`, dan registry menetapkan
prefix Laboratorium adalah **`Lab`**.

| Nama pada revision 1-2 | Nama yang benar | Alasan |
|---|---|---|
| `TrxLabExamination` | **`LabExamination`** | `Trx*` dilarang untuk kode baru |
| `TrxLabValueBoundChangeRequest` | **`LabValueBoundChangeRequest`** | Sama |
| `TrxLabValueBoundHistory` | **`LabValueBoundHistory`** | Sama |

**Kenapa `LabOrder` yang sudah ada justru benar.** Ia berbentuk `Lab` + `Order`, tanpa `Trx` —
persis contoh yang dipakai kontrak itu sendiri.

**Yang tetap memakai `Trx*` dan sengaja tidak diubah:** `LabSpecimen` dan
`LabTransitionHistory`. Keduanya **legacy yang sudah berjalan**. Kontrak menyatakan
`UNTOUCHED LEGACY` **MUST NOT** memicu penulisan ulang massal, dan normalisasi legacy adalah
kampanye tersendiri yang harus dinyatakan eksplisit.

#### Prefix data induk milik Laboratorium — belum pasti

`LabValueBound` dan `LabValueOption` adalah **kode baru**, sehingga `QBE-NAM-002` berlaku:
wajib memakai prefix registry milik pemiliknya.

Persoalannya, registry punya dua baris yang sama-sama masuk akal:

| Baris registry | Prefix | Bila dipakai |
|---|---|---|
| `Administrator / HealthServices` — Master / Reference | `Mst` | `LabValueBound`, mengikuti `MstLabRejectionReason` yang sudah ada |
| `HealthServices` — LaboratoryManagement / Laboratory | `Lab` | `LabValueBound`, mengikuti aturan `<PrefixPemilik><Konsep>` karena pemiliknya Laboratorium |

`QBE-NAM-004` melarang menyimpulkan prefix sendiri. Karena itu blueprint ini **tidak memutuskan**
dan mencatatnya sebagai `LAB-OPEN-018`. Sampai dijawab pemilik registry, penamaan kedua data
induk itu berstatus **belum final**.

#### Lifecycle Laboratorium masih `PLANNED`

Registry mencatat `LaboratoryManagement / Laboratory` dengan Lifecycle **`PLANNED`**, dan
menyatakan tegas:

> *"Persetujuan registry hanya memberi wewenang penamaan dan kepemilikan. Ia **tidak** memberi
> wewenang implementasi, migration, pekerjaan database, deployment, maupun aktivasi modul
> berstatus `PLANNED`."*

Artinya, walaupun `LabOrder` dan siklus hidup wadah sudah berjalan di produksi, modul ini secara
registry **belum berwenang** menjalankan implementasi dan migration. Dicatat sebagai
`LAB-OPEN-019` dan **memblokir seluruh gelombang MVP**.

### Aturan penempatan data induk (`LAB-DEC-034`)

| Cakupan | Letaknya | Contoh pada modul ini |
|---|---|---|
| **Khusus Laboratorium** | `Areas/HealthServices/LaboratoryManagement/Models/` | `MstLabRejectionReason`, `LabValueBound`, `LabValueOption` |
| **Global, dipakai lintas modul** | `Areas/HealthServices/MasterData/Models/` | `MstProcedure`, `MstTariff`, `MstInsuranceTariff`, `MstAgeCategory` — **tidak disentuh** |

Aturan ini mengikuti pola nyata pada `c87d9c0`: **20 data induk khusus modul** sudah berada di
folder modulnya — HR Service, Lifecycle, Recruitment, Workforce Planning, Pharmacy, dan
Laboratorium sendiri — sementara 61 data induk lintas modul berada di `MasterData/Models/`.

> **Koreksi terhadap dokumen aturan.** `backend-structure-rules.md` menyatakan seluruh data
> induk berada di `MasterData/Models/`, dengan contoh `MstEmergencyTriageLevel`. Berkas contoh
> itu **tidak ditemukan** pada `c87d9c0`, dan pola nyatanya adalah pemisahan menurut cakupan.
> Karena itu penempatan `MstLabRejectionReason` di folder Laboratorium **bukan penyimpangan**.

### Utang teknis — satu sudah diperbaiki tim, satu tersisa

| Penyimpangan | Keadaan pada `c87d9c0` | Status |
|---|---|---|
| Configuration di dalam `Areas/` | `LaboratoryManagementConfigurations.cs` **sudah dihapus**. Ketiga configuration kini berada di `Repositories/Configurations/HealthServices/LaboratoryManagement/`, satu berkas per entity | ✅ **Sudah diperbaiki tim** |
| Configuration tanpa folder submodul | `Repositories/Configurations/HealthServices/LabOrderConfiguration.cs@c87d9c0` masih berada langsung di bawah domain, bukan di dalam `LaboratoryManagement/` | ⚠️ **Masih ada** |

Yang tersisa **tidak** dirapikan oleh pekerjaan ini. Perapian wajib menjadi task tersendiri pada
roadmap, dengan approval pemilik arsitektur backend.

**Catatan yang menguatkan koreksi penamaan.** Pada rentang `9124900..c87d9c0`, tim menjalankan
migration `RenameClinicalMilestoneFactToCliPrefix` yang mengubah `TrxClinicalMilestoneFact`
menjadi **`CliClinicalMilestoneFact`** — persis pola `<PrefixPemilik><Konsep>` yang diwajibkan
`QBE-NAM-001`. Koreksi penamaan pada blueprint ini — `TrxLabExamination` menjadi
`LabExamination` — berjalan searah dengan normalisasi yang memang sedang dikerjakan tim.

Berkas **baru** pada blueprint ini mengikuti pola standar, bukan meniru penyimpangan.

> **Satu penyimpangan dicabut dari daftar ini.** Revision 1 mencantumkan "Master di dalam
> folder submodul" sebagai utang teknis. Setelah `LAB-DEC-034`, penempatan itu justru yang
> benar. Butirnya dihapus, bukan diperbaiki.
>
> `backend-structure-rules.md` juga menyebut penyimpangan
> `Repositories/Configurations/HealthService/` dengan bentuk tunggal. Pada `c87d9c0` folder
> yang ada adalah bentuk jamak, sesuai pola standar. Penyimpangan itu **sudah tidak ada**.

---

## 6. Status Model dan Dampak Migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `LabOrder` | `Diperbarui` | **Tambah** `Discipline` | Tambah kolom, dapat dijalankan tanpa mematikan layanan |
| `LabSpecimen` | `Diperbarui` | **Hapus** `ProcedureId`, `ProcedureCodeSnapshot`, `ProcedureNameSnapshot`, `TariffId`, `TariffCodeSnapshot`, `UnitPriceSnapshot` | **Perubahan besar.** Data lama wajib dipindahkan lebih dulu |
| `LabExamination` | `Baru` | Seluruh kolom | Tabel baru |
| `LabTransitionHistory` | `Diperbarui` | **Tambah** `LabExaminationId` | Tambah kolom, aman |
| `LabValueBound` | `Baru` | Seluruh kolom | Tabel baru, di folder Laboratorium (`LAB-DEC-034`) |
| `LabValueOption` | `Baru` | Seluruh kolom | Tabel baru, di folder Laboratorium (`LAB-DEC-034`) |
| `LabValueBoundChangeRequest` | `Baru` | Seluruh kolom | Tabel baru |
| `LabValueBoundHistory` | `Baru` | Seluruh kolom | Tabel baru |
| `MstLabRejectionReason` | `Sudah ada` | Tidak ada | Tidak ada |
| `LaboratoryEnums` | `Diperbarui` | **Tambah** `LabDiscipline`, `LabExaminationUrgency`, `LabExaminationStatus`, `LabResultForm`, `LabGenderScope`, `LabBoundChangeStatus`; **tambah nilai** `LabExamination` pada `LabTransitionScope` | Enum disimpan sebagai `int`; nilai baru tidak mengubah nilai lama |

---

## 7. Rencana Migration

> **Prasyarat mutlak.** `LAB-OPEN-012` wajib dijawab lebih dulu: berapa banyak baris
> `LabSpecimen` yang benar-benar ada di basis data produksi. Selama belum dijawab, langkah 3
> **tidak boleh** dijalankan.

| Urutan | Migration | Tanpa mematikan layanan | Pengisian data lama | Langkah mundur |
|---:|---|:---:|---|---|
| 1 | `AddLabOrderDiscipline` | Ya | `Discipline` diisi Patologi Klinik untuk seluruh baris lama | Hapus satu kolom |
| 2 | `AddLabValueBound` | Ya | Tabel baru, kosong. Diisi lewat rencana data master awal | Hapus empat tabel baru |
| 3 | `SplitLabSpecimenIntoExamination` | **Tidak** | Setiap baris `LabSpecimen` lama menjadi **satu wadah + satu pemeriksaan**. Salinan tarif berpindah ke baris pemeriksaan. Barcode tetap pada wadah | Gabungkan kembali; hanya aman bila belum ada wadah yang menopang lebih dari satu pemeriksaan |

### Rincian langkah 3

Pemindahan data lama bersifat satu ke satu, sehingga tidak ada informasi yang hilang:

| Data lama | Menjadi |
|---|---|
| Satu baris `LabSpecimen` | Satu wadah `LabSpecimen` (barcode, status, jejak waktu, alasan penolakan tetap) |
| `ProcedureId` dan salinan tarif pada baris itu | Satu baris `LabExamination` yang menunjuk wadah tersebut |
| `BilChargeLines.SourceItemId` yang menunjuk sampel lama | **Tidak diubah.** Lihat catatan di bawah |

**Catatan penting tentang tagihan lama.** Baris tagihan yang sudah terbentuk menunjuk
`SourceItemId` berupa identitas sampel lama. Setelah pemisahan, satuan yang setara adalah
identitas pemeriksaan. Agar penelusuran tagihan lama tidak putus, identitas baris pemeriksaan
hasil pemindahan **wajib memakai kembali identitas sampel lama**, bukan identitas acak baru.
Wadah yang mendapat identitas baru.

Bila `LAB-OPEN-012` menunjukkan basis data produksi masih kosong, seluruh kerumitan ini gugur
dan langkah 3 menjadi migration biasa.

---

## 8. Rencana Data Master Awal

Modul dengan tabel master kosong tidak dapat dipakai sama sekali.

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `MstLabRejectionReason` | Sekurang-kurangnya: sampel menggumpal, volume kurang, wadah salah, sampel keruh atau lisis, label tidak terbaca, sampel bocor, dan satu alasan lain-lain yang menuntut catatan. Penanda kesalahan internal ditetapkan bersama Billing | SOP laboratorium rumah sakit |
| `LabValueBound` | Satu baris untuk setiap jenis pemeriksaan berpenanda `IsLaboratory` yang benar-benar dilayani, dipecah menurut jenis kelamin dan kelompok umur bila memang berbeda | Kepustakaan laboratorium rumah sakit, disahkan pihak klinis |
| `LabValueOption` | Daftar pilihan sah untuk setiap pemeriksaan berbentuk pilihan, misalnya negatif, `+1`, `+2`, `+3`, `+4` untuk protein urin | Kepustakaan laboratorium rumah sakit, disahkan pihak klinis |

**Peringatan.** Batas kritis pada `LabValueBound` dan penanda kritis pada `LabValueOption`
adalah angka keselamatan pasien. Pengisian awalnya **wajib** disahkan pihak klinis, bukan
diisi tim teknis. Warna, batas waktu, dan ambang **tidak boleh** ditulis tetap di dalam
controller maupun frontend.

---

## 9. Yang Sengaja Tidak Dibuat

| Yang ditolak | Alasan |
|---|---|
| `MstLabPatient`, `MstLabDoctor` | Pasien dan dokter dimiliki modul lain; dipakai lewat `EncounterId` |
| `TrxLabResult` dan seluruh turunannya | Slice hasil masih terblokir `LAB-SIGN-001`. Membuatnya sekarang berarti merancang tanpa keputusan |
| `TrxLabCriticalValueReport` | Bagian dari slice nilai kritis yang terblokir |
| `TrxLabNotification` | `LAB-DEC-016` menetapkan pemberitahuan sebagai kemampuan platform, bukan milik Laboratorium |
| Tabel penyimpan daftar kerja | Daftar kerja seluruhnya dapat diturunkan dari pesanan, wadah, dan pemeriksaan. Menyimpannya menciptakan sumber kebenaran kedua yang bisa tidak sinkron |
| Kolom batas nilai pada `MstProcedure` | Satu baris per pemeriksaan tidak dapat menampung batas berbeda menurut jenis kelamin dan umur. Juga akan mengotori tabel milik modul lain |
| Entity terpisah per status | Status adalah keadaan sebuah konsep, bukan konsep baru |
| Kolom finansial apa pun pada model Laboratorium | Dilarang `LAB-INH-012`, dan sudah dijaga pengujian otomatis yang ada |

---

## 10. Traceability

| Requirement / Decision | Diwujudkan oleh | Dibuktikan oleh |
|---|---|---|
| `LAB-DEC-013` + `LAB-DEC-026` cito dan duplo | `LabExamination.Urgency`, `LabExamination.IsDuplo`, `LabValueBound.CitoTurnaroundMinutes`, `LabWorklistService` | AC-10, AC-17, AC-18, AC-39, AC-40 |
| `LAB-DEC-024` pemisahan wadah dan pemeriksaan | `LabSpecimen` diperbarui, `LabExamination` baru | AC-35 sampai AC-38 |
| `LAB-DEC-006`, `LAB-DEC-018` batas nilai | `LabValueBound` | AC-24, AC-25 |
| `LAB-DEC-021` dua bentuk hasil | `LabValueBound.ResultForm`, `LabValueOption` | AC-28, AC-29, AC-30 |
| `LAB-DEC-023` perlindungan batas kritis | `LabValueBoundChangeRequest`, `LabValueBoundHistory` | AC-33, AC-34 |
| `LAB-DEC-019` alasan penolakan | `LabRejectionReasonService` dengan dua tingkat kewenangan | AC-26 |
| `LAB-INH-009` sampai `LAB-INH-012` | Fakta terbit per pemeriksaan; tanpa kolom finansial | AC-12, AC-13, AC-37 |
| `LAB-DEC-009` multi-unit | `LabOrder.EncounterId` tanpa pembatasan jenis kunjungan | AC-11 |

---

## 11. Amandemen 2026-09-14 — Penerimaan Sampling/Specimen

Menurunkan `LAB-DEC-038`, `LAB-DEC-039`, `LAB-DEC-040`, `LAB-DEC-041`, `LAB-DEC-042`, dan
`LAB-DEC-045` dari decision log revision 26.

> **Batas amandemen ini.** Dua bagian menu Penerimaan Sampling/Specimen **tidak dirancang di
> sini** karena masih terblokir `LAB-REQ-005`: pengusulan instansi perujuk (`LAB-DEC-043`,
> `LAB-COORD-006`) dan metode pembayaran (`LAB-DEC-046`, `LAB-DEC-047`, `LAB-COORD-007`).
> Keduanya disediakan **titik sambungnya** pada bagian 11.9, tanpa kontrak yang dikunci.

### 11.1 Gerbang prefix — sudah terbuka

`MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 21 mencatat `HealthServices |
LaboratoryManagement / Laboratory | BUSINESS DOMAIN / MODULE | Lab | ACTIVE`, dinaikkan dari
`PLANNED` pada 2026-09-02 oleh Muhammad Hamzah lewat `LAB-REQ-002`. Penghalang `QBE-MOD-002`
atas entity operasional `Lab*` dan atas migration modul Laboratorium **sudah dicabut**.

Baris riwayat yang sama menetapkan satu hal yang menentukan bentuk amandemen ini:

> *"Sekaligus menetapkan prefix data induk milik Laboratorium: entity baru memakai `Lab`,
> sehingga dua tabel batas nilai bernama `LabValueBound` dan `LabValueOption`;
> `MstLabRejectionReason` yang sudah ada diperlakukan legacy dan tidak dinamai ulang."*

Karena itu data induk jenis specimen bernama **`LabSpecimenType`**, bukan
`MstLabSpecimenType`, dan tinggal di folder Laboratorium — bukan di `MasterData`.

### 11.2 Tabel kepemilikan data — tambahan

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di sini |
|---|---|---|---|
| Jenis specimen | **Laboratorium** | Ya — dimiliki | Tidak, baru |
| **Satuan ukur** (`MstMeasurement`) | `master-data` | Ya — dibaca | **Tidak.** Dipakai ulang, lihat 11.4 |
| Wadah specimen (`LabSpecimen`) | Laboratorium | Ya — dimiliki | Tidak, diperbarui |
| Baris pemeriksaan (`LabExamination`) | Laboratorium | Ya — dimiliki | **Tidak berubah sama sekali** |

### 11.3 `LabSpecimenType` — `Baru`

| Field | Isi |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabSpecimenType.cs` |
| **Configuration** | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabSpecimenTypeConfiguration.cs` |
| **DbSet** | `DbSet<LabSpecimenType> LabSpecimenTypes` |
| **Tabel** | `public."LabSpecimenType"` |
| **Pemilik** | Laboratorium |
| **Dasar** | `LAB-DEC-040`, BR-35 |

| Kolom | Tipe | Wajib | Bawaan | Batas | Catatan |
|---|---|:---:|---|---|---|
| `Id` | `Guid` | ya | `Guid.NewGuid()` | — | PK |
| `SpecimenTypeCode` | `string` | ya | — | 32 | Unik di antara baris yang belum dihapus |
| `SpecimenTypeName` | `string` | ya | — | 128 | Nama yang dilihat petugas |
| `IsOtherBucket` | `bool` | ya | `false` | — | Penanda baris `Lainnya`. **Hanya satu baris aktif** boleh bernilai benar |
| `SortOrder` | `int` | ya | `0` | — | Urutan tampil |
| `IsActive` | `bool` | ya | `true` | — | Dinonaktifkan, tidak dihapus |
| `Description` | `string?` | tidak | `null` | 256 | Keterangan bagi petugas |

Sepuluh kolom warisan `IdentityModel` tidak diulang di sini.

**Index dan constraint.** Unique atas `SpecimenTypeCode` dengan penyaring `IsDelete = false`.
Index atas `IsActive, SortOrder` untuk daftar pilihan. `DeleteBehavior.Restrict` dari
`LabSpecimen` — jenis yang sudah dipakai wadah **tidak boleh** dihapus.

**Kenapa `IsOtherBucket` berupa kolom, bukan kode tetap `"OTHER"` di dalam source.** Kode
literal di dalam service membuat perilaku wajib-berketerangan bergantung pada ejaan sebuah
string. Satu baris data yang kodenya `OTH` alih-alih `OTHER` akan diam-diam melewati validasi.
Penanda kolom membuat aturannya melekat pada datanya sendiri.

### 11.4 `LabSpecimen` — `Diperbarui`

| Field | Isi |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabSpecimen.cs` |
| **Configuration** | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabSpecimenConfiguration.cs` — `Diperbarui` |
| **Dasar** | `LAB-DEC-040`, `LAB-DEC-041`, `LAB-DEC-042` |

**Empat kolom ditambahkan. Tidak satu pun kolom lama diubah atau dihapus.**

| Kolom | Tipe | Wajib | Bawaan | Catatan |
|---|---|:---:|---|---|
| `SpecimenTypeId` | `Guid?` | lihat catatan | `null` | FK ke `LabSpecimenType`. **Nullable di basis data**, wajib pada API untuk wadah baru — baris lama tidak punya nilainya |
| `SpecimenTypeOtherNote` | `string?` | kondisional | `null` | Wajib bila jenis terpilih ber-`IsOtherBucket`. Batas 128 |
| `VolumeAmount` | `decimal?` | lihat catatan | `null` | `numeric(12,3)`. Nullable di basis data, wajib pada API untuk wadah baru |
| `VolumeUnitId` | `Guid?` | lihat catatan | `null` | FK ke `MstMeasurement`. Wajib bila `VolumeAmount` terisi |
| `PhysicallyReceivedAt` | `DateTime?` | tidak | `null` | Waktu specimen benar-benar diterima, diisi petugas |

**Kenapa keempatnya nullable di basis data.** Tabel `LabSpecimen` sudah berisi data. Kolom
wajib tanpa nilai bawaan yang masuk akal akan menggagalkan migration atau memaksa pengisian
tebakan. Kewajibannya ditegakkan **di lapisan API untuk baris baru**, bukan oleh basis data —
sama seperti pola `Discipline` pada `LabOrder` yang sengaja dibiarkan kosong untuk pesanan
peninggalan.

**`ReceivedAt` tidak disentuh.** Maknanya dipertegas pada dokumentasi kode: *kapan datanya
masuk ke sistem*. `PhysicallyReceivedAt` adalah *kapan wadahnya sampai di meja penerimaan*.
`AC-65` mensyaratkan tidak ada satu pun endpoint yang dapat mengubah `ReceivedAt`.

**Satuan volume dipakai ulang, tidak dibuat baru.** `MstMeasurement@466a7127` sudah punya
`MeasurementCode`, `MeasurementName`, `MeasurementSymbol`, `IsDecimalAllowed`,
`DecimalPrecision`, dan — yang menentukan — penanda **`IsForLaboratory`**. Membuat daftar
satuan sendiri di Laboratorium akan melanggar `AC-49` dan melahirkan dua sumber satuan.

> **Ketidakkonsistenan yang dilaporkan, bukan diperbaiki.** `LabValueBound.Unit@466a7127`
> menyimpan satuan hasil sebagai **string bebas**, bukan penunjuk ke `MstMeasurement`. Volume
> dirancang sebagai penunjuk karena `LAB-DEC-041` justru menuntut satuan yang tidak ambigu.
> Selisih gaya antara keduanya dicatat sebagai utang teknis; `LabValueBound` **tidak** diubah
> oleh amandemen ini karena berada di luar scope-nya.

**Index.** Index atas `SpecimenTypeId` untuk laporan jenis. Index atas `PhysicallyReceivedAt`
untuk laporan penerimaan harian. `DeleteBehavior.Restrict` pada kedua FK baru.

### 11.5 `LabExamination` — **tidak berubah sama sekali**

> **Diamandemen `LAB-DEC-050` pada 2026-09-14.** Bagian ini semula merancang ruas `Quantity`
> pada `CreateLabExaminationRequest` yang memperbanyak baris. **Rancangan itu dicabut** sebelum
> sempat dibangun.

**Kenapa dicabut.** `BE-LAB-23` menemukan `LabExamination` memiliki index unik di tingkat
database atas pasangan `(SpecimenId, ProcedureId)`, dipasang
`LabExaminationConfiguration.cs` atas dasar `BR-20` dan `AC-35` pada 2026-09-01:

```csharp
builder.HasIndex(x => new { x.SpecimenId, x.ProcedureId })
    .IsUnique()
    .HasFilter("\"IsDelete\" = false");
```

`Quantity` bernilai lebih dari satu untuk jenis pemeriksaan yang sama pada wadah yang sama
karena itu **mustahil** — baris kedua ditolak service, dan bila lolos, ditolak database.

**Contoh pada `BR-33` sendiri keliru.** Glukosa Puasa dan Glukosa 2 Jam PP adalah **dua
`MstProcedure` yang berbeda** pada katalog yang tergolong benar; petugas memilih dua butir
katalog, dan Qty tidak diperlukan.

**Keadaan akhir:**

| Hal | Keadaan |
|---|---|
| Tabel `LabExamination` | **Tidak berubah** |
| DTO | **Tidak berubah** — ruas `Quantity` tidak jadi dibuat |
| Service | **Tidak berubah** |
| Migration | **Tidak ada** |
| Kontrak | `LAB-API-v1` `r9` mencabut ruas `Quantity`; `POST /lab-examinations` sama persis dengan `r6` |

`AC-37` tetap berlaku apa adanya: satu wadah layak menerbitkan kelayakan tagih sebanyak
**baris** pemeriksaan yang ditopangnya. `IsDuplo` tetap satu-satunya cara menyatakan pengerjaan
ganda atas satu pemeriksaan (`LAB-DEC-026`).

### 11.6 Titik kunci — sudah berjalan, tidak dibangun ulang

`LAB-DEC-039` **tidak memerlukan satu baris kode pun.**
`Services/LabExaminationService.cs:120-127@466a7127` sudah menolak penambahan pemeriksaan pada
wadah berstatus `Accepted` atau `Rejected`, dengan penanda `VAL-18`.

| Yang dirancang | Tindakan |
|---|---|
| Penguncian penambahan baris | **Sudah ada.** `VAL-18` |
| Penguncian penghapusan baris | **Diperiksa saat implementasi** — pastikan jalur hapus memakai penjagaan yang sama |
| Aksi `Pemeriksaan Diproses` tersendiri | **Tidak dibuat.** Dipetakan ke aksi penetapan kelayakan yang sudah ada (`AC-56`) |

### 11.7 Service dan Controller

| Nama | Status | Fungsi | Transaksi DB |
|---|---|---|---|
| `LabSpecimenTypeService` | `Baru` | Kelola data induk jenis specimen; sediakan daftar pilihan; hitung rekap pemakaian `Lainnya` | Ya, pada tulis |
| `LabSpecimenService` | `Diperbarui` | Menerima jenis, keterangan `Lainnya`, volume beserta satuannya, dan waktu penerimaan fisik | Sudah ada |
| `LabExaminationService` | `Diperbarui` | Memperbanyak baris sebanyak `Quantity` | Sudah ada |

| Controller | Status | Lokasi | Service |
|---|---|---|---|
| `LabSpecimenTypeController` | `Baru` | `Areas/HealthServices/LaboratoryManagement/Controllers/LabSpecimenTypeController.cs` | `LabSpecimenTypeService` |
| `LabSpecimenController` | `Diperbarui` | sudah ada | `LabSpecimenService` |
| `LabExaminationController` | `Diperbarui` | sudah ada | `LabExaminationService` |

**Daftar pantau `Lainnya` tidak memakai tabel baru.** Rekapnya diturunkan dengan mengelompokkan
`LabSpecimen` yang jenisnya ber-`IsOtherBucket` menurut `SpecimenTypeOtherNote`. Tabel ringkasan
tersendiri akan menjadi salinan yang bisa basi tanpa menambah satu pun jawaban baru.

### 11.8 Rencana migration

| No | Migration | Isi | Tanpa downtime | Langkah mundur |
|---:|---|---|:---:|---|
| 1 | `AddLabSpecimenType` | Tabel `LabSpecimenType` beserta index dan unique | Ya | Drop tabel — belum ada yang menunjuk |
| 2 | `SeedLabSpecimenType` | Tujuh baris awal, lihat 11.10 | Ya | Hapus baris berdasarkan kodenya |
| 3 | `AddLabSpecimenTypeAndVolumeColumns` | Lima kolom nullable pada `LabSpecimen` beserta kedua FK dan index | Ya | Drop kolom — seluruhnya nullable, tidak ada yang kehilangan data wajib |

Ketiganya berjalan berurutan dan **tidak mengunci tabel lama**, karena seluruh kolom baru
nullable dan tidak ada nilai bawaan yang perlu dihitung untuk baris existing.

**Pengisian data lama.** Baris `LabSpecimen` yang sudah ada **dibiarkan kosong**. Jenis
specimennya hanya tersimpan sebagai teks bebas pada `SpecimenDescription`, dan menebak
pemetaannya berisiko salah. `AC-61` mensyaratkan data lama tetap terbaca dan tidak dihapus.

### 11.9 Dua titik sambung yang sengaja dibiarkan terbuka

| Bagian | Keadaan | Yang sudah pasti | Yang menunggu |
|---|---|---|---|
| Pengusulan instansi perujuk | Terblokir `LAB-COORD-006` | Layar penerimaan memanggil satu endpoint milik **Master Data**; Laboratorium tidak menyimpan nama perujuk sebagai teks (`AC-69`) | Bentuk endpoint, status menunggu persetujuan, penggabungan baris |
| Metode pembayaran | Terblokir `LAB-COORD-007` | Tampilan **baca-saja** pada jalur rujukan (`LAB-FE-011`); Laboratorium tidak membaca penanda PKS (`AC-73`) | Nilai `EncounterPaymentType` baru dan cara penurunannya |

Keduanya **tidak dikunci kontraknya** di sini. Menuliskan bentuk endpoint milik modul lain
sebelum pemiliknya menjawab akan menjadi tebakan yang dibaca implementer sebagai kesepakatan.

### 11.10 Rencana data master awal

**`LabSpecimenType` — tujuh baris, diisi Laboratorium:**

| Kode | Nama | `IsOtherBucket` | Urutan |
|---|---|:---:|---:|
| `BLOOD` | Blood | tidak | 1 |
| `URINE` | Urine | tidak | 2 |
| `BODYFLUID` | Body Fluid | tidak | 3 |
| `SPUTUM` | Sputum | tidak | 4 |
| `PUS` | Pus | tidak | 5 |
| `TISSUE` | Jaringan | tidak | 6 |
| `OTHER` | Lainnya | **ya** | 99 |

**`MstMeasurement` — lima baris, diisi Master Data, bukan Laboratorium:**

| Kode | Nama | Simbol | Desimal |
|---|---|---|:---:|
| `ML` | Mililiter | `mL` | ya |
| `UL` | Mikroliter | `µL` | ya |
| `G` | Gram | `g` | ya |
| `BLOK` | Blok | `blok` | tidak |
| `SLIDE` | Slide | `slide` | tidak |

Kelimanya harus ber-`IsForLaboratory = true`.

> **Kenapa pengisiannya bukan pekerjaan Laboratorium.** `MstMeasurement` milik `master-data`.
> `LAB-DEBT-001` mencatat bahwa data induk global instansi perujuk hari ini diisi
> `LabDummyDataSeeder` — seeder milik Laboratorium — dan itu melanggar `AC-49`. Mengulanginya
> untuk satuan ukur berarti menambah utang yang sama, bukan menyelesaikan pekerjaan.
>
> **Akibatnya: tanpa kelima baris itu, kolom volume tidak dapat dipakai.** Ini ketergantungan
> nyata yang perlu dikoordinasikan, bukan sekadar catatan.

### 11.11 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| Kolom `Qty` pada `LabExamination` | `LAB-DEC-038`. Satu baris hasil tidak dapat menampung beberapa angka (`LAB-DEC-027`), dan `AC-37` menerbitkan kelayakan tagih per baris |
| Daftar satuan volume milik Laboratorium | `MstMeasurement.IsForLaboratory` sudah ada. Dua sumber satuan melanggar `AC-49` |
| Tabel rekap pemakaian `Lainnya` | Dapat diturunkan dari `LabSpecimen`; tabel ringkasan hanya menambah salinan yang bisa basi |
| Aksi `Pemeriksaan Diproses` tersendiri | `LAB-DEC-039`. Titik kunci sudah ada sebagai `VAL-18`; tombol ketiga menambah jalan tanpa menambah makna |
| Mengubah `LabValueBound.Unit` menjadi penunjuk `MstMeasurement` | Benar secara rancangan, tetapi di luar scope amandemen ini. Dicatat sebagai utang teknis |
| Migration pengisian jenis specimen dari `SpecimenDescription` | Teks bebasnya tidak dapat dipetakan tanpa menebak. `AC-61` justru meminta data lama dibiarkan utuh |

---

## 12. Amandemen 2026-09-15 — Pemesanan per disiplin dari pendaftaran

Menurunkan `LAB-DEC-055`, `LAB-DEC-056`, dan `LAB-DEC-057` dari decision log revision 29.
Diaudit pada backend `e2152709`; kedelapan berkas yang menjadi dasar bagian ini diverifikasi
**tidak berubah** sejak titik pindai capability map `466a7127`.

**Bagian kiosk sengaja tidak dirancang di sini.** `LAB-DEC-051` sampai `LAB-DEC-054` berstatus
`draft` dan tertahan `LAB-COORD-008` serta `LAB-COORD-009`; bentuk sambungannya ditulis pada
12.6 sebagai titik terbuka, bukan sebagai kontrak.

### 12.1 Masalah struktural yang ditemukan sebelum merancang

Keputusan "petugas memilih daftar pemeriksaan, lalu pesanan terbentuk" bertabrakan dengan model
yang sudah terkunci. Tiga fakta, seluruhnya dari source pada `e2152709`:

| Fakta | Bukti |
|---|---|
| `LabOrder` memegang **tepat satu** `ProcedureId` | `LabOrder.cs`; `LabOrderService.CreateAsync` |
| `LabExamination.SpecimenId` **wajib** dan bagian unique index `(SpecimenId, ProcedureId)` | `LabExaminationConfiguration.cs:15`, `:39-41` |
| `LabSpecimen` mewajibkan jenis specimen sejak `BE-LAB-21` | `VAL-51` |

Akibatnya daftar pemeriksaan yang dipilih saat pendaftaran **tidak punya tempat tinggal** sampai
wadah fisiknya dicatat — padahal `LAB-DEC-045` sengaja memisahkan layar pendaftaran dari layar
penerimaan specimen.

`LAB-DEC-057` menyelesaikannya dengan memisahkan dua konsep yang selama ini menumpang pada satu
tabel: **apa yang dipesan** dan **apa yang dikerjakan dari sebuah wadah**.

### 12.2 `LabOrderedProcedure` — `New`, milik Laboratorium

| Field | Isi |
|---|---|
| **Status** | `New` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabOrderedProcedure.cs` |
| **Configuration** | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabOrderedProcedureConfiguration.cs` |
| **Prefix** | `Lab`, sesuai registry baris 21 |
| **Dasar** | `LAB-DEC-055`, `LAB-DEC-056`, `LAB-DEC-057` |

| Kolom | Tipe | Wajib | Catatan |
|---|---|:---:|---|
| `Id` | `Guid` | ya | PK |
| `LabOrderId` | `Guid` | ya | FK ke `LabOrder`, `Restrict` |
| `ProcedureId` | `Guid` | ya | FK ke `MstProcedure`, `Restrict` |
| `ProcedureCodeSnapshot` | `string(50)` | ya | Salinan saat dipesan, pola sama dengan `LabExamination` |
| `ProcedureNameSnapshot` | `string(200)` | ya | Salinan saat dipesan |
| `DisciplineSnapshot` | `LabDiscipline?` | tidak | Disiplin **saat dipesan**. Penggolongan katalog yang berubah kemudian tidak boleh mengubah riwayat |
| `Urgency` | `LabExaminationUrgency` | ya | `Routine` bawaan. Penanda cito melekat pada pemeriksaan sejak `LAB-DEC-026` |
| `OrderedStatus` | `LabOrderedProcedureStatus` | ya | `Ordered` \| `Fulfilled` \| `Cancelled` |
| `FulfilledExaminationId` | `Guid?` | tidak | FK ke `LabExamination`, `Restrict`. Terisi ketika pemeriksaan ini benar-benar dikerjakan dari sebuah wadah |

**Index.** Unique atas `(LabOrderId, ProcedureId)` bila `IsDelete = false` — satu jenis
pemeriksaan dipesan sekali per pesanan. Ini sejajar dengan `VAL-07` pada tingkat wadah, dan
pengerjaan ganda tetap dinyatakan `IsDuplo`, bukan dengan memesan dua kali. Index biasa atas
`LabOrderId` dan `OrderedStatus`.

**Kenapa tabel baru, bukan `SpecimenId` dibuat nullable.** Membuat `LabExamination.SpecimenId`
nullable akan melubangi unique index `(SpecimenId, ProcedureId)` yang menjadi dasar `BR-20` dan
`AC-35`: di PostgreSQL dua baris ber-`NULL` **tidak** saling bentrok, sehingga penjagaan itu
bocor diam-diam. Index yang sama sudah membatalkan `BE-LAB-23`; melemahkannya sekarang berarti
membayar dua kali untuk pelajaran yang sama.

**Kenapa bukan `LabExamination` dipakai apa adanya.** `LabExamination` adalah **satuan kerja yang
lahir dari sebuah wadah** — ia membawa salinan tarif, `ChargeEligibleAt`, dan menerbitkan fakta
kelayakan tagih per baris (`AC-37`). `LabOrderedProcedure` adalah **daftar permintaan**. Keduanya
berbeda umur dan berbeda akibat finansial; menumpuknya pada satu tabel adalah persis sebab
masalah 12.1.

### 12.3 Pemecahan pesanan menurut disiplin

**Algoritmanya, diturunkan `LAB-DEC-055`:**

1. Muat `MstProcedure` untuk setiap pilihan; tolak yang bukan laboratorium, tidak aktif, atau
   tidak ditemukan (`VAL-66`).
2. Kelompokkan menurut `MstProcedure.LabDiscipline`.
3. Untuk setiap kelompok, bentuk **satu `LabOrder`** ber-`Discipline` sama dengan kunci
   kelompoknya.
4. Untuk setiap pemeriksaan pada kelompok itu, bentuk satu `LabOrderedProcedure`.
5. Seluruhnya dalam **satu transaksi**. Bila satu pemeriksaan ditolak, tidak satu pun pesanan
   terbentuk.

**Kelompok tanpa disiplin tetap dibentuk.** Pemeriksaan yang `LabDiscipline`-nya kosong
berkumpul menjadi satu pesanan ber-`Discipline` `null`. `AC-85` menyatakan keadaan itu sah dan
**tidak dicabut**; pesanan itu memang tidak muncul di ketiga layar Pemeriksaan, dan itulah
sebabnya penggolongan katalog perlu dirawat.

**`LabOrder.ProcedureId` diisi pemeriksaan pertama kelompoknya.** Kolom itu tidak dapat
dikosongkan tanpa mengubah endpoint lama, dan pembacanya yang sudah ada tetap mendapat nilai
yang masuk akal. Maknanya dipertegas pada dokumentasi kode: **penunjuk wakil**, bukan
satu-satunya pemeriksaan pesanan itu.

### 12.4 Service dan Controller

| Nama | Status | Fungsi | Transaksi DB |
|---|---|---|---|
| `LabOrderService` | `Diperbarui` | Bertambah satu method pemesanan massal yang memecah per disiplin. Method `CreateAsync` yang sudah ada **tidak disentuh** | Ya |
| `LabSpecimenService` | `Diperbarui` | Saat wadah dicatat, baris `LabOrderedProcedure` yang terpenuhi ditandai `Fulfilled` dan ditautkan ke pemeriksaannya | Sudah ada |
| `LabOrderController` | `Diperbarui` | Satu endpoint baru; endpoint lama tidak berubah | — |

### 12.5 Penjagaan yang bersifat aditif, bukan pengetatan diam-diam

`VAL-68` dan `VAL-69` menjaga agar wadah hanya memuat pemeriksaan yang memang dipesan. Keduanya
**hanya berlaku bila pesanannya memiliki baris `LabOrderedProcedure`**.

Pesanan lama — seluruhnya, karena tabelnya baru — tidak memilikinya, sehingga
`POST /lab-specimens/by-order/{labOrderId}` berperilaku **persis seperti sebelumnya** bagi
mereka. Ini disengaja: `BE-LAB-21` baru saja membuktikan berapa mahal harga ruas wajib yang
ditambahkan ke endpoint yang sedang dipakai.

### 12.6 Sambungan kiosk — terbuka penuh sejak `LAB-REQ-006`

> **Bagian ini ditulis ulang 2026-09-15.** Sebelumnya ia mencatat dua titik sambung yang
> sengaja dibiarkan terbuka karena `LAB-COORD-008` dan `LAB-COORD-009` belum dijawab. **Keduanya
> ditutup** oleh persetujuan Andry Zain lewat
> [`LAB-REQ-006`](approval-requests/2026-09-15-persetujuan-bagian-lab-di-kiosk.md), sehingga
> bentuknya kini boleh dikunci.

**Kiosk sudah ada dan sudah dipakai.** `TrxKioskScanSession`, `KioskScanSessionController`, dan
`MstKioskDevice` milik `registration-management` sudah memindai identitas dan mencocokkannya ke
`PatientId` — **16 sesi nyata, 15 cocok**. Yang ditambahkan hanya dua ruas, dan keduanya
**aditif**.

#### 12.6.1 `TrxKioskScanSession` — `Extend`, milik `registration-management`

| Kolom | Tipe | Wajib | Catatan |
|---|---|:---:|---|
| `TargetServiceId` atau nilai enum layanan | — | tidak | Layanan yang dipilih pasien; Laboratorium salah satu nilainya |
| `HasPhysicianRequest` | `bool?` | tidak | Pasien membawa permintaan dokter, atau memeriksakan diri sendiri (`LAB-DEC-052`) |

**Keduanya nullable, dan itu bukan kelonggaran.** Enam belas sesi sudah tersimpan tanpa kedua
ruas itu; kolom wajib akan menggagalkan migrationnya atau memaksa pengisian tebakan. `AC-93`
mensyaratkan tidak satu pun perilaku sesi kiosk yang sudah ada berubah.

> **Catatan pelaksanaan, ditambahkan 2026-09-15 — kolom saja belum cukup.** `BE-EXT-04`
> mendirikan kedua kolom beserta penyaring bacanya, tetapi **jalur tulisnya tidak ikut dibuka**:
> `CreateKioskScanSessionRequest` nol memuat keduanya, sehingga kolomnya berdiri tanpa satu pun
> cara mengisinya. Terbukti pada data — **16 dari 16 sesi bernilai `null`**, termasuk yang dibuat
> sesudah kolomnya ada. Ditutup `BE-EXT-04b`, yang menambahkan kedua ruas sebagai **opsional**
> pada `POST /scan-result`.
>
> **Yang belum diputuskan:** apakah kiosk menanyakan layanan **sebelum** atau **sesudah** kartu
> dipindai. Hari ini kedua ruas hanya dapat dikirim saat sesi dibuat, karena `POST /scan-result`
> adalah satu-satunya jalur tulis yang ada. Bila urutannya terbalik di lapangan, diperlukan satu
> jalur ubah tersendiri — keputusan milik `registration-management`.

**Bentuk persisnya ditetapkan pemilik `registration-management`**, bukan di sini. Yang dikunci
`LAB-REQ-006` adalah **kebutuhannya**, bukan nama kolomnya — dan blueprint ini tidak berwenang
menamai kolom pada tabel milik modul lain.

#### 12.6.2 Kunjungan — dibentuk dan ditutup Registrasi

| Butir | Ketentuan | Dasar |
|---|---|---|
| Pembentukan | Kunjungan terbentuk **begitu pasien selesai di kiosk**, dikerjakan Registrasi | `LAB-DEC-053` |
| Penutupan | Kunjungan yang tidak dilanjutkan ditutup **saat hari layanan berakhir**, otomatis, sebab "tidak dilanjutkan" | `LAB-DEC-054`, `LAB-DEC-058` |
| Biaya pendaftaran | **Gugur** bersama kunjungannya | `LAB-DEC-058` |
| Kewenangan Laboratorium | **Nol.** `AC-45` tidak dicabut — Laboratorium tidak membentuk, mengubah, maupun menutup kunjungan | `AC-45` |

#### 12.6.3 Bagaimana Laboratorium membacanya

Laboratorium **tidak menyalin** satu pun data sesi kiosk. Layar pendaftaran pasien laboratorium
membaca daftar sesi kiosk bertujuan Laboratorium yang belum diproses lewat endpoint milik
`registration-management`, lalu memakai `encounterId` yang sudah terbentuk.

**Endpoint pemesanan massal pada 12.3 tidak berubah sedikit pun karenanya.** Ia sudah menerima
`encounterId` yang sudah jadi, dari mana pun kunjungan itu berasal — kiosk, loket, atau poli.
Itulah sebabnya ia dirancang begitu sejak awal, ketika kedua penahan masih terbuka.

#### 12.6.4 Pembagian pekerjaan

Mengikuti pola `BE-EXT-01` sampai `BE-EXT-03`: perubahan pada milik modul lain dikerjakan sebagai
task berawalan `BE-EXT` pada roadmap Laboratorium, atas wewenang `LAB-REQ-006` — bukan atas
asumsi kepemilikan.

| Pekerjaan | Pemilik tabel | Bentuk task |
|---|---|---|
| Dua ruas pada `TrxKioskScanSession` beserta jalur bacanya | `registration-management` | `BE-EXT` |
| Kunjungan dibentuk dari sesi kiosk, dan ditutup otomatis akhir hari | `registration-management` | `BE-EXT` |
| Endpoint pemesanan massal per disiplin | Laboratorium | `BE-LAB` |
| Layar pendaftaran membaca daftar sesi kiosk | Laboratorium | `FE-LAB` |

#### 12.6.5 Yang tetap tertahan

| Hal | Penahan | Akibat |
|---|---|---|
| Jalur bawa permintaan dokter **luar** | `LAB-COORD-006` | Data induk instansi perujuk belum punya endpoint tulis; jalur ini belum dapat dipakai penuh walaupun kiosk sudah menanyakannya |
| Metode pembayaran piutang mitra | `LAB-COORD-007` | Tidak menahan pendaftaran maupun pemesanan |

`LAB-REQ-006` **tidak** mencakup keduanya, dan itu ditulis eksplisit pada bagian 2 dokumen itu
supaya persetujuannya tidak terbaca lebih luas daripada yang diberikan.

### 12.7 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| `LabExamination.SpecimenId` dibuat nullable | Melubangi unique index yang menjadi dasar `BR-20` dan `AC-35`; `NULL` tidak saling bentrok di PostgreSQL |
| Pendaftaran sekalian membentuk wadah | `VAL-51` memaksa jenis specimen dinyatakan sebelum sampelnya diambil, di layar yang bukan tempatnya (`LAB-DEC-045`) |
| Satu pesanan per pemeriksaan | Mencabut `LAB-DEC-055`, dan memenuhi ketiga layar Pemeriksaan dengan satu baris per jenis tes |
| Memperluas `POST /lab-orders` | Mengubah bentuk respons endpoint yang sudah dipakai — `LAB-DEC-056` menolaknya secara tegas |
| Disiplin dipindah ke `LabExamination` | Membongkar `INV-21`, `VAL-46`, dan penyaring ketiga layar Pemeriksaan sekaligus |

---


---

## 13. Rancangan 2026-09-17 — Penyimpanan pengiriman hasil ke pasien (`REC3-NEW-004`)

> **Digantikan bagian 34 (2026-11-27).** Log pengiriman, angka turunan, snapshot nomor, dan peringatan 13.7 **dipertahankan**;
> tabelnya kini `LabPatientResultDelivery` di dalam aggregate dokumen hasil pasien, menunjuk versi dokumen. Bagian ini
> dibiarkan sebagai jejak alasan.

Menurunkan `LAB-DEC-066` dari decision log. **Rancangan, bukan pelaksanaan** — alasannya ditulis
pada 13.6 dan itu bagian yang paling penting dibaca sebelum ada yang menjadwalkannya.

`LAB-DEC-066` menetapkan **angkanya**, bukan **tempatnya**, dan menyerahkan bentuk penyimpanannya
ke sini secara eksplisit.

### 13.1 Kenapa bukan satu kolom counter

Bentuk yang paling langsung adalah satu kolom `SentToPatientCount` pada `LabOrder`. Ia ditolak,
dan alasannya bukan selera:

| Pertanyaan yang pasti muncul | Counter telanjang | Log pengiriman |
|---|---|---|
| Siapa yang mengirim hasil pasien ini? | **Tidak terjawab** | Terjawab |
| Kapan dikirim? | **Tidak terjawab** | Terjawab |
| **Ke nomor mana?** | **Tidak terjawab** | Terjawab |
| Pernahkah gagal, dan kenapa? | **Tidak terjawab** — `LAB-DEC-066` justru menetapkan kegagalan **tidak** menambah angka, sehingga kegagalan menjadi tidak terlihat sama sekali | Terjawab |
| Angkanya cocok dengan kenyataan? | **Dapat melenceng** — setiap jalur yang lupa menambah, atau menambah dua kali, menghasilkan angka yang tidak dapat diperiksa terhadap apa pun | **Selalu cocok** — angkanya diturunkan, bukan disimpan |

**Yang keempat yang menentukan.** Aturan "kegagalan tidak menambah" berarti pada bentuk counter
telanjang, **pengiriman yang gagal tidak meninggalkan jejak apa pun**. Petugas melihat angka `0`
dan tidak dapat membedakan "belum pernah dicoba" dari "sudah dicoba tiga kali dan gagal terus" —
padahal `LAB-DEC-066` sendiri mengandaikan keadaan kedua itu ada, karena ia menyediakan tombol
kirim ulang **khusus** untuk sesudah kegagalan.

**Dan yang kelima menentukan cara membacanya.** Counter adalah **turunan**, bukan kolom:

```
Terkirim ke Pasien = COUNT(LabResultDelivery WHERE LabOrderId = ? AND Status = Sent AND NOT IsDelete)
```

Angka yang diturunkan tidak dapat melenceng dari kejadiannya. Ini pola yang sudah dipakai modul
ini pada `SpecimenCount` dan `AcceptedSpecimenCount` di `LabMonitoringService` — nol pola baru.

> **Satu pertimbangan kinerja ditulis supaya tidak ditemukan belakangan.** Bila kelak daftar
> menampilkan counter ini per baris, ia wajib diproyeksikan sebagai sub-query **di dalam
> proyeksi yang sama**, bukan dihitung per baris — pelajaran `BE-LAB-33`, yang mengubah daftar
> 25 baris menjadi 51 perjalanan ke database ketika dikerjakan terbalik.

### 13.2 Entity yang diusulkan — `LabResultDelivery`

Satu baris = **satu upaya pengiriman**, berhasil maupun gagal.

| Kolom | Tipe | Ketentuan |
|---|---|---|
| `Id` | `Guid` | Kunci |
| `LabOrderId` | `Guid` | FK ke `LabOrder`. **Satu nomor order = satu dokumen hasil** (`LAB-DEC-067`), sehingga pengiriman melekat pada pesanan, bukan pada pemeriksaan |
| `Channel` | `LabResultDeliveryChannel` | Hanya `WhatsApp = 1` untuk sekarang — lihat 13.4 |
| `DestinationSnapshot` | `string(64)` | **Nomor tujuan sebagaimana dipakai saat itu**, bukan penunjuk ke data induk — lihat 13.3 |
| `Status` | `LabResultDeliveryStatus` | `Sent = 1` atau `Failed = 2`. **Hanya dua** — lihat 13.5 |
| `AttemptedAt` | `DateTime` | Kapan upaya dilakukan |
| `FailureReason` | `string(512)?` | Terisi **hanya** ketika `Failed`; alasan apa adanya dari gerbang |
| `RequestedByUserId` | `Guid?` | Siapa yang menekan tombolnya. Nullable dan ber-FK ke `AspNetUsers` — **lihat peringatan 13.7** |
| *(warisan `IdentityModel`)* | | `CreateDateTime`, `CreateBy`, `IsDelete`, dan seterusnya |

**Index yang diperlukan:** `(LabOrderId, Status)` — karena satu-satunya pembacaan yang pasti
terjadi adalah pencacahan per pesanan menurut status.

### 13.3 Kenapa nomor tujuan disimpan sebagai snapshot

`RULE-016` menetapkan nomor tujuan diambil dari `MstPatient.WhatsAppNumber`. Menyimpan penunjuk
ke pasien saja **tidak cukup**: nomor itu dapat berubah, dan ketika ia berubah, catatan
pengiriman lama akan ikut berubah artinya — laporan yang kemarin berbunyi *"dikirim ke 0812-xxx"*
besok berbunyi nomor yang berbeda, **tanpa satu pun baris yang disunting**.

Untuk pengiriman **data klinis ke kanal pihak ketiga**, "ke mana sebenarnya ia pergi" adalah
pertanyaan audit, bukan kenyamanan. Pola yang sama sudah dipakai modul ini pada
`ProcedureNameSnapshot` (`BE-LAB-26`), dan alasannya identik: dokumen yang sudah terjadi tidak
boleh berubah karena data induknya diperbarui.

### 13.4 Kenapa `Channel` ada padahal nilainya cuma satu

Bukan untuk berjaga-jaga. Ia ada karena **counter-nya khusus WhatsApp**: `LAB-DEC-066` dan
`RULE-014` menyebut *"pengiriman hasil WhatsApp yang berhasil"*. Bila kelak ada kanal kedua —
surel, cetak yang diserahkan langsung — angka `Terkirim ke Pasien` **tidak boleh** ikut naik
tanpa keputusan tersendiri, dan tanpa ruas kanal pembedaan itu mustahil dibuat tanpa migration.

Nilainya tetap **satu** karena hanya satu kanal yang benar-benar disebut keputusan. Menambahkan
nilai untuk kanal yang belum diputuskan akan mendirikan pilihan yang tidak menuju ke mana-mana —
pola yang sudah berulang kali menimpa modul ini, dan yang baru ditolak lagi pada `r18`.

### 13.5 Kenapa hanya dua status, dan apa yang menentukan status ketiga

`Sent` dan `Failed` adalah **seluruh** yang dituntut `LAB-DEC-066`. Status ketiga —
`Queued`/`Pending` — **sengaja tidak dirancang**, dan alasannya bukan kehati-hatian umum:

> **Bentuk gerbangnya yang menentukan apakah status itu ada.** Gerbang yang mengirim serentak
> dan langsung menjawab berhasil/gagal **tidak pernah** membutuhkannya. Gerbang yang menerima
> titipan lalu memberi kabar belakangan **wajib** memilikinya, beserta jalur webhook, penunjuk
> pesan dari penyedia, dan kemungkinan `Delivered` terpisah dari `Sent`.
>
> Gerbang itu **belum ada** (`LAB-COORD-011`). Merancang statusnya sekarang berarti menebak
> bentuk sesuatu yang belum diputuskan siapa pun.

Ketika gerbangnya ditetapkan, tambahannya **aditif**: satu nilai enum, dan kolom penunjuk pesan
bila penyedianya memberikannya. Nol kolom di atas yang perlu diubah.

### 13.6 Kenapa migration-nya TIDAK dibuat sekarang

Ini butir yang paling penting pada bagian ini, dan ia menolak pekerjaan yang terlihat mudah.

**Tabel ini hari ini tidak punya penulis dan tidak punya pembaca.**

| | Keadaan |
|---|---|
| **Penulis** | Pengirimannya sendiri tertahan `LAB-COORD-011` — gerbang pesan dan pembangkit PDF **keduanya nol** pada platform |
| **Pembaca** | Kolom `Terkirim ke Pasien` adalah kolom **Datatable Hasil**, yaitu slice `S17`, yang tertahan `LAB-SIGN-001` |

**Modul ini sudah membayar harga persis kesalahan itu.** `BE-EXT-04` mendirikan dua kolom pada
`TrxKioskScanSession` tanpa jalur tulisnya; kolomnya berdiri **tanpa satu pun cara mengisinya**,
dan datanya membenarkan — 16 dari 16 sesi bernilai `null`, termasuk yang dibuat sesudah kolomnya
ada. `BE-EXT-04b` harus dibuat menyusul untuk menutupnya, dan dua task tertahan sementara itu.

Mendirikan `LabResultDelivery` hari ini mengulang kesalahan yang sama dengan **kedua sisi**
kosong sekaligus. Yang tertinggal hanyalah satu tabel kosong di database sungguhan, beserta
migration yang perlu dirawat, untuk kemampuan yang tidak dapat dipakai siapa pun.

**Yang dikerjakan sebagai gantinya adalah bagian ini** — supaya pada hari `LAB-COORD-011`
dijawab, pekerjaannya tinggal dilaksanakan, bukan dirancang dari nol.

### 13.7 Satu peringatan yang dibawa dari `BE-EXT-05`

`RequestedByUserId` ber-**foreign key** ke `AspNetUsers` dan **nullable**. Pelaksananya wajib
menulis **`null`**, bukan `Guid.Empty`, ketika pelakunya bukan orang.

Ini bukan kehati-hatian teoretis: `BE-EXT-05` terkena persis begitu pada 2026-09-17 —
`Guid.Empty` melanggar FK, seluruh transaksi ter-rollback, dan **tidak ada satu pun yang tampak
rusak dari luar** kecuali baris log. Cacat yang sama berpotensi ada pada `CancelledByUserId`
di `registration-management`, dan sudah dilaporkan ke sana.

### 13.8 Yang **tidak** dirancang di sini

| Hal | Alasan |
|---|---|
| Gerbang pengiriman dan pembangkit PDF | `LAB-COORD-011` — keputusan **platform**, bukan Laboratorium |
| Endpoint kirim dan kirim ulang | Bentuknya mengikuti gerbang. Merancangnya sekarang berarti menebak sinkron atau asinkron |
| Penyimpanan berkas hasil | Belum diketahui apakah berkasnya disimpan atau dibangkitkan saat diminta — itu pun ditentukan pembangkit PDF yang belum ada |
| Izin `LabResultDelivery` | `LAB-DEC-068` sudah menetapkan **siapa** (Petugas Lab dan/atau Admin), tetapi resource/permission-nya lahir bersama endpointnya |
| Persetujuan Profesor dan Dokter Lab sebagai syarat kirim | `RULE-017` — itu perkara `LAB-SIGN-001` (`LAB-OPEN-029`), bukan perkara penyimpanan |

---

## 14. Rancangan 2026-09-18 — Pengisian hasil Mikrobiologi dan Patologi Anatomi (`S4b`, `S4c`)

### 14.1 Gerbang masuk dan hasil impact scan

| Field | Nilai |
|---|---|
| Slice | `S4b` pengisian hasil Mikrobiologi; `S4c` pengisian hasil Patologi Anatomi |
| Kesiapan requirement | `READY_FOR_DOMAIN_DESIGN` — `LAB-RCG-001-r7` bagian 0B.5 dan 0B.6 |
| Kesiapan arsitektur domain | **`DOMAIN_ARCHITECTURE_READY`** — `LAB-DA-001` revision 6, bagian A3 |
| Konsep yang diturunkan | `LAB-DC-036` sampai `LAB-DC-042` |
| Invariant yang diturunkan | `INV-24` sampai `INV-31` |
| Backend SHA saat dirancang | `5ee03294` (manifest mencatat `13665452`) |
| Frontend SHA saat dirancang | `f89b728b7` (manifest mencatat `686038858`) |

**Impact scan dijalankan karena kedua SHA bergeser, dan hasilnya tiga hal.**

| # | Temuan | Dampak pada rancangan ini |
|---:|---|---|
| 1 | Backend naik **satu** commit — `5ee03294` *"updates BE modul lab"*: `OrderNumber` beserta `LabOrderNumberService`, migration `AddLabOrderNumber`, dan layanan penutupan kunjungan kiosk | **Nol.** Ia menyentuh `LabOrder`, `LabSpecimen`, dan monitoring — **nol** menyentuh `LabExamination` bagian hasil, `LabValueBound`, maupun `LabResultForm` |
| 2 | Frontend naik **satu** commit — `f89b728b7`: laporan penerimaan, jenis wadah, dan `filter-date-picker` | **Nol.** Tidak satu pun menyentuh layar hasil |
| 3 | **`S4a` — pola acuan seluruh rancangan ini — nol ada pada commit mana pun** | Lihat peringatan di bawah. Tidak memblokir rancangan, tetapi mengubah **tingkat bukti**-nya |

> ### ⚠ Temuan 3 perlu dibaca utuh, sebab ia menyentuh cara dokumen ini boleh dipercaya
>
> `LabExamination.cs` terakhir masuk commit pada `259d53ce`. Kolom pengisian hasil yang menjadi
> pola acuan bagian ini — `ResultNumeric`, `ResultOptionId`, `ResultValueBoundId`,
> `ResultUnitSnapshot`, `ExaminedAt`, `ResultEnteredAt` — **hanya ada pada working tree, belum
> di-commit**. Blueprint mencatat `S4a` *"selesai 2026-09-17"*, dan kodenya memang ada; yang
> tidak ada adalah **jejaknya di repository**.
>
> Artinya: siapa pun yang meng-clone repository hari ini — termasuk CI — **tidak akan menemukan
> `S4a`**. Rancangan ini tetap sah karena source-nya dibaca langsung dan dikutip apa adanya,
> tetapi pembacanya berhak tahu bahwa acuannya belum dapat diperiksa dari Git.
>
> **Kelas yang sama dengan `LAB-RDY-C04`** — bukti uji yang dikecualikan `.gitignore` — dan
> dicatat sebagai penahan tersendiri: **`LAB-SRC-UNCOMMITTED`**. Ia keputusan tata kelola
> pemilik repository, bukan pekerjaan desain.

### 14.2 Tabel kepemilikan data — tambahan

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di sini? |
|---|---|---|---|
| Nama organisme/kuman | **Laboratorium** — `LAB-DEC-084` | Ya | **Ya, baru.** Penelusuran menemukan **nol** data induk organisme di seluruh backend; tidak ada pemilik yang disaingi |
| Nama antibiotik untuk uji kepekaan | **Laboratorium** — `LAB-DEC-084` | Ya | **Ya, baru.** Panel uji kepekaan **bukan** formularium farmasi; bila farmasi kelak mendirikan formularium, hubungannya pemetaan antardua konsep berbeda |
| Obat/formularium farmasi | `pharmacy` | **Tidak** | **Tidak.** Ditegaskan di sini justru agar tidak ada yang menyamakan antibiotik uji kepekaan dengan obat |
| Hasil pemeriksaan | Laboratorium | Ya | Diperluas, bukan dibuat ulang |
| Pasien, dokter, kunjungan, katalog pemeriksaan, tarif | Modul masing-masing | Dirujuk | **Tidak** |

### 14.3 Class diagram — Mikrobiologi (`S4b`)

```mermaid
classDiagram
    class LabExamination {
        +Guid Id
        +Guid LabOrderId
        +LabMicrobiologyFinding? MicrobiologyFinding
        +DateTime? ExaminedAt
        +DateTime? ResultEnteredAt
    }
    class LabMicrobiologyIsolate {
        +Guid Id
        +Guid LabExaminationId
        +Guid LabOrganismId
        +string OrganismNameSnapshot
        +string Note
    }
    class LabIsolateSusceptibility {
        +Guid Id
        +Guid LabMicrobiologyIsolateId
        +Guid LabAntibioticId
        +string AntibioticNameSnapshot
        +decimal? Concentration
        +int? ZoneDiameterMm
        +LabSusceptibilityResult Result
    }
    class LabOrganism {
        +Guid Id
        +string OrganismCode
        +string OrganismName
        +bool IsActive
    }
    class LabAntibiotic {
        +Guid Id
        +string AntibioticCode
        +string AntibioticName
        +bool IsActive
    }
    LabExamination "1" --> "0..*" LabMicrobiologyIsolate : menemukan
    LabMicrobiologyIsolate "1" --> "0..*" LabIsolateSusceptibility : diuji terhadap
    LabOrganism "1" --> "0..*" LabMicrobiologyIsolate : menamai
    LabAntibiotic "1" --> "0..*" LabIsolateSusceptibility : menamai
```

### 14.4 Class diagram — Patologi Anatomi (`S4c`)

```mermaid
classDiagram
    class LabExamination {
        +Guid Id
        +Guid LabOrderId
        +string PathologyMacroscopic
        +string PathologyMicroscopic
        +string PathologyConclusion
        +DateTime? ExaminedAt
        +DateTime? ResultEnteredAt
    }
    class LabValueBound {
        +Guid Id
        +Guid ProcedureId
        +LabResultForm ResultForm
    }
    LabValueBound "1" --> "0..*" LabExamination : menentukan bentuk hasil
```

> **Patologi Anatomi nol tabel baru, dan itu bukan kelalaian.** `LAB-DA-001` menetapkan laporan
> PA sebagai **`VALUE_OBJECT`** — ketiga bagiannya wajib terisi, nol konsep lain menunjuk
> kepadanya, dan ia berubah sebagai satu kesatuan. Konsekuensi teknisnya langsung: ia menjadi
> **tiga kolom pada `LabExamination`**, sederajat dengan `ResultNumeric` milik Patologi Klinik —
> bukan tabel tersendiri.

### 14.5 `LabOrganism` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabOrganism.cs` |
| Kategori | Data induk Laboratorium |
| Tanggung jawab utama | Menyimpan daftar organisme yang boleh dilaporkan laboratorium ini. Analis memilih dari daftar, tidak mengetik bebas — supaya satu kuman yang sama tidak tertulis empat cara dan pola resistensi dapat dihitung |
| Field penting | `OrganismCode` (unik, maks 32), `OrganismName` (maks 200), `IsActive` (bawaan `true`) |
| Navigation property dan relasi | Ditunjuk banyak `LabMicrobiologyIsolate` |
| Pemakaian dalam alur bisnis | Dipakai saat analis mencatat kuman yang tumbuh pada biakan |
| Catatan desain | **Prefix `Lab`, bukan `Mst`** — mengikuti `LAB-OPEN-021` yang dijawab Muhammad Hamzah dan sudah melahirkan `LabValueBound`/`LabValueOption`. `MstLabRejectionReason` memakai pola lama dan **tidak** menjadi acuan. `IsActive=false` **tidak** menghapus isolat lama (`INV-31`) |
| Ekuivalen model lama | — |

### 14.6 `LabAntibiotic` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabAntibiotic.cs` |
| Kategori | Data induk Laboratorium |
| Tanggung jawab utama | Menyimpan panel antibiotik yang diuji kepekaannya di laboratorium ini |
| Field penting | `AntibioticCode` (unik, maks 32), `AntibioticName` (maks 200), `IsActive` |
| Navigation property dan relasi | Ditunjuk banyak `LabIsolateSusceptibility` |
| Pemakaian dalam alur bisnis | Dipakai saat analis mencatat hasil uji kepekaan per antibiotik |
| Catatan desain | **Bukan obat, dan bukan formularium farmasi.** Menyamakan keduanya akan menyeret modul ini ke ownership `pharmacy` tanpa dasar. Isinya keputusan laboratorium tentang panel ujinya sendiri |
| Ekuivalen model lama | — |

### 14.7 `LabMicrobiologyIsolate` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabMicrobiologyIsolate.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan **satu organisme yang ditemukan tumbuh** pada satu pemeriksaan. Barisnya ditambah dan dikurangi selama biakan dibaca |
| Field penting | `LabExaminationId`, `LabOrganismId`, `OrganismNameSnapshot` (maks 200), `Note` (maks 500, opsional) |
| Navigation property dan relasi | Milik `LabExamination`; menunjuk `LabOrganism`; punya banyak `LabIsolateSusceptibility` |
| Pemakaian dalam alur bisnis | Dibuat analis ketika kuman teridentifikasi; dihapus bila ternyata keliru |
| Catatan desain | **`OrganismNameSnapshot` wajib diisi saat baris dibuat**, mengikuti alasan `ResultUnitSnapshot` pada `S4a`: nama data induk yang diperbarui **tidak boleh berlaku surut** pada hasil yang sudah tercetak. Penunjuk dan snapshot **keduanya** disimpan — penunjuk untuk menghitung, snapshot untuk membaca ulang |
| Ekuivalen model lama | — |

### 14.8 `LabIsolateSusceptibility` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabIsolateSusceptibility.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan hasil pengujian **satu antibiotik terhadap satu isolat**: kadarnya, lebar zona hambat, dan kesimpulan `R`/`I`/`S` |
| Field penting | `LabMicrobiologyIsolateId`, `LabAntibioticId`, `AntibioticNameSnapshot` (maks 200), `Concentration` (`decimal(18,4)`, opsional), `ZoneDiameterMm` (`int`, opsional), `Result` (`LabSusceptibilityResult`, wajib) |
| Navigation property dan relasi | Milik `LabMicrobiologyIsolate`; menunjuk `LabAntibiotic` |
| Pemakaian dalam alur bisnis | Diisi analis setelah membaca zona hambat pada cawan |
| Catatan desain | **Baris ini tidak dapat berpindah isolat** (`INV-27`) — memindahkannya berarti mengubah temuan pasien. `Result` **wajib**: baris kepekaan tanpa kesimpulan `R`/`I`/`S` tidak punya arti klinis |
| Ekuivalen model lama | — |

### 14.9 `LabExamination` — `Diperbarui`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabExamination.cs` |
| Kategori | Transaksi Laboratorium |
| **Kolom yang ditambahkan** | `MicrobiologyFinding` (`LabMicrobiologyFinding?`, nullable) — status **temuan**, bukan status lifecycle;<br>`PathologyMacroscopic` (`string?`, maks 4000);<br>`PathologyMicroscopic` (`string?`, maks 4000);<br>`PathologyConclusion` (`string?`, maks 4000) |
| Kolom yang **tidak** ditambahkan | **Nol status hasil** — `INV-29`. Nol penanda `Definitif` — `LAB-DEC-081`. Nol ruas waktu baru: `ExaminedAt` dan `ResultEnteredAt` sudah ada dan dipakai apa adanya |
| Navigation property dan relasi | Bertambah: punya banyak `LabMicrobiologyIsolate` |
| Catatan desain | Keempat kolom baru **nullable**, sebab satu pemeriksaan hanya memakai **satu** bentuk hasil (`INV-24`). Pemeriksaan berbentuk angka nol mengisi keempatnya; pemeriksaan PA nol mengisi `MicrobiologyFinding` |
| Ekuivalen model lama | — |

### 14.10 Enum

| Enum | Lokasi | Status | Nilai | Bawaan |
|---|---|---|---|---|
| `LabResultForm` | `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` | **`Diperbarui`** | `Numeric = 1`, `Choice = 2`, **`MicrobiologyStructured = 3`**, **`AnatomicPathologyNarrative = 4`** | — |
| `LabMicrobiologyFinding` | file yang sama | **`Baru`** | `Normal = 1`, `Positive = 2`, `Negative = 3` | tidak ada; kolomnya nullable |
| `LabSusceptibilityResult` | file yang sama | **`Baru`** | `Resistant = 1`, `Intermediate = 2`, `Sensitive = 3` | tidak ada; wajib diisi |

> **Penambahan `LabResultForm` bersifat aditif dan nomornya tidak bergeser.** `Numeric` tetap
> `1` dan `Choice` tetap `2`; baris `LabValueBound` yang sudah ada nol terdampak.

### 14.11 Configuration

| File | Lokasi | Status | Relasi yang diatur | Index | `DeleteBehavior` |
|---|---|---|---|---|---|
| `LabOrganismConfiguration.cs` | `Repositories/Configurations/HealthServices/LaboratoryManagement/` | `Baru` | — | **unik** pada `OrganismCode` | — |
| `LabAntibioticConfiguration.cs` | folder yang sama | `Baru` | — | **unik** pada `AntibioticCode` | — |
| `LabMicrobiologyIsolateConfiguration.cs` | folder yang sama | `Baru` | → `LabExamination`, → `LabOrganism` | `LabExaminationId` | **`Restrict`** pada keduanya |
| `LabIsolateSusceptibilityConfiguration.cs` | folder yang sama | `Baru` | → `LabMicrobiologyIsolate`, → `LabAntibiotic` | `LabMicrobiologyIsolateId`; **unik** pada (`LabMicrobiologyIsolateId`, `LabAntibioticId`) | **`Restrict`** pada keduanya |
| `LabExaminationConfiguration.cs` | folder yang sama | `Diperbarui` | Bertambah relasi ke `LabMicrobiologyIsolate` | — | — |

> **`DeleteBehavior.Restrict` dipilih untuk seluruh relasi klinis**, mengikuti konvensi backend
> dan alasannya: histori transaksi tidak boleh terhapus berantai. Penghapusan baris isolat
> dilakukan lewat penandaan `IsDelete` milik `IdentityModel`, bukan penghapusan sungguhan —
> dan itu yang memenuhi kebutuhan jejak audit `LAB-DA-001` A3.11.

> **Index unik (`LabMicrobiologyIsolateId`, `LabAntibioticId`) perlu dibaca hati-hati.** Ia
> mencegah satu antibiotik diuji dua kali terhadap isolat yang sama — yang memang tidak masuk
> akal secara laboratorium. Tetapi karena penghapusan bersifat penandaan, **baris yang sudah
> ditandai hapus akan tetap menempati kunci itu**. Index unik karena itu **wajib dibatasi pada
> baris yang belum ditandai hapus** (*partial index*), persis masalah yang sudah pernah
> ditemukan `LAB-CONFLICT-005` pada index `(SpecimenId, ProcedureId)`. Menyalinnya tanpa
> pembatas akan mengulang cacat yang sama.

### 14.12 Service dan Controller

| Nama | Lokasi | Status | Fungsi utama | Dipanggil | Membuka transaksi DB |
|---|---|---|---|---|---|
| `LabExaminationService` | `Areas/HealthServices/LaboratoryManagement/Services/` | `Diperbarui` | Bertambah: mencatat hasil Mikrobiologi berstruktur dan laporan Patologi Anatomi, beserta penegakan `INV-24`..`INV-31` | `LabExaminationController` | **Ya** — satu pemeriksaan beserta isolat dan kepekaannya disimpan sebagai satu kesatuan |
| `LabExaminationController` | `Areas/HealthServices/LaboratoryManagement/Controllers/` | `Diperbarui` | Bertambah jalur hasil per bentuk | — | Tidak |
| `LabOrganismController` | folder yang sama | `Baru` | CRUD data induk organisme | — | Tidak — CRUD sederhana, `ApplicationDbContext` langsung sesuai konvensi |
| `LabAntibioticController` | folder yang sama | `Baru` | CRUD data induk antibiotik | — | Tidak |

### 14.13 Arsitektur folder — tambahan

```text
Areas/HealthServices/LaboratoryManagement/
├── Models/
│   ├── LabExamination.cs                   # Diperbarui — 4 kolom
│   ├── LabOrganism.cs                      # Baru
│   ├── LabAntibiotic.cs                    # Baru
│   ├── LabMicrobiologyIsolate.cs           # Baru
│   ├── LabIsolateSusceptibility.cs         # Baru
│   └── MstLabRejectionReason.cs            # Sudah ada — prefix Mst, pola LAMA; jangan ditiru
├── Enums/
│   └── LaboratoryEnums.cs                  # Diperbarui — 1 enum diperluas, 2 enum baru
├── Services/
│   └── LabExaminationService.cs            # Diperbarui
└── Controllers/
    ├── LabExaminationController.cs         # Diperbarui
    ├── LabOrganismController.cs            # Baru
    └── LabAntibioticController.cs          # Baru

Repositories/Configurations/HealthServices/LaboratoryManagement/
├── LabExaminationConfiguration.cs          # Diperbarui
├── LabOrganismConfiguration.cs             # Baru
├── LabAntibioticConfiguration.cs           # Baru
├── LabMicrobiologyIsolateConfiguration.cs  # Baru
└── LabIsolateSusceptibilityConfiguration.cs # Baru
```

> **Catatan penempatan data induk.** Aturan struktur backend menempatkan model `Mst*` di
> `Areas/<Domain>/MasterData/Models/`. Laboratorium **menyimpang**: `MstLabRejectionReason`
> tinggal di dalam folder submodulnya. Rancangan ini **tidak meniru penyimpangan itu dan tidak
> pula merapikannya** — ia memakai jalan ketiga yang sudah disahkan modul ini sendiri lewat
> `LAB-OPEN-021`: **prefix `Lab`, di dalam submodul**, sama seperti `LabValueBound` dan
> `LabValueOption` yang sudah berdiri. Perapian `MstLabRejectionReason` tetap utang teknis
> tersendiri dan **bukan** bagian scope ini.

### 14.14 Status model dan dampak migration

| Model | Status | Dampak migration |
|---|---|---|
| `LabOrganism` | `Baru` | Satu tabel + index unik `OrganismCode` |
| `LabAntibiotic` | `Baru` | Satu tabel + index unik `AntibioticCode` |
| `LabMicrobiologyIsolate` | `Baru` | Satu tabel + dua FK + index |
| `LabIsolateSusceptibility` | `Baru` | Satu tabel + dua FK + index + **partial unique index** |
| `LabExamination` | `Diperbarui` | **Empat kolom nullable**: `MicrobiologyFinding` (`int?`), `PathologyMacroscopic`/`PathologyMicroscopic`/`PathologyConclusion` (`varchar(4000)?`) |

### 14.15 Rencana migration

| # | Migration | Tanpa downtime? | Cara mundur |
|---:|---|---|---|
| 1 | `AddLabMicrobiologyAndPathologyMasterData` — `LabOrganism`, `LabAntibiotic` | **Ya** — dua tabel baru, nol pembaca lama | `Down` menghapus kedua tabel; aman selama belum terisi |
| 2 | `AddLabExaminationPathologyAndFindingColumns` — empat kolom pada `LabExamination` | **Ya** — seluruhnya nullable, nol pengisian data lama dibutuhkan | `Down` menghapus keempat kolom |
| 3 | `AddLabMicrobiologyIsolateAndSusceptibility` — dua tabel transaksi beserta FK dan index | **Ya** | `Down` menghapus kedua tabel |

**Urutannya mengikat**: langkah 3 menunjuk tabel langkah 1, dan langkah 1 tidak menunjuk apa pun.

> **Pengisian data lama: nol.** Seluruh kolom baru nullable, dan seluruh tabel baru kosong.
> Pemeriksaan yang sudah ada berbentuk `Numeric` atau `Choice`, dan tidak satu pun membaca
> kolom baru ini.

### 14.16 Rencana data master awal

**Bagian ini yang paling mudah dilewati, dan `LAB-DEC-084` justru mewajibkannya.**

| Tabel | Isi minimum agar modul dapat dipakai | Siapa yang menyediakan |
|---|---|---|
| `LabOrganism` | Daftar organisme yang lazim dilaporkan laboratorium ini | Kepala instalasi bersama `DR-LAB-002` |
| `LabAntibiotic` | Panel antibiotik yang benar-benar diuji di laboratorium ini | Kepala instalasi bersama `DR-LAB-002` |

> ### ⚠ Dua tabel ini **wajib** punya jalur tulisnya sendiri sejak hari pertama
>
> Modul ini sudah dua kali menemukan pola yang sama, dan keduanya masih terbuka hari ini:
>
> | Penahan | Apa yang terjadi |
> |---|---|
> | `LAB-COORD-006` | Data induk instansi perujuk **nol punya endpoint tulis sama sekali**; satu-satunya pengisinya seeder |
> | `MST-POS-WRITE` | `MstPosition` dan `MstDepartment` juga nol; barisnya harus disisipkan lewat SQL langsung ke basis data |
>
> Karena itu `LabOrganismController` dan `LabAntibioticController` **bukan pelengkap** — keduanya
> bagian dari definisi selesai slice ini. **Tabel data induk tanpa cara mengisinya adalah
> kegagalan yang sudah terbukti berulang di modul ini, bukan risiko teoretis.**
>
> Satu hal lagi yang perlu diketahui: `LabDummyDataSeeder.cs` sedang **dalam keadaan terhapus
> (staged)** pada working tree. Bila jalur tulisnya bergantung pada seeder, ia bergantung pada
> berkas yang sedang dihapus.

### 14.17 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel `LabPathologyReport` tersendiri | Laporan PA adalah `VALUE_OBJECT` (`LAB-DA-001` A3.6): ketiga bagiannya wajib, nol yang menunjuknya, dan ia berubah sebagai satu kesatuan. Tabel tersendiri menambah join tanpa menambah makna |
| Kolom status hasil dalam bentuk apa pun | `LAB-DEC-080` dan `INV-29`. Ditolak **secara eksplisit** karena inilah yang paling mungkin diusulkan ulang implementer |
| Kolom `IsDefinitive` pada hasil Mikrobiologi | `LAB-DEC-081` mengeluarkannya dari Rilis 1 |
| Penilaian kritis otomatis atas hasil Mikrobiologi | `INV-28`; BR-23 menyatakan bakteri resisten adalah **penilaian klinis**, bukan perbandingan angka |
| Tabel gambar hasil (`LAB-DC-039`) | Menunggu `DEC-LAB-016` — privasi penyimpanan belum diputuskan |
| Menyatukan `LabAntibiotic` dengan data induk obat farmasi | Dua konsep berbeda. Panel uji kepekaan bukan formularium |
| Jalur validasi, rilis, dan koreksi hasil | `S4`, `S4d`, `S4e`, `S6` — seluruhnya di luar scope, dan `DEC-LAB-011` masih menahan ketiga slice validasi |

### 14.18 Traceability

| Requirement | Keputusan | Konsep domain | Model | Invariant |
|---|---|---|---|---|
| BR-23 bentuk Mikrobiologi berstruktur | `LAB-DEC-027` | `LAB-DC-036`, `LAB-DC-037` | `LabMicrobiologyIsolate`, `LabIsolateSusceptibility` | `INV-24`, `INV-26`, `INV-27` |
| BR-23 bentuk narasi Patologi Anatomi | `LAB-DEC-027` | `LAB-DC-038` | 3 kolom pada `LabExamination` | `INV-24`, `INV-25` |
| Data induk terkendali | `LAB-DEC-084` | `LAB-DC-041`, `LAB-DC-042` | `LabOrganism`, `LabAntibiotic` | `INV-30`, `INV-31` |
| Nol status hasil | `LAB-DEC-080` | — | — | `INV-29` |
| Nol penilaian kritis otomatis | BR-23 | — | — | `INV-28` |

---

## 15. Rancangan 2026-09-18 sore — `S4c` DIRANCANG ULANG sesudah `LAB-EVD-003`

> **Bagian ini MENGGANTI bagian 14 sejauh menyangkut Patologi Anatomi.** Bagian 14 untuk
> Mikrobiologi — `LabOrganism`, `LabAntibiotic`, `LabMicrobiologyIsolate`,
> `LabIsolateSusceptibility` — **tetap berlaku apa adanya**.

Menurunkan `LAB-DA-001` revision 7 bagian A4, dan `LAB-DEC-085` sampai `LAB-DEC-094`.

| Field | Nilai |
|---|---|
| Kesiapan arsitektur | **`DOMAIN_ARCHITECTURE_READY`**, berdiri sendiri |
| Backend SHA | `5ee03294` — **tidak bergeser** sejak rancangan bagian 14 |
| Frontend SHA | `f89b728b7` — tidak bergeser |
| Kontrak | Menuntut **`LAB-API-v1` `r25`**; `r24` bagian 19.3 sudah `superseded` |

### 15.1 Koreksi atas bagian 14 yang wajib dibaca lebih dulu

> **Tiga kolom `Pathology*` pada `LabExamination` DICABUT dari rencana.** Bagian 14.9 merancang
> `PathologyMacroscopic`, `PathologyMicroscopic`, dan `PathologyConclusion` sebagai kolom pada
> `LabExamination`. **`LAB-DEC-085` memindahkan hasil PA ke tingkat pesanan**, sehingga ketiganya
> **nol dipakai siapa pun**.
>
> | Kolom `BE-LAB-45` | Keadaan sesudah revision ini |
> |---|---|
> | `MicrobiologyFinding` | ✅ **Tetap** — dipakai `S4b` |
> | `PathologyMacroscopic` | ❌ **Dicabut** |
> | `PathologyMicroscopic` | ❌ **Dicabut** |
> | `PathologyConclusion` | ❌ **Dicabut** |
>
> **`BE-LAB-45` belum dikerjakan**, sehingga pencabutan ini nol biaya. Bila ia sudah dibangun,
> yang tertinggal adalah tiga kolom `varchar(4000)` yang nol punya penulis dan nol punya
> pembaca — **persis `BE-EXT-04`** yang sudah pernah dibayar modul ini.

**`LabResultForm.AnatomicPathologyNarrative` tetap ada, dengan arti yang dipertegas:** ia menandai
bahwa pemeriksaan itu **hasilnya tidak diisi per pemeriksaan** — melainkan pada laporan tingkat
pesanan. Tanpa penanda itu, jalur pengisian per pemeriksaan tidak punya cara menolak pemeriksaan PA.

### 15.2 Tabel kepemilikan data — tambahan

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di sini? |
|---|---|---|---|
| Parameter laporan Patologi Anatomi | **Laboratorium** | Ya | **Ya, baru.** Nol data induk sejenis di mana pun |
| Kategori Patologi Anatomi | **Laboratorium** | Ya | **Ya, baru** |
| Pemetaan jenis pemeriksaan → kategori PA | **Laboratorium** | Ya | **Ya, baru.** Katalognya sendiri tetap milik `master-data` dan **nol disentuh** |
| Jenis pemeriksaan | `master-data` | Dirujuk | **Tidak** |
| Identitas analis penanggung jawab | Tenaga kerja / platform | Dirujuk | **Tidak.** Nol salinan |

### 15.3 Class diagram — laporan Patologi Anatomi

```mermaid
classDiagram
    class LabOrder {
        +Guid Id
        +LabDiscipline Discipline
    }
    class LabPathologyOrderContext {
        +Guid Id
        +Guid LabOrderId
        +string InitialDiagnosis
        +string RelevantHistory
        +DateTime? LastMenstrualPeriod
        +string ClinicalNote
    }
    class LabPathologyReport {
        +Guid Id
        +Guid LabOrderId
        +LabPathologyFindingStatus? FindingStatus
        +Guid? AnalystUserId
        +DateTime? FinalizedAt
        +Guid? FinalizedByUserId
        +int ReopenCount
    }
    class LabPathologyReportValue {
        +Guid Id
        +Guid LabPathologyReportId
        +Guid LabPathologyParameterId
        +string ParameterNameSnapshot
        +string Value
    }
    LabOrder "1" --> "0..1" LabPathologyOrderContext : konteks klinis
    LabOrder "1" --> "0..1" LabPathologyReport : menghasilkan
    LabPathologyReport "1" --> "0..*" LabPathologyReportValue : berisi
```

### 15.4 Class diagram — data induk Patologi Anatomi

```mermaid
classDiagram
    class LabPathologyParameter {
        +Guid Id
        +string ParameterCode
        +string ParameterName
        +int SortOrder
        +bool IsActive
    }
    class LabPathologyCategory {
        +Guid Id
        +string CategoryCode
        +string CategoryName
        +bool IsActive
    }
    class LabPathologyParameterCategory {
        +Guid Id
        +Guid LabPathologyParameterId
        +Guid LabPathologyCategoryId
        +bool IsRequired
    }
    class LabProcedurePathologyCategory {
        +Guid Id
        +Guid ProcedureId
        +Guid LabPathologyCategoryId
    }
    LabPathologyParameter "1" --> "1..*" LabPathologyParameterCategory : berlaku bagi
    LabPathologyCategory "1" --> "1..*" LabPathologyParameterCategory : memakai
    LabPathologyCategory "1" --> "0..*" LabProcedurePathologyCategory : menggolongkan
```

### 15.5 `LabPathologyReport` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabPathologyReport.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan **satu laporan diagnostik per pesanan** Patologi Anatomi, beserta status temuan, penanggung jawab analis, dan fakta finalisasinya |
| Field penting | `LabOrderId` (**unik**), `FindingStatus` (`LabPathologyFindingStatus?`), `AnalystUserId` (`Guid?`), `FinalizedAt`, `FinalizedByUserId`, `ReopenCount` (`int`, bawaan `0`) |
| Navigation property dan relasi | Milik `LabOrder`; punya banyak `LabPathologyReportValue` |
| Pemakaian dalam alur bisnis | Dibuat saat patolog pertama kali menyimpan isian; difinalkan saat ia menyatakan selesai |
| Catatan desain | **Nol kolom status lifecycle** (`INV-36`). **Nol kolom `IssuedAt` maupun `EffectiveAt`** — keduanya diturunkan (`INV-38`). `AnalystUserId` **nullable dan sengaja tanpa foreign key**, mengikuti `ResultEnteredByUserId` pada `LabExamination` dan peringatan `REG-ACTOR-FK` |
| Ekuivalen model lama | — |

### 15.6 `LabPathologyReportValue` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabPathologyReportValue.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan **nilai satu parameter** pada satu laporan |
| Field penting | `LabPathologyReportId`, `LabPathologyParameterId`, `ParameterNameSnapshot` (maks 200), `Value` (`text`, tanpa batas panjang — `RULE-011`) |
| Navigation property dan relasi | Milik `LabPathologyReport`; menunjuk `LabPathologyParameter` |
| Catatan desain | **Satu parameter muncul sekali per laporan** — index unik parsial. `Value` bertipe `text`, bukan `varchar(n)`: `RULE-011` menyatakan nol batas panjang, dan makroskopik patologi memang dapat panjang |
| Ekuivalen model lama | — |

### 15.7 `LabPathologyOrderContext` — `Baru`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabPathologyOrderContext.cs` |
| Kategori | Transaksi Laboratorium |
| Tanggung jawab utama | Menyimpan konteks klinis yang **ditulis dokter pemesan** dan dibaca patolog |
| Field penting | `LabOrderId` (**unik**), `InitialDiagnosis` (`text`), `RelevantHistory` (`text?`), `LastMenstrualPeriod` (`date?`), `ClinicalNote` (`text?`) |
| Catatan desain | **Seluruhnya nullable pada tingkat kolom**, dan itu disengaja: `ARCH-GAP-LAB-07` menyatakan alur pemesanan sudah berjalan, sehingga pesanan lama **nol terdampak**. `LastMenstrualPeriod` hanya bermakna bagi sitologi ginekologi; kewajibannya ditegakkan **aturan bisnis**, bukan kolom |
| Ekuivalen model lama | — |

### 15.8 Data induk — empat tabel

| Model | Status | Lokasi | Field penting | Catatan |
|---|---|---|---|---|
| `LabPathologyParameter` | `Baru` | `Areas/HealthServices/LaboratoryManagement/Models/` | `ParameterCode` (unik, 32), `ParameterName` (200), `SortOrder`, `IsActive` | **Prefix `Lab`**, sesuai `LAB-OPEN-021`. Lima belas baris awal |
| `LabPathologyCategory` | `Baru` | folder yang sama | `CategoryCode` (unik, 32), `CategoryName` (128), `IsActive` | Empat baris awal. **Tabel, bukan enum** — kategori kelima kelak cukup menambah data |
| `LabPathologyParameterCategory` | `Baru` | folder yang sama | `LabPathologyParameterId`, `LabPathologyCategoryId`, `IsRequired` (`bool`) | Unik parsial pada pasangannya. `IsRequired` inilah yang menegakkan `INV-34` |
| `LabProcedurePathologyCategory` | `Baru` | folder yang sama | `ProcedureId` (**unik**), `LabPathologyCategoryId` | Satu jenis pemeriksaan tepat satu kategori. **Ketiadaannya bermakna** (`INV-39`) |

### 15.9 Enum

| Enum | Status | Nilai |
|---|---|---|
| `LabPathologyFindingStatus` | **`Baru`** | `Normal = 1`, `NeedsAttention = 2`, `Critical = 3` |
| `LabResultForm` | tidak berubah | Nilai `AnatomicPathologyNarrative = 4` **artinya dipertegas**: hasil tidak diisi per pemeriksaan |

### 15.10 Configuration

| File | Status | Index | `DeleteBehavior` |
|---|---|---|---|
| `LabPathologyReportConfiguration.cs` | `Baru` | **Unik parsial** pada `LabOrderId` | `Restrict` ke `LabOrder` |
| `LabPathologyReportValueConfiguration.cs` | `Baru` | **Unik parsial** `(LabPathologyReportId, LabPathologyParameterId)` | `Restrict` pada keduanya |
| `LabPathologyOrderContextConfiguration.cs` | `Baru` | **Unik parsial** pada `LabOrderId` | `Restrict` |
| `LabPathologyParameterConfiguration.cs` | `Baru` | Unik parsial `ParameterCode` | — |
| `LabPathologyCategoryConfiguration.cs` | `Baru` | Unik parsial `CategoryCode` | — |
| `LabPathologyParameterCategoryConfiguration.cs` | `Baru` | **Unik parsial** `(ParameterId, CategoryId)` | `Restrict` |
| `LabProcedurePathologyCategoryConfiguration.cs` | `Baru` | **Unik parsial** `ProcedureId` | `Restrict` |

> **Seluruh index unik di atas WAJIB PARSIAL** dengan pembatas `IsDelete = false`. Alasannya sama
> dengan `BE-LAB-47` dan `LAB-CONFLICT-005`: penghapusan bersifat penandaan, sehingga baris
> tertandai hapus tetap menempati kuncinya. **Tujuh index, tujuh kesempatan mengulang kesalahan
> yang sama.**

### 15.11 Status model dan rencana migration

| # | Migration | Tanpa downtime? | Cara mundur |
|---:|---|---|---|
| 1 | `AddLabPathologyMasterData` — parameter, kategori, keberlakuan, pemetaan | **Ya** — empat tabel baru | `DROP TABLE` |
| 2 | `AddLabPathologyReport` — laporan, nilai, konteks klinis | **Ya** — tiga tabel baru | `DROP TABLE` |
| 3 | `AddLabPathologyFindingStatusEnum` | Termasuk langkah 2 | — |

**Urutannya mengikat**: langkah 2 menunjuk tabel langkah 1.

**Pengisian data lama: nol.** Seluruh tabel baru kosong, dan nol kolom ditambahkan ke tabel yang
sudah berisi data — **konteks klinis pun tabel tersendiri**, bukan kolom pada `LabOrder`.

### 15.12 Rencana data master awal — dan ini yang paling menentukan halaman ini berguna atau tidak

| Tabel | Isi minimum | Penyedia |
|---|---|---|
| `LabPathologyCategory` | **4 baris**: Histologi, Sitologi Ginekologi, Sitologi Non-Ginekologi, Imunohistokimia | Tetap; dari `LAB-EVD-003` |
| `LabPathologyParameter` | **15 baris** sesuai BR-23 dan `LAB-EVD-003` bagian 5.6 | Tetap; dari artifact |
| `LabPathologyParameterCategory` | **19 pasangan**: Histologi 3, Sitologi Non-Gin 3, Sitologi Gin 3, IHK 10 — dengan **empat** parameter dipakai **dua kategori** (`Makroskopik`, `Mikroskopik`, `Kesimpulan` pada Histologi + Sitologi Non-Gin; `Anjuran` pada Sitologi Gin + IHK), sehingga 15 parameter menghasilkan 19 pasangan. **Dikoreksi 2026-09-18 dari `21`** — lihat catatan di bawah | Tetap; dari artifact |
| `LabProcedurePathologyCategory` | **Sebanyak jenis pemeriksaan PA yang ada di katalog** | **Kepala instalasi bersama `DR-LAB-003`** — keyword artifact dipakai sebagai alat bantu pengisian awal sekali |

> ### ⚠ Baris keempat adalah penahan nyata, dan ia bukan pekerjaan programmer
>
> Tiga baris pertama **tetap** dan dapat diseed bersama migration. Baris keempat **tidak**: ia
> bergantung pada jenis pemeriksaan PA yang benar-benar ada di katalog rumah sakit ini.
>
> **Tanpa pemetaan itu terisi, nol pemeriksaan PA punya kategori — dan `INV-39` menetapkan sistem
> nol menebak. Akibatnya nol parameter muncul di layar, dan halaman hasil PA kosong sama sekali.**
>
> Keyword `HISTO`, `PAPSMEAR`, `LBC`, `HPV`, `NON GINEKOLOGI`, dan `IHK` dipakai untuk
> **membangkitkan usulan pemetaan awal**, lalu diperiksa manusia. Sesudah itu keyword pensiun
> (`LAB-DEC-087`).

### 15.13 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tiga kolom `Pathology*` pada `LabExamination` | **Dicabut dari bagian 14.** Hasil PA kini per pesanan (`LAB-DEC-085`) |
| Kolom `IssuedAt` dan `EffectiveAt` | `INV-38`, `LAB-DEC-092`. Keduanya diturunkan — **menyimpannya berarti dua sumber kebenaran** |
| Kolom status `Draft`/`Final` | `LAB-DEC-088`, `INV-36`. Dibaca dari `FinalizedAt` |
| Tabel terpisah per kategori | `LAB-DA-001` A4.4 — penggabungan lintas tabel adalah bagian tersulitnya, tanpa imbalan |
| Empat kolom konteks klinis pada `LabOrder` | `LAB-DEC-091`. `LabOrder` dipakai tiga disiplin |
| Data induk analis milik Laboratorium | Duplikasi data induk tenaga kerja |
| Tabel gambar, ruas HL7, cetak bilingual | `DEC-LAB-016`, `LAB-COORD-012`, `LAB-COORD-013` |
| Jalur validasi dan rilis | `S4e`, tertahan `DEC-LAB-011` |

### 15.14 Traceability

| Requirement | Keputusan | Konsep | Model | Invariant |
|---|---|---|---|---|
| Hasil PA per pesanan | `LAB-DEC-085` | `LAB-DC-043` | `LabPathologyReport` | `INV-32` |
| Parameter berindentitas | `LAB-DEC-086` | `LAB-DC-044`..`047` | 4 tabel | `INV-33`, `INV-34`, `INV-37` |
| Kategori dari pemetaan | `LAB-DEC-087` | `LAB-DC-048` | `LabProcedurePathologyCategory` | `INV-39` |
| Final sebagai fakta | `LAB-DEC-088` | — | `FinalizedAt`, `ReopenCount` | `INV-35`, `INV-36` |
| Konteks klinis pada pesanan | `LAB-DEC-091` | `LAB-DC-049` | `LabPathologyOrderContext` | `INV-40` |
| Waktu diturunkan | `LAB-DEC-092` | — | **nol kolom** | `INV-38` |
| Penanggung jawab analis | `LAB-DEC-093` | `LAB-DC-050` | `AnalystUserId` | — |
| Status temuan sebagai nilai | `LAB-DEC-094` | — | `FindingStatus` | — |


---

## 16. Rancangan 2026-09-21 — `S4b` sesudah amendment pass putaran 9 dan 10

| Field | Nilai |
|---|---|
| Slice | **`S4b` pengisian hasil Mikrobiologi saja.** `S4d` dikecualikan — tertahan `DEC-LAB-011` |
| Masukan | decisions **rev 50**; capability map **rev 4**; `LAB-DA-001` rev 6 bagian A3 |
| Kontrak | `LAB-API-v1` `r26`, `LAB-VAL-v1` `r9`, `LAB-PERM-v1` revision 8 — ketiganya `draft` |
| Sifat | **Aditif terhadap bagian 14.** Nol yang sudah dirancang di sana dibongkar |
| Source saat dirancang | backend `981e002c`, frontend `ebef7ebe5` |

### 16.1 Apa yang sebenarnya berubah dari bagian 14

Bagian 14 sudah merancang `S4b` pada 2026-09-18. Putaran 9 dan 10 **menegakkan empat hal yang
sudah benar di sana** dan **menambah enam hal baru**. Tabel ini yang menentukan besar pekerjaan
sisanya.

| Hal | Bagian 14 | Sesudah putaran 9-10 |
|---|---|---|
| Hasil melekat pada pemeriksaan | Sudah begitu | ✅ ditegakkan `LAB-DEC-095` — nol perubahan |
| MIC dan zona keduanya opsional | Sudah begitu | ✅ ditegakkan `LAB-DEC-101` — nol perubahan |
| Nol subbakteri | Sudah begitu | ✅ ditegakkan `LAB-DEC-102` — nol perubahan |
| Status temuan berdaftar sendiri | Sudah begitu | ✅ ditegakkan `LAB-DEC-113` — nol perubahan |
| Kelengkapan hasil | **Gap terbuka** `ARCH-GAP-LAB-04` | ✅ **DITUTUP** `LAB-DEC-097` |
| Penanda `Definitif` | Dikeluarkan `LAB-DEC-081` | ⬅ **MASUK KEMBALI** `LAB-DEC-106` |
| Penilaian kritis | Dilarang `INV-28` | ⬅ **DIIZINKAN lewat data induk** `LAB-DEC-103` |
| Spesifik Specimen | Belum ada | ⬅ **BARU** `LAB-DEC-098`/`099` |
| Koreksi specimen + jejaknya | Belum ada | ⬅ **BARU** `LAB-DEC-107`/`112` |
| Dokter konfirmator | Belum ada | ⬅ **BARU** `LAB-DEC-111` |

### 16.2 Model yang ditambahkan

Seluruhnya di `Areas/HealthServices/LaboratoryManagement/Models/`, berprefix `Lab` sesuai baris
registry 2026-09-02 yang sama dengan `LabOrganism` dan `LabSpecimenType`.

| Model | Status | Isi pokok |
|---|---|---|
| `LabExamination` | **`Extend`** | `FinalizedAt`, `FinalizedByUserId`, `ReopenCount`, `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt` |
| `LabMicrobiologyCriticalRule` | **`New`** | `LabOrganismId?`, `LabAntibioticId?`, `SusceptibilityResult?`, `RuleNote?`, `IsActive` |
| `LabSpecimenDetailType` | **`New`** | `LabSpecimenTypeId`, `DetailTypeCode`, `DetailTypeNameId`, `DetailTypeNameEn?`, `SortOrder`, `IsActive` |
| `LabSpecimenDetail` | **`New`** | `LabSpecimenId`, `LabSpecimenDetailTypeId`, `DetailNameSnapshot` |
| `LabFieldChangeLog` | **`New`** | `EntityName`, `EntityId`, `FieldName`, `OldValue?`, `NewValue?`, `ChangedByUserId`, `ChangedAt` |

**Enum yang ditambahkan** pada `Enums/LaboratoryEnums.cs`:

| Enum | Nilai | Dasar |
|---|---|---|
| `LabMicrobiologyFinding` | `Normal = 1`, `Positive = 2`, `Negative = 3` | `LAB-DEC-113`. **Terpisah** dari `LabPathologyFindingStatus` |
| `LabSusceptibilityResult` | `Resistant = 1`, `Intermediate = 2`, `Sensitive = 3` | BR-23, sudah dirancang `r24` |

> **`LabResultForm` sengaja TIDAK ditambah nilai.** Bagian 14 sudah memilih jalan itu, dan
> Patologi Anatomi membuktikannya benar: bentuk hasil yang berstruktur diselesaikan dengan
> **tabel**, bukan dengan menambah nilai enum yang kemudian menuntut percabangan di setiap
> tempat enum itu dibaca.

### 16.3 Layanan yang ditambahkan dan diperluas

| Layanan | Status | Tanggung jawab |
|---|---|---|
| `LabExaminationService` | **Perluas** | `FinalizeMicrobiologyAsync`, `ReopenMicrobiologyAsync`, `RecordConsultationAsync` |
| `LabMicrobiologyCriticalRuleService` | **Baru** | CRUD data induk aturan; **dan** `EvaluateAsync` yang dipakai jalur baca |
| `LabSpecimenDetailTypeService` | **Baru** | CRUD data induk, mengikuti `master-data-endpoint-standard` seperti `LabSpecimenTypeService` |
| `LabSpecimenService` | **Perluas** | `ApplyCorrectionAsync` beserta penulisan `LabFieldChangeLog` |
| `LabFieldChangeRecorder` | **Baru** | Membandingkan nilai lama dan baru, lalu menulis satu baris per ruas yang benar-benar berubah |
| `LabConfirmingDoctorResolver` | **Baru** | Membaca `TrxOnCallAssignment` → `MstDoctor`; menentukan `onDutyScheduleAvailable` dan mengisi `fallbackDoctors` |

**`LabFieldChangeRecorder` dipisahkan justru supaya ia dapat dipakai ulang.** `LAB-DEC-112`
memilih `LabFieldChangeLog` berbentuk umum (`EntityName` + `EntityId`), dan pemisahan layanan
ini menjaga bentuk umum itu tetap berguna ketika ruas lain kelak perlu dijejaki.

**`LabConfirmingDoctorResolver` hanya membaca.** Ia melakukan join lintas area di dalam
`ApplicationDbContext` yang sama — nol panggilan HTTP, nol salinan tabel, nol sinkronisasi.
`MstDoctor` dan `TrxOnCallAssignment` tetap milik modulnya masing-masing.

### 16.4 Penilaian kritis dihitung, bukan disimpan

Ini keputusan arsitektur yang perlu ditulis alasannya, sebab ia tampak lebih mahal.

| Pilihan | Yang terjadi |
|---|---|
| **Dihitung saat dibaca** (dipilih) | `EvaluateAsync` mencocokkan setiap baris kepekaan terhadap aturan aktif, lalu mengisi `isCritical` pada response |
| Disimpan saat hasil diisi (ditolak) | Kolom `IsCritical` pada baris kepekaan, diisi sekali |

> **Kenapa yang kedua ditolak.** Aturan kritis **akan** berubah — `DR-LAB-002` menambah dan
> mencabut baris seiring pola resistensi rumah sakit bergeser. Nilai yang tersimpan membekukan
> penilaian lama, dan enam bulan kemudian layar menampilkan dua hasil dengan kombinasi yang
> **persis sama** tetapi penanda berbeda, tanpa satu pun cara pembacanya tahu kenapa.
>
> Sejalan dengan `LAB-DEC-080`: kolom mencatat **apa yang terjadi**, bukan **menyimpulkan**.
> `FinalizedAt` disimpan karena ia fakta — seseorang menekan tombol. `IsCritical` bukan fakta;
> ia kesimpulan atas aturan yang berlaku saat dibaca.

**Biaya yang diterima.** Setiap pembacaan hasil ikut membaca tabel aturan. Tabelnya kecil —
puluhan baris, bukan ribuan — dan dapat di-cache pada tingkat permintaan.

### 16.5 Rencana migration

Satu migration, `AddLabMicrobiologyResultCompletion`:

1. Enam kolom pada `LabExamination`, **seluruhnya nullable** kecuali `ReopenCount` yang
   berdefault `0`. Tabel itu sudah berisi data, sehingga kolom wajib tanpa default akan menolak
   migration.
2. Tabel `LabMicrobiologyCriticalRule` beserta index atas
   `(LabOrganismId, LabAntibioticId, SusceptibilityResult)` di antara baris `IsActive`.
3. Tabel `LabSpecimenDetailType` beserta index unik **parsial** atas `DetailTypeCode` di antara
   baris yang belum `IsDelete` — pola `VAL-91`.
4. Tabel `LabSpecimenDetail` beserta index unik parsial atas
   `(LabSpecimenId, LabSpecimenDetailTypeId)`.
5. Tabel `LabFieldChangeLog` beserta index atas `(EntityName, EntityId, ChangedAt)`.

**Seluruh index unik wajib parsial.** Ini pelajaran `AC-128` pada `BE-LAB-50`: index unik penuh
atas tabel ber-soft-delete menolak baris baru yang kodenya sama dengan baris yang sudah dihapus.

### 16.6 Rencana data induk awal

| Data induk | Isi awal | Pengisi |
|---|---|---|
| `LabSpecimenDetailType` | **Nol baris di-seed.** `LAB-DEC-099` menyerahkan penyaringannya kepada kepala instalasi, dan datasetnya sendiri belum pernah dibaca blueprint (`LAB-OPEN-040`) | Kepala instalasi |
| `LabMicrobiologyCriticalRule` | **Nol baris di-seed.** `LAB-DEC-103` butir 4 menyerahkan isinya kepada `DR-LAB-002` (`LAB-OPEN-041`) | `DR-LAB-002` |
| `MstMeasurement` | **Enam baris baru** bertanda `IsForLaboratory`: `swab`, `preparat`, `potong`, `item`, `isolat`, `vial` | Seeder Laboratorium, lewat data induk `master-data` |

> **Dua dari tiga sengaja kosong, dan itu bukan pekerjaan yang terlupa.** Kedua tabel itu
> memuat **penilaian** — rincian specimen mana yang dipakai, dan kombinasi mana yang
> membahayakan pasien. Mengisinya dengan tebakan implementer berarti menaruh keputusan klinis
> di dalam seeder. `criticalRuleAvailable` pada `r26` ada justru supaya layar dapat menyatakan
> keadaan kosong itu dengan jujur, bukan menyembunyikannya.

> **Satuan `MstMeasurement` boleh di-seed** karena ia bukan penilaian, melainkan satuan ukur
> yang sudah dipakai laboratorium sehari-hari. Dan berbeda dari `LAB-COORD-006`, tabel itu
> **punya endpoint tulis lengkap**, sehingga kepala instalasi tetap dapat memperbaikinya
> sendiri tanpa SQL langsung.

### 16.7 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel `LabMicrobiologyReport` per order | `LAB-DEC-095`. Bentuk per order adalah milik Patologi Anatomi karena `LAB-DEC-085` memutuskan begitu untuk disiplin itu, bukan karena ia lebih rapi |
| Kolom `IsCritical` tersimpan | Bagian 16.4 |
| Kolom `HL7Status` | `LAB-DEC-109` |
| Tabel penugasan jaga milik Laboratorium | `LAB-DEC-111` membaca milik Human Resource. Mendirikan sendiri berarti dua daftar dokter jaga yang dapat saling berbeda, dan yang salah akan dipakai pada pukul dua pagi |
| Layanan pengiriman WhatsApp dan pembangkit PDF | `LAB-COORD-011`. Bukan wewenang Laboratorium |
| Kolom `IsDefinitive` berbentuk boolean | `LAB-DEC-106` menetapkannya **fakta**, bukan penanda. Boolean menyimpan *bahwa* ia dikonsultasikan tanpa *kepada siapa* dan *kapan* — dan ketiganya yang membuat catatan itu berguna |

### 16.8 Traceability bagian 16

| Yang dirancang | Keputusan | Kontrak | AC |
|---|---|---|---|
| Kelengkapan hasil | `LAB-DEC-097` | `r26` 21.2 | `AC-158`, `AC-159` |
| Waktu turunan | `LAB-DEC-096` | `r26` 21.3 | `AC-157` |
| Penanda `Definitif` | `LAB-DEC-106` | `r26` 21.2 | `AC-169` |
| Aturan kritis | `LAB-DEC-103` | `r26` 21.6 | `AC-166`, `AC-167` |
| Spesifik Specimen | `LAB-DEC-098`, `099` | `r26` 21.5 | `AC-160`, `AC-161` |
| Satuan volume | `LAB-DEC-100` | — | `AC-162` |
| Koreksi specimen dan jejaknya | `LAB-DEC-107`, `112` | `r26` 21.4 | `AC-170`, `AC-175` |
| Ruas wajib bersyarat | `LAB-DEC-104` | `LAB-VAL-v1` `r9` | `AC-163`, `AC-164`, `AC-165` |
| Analis turunan | `LAB-DEC-105` | `r26` 21.3 | `AC-168` |
| Dokter konfirmator | `LAB-DEC-111` | `r26` 21.7 | `AC-173`, `AC-174` |
| Status temuan | `LAB-DEC-113` | `r24` 19.2 | `AC-176` |

---

## 17. Rancangan 2026-09-21 (kedua) — `S4b` sesudah bukti cetak

| Field | Nilai |
|---|---|
| Masukan | decisions **rev 52** (`LAB-DEC-114`..`128`); `LAB-EVD-005`, `LAB-EVD-006` |
| Kontrak | `LAB-API-v1` `r27`, `LAB-VAL-v1` `r10`, `LAB-PERM-v1` rev 9 — ketiganya `draft` |
| Sifat | **Aditif terhadap bagian 16.** Nol yang dirancang di sana dibongkar |

### 17.1 Kenapa bagian ini ada, padahal bagian 16 baru ditulis hari ini

Bukti cetak `LAB-EVD-005` dan `LAB-EVD-006` datang **sesudah** bagian 16 selesai dan `r26`
disetujui. Keduanya membawa dua belas keputusan baru, dan **satu di antaranya mengoreksi
keputusan yang berumur kurang dari satu jam**.

> **Pelajarannya disimpan, bukan disembunyikan.** `LAB-DEC-116` menduga perbedaan bakteri dan
> jamur hanya label, dan dugaan itu disimpulkan dari **satu** contoh cetak. Contoh kedua
> membatalkannya. `LAB-OPEN-039` masih menyisakan **enam varian yang belum pernah dilihat**,
> sehingga bagian ini dirancang **menahan perubahan**, bukan mengunci bentuk.

### 17.2 Model yang ditambahkan dan diperluas

| Model | Status | Isi |
|---|---|---|
| `LabExamination` | **`Extend`** — 3 kolom lagi | `ResultQualifier`, `CultureType`, `SusceptibilityMethod` — **seluruhnya nullable** |
| `LabMicrobiologyIsolate` | **`Extend`** | `IsSusceptibilityTested` |
| `LabIsolateSusceptibility` | **`Extend`** — 7 kolom | `ConcentrationUnitId`, `DiscContentUgSnapshot`, `BreakpointLowerMmSnapshot`, `BreakpointUpperMmSnapshot`, `ComputedResult`, `IsResultOverridden`, `ResultOverrideReason` |
| `LabAntibiotic` | **`Extend`** | `DiscContentUg` |
| `LabOrder` | **`Extend`** | `LabReportNumber` |
| `LabSusceptibilityBreakpoint` | **`New`** | Rentang per kombinasi organisme dan antibiotik |
| `LabProcedureMicrobiologyProfile` | **`New`** | Penanda set bakteri per pemeriksaan katalog |
| `LabDisciplineSetting` | **`New`** | Label dan nama konsultan, kalimat baku, awalan nomor cetak |

**Enum yang ditambahkan:** `LabResultQualifier` (`Definitif`/`Sementara`), `LabCultureType`
(`Bacterial`/`Fungal`), `LabSusceptibilityMethod` (`DiscDiffusion`/`Dilution`).

### 17.3 Layanan yang ditambahkan

| Layanan | Tanggung jawab |
|---|---|
| `LabSusceptibilityInterpreter` | Menghitung `ComputedResult` dari zona terhadap breakpoint; menetapkan `IsResultOverridden` |
| `LabSusceptibilityBreakpointService` | CRUD data induk breakpoint |
| `LabProcedureMicrobiologyProfileService` | CRUD pemetaan katalog |
| `LabDisciplineSettingService` | Baca dan ubah pengaturan tiga disiplin |
| `LabReportNumberService` | Alokasi nomor cetak **per disiplin per tahun**, pola `LabOrderNumberService` |

**`LabReportNumberService` menyalin pola `LabOrderNumberService` yang sudah berjalan**, dengan
satu perbedaan: penghitungnya **per disiplin per tahun**, bukan global. Nomor `26-1246` berarti
tahun 26 urutan 1246 pada disiplin itu.

### 17.4 Dua nilai yang disimpan, dan satu yang tidak — beserta alasannya

Bagian 16.4 memutuskan `IsCritical` **tidak** disimpan. Bagian ini memutuskan sebaliknya untuk
`ComputedResult`, dan perbedaannya perlu dijelaskan supaya tidak terbaca sebagai inkonsistensi.

| Nilai | Disimpan? | Alasan |
|---|---|---|
| `IsCritical` | **Tidak** | Ia **kesimpulan** atas aturan yang boleh berubah. Menyimpannya membekukan penilaian lama sebagai kalau-kalau fakta |
| `ComputedResult` | **Ya** | Ia **fakta apa yang sistem katakan pada saat analis memutuskan menimpanya**. Tanpa disimpan, pertanyaan *"ditimpa dari apa"* kehilangan jawabannya begitu breakpoint diperbarui |
| Snapshot breakpoint | **Ya** | Supaya cetak ulang tahun depan menghasilkan lembar yang sama persis |

> Bedanya bukan teknis. `IsCritical` menjawab *"apakah ini berbahaya menurut aturan hari ini"*
> — pertanyaan masa kini. `ComputedResult` menjawab *"apa yang terjadi saat itu"* — pertanyaan
> masa lalu, dan pertanyaan masa lalu **selalu** disimpan. Prinsip yang sama dipakai
> `LAB-DEC-080` membedakan fakta dari status.

### 17.5 Rencana migration

Satu migration lagi, `AddLabMicrobiologyPrintAndBreakpoint`, **terpisah** dari
`AddLabMicrobiologyResultCompletion` milik `BE-LAB-53`:

1. Tiga kolom `LabExamination`, satu `LabMicrobiologyIsolate`, tujuh
   `LabIsolateSusceptibility`, satu `LabAntibiotic`, satu `LabOrder` — **seluruhnya nullable**
   kecuali dua bool berdefault.
2. Tiga tabel baru beserta index unik **parsial**.

**Kenapa dipisah dari migration `BE-LAB-53`.** Bila digabung, satu kegagalan menyeret keduanya
— dan kolom yang satu sudah punya task yang siap dikerjakan sementara yang lain masih menunggu
varian cetak. Pola yang sama dipakai 16.5 memisahkan `BE-LAB-53` dari task lain.

### 17.6 Rencana data induk awal

| Data induk | Isi awal | Pengisi | Penahan |
|---|---|---|---|
| `LabDisciplineSetting` | **Tiga baris**, label dan nama konsultan dari `LAB-EVD-005` | Seeder, lalu kepala instalasi | Nol |
| `MstMeasurement` | Dua baris lagi: `ug/mL`, `mg/L` | Seeder | Nol |
| `LabAntibiotic.DiscContentUg` | **Nol diisi** — nilai pada `LAB-EVD-006` adalah contoh, bukan daftar resmi | Kepala instalasi | Butuh daftar panel resmi |
| `LabSusceptibilityBreakpoint` | **Nol baris** | `DR-LAB-002` | `LAB-OPEN-041` sekerabat |
| `LabProcedureMicrobiologyProfile` | **Nol baris** | Kepala instalasi | Butuh daftar pemeriksaan ber-set-bakteri |

> **`LabDisciplineSetting` boleh di-seed** karena ketiga nilainya **terbaca langsung** dari
> bukti cetak — bukan tebakan. Tiga data induk lain tetap kosong karena isinya penilaian, dan
> `breakpointAvailable` pada `r27` ada justru supaya layar menyatakan kekosongan itu.

### 17.7 ⚠ Bagian yang dirancang menahan perubahan

| Bagian | Bentuk yang dipilih | Kenapa |
|---|---|---|
| `ResultQualifier`, `CultureType`, `SusceptibilityMethod` | **Nullable, enum** | Bila ada bentuk kelima, menambah nilai enum jauh lebih murah daripada membongkar kolom wajib |
| Susunan isolat pada cetakan | **Tidak dirancang** | Cetakan dua isolat berantibiogram belum pernah terlihat |
| Kalimat hasil nol pertumbuhan | **Tidak dirancang** | Belum pernah terlihat |
| Pengulangan kop per lembar | **Tidak dirancang** | Ketiga contoh satu halaman |

**Keempatnya sengaja dibiarkan kosong, bukan ditebak.** Menebaknya berarti mengulang persis
kesalahan `LAB-DEC-116`.

### 17.8 Traceability bagian 17

| Yang dirancang | Keputusan | Kontrak | AC |
|---|---|---|---|
| `ResultQualifier` | `LAB-DEC-114` | `r27` 22.2 | `AC-177` |
| Satuan MIC | `LAB-DEC-115` | `r27` 22.2 | `AC-178` |
| Dua penanda | `LAB-DEC-116`, `124` | `r27` 22.2 | `AC-179`, `AC-188` |
| `LabReportNumberService` | `LAB-DEC-117` | `r27` 22.3 | `AC-180` |
| Pemetaan tanggal cetak | `LAB-DEC-118` | `r27` 22.3 | `AC-181` |
| `LabDisciplineSetting` | `LAB-DEC-119`, `127` | `r27` 22.7 | `AC-182` |
| Asal `Petugas Otorisasi` | `LAB-DEC-120` | `r27` 22.3 | `AC-183` |
| Breakpoint + `DiscContentUg` | `LAB-DEC-122` | `r27` 22.5 | `AC-185` |
| `LabSusceptibilityInterpreter` | `LAB-DEC-123` | `r27` 22.4 | `AC-186`, `AC-187` |
| Profil katalog | `LAB-DEC-125` | `r27` 22.6 | `AC-189` |
| `IsSusceptibilityTested` | `LAB-DEC-126` | `r27` 22.2 | `AC-190` |
| Zona `0` | `LAB-DEC-128` | `LAB-VAL-v1` `r10` | `AC-191` |

---

## 18. Rancangan 2026-09-21 (ketiga) — Data induk specimen dari `LAB-EVD-007`

| Field | Nilai |
|---|---|
| Masukan | decisions **rev 53** (`LAB-DEC-129`..`132`); `LAB-EVD-007` |
| Kontrak | `LAB-API-v1` `r28` — `draft` |
| Sifat | **Aditif.** Tiga kolom dan satu seeder |

### 18.1 Perubahan model

| Model | Status | Isi |
|---|---|---|
| `LabSpecimenType` | **`Existing`** — nol kolom berubah | Hanya **isinya** bertambah dari 7 menjadi 31 baris |
| `LabSpecimenDetailType` | **`Extend`** | `SubTypeName`, `SnomedCode`; `DetailTypeNameId` menjadi **nullable**, `DetailTypeNameEn` **wajib** |

> **`LabSpecimenType` tidak disentuh strukturnya, dan itu yang membuat perubahan ini murah.**
> Ketujuh baris ter-seed tetap memakai GUID-nya semula — yang berubah hanya
> `SpecimenTypeName`-nya, plus 24 baris baru. `LabSpecimen.SpecimenTypeId` yang sudah menunjuk
> ketujuhnya **nol perlu dipetakan ulang**.

### 18.2 Seeder 1.767 baris — dan kenapa ia memakai pola BARU

`LabSpecimenTypeSeeder` menulis tujuh barisnya **langsung di dalam kode** sebagai daftar
`new(...)`. Pola itu **tidak dapat dipakai** untuk 1.767 baris: berkas C# sepanjang 1.767 baris
data adalah berkas yang nol dapat ditinjau siapa pun, dan setiap pembaruan dataset menjadi
*diff* raksasa.

**Yang dipilih: berkas data tertanam (*embedded resource*).**

| Bagian | Bentuk |
|---|---|
| Berkas data | `Areas/HealthServices/LaboratoryManagement/Seeders/Data/lab-specimen-detail-types.csv` |
| Pendaftaran | `<EmbeddedResource Include="..." />` pada `.csproj` |
| Pembacanya | `LabSpecimenDetailTypeSeeder`, memakai `Assembly.GetManifestResourceStream` |
| Pemanggilan | `RunStartupSeederAsync` pada `Program.cs`, **sesudah** `LabSpecimenTypeSeeder` |
| Gerbang | `SeedDefaultData:Enabled`, sama seperti seeder lain |

**Kolom CSV:** `snomed_code`, `name_en`, `specimen_type_code`, `sub_type_name`, `is_active`.

> **Ini pola pertama di repository yang men-seed dari berkas, dan itu dinyatakan terbuka
> di sini — bukan diselundupkan.** Backend Engineering Contract mewajibkan mengikuti pola yang
> sudah ada; pola yang ada tidak menjangkau ukuran ini, dan **menyimpangnya diam-diam jauh
> lebih buruk daripada menyatakannya**. Bila pemilik modul menolak, jalan keluarnya
> `InsertData` pada migration — lebih buruk, sebab 1.767 baris masuk ke berkas migration yang
> nol boleh disunting lagi sesudah diterapkan.

**Kenapa tertanam, bukan berkas di samping aplikasi.** Berkas tertanam ikut di dalam DLL.
Ia **tidak dapat hilang saat deployment**, dan tidak ada satu pun langkah "jangan lupa salin
berkasnya" yang dapat terlewat.

### 18.3 Kenapa seeder, bukan penyisipan langsung ke database

Pertanyaan pemilik modul 2026-09-21, dan jawabannya menentukan bentuk bagian ini.

| Yang berpindah saat `commit` dan `push` | Isinya |
|---|---|
| Kode | **Ya** |
| Struktur tabel, lewat migration | **Ya** |
| **Baris data** | **TIDAK** |

Baris yang disisipkan langsung ke satu database hidup **hanya di database itu**. Migrasi ke
database bersama menghasilkan tabel kosong.

Seeder berpindah karena ia **kode**. Ia berjalan saat aplikasi menyala, terhadap database mana
pun yang sedang dipakai — dev, bersama, maupun produksi.

### 18.4 Sifat idempoten seeder

Mengikuti `LabSpecimenTypeSeeder` apa adanya:

1. Membaca kode yang **sudah ada** di tabel lebih dulu.
2. Menyisipkan **hanya** baris yang kodenya belum ada.
3. **Nol memperbarui** baris yang sudah ada — nama Indonesia yang sudah diisi kepala instalasi
   tidak boleh tertimpa kembali menjadi kosong saat aplikasi menyala ulang.
4. Mencatat jumlah baris yang disisipkan ke log.

> **Butir 3 adalah yang paling mudah keliru.** Seeder yang "menyegarkan" isinya setiap kali
> menyala akan menghapus seluruh pekerjaan penerjemahan setiap kali aplikasi di-restart.

### 18.5 Rencana migration

`AddLabSpecimenDetailTypeSnomedColumns`: dua kolom pada `LabSpecimenDetailType`
(`SubTypeName`, `SnomedCode`), dan `DetailTypeNameId` dilonggarkan menjadi nullable.

**Nol migration bagi 31 nilai `LabSpecimenType`** — itu data, dan data ditangani seeder.

### 18.6 Traceability bagian 18

| Yang dirancang | Keputusan | Kontrak | AC |
|---|---|---|---|
| 31 nilai + `SubTypeName` | `LAB-DEC-129` | `r28` 23.2 | `AC-192` |
| Seeder 1.601 aktif + 166 nonaktif | `LAB-DEC-130` | `r28` 23.1 | `AC-193` |
| Dua nama + `untranslatedOnly` | `LAB-DEC-131` | `r28` 23.3 | `AC-194` |
| `SnomedCode` | `LAB-DEC-132` | `r28` 23.2 | `AC-195` |

---

## 19. Rancangan 2026-09-24 — Perluasan pengisian hasil Patologi Klinik dan perbaikan `S4b`

### 19.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — approval tetap tindakan pemilik modul |
| Masukan | `00-interview-decisions.md` **revision 71** (`LAB-DEC-133`..`LAB-DEC-149`, `LAB-FE-015`..`LAB-FE-017`); `01-existing-capability-map.md` **revision 5** |
| SHA | Backend `ddeb5ed8` (branch `yoga`), frontend `72607a087` (branch `YogaV2`) — **sama dengan capability map revision 5**, sehingga tidak ada impact scan tambahan |
| Gerbang requirement | `S4a` `READY` (`LAB-RCG-001` bagian 0.2); `S4b` `READY_FOR_DOMAIN_DESIGN` (bagian 0B.1) |
| Gerbang arsitektur domain | `S4b` **`DOMAIN_ARCHITECTURE_READY`** (`LAB-DA-001` rev 7). `S4a` sudah dibangun dan menjadi **pola acuan** `LAB-DA-001` bagian A3. **Nol konsep domain baru dibangkitkan di sini** — Draft, Final, Reopen, dan konsultasi disalin dari konsep `S4b` yang sudah dirancang |
| Yang dirancang | (1) Perbaikan `S4a` dan `S4b` atas `LAB-DEC-146` (izin hasil) dan `LAB-DEC-147` (penjaga Final); (2) perluasan `S4a` atas `LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-149`, `LAB-FE-015` |
| Yang **dihentikan** | **`S4` validasi dan rilis** — `DEC-LAB-011` masih `BLOCKING`. Termasuk antrean validasi, *Kembalikan ke analis* (`LAB-DEC-138`), dan pembaca kredensial Human Resource (`LAB-DEC-148`). Dirancang ketika penahannya terjawab. **Catatan sesudah bagian ini ditulis (2026-09-24, decisions rev 72):** `DEC-LAB-011` dijawab sebagian lewat `LAB-DEC-150`, sehingga **desain `S4` Patologi Klinik kini boleh dimulai** pada putaran desain tersendiri — dengan kebutuhan baru *snapshot peran validator* dan kebijakan *hanya dokter*. Bagian 19 **tetap tidak** merancangnya |
| Selisih aturan yang dicatat | `AGENTS.md` backend menyatakan folder `erd/` **RETIRED**, sedangkan kontrak keluaran skill pada plugin terpasang masih memintanya. `AGENTS.md` berlaku. Amandemen ini **nol tabel dan nol kolom baru**, sehingga tidak ada kamus data yang perlu dipindahkan |

### 19.1 Bounded context, aggregate, dan invariant

Seluruhnya di dalam `BC-LAB`, aggregate root `LabExamination` — **tidak berubah**. Dua invariant
baru ditegakkan pada aggregate yang sama:

| ID | Invariant | Ditegakkan di | Keputusan |
|---|---|---|---|
| `INV-P14-01` | Selama `FinalizedAt` terisi, isi hasil dan catatan konsultasi **tidak berubah** kecuali lewat Reopen | Service, sebelum penulisan | `LAB-DEC-147` |
| `INV-P14-02` | Hanya pemegang izin hasil yang menulis isi hasil, Final, Reopen, dan konsultasi | Filter hak akses, sebelum service | `LAB-DEC-146` |

**Batas transaksi.** Setiap tindakan menulis **satu** baris `LabExamination`, ditambah satu
baris `LabTransitionHistory` untuk Reopen, dalam **satu** `SaveChangesAsync` — tidak ada
transaksi eksplisit tambahan. Penulisan bersamaan pada baris yang sama dijaga token konkurensi
`LabExamination.Version` yang sudah ada (`LabExaminationConfiguration.cs:27`), sehingga penulis
yang kalah menerima `409`, bukan menimpa diam-diam.

> **⚠ Koreksi 2026-09-25 (bagian 20.1).** Kalimat di atas **tidak berlaku pada kode hari ini**:
> simpan hasil, Final, Reopen, dan konsultasi tidak menaikkan `Version`, dan bentrokan tidak
> diterjemahkan menjadi `409`. Token yang tidak dinaikkan tidak pernah bentrok. Bagian 20 memperbaiki
> Reopen dan meneruskan tiga tindakan lainnya ke roadmap `MVP-8` (20.12). Teks asli dibiarkan
> sebagai jejak.

**Contoh penerapan `INV-P14-01`:**

> Analis menekan Final pada Kalium pukul 09.10. Pukul 09.12 rekannya — pada tab yang masih
> terbuka sejak 09.05 — menekan Simpan dengan angka 6,1. Service membaca `FinalizedAt` terisi
> dan menjawab `409` dengan pesan *"Hasil ini sudah dinyatakan selesai. Buka kembali lebih
> dulu bila perlu diubah."* Angka 6,4 yang sudah Final tetap utuh.

### 19.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Pemeriksaan terpesan beserta hasil, Final, konsultasi | Laboratorium (`LabExamination`) | Ya | Tidak — **sudah ada**, nol kolom baru |
| Batas nilai dan pilihan hasil | Laboratorium (`LabValueBound`, `LabValueOption`) | Ya | Tidak |
| Riwayat perpindahan | Laboratorium (`LabTransitionHistory`) | Ya | Tidak |
| Registri hak akses dan kebijakan | Platform (`SysControllerAccess`, `SysActionAccess`, `SysAccessPolicies`) | Ya | Tidak — resource baru lahir dari atribut, kebijakan diberikan lewat layar Akses Role |
| Kewenangan klinis per tenaga kerja | Human Resource (`WfpClinicalPrivilege`) | **Tidak pada revision ini** | Tidak — dipakai `S4`, yang dihentikan (19.0) |
| Pengguna dan jabatan | Platform dan Human Resource | Ya, lewat hak akses | Tidak |

### 19.3 Class diagram

```mermaid
classDiagram
    class LabExaminationController {
        <<Diperbarui>>
        +GetResultSheetByOrder(labOrderId)
        +SetResult(id, request)
        +SetMicrobiologyResult(id, request)
        +FinalizeResult(id)
        +ReopenResult(id, request)
        +RecordConsultation(id, request)
    }
    class LabExaminationService {
        <<Diperbarui>>
        +GetResultSheetByOrderAsync()
        +GetResultFormAsync()
        +SetResultAsync()
        +FinalizeResultAsync()
        +ReopenResultAsync()
        +RecordConsultationAsync()
        -ResolveReferenceFlag()
    }
    class LabMicrobiologyResultService {
        <<Diperbarui>>
        +SetResultAsync()
    }
    class LabExamination {
        <<Sudah ada>>
        +Guid Id
        +decimal ResultNumeric
        +Guid ResultValueBoundId
        +DateTime ResultEnteredAt
        +DateTime FinalizedAt
        +int ReopenCount
        +DateTime ConsultedAt
        +int Version
    }
    class LabReferenceFlag {
        <<enumeration>>
        Normal
        Low
        High
        OutOfReference
    }
    class LabTransitionHistory {
        <<Sudah ada>>
    }
    LabExaminationController --> LabExaminationService : memanggil
    LabExaminationController --> LabMicrobiologyResultService : memanggil
    LabExaminationService --> LabExamination : membaca dan menulis
    LabMicrobiologyResultService --> LabExamination : membaca dan menulis
    LabExaminationService --> LabTransitionHistory : mencatat Reopen
    LabExaminationService ..> LabReferenceFlag : menghitung
```

### 19.4 Penjelasan setiap class

**`LabExaminationController`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabExaminationController.cs` |
| Kategori | Controller |
| Tanggung jawab utama | Pintu masuk seluruh tindakan atas pemeriksaan terpesan. Revision ini memisahkan tindakan **atas hasil** ke izin tersendiri dan menambah satu jalur baca hasil per order |
| Service yang dipakai | `LabExaminationService`, `LabMicrobiologyResultService`, `LabConfirmingDoctorResolver` — tidak berubah |
| Endpoint yang diurus | Lihat `LAB-API-v1` `r33` bagian 28. Ringkas: satu jalur baru `GET /by-order/{labOrderId}/results`; lima tindakan hasil pindah ke `[AccessPermission("LabExaminationResult", "Update")]`; tiga route Final/Reopen/konsultasi menjadi netral disiplin |
| Catatan desain | **Tetap satu controller.** Registri hak akses mendukung *resource turunan* — resource yang namanya berbeda dari controller didaftarkan dengan namanya sendiri (`Services/Security/PermissionRegistryDescriptor.cs:496-504`). Controller baru ditolak (19.9). Setiap tindakan hasil wajib membawa **`[AccessAction]` dan `[AccessPermission]` berpasangan**; tanpa `[AccessAction]`, `PermissionRegistryValidator` menghentikan startup Development karena kemampuannya tidak dapat diberikan admin |
| Ekuivalen model lama | — |

**`LabExaminationService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Aturan penulisan hasil Patologi Klinik dan tindakan Final, Reopen, konsultasi untuk Patologi Klinik **dan** Mikrobiologi |
| Dipanggil oleh | `LabExaminationController` |
| Membuka transaksi database | Tidak secara eksplisit — satu `SaveChangesAsync` per tindakan |
| Perubahan | (1) **`GetResultSheetByOrderAsync` baru** — membaca seluruh pemeriksaan Patologi Klinik yang tidak batal pada satu order dalam **satu** kueri `AsNoTracking`, memuat batas nilai secara berkelompok, bukan satu kueri per baris. (2) **`GetResultFormAsync`** — respons bertambah ruas Final, konsultasi, `ReferenceFlag`, dan `Urgency`. (3) **`SetResultAsync`** — menolak `409` bila `FinalizedAt` terisi (`VAL-120`); respons bertambah `ReferenceFlag`. (4) **`FinalizeMicrobiologyResultAsync` → `FinalizeResultAsync`**, **`ReopenMicrobiologyResultAsync` → `ReopenResultAsync`** — logikanya tetap, ditambah penjaga disiplin `VAL-122`. (5) **`RecordConsultationAsync`** — ditambah penjaga Final `VAL-121` dan penjaga disiplin `VAL-122`. (6) **`ResolveReferenceFlag` baru**, berdampingan dengan `ResolveOutOfNormalRange` yang tetap dipakai ruas lama. (7) **`GetResultSheetByOrderAsync`** menolak order yang bukan Patologi Klinik (`VAL-123`) |
| Catatan desain | `ReferenceFlag` dihitung dari **batas nilai snapshot** (`ResultValueBoundId`), bukan batas yang berlaku hari ini — perubahan batas kemudian hari **tidak boleh** mengubah penanda hasil lama. **Nilai kritis tidak dihitung** di sini; itu `S5`. Komentar yang masih menyebut `LAB-SIGN-001` sebagai penahan diperbarui **hanya pada baris yang disentuh** |
| Ekuivalen model lama | — |

**`LabMicrobiologyResultService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menyimpan hasil Mikrobiologi berstruktur — status temuan, isolat, antibiogram |
| Dipanggil oleh | `LabExaminationController.SetMicrobiologyResult` |
| Membuka transaksi database | Tidak berubah dari rancangan bagian 16 |
| Perubahan | **Satu-satunya:** `SetResultAsync` menolak `409` bila `FinalizedAt` terisi (`VAL-120`), **sebelum** menyentuh isolat maupun baris kepekaan |
| Catatan desain | Penjaga wajib diletakkan **sebelum** penghapusan dan penambahan baris isolat, supaya permintaan yang ditolak tidak meninggalkan perubahan setengah jalan |
| Ekuivalen model lama | — |

**`LabExamination`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Sudah ada` — **nol kolom berubah** |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabExamination.cs` |
| Kategori | Transaksi |
| Field yang dipakai revision ini | `ResultNumeric`, `ResultOptionId`, `ResultValueBoundId`, `ResultEnteredAt`, `ResultEnteredByUserId`, `FinalizedAt`, `FinalizedByUserId`, `ReopenCount`, `ConsultedByUserId`, `ConsultedToName`, `ConsultedAt`, `Urgency`, `Version` |
| Catatan desain | `FinalizedAt` dan kolom konsultasi dibangun untuk `S4b` (`LAB-DEC-097`, `LAB-DEC-106`) dan kini berlaku juga bagi Patologi Klinik. Komentar pada baris 190-200 yang menyebutnya "khusus Mikrobiologi" diperbarui |

**`LabReferenceFlag`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` — berdampingan dengan `LabResultForm` |
| Kategori | Enum, **tidak disimpan** di basis data |
| Nilai | `Normal`, `Low`, `High`, `OutOfReference`. Tanpa nilai bawaan; ruas bernilai `null` bila hasil belum diisi atau batas nilainya tidak punya rentang |
| Arti | `Low` dan `High` untuk hasil **angka**; `OutOfReference` untuk hasil **pilihan** yang ditandai di luar rujukan — pilihan tidak punya arah |
| Catatan desain | Diserialisasi sebagai **teks**, bukan angka, mengikuti konvensi enum respons Laboratorium. Nilai `Critical` **sengaja tidak ada** — menambahkannya sebelum `S5` membuat layar menampilkan penanda yang nol dihitung |

**`LabTransitionHistory`** — `Sudah ada`, `Areas/HealthServices/LaboratoryManagement/Models/LabTransitionHistory.cs`. Tetap
mencatat Reopen dengan `Action` yang kini bernama `LabExamination.ReopenResult`; baris lama
bernama `LabExamination.ReopenMicrobiologyResult` **tidak diubah**.

**DTO** — `Diperbarui`, `Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs`:

| Class | Jenis | Perubahan |
|---|---|---|
| `LabExaminationResultFormResponse` | Response | Tambah `Urgency` (string), `ReferenceFlag` (`LabReferenceFlag?`), `IsFinalized` (bool), `FinalizedAt` (DateTime?), `FinalizedByUserId` (Guid?), `ReopenCount` (int), `IsConsulted` (bool), `ConsultedToName` (string?), `ConsultedAt` (DateTime?) |
| `LabExaminationResultResponse` | Response | Tambah `ReferenceFlag` (`LabReferenceFlag?`). `IsOutOfNormalRange` **tetap** demi konsumen lama |
| `LabReopenRequest`, `LabConsultationRequest`, `LabExaminationCompletionResponse` | Request/Response | **Tidak berubah** — dipakai apa adanya oleh route netral |

### 19.5 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/
│   └── LabExaminationController.cs          # Diperbarui — atribut hak akses, route netral, satu jalur baca baru
├── DTOs/
│   └── LabExaminationResultDtos.cs          # Diperbarui — ruas respons tambahan
├── Enums/
│   └── LaboratoryEnums.cs                   # Diperbarui — LabReferenceFlag
├── Models/
│   └── LabExamination.cs                    # Sudah ada — hanya komentar
└── Services/
    ├── LabExaminationService.cs             # Diperbarui
    └── LabMicrobiologyResultService.cs      # Diperbarui — penjaga Final
Repositories/Configurations/HealthServices/LaboratoryManagement/
└── LabExaminationConfiguration.cs           # Sudah ada — tidak disentuh
Migrations/                                  # Nol migration
```

Nol penyimpangan struktur baru. Utang teknis struktur yang sudah tercatat pada bagian 1 tetap
tidak dirapikan di sini.

### 19.6 Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `LabExamination` | `Sudah ada` | **Nol** | Nol |
| `LabTransitionHistory` | `Sudah ada` | Nol | Nol |
| `LabReferenceFlag` | `Baru` — enum respons, bukan kolom | — | Nol |

### 19.7 Rencana migration dan urutan rilis

**Nol migration skema.** Yang perlu direncanakan justru **data kebijakan hak akses**, sebab
salah urutan membuat analis terkunci — dan itu dilarang `LAB-DEC-146` butir 7.

**Fakta yang menentukan urutan:** baris registri hak akses dibuat `Seeders/AccessMenuSeeder.cs`
**saat aplikasi start**, dan kebijakan hanya diberikan lewat layar Akses Role
(`Areas/Administrator/Setting/Controllers/RoleAccessController.cs`) — tidak ada seeder maupun
migration kebijakan di repository ini. Resource `LabExaminationResult` karena itu **baru dapat
diberikan sesudah deploy**.

| Langkah | Siapa | Kapan |
|---:|---|---|
| 1 | Admin sistem membaca jabatan mana yang kini memegang `LabExamination : Update` (`UNK-P14-01`), lalu menandai mana yang **analis** | Sebelum rilis |
| 2 | Deploy di jendela rilis bervolume rendah yang disepakati kepala instalasi | Hari rilis |
| 3 | Aplikasi start; registri memuat `LabExaminationResult : Update` | Otomatis |
| 4 | Admin memberi `LabExaminationResult : Update` kepada **jabatan analis saja** lewat Akses Role | Segera sesudah langkah 3, di jendela yang sama |
| 5 | Satu analis mengisi satu hasil uji; satu dokter pemesan dicoba menandai cito — `AC-223` dan `AC-221` | Sebelum jendela ditutup |

**Kenapa kebijakan tidak disalin otomatis dari `LabExamination : Update`.** Penyalinan akan
memberi izin hasil kepada **setiap** jabatan yang hari ini memegang `Update` — termasuk dokter
pemesan yang memegangnya untuk cito. Itu mengembalikan persis celah `LAB-CONFLICT-012` yang
ditutup keputusan ini.

**Langkah mundur.** Kembalikan kode ke rilis sebelumnya. Baris registri `LabExaminationResult`
yang tertinggal **tidak berbahaya**: tanpa endpoint yang menegakkannya ia tidak membuka apa
pun, dan kebijakannya dapat dicabut dari layar Akses Role.

### 19.8 Rencana data master awal

**Nol data induk baru.** Halaman detail per order membaca batas nilai `LabValueBound` yang sudah
berdiri; pemeriksaan tanpa batas nilai tetap ditolak `VAL-79` seperti hari ini. Data kebijakan
hak akses **bukan** data induk dan ditangani 19.7.

### 19.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Controller baru khusus hasil | Registri mendukung resource turunan dalam controller yang sama; controller baru memindahkan tujuh endpoint tanpa manfaat perilaku |
| Pemeriksaan jabatan di dalam service | Ditolak `LAB-DEC-146` — jabatan tertanam di kode, tidak dapat diatur admin |
| Seeder atau migration yang menyalin kebijakan `LabExamination : Update` | Mengembalikan `LAB-CONFLICT-012` (19.7) |
| Menurunkan `L`/`H` di frontend dari `NormalLow`/`NormalHigh` | Penanda klinis milik backend; dua tempat menghitung pasti suatu hari berbeda — misalnya pada batas yang sama persis dengan hasil |
| Nilai `Critical` pada `LabReferenceFlag` | Nol dihitung sebelum `S5`; penanda yang tampil tetapi tidak pernah menyala menyesatkan |
| Route alias lama `/result/microbiology/*` di samping route netral | Dua jalur untuk satu tindakan wajib diuji dan dijaga selamanya — alasan yang sama dengan `LAB-DEC-149` menolak dua tempat isi hasil. Lihat 19.10 |
| Tombol "Final semua" pada halaman detail | Tidak diminta keputusan mana pun; Final per pemeriksaan (`LAB-DEC-135`) |
| Validasi, rilis, antrean validasi, *Kembalikan ke analis*, pembaca kredensial Human Resource | `S4` dihentikan — `DEC-LAB-011` `BLOCKING` |

### 19.10 Keputusan yang diminta pada persetujuan kontrak

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | ✅ **Disetujui 2026-09-24 bersama `LAB-API-v1` `r33`.** **Perubahan yang memecah kompatibilitas:** `POST /result/microbiology/finalize`, `POST /result/microbiology/reopen`, dan `PUT /result/microbiology/consultation` **dicabut**, digantikan route netral `POST /result/finalize`, `POST /result/reopen`, `PUT /result/consultation` | Setujui. **Konsumennya dinilai:** satu berkas frontend, `src/lib/constants/health-services/laboratory-management/lab-microbiology-result-constants.jsx:16,19,22`; nol konsumen lain di kedua repository; `S4b` belum masuk Rilis 1 | Patologi Klinik memanggil route bernama `microbiology`. Tidak salah perilaku, tetapi menyesatkan pemelihara berikutnya |
| 2 | ✅ **Disetujui 2026-10-01 — `LAB-DEC-165`:** teks **"Di luar rujukan"** di belakang nilai (`+2 — Di luar rujukan`), sesuai usulan di kolom berikutnya; diterapkan `FE-LAB-36`. *Semula:* ⏳ **Masih terbuka** — tidak termasuk persetujuan 2026-09-24. Penanda hasil **pilihan** yang di luar rujukan tidak punya arah, sehingga tidak dapat dicetak `L` atau `H` | Tampil sebagai teks **"Di luar rujukan"** — tetap berupa teks, sesuai maksud `LAB-FE-015` | Pemilik menetapkan huruf lain |

### 19.11 Keamanan, privasi, dan pencatatan

| Hal | Rancangan |
|---|---|
| Autentikasi | Tidak berubah — `[Authorize]` pada controller |
| Hak akses | `LabExaminationResult : Update` untuk lima tindakan hasil; `LabExamination : Read` untuk seluruh pembacaan, termasuk jalur baru. Lihat `LAB-PERM-v1` revision 10 |
| Privasi | Jalur baca baru memuat nilai hasil dan hanya dapat dibuka pemegang `LabExamination : Read` — sama dengan `GET /{id}/result` hari ini |
| Pencatatan | Final, Reopen, dan konsultasi tetap dicatat logger dengan `EntityId`, controller, action, status. **Nilai hasil, nama organisme, dan nama pihak yang dikonsultasikan tidak masuk log** |
| Permintaan ganda | Final kedua kali ditolak `409` oleh aturan yang sudah berjalan; simpan sesudah Final ditolak `VAL-120`; dua simpan bersamaan dijaga `Version` |

### 19.12 Traceability bagian 19

| Yang dirancang | Keputusan | Kontrak | AC |
|---|---|---|---|
| Izin hasil tersendiri | `LAB-DEC-146` | `LAB-PERM-v1` rev 10; `LAB-API-v1` `r33` | `AC-221`..`AC-224` |
| Penjaga Final | `LAB-DEC-147` | `LAB-VAL-v1` `r11` `VAL-120`, `VAL-121` | `AC-225`..`AC-228` |
| Final, Reopen, konsultasi Patologi Klinik | `LAB-DEC-135`, `LAB-DEC-141` | `LAB-API-v1` `r33`; `LAB-VAL-v1` `VAL-122`; `LAB-STATE-v1` `r4` | `AC-196`, `AC-197`, `AC-214` |
| Jalur baca per order | `LAB-DEC-149` | `LAB-API-v1` `r33`; `VAL-123` | `AC-234`, `AC-236` |
| `ReferenceFlag` | `LAB-FE-015` | `LAB-API-v1` `r33` | `AC-219` |

## 20. Rancangan 2026-09-25 — `S4` validasi dan rilis hasil Patologi Klinik

### 20.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — approval tetap tindakan pemilik modul. **Kelima kontraknya disetujui 2026-09-25**, beserta kesepuluh butir 20.10 |
| Masukan | `00-interview-decisions.md` **revision 74**; `01-existing-capability-map.md` revision 5 (`CAP-P14-05`, `CAP-P14-06`, `CAP-P14-07`, `CAP-P14-09`, `CAP-P14-10`); `LAB-RCG-001-r8` bagian 0C; `LAB-DA-001` **revision 8 bagian A5** |
| SHA | Backend `ddeb5ed8` (branch `yoga`), frontend `72607a087` (branch `YogaV2`) — **sama dengan manifest dan capability map revision 5**; working tree kedua repository bersih di luar `docs/`. Nol impact scan tambahan |
| Gerbang requirement | `S4` **`READY_FOR_DOMAIN_DESIGN` untuk desain saja** (0C.5) |
| Gerbang arsitektur domain | `S4` **`DOMAIN_ARCHITECTURE_READY` untuk desain saja** (A5.14). Konsep `LAB-DC-051`..`LAB-DC-058`, invariant `INV-41`..`INV-51`, serta batas `BC-HR` dan `BC-MRC` **diambil apa adanya**. Nol konsep domain dibangkitkan di sini |
| Yang dirancang | Validasi, rilis, *Kembalikan ke analis*, antrean validasi, pembaca kewenangan dari kredensial Human Resource, pendaftaran dokumen hasil ke rekam medis saat rilis, dua data induk alasan, serta keadaan hasil dan label order turunan — **Patologi Klinik saja** |
| Yang **tidak** dirancang | `S4d` dan `S4e` (validasi dan rilis Mikrobiologi serta Patologi Anatomi), `S5` (nilai kritis dan pelaporannya), `S6` (koreksi sesudah rilis), cetakan hasil Patologi Klinik (`S17`; `PRD1-OPEN-01` masih terbuka), dan peringatan satu pemegang per shift (20.9) |
| Penahan **pemakaian nyata** yang dibawa | `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, dan `LAB-COORD-016`. Gerbang desain **bukan izin rilis** (0C.5). Cara penahan itu tetap tertutup walau kode sudah dideploy dijelaskan 20.7 |
| Ketergantungan kode | Dibangun **di atas `MVP-8`**: resource `LabExaminationResult`, route netral `/result/finalize` dan `/result/reopen`, serta jalur baca per order (`LAB-API-v1` `r33`). Pada `ddeb5ed8` ketiganya **belum ada** di kode |
| Catatan slice `S9` | Pendaftaran hasil ke rekam medis — nama slice `S9` — untuk Patologi Klinik **tercakup** di sini lewat `INV-50`, sebagaimana dinilai gerbang 0C (dimensi 11) dan arsitektur A5.10. Baris `S9` pada tabel gerbang masih mencantumkan `LAB-COORD-002` sebagai penahan, padahal koordinasi itu `closed` sejak 2026-09-01. **Dicatat, tidak ditambal** — penilaian ulang `S9` milik `requirement-completeness-gate` |
| Selisih aturan yang dicatat | Sama dengan 19.0: `AGENTS.md` menyatakan `erd/` **RETIRED** dan kamus data berada di `data/data-dictionary.md`. Rancangan ini **menambah tabel dan kolom**, jadi kamus datanya wajib ditulis. Ia ditulis pada `erd/data-dictionary.md` **yang sudah ada**, sebagai bagian 17, supaya kamus Laboratorium tidak terbelah di dua tempat. **Nol berkas ERD baru.** Pemindahan kamus ke `data/` adalah pekerjaan pembukuan tersendiri |

### 20.1 Bounded context, aggregate, invariant, dan batas transaksi

Pemilik fakta validasi dan rilis adalah `BC-LAB`, aggregate root `LabExamination` — **tidak
berubah** (A5.5). `BC-HR` hanya dibaca; `BC-MRC` menerima satu pendaftaran per rilis.

| Invariant | Ditegakkan di | Bila dilanggar |
|---|---|---|
| `INV-41` — hanya hasil Final yang divalidasi | `LabResultValidationService`, sebelum penulisan | `422` `VAL-124` |
| `INV-42` — pemvalidasi bukan pengisi, kecuali pengecualian beralasan | Service | `422` `VAL-129` |
| `INV-43` — perilis bukan pemvalidasi, kecuali pengecualian beralasan | Service | `422` `VAL-131` |
| `INV-44` — hanya hasil tervalidasi yang dirilis | Service | `422` `VAL-133` |
| `INV-45` — dua lapis kewenangan | **Lapis jabatan:** filter hak akses (`LabExaminationResult : Validate` dan `: Release`). **Lapis orang:** `LabClinicalPrivilegeResolver` di dalam service | `403` `VAL-128` |
| `INV-46` — snapshot peran | Service, pada penulisan yang sama | — |
| `INV-47` — *Kembalikan* hanya sebelum rilis | Service | `409` `VAL-134` |
| `INV-48` — Reopen ditolak sesudah validasi | `LabExaminationService.ReopenResultAsync` | `409` `VAL-136` |
| `INV-49` — hasil yang dirilis tidak berubah kecuali lewat koreksi | `VAL-120` dan `VAL-121` sudah menolak simpan dan konsultasi karena `FinalizedAt` **tetap terisi** sesudah validasi dan rilis; Reopen ditolak `VAL-136` | `409` |
| `INV-50` — tepat satu dokumen rekam medis per rilis | Transaksi rilis, ditambah index unik `(DocumentKind, DocumentId)` milik `MrcClinicalDocumentIntegrity` (`MrcClinicalDocumentIntegrityConfiguration.cs:26-27`) | `409` |
| `INV-51` — pemeriksaan batal atau gugur tidak ditindak | Service | `422` `VAL-127` |

**Batas transaksi.** Setiap tindakan ditulis dalam **satu** `SaveChangesAsync`, sehingga seluruh
barisnya berhasil bersama atau gagal bersama.

| Tindakan | Baris yang ditulis |
|---|---|
| Validasi | Satu `LabExamination` + satu `LabTransitionHistory` |
| Rilis | Satu `LabExamination` + satu `LabTransitionHistory` + satu `MrcClinicalDocumentIntegrity`. Yang terakhir ditambahkan lewat `ClinicalDocumentIntegrityService.RegisterSignedAsync`, yang **sengaja tidak menyimpan sendiri** (`ClinicalDocumentIntegrityService.cs:37-51`). Itulah yang membuat rilis dan pendaftarannya atomik — usulan `ARCH-GAP-LAB-08` butir 3 |
| *Kembalikan ke analis* | Satu `LabExamination` + satu `LabTransitionHistory` |
| Reopen (diperbarui) | Tetap satu `LabExamination` + satu `LabTransitionHistory`, kini dengan penjaga `VAL-136` |

**Konkurensi — temuan yang mengubah rancangan ini.** Klaim 19.1 bahwa token `Version` menjaga
penulisan hasil **tidak berlaku pada kode hari ini**. Hanya batal, cito, dan duplo yang menaikkan
`Version` (`LabExaminationService.cs:287,387,462`). `SetResultAsync`,
`FinalizeMicrobiologyResultAsync`, `ReopenMicrobiologyResultAsync`, dan `RecordConsultationAsync`
menyimpan tanpa menaikkannya, dan `SaveAsync` (`:623-636`) hanya menangkap pelanggaran unik.
Token yang tidak pernah dinaikkan tidak pernah bentrok. Bagi `S4`, akibatnya nyata:

> Pukul 02.10 analis menekan Reopen pada Kalium, dan pada detik yang sama dr. Bima menekan
> Validasi. Keduanya membaca Kalium masih Final dan belum divalidasi, sehingga keduanya lolos.
> Hasil akhirnya Kalium **Draft yang tercatat tervalidasi** — keadaan yang tidak boleh ada.

Karena itu:

1. Setiap tindakan `S4` **dan Reopen** menaikkan `Version`.
2. `DbUpdateConcurrencyException` diterjemahkan menjadi `409` dengan pesan *"Hasil ini baru saja
   diubah orang lain. Muat ulang lalu ulangi."*
3. Simpan hasil, Final, dan konsultasi yang belum menaikkan `Version` **diteruskan sebagai temuan
   ke roadmap `MVP-8`** (20.12), bukan ditambal diam-diam dari sini.

### 20.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Fakta validasi dan rilis per pemeriksaan | Laboratorium (`LabExamination`) | Ya | Tidak — **kolom ditambahkan** pada tabel yang sudah ada (`Extend`, `LAB-DEC-080`) |
| Riwayat validasi, rilis, dan pengembalian | Laboratorium (`LabTransitionHistory`) | Ya | Tidak — tiga nilai `Action` baru, nol kolom |
| Alasan koreksi dan pengembalian | Laboratorium (`LabResultCorrectionReason`) | Ya | **Ya, baru** — `LAB-DC-054`; dipakai juga `S6` kelak |
| Alasan pengecualian empat mata | Laboratorium (`LabFourEyesExceptionReason`) | Ya | **Ya, baru** — `LAB-DC-058` |
| Penunjukan kewenangan klinis per tenaga kerja | Human Resource (`WfpClinicalPrivilege`) | Ya, **baca saja** | Tidak — `LAB-DEC-148`, `AC-232` |
| Katalog kode kewenangan | Human Resource (`MstClinicalPrivilegeCatalog`) | Ya, lewat kodenya | Tidak — dua kode Patologi Klinik ditambahkan **pemilik HR** lewat `LAB-COORD-016` |
| Penempatan dan jabatan pengguna | Platform (`AspNetUserOrganization`, `MstPosition`) | Ya, baca untuk snapshot | Tidak |
| Kebijakan hak akses | Platform (`SysAccessPolicies`) | Ya | Tidak — tiga aksi baru lahir dari atribut, kebijakan diberikan lewat layar Akses Role |
| Keutuhan dokumen klinis | Rekam Medis (`MrcClinicalDocumentIntegrity`, `ClinicalDocumentKind`) | Ya, **ditulis lewat service pemiliknya** | Tidak — satu nilai enum baru, disepakati `LAB-COORD-002` |
| Pasien dan kunjungan | Registrasi (`RegPatientEncounter`) | Ya, baca `PatientId` | Tidak |

### 20.3 Class diagram

**Laboratorium — tindakan atas hasil**

```mermaid
classDiagram
    class LabExaminationController {
        <<Diperbarui>>
        +ValidateResult(id, request)
        +ReleaseResult(id, request)
        +ReturnResultToAnalyst(id, request)
        +ReopenResult(id, request)
    }
    class LabWorklistController {
        <<Diperbarui>>
        +GetValidationQueue(query)
    }
    class LabResultValidationService {
        <<Baru>>
        +ValidateAsync()
        +ReleaseAsync()
        +ReturnToAnalystAsync()
        -EnsureClinicalPathology()
        -ResolveFourEyesException()
    }
    class LabClinicalPrivilegeResolver {
        <<Baru>>
        +ResolveAsync(userId, discipline, kind, at)
        +ResolveActingPositionAsync(userId, action)
    }
    class LabExaminationService {
        <<Diperbarui>>
        +ReopenResultAsync()
        +GetResultSheetByOrderAsync()
        -BuildCompletionResponse()
    }
    class LabWorklistService {
        <<Diperbarui>>
        +GetValidationQueueAsync()
        -BelumSelesai()
    }
    class LabExamination {
        <<Diperbarui>>
        +DateTime FinalizedAt
        +DateTime ValidatedAt
        +Guid ValidatedByUserId
        +DateTime ReleasedAt
        +Guid ReleasedByUserId
        +int Version
    }
    class LabTransitionHistory {
        <<Sudah ada>>
    }
    LabExaminationController --> LabResultValidationService : memanggil
    LabExaminationController --> LabExaminationService : memanggil
    LabWorklistController --> LabWorklistService : memanggil
    LabResultValidationService --> LabClinicalPrivilegeResolver : memeriksa lapis orang
    LabResultValidationService --> LabExamination : membaca dan menulis
    LabResultValidationService --> LabTransitionHistory : mencatat
    LabExaminationService --> LabExamination : menjaga Reopen
```

**Batas dengan context lain dan data induk**

```mermaid
classDiagram
    class LabResultValidationService {
        <<Baru>>
    }
    class LabClinicalPrivilegeResolver {
        <<Baru>>
    }
    class LabClinicalPrivilegeCodes {
        <<Baru>>
        +ValidationClinicalPathology
        +ReleaseClinicalPathology
    }
    class WfpClinicalPrivilege {
        <<Sudah ada - milik HR>>
    }
    class ClinicalDocumentIntegrityService {
        <<Sudah ada - milik Rekam Medis>>
        +RegisterSignedAsync()
    }
    class ClinicalDocumentKind {
        <<Diperbarui - milik Rekam Medis>>
        LaboratoryResult = 15
    }
    class LabResultCorrectionReason {
        <<Baru>>
        +string ReasonCode
        +string ReasonName
        +bool RequiresNote
        +bool IsActive
    }
    class LabFourEyesExceptionReason {
        <<Baru>>
        +string ReasonCode
        +string ReasonName
        +bool RequiresNote
        +bool IsActive
    }
    class LabResultCorrectionReasonController {
        <<Baru>>
    }
    class LabFourEyesExceptionReasonController {
        <<Baru>>
    }
    LabClinicalPrivilegeResolver ..> WfpClinicalPrivilege : membaca saja
    LabClinicalPrivilegeResolver ..> LabClinicalPrivilegeCodes : mencocokkan kode
    LabResultValidationService --> ClinicalDocumentIntegrityService : mendaftarkan saat rilis
    ClinicalDocumentIntegrityService ..> ClinicalDocumentKind : memakai
    LabResultValidationService ..> LabResultCorrectionReason : alasan pengembalian
    LabResultValidationService ..> LabFourEyesExceptionReason : alasan pengecualian
    LabResultCorrectionReasonController --> LabResultCorrectionReason : mengelola
    LabFourEyesExceptionReasonController --> LabFourEyesExceptionReason : mengelola
```

### 20.4 Penjelasan setiap class

**`LabExaminationController`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabExaminationController.cs` |
| Kategori | Controller |
| Tanggung jawab utama | Tiga tindakan baru atas hasil: Validasi, Rilis, dan *Kembalikan ke analis* |
| Service yang dipakai | `LabResultValidationService` (baru), `LabExaminationService` |
| Endpoint yang diurus | `POST /{id}/result/validate`, `POST /{id}/result/release`, `POST /{id}/result/return` — `LAB-API-v1` `r34` bagian 29 |
| Atribut akses | `[AccessAction("Validate", "Validate Lab Examination Result", AccessType = AccessTypes.Update, ...)]` berpasangan dengan `[AccessPermission("LabExaminationResult", "Validate")]`; pola yang sama untuk `Release` dan `Return`. Nama aksi khusus berpasangan `AccessTypes.Update` sudah berpreseden: `JournalController.cs:133-134` (`Approve`) |
| Catatan desain | Resource tetap `LabExaminationResult` — resource turunan yang lahir `MVP-8`. **Nama aksinya yang berbeda**, sehingga pemegang `Update` (analis) tidak otomatis memegang `Validate`. Itu persis pelajaran `LAB-CONFLICT-012`: kebijakan dicocokkan per nama aksi |

**`LabResultValidationService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabResultValidationService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menegakkan `INV-41`..`INV-47` dan `INV-50`..`INV-51` untuk tiga tindakan, lalu menulis fakta, riwayat, dan — saat rilis — pendaftaran rekam medis dalam satu penyimpanan |
| Dipanggil oleh | `LabExaminationController` |
| Membuka transaksi database | Tidak secara eksplisit — **satu** `SaveChangesAsync` per tindakan sudah atomik (20.1) |
| Urutan pemeriksaan | (1) pemeriksaan ada dan milik Patologi Klinik — `VAL-126`; (2) tidak batal atau gugur — `VAL-127`; (3) keadaan hasil sesuai tindakan — `VAL-124`, `VAL-125`, `VAL-133`, `VAL-134`; (4) lapis orang — `VAL-128`; (5) empat mata — `VAL-129`..`VAL-132`; (6) tulis, naikkan `Version`, simpan |
| Kenapa lapis orang diperiksa **sesudah** keadaan hasil | Supaya dokter yang menekan Validasi pada hasil Draft membaca sebab yang sebenarnya (*"belum Final"*), bukan penolakan kewenangan |
| Catatan desain | Dipisah dari `LabExaminationService` (1.222 baris) karena ketiga tindakan ini punya **pelaku, izin, dan integrasi** yang berbeda dari penulisan hasil. `LabExaminationService` tetap memegang penulisan hasil, Final, dan Reopen |
| Ekuivalen model lama | — |

**`LabClinicalPrivilegeResolver`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabClinicalPrivilegeResolver.cs` |
| Kategori | Service — adapter baca-saja ke `BC-HR` |
| Tanggung jawab utama | (1) Menjawab *"apakah pengguna ini memegang kode validasi atau rilis Patologi Klinik yang berlaku hari ini, dan bila tidak, kenapa"*. (2) Menentukan **penempatan jabatan** yang memberi pengguna aksi `Validate` atau `Release`, untuk snapshot peran |
| Dipanggil oleh | `LabResultValidationService` |
| Membuka transaksi database | Tidak — seluruh pembacaan `AsNoTracking` |
| Aturan pembacaan kewenangan | Pengguna → `ApplicationUser.WorkforceProfileId` → baris `WfpClinicalPrivilege` **dengan kode yang cocok**, `IsDelete = false`, `IsActive = true`. Hanya baris yang **masa berlakunya mencakup hari tindakan** yang dinilai. Di antara baris itu, satu saja yang `Suspended`, `Revoked`, atau `IsClinicalServiceBlocked = true` **menolak**; bila tidak ada, satu yang `Active` **menerima**. Hari dihitung menurut **zona waktu rumah sakit**, dan tanggal akhir **inklusif** (20.10 butir 8) |
| Hasil | `LabPrivilegeCheck` — diterima beserta `PrivilegeId` sebagai dasar kewenangan, atau ditolak beserta **satu sebab** `LabPrivilegeDenial` yang menjadi pesan terbaca (`AC-233`) |
| **Fail-closed** | Akun tanpa `WorkforceProfileId`, nol baris, atau baris yang tidak berlaku → **ditolak**. Pembacaan yang gagal karena galat → tindakan **tidak dilakukan** dan dijawab `503`. **Nol jalur pintas** (A5.10) |
| **Beda dari preseden Kamar Operasi** | `OperatingRoomCredentialResolver.cs:15-42` dipakai sebagai **pola membaca data**, bukan pola memutuskan. Resolver itu (a) **tidak** memfilter kode, dan (b) melaporkan tenaga tanpa data sebagai `NotAvailable` yang **tidak memblokir**. Keduanya ditolak di sini: Laboratorium wajib mencocokkan kode (`LAB-DEC-148`) dan wajib menolak bila data kosong |
| Snapshot penempatan | Dari penempatan `AspNetUserOrganization` pengguna yang aktif dan berlaku, dipilih yang `(DepartmentId, PositionId)`-nya memegang kebijakan aksi itu. Bila lebih dari satu, penempatan utama didahulukan, lalu nama jabatan secara abjad. Syarat kelayakan penempatan **disalin** dari `AccessPermissionService.cs:144-176` — **risiko penyimpangan dicatat**: bila platform mengubah syaratnya, snapshot dapat menunjuk penempatan yang berbeda dari yang benar-benar memberi izin. `AC-239` mengujinya |
| Ekuivalen model lama | — |

**`LabExaminationService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs` |
| Perubahan | (0) **`CancelAsync`** — menolak `422` bila `ReleasedAt` terisi (`VAL-143`), arah sementara `ARCH-GAP-LAB-09` sampai `DEC-LAB-019` dijawab. (1) **`ReopenResultAsync`** — nama `MVP-8` untuk `ReopenMicrobiologyResultAsync` — menolak `409` bila `ValidatedAt` terisi (`VAL-136`), menaikkan `Version`, dan menerjemahkan bentrokan menjadi `409`. (2) **`BuildCompletionResponse`** — `IsReleased` kini dibaca dari `ReleasedAt`, bukan konstanta `false`; `DeliveryBlockedReason` kosong bila sudah dirilis; ruas validasi dan rilis bertambah (`r34` 29.3). (3) **`GetResultSheetByOrderAsync`** dan **`GetResultFormAsync`** — ruas `resultStatus`, validasi, rilis, dan penanda pengecualian bertambah pada setiap baris. Nama pelaku dibaca **berkelompok** dalam satu kueri untuk seluruh baris, bukan satu kueri per baris |
| Catatan desain | Komentar `BuildCompletionResponse` yang menyatakan *"IsReleased selalu salah pada rilis ini"* diperbarui **hanya untuk Patologi Klinik**; Mikrobiologi tetap `false` sampai `S4d` |

**`LabWorklistController`** dan **`LabWorklistService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabWorklistController.cs`; `Areas/HealthServices/LaboratoryManagement/Services/LabWorklistService.cs` |
| Perubahan | (1) **`GET /lab-worklists/validation-queue`** baru, bersaudara dengan `GET /cito-overdue` yang sudah ada, memakai penyaring bersama yang sama (`TerapkanPenyaringBersama`). (2) **`BelumSelesai()`** kini juga mengeluarkan pemeriksaan yang `ReleasedAt`-nya terisi |
| Isi antrean | Tahap `AwaitingValidation`: Patologi Klinik, `FinalizedAt` terisi, `ValidatedAt` kosong. Tahap `AwaitingRelease`: `ValidatedAt` terisi, `ReleasedAt` kosong. Keduanya tanpa pemeriksaan batal atau gugur. Urutan: **cito lebih dulu**, lalu yang paling lama menunggu — `LAB-FE-006` |
| Kenapa perubahan (2) ikut di sini | Pemeriksaan yang sudah dirilis **sudah selesai dikerjakan**. Tanpanya, pemeriksaan cito yang sudah dirilis tetap tercatat terlambat sampai seseorang menekan selesai pada order — bertentangan dengan `AC-17`, yang menghitung keterlambatan **sampai hasil dirilis**. Mikrobiologi dan Patologi Anatomi tidak terdampak, sebab `ReleasedAt` keduanya selalu kosong sampai `S4d`/`S4e` |
| Hak akses | `LabWorklist : Read` — sama dengan kedua jalur saudaranya. Pemvalidasi dan perilis wajib diberi kebijakan ini (20.7) |

**`LabMonitoringService`** dan **`LabOrderService`** — `Diperbarui`,
`Areas/HealthServices/LaboratoryManagement/Services/`. Satu ruas turunan `resultProgress` pada
daftar Pemeriksaan Patologi Klinik (`GET /lab-monitoring/clinical-pathology`) dan detail order
(`GET /lab-orders/{id}`). Nilainya `InProgress` (*Dalam Pemeriksaan*) selama ada pemeriksaan tidak
batal yang belum dirilis, `AllReleased` (*Selesai*) bila seluruhnya dirilis, dan kosong bila order
tidak punya pemeriksaan tidak batal. **Nol kolom tersimpan** (`LAB-DEC-135`, `AC-199`). Namanya
sengaja **bukan** `Completed`, sebab `LabOrderStatus.Completed` sudah ada dengan arti lain — lihat
`LAB-CONFLICT-014` (20.12).

**`LabExamination`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` — **14 kolom ditambahkan**, seluruhnya nullable |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabExamination.cs` |
| Kolom baru | Tujuh untuk validasi dan tujuh untuk rilis — rinciannya pada 20.6 dan kamus data bagian 17 |
| Kolom yang **tidak** berubah | Seluruh kolom lama. `ExaminationStatus` tetap `Ordered`/`ChargeEligible`/`Voided`/`Cancelled` (`LAB-DEC-080`) |
| Catatan desain | Komentar baris 107-120 dan 188-201 yang menyatakan *"nol `ValidatedAt` maupun `ReleasedAt`"* diperbarui. Kolom pengguna tetap **tanpa foreign key**, mengikuti `ResultEnteredByUserId`, dan penulisnya wajib mengisi `null` — bukan `Guid.Empty` — bila pelakunya tidak diketahui |

**`LabTransitionHistory`** — `Sudah ada`, `Areas/HealthServices/LaboratoryManagement/Models/LabTransitionHistory.cs`.
Nol kolom baru. Tiga nilai `Action` baru: `LabExamination.ValidateResult` (`Finalized` →
`Validated`), `LabExamination.ReleaseResult` (`Validated` → `Released`), dan
`LabExamination.ReturnResultToAnalyst` (`Validated` → `Draft`, `ReasonCode` wajib, `ReasonNote`
bila alasannya menuntut catatan). **Baris validasi tidak pernah diubah** ketika hasilnya
dikembalikan — itulah yang membuat *"validasi yang dibatalkan tetap terbaca"* (`INV-47`,
`AC-206`). Catatan pengecualian empat mata disimpan pada `ReasonNote` baris validasi atau rilis.

**`LabResultCorrectionReason`** dan **`LabFourEyesExceptionReason`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` — keduanya |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Models/LabResultCorrectionReason.cs`; `Areas/HealthServices/LaboratoryManagement/Models/LabFourEyesExceptionReason.cs` |
| Kategori | Data induk milik Laboratorium, berprefix `Lab` dan di dalam submodul — `LAB-OPEN-021`, mengikuti `LabOrganism` |
| Kolom | `ReasonCode`, `ReasonName`, `Description`, `RequiresNote`, `IsActive`, `SortOrder` |
| Kenapa dua tabel, bukan satu berpenanda | Arsitektur A5.4: yang satu menjawab *kenapa hasil diubah*, yang lain *kenapa kewenangan dirangkap*. Satu tabel berpenanda jenis membuat laporan mutu wajib selalu ingat menyaring — dan kelupaan sekali menghitung *"shift tunggal"* sebagai kesalahan hasil |
| Kenapa `RequiresNote` ada | Pola `LAB-DEC-019` yang **diadopsi tegas** `LAB-DEC-082` untuk alasan koreksi. Bagi alasan pengecualian, pola itu **usulan** (`ARCH-GAP-LAB-08` butir 4) |
| Controller | `LabResultCorrectionReasonController.cs` dan `LabFourEyesExceptionReasonController.cs` — `Baru`, di `Controllers/`; sembilan endpoint masing-masing, mengikuti permukaan baseline `LabOrganism` (`r31`) ditambah `PUT /{id}/system-flags` dari `LabRejectionReasonController` |
| Service | `LabResultCorrectionReasonService` dan `LabFourEyesExceptionReasonService` — `Baru`, berdua di `Services/LabResultReasonMasterDataService.cs`, sejajar `LabOrganismService` dan `LabAntibioticService` di `LabMicrobiologyMasterDataService.cs` |
| Configuration | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabResultCorrectionReasonConfiguration.cs` dan `LabFourEyesExceptionReasonConfiguration.cs` — `Baru`. Index unik `ReasonCode` **parsial** `IsDelete = false` |
| Nol endpoint hapus | Sama dengan `LabOrganism`: alasan yang pernah dipakai tidak boleh hilang dari riwayat. Dinonaktifkan, bukan dihapus |

**`LabClinicalPrivilegeCodes`** — `Baru`, `Areas/HealthServices/LaboratoryManagement/Constants/LabClinicalPrivilegeCodes.cs`
(folder `Constants/` baru di submodul). Dua konstanta untuk `S4`: kode validasi dan kode rilis
Patologi Klinik. Nilainya **usulan** `LAB-VAL-PK` dan `LAB-REL-PK`, dan **baru final lewat
`LAB-COORD-016`** bersama pemilik Human Resource. Konstanta, bukan data — alasannya 20.9.

**Enum baru** — `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs`:

| Enum | Nilai | Disimpan? | Kegunaan |
|---|---|:---:|---|
| `LabPrivilegeKind` | `Validation = 1`, `Release = 2` | Tidak | Parameter resolver |
| `LabPrivilegeDenial` | `NoWorkforceProfile = 1`, `NotAppointed = 2`, `PendingApproval = 3`, `NotYetEffective = 4`, `Expired = 5`, `Suspended = 6`, `Revoked = 7`, `ClinicalServiceBlocked = 8` | Tidak | Sebab penolakan yang terbaca (`AC-233`) |
| `LabResultStatus` | `NotEntered = 1`, `Draft = 2`, `Final = 3`, `Validated = 4`, `Released = 5` | **Tidak** — diturunkan | Ruas respons `resultStatus` yang diizinkan `LAB-DEC-080` |
| `LabOrderResultProgress` | `InProgress = 1`, `AllReleased = 2` | **Tidak** — diturunkan | Ruas respons `resultProgress` |
| `LabValidationQueueStage` | `AwaitingValidation = 1`, `AwaitingRelease = 2` | Tidak | Penyaring antrean |

Tanpa nilai bawaan; seluruhnya diserialisasi sebagai **teks**, mengikuti konvensi enum respons
Laboratorium.

**`ClinicalDocumentKind`** — `Diperbarui`, **milik Rekam Medis**,
`Areas/HealthServices/MedicalRecordManagement/Enums/ClinicalDocumentKind.cs`. Satu nilai baru
`LaboratoryResult = 15`, sesuai kesepakatan `LAB-COORD-002` (*"satu nilai pada daftar jenis
dokumen klinis, untuk hasil laboratorium"*). Himpunan `JenisYangDitegakkan` pada
`ClinicalDocumentIntegrityService.cs:81-87` **tidak** diubah (20.9).

> **Koreksi 2026-09-29 — `15`, bukan `14`.** Rancangan ini semula menetapkan `14`. Angka itu
> diambil `HemodialysisSession` (commit `89028993`, 2026-09-22), yang masuk ke branch `yoga`
> sesudah rancangan diaudit pada `ddeb5ed8`. Pemilik modul memilih `15` saat `BE-LAB-70`
> dikerjakan. Kesepakatan `LAB-COORD-002` menyangkut **adanya satu nilai**, bukan angkanya.

**DTO** — `Areas/HealthServices/LaboratoryManagement/DTOs/`:

| Class | Berkas | Jenis | Isi |
|---|---|---|---|
| `LabResultSignOffRequest` | `LabExaminationResultDtos.cs` — `Diperbarui` | Request | `ExceptionReasonId` (Guid?, wajib bila pelaku merangkap peran), `ExceptionNote` (string?, maks. 500, wajib bila alasannya `RequiresNote`). Dipakai Validasi **dan** Rilis |
| `LabResultReturnRequest` | Sama | Request | `CorrectionReasonId` (Guid, wajib), `Note` (string?, maks. 500, wajib bila alasannya `RequiresNote`) |
| `LabExaminationCompletionResponse` | Sama | Response — `Diperbarui` | Ruas validasi, rilis, pengecualian, dan `resultStatus` bertambah — `r34` 29.3. `IsReleased` kini bernilai sebenarnya |
| `LabExaminationResultFormResponse` | Sama | Response — `Diperbarui` | Ruas yang sama, ditambah `resultEnteredByUserId` supaya layar dapat memperingatkan pengisi **sebelum** ia menekan Validasi |
| `LabValidationQueueQuery` | `LabWorklistDtos.cs` — `Diperbarui` | PagedQuery | Mewarisi `LabWorklistPagedQuery`, tambah `Stage` (wajib) |
| `LabValidationQueueItemResponse` | Sama | Response | 29.4 |
| `LabResultReason*` — `CreateRequest`, `UpdateRequest`, `StatusRequest`, `SystemFlagsRequest`, `Response`, `PagedQuery`, `OptionResponse`, `FilterMetadataResponse`, `SummaryResponse` | `LabResultReasonMasterDataDtos.cs` — `Baru` | Create/Update/Status/Response/PagedQuery/Option | **Satu set** dipakai kedua data induk alasan — bentuk kolomnya identik. Menyalin pola `LabMicrobiologyMasterDataDtos.cs`, **dengan satu perbedaan yang disengaja:** `UpdateRequest` **tidak membawa** `IsActive`. Status hanya berubah lewat `StatusRequest`, sehingga jebakan yang ditemukan `FE-LAB-24` — `IsActive` yang tidak dikirim terbaca `true` lalu menghidupkan kembali baris nonaktif diam-diam — tidak dapat terjadi |

### 20.5 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Constants/
│   └── LabClinicalPrivilegeCodes.cs            # Baru — folder baru di submodul
├── Controllers/
│   ├── LabExaminationController.cs             # Diperbarui — validate, release, return
│   ├── LabWorklistController.cs                # Diperbarui — validation-queue
│   ├── LabFourEyesExceptionReasonController.cs # Baru
│   └── LabResultCorrectionReasonController.cs  # Baru
├── DTOs/
│   ├── LabExaminationResultDtos.cs             # Diperbarui
│   ├── LabWorklistDtos.cs                      # Diperbarui
│   ├── LabMonitoringDtos.cs                    # Diperbarui — resultProgress
│   ├── LabOrderDtos.cs                         # Diperbarui — resultProgress
│   └── LabResultReasonMasterDataDtos.cs        # Baru
├── Enums/
│   └── LaboratoryEnums.cs                      # Diperbarui — lima enum baru
├── Models/
│   ├── LabExamination.cs                       # Diperbarui — 14 kolom
│   ├── LabFourEyesExceptionReason.cs           # Baru
│   └── LabResultCorrectionReason.cs            # Baru
└── Services/
    ├── LabClinicalPrivilegeResolver.cs         # Baru
    ├── LabResultValidationService.cs           # Baru
    ├── LabResultReasonMasterDataService.cs     # Baru — dua class
    ├── LabExaminationService.cs                # Diperbarui
    ├── LabWorklistService.cs                   # Diperbarui
    ├── LabMonitoringService.cs                 # Diperbarui
    └── LabOrderService.cs                      # Diperbarui
Areas/HealthServices/MedicalRecordManagement/
└── Enums/
    └── ClinicalDocumentKind.cs                 # Diperbarui — satu nilai, milik Rekam Medis
Repositories/Configurations/HealthServices/LaboratoryManagement/
├── LabExaminationConfiguration.cs              # Diperbarui — dua FK, dua index
├── LabFourEyesExceptionReasonConfiguration.cs  # Baru
└── LabResultCorrectionReasonConfiguration.cs   # Baru
Repositories/ApplicationDbContext.cs            # Diperbarui — dua DbSet
Program.cs (registrasi DI)                      # Diperbarui — empat service AddScoped
Migrations/
└── <timestamp>_AddLabResultValidationAndRelease.cs  # Baru
```

Nol penyimpangan struktur baru. Folder `Constants/` di dalam submodul baru bagi Laboratorium;
bila pemilik arsitektur backend lebih memilih konstanta itu di `Services/`, pemindahannya nol
berdampak perilaku.

### 20.6 Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `LabExamination` | `Diperbarui` | **Ditambah:** `ValidatedAt`, `ValidatedByUserId`, `ValidatedByPositionId`, `ValidatedByPositionNameSnapshot`, `ValidatedByPrivilegeId`, `ValidationExceptionReasonId`, `ValidationExceptionReasonNameSnapshot`, `ReleasedAt`, `ReleasedByUserId`, `ReleasedByPositionId`, `ReleasedByPositionNameSnapshot`, `ReleasedByPrivilegeId`, `ReleaseExceptionReasonId`, `ReleaseExceptionReasonNameSnapshot`. **Nol kolom lama berubah** | 14 kolom nullable tanpa nilai bawaan, dua FK `Restrict`, dua index |
| `LabResultCorrectionReason` | `Baru` | Seluruh kolom | Satu tabel, satu index unik parsial |
| `LabFourEyesExceptionReason` | `Baru` | Seluruh kolom | Sama |
| `LabTransitionHistory` | `Sudah ada` | Nol | Nol |
| `MrcClinicalDocumentIntegrity` | `Sudah ada`, milik Rekam Medis | Nol — `DocumentKind` disimpan `int` | Nol |

**Kenapa nama jabatan disalin sebagai teks.** Sama dengan `ProcedureNameSnapshot`: jabatan dapat
dinamai ulang, dan dokumen yang sudah terjadi tidak boleh ikut berubah (`AC-239`).

**Kenapa nama alasan pengecualian juga disalin.** Penandanya **tercetak** (`LAB-FE-004`). Bila
kepala instalasi kelak membetulkan ejaan alasan, hasil lama tidak boleh ikut berubah bunyinya.

### 20.7 Rencana migration dan urutan rilis

**Migration `AddLabResultValidationAndRelease`** — satu migration:

| Langkah | Isi | Tanpa mematikan layanan? |
|---:|---|:---:|
| 1 | Buat `LabResultCorrectionReason` dan `LabFourEyesExceptionReason` beserta index unik parsialnya | Ya — tabel baru |
| 2 | Tambah 14 kolom nullable pada `LabExamination` | Ya — kolom nullable tanpa nilai bawaan hanya mengubah metadata di PostgreSQL |
| 3 | Tambah dua FK `Restrict` ke kedua tabel alasan dan dua index | Ya — nol baris menunjuk tabel baru saat FK dipasang |

**Pengisian data lama: nol.** Kosong adalah **kebenaran** bagi seluruh baris yang sudah ada — tidak
satu pun hasil pernah divalidasi atau dirilis sebelum `S4`. Mengisinya berarti mengarang pengesah.

**Langkah mundur.** Sebelum ada satu pun validasi, `Down` migration aman dijalankan. **Sesudahnya,
yang dimundurkan cukup kodenya**: kolom yang tertinggal nol dibaca siapa pun dan tidak membuka apa
pun, sedangkan menjatuhkannya menghapus bukti siapa yang pernah mengesahkan hasil pasien.

**Urutan rilis — dan kenapa kode boleh dideploy sebelum penahan terjawab.** Pemakaian nyata
tertutup oleh **tiga kunci yang dipegang manusia**, bukan oleh kode: kebijakan aksi di layar Akses
Role, kode kewenangan di katalog Human Resource, dan penunjukan per orang. Selama ketiganya belum
diberikan, resolver menolak setiap validasi dan rilis (**fail-closed**). Perilaku lain yang ikut
berubah — penjaga Reopen dan penyaring Daftar Kerja — tidak berdampak selama nol hasil divalidasi.

| Langkah | Siapa | Syarat |
|---:|---|---|
| 1 | Deploy kode dan migration | `MVP-8` sudah dirilis |
| 2 | Aplikasi start; registri memuat `LabExaminationResult : Validate`, `: Release`, `: Return`, dan dua resource data induk | Otomatis |
| 3 | Kepala instalasi mengisi kedua daftar alasan lewat layarnya — sekurang-kurangnya satu baris aktif masing-masing (20.8) | Kebijakan data induk diberikan kepadanya |
| 4 | Pemilik Human Resource menambah dua kode Patologi Klinik ke katalog — **nilainya wajib sama persis** dengan `LabClinicalPrivilegeCodes` | `LAB-COORD-016` |
| 5 | Penunjukan dicatat pada kredensial Human Resource: dr. Bima untuk validasi (`LAB-DEC-150`); pemegang rilis (`DEC-LAB-018`); pemegang kedua per shift (`DEC-LAB-011` sisa) | **Penahan pemakaian** terjawab |
| 6 | Admin membaca jabatan mana yang dokter berkewenangan laboratorium dan jabatan mana yang boleh merilis (`UNK-P14-03`), lalu memberi `Validate`, `Release`, dan `Return` serta `LabWorklist : Read` hanya kepada jabatan itu | `DEC-LAB-017` terjawab |
| 7 | Satu hasil uji divalidasi, dirilis, dan diperiksa baris rekam medisnya | Sebelum jendela ditutup |

**Larangan yang sama dengan 19.7:** kebijakan `Validate` dan `Release` **tidak boleh disalin**
otomatis dari pemegang `LabExaminationResult : Update`. Penyalinan memberikannya kepada analis —
dan itu melanggar `LAB-DEC-150` tanpa satu pun galat.

### 20.8 Rencana data master awal

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `LabResultCorrectionReason` | **Sekurang-kurangnya satu baris aktif.** Usulan awal berbukti: `SAMPEL-TERTUKAR` *"Sampel tertukar"* (contoh BR-91) dan `SALAH-KETIK` *"Salah ketik hasil"* (`LAB-DEC-082`) | Kepala instalasi — dikonfirmasi lalu diisi **lewat layar** pada langkah 3 (20.7) |
| `LabFourEyesExceptionReason` | **Sekurang-kurangnya satu baris aktif.** Usulan awal berbukti: `SHIFT-TUNGGAL` *"Shift tunggal, tidak ada dokter lain bertugas"* (contoh BR-01, disesuaikan A5.4 karena pemvalidasi kini dokter) | Kepala instalasi — pengelolanya sendiri masih usulan (`ARCH-GAP-LAB-08` butir 4) |
| `MstClinicalPrivilegeCatalog` (Human Resource) | Dua kode: validasi dan rilis Patologi Klinik | Pemilik Human Resource, `LAB-COORD-016` |
| `WfpClinicalPrivilege` (Human Resource) | dr. Bima untuk validasi; pemegang rilis; pemegang kedua per shift | dr. Bima selaku penetap (`LAB-DEC-150` butir 2), dicatat lewat Human Resource |
| Kebijakan hak akses | `Validate`, `Release`, `Return`, `LabWorklist : Read`, dan hak baca kedua daftar alasan bagi jabatan `UNK-P14-03` | Admin sistem |

**Kenapa nol seeder.** Kode dan nama alasan adalah kebijakan rumah sakit yang belum dikonfirmasi.
Seeder akan mengunci nilai karangan ke setiap lingkungan; pengisian lewat layar meninggalkan jejak
**siapa** yang menetapkannya. `LAB-DEC-019` meminta data awal **disiapkan** pada rilis — bukan
mewajibkan seeder.

> **⚠ Tanpa isi, dua jalan tertutup sama sekali.** Daftar alasan koreksi kosong → *Kembalikan ke
> analis* tidak dapat dipakai, dan perilis yang menemukan sampel tertukar hanya dapat menolak
> merilis tanpa cara mengembalikan hasil. Daftar alasan pengecualian kosong → dokter tunggal
> pada malam hari **tidak dapat merilis** hasil yang ia validasi sendiri, dan hasil kritis menunggu
> sampai pagi. Definition of Done karena itu memeriksa keduanya.

### 20.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Status `Validated` dan `Released` pada `LabExaminationStatus` | `LAB-DEC-080` — enum itu bersumbu kelayakan tagih; satu kolom, dua sumbu |
| Tabel atau aggregate "Validasi" tersendiri | A5.4 — dua sumber kebenaran atas satu kejadian |
| Daftar penunjukan milik Laboratorium, atau salinan penunjukan dari Human Resource | `LAB-DEC-148`; salinan membuat penunjukan yang dicabut tetap berlaku sampai salinannya diperbarui |
| Kode kewenangan disimpan sebagai data — misalnya kolom pada `LabDisciplineSetting` | Membuat **kunci otorisasi dapat diubah dari layar**: siapa pun pemegang hak ubah pengaturan dapat mengarahkan validasi ke kode yang ia pegang sendiri. Konstanta berubah lewat tinjauan kode |
| Jalur pintas saat data kewenangan kosong | A5.10. Preseden Kamar Operasi justru **mengizinkan** (`NotAvailable`); itu yang tidak ditiru |
| Tombol "Validasi semua" dan "Rilis semua" | Tidak diminta keputusan mana pun. Validasi adalah pernyataan per hasil (`LAB-DEC-008`); tindakan massal melemahkan empat mata. Dapat diusulkan lewat `grill-me` |
| Pemberitahuan kepada dokter pada setiap rilis | Gerbang 0C.2 dimensi 15 — tidak material. Pemberitahuan tersimpan milik nilai kritis dan koreksi (`S5`, `S6`) |
| **Peringatan satu pemegang per shift** (`LAB-DEC-022` butir 4) | Butuh data **jadwal jaga** yang sumbernya belum ditetapkan, dan bentuk jawabannya menunggu `DEC-LAB-011` sisa — dokter kedua, validasi jarak jauh, atau menunggu pagi menghasilkan aturan peringatan yang berbeda. **Pengganti selama MVP:** kepala instalasi memeriksa daftar pemegang kode lewat layar kredensial Human Resource yang sudah ada |
| Endpoint *"kewenangan saya"* agar layar tahu lebih dulu apakah pengguna ditunjuk | Tidak dibutuhkan untuk kebenaran: backend menolak dengan sebab yang terbaca (`AC-233`). Dapat ditambahkan bila pengguna merasa terganggu |
| Kolom `ReturnCount` | Dapat diturunkan dari riwayat; kolom hitung kedua dapat melenceng dari kejadiannya |
| Snapshot departemen di samping jabatan | `LAB-DEC-150` meminta **peran/jabatan** |
| Penyaringan hasil belum dirilis bagi pembaca di luar laboratorium | Nol pembaca di luar modul Laboratorium pada kedua repository hari ini. Kewajiban itu milik jalur baca yang kelak dibangun (`S17`, `S18`), dengan `isReleased` sebagai sumbernya |
| Mengubah `JenisYangDitegakkan` milik Rekam Medis | Milik pemilik rekam medis. `S4` mendaftarkan dokumen yang **langsung tertanda tangan dan terkunci**; penegakan `EnsureMutableAsync` baru dibutuhkan `S6` |
| Mengubah `PUT /lab-orders/{id}/complete` | `LAB-CONFLICT-014` menunggu keputusan pemilik (20.12) |

### 20.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Kesepuluh butir disetujui 2026-09-25** oleh Yoga Aji Pratama, bersama kelima kontrak
> `EPIC-LAB-15`, lewat instruksi *"Setujui kelima kontrak beserta 10 butir itu dan lanjut ke
> /quilvian-engineering-skills:plan-module-delivery"*. Yang disetujui adalah **kolom "Usulan
> rancangan"** di bawah: butir 5 **kata per kata**, butir 6 **pilihan A — perilis**. Dua butir
> tetap bergantung pihak lain walau sudah disetujui pemilik modul: **butir 7** — nilai kode baru
> final lewat `LAB-COORD-016` bersama pemilik Human Resource; **butir 8** — arti penanda
> `IsClinicalServiceBlocked` dibaca apa adanya sampai pemilik Human Resource menyatakan lain.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | Snapshot peran **perilis** (`ARCH-GAP-LAB-08` butir 1) | Disimpan simetris dengan pemvalidasi: `ReleasedByPositionId` dan `ReleasedByPositionNameSnapshot` | Baris *Otorisasi oleh* hanya memuat nama |
| 2 | **Dasar kewenangan** (butir 2) | Disimpan: `ValidatedByPrivilegeId` dan `ReleasedByPrivilegeId` — penunjuk baris `WfpClinicalPrivilege` yang berlaku saat bertindak, tanpa foreign key lintas modul | Auditor merangkai sendiri riwayat Human Resource yang bisa sudah berubah |
| 3 | Rilis dan pendaftaran rekam medis **atomik** (butir 3) | Satu `SaveChangesAsync` (20.1) | Rilis dapat berhasil tanpa dokumen rekam medis — hasil yang tidak dapat dikoreksi kelak |
| 4 | **Pengelola** daftar alasan pengecualian (butir 4) | Kepala instalasi lewat layar; `RequiresNote` hanya disetel admin sistem; data awal sebelum rilis — pola `LAB-DEC-019` | Pemilik menetapkan pengelola lain |
| 5 | **Bunyi penanda** pengecualian (butir 5) — **tercetak, disetujui kata per kata** | Rangkap pengisi–pemvalidasi: *"Divalidasi oleh pengisi sendiri — {nama} — {alasan}"* (bunyi `LAB-DEC-003`). Rangkap pemvalidasi–perilis: *"Dirilis oleh pemvalidasi sendiri — {nama} — {alasan}"* | Pemilik menetapkan bunyi lain |
| 6 | **Penanda tangan dokumen rekam medis** | **A (disarankan): perilis.** `RegisterSignedAsync` mencatat penulis sekaligus penanda tangan dan mengisi waktu tanda tangan = saat dipanggil; satu-satunya orang yang bertindak pada saat itu adalah perilis. B: pemvalidasi — waktu tanda tangan akan menyebut saat rilis, bukan saat ia memvalidasi. C: analis pengisi — ia tidak mengesahkan apa pun. Preseden Farmasi (`ConsultationFinalizationService.cs:175-177`) memilih *penulis isi*; bagi hasil lab, penulis isi terbagi tiga orang, jadi presedennya tidak memutuskan | Bila B atau C, `RegisterAsync` dan penandatanganan terpisah dibutuhkan, dan atomiknya perlu dirancang ulang |
| 7 | **Kode kewenangan** | `LAB-VAL-PK` dan `LAB-REL-PK` | Final lewat `LAB-COORD-016`; hanya konstanta yang berubah |
| 8 | **Aturan menilai baris kewenangan** | Hanya baris yang masa berlakunya mencakup hari tindakan; hari menurut zona waktu rumah sakit; tanggal akhir inklusif; `IsClinicalServiceBlocked = true` **menolak** — penanda Human Resource yang namanya *layanan klinis diblokir* dibaca apa adanya | Pemilik Human Resource menjelaskan arti penanda itu bila berbeda |
| 9 | **Pengisi hasil tidak tercatat** — `ResultEnteredByUserId` kosong | Validasi **ditolak** (`VAL-130`): empat mata tidak dapat dibuktikan tanpa tahu siapa pengisinya. Analis membuka kembali lalu menyimpan ulang | Validasi diizinkan dengan penanda tersendiri |
| 10 | **Batal pemeriksaan sesudah rilis** — penjaga baru pada `POST /{id}/cancel` yang sudah ada | **Ditolak** (`VAL-143`), sebagai **arah sementara** `ARCH-GAP-LAB-09` sampai `DEC-LAB-019` dijawab | Tanpa penjaga ini, pemeriksaan yang hasilnya sudah dibaca dokter dapat dibatalkan — hasilnya hilang dari pandangan tanpa jejak koreksi |

### 20.11 Keamanan, privasi, dan pencatatan

| Hal | Rancangan |
|---|---|
| Autentikasi | Tidak berubah — `[Authorize]` pada controller |
| Hak akses | `LabExaminationResult : Validate`, `: Release`, `: Return` untuk tiga tindakan; `LabWorklist : Read` untuk antrean; empat aksi per data induk alasan. Lihat `LAB-PERM-v1` revision 11 |
| Lapis orang | Ditegakkan resolver di dalam service. Hak akses menjawab *"boleh menekan?"*, resolver menjawab *"orang ini ditunjuk?"* — pola yang sama dengan ketiga pembatasan `permission-audit-matrix` bagian 3 |
| Privasi | Antrean memuat nama pasien, nomor rekam medis, dan nilai hasil; hanya dapat dibuka pemegang `LabWorklist : Read`. Tidak melebihi apa yang sudah dibuka halaman hasil per order hari ini |
| Pencatatan | Validasi, rilis, dan pengembalian dicatat logger dengan `EntityId`, controller, action, dan status. **Nilai hasil, catatan pengecualian, catatan pengembalian, dan nama pasien tidak masuk log** |
| Permintaan ganda | Validasi kedua `409` (`VAL-125`); rilis kedua `409` (`VAL-133`); pendaftaran rekam medis kedua ditolak index unik; dua tindakan bersamaan dijaga `Version` (20.1) |
| Laboratorium tidak menulis ke Human Resource | Resolver hanya `AsNoTracking`; nol `Add`/`Update` pada entity Human Resource (`AC-232`) |

### 20.12 Temuan yang diteruskan

| Temuan | Diteruskan ke | Kenapa tidak diselesaikan di sini |
|---|---|---|
| `Version` tidak dinaikkan pada simpan hasil, Final, dan konsultasi; klaim `409` pada `LAB-API-v1` `r33` 28.2 untuk *"baris baru saja diubah orang lain"* belum benar pada kode | `/plan-module-delivery` — scope `BE-LAB-68`/`BE-LAB-69` pada roadmap `MVP-8` | Ketiga tindakan itu milik `EPIC-LAB-14` yang kontraknya sudah disetujui. `S4` hanya memperbaiki Reopen, yang memang ia sentuh |
| ✅ **Ditutup 2026-09-25 oleh `LAB-DEC-154`** — order hanya `Completed` bila seluruh pemeriksaan tidak batal sudah dirilis; rancangannya bagian 22. Isi asli: **`LAB-CONFLICT-014`** — `PUT /lab-orders/{id}/complete` (`LabOrderService.cs:1051-1059`) memindahkan order `InProcess` → `Completed` **tanpa memeriksa hasil**, dan layar menampilkannya sebagai *"Selesai"* (`LabFilterMetadataFactory.cs:387`). `LAB-DEC-135` dan `AC-199` menyatakan *Selesai* hanya bila seluruh pemeriksaan tidak batal sudah **dirilis**. Sesudah `S4`, order dapat berlabel *Selesai* dua kali dengan arti berbeda | `/grill-me` — pemilik modul | Mengubah endpoint yang sudah berjalan adalah keputusan produk. **Usulan:** endpoint manual ditolak selama masih ada pemeriksaan tidak batal yang belum dirilis. **Selama belum diputuskan**, `S4` menyajikan labelnya pada ruas terpisah `resultProgress` dan tidak menyentuh `OrderStatus` |
| Baris `S9` pada gerbang tertinggal dari `LAB-COORD-002` | `/requirement-completeness-gate` | Penilaian slice milik gerbang |
| Preseden Kamar Operasi tidak fail-closed | Tidak diteruskan — itu keputusan modul Kamar Operasi (`OPS-DEC-017`), dicatat hanya supaya tidak ditiru | — |

### 20.13 Traceability bagian 20

| Yang dirancang | Keputusan | Arsitektur domain | Kontrak | AC |
|---|---|---|---|---|
| Validasi hanya atas hasil Final | `LAB-DEC-135` | `INV-41` | `LAB-VAL-v1` `r12` `VAL-124` | `AC-196` |
| Empat mata validasi dan rilis | `LAB-DEC-003`, `LAB-DEC-120` | `INV-42`, `INV-43`, `LAB-DC-058` | `VAL-129`..`VAL-132` | `AC-01`, `AC-02` |
| Dua lapis kewenangan, per disiplin, hanya dokter | `LAB-DEC-142`, `LAB-DEC-143`, `LAB-DEC-148`, `LAB-DEC-150` | `INV-45`, `LAB-DC-055`, `LAB-DC-056` | `LAB-PERM-v1` revision 11; `LAB-INT-v1` `r4` `INT-07`; `VAL-128` | `AC-215`..`AC-217`, `AC-229`..`AC-233`, `AC-238`. **`AC-218`** (pesan menyebut disiplin yang belum ditunjuk) baru dapat dibuktikan bersama `S4d` |
| Snapshot peran | `LAB-DEC-150` butir 4 | `INV-46` | `r34` 29.3 | `AC-239` |
| Rilis terpisah dari validasi | `LAB-INH-007`, `LAB-DEC-120` | `INV-44` | `VAL-133` | `AC-217` |
| *Kembalikan ke analis* | `LAB-DEC-138` | `INV-47`, `LAB-DC-053`, `LAB-DC-054` | `VAL-134`, `VAL-135`; `LAB-STATE-v1` `r5` | `AC-205`..`AC-207` |
| Reopen ditolak sesudah validasi | `LAB-DEC-135` butir 3 | `INV-48` | `VAL-136` | `AC-197` |
| Pendaftaran rekam medis saat rilis | `LAB-DEC-017` | `INV-50`, `LAB-DC-057` | `LAB-INT-v1` `r4` `INT-08` | Belum punya AC di decision log — diuji lewat baris `INT-08` pada `testing/acceptance-test-matrix.md` amandemen 2026-09-25 |
| Rilis per pemeriksaan dan label order | `LAB-DEC-008`, `LAB-DEC-135` | A5.7 | `r34` 29.5 `resultProgress` | `AC-08`, `AC-198`, `AC-199` |
| Antrean validasi | `LAB-DEC-135` butir 2 | A5.2 | `r34` 29.4 | `AC-196` |
| Dua data induk alasan | `LAB-DEC-082`, `LAB-DEC-138`, `LAB-DEC-003` | `LAB-DC-054`, `LAB-DC-058` | `r34` 29.6; `VAL-140`..`VAL-142` | `AC-205` |
| Batal ditolak sesudah rilis | `LAB-DEC-138`, `LAB-DEC-063`; arah sementara `DEC-LAB-019` | `ARCH-GAP-LAB-09` | `VAL-143` | — |

## 21. Rancangan 2026-09-25 (kedua) — `S4d-1` validasi dan rilis hasil Mikrobiologi

**Bagian ini memperluas bagian 20, tidak menyalinnya.** Seluruh rancangan bagian 20 — tiga
tindakan, pembaca kewenangan, empat mata, batas transaksi, konkurensi, pendaftaran rekam medis,
dua daftar alasan — berlaku bagi Mikrobiologi **apa adanya**. Yang ditulis di bawah hanya yang
berubah.

### 21.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — approval tetap tindakan pemilik modul. **Keempat kontraknya disetujui 2026-09-25**, beserta kelima butir 21.10 dan perubahan bunyi `VAL-126` |
| Masukan | `00-interview-decisions.md` **revision 76**; `LAB-RCG-001-r9` bagian 0D; `LAB-DA-001` **revision 9 bagian A6**; bagian 20 beserta kontrak `r34`/`r12`/rev 11/`r5`/`INT r4` yang **approved** 2026-09-25 |
| SHA | Backend **`31b12f07`** (branch `yoga`), frontend **`0bcd15724`** (branch `YogaV2`) — **bergeser** dari `ddeb5ed8`/`72607a087` |
| Impact scan | **Dijalankan, nol dampak.** Backend 22 commit: nol berkas di `LaboratoryManagement`, `MedicalRecordManagement`, `CredentialingManagement`, dan `Services/Security`; commit `10d68bf7` *"updates BE modul lab"* **hanya dokumen blueprint**; `Program.cs` menambah dua registrasi Farmasi/Billing. **Satu akibat teknis:** migration Gizi dan Farmasi menggeser `ApplicationDbContextModelSnapshot.cs`, sehingga migration `BE-LAB-70` wajib dibangkitkan **di atas snapshot baru**. Frontend 7 commit: nol berkas Laboratorium. Capability map revision 5 **tetap berlaku** |
| Gerbang requirement | `S4d-1` **`READY_FOR_DOMAIN_DESIGN`**, independen dari `S4d-2` (0D.5) |
| Gerbang arsitektur domain | `S4d-1` **`DOMAIN_ARCHITECTURE_READY`** — A6. Nol konsep baru; `INV-52`, `INV-53`; usulan `ARCH-GAP-LAB-10` |
| Yang dirancang | Tiga tindakan bagian 20 **menerima Mikrobiologi**; penjaga hasil `Sementara`; dua kode kewenangan Mikrobiologi; antrean dua disiplin; ruas pengesah pada respons hasil Mikrobiologi; label order pada daftar Pemeriksaan Mikrobiologi |
| Yang **tidak** dirancang | `S4d-2` hasil `Sementara` (`DEC-LAB-020`); `S4e` Patologi Anatomi (`DEC-LAB-021`); nilai kritis `S5`; koreksi `S6`; **cetakan Mikrobiologi** — frontend belum punya komponen cetak Mikrobiologi sama sekali, ruasnya baru ada di respons backend; cetakan milik `S17` |
| Penahan **pemakaian nyata** | `DEC-LAB-017` sejenis (pemilik `DR-LAB-002`); **dua** pemegang validasi Mikrobiologi tercatat (`LAB-DEC-152`); `LAB-COORD-016`; `LAB-OPEN-044` |
| Ketergantungan kode | Dibangun **di atas `MVP-9`** (`BE-LAB-70`..`77`, `FE-LAB-38`..`40`) — belum dibangun |
| Skema | **Nol tabel, nol kolom, nol migration.** Ke-14 kolom `BE-LAB-70` sudah melayani setiap disiplin per pemeriksaan |

### 21.1 Invariant dan urutan pemeriksaan

| Invariant | Ditegakkan di | Bila dilanggar |
|---|---|---|
| `INV-52` — hasil `Sementara` tidak disahkan | `LabResultValidationService`, pada validasi **dan** rilis | `422` `VAL-144` |
| `INV-53` — hasil berstruktur disahkan satu kesatuan | **Sudah terpenuhi tanpa kode baru:** tindakan bekerja per pemeriksaan, dan `VAL-120` sudah menolak simpan hasil Mikrobiologi — termasuk isolat dan antibiogram — selama `FinalizedAt` terisi | `409` `VAL-120` |
| `INV-45` per disiplin | Kode dipilih menurut **disiplin order** pemeriksaan: Mikrobiologi memakai kode Mikrobiologi | `403` `VAL-128` |

**Urutan pemeriksaan bagian 20.4 bertambah satu langkah**, tetap *keadaan hasil sebelum
kewenangan*: (1) disiplin didukung — `VAL-126` versi baru; (2) tidak batal atau gugur — `VAL-127`;
(3) **kualifikasi bukan `Sementara` — `VAL-144`**; (4) keadaan hasil — `VAL-124`, `VAL-125`,
`VAL-133`, `VAL-134`; (5) lapis orang — `VAL-128`; (6) empat mata; (7) tulis.

**Kualifikasi kosong diterima** — usulan `ARCH-GAP-LAB-10`, 21.10 butir 2.

**Batas transaksi dan konkurensi:** bagian 20.1, tanpa perubahan.

### 21.2 Tabel kepemilikan data — yang berbeda dari 20.2

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Hasil Mikrobiologi berstruktur — status temuan, kualifikasi, isolat, antibiogram | Laboratorium (`LabExamination`, `LabMicrobiologyIsolate`, `LabIsolateSusceptibility`) | Ya | Tidak — **sudah ada** sejak `S4b`, nol kolom baru |
| Fakta validasi dan rilis | Laboratorium (`LabExamination`) | Ya | Tidak — **kolom `BE-LAB-70` yang sama** |
| Kode kewenangan Mikrobiologi | Human Resource (`MstClinicalPrivilegeCatalog`) | Ya, lewat kodenya | Tidak — dua dari keenam kode `LAB-COORD-016` |
| Daftar alasan pengembalian dan pengecualian | Laboratorium | Ya | Tidak — **daftar yang sama** dengan Patologi Klinik (A6.4) |

Baris lain 20.2 berlaku apa adanya.

### 21.3 Class diagram — yang berubah

```mermaid
classDiagram
    class LabResultValidationService {
        <<Diperbarui>>
        -EnsureDisciplineSupported()
        -EnsureNotPreliminary()
    }
    class LabClinicalPrivilegeCodes {
        <<Diperbarui>>
        +ValidationMicrobiology
        +ReleaseMicrobiology
        +For(discipline, kind)
    }
    class LabClinicalPrivilegeResolver {
        <<Sudah ada - BE-LAB-72>>
    }
    class LabMicrobiologyResultService {
        <<Diperbarui>>
        +GetResultAsync()
    }
    class LabWorklistService {
        <<Diperbarui>>
        +GetValidationQueueAsync()
    }
    class LabMonitoringService {
        <<Diperbarui>>
    }
    class LabExamination {
        <<Sudah ada>>
        +LabResultQualifier ResultQualifier
        +DateTime ValidatedAt
        +DateTime ReleasedAt
    }
    LabResultValidationService --> LabClinicalPrivilegeResolver : memeriksa lapis orang
    LabClinicalPrivilegeResolver ..> LabClinicalPrivilegeCodes : memilih kode per disiplin
    LabResultValidationService --> LabExamination : menolak Sementara
    LabMicrobiologyResultService --> LabExamination : membaca pengesah
    LabWorklistService --> LabExamination : antrean dua disiplin
```

### 21.4 Penjelasan setiap class yang berubah

**`LabResultValidationService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` — dibuat `BE-LAB-73` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabResultValidationService.cs` |
| Perubahan | (1) Penjaga disiplin **menerima** Patologi Klinik **dan** Mikrobiologi; Patologi Anatomi tetap ditolak dengan pesan `VAL-126` versi baru. (2) Pada Mikrobiologi, `ResultQualifier = Preliminary` → `422` `VAL-144` pada validasi **dan** rilis; `null` diterima. (3) Kode kewenangan dipilih lewat `LabClinicalPrivilegeCodes.For(disiplin order, jenis tindakan)` |
| Membuka transaksi database | Tidak berubah — satu `SaveChangesAsync` per tindakan |
| Catatan desain | **Pemvalidasi tidak dapat mengubah kualifikasi.** Hasil `Sementara` yang ternyata sudah definitif harus dibuka kembali analis (Reopen), diubah kualifikasinya, lalu Final ulang — kualifikasi adalah isi hasil, dan isi hasil ditulis analis (`LAB-DEC-146`) |

**`LabClinicalPrivilegeCodes`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` — dibuat `BE-LAB-72` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Constants/LabClinicalPrivilegeCodes.cs` |
| Perubahan | Dua konstanta: validasi dan rilis Mikrobiologi, **usulan** `LAB-VAL-MB` dan `LAB-REL-MB`, final lewat `LAB-COORD-016`. Satu fungsi `For(disiplin, jenis)` yang **tidak mengembalikan kode apa pun** bagi Patologi Anatomi — sehingga seandainya `VAL-126` terlewat, resolver tetap menolak `NotAppointed` (fail-closed berlapis) |

**`LabClinicalPrivilegeResolver`** — `Sudah ada` (`BE-LAB-72`), **nol perubahan**. Ia menerima
disiplin sejak semula.

**`LabMicrobiologyResultService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs` |
| Perubahan | Respons `GET /{id}/result/microbiology`: `AuthorizingOfficerName` dan `ValidatedByName` — yang hari ini **sengaja** `null` (`:372-381`) — **diisi** dari nama perilis dan pemvalidasi; `IsReleased` dibaca dari `ReleasedAt`. Ruas bertambah sama dengan `r34` 29.3: `resultStatus`, waktu dan jabatan kedua pengesah, kedua penanda pengecualian, dan `resultEnteredByUserId`. Nama pelaku dibaca dalam **satu** kueri bersama nama analis yang sudah dibaca hari ini (`ReadAnalystNameAsync`) |
| Catatan desain | Komentar `:372-381` yang menyatakan *"SENGAJA dibiarkan kosong… S4d tertahan DEC-LAB-011"* diperbarui. **Tidak** mengisi ruas dari pencetak atau penulis hasil — larangan `LAB-DEC-120` tetap |

**`LabExaminationService`** — `Diperbarui` (`BE-LAB-74`): `BuildCompletionResponse` membaca
`IsReleased` dari `ReleasedAt` **juga** bagi Mikrobiologi. Catatan 20.4 *"Mikrobiologi tetap
`false` sampai `S4d`"* berakhir di sini.

**`LabWorklistController`** dan **`LabWorklistService`** — `Diperbarui` (`BE-LAB-77`):

| Aspek | Penjelasan |
|---|---|
| Perubahan | `GET /lab-worklists/validation-queue` **menghormati** `discipline`: `ClinicalPathology`, `Microbiology`, atau kosong — **keduanya**. `AnatomicalPathology` atau nilai tak dikenal → `422` `VAL-145`. Hasil Mikrobiologi `Sementara` **tidak masuk** antrean tahap mana pun. Item bertambah `discipline` dan `resultQualifier` |
| Kenapa `Sementara` dikeluarkan, bukan ditampilkan bertanda | Antrean berarti *"menunggu tindakan Anda"*. Hasil `Sementara` tidak dapat ditindak siapa pun sampai `DEC-LAB-020`; menampilkannya membuat antrean dokter berisi baris yang pasti ditolak. Hasil itu tetap terlihat di Daftar Kerja analis, sebab belum dirilis |

**`LabMonitoringService`** — `Diperbarui` (`BE-LAB-76`): `resultProgress` kini juga pada
`GET /lab-monitoring/microbiology`. **`LabOrderService`** — detail order Mikrobiologi ikut
membawa `resultProgress`.

**DTO** — `Areas/HealthServices/LaboratoryManagement/DTOs/`:

| Class | Berkas | Perubahan |
|---|---|---|
| `LabMicrobiologyResultResponse` | `LabMicrobiologyResultDtos.cs` — `Diperbarui` | Ruas pengesah terisi; ruas `r34` 29.3 bertambah |
| `LabValidationQueueItemResponse` | `LabWorklistDtos.cs` — `Diperbarui` | Tambah `discipline` (string), `resultQualifier` (string?) |
| `LabValidationQueueQuery` | Sama | `discipline` kini **dibaca**, bukan diabaikan |

### 21.5 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Constants/
│   └── LabClinicalPrivilegeCodes.cs          # Diperbarui — dua kode Mikrobiologi, For()
├── DTOs/
│   ├── LabMicrobiologyResultDtos.cs          # Diperbarui — ruas pengesah
│   └── LabWorklistDtos.cs                    # Diperbarui — discipline, resultQualifier
└── Services/
    ├── LabResultValidationService.cs         # Diperbarui — disiplin, penjaga Sementara
    ├── LabMicrobiologyResultService.cs       # Diperbarui — ruas pengesah terisi
    ├── LabExaminationService.cs              # Diperbarui — IsReleased Mikrobiologi
    ├── LabWorklistService.cs                 # Diperbarui — antrean dua disiplin
    ├── LabMonitoringService.cs               # Diperbarui — resultProgress Mikrobiologi
    └── LabOrderService.cs                    # Diperbarui — resultProgress Mikrobiologi
Migrations/                                   # Nol migration
```

### 21.6 Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `LabExamination` | `Sudah ada` — sesudah `BE-LAB-70` | **Nol.** Ke-14 kolom validasi dan rilis kini dipakai juga oleh baris Mikrobiologi; `ResultQualifier` (`S4b`) dibaca penjaga `VAL-144` | Nol |
| `LabMicrobiologyIsolate`, `LabIsolateSusceptibility` | `Sudah ada` | Nol — disahkan **lewat** pemeriksaannya | Nol |

### 21.7 Rencana migration dan urutan rilis

**Nol migration.** Urutan rilis mengikuti 20.7, dengan tambahan:

| Langkah | Siapa | Syarat |
|---:|---|---|
| 4a | Pemilik Human Resource menambah **dua kode Mikrobiologi** — sama persis dengan `LabClinicalPrivilegeCodes` | `LAB-COORD-016` |
| 5a | Penunjukan validasi Mikrobiologi dicatat: dr. Nabila Rahmawati, Sp.MK, **dan sekurang-kurangnya satu pemegang lain**; pemegang rilis Mikrobiologi | `LAB-DEC-152`; `LAB-OPEN-044` untuk calon perilis |
| 6a | Admin memberi `Validate` kepada jabatan dokter berkewenangan Mikrobiologi, bila berbeda dari jabatan Patologi Klinik | `UNK-P14-03` diperluas |

**Deploy tetap tidak membuka pemakaian:** tanpa langkah 4a dan 5a, resolver menolak setiap
validasi Mikrobiologi `NotAppointed`. **Satu perilaku berubah seketika sesudah deploy** dan itu
disengaja: `VAL-126` berhenti menolak Mikrobiologi dengan pesan *"belum tersedia"*, dan penolakan
itu berganti menjadi `403` bersebab dari lapis orang.

**Langkah mundur:** kode. Nol skema yang perlu dimundurkan.

### 21.8 Rencana data master awal

**Nol data induk Laboratorium baru.** Kedua daftar alasan bagian 20.8 **dipakai bersama**; tidak
perlu baris khusus Mikrobiologi. Yang perlu diisi hanya di luar Laboratorium: dua kode katalog
dan penunjukan Mikrobiologi (21.7).

### 21.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Validasi atau rilis per isolat | `INV-53`, A6.4 |
| Daftar alasan per disiplin | A6.4 — satu kejadian, satu nama |
| Resource hak akses per disiplin — misalnya `LabMicrobiologyResult : Validate` | Pembagian per disiplin sudah ditegakkan **lapis orang** lewat kode kewenangan (`LAB-DEC-143`, `LAB-DEC-152`). Memecah resource menggandakan konfigurasi admin tanpa menambah penjaga apa pun: pemegang `Validate` tanpa kode Mikrobiologi tetap ditolak |
| Pemvalidasi mengubah kualifikasi `Sementara` menjadi `Definitif` saat memvalidasi | Kualifikasi adalah isi hasil milik analis; jalurnya Reopen (21.4) |
| Rilis kedua atau versi hasil Mikrobiologi | `S4d-2` / `DEC-LAB-020` dan `S6` |
| Konsultasi sebagai syarat validasi | `LAB-DEC-106` |
| Komponen cetak Mikrobiologi | Frontend belum punya cetakan Mikrobiologi; milik `S17` |

### 21.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Kelima butir disetujui 2026-09-25** oleh Yoga Aji Pratama, bersama keempat kontrak
> `EPIC-LAB-16`, lewat instruksi *"Setujui keempat kontrak beserta lima butir di atas, termasuk
> perubahan bunyi VAL-126, lalu jalankan /plan-module-delivery untuk MVP-10a sampai MVP-10c.
> Gelombang ini baru bisa dikerjakan setelah MVP-9b selesai."* Yang disetujui adalah **kolom
> "Usulan rancangan"** di bawah: butir 5 **kata per kata**. Dua butir tetap bergantung pihak lain
> walau sudah disetujui pemilik modul: **butir 1** — nilai kode final lewat `LAB-COORD-016`
> bersama pemilik Human Resource; **butir 2** — konfirmasi klinisnya tetap dititipkan pada
> `DEC-LAB-020` kepada `DR-LAB-002`. Bila jawaban klinis membaliknya, yang berubah satu aturan
> `VAL-144` (`bukan Sementara` → `Definitif`), bukan bentuk data (`ARCH-GAP-LAB-10`).

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Kode kewenangan Mikrobiologi** | `LAB-VAL-MB` dan `LAB-REL-MB` | Final lewat `LAB-COORD-016`; hanya konstanta yang berubah |
| 2 | **Hasil tanpa kualifikasi** (`ARCH-GAP-LAB-10`) | Diperlakukan **bukan** `Sementara` — dapat divalidasi dan dirilis | Hanya `Definitif` yang dapat disahkan; analis wajib mengisi kualifikasi sebelum Final pada setiap hasil yang akan dirilis |
| 3 | **Antrean tanpa `discipline`** | Menampilkan **kedua** disiplin | Wajib memilih disiplin |
| 4 | **Hasil `Sementara` di antrean** | **Dikeluarkan** dari antrean (21.4) | Ditampilkan bertanda *"sementara — belum dapat divalidasi"* |
| 5 | **Bunyi baru `VAL-126`** — mengubah aturan yang sudah approved | *"Validasi dan rilis hasil Patologi Anatomi belum tersedia."* | Bunyi lain |

### 21.11 Keamanan, privasi, dan pencatatan

Bagian 20.11 berlaku. **Tambahan:** nama organisme dan hasil antibiogram adalah data klinis —
**tidak** masuk payload log validasi maupun rilis, sama dengan nilai hasil Patologi Klinik.

### 21.12 Traceability bagian 21

| Yang dirancang | Keputusan | Arsitektur domain | Kontrak | AC |
|---|---|---|---|---|
| Validasi dan rilis Mikrobiologi | `LAB-DEC-097`, `LAB-DEC-152`, `LAB-DEC-153` | A6 | `r35` 30.2; VAL `r13` `VAL-126` | `AC-241` |
| Hasil `Sementara` tidak disahkan | `LAB-DEC-114`; `DEC-LAB-020` terbuka | `INV-52` | VAL `r13` `VAL-144`; STATE `r6` | Baris `VAL-144` matriks uji |
| Hasil berstruktur satu kesatuan | `LAB-DEC-085` | `INV-53` | VAL `VAL-120` | Baris `INV-53` matriks uji |
| Kode per disiplin | `LAB-DEC-143`, `LAB-DEC-148`, `LAB-DEC-152` | A6.10 | `LAB-INT-v1` `r5` | `AC-231`, `AC-241` |
| Pengesah pada respons Mikrobiologi | `LAB-DEC-120` | A6.10 | `r35` 30.3 | `AC-183` tetap berlaku — ruas **kosong sebelum** rilis; sesudah rilis **terisi** dari pengesah yang sebenarnya |
| Antrean dua disiplin | `LAB-DEC-135` butir 2 | A5.2 | `r35` 30.4; VAL `VAL-145` | `AC-196` |
| Label order Mikrobiologi | `LAB-DEC-135` | A6.7 | `r35` 30.5 | `AC-199` |

## 22. Rancangan 2026-09-25 (ketiga) — Penjaga penyelesaian order (`LAB-DEC-154`)

Bagian ini menurunkan keputusan pemilik modul atas `LAB-CONFLICT-014` (20.12). **Bukan slice baru**:
ia memperbaiki perilaku satu endpoint order yang sudah berjalan, supaya status *Selesai* order tidak
lagi berbeda arti dari label hasil *Selesai*.

### 22.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — approval tetap tindakan pemilik modul. **Ketiga kontraknya disetujui 2026-09-25**, beserta keempat butir 22.7 |
| Masukan | `00-interview-decisions.md` **revision 77** — `LAB-DEC-154`, `LAB-DEC-155`, `LAB-DEC-156`; bukti `LAB-EVD-011`; bagian 20 (kolom `BE-LAB-70`, turunan `resultStatus` `BE-LAB-76`) dan bagian 21 |
| SHA | Backend **`cfafad8d`** (branch `yoga`), frontend `0bcd15724` — sama dengan perencanaan `MVP-10` |
| Keputusan | `LAB-DEC-154` beserta Q3 *dirilis* dan Q4 *tertahan*; `LAB-DEC-135`/`AC-199` untuk arti *Selesai*; `LAB-DEC-156` untuk label rincian |
| Arsitektur domain | **Nol konsep baru.** Aturannya invariant order yang baru — **diusulkan** dicatat sebagai `INV-54` pada revisi `LAB-DA-001` berikutnya. Tidak menahan desain: keputusannya eksplisit dan tertulis |
| Skema | **Nol tabel, nol kolom, nol migration.** Penjaga hanya membaca `ReleasedAt` (`BE-LAB-70`) dan status pemeriksaan yang sudah ada |
| Permission | **Nol.** Tetap `LabOrder : Process` |
| Keadaan kode hari ini | `CompleteAsync` memanggil `MoveOrderStatusAsync` generik (`LabOrderService.cs:1051-1059`) — `InProcess` → `Completed` tanpa memeriksa hasil. Order yang bukan `InProcess` dilempar `InvalidOperationException` sehingga dijawab **`400`**, padahal `LAB-STATE-v1` bagian 1 sudah menjanjikan **`409`**. **Nol layar frontend memanggil endpoint ini** (diperiksa pada `0bcd15724`) |

### 22.1 Aturan dan urutan pemeriksaan

`PUT /lab-orders/{id}/complete` memeriksa berurutan:

| Langkah | Pemeriksaan | Bila gagal |
|---:|---|---|
| 1 | Order ada dan tidak terhapus | `404` |
| 2 | `OrderStatus = InProcess` | **`409`** — perbaikan selisih dengan `LAB-STATE-v1` bagian 1 (22.7 butir 4) |
| 3 | Baca seluruh pemeriksaan order yang tidak terhapus; **kecualikan** `Voided` dan `Cancelled` (`AC-199`) | — |
| 4 | Bila **tidak ada** pemeriksaan tersisa → **diterima** (22.7 butir 3) | — |
| 5 | Setiap pemeriksaan tersisa wajib `ReleasedAt` terisi. Kumpulkan **seluruh** yang belum — bukan berhenti pada yang pertama | **`409` `VAL-146`** beserta rincian (22.2) |
| 6 | Tulis seperti hari ini: `Completed`, `CompletedAt`, `Version` naik, satu baris riwayat `Order.Complete` | Bentrok `Version` → `409` |

**Kenapa cukup memeriksa `ReleasedAt`.** Rilis mensyaratkan validasi (`VAL-133`), dan validasi
mencatat pemvalidasi, snapshot jabatan, dan waktunya (`BE-LAB-73`). Syarat tangkapan `LAB-EVD-011`
butir 2 — *nama, peran, tanggal dan waktu validasi* — karena itu **pasti** ada pada setiap
pemeriksaan yang lolos langkah 5. Memeriksanya ulang di sini menggandakan aturan yang sudah
dijaga di tempat lain.

**Pemeriksaan tanpa jalur validasi menahan order** (Q4) tanpa kode khusus: Patologi Anatomi,
Mikrobiologi sebelum `MVP-10`, dan hasil `Sementara` memang **tidak pernah** memperoleh `ReleasedAt`.

### 22.2 Rincian penolakan

Respons mengikuti `ApiResponse` proyek: `message` di tingkat atas, rincian di `errors` — pola yang
sama dengan `DrugReturnController.cs:153` Farmasi (`Fail(409, pesan, new { ex.Code })`).

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis.",
  "data": null,
  "errors": {
    "code": "LAB_ORDER_COMPLETION_BLOCKED",
    "details": [
      {
        "examinationId": "3f6c…",
        "procedureName": "Hemoglobin",
        "resultStatus": "Validated",
        "status": "Tervalidasi"
      },
      {
        "examinationId": "9a21…",
        "procedureName": "Kalium",
        "resultStatus": "Final",
        "status": "Menunggu Validasi"
      }
    ]
  }
}
```

| Ruas rincian | Isi |
|---|---|
| `examinationId` | Id pemeriksaan — sesuai tangkapan |
| `procedureName` | Nama pemeriksaan dari snapshot katalog — **tambahan**, supaya alasan terbaca tanpa mencocokkan id |
| `resultStatus` | Keadaan turunan: `NotEntered`, `Draft`, `Final`, `Validated` — tidak pernah `Released` |
| `status` | Label `LAB-DEC-156`: *Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi* — sesuai tangkapan |

**Patologi Anatomi** tidak berhasil per pemeriksaan (`LAB-DEC-085`); keadaannya diturunkan dari
laporan PA order itu: belum ada → *Menunggu Hasil*, Draft → *Draft*, Final → *Menunggu Validasi*.
**Hasil `Sementara`** tetap *Menunggu Validasi* — kualifikasi bukan keadaan (`LAB-DEC-114`).

### 22.3 Class yang berubah

| Class | Status | Berkas | Perubahan |
|---|---|---|---|
| `LabOrderService.CompleteAsync` | Diperbarui | `Services/LabOrderService.cs` | Menjalankan langkah 2-5 **sebelum** memindahkan status; order bukan `InProcess` dilempar `LabOrderConflictException` (→ `409`). `MoveOrderStatusAsync` **tidak diubah** — ia juga dipakai tindakan lain yang tetap menjawab seperti hari ini |
| `LabOrderCompletionBlockedException` | **Baru** | Sama, di samping `LabOrderConflictException` (`:1477`) | Membawa `Code = "LAB_ORDER_COMPLETION_BLOCKED"` dan daftar rincian |
| `LabOrderCompletionBlockedItem` | **Baru** | `DTOs/LabOrderDtos.cs` | Empat ruas 22.2 |
| `LabOrderController.ExecuteAsync` | Diperbarui | `Controllers/LabOrderController.cs` | Satu `catch` baru → `Conflict(ApiResponse<object>.Fail(409, ex.Message, new { code, details }))`, diletakkan **sebelum** `catch (InvalidOperationException)` |

Turunan `resultStatus` dipakai ulang dari `BE-LAB-76` — **bukan** rumus kedua.

### 22.4 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/
│   └── LabOrderController.cs     # Diperbarui — catch penolakan penyelesaian
├── DTOs/
│   └── LabOrderDtos.cs           # Diperbarui — LabOrderCompletionBlockedItem
└── Services/
    └── LabOrderService.cs        # Diperbarui — penjaga CompleteAsync, exception baru
Migrations/                       # Nol migration
```

### 22.5 Status model, migration, dan urutan rilis

**Nol model, nol migration.** Penjaga **wajib terpasang sebelum langkah 4 `MVP-9d`** — itu syarat
yang dulu melekat pada `LAB-CONFLICT-014`. Ia dibangun **sesudah `BE-LAB-76`**, sebab butuh `ReleasedAt`
dan turunan `resultStatus`. Penempatan gelombangnya diputuskan saat perencanaan, sesudah kontrak
disetujui. Langkah mundur: kode.

**Satu perilaku berubah seketika sesudah deploy, dan itu disengaja:** order Mikrobiologi dan Patologi
Anatomi **tidak dapat lagi** diselesaikan lewat endpoint ini sampai jalur validasinya berdiri. Hari ini
nol layar memanggilnya, sehingga nol pengguna terhenti.

### 22.6 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Order otomatis `Completed` saat pemeriksaan terakhir dirilis | `LAB-DEC-154` mempertahankan endpoint sebagai tindakan manual |
| Memeriksa ulang nama, peran, dan waktu validator | Sudah pasti ada sesudah rilis (22.1) |
| Tombol *Selesai* order di frontend | Tidak diminta; nol layar memanggil endpoint ini hari ini |
| Mengunci order dari penambahan pemeriksaan selama `CompleteAsync` berjalan | Jalur tambah pemeriksaan (`LabExaminationService.cs:95-105`) tidak menaikkan `Version` order, sehingga pemeriksaan yang ditambahkan **pada detik yang sama** dengan penyelesaian lolos dari penjaga. Jendelanya sangat sempit dan menambah pemeriksaan pada order yang sedang diselesaikan jarang terjadi; **dicatat sebagai risiko yang disadari**, bukan ditutup diam-diam |
| Mengubah `MoveOrderStatusAsync` bagi tindakan lain | Di luar keputusan ini |

### 22.7 Keputusan yang diminta pada persetujuan kontrak

> **✅ Keempat butir disetujui 2026-09-25** oleh Yoga Aji Pratama, bersama `LAB-API-v1` `r36`,
> `LAB-VAL-v1` `r14`, dan `LAB-STATE-v1` `r7`, lewat instruksi *"Setujui r36, r14, r7 beserta empat
> butir 22.7, lalu rencanakan BE-LAB-81"*. Yang disetujui adalah **kolom "Usulan rancangan"** di
> bawah; butir 1 **kata per kata**.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Bunyi pesan `409`** — tangkapan menulis *"…yang belum tervalidasi"* | *"Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis."* — sebab syaratnya kini **dirilis** (Q3); pemeriksaan yang Tervalidasi tetapi belum dirilis juga menahan | Bunyi tangkapan dipakai apa adanya, dan pesannya keliru bagi pemeriksaan yang sudah tervalidasi |
| 2 | **Bentuk respons** — tangkapan meletakkan `code` dan `details` di tingkat atas | `message` di tingkat atas; `code` dan `details` di dalam `errors`, mengikuti `ApiResponse` dan preseden Farmasi. Rincian bertambah `procedureName` dan `resultStatus` | Amplop khusus bagi satu endpoint — menyimpang dari seluruh API proyek |
| 3 | **Order tanpa pemeriksaan tidak batal** | **Diterima.** Bila ditolak, order itu terkunci selamanya di `InProcess`: pembatalan order hanya sah pada `Requested`/`Confirmed` (`LAB-DEC-063`) | Ditolak `409`, dan order seperti itu butuh jalur keluar lain |
| 4 | **Order bukan `InProcess`** | **`409`**, menyelaraskan kode dengan `LAB-STATE-v1` bagian 1 yang sudah approved | Tetap `400` seperti hari ini, dan selisih kode–kontrak dibiarkan |

### 22.8 Keamanan, privasi, dan pencatatan

Rincian memuat id dan **nama** pemeriksaan serta keadaannya — **nol nilai hasil**. Payload log
penolakan tidak memuat nama pasien maupun nilai hasil. Penolakan `409` tidak dicatat sebagai
perubahan data; penyelesaian yang berhasil dicatat seperti hari ini.

### 22.9 Traceability bagian 22

| Yang dirancang | Keputusan | Kontrak (usulan) | AC |
|---|---|---|---|
| Penjaga penyelesaian order | `LAB-DEC-154` | `LAB-API-v1` `r36` bagian 31; `LAB-VAL-v1` `r14` `VAL-146`; `LAB-STATE-v1` `r7` bagian 9 | `AC-243`, `AC-244` |
| Pemeriksaan tanpa jalur validasi menahan order | `LAB-DEC-154` butir 5 | Sama | `AC-245` |
| Label pada rincian | `LAB-DEC-156` | `r36` 31.2 | `AC-247` bagian backend |
| `409` bagi order bukan `InProcess` | `LAB-STATE-v1` bagian 1 | `r36` 31.2 | Baris matriks uji |

## 23. Rancangan 2026-09-25 (keempat) — `S16a` tiga laporan operasional

Bagian ini menurunkan `LAB-DA-001` revision 10 bagian **A7**. Arsitektur domain sudah menetapkan
bahwa ketiga laporan adalah **pandangan baca** — nol tabel, nol aggregate. Yang dirancang di sini
adalah permukaannya: satu controller, satu service, dua pemindahan logika supaya aturan yang sama
tidak ditulis dua kali, dan **satu index**.

### 23.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — approval tetap tindakan pemilik modul. **Ketiga kontraknya disetujui 2026-09-28**, beserta kedelapan butir 23.10 |
| Masukan | `00-interview-decisions.md` **revision 81** (`LAB-DEC-155`, `LAB-DEC-159`, `LAB-DEC-160`); `LAB-RCG-001-r11` bagian 0F; `LAB-DA-001` **revision 10 bagian A7**; capability map revision 6 |
| SHA | Backend **`84383f64`** (branch `yoga`), frontend **`2083ff36a`** (branch `YogaV2`) — sama dengan arsitektur domain; impact scan A7.1 berlaku |
| Gerbang | Requirement `READY_FOR_DOMAIN_DESIGN`; arsitektur `DOMAIN_ARCHITECTURE_READY` |
| Yang dirancang | Tiga laporan — jumlah pemeriksaan, penolakan wadah, waktu penyelesaian — beserta unduhannya, penyaring periode dan disiplin, dan satu hak akses tersendiri |
| Yang **tidak** dirancang | `S16b` (delapan laporan lain, `DEC-LAB-025`); grafik dan tata letak (`DEV_DISCRETION`, 03-frontend) |
| Skema | **Nol tabel, nol kolom.** **Satu index** pada `LabSpecimen.DecidedAt` (23.6) |
| Ketergantungan kode | **`BE-LAB-70`** (`ReleasedAt` beserta index-nya), **`BE-LAB-73`** (penjaga disiplin `VAL-126`), dan **`BE-LAB-77`** (`BelumSelesai()` mengeluarkan pemeriksaan dirilis dari daftar pantau — tanpa itu cito yang dirilis tepat waktu tetap tampil terlambat selama ordernya terbuka, dan laporan berbeda pendapat dengan daftar pantau; ditambahkan 2026-09-28). Angka Mikrobiologi bermakna sesudah `BE-LAB-78` |

### 23.1 Bounded context, invariant, dan batas transaksi

| Butir | Isi |
|---|---|
| Bounded context | `BC-LAB` saja. `BC-PLAT` menyediakan pemeriksaan hak akses |
| Aggregate | **Nol.** Laporan tidak menulis |
| Invariant | `INV-55` hitung pada tanggal operasional rilis; `INV-56` penolakan per keputusan kelayakan; `INV-57` TAT dari `ChargeEligibleAt` — **titik mulai dan batas waktu cito yang sama dengan daftar pantau** |
| Transaksi | **Nol transaksi tulis.** Setiap laporan satu atau dua kueri baca `AsNoTracking` |
| Konkurensi | Tidak relevan — nol tulis. Angka dapat bergeser bila hasil dirilis selama laporan dibuka; itu kebenaran, bukan cacat |

**Tanggal operasional.** Periode `startDate`..`endDate` dikirim sebagai tanggal polos dan diubah
lewat `LabQueryDateRange` yang sudah ada: tanggal polos dibaca sebagai **jam dinding WIB**
(`AppDateTimeHelper.ToUtc`), dan akhir rentang dinaikkan ke penghabisan hari (`LAB-DEC-071`).

**Contoh:** periode 1-30 September → dibandingkan dengan `31 Agustus 17.00 UTC` sampai
`30 September 16.59.59 UTC`. Kalium yang dirilis **1 Oktober 06.30 WIB** (30 September 23.30 UTC)
**tidak** masuk September.

### 23.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Waktu rilis, pengesah | Laboratorium (`LabExamination`, `BE-LAB-70`) | Ya | Tidak |
| Waktu layak (`ChargeEligibleAt`), kesegeraan, status, snapshot nama pemeriksaan | Laboratorium (`LabExamination`) | Ya | Tidak |
| Keputusan kelayakan wadah dan alasannya | Laboratorium (`LabSpecimen`, `MstLabRejectionReason`) | Ya | Tidak |
| Disiplin | Laboratorium (`LabOrder.Discipline`) | Ya | Tidak |
| Batas waktu cito per pemeriksaan | Laboratorium (`LabValueBound`) | Ya | Tidak — **dibaca lewat fungsi yang sama** dengan daftar pantau |
| **Ringkasan per periode** | — | — | **Tidak disimpan di mana pun** — dihitung saat diminta (A7.5) |
| Tagihan, penjamin, diagnosis | Billing, Registrasi, modul klinis | **Tidak** | Tidak — milik `S16b` |

### 23.3 Class diagram

```mermaid
classDiagram
    class LabOperationalReportController {
        <<Baru>>
        +GetFilterMetadata()
        +GetExaminationCount()
        +GetSpecimenRejection()
        +GetTurnaroundTime()
        +ExportExaminationCount()
        +ExportSpecimenRejection()
        +ExportTurnaroundTime()
    }
    class LabOperationalReportService {
        <<Baru>>
        +GetExaminationCountAsync()
        +GetSpecimenRejectionAsync()
        +GetTurnaroundTimeAsync()
    }
    class LabReportCsvWriter {
        <<Baru>>
        +Write()
    }
    class LabCitoTurnaroundPolicy {
        <<Baru - dipindah dari LabWorklistService>>
        +GetLimitsAsync()
    }
    class LabReleasableDisciplines {
        <<Baru - dipindah dari LabResultValidationService>>
        +Contains()
    }
    class LabWorklistService {
        <<Diperbarui>>
    }
    class LabResultValidationService {
        <<Diperbarui>>
    }
    class LabQueryDateRange {
        <<Sudah ada>>
    }
    LabOperationalReportController --> LabOperationalReportService
    LabOperationalReportController --> LabReportCsvWriter
    LabOperationalReportService --> LabCitoTurnaroundPolicy : batas cito
    LabOperationalReportService --> LabReleasableDisciplines : dapat dihitung
    LabOperationalReportService --> LabQueryDateRange : periode WIB
    LabWorklistService --> LabCitoTurnaroundPolicy : batas cito
    LabResultValidationService --> LabReleasableDisciplines : VAL-126
```

### 23.4 Penjelasan setiap class

**`LabOperationalReportController`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOperationalReportController.cs` |
| Route dan tag | `api/v1/health-services/laboratory-management/lab-operational-reports`; `[Tags("Health Services / Laboratory Management / Lab Operational Report")]` |
| Atribut akses | `[AccessController]` di kelas; `Read` pada empat `GET` baca, `Export` pada tiga `GET` unduh — string persis pada `LAB-PERM-v1` revision 12 |
| Service yang dipakai | `LabOperationalReportService`, `LabReportCsvWriter` |
| Validasi | Periode wajib (`VAL-147`), awal tidak sesudah akhir (`VAL-148`, pesan **sama** dengan endpoint Lab lain), panjang periode (`VAL-149`). Disiplin tak dikenal ditolak model binding — perilaku yang sama dengan catatan `VAL-76` |
| Pencatatan | Hanya tiga unduhan: `LabOperationalReport.Export` — jenis laporan, periode, disiplin, jumlah baris, pelaku. **Nol** data pasien |

**`LabOperationalReportService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabOperationalReportService.cs` |
| Fungsi | `GetExaminationCountAsync` — pemeriksaan dengan `ReleasedAt` dalam periode, dikelompokkan per disiplin order lalu per `ProcedureId` dengan `ProcedureNameSnapshot`. `GetSpecimenRejectionAsync` — wadah dengan `DecidedAt` dalam periode; tidak layak = `RejectionReasonCode` terisi; rincian per disiplin dan per alasan. `GetTurnaroundTimeAsync` — pemeriksaan dengan `ReleasedAt` dalam periode dan `ChargeEligibleAt` terisi; selang dalam menit; per disiplin × kesegeraan; *terlambat* = selang melebihi batas cito dari `LabCitoTurnaroundPolicy` |
| Disiplin yang belum dapat dihitung | Disiplin **di luar** `LabReleasableDisciplines` ditulis `isCountable = false` beserta alasan — **bukan** angka 0 (`ARCH-GAP-LAB-11`). Berlaku bagi jumlah dan TAT; **tidak** bagi penolakan, sebab keputusan kelayakan ada pada ketiga disiplin |
| Order tanpa disiplin | Data lama berdisiplin kosong dikelompokkan **"Belum tergolong"**, tidak dibuang diam-diam |
| Dipanggil siapa | Controller saja |
| Membuka transaksi | **Tidak** |
| Catatan kinerja | Pengelompokan dijalankan di basis data. Bila selisih waktu tidak dapat diterjemahkan Npgsql, service memproyeksikan pasangan `ChargeEligibleAt`/`ReleasedAt` lalu menghitung di memori — aman karena periode dibatasi `VAL-149` |

**`LabReportCsvWriter`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabReportCsvWriter.cs` |
| Fungsi | Menulis respons laporan menjadi CSV **tanpa pustaka baru**: UTF-8 dengan BOM, pemisah **titik koma**, desimal **koma**, judul kolom Bahasa Indonesia, baris pertama periode laporan — supaya berkas terbuka benar di Excel berbahasa Indonesia (23.10 butir 1) |
| Membuka transaksi | Tidak |

**`LabCitoTurnaroundPolicy`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` — **dipindah** dari `LabWorklistService.BatasWaktuCitoAsync` (privat, `LabWorklistService.cs:240`) |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabCitoTurnaroundPolicy.cs` |
| Fungsi | `GetLimitsAsync(procedureIds)` → batas waktu cito per jenis pemeriksaan dari `LabValueBound` yang aktif; kosong bila belum diatur (`VAL-39`) |
| Kenapa dipindah | `INV-57`: laporan dan daftar pantau **wajib** memakai batas yang sama. Dua salinan fungsi akan bercabang tanpa satu galat pun |
| Dipanggil siapa | `LabWorklistService` (daftar pantau cito) dan `LabOperationalReportService` |

**`LabReleasableDisciplines`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` — himpunan disiplin yang diterima penjaga `VAL-126`, **dipindah** dari `LabResultValidationService` (`BE-LAB-73`, diperluas `BE-LAB-78`) |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Constants/LabReleasableDisciplines.cs` |
| Isi | Sesudah `BE-LAB-73`: Patologi Klinik. Sesudah `BE-LAB-78`: Patologi Klinik dan Mikrobiologi. Patologi Anatomi masuk bersama `S4e` |
| Kenapa dipindah | *"Disiplin ini dapat dirilis"* harus satu jawaban: penjaga validasi dan laporan tidak boleh berbeda pendapat |

**`LabWorklistService`** — `Diperbarui`: `BatasWaktuCitoAsync` diganti panggilan `LabCitoTurnaroundPolicy`; **nol perubahan perilaku**.
**`LabResultValidationService`** — `Diperbarui`: penjaga disiplin membaca `LabReleasableDisciplines`; **nol perubahan perilaku**.
**`LabFilterMetadataFactory`** — `Diperbarui`: `LabOperationalReport()` — penyaring periode (tanggal, wajib) dan disiplin (pilihan, tiga nilai).

**DTO** — `Areas/HealthServices/LaboratoryManagement/DTOs/LabOperationalReportDtos.cs` (`Baru`):

| Class | Jenis | Ruas |
|---|---|---|
| `LabOperationalReportQuery` | PagedQuery tanpa halaman | `startDate` (tanggal, wajib), `endDate` (tanggal, wajib), `discipline` (`LabDiscipline?`) |
| `LabReportPeriodResponse` | Response | `startDate`, `endDate` (tanggal operasional), `generatedAt` |
| `LabExaminationCountReportResponse` | Response | `period`, `rows[]`, `totalCountable` |
| `LabExaminationCountRow` | Response | `discipline`, `disciplineName`, `isCountable`, `notCountableReason`, `total`, `procedures[]` (`procedureId`, `procedureName`, `total`) |
| `LabSpecimenRejectionReportResponse` | Response | `period`, `rows[]` (`discipline`, `disciplineName`, `decidedCount`, `rejectedCount`, `rejectionRatePercent`), `reasons[]` (`discipline`, `reasonCode`, `reasonName`, `count`) |
| `LabTurnaroundTimeReportResponse` | Response | `period`, `rows[]` (`discipline`, `disciplineName`, `urgency`, `isCountable`, `notCountableReason`, `releasedCount`, `averageMinutes`, `overdueCount`, `withoutLimitCount`) |

`rejectionRatePercent` dan `averageMinutes` dibulatkan **satu desimal**, **kosong** bila pembaginya nol.
`overdueCount` dan `withoutLimitCount` hanya terisi pada baris **cito**.

### 23.5 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Constants/
│   └── LabReleasableDisciplines.cs          # Baru — dipindah dari LabResultValidationService
├── Controllers/
│   └── LabOperationalReportController.cs    # Baru
├── DTOs/
│   └── LabOperationalReportDtos.cs          # Baru
└── Services/
    ├── LabOperationalReportService.cs       # Baru
    ├── LabReportCsvWriter.cs                # Baru
    ├── LabCitoTurnaroundPolicy.cs           # Baru — dipindah dari LabWorklistService
    ├── LabWorklistService.cs                # Diperbarui — memakai LabCitoTurnaroundPolicy
    ├── LabResultValidationService.cs        # Diperbarui — memakai LabReleasableDisciplines
    └── LabFilterMetadataFactory.cs          # Diperbarui — metadata laporan
Repositories/Configurations/HealthServices/LaboratoryManagement/
└── LabSpecimenConfiguration.cs              # Diperbarui — satu index
Migrations/
└── <timestamp>_AddLabSpecimenDecidedAtIndex.cs   # Baru
Program.cs                                   # Diperbarui — registrasi DI tiga class
```

### 23.6 Status model dan dampak migration

| Model | Status | Yang berubah | Dampak migration |
|---|---|---|---|
| `LabSpecimen` | `Sudah ada` | **Nol kolom.** Satu index baru pada `DecidedAt` — laporan penolakan menyaring kolom itu, dan hari ini ia tidak ber-index (`LabSpecimenConfiguration.cs:38-45`) | `AddLabSpecimenDecidedAtIndex` |
| `LabExamination` | `Sudah ada` — sesudah `BE-LAB-70` | Nol. Index `ReleasedAt` dari `BE-LAB-70`; `ChargeEligibleAt` dan `Urgency` sudah ber-index (`LabExaminationConfiguration.cs:46-47`) | Nol |

### 23.7 Rencana migration dan urutan rilis

| Langkah | Isi | Tanpa henti layanan? | Mundur |
|---:|---|:---:|---|
| 1 | `AddLabSpecimenDecidedAtIndex` — dibangkitkan **sesudah** migration `BE-LAB-70` | Ya — membuat index mengunci tulis `LabSpecimen` sesaat selama pembuatannya; tabelnya kecil | `Down` menghapus index; nol data berubah |
| 2 | Deploy kode | Ya | Kode |
| 3 | Admin memberi `LabOperationalReport : Read` dan `: Export` kepada jabatan kepala instalasi dan manajemen | — | Cabut kebijakan |

**Nol pengisian data lama.** Laporan membaca fakta yang sudah ada; periode sebelum `BE-LAB-70` wajar
kosong untuk jumlah dan TAT, sebab rilis belum pernah tercatat.

### 23.8 Rencana data master awal

**Nol data induk baru.** Yang harus sudah terisi supaya laporan bermakna:

| Data | Isi minimum | Sumber |
|---|---|---|
| Batas waktu cito per jenis pemeriksaan (`LabValueBound`) | Seluruh pemeriksaan cito yang dilayani | Sudah dikelola kepala instalasi; tanpa itu baris cito ditulis *"batas waktu belum diatur"* (`withoutLimitCount`) |
| Alasan penolakan (`MstLabRejectionReason`) | Sudah ada | `S11` |
| Kebijakan izin laporan | Dua aksi bagi jabatan pembaca | Admin, langkah rilis |

### 23.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel ringkasan per hari atau per bulan | `A7.5` — angka tersimpan dapat basi |
| Rumus TAT atau batas cito kedua | `INV-57` |
| Daftar pasien di balik angka | `A7.12` — privasi; laporan agregat |
| Unduhan Excel `.xlsx` | Butuh pustaka baru di backend maupun frontend — keputusan pemilik repository (23.10 butir 1) |
| Pemakaian riwayat batas nilai (`LabValueBoundHistory`) untuk menilai *terlambat* pada batas yang berlaku saat itu | Daftar pantau memakai batas **saat ini**; memakai dua sumber melanggar `INV-57` (23.10 butir 5) |
| Laporan tagihan, penjamin, kelompok penyakit | `S16b` — `DEC-LAB-025` |

### 23.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Kedelapan butir disetujui 2026-09-28** oleh Yoga Aji Pratama selaku pemilik modul, bersama
> `LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, dan `LAB-PERM-v1` revision 12, lewat instruksi *"saya
> setujui semuanya yaa sebagai pemilik modul lab atas nama yoga aji pratama"*. Yang disetujui adalah
> **kolom "Usulan rancangan"** di bawah.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Format unduhan** | **CSV dari backend** tanpa pustaka baru — UTF-8 dengan BOM, pemisah titik koma, desimal koma, supaya terbuka benar di Excel berbahasa Indonesia; setiap unduhan dicatat | Excel `.xlsx` butuh pustaka baru (persetujuan pemilik repository); atau tanpa unduhan sama sekali |
| 2 | **Izin unduh terpisah dari izin lihat** | Ya — `Export` terpisah dari `Read`: mengunduh membawa data keluar sistem | Satu izin `Read` membuka keduanya |
| 3 | **Panjang periode maksimum** | **366 hari** — melindungi basis data yang dipakai bersama | Tanpa batas |
| 4 | **Rincian jumlah pemeriksaan** | Per disiplin **dan per jenis pemeriksaan** | Per disiplin saja |
| 5 | **Batas cito untuk menilai terlambat** | Batas yang berlaku **saat laporan dibuka** — sama dengan daftar pantau (`INV-57`) | Batas historis — butuh sumber kedua dan melanggar satu rumus |
| 6 | **Tiga usulan arsitektur** | Disiplin tanpa jalur rilis ditulis *"belum dapat dihitung"* (`ARCH-GAP-LAB-11`); TAT disajikan rata-rata, jumlah, jumlah terlambat (`ARCH-GAP-LAB-13`); laporan tanpa identitas pasien (A7.12) | Pemilik menetapkan lain |
| 7 | **Pencatatan** | Unduhan dicatat; membuka laporan tidak (A7.9) | Keduanya dicatat, atau tidak satu pun |
| 8 | **Letak menu** — keputusan tampilan, bukan backend; dicatat di sini supaya disetujui bersama butir lain (`03-frontend-architecture.md` amandemen 2026-09-25 keempat) | Butir baru *Laporan Operasional* pada menu Laboratorium, tampil hanya bagi pemegang `LabOperationalReport : Read` — izin tersendiri `LAB-DEC-160` langsung menjadi syarat tampil satu butir menu | Bagian di halaman *Ringkasan Laboratorium*. Halaman itu dibuka pemegang hak baca daftar, sehingga bagian laporan wajib disembunyikan per izin **di dalam** halaman — satu syarat yang terlupa membuka laporan bagi setiap analis |

**Butir 8 adalah koreksi pembukuan 2026-09-28:** rancangan frontend sejak awal merujuk *"23.10 butir 8"*,
tetapi tabel ini baru memuat tujuh butir. Nol rancangan backend berubah.

### 23.11 Keamanan, privasi, dan pencatatan

Laporan memuat **angka** dan **nama jenis pemeriksaan** — **nol** nama pasien, No. RM, nilai hasil,
maupun nama petugas. Payload log unduhan tidak memuat isi berkas. Hak baca daftar Laboratorium
**tidak** membuka laporan (`LAB-DEC-160`).

### 23.12 Traceability bagian 23

| Yang dirancang | Keputusan | Arsitektur domain | Kontrak (usulan) | AC |
|---|---|---|---|---|
| Laporan jumlah pemeriksaan | `LAB-DEC-159` butir 2, `LAB-DEC-155` | `INV-55` | `LAB-API-v1` `r37` 32.2 | `AC-250` |
| Laporan penolakan wadah | `LAB-DEC-159` butir 3 | `INV-56` | `r37` 32.2 | `AC-251` |
| Laporan waktu penyelesaian | `LAB-DEC-159` butir 4; `AC-17` | `INV-57` | `r37` 32.2 | `AC-252` |
| Hak akses tersendiri | `LAB-DEC-160` | A7.8 | `LAB-PERM-v1` revision 12 | `AC-253` |
| Periode | `LAB-DEC-071` | `LAB-DC-059` | `LAB-VAL-v1` `r15` `VAL-147`..`VAL-149` | Baris matriks uji |

## 24. Rancangan 2026-10-07 — Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1 (BR-138)

> **Status: kontrak `approved` 2026-10-07** — `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, `LAB-PERM-v1` revision 13,
> dan `LAB-API-v1` `r40` disetujui pemilik modul lewat [`LAB-REQ-016`](approval-requests/2026-10-07-permintaan-urutan-konfirmasi-v1.md),
> kelima butir 24.7 sesuai usulan. Dokumen desain ini tetap `draft` sebagai artefak kerja.

### 24.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-193`..`LAB-DEC-197` (BR-138), `approved` 2026-10-07; `LAB-FE-033`; `AC-283`..`AC-288` |
| Decision log | revision **88**, sha256 (`tr -d '\r'`) `e4f394bf…34da0d` |
| Capability map | revision 7 — `CAP-P22-01`, `-03`, `-12`, `-15`; F23-1..F23-6 pada decision log |
| Arsitektur domain | `LAB-DA-001` — **tidak dirancang ulang.** Amandemen berada di dalam lifecycle `LabOrder` yang sudah dimiliki Laboratorium: nol aggregate, nol entity, nol pemilik baru. Gerbang `requirement-completeness-gate`/`hospital-domain-architect` tidak dibuka ulang, sama dengan amandemen bagian 22 |
| Backend SHA | `f17cb984` (branch `yoga`) — source Laboratorium identik dengan `171dc314` yang dibaca capability map rev 7 |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) — memuat `FE-LAB-46`..`FE-LAB-49` |
| Kontrak as-is | `LAB-API-v1` `r39`, `LAB-STATE-v1` `r7`, `LAB-VAL-v1` `r16`, `LAB-PERM-v1` revision 12 — `approved` |

### 24.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai di sini | Dibuat ulang? |
|---|---|:---:|:---:|
| Pesanan, status, jejak konfirmasi (`LabOrder.ConfirmedByUserId`, `ConfirmedAt`, `ExaminerDoctorId`) | Laboratorium | Ya | **Tidak** — kolomnya ada sejak `BE-LAB-31` |
| Riwayat perpindahan (`LabTransitionHistory`) | Laboratorium | Ya | Tidak |
| Aksi izin (`SysActionAccess`) dan kebijakan jabatan (`SysAccessPolicy`) | Platform (otorisasi) | Ya — satu aksi baru terdaftar otomatis dari atribut | Tidak |
| Dokter pemeriksa (`MstDoctor`) | Master Data Pelayanan Kesehatan | Ya, dibaca | Tidak |

### 24.2 Aturan dan urutan pemeriksaan

**`POST /lab-orders/{id}/confirm`** — urutan pemeriksaan sesudah amandemen:

| Urutan | Pemeriksaan | Bila gagal |
|---:|---|---|
| 1 | Hak akses `LabOrder : Confirm` | `403` |
| 2 | Pesanan ada | `404` |
| 3 | Belum pernah dikonfirmasi — `ConfirmedAt` kosong **dan** status bukan `Confirmed` (`VAL-70`, tidak berubah) | `409` *"Pesanan ini sudah dikonfirmasi."* |
| 4 | Status `Requested` **atau `Accepted`** (`VAL-71` dipersempit) | `409` *"Pesanan ini sudah melewati tahap konfirmasi."* |
| 5 | Dokter pemeriksa dipilih, ada, dan aktif (`VAL-72`, `VAL-73`, tidak berubah) | `422` |
| 6 | Tulis: `ConfirmedByUserId`, `ConfirmedAt`, `ExaminerDoctorId`, `Version++`; status `Requested` → `Confirmed`, **`Accepted` → tetap `Accepted`**; satu baris riwayat `Order.Confirm` | `409` bila bentrok `Version` |

**`PUT /lab-orders/{id}/start-process`** — urutan sesudah amandemen:

| Urutan | Pemeriksaan | Bila gagal |
|---:|---|---|
| 1 | Hak akses `LabOrder : Process` (tidak berubah) | `403` |
| 2 | Pesanan ada | `404` |
| 3 | Status `Accepted` — penolakan **dipindah** dari `MoveOrderStatusAsync` (`400`) ke penjaga sendiri **`409`** dengan bunyi yang sama (`BE-LAB-89`, `LAB-STATE-v1` bagian 1) | `409` *"Pesanan berstatus {status} tidak dapat dipindahkan ke InProcess."* |
| 4 | **Sudah dikonfirmasi** — `ConfirmedAt` terisi (`VAL-151`, baru) | `409` *"Pesanan ini belum dikonfirmasi. Konfirmasi dan pilih dokter pemeriksa sebelum memproses."* |
| 5 | Tulis lewat `MoveOrderStatusAsync` — tidak diubah | `409` bila bentrok `Version` |

**Kenapa `ConfirmedAt`, bukan status.** Pesanan yang dikonfirmasi lalu wadahnya layak berstatus `Accepted`,
sama dengan pesanan yang belum pernah dikonfirmasi. Hanya jejaknya yang membedakan keduanya — persis cara
`VAL-70` sudah membedakannya hari ini.

**`PUT /lab-orders/{id}/complete` tidak berubah** (`LAB-DEC-196`): nol pemeriksaan konfirmasi.

**Contoh lengkap:**

| Waktu | Kejadian | Status | `ConfirmedAt` | Jawaban |
|---|---|---|---|---|
| 08.00 | Pesanan Hemoglobin dibuat | `Requested` | kosong | — |
| 08.10 | Wadah dinyatakan layak | `Accepted` | kosong | — |
| 08.12 | Analis menekan Proses Pemeriksaan | `Accepted` | kosong | `409` `VAL-151` |
| 08.13 | Analis mengonfirmasi, memilih dr. Arif | `Accepted` | 08.13 | `200` |
| 08.14 | Analis menekan Proses Pemeriksaan | `InProcess` | 08.13 | `200` |
| 08.15 | Petugas lain mencoba mengonfirmasi | `InProcess` | 08.13 | `409` `VAL-70` |

### 24.3 Class yang berubah

| Class | Lokasi | Status | Perubahan |
|---|---|---|---|
| `LabOrderController` | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOrderController.cs` | Diperbarui | `Confirm`: `[AccessAction("Confirm", "Confirm Lab Order", Description = "Mengonfirmasi order laboratorium beserta dokter pemeriksanya", AccessType = AccessTypes.Update, SortOrder = 3)]` dan `[AccessPermission("LabOrder", "Confirm")]` menggantikan pasangan `Update` (yang `DisplayName`-nya keliru *"Cancel Lab Order"*). `StartProcess`: `ProducesResponseType` `400` dicabut bila tidak ada jalan `400` tersisa. Nol endpoint baru |
| `LabOrderService` | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs` | Diperbarui | `ConfirmAsync`: `VAL-71` menerima `Accepted`; status hanya berpindah bila asalnya `Requested`; riwayat `Order.Confirm` mencatat `from` = `to` = `Accepted` bila konfirmasi terlambat. `StartProcessAsync`: muat pesanan, penjaga status → `LabOrderConflictException` (`409`), penjaga `VAL-151` → `LabOrderConflictException`, lalu `MoveOrderStatusAsync` tanpa perubahan |
| `MoveOrderStatusAsync`, `HoldAsync`, `ResumeAsync`, `CompleteAsync` | sama | Sudah ada | **Tidak disentuh** — `hold`/`resume` tetap `400` untuk status yang salah |
| DTO, model, configuration, enum | — | Sudah ada | Nol perubahan. `LabOrderDetailResponse` sudah membawa `confirmedAt`, `confirmedByName`, `examinerDoctorName` |

**Service yang dipakai dan transaksi:** keduanya tetap satu `SaveChanges` lewat
`SaveWithConcurrencyGuardAsync`; nol transaksi eksplisit baru.

### 24.4 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/
│   └── LabOrderController.cs        (Diperbarui — atribut Confirm; ProducesResponseType StartProcess)
└── Services/
    └── LabOrderService.cs           (Diperbarui — ConfirmAsync, StartProcessAsync)
```

Nol berkas baru. Nol penyimpangan pola baru.

### 24.5 Status model, migration, dan urutan rilis

| Hal | Isi |
|---|---|
| Tabel/kolom | **Nol** perubahan. Nol migration |
| Aksi izin | `LabOrder : Confirm` terdaftar ke `SysActionAccess` oleh `AccessMenuSeeder` saat aplikasi menyala, dari `[AccessAction]`; `PermissionRegistryValidator` memeriksa pasangan atributnya |
| Data lama | Pesanan `Accepted` yang belum dikonfirmasi (dev: `LAB-RSMMC-000003`) tetap sah: konfirmasi kini diterima pada `Accepted`, lalu Proses. Pesanan `InProcess` tanpa konfirmasi (dev: `000001`, `000002`) tetap dapat diselesaikan. **Nol pengisian data** |

**Urutan rilis — `MVP-12c`, bukan task programmer:**

1. Deploy backend `MVP-12a`. **Sejak saat ini Konfirmasi butuh `LabOrder : Confirm`**, dan Proses butuh konfirmasi.
2. **Segera** beri `LabOrder : Confirm` kepada jabatan *Penunjang Medis / Analis Laboratorium* lewat
   `POST …/role-access/policies/copy` (`overwriteTarget: false`) atau tambahan pada set jabatan — **bukan**
   `POST …/policies` yang menimpa seluruh set. Selama jeda langkah 1–2, analis tidak dapat mengonfirmasi,
   sehingga pesanan yang belum dikonfirmasi tidak dapat diproses.
3. Deploy frontend `MVP-12b`.

**Akibat yang disengaja (`AC-288`):** jabatan *Dokter Umum*, satu-satunya pemegang `LabOrder : Update` hari ini,
**kehilangan** Konfirmasi — Konfirmasi adalah pekerjaan petugas laboratorium. Batalkan dan konteks klinis PA
tetap miliknya (`LAB-OPEN-052`).

**Mundur bila gagal:** kembalikan biner sebelumnya; aksi `Confirm` yang sudah tercatat di `SysActionAccess`
dibiarkan (tidak dipakai biner lama). Nol data yang perlu dipulihkan.

### 24.6 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Status baru *Diterima & Terkonfirmasi* | `LAB-DEC-195` — status tidak mundur dan tidak bertambah |
| Kolom penanda konfirmasi baru | `ConfirmedAt` sudah membedakan |
| Konfirmasi pada `InProcess` | `LAB-DEC-196` — pesanan berjalan diselesaikan tanpa konfirmasi |
| Syarat konfirmasi pada `complete` | `LAB-DEC-196` |
| Izin Batalkan tersendiri | `LAB-OPEN-052` — belum diputuskan |
| Endpoint gabungan *konfirmasi + proses* | Opsi *langsung proses* v1 tetap ditunda `LAB-DEC-188` |

### 24.7 Keputusan yang diminta pada persetujuan kontrak

| No | Butir | Usulan |
|---:|---|---|
| 1 | Nama aksi izin | `LabOrder : Confirm` |
| 2 | Kode penolakan Proses tanpa konfirmasi | `409` `VAL-151` — keadaan pesanan, bukan isian salah |
| 3 | Penyelarasan `start-process` status salah ke `409` | Dikerjakan **bersama** `VAL-151` dalam satu task — keduanya menyunting `StartProcessAsync`; `BE-LAB-89` dilebur |
| 4 | Pemegang `LabOrder : Confirm` saat rilis | Analis Laboratorium saja; Dokter Umum kehilangan Konfirmasi |
| 5 | Riwayat konfirmasi terlambat | Satu baris `Order.Confirm` dengan `from` = `to` = `Accepted` |

### 24.8 Keamanan, privasi, dan pencatatan

Nol data pasien baru dibaca atau ditulis. Konfirmasi tetap dicatat sebagai riwayat transisi beserta pelaku
dan waktu. Pemisahan izin **mempersempit** kewenangan: pemegang Konfirmasi tidak lagi otomatis dapat
membatalkan pesanan atau menulis konteks klinis.

### 24.9 Traceability bagian 24

| Yang dirancang | Keputusan | AC |
|---|---|---|
| Konfirmasi pada `Accepted`, status tetap | `LAB-DEC-193`, `LAB-DEC-195` | `AC-283`, `AC-284` |
| `VAL-151` Proses wajib terkonfirmasi | `LAB-DEC-194` | `AC-285` |
| `complete` tanpa syarat konfirmasi | `LAB-DEC-196` | `AC-286` |
| `LabOrder : Confirm` | `LAB-DEC-197` | `AC-288` |
| `start-process` status salah → `409` | `LAB-DEC-199` | `BE-LAB-89` AC (dilebur) |


## 25. Rancangan 2026-10-07 — Daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian (BR-139)

> **Status: kontrak `approved` 2026-10-07** — `LAB-API-v1` `r41` dan `LAB-PERM-v1` revision 14 disetujui pemilik
> modul lewat [`LAB-REQ-017`](approval-requests/2026-10-07-permintaan-daftar-dokter-pemeriksa.md), kelima butir 25.10
> sesuai usulan. Dokumen desain ini tetap `draft` sebagai artefak kerja.
> `LAB-STATE-v1` `r8` dan `LAB-VAL-v1` `r17` **tidak** berubah.

### 25.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-200`..`LAB-DEC-203` (BR-139), `LAB-FE-034` — `approved` 2026-10-07; `AC-289`..`AC-293` |
| Decision log | revision **89**, sha256 (`tr -d '\r'`) `27e83fac…77ea104` |
| Sumber temuan | [`FE-LAB-50.md`](task/report/frontend/FE-LAB-50.md) bagian 8 (T1, T2); F24-1..F24-8 decision log |
| Arsitektur domain | `LAB-DA-001` — **tidak dirancang ulang.** Daftar baca di dalam bounded context Laboratorium; `MstDoctor` tetap milik Master Data SDM dan hanya dibaca, pola yang sama dengan BR-65 |
| Backend SHA | `f17cb984` (branch `yoga`) + working tree `BE-LAB-90` (`LabOrderController.cs`, `LabOrderService.cs`) |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) + working tree `FE-LAB-50` |
| Kontrak as-is | `LAB-API-v1` `r40`, `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, `LAB-PERM-v1` revision 13 — `approved` |

### 25.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai di sini | Dibuat ulang? |
|---|---|:---:|:---:|
| Dokter (`MstDoctor`: `Id`, `DoctorCode`, `FullName`, `SpecialistName`, `IsActive`, `IsDelete`) | Master Data SDM | Ya, **dibaca** | **Tidak** — nol salinan, nol tabel dokter Lab |
| Jejak konfirmasi (`LabOrder.ConfirmedAt`, `ConfirmedByUserId`, `ExaminerDoctorId`) | Laboratorium | Ya | Tidak — kolom sejak `BE-LAB-31` |
| Nama tampil pengguna (`AspNetUsers`) | Platform (identitas) | Ya, dibaca | Tidak |
| Aksi izin `LabOrder : Confirm` | Platform (otorisasi) | Ya | Tidak — terdaftar sejak `BE-LAB-90` |

### 25.2 Pemeriksaan daftar dokter yang sudah ada

Sebelum merancang endpoint baru, seluruh daftar dokter di backend diperiksa (2026-10-07):

| Kandidat | Penjaga | Kenapa tidak dipakai |
|---|---|---|
| `GET /corporate/human-resource/master-data/doctors/options` (dan `/kiosk/options`) | `KioskRead` | Tidak dapat dibuka lewat Akses Role — sumber masalah T2 |
| `GET /corporate/human-resource/master-data/doctors/admin/options` | `Doctor : Read` | Analis harus diberi izin master dokter SDM, yang juga membuka daftar admin dan rincian dokter berikut data pribadinya. Ditolak `LAB-DEC-201` |
| `GET /lab-examinations/{id}/confirming-doctor-options` (BR-65) | `LabExamination : Read` | Lingkupnya per **pemeriksaan**, bermakna dokter **jaga** untuk hasil kritis, dan membawa `WhatsAppNumber`. Berbeda tujuan dan isi; mengubahnya merusak BR-65 |
| `GET /health-services/master-data/referral-doctors/options` | `ReferralDoctor : Read` | Membaca `MstReferralDoctor` — dokter **perujuk** dari luar, bukan `MstDoctor` yang dirujuk `ExaminerDoctorId` |

Kesimpulan: **satu endpoint baca baru di `LabOrderController`**, meniru pola kueri `LabConfirmingDoctorResolver`
(Laboratorium membaca `MstDoctor` langsung) dan bentuk berhalaman endpoint `options` Lab lain (`LabOrganism`).

### 25.3 Aturan dan urutan pemeriksaan

**`GET /lab-orders/examiner-doctor-options`**

1. Atribut `[AccessPermission("LabOrder", "Confirm")]` — tanpa izin → `403` sebelum kueri.
2. `pageNumber` < 1 → 1; `pageSize` dijepit 1–50; `search` dipangkas, dibatasi 100 karakter.
3. Kueri `MstDoctor` dengan **predikat dokter-dapat-dipilih** (25.4) + pencarian `ILike` pada `FullName`,
   `DoctorCode`, `SpecialistName`.
4. Urut `FullName`, lalu `DoctorCode`; hitung `TotalData`; ambil satu halaman; proyeksikan **hanya** empat ruas.
5. Nol transaksi, nol tulis, nol log audit.

**`GetDetailAsync` (T1)** — proyeksi yang sudah ada ditambah lima ruas:

| Ruas | Ekspresi |
|---|---|
| `ConfirmedAt` | `x.ConfirmedAt` |
| `ConfirmedByUserId` | `x.ConfirmedByUserId` |
| `ConfirmedByName` | sub-kueri `Users` → `DisplayName ?? UserName ?? Email ?? UserCode` — sama dengan `RequestedByName` dan `LabMonitoringService` |
| `ExaminerDoctorId` | `x.ExaminerDoctorId` |
| `ExaminerDoctorName` | sub-kueri `MstDoctor` → `FullName` — sama dengan `LabMonitoringService` |

`MapDetailResponse` (jalur pembuatan pesanan) **tidak** diubah: pesanan baru belum pernah dikonfirmasi.

### 25.4 Satu predikat untuk daftar dan `VAL-73`

`ConfirmAsync` hari ini menulis syarat `VAL-73` sebaris (`!x.IsDelete && x.IsActive`). Daftar baru wajib memakai
syarat yang **sama persis** — bila keduanya ditulis terpisah, suatu hari daftar menawarkan dokter yang lalu
ditolak `422`, atau sebaliknya. Rancangan: satu ekspresi statis privat di `LabOrderService`, mis.
`SelectableExaminerDoctor`, dipakai kedua tempat. Perilaku `VAL-73` **tidak** berubah.

Dokter yang dinonaktifkan di antara memuat daftar dan menekan Simpan tetap ditolak `422` `VAL-73` — penjaga
terakhir tetap di Konfirmasi.

### 25.5 Class diagram

```mermaid
classDiagram
    class LabOrderController {
        +GetExaminerDoctorOptions(LabExaminerDoctorOptionQuery) Task~IActionResult~
        +GetDetail(Guid) Task~IActionResult~
        +Confirm(Guid, ConfirmLabOrderRequest) Task~IActionResult~
    }
    class LabOrderService {
        -SelectableExaminerDoctor Expression
        +GetExaminerDoctorOptionsAsync(query, ct) Task~PagedResult~
        +GetDetailAsync(id, ct) Task~LabOrderDetailResponse~
        +ConfirmAsync(id, request, ct) Task~LabOrderDetailResponse~
    }
    class LabExaminerDoctorOptionQuery {
        +string? Search
        +int PageNumber
        +int PageSize
    }
    class LabExaminerDoctorOptionResponse {
        +Guid Id
        +string DoctorCode
        +string FullName
        +string? SpecialistName
    }
    class MstDoctor {
        <<Master Data SDM — dibaca>>
    }
    LabOrderController --> LabOrderService
    LabOrderService ..> LabExaminerDoctorOptionQuery
    LabOrderService ..> LabExaminerDoctorOptionResponse
    LabOrderService ..> MstDoctor : baca
```

### 25.6 Class yang berubah

| Class | Status | Lokasi file | Perubahan |
|---|---|---|---|
| `LabOrderController` | Diperbarui | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOrderController.cs` | Action baru `GetExaminerDoctorOptions` — `[HttpGet("examiner-doctor-options")]`, `[AccessAction("Confirm", "Confirm Lab Order", …, AccessType = AccessTypes.Update, SortOrder = 3)]`, `[AccessPermission("LabOrder", "Confirm")]`, `ProducesResponseType` `200`/`403`; memakai `LabOrderService`. Tanpa `<summary>` XML pada action (preferensi Swagger proyek) |
| `LabOrderService` | Diperbarui | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs` | `GetExaminerDoctorOptionsAsync` baru (baca, tanpa transaksi; dipanggil controller); `GetDetailAsync` + lima ruas; predikat `SelectableExaminerDoctor` dipakai `ConfirmAsync` (`VAL-73`) dan daftar |
| `LabExaminerDoctorOptionQuery` | Baru | `Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderDtos.cs` | DTO jenis *PagedQuery*: `Search` (`string?`, maks 100), `PageNumber` (`int`, bawaan 1), `PageSize` (`int`, bawaan 25, maks 50) |
| `LabExaminerDoctorOptionResponse` | Baru | `Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderDtos.cs` | DTO jenis *Option*: `Id`, `DoctorCode`, `FullName`, `SpecialistName` |
| `LabOrderDetailResponse` | Sudah ada | `…/DTOs/LabOrderDtos.cs` | **Nol perubahan bentuk** — ruasnya sudah ada sejak `r13`/`r14` |

### 25.7 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/LabOrderController.cs   Diperbarui — satu action baca
├── Services/LabOrderService.cs         Diperbarui — daftar, proyeksi detail, predikat bersama
└── DTOs/LabOrderDtos.cs                Diperbarui — dua DTO baru
```

Penyimpangan pola: tidak ada. `LabOrderService` sudah besar; memecahnya **bukan** bagian task ini.

### 25.8 Status model, migration, data master, dan urutan rilis

| Hal | Isi |
|---|---|
| Tabel/kolom/index/enum | **Nol** — model tidak berubah |
| Migration | **Tidak ada** |
| Data master awal | Tidak ada yang baru. Daftar memakai dokter aktif `MstDoctor` yang sudah dikelola SDM; dev memiliki dokter aktif (terbukti `FE-LAB-50`) |
| Aksi izin | Tidak ada yang baru; `SysActionAccess` `LabOrder : Confirm` sudah ada |
| Urutan rilis (`LAB-DEC-202`) | **Serempak** dalam `MVP-12c`: backend `BE-LAB-90` + task bagian ini dalam satu deploy → beri `LabOrder : Confirm` kepada Analis → frontend `FE-LAB-50` + task layar bagian ini dalam satu deploy. Backend boleh dideploy lebih dulu **hanya** bila frontend pada saat itu sudah memakai daftar baru; selebihnya tahan |
| Langkah mundur | Kembalikan biner backend dan frontend sebelumnya bersama-sama. Nol data yang perlu dipulihkan |

### 25.9 Yang sengaja tidak dibuat

| Yang tidak dibuat | Alasan |
|---|---|
| Tabel atau salinan dokter laboratorium | Duplikasi master SDM; `LAB-DEC-200` tidak menyaring dokter lab |
| Penyaring disiplin/spesialisasi/jadwal jaga | `LAB-DEC-200` |
| Aksi izin baru (mis. `LabOrder : ReadExaminerDoctor`) | `LAB-DEC-201` — hak Konfirmasi sudah cukup |
| Perubahan `KioskRead` atau `DoctorController` | Milik SDM; di luar scope |
| Memperluas `confirming-doctor-options` | Tujuan dan isi berbeda (25.2) |
| Prefill dokter pemeriksa dari server | `LAB-FE-034` — pilihan dibuka kosong |

### 25.10 Keputusan yang diminta pada persetujuan kontrak

| No | Butir | Usulan |
|---|---|---|
| 1 | Letak dan path endpoint | `GET /lab-orders/examiner-doctor-options` di `LabOrderController` |
| 2 | Isi butir daftar | `id`, `doctorCode`, `fullName`, `specialistName` — tanpa subspesialisasi dan tanpa data kontak |
| 3 | Penjaga | Aksi `LabOrder : Confirm` (bertipe `Update`) diulang pada endpoint baca ini; nol aksi baru |
| 4 | Halaman | Bawaan 25, maksimum 50; pencarian nama/kode/spesialisasi |
| 5 | Jejak konfirmasi | Lima ruas `r13` diisi lewat `GetDetailAsync`; jalur pembuatan pesanan tidak diubah |

### 25.11 Keamanan, privasi, dan pencatatan

- Daftar tidak memuat data pasien; data dokter dibatasi empat ruas non-pribadi.
- Pencarian memakai parameter EF (`ILike`), bukan rangkaian teks SQL.
- Nol `LoggerService` pada daftar (baca murni). Perbaikan T1 tidak menambah log.

### 25.12 Traceability bagian 25

| Aturan BR-139 | Keputusan | Bagian | AC |
|---|---|---|---|
| Butir 1 — semua dokter aktif | `LAB-DEC-200` | 25.3, 25.4 | `AC-289` |
| Butir 2–3 — daftar Lab, `Confirm`, isi terbatas | `LAB-DEC-201` | 25.2, 25.3, 25.6 | `AC-289`, `AC-290` |
| Butir 4 — pilihan kosong | `LAB-FE-034` | 25.9 (frontend) | `AC-291` |
| Butir 5 — jejak konfirmasi | `LAB-DEC-203` | 25.3 | `AC-292` |
| Butir 6 — rilis serempak | `LAB-DEC-202` | 25.8 | `AC-293` |

## 26. Rancangan 2026-10-08 — Alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141)

> **Status: kontrak `approved` 2026-10-08** — `LAB-API-v1` `r42`, `LAB-PERM-v1` revision 15, `LAB-STATE-v1` `r9`,
> `LAB-VAL-v1` `r18`, dan `LAB-INT-v1` `r6` disetujui Yoga Aji Pratama, pemilik modul (*"Setuju ketujuh butir"*), lewat
> [`LAB-REQ-019`](approval-requests/2026-10-08-permintaan-kontrak-alur-v1.md). **Berbeda dari amandemen sebelumnya,
> implementasinya mendahului kontrak** atas arahan langsung pemilik modul 2026-10-07 (commit BE `6564e04d`, FE
> `f6f23352e`). Bagian ini membukukan as-is itu, menandai satu cacatnya (26.6), dan menetapkan to-be.

### 26.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-212`..`LAB-DEC-221` (BR-141), `LAB-FE-036` — `approved` 2026-10-07/08; `AC-302`..`AC-313` |
| Decision log | revision **91** (Amendment Pass putaran 26), F26-1..F26-9 |
| Bukti | [`LAB-EVD-013`](evidence/2026-10-08-keputusan-paritas-alur-v1.md) bagian A–D, termasuk uji tulis sungguhan devYoga |
| Arsitektur domain | `LAB-DA-001` — **tidak dirancang ulang.** Nol konsep tersimpan baru. Dua bacaan lintas konteks: kunjungan Registrasi (sudah dipakai `INT-05`) dan status pembayaran Billing — yang kedua **adapter sementara** `LAB-DEC-220`, dicatat `LAB-INT-v1` `r6` |
| Backend SHA | `f4e79c4e` (branch `yoga`) — `6564e04d` ditambah format rupiah pesan `VAL-152` |
| Frontend SHA | `f6f23352e` (branch `YogaV2`) |
| Kontrak as-is | `LAB-API-v1` `r41`, `LAB-PERM-v1` revision 14, `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, `LAB-INT-v1` `r5` — `approved` |

### 26.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai di sini | Dibuat ulang? |
|---|---|:---:|:---:|
| Kunjungan (`RegPatientEncounter`: `IsFromKiosk`, `IsReferral`, `ReferralNumber`, `EncounterStatus`, `PaymentType`, `ServiceUnitId`) | Registrasi | Ya, **dibaca** | **Tidak** — pembentukan tetap route kiosk Registrasi (`AC-45`) |
| Unit layanan (`MstServiceUnit.ServiceUnitType`) | Master Data Pelayanan | Ya, dibaca | Tidak |
| Pasien (`MstPatient`: nama, No. RM, tanggal lahir, alamat, telepon, surel) | Master Data Pasien | Ya, dibaca | Tidak |
| Invoice, kalkulasi, baris tagihan, settlement, tender (`BilInvoice`, `BilCalculationVersion`, `BilInvoiceItem`, `BilSettlement`, `BilTender`) | Billing | Ya, **dibaca — adapter sementara** | **Tidak** — nol salinan status bayar, nol kolom Lab |
| Pesanan, prosedur terpesan, wadah (`LabOrder`, `LabOrderedProcedure`, `LabSpecimen.CollectedByUserId`) | Laboratorium | Ya | Tidak — kolom sudah ada |
| Nama tampil pengguna (`AspNetUsers`) | Platform | Ya, dibaca | Tidak |

### 26.2 Class yang terlibat

| Class | Jenis | Status | Lokasi file | Peran |
|---|---|---|---|---|
| `LabPaymentClearanceRules` | Aturan baca statis (`internal static`) | **Baru** | `Areas/HealthServices/LaboratoryManagement/Services/LabPaymentClearanceRules.cs` | Menghitung status pembayaran per kunjungan (`Paid`/`Unpaid`/`Guaranteed`/`NotBilled`) untuk satu halaman; nol tulis, nol transaksi |
| `LabMonitoringService` | Service | **Diperbarui** | `…/Services/LabMonitoringService.cs` | Mengisi tiga ruas pembayaran pada setiap baris daftar pantau |
| `LabOrderService` | Service | **Diperbarui** | `…/Services/LabOrderService.cs` | `GetKioskPendingByPatientAsync` (baru); `GetDetailAsync` mengisi `OrderedProcedures`; `StartProcessAsync` menegakkan `VAL-152`/`VAL-153` |
| `LabPatientRegistrationService` | Service | **Diperbarui** | `…/Services/LabPatientRegistrationService.cs` | `GetKioskEncountersAsync` (baru) |
| `LabSpecimenService` | Service | **Diperbarui** | `…/Services/LabSpecimenService.cs` | Dua proyeksi daftar wadah membawa `CollectedByUserId`/`CollectedByName` |
| `LabOrderController` | Controller | **Diperbarui** | `…/Controllers/LabOrderController.cs` | `GET kiosk/pending-by-patient/{patientId}` dijaga `KioskRead` |
| `LabPatientRegistrationController` | Controller | **Diperbarui** | `…/Controllers/LabPatientRegistrationController.cs` | `GET kiosk-encounters` |
| DTO `LabKioskPendingOrderGroupResponse`, `LabKioskPendingOrderItemResponse` | Response | **Baru** | `…/DTOs/LabOrderDtos.cs` | — |
| DTO `LabKioskEncounterQuery` (PagedQuery), `LabKioskEncounterResponse` | Query / Response | **Baru** | `…/DTOs/LabPatientRegistrationDtos.cs` | — |
| DTO `LabMonitoringItemResponse` | Response | **Diperbarui** | `…/DTOs/LabMonitoringDtos.cs` | + `PaymentStatus`, `IsPaymentCleared`, `OutstandingAmount` |
| DTO `LabOrderedProcedureResponse` | Response | **Diperbarui** | `…/DTOs/LabOrderDtos.cs` | + `ProcedureId` |
| DTO `LabSpecimenResponse` | Response | **Diperbarui** | `…/DTOs/LabSpecimenDtos.cs` | + `CollectedByUserId`, `CollectedByName` |

```mermaid
classDiagram
  class LabMonitoringService { +GetByDisciplineAsync() }
  class LabOrderService { +GetKioskPendingByPatientAsync() +GetDetailAsync() +StartProcessAsync() }
  class LabPaymentClearanceRules { <<static>> +ReadAsync(encounters) Clearance }
  class LabPatientRegistrationService { +GetKioskEncountersAsync() }
  LabMonitoringService ..> LabPaymentClearanceRules : satu halaman
  LabOrderService ..> LabPaymentClearanceRules : satu kunjungan
  LabPaymentClearanceRules ..> BillingTables : baca-saja (sementara)
  LabPatientRegistrationService ..> RegPatientEncounter : baca
  LabOrderService ..> RegPatientEncounter : baca
```

### 26.3 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Controllers/
│   ├── LabOrderController.cs                 Diperbarui  (+ kiosk/pending-by-patient)
│   └── LabPatientRegistrationController.cs   Diperbarui  (+ kiosk-encounters)
├── DTOs/
│   ├── LabMonitoringDtos.cs                  Diperbarui
│   ├── LabOrderDtos.cs                       Diperbarui
│   ├── LabPatientRegistrationDtos.cs         Diperbarui
│   └── LabSpecimenDtos.cs                    Diperbarui
└── Services/
    ├── LabMonitoringService.cs               Diperbarui
    ├── LabOrderService.cs                    Diperbarui
    ├── LabPatientRegistrationService.cs      Diperbarui
    ├── LabPaymentClearanceRules.cs           Baru
    └── LabSpecimenService.cs                 Diperbarui
```

**Utang teknis yang dicatat, tidak dirapikan:** `LabPaymentClearanceRules` membaca tabel milik Billing langsung
dari Laboratorium. Itu menyalahi arah kepemilikan dan hanya diterima sebagai jalur sementara (`LAB-DEC-220`,
`LAB-OPEN-053`). Jangan ditiru untuk kebutuhan lain; ganti dengan jalur resmi Billing saat `LAB-REQ-008` dijawab.

### 26.4 Aturan dan urutan pemeriksaan

**`GET /lab-orders/kiosk/pending-by-patient/{patientId}`**

1. Kebijakan `KioskRead` (akun kiosk, Administrator, SuperAdmin) — bukan `AccessPermission`.
2. Pesanan `IsDelete = false` milik kunjungan pasien itu, dibuat **30 hari terakhir**, berstatus aktif (26.6).
3. Paling banyak 200 pesanan, dikelompokkan per kunjungan; kelompok terbaru lebih dulu.
4. Isi per kelompok: nomor kunjungan, waktu diminta paling awal, nama poli, nama dokter; per pesanan: nomor,
   label disiplin, nama prosedur, status. **Tanpa** hasil, harga, maupun status keuangan.

**`GET /lab-patient-registrations/kiosk-encounters`**

1. `LabPatientRegistration : Read`.
2. Kunjungan `IsFromKiosk`, unit bertipe `Laboratory`, bukan `Cancelled`/`NoShow`, **tanpa** satu pun `LabOrder`
   tidak terhapus.
3. Penyaring `isReferral`, `search` (nomor kunjungan, No. RM, nama, telepon), `startDate`/`endDate` (tanggal polos,
   akhir dinaikkan ke penghabisan hari — `LabQueryDateRange`), halaman 1–100.
4. Urut tanggal kunjungan terbaru.

**Status pembayaran (`LabPaymentClearanceRules`)**

| Urutan | Pemeriksaan | Hasil |
|---|---|---|
| 1 | Penjamin kunjungan `Insurance`/`CompanyGuarantor` | `Guaranteed`, lolos |
| 2 | Tunai tanpa invoice, atau invoice belum dikalkulasi dan tanpa baris tagihan aktif | `NotBilled`, tidak lolos |
| 3 | Invoice `CLOSED`/`SETTLED_BY_WRITE_OFF` | dianggap lunas |
| 4 | Tanggungan = `PatientAmount` kalkulasi terakhir (atau jumlah baris tagihan aktif bila belum dikalkulasi); dibayar = tender `SUCCEEDED` settlement `INVOICE_PAYMENT`; sisa = tanggungan − dibayar, tidak kurang dari 0 | sisa > 0 → `Unpaid`; sisa = 0 → `Paid` |

**Contoh:** Hemoglobin Rp 35.000, belum dikalkulasi, nol tender → tanggungan Rp 35.000 dari baris tagihan → sisa
Rp 35.000 → `Unpaid`. Tender Rp 35.000 berhasil → sisa 0 → `Paid`.

**`StartProcessAsync`** — urutan: pesanan ada (`404`) → status `Accepted` (`409`) → terkonfirmasi (`VAL-151`) →
**pembayaran lolos (`VAL-152`/`VAL-153`)** → pindah ke `InProcess`.

### 26.5 Status model dan migration

**Nol tabel, nol kolom, nol index, nol migration.** Seluruh perubahan berupa ruas DTO dan kueri baca.
`LabOrderedProcedureResponse.OrderedProcedures` sebelumnya **dideklarasikan tetapi tidak pernah diisi** — kini
diisi; konsumen lama yang menganggapnya kosong tidak terdampak.

Data master awal: tidak ada yang baru. Prasyarat runtime: satu `MstServiceUnit` bertipe `Laboratory` dengan
`IsAvailableForRegistration = true` (di dev: `SU-LAB-001` *Laboratorium Klinik*).

### 26.6 Cacat as-is yang dicatat (to-be wajib)

| Cacat | Akibat | To-be |
|---|---|---|
| Status aktif kiosk **tidak memuat `Confirmed`** | Pasien yang pesanan dokternya sudah dikonfirmasi tetapi sampelnya belum diterima diarahkan ke pendaftaran kunjungan baru, bukan Konfirmasi Kehadiran | Status aktif = `Requested`, **`Confirmed`**, `Accepted`, `InProcess`, `OnHold` — butir 6 `LAB-REQ-019`, task backend — **✅ diperbaiki 2026-10-08** di `LabOrderService.GetKioskPendingByPatientAsync` (belum di-commit) |

### 26.7 Frontend

| Layar | Endpoint yang dipakai | Catatan |
|---|---|---|
| Kiosk pasien lama, jalur Lab | `kiosk/pending-by-patient`, `service-units/options?serviceUnitType=Laboratory`, `kiosk-scan-sessions/scan-result`, `patient-encounters/kiosk` | Gagal membaca pesanan → jalur pendaftaran (`AC-304`) |
| Daftar Pasien OTC | `kiosk-encounters` | Proses → Penerimaan dengan query kunjungan |
| Penerimaan Sampling | `walk-in`/`external-referral`, `lab-orders/by-examinations` (+`citoExaminations`), `lab-specimens/by-order/{id}`, `collect`, `receive` | Berhenti di `Received` (`VAL-09`) |
| Daftar Pasien Lab — Terima Sampling | `lab-orders/{id}` (`orderedProcedures[].procedureId`), `lab-specimens/by-order/{id}` (`collectedByUserId`), `collect`, `receive`, `accept`, `reject` (+`reasonCode`) | Mode ditentukan status wadah dan pengambilnya |
| Daftar Pasien Lab / Hasil dan Riwayat | `lab-monitoring/{disiplin}` (+tiga ruas pembayaran) | Kolom Pembayaran; Proses nonaktif bila tidak lolos |

### 26.8 Yang sengaja tidak dibuat

| Dipertimbangkan | Ditolak karena |
|---|---|
| Kolom status bayar pada `LabOrder` | Salinan data milik Billing; basi begitu kasir menerima uang |
| Endpoint atomik "terima sampling" di backend | Dengan `VAL-09` penerimaan dan penilaian dikerjakan dua orang; rangkaian per langkah dapat dilanjutkan dari status wadah |
| Hapus kunjungan dari Daftar Pasien OTC | Membatalkan kunjungan wewenang Registrasi (`LAB-DEC-215`) |
| Endpoint kiosk berizin `LabOrder : Read` | Akun kiosk tidak memegang izin modul Laboratorium; `KioskRead` dipakai seperti route kiosk lain |

### 26.9 Uji

| Lapis | Yang diuji |
|---|---|
| Unit frontend | `lab-order-process-rules` (kunci Lunas, Terima Sampling, rencana `VAL-09`), `lab-v1-parity-rules`, `lab-menu-br137` — hijau 2026-10-08 |
| Runtime sungguhan devYoga | `LAB-EVD-013` bagian D: kiosk → OTC → Simpan → `VAL-09` → Layak/Tidak Layak oleh analis kedua → `409` belum lunas |
| Belum | Proses sesudah pelunasan kasir; cacat 26.6 sesudah diperbaiki |

### 26.10 Butir yang diminta persetujuannya

Lihat [`LAB-REQ-019`](approval-requests/2026-10-08-permintaan-kontrak-alur-v1.md) bagian 3 — tujuh butir.

## 27. Rancangan 2026-10-08 — Lingkup kunci Lunas: rawat inap dan IGD *Ditagih Kemudian* (putaran 27)

> **Diimplementasikan 2026-10-08 di working tree** (BE `LabPaymentClearanceRules`, `LabMonitoringService`, `LabOrderService`; FE `lab-order-process-rules.js`, `use-lab-monitoring.jsx`) — belum di-commit; uji pada 27.8 lulus kecuali HTTP rawat inap/IGD.
>
> **Status: kontrak `approved` 2026-10-08** — `LAB-API-v1` `r43`, `LAB-STATE-v1` `r10`, dan `LAB-VAL-v1` `r19` disetujui
> Yoga Aji Pratama, pemilik modul (*"setuju keenam butir"*), lewat [`LAB-REQ-020`](approval-requests/2026-10-08-permintaan-kontrak-lingkup-lunas.md).
> Berbeda dari bagian 26, rancangan ini mendahului implementasi.

### 27.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-222`..`LAB-DEC-224` — `approved` 2026-10-08; `AC-314`..`AC-317` |
| Decision log | revision **92** (Amendment Pass putaran 27), F27-1..F27-5 |
| Capability map | revision **8** — `CAP-P26-05` `Conflict`, `LAB-CONFLICT-018` |
| Arsitektur domain | `LAB-DA-001` — **tidak dirancang ulang.** Nol konsep tersimpan baru; satu ruas kunjungan Registrasi tambahan dibaca (`EncounterType`) |
| Backend SHA | `f4e79c4e` (branch `yoga`) + working tree `LabOrderService.cs` (`Confirmed` kiosk) — sama dengan manifest rev 105 |
| Frontend SHA | `f6f23352e` (branch `YogaV2`) — sama dengan manifest |
| Kontrak as-is | `LAB-API-v1` `r42`, `LAB-STATE-v1` `r9`, `LAB-VAL-v1` `r18`, `LAB-PERM-v1` revision 15, `LAB-INT-v1` `r6` — `approved` |

### 27.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai di sini | Dibuat ulang? |
|---|---|:---:|:---:|
| Jenis kunjungan (`RegPatientEncounter.EncounterType`) | Registrasi | Ya, **dibaca** — baru untuk aturan pembayaran; ruas yang sama sudah dibaca daftar pantau (`LabMonitoringItemResponse.encounterType`) | **Tidak** |
| Jenis bayar kunjungan (`RegPatientEncounter.PaymentType`) | Registrasi | Ya, dibaca — tidak berubah | Tidak |
| Invoice dan pembayaran (`BilInvoice` dkk.) | Billing | Ya, dibaca lewat adapter sementara `INT-09` — **rumus tidak berubah** | Tidak |

### 27.2 Class yang terlibat

| Class | Status | Lokasi file | Perubahan |
|---|---|---|---|
| `LabPaymentClearanceRules` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Services/LabPaymentClearanceRules.cs` | Konstanta baru `Deferred = "Deferred"`. Masukan `ReadAsync` bertambah satu unsur: `(Guid EncounterId, EncounterPaymentType? PaymentType, EncounterType? EncounterType)`. Langkah 5 baru (27.4). Tetap `internal static`, baca-saja, tanpa transaksi |
| `LabMonitoringService` | **Diperbarui** | `.../Services/LabMonitoringService.cs` | Meneruskan `EncounterType` per kunjungan ke `ReadAsync` — diurai dari `item.EncounterType` yang sudah ada di baris; nol kueri tambahan |
| `LabOrderService.StartProcessAsync` | **Diperbarui** | `.../Services/LabOrderService.cs` | Kueri jenis bayar yang ada ikut memilih `EncounterType`; urutan penjaga dan pesan `409` tidak berubah |
| `LabMonitoringItemResponse` | Sudah ada | `.../DTOs/LabMonitoringDtos.cs` | **Tidak berubah** — `paymentStatus` tetap `string?`; hanya bertambah satu nilai |
| `LabOrderController` | Sudah ada | `.../Controllers/LabOrderController.cs` | Tidak berubah |

### 27.3 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Services/
│   ├── LabPaymentClearanceRules.cs   Diperbarui
│   ├── LabMonitoringService.cs       Diperbarui
│   └── LabOrderService.cs            Diperbarui (StartProcessAsync saja)
└── DTOs/LabMonitoringDtos.cs         Sudah ada — tidak berubah

QuilvianSystemFrontendDev/src/lib/hooks/health-services/laboratory-management/
├── lab-order-process-rules.js        Diperbarui — buildPaymentCell kenal Deferred
└── use-lab-monitoring.jsx            Diperbarui — canProcessNow kenal Deferred
QuilvianSystemFrontendDev/tests/unit/lab-order-process-rules.test.mjs   Diperbarui
```

### 27.4 Aturan pembayaran sesudah amandemen

| Urutan | Pemeriksaan | Hasil |
|---|---|---|
| 1 | Penjamin kunjungan `Insurance`/`CompanyGuarantor` | `Guaranteed`, lolos — **tidak berubah, didahulukan** (`AC-317`) |
| 2–4 | Rumus Tunai 26.4 | `NotBilled` / `Unpaid` (beserta sisa) / `Paid` — **tidak berubah** |
| **5 (baru)** | Jenis kunjungan `Inpatient` atau `Emergency`, dan hasil langkah 2–4 **bukan** `Paid` | **`Deferred`**, lolos; `outstandingAmount` = sisa langkah 4 (0 bila `NotBilled`) |

Jenis kunjungan lain — `Outpatient` (termasuk kiosk), `MedicalCheckup`, `Telemedicine`, `Unknown`, nilai baru di masa
depan, **dan jenis yang tidak terbaca (`null`)** — tidak melewati langkah 5, sehingga tetap dikunci (`LAB-DEC-223`,
fail-closed).

**Contoh:**

| Kunjungan | Bayar | Tagihan Lab | `paymentStatus` | `isPaymentCleared` | `outstandingAmount` |
|---|---|---|---|:---:|---:|
| Rawat inap | Tunai | Rp 85.000, belum dibayar | `Deferred` | ✅ | 85.000 |
| Rawat inap | Tunai | Rp 85.000, lunas | `Paid` | ✅ | 0 |
| IGD | Tunai | tidak pernah terbit (`LAB-COORD-020`) | `Deferred` | ✅ | 0 |
| IGD | Asuransi | — | `Guaranteed` | ✅ | 0 |
| Rawat jalan (kiosk) | Tunai | Rp 35.000, belum dibayar | `Unpaid` | ❌ | 35.000 |
| MCU | Tunai | belum terbit | `NotBilled` | ❌ | 0 |

**`StartProcessAsync`** — urutan tidak berubah: `404` → status `Accepted` → `VAL-151` → pembayaran. Karena `Deferred`
lolos, `VAL-152`/`VAL-153` tidak pernah dilempar bagi rawat inap dan IGD.

### 27.5 Status model dan migration

Nol tabel, nol kolom, nol index, **nol migration**, nol data master. Rollback = kembalikan tiga berkas service dan
dua berkas frontend; tidak ada data yang perlu dipulihkan karena status pembayaran tidak disimpan Laboratorium.

### 27.6 Frontend

| Berkas | Perubahan | Kewenangan |
|---|---|---|
| `lab-order-process-rules.js#buildPaymentCell` | Kasus `Deferred` → label **"Ditagih Kemudian"** beserta nominal sisa bila > 0 | Label: `LAB-DEC-224`. Warna/nada: `DEV_DISCRETION` (bukan merah *Belum Lunas*) |
| `lab-order-process-rules.js#resolveStartProcessAction` | Tidak berubah — `isPaymentCleared` = `true` sudah membuka Proses | — |
| `use-lab-monitoring.jsx#canProcessNow` | Centang *Langsung proses* pada dialog Konfirmasi juga sah untuk `Deferred` (hari ini hanya `Guaranteed`/`Paid`) | `LAB-DEC-223` |

**Urutan rilis:** backend dan frontend sebaiknya bersamaan. Frontend lama yang menerima `Deferred` jatuh ke cabang
bawaan `buildPaymentCell` dan menampilkan *Lunas* — tidak mengunci apa pun, tetapi labelnya keliru sampai frontend
ikut dirilis.

### 27.7 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Kolom atau enum C# baru untuk status pembayaran | Status tetap dihitung saat dibaca dan tidak disimpan (`LAB-DEC-062`) |
| Membaca deposit rawat inap | Pilihan C putaran 27 ditolak; jalurnya juga belum ada |
| Membuat tagihan Lab IGD dari sisi Laboratorium | Milik Billing — `LAB-COORD-020` |
| Pesan `409` baru untuk rawat inap/IGD | Tidak ada penolakan baru; keduanya lolos |

### 27.8 Uji

| Lapis | Yang diuji | AC |
|---|---|---|
| Unit backend (harness InMemory) | Enam baris contoh 27.4, ditambah jenis kunjungan `null` → tetap dikunci | `AC-314`..`AC-317` |
| Unit frontend | `buildPaymentCell` untuk `Deferred` dengan dan tanpa sisa; `canProcessNow` untuk `Deferred` | `AC-314`, `AC-315` |
| HTTP devYoga | Rawat jalan Tunai tetap `409` (regresi `AC-310`). Rawat inap/IGD **belum dapat** diuji sungguhan — nol pesanan Lab rawat inap/IGD di devYoga; perlu data uji yang disetujui | `AC-316` |

### 27.9 Butir yang diminta persetujuannya

Lihat [`LAB-REQ-020`](approval-requests/2026-10-08-permintaan-kontrak-lingkup-lunas.md) bagian 3 — enam butir.

## 28. Rancangan 2026-10-08 — Data ringkasan Beranda Lab mengikuti susunan v1 (BR-140)

> **Status: kontrak `approved` 2026-10-08** — `LAB-API-v1` `r44`, `LAB-VAL-v1` `r20`, dan `LAB-PERM-v1` revision 16 disetujui
> Yoga Aji Pratama, pemilik modul (*"Setuju 11 butir"*), lewat [`LAB-REQ-021`](approval-requests/2026-10-08-permintaan-kontrak-beranda.md) — kesebelas butir sesuai usulan. **Kode belum diubah.**
> Rancangan ini mendahului implementasi, sama dengan bagian 27.

Beranda Lab adalah **layar baca**. Ia tidak mengubah status apa pun dan tidak menyimpan apa pun. Semua angkanya dihitung
saat dibuka, dari tabel Laboratorium yang sudah ada.

### 28.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-204`..`LAB-DEC-211`, BR-140, `LAB-FE-035` — `approved` 2026-10-07 (putaran 25); `AC-294`..`AC-301` |
| Decision log | revision **92** — sha256 `66e759a8…f55399f` (metode manifest: isi ber-LF), **sama** dengan manifest rev 108 |
| Capability map | revision **8** — F25-3/F25-4 (Beranda V2 as-is). Keempat *bahan audit* putaran 25 dijawab di 28.2 dengan membaca kode langsung |
| Arsitektur domain | `LAB-DA-001` revision 10 — **tidak dirancang ulang.** Nol konsep tersimpan; Beranda adalah tampilan baca (*read model*) atas `LabOrder`, `LabOrderedProcedure`, dan `LabExamination`, sejenis laporan operasional `S16a` (A7) |
| Gerbang keputusan | Nol keputusan `BLOCKING` terbuka untuk BR-140. Sebelas butir rincian yang tidak diputuskan putaran 25 diajukan sebagai butir persetujuan (28.10) |
| Backend SHA | `38c8a4f4` (branch `yoga`) — **satu commit sesudah** manifest `f4e79c4e`. Commit itu (*updates bug modul lab*) berisi implementasi putaran 27 yang sudah disetujui: `LabMonitoringService`, `LabOrderService` (`StartProcessAsync`), `LabPaymentClearanceRules`, dan dokumen. **Nol berkas yang dibaca rancangan ini berubah perilakunya** — impact scan baca-saja: nol dampak |
| Frontend SHA | `9bd8b96fe` (branch `YogaV2`) — **satu commit sesudah** manifest `f6f23352e`: `lab-order-process-rules.js`, `use-lab-monitoring.jsx`, dan ujinya. Nol berkas Beranda tersentuh — nol dampak |
| Kontrak as-is | `LAB-API-v1` `r43`, `LAB-VAL-v1` `r19`, `LAB-PERM-v1` revision 15, `LAB-STATE-v1` `r10`, `LAB-INT-v1` `r6` — `approved` |

### 28.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai Beranda | Dibuat ulang? |
|---|---|:---:|:---:|
| Pesanan (`LabOrder`: status, disiplin, waktu diminta) | Laboratorium | Ya, dibaca | **Tidak** |
| Permintaan pemeriksaan (`LabOrderedProcedure`: kesegeraan, status permintaan, nama) | Laboratorium | Ya, dibaca | **Tidak** |
| Pemeriksaan (`LabExamination`: kesegeraan, status, waktu final/validasi/rilis) | Laboratorium | Ya, dibaca | **Tidak** |
| Kunjungan (`RegPatientEncounter.PatientId`) | Registrasi | Ya, dibaca — hanya untuk tabel pesanan terbaru | Tidak |
| Pasien (`MstPatient.FullName`, `MedicalRecordNumber`) | Master pasien | Ya, dua ruas — hanya untuk tabel pesanan terbaru | Tidak |
| Katalog pemeriksaan (`MstProcedure.LabDiscipline`, `ProcedureName`) | Master data | Ya, sebagai jatuhan bagi pesanan lama | Tidak |
| Pengguna dan data SDM | Platform / SDM | **Tidak dibaca sama sekali** (`LAB-DEC-208`) | — |
| Tabel ringkasan Beranda, *snapshot* harian, atau *job* terjadwal | — | **Tidak ada** | **Tidak dibuat** (28.9) |

### 28.2 Jawaban empat bahan audit putaran 25

#### Bahan audit 1 — Sumber kesegeraan CITO

**Fakta di kode:**

| Tempat | Kapan terisi | Dibaca siapa hari ini |
|---|---|---|
| `LabOrder` | **Tidak punya kolom kesegeraan** — sengaja, `LAB-DEC-026` | — |
| `LabOrderedProcedure.Urgency` | Saat dokter/kiosk memesan lewat `POST /lab-orders/by-examinations` (`citoExaminations`) | Rincian pesanan (`orderedProcedures[].urgency`) |
| `LabExamination.Urgency` | Dibuat **selalu `Routine`** ketika wadah direncanakan (`LabSpecimenService.cs:249`); berubah hanya lewat *Tandai Cito* oleh dokter pemesan (`LabExaminationService.cs:394`) | Daftar pantau (`hasCito`, penyaring `onlyCito`), daftar kerja, pantau keterlambatan cito, antrean validasi, laporan TAT |

Daftar pantau sudah menurunkan CITO tingkat pesanan (`hasCito` = ada pemeriksaan bertanda cito), **tetapi hanya dari
`LabExamination`**. Akibatnya ada cacat as-is yang dicatat di 28.8.

**Rumus CITO pesanan bagi Beranda.** Sebuah pesanan dihitung CITO bila **salah satu** benar:

- (a) ada `LabOrderedProcedure` pada pesanan itu yang tidak dihapus, `OrderedStatus` bukan `Cancelled`, dan
  `Urgency = Cito`; **atau**
- (b) ada `LabExamination` pada pesanan itu yang tidak dihapus, `ExaminationStatus` bukan `Voided`/`Cancelled`, dan
  `Urgency = Cito`.

**Kenapa dua sumber.** Pukul 09.00 dokter memesan Kalium CITO dari poli. Sampai sampel diterima, pesanan itu hanya
punya `LabOrderedProcedure` — `LabExamination` belum ada. Bila Beranda hanya membaca (b) seperti daftar pantau, kartu
CITO pagi hari hampir selalu 0. Sumber (b) tetap perlu karena *Tandai Cito* sesudah wadah hanya mengubah
`LabExamination`, dan pesanan lama sebelum `BE-LAB-26` tidak punya `LabOrderedProcedure`.

**Batas rumus ini.** Bila dokter mencabut tanda cito sesudah wadah direncanakan, (a) masih bertanda cito sehingga
pesanan tetap terhitung CITO. Keadaan itu jarang dan arahnya aman (lebih baik terhitung cito daripada terlewat).
Rumus ini sengaja **tidak** dipakai daftar pantau sebelum 28.8 diputuskan.

#### Bahan audit 2 — Arti *hasil menunggu validasi*

**Sama persis dengan isi antrean validasi tahap *Menunggu Validasi*** (`GET /lab-worklists/validation-queue?stage=AwaitingValidation`,
`LabWorklistService.GetValidationQueueAsync`) **tanpa penyaring apa pun**:

| Syarat | Sumber di kode |
|---|---|
| Hasil berstatus *Final*: `FinalizedAt` terisi, `ValidatedAt` dan `ReleasedAt` kosong | `LabExaminationService.HasResultStatus(Final)` — rumus yang sama dengan `resultStatus` |
| Disiplin dapat divalidasi: **Patologi Klinik dan Mikrobiologi** — disiplin pesanan, jatuh ke katalog bagi pesanan lama | `LabReleasableDisciplines`; `VAL-126` |
| Hasil Mikrobiologi *Sementara* tidak ikut | 21.10 butir 4 |
| Pemeriksaan tidak `Voided`/`Cancelled`, tidak dihapus; pesanan tidak `Cancelled`, tidak dihapus | `VAL-127` |
| **Tanpa batas tanggal** — angka ini *backlog* saat ini, bukan kejadian hari ini | Antrean juga tanpa penyaring tanggal |

**Patologi Anatomi belum ikut**, karena PA belum punya tahap validasi (`S4e`). Begitu PA ditambahkan ke
`LabReleasableDisciplines`, angka Beranda ikut otomatis tanpa perubahan kontrak.

**Contoh.** Antrean Validasi memuat 7 baris tahap *Menunggu Validasi* (5 Kalium/Natrium PK, 2 kultur Mikro final). Satu
kultur lain masih *Sementara*. Kartu Beranda berbunyi **7**.

**Satu sumber, bukan salinan.** Kueri dasar antrean diangkat menjadi satu method bersama di `LabWorklistService`;
antrean dan Beranda sama-sama memakainya (28.4). Rumus yang disalin akan bercabang diam-diam.

#### Bahan audit 3 — Perluas `summary` atau endpoint baru

**Endpoint baru; `GET /lab-orders/summary` tidak berubah.**

| Pertimbangan | `summary` hari ini | Kebutuhan BR-140 |
|---|---|---|
| Waktu acuan | `CreateDateTime` | Waktu pesanan diminta (`RequestedAt`) |
| Rentang | Bebas, bawaan 30 hari | Hari ini WIB; tahun terpilih |
| Satuan | Pesanan | Pesanan **dan** pemeriksaan |
| Pemakai | Rekap Status di bagian bawah Beranda — **dipertahankan** (`LAB-DEC-204`) | Bagian atas Beranda |

Mengubah `summary` berarti mengubah arti rekap yang justru diputuskan dipertahankan. Tiga endpoint, bukan satu:

1. **`AC-300`** — galat satu bagian tidak boleh mengosongkan bagian lain;
2. mengganti tahun hanya memuat ulang bagian tahunan, bukan kartu hari ini dan tabel terbaru;
3. tabel terbaru membawa data pasien, sedangkan dua lainnya hanya angka — dipisah supaya batas privasinya jelas.

#### Bahan audit 4 — WIB dan UTC

| Hal | Aturan |
|---|---|
| Waktu acuan pesanan | `RequestedAt ?? CreateDateTime`. Kedua jalur pembuatan pesanan mengisi keduanya dengan nilai sama (`LabOrderService.cs:930`, `:1132`); jatuhan hanya untuk pesanan lama yang `RequestedAt`-nya kosong. Sama dengan urutan daftar pantau |
| *Hari ini* | `d = AppDateTimeHelper.OperationalDate()` (tanggal kalender Asia/Jakarta). Rentang UTC `[OperationalDateToUtc(d), OperationalDateToUtc(d + 1 hari))` — batas atas **eksklusif** |
| Tahun `Y` | `[OperationalDateToUtc(1 Jan Y), OperationalDateToUtc(1 Jan Y+1))` |
| Bulan | Waktu acuan diubah ke WIB lalu dikelompokkan per bulan **di memori**, bukan di SQL. Yang ditarik hanya satu kolom waktu untuk dua tahun. Alasannya sama dengan pantau keterlambatan cito: aritmetika tanggal di SQL berbeda bentuk antar-provider, termasuk harness InMemory |

**Contoh jebakan yang dicegah.** Pesanan diminta 2026-10-07 23.30 WIB tersimpan `2026-10-07T16:30:00Z`. Dengan rentang
WIB di atas ia masuk 7 Oktober, bukan 8 Oktober (`AC-295`). Pesanan 2026-10-08 06.30 WIB (`2026-10-07T23:30:00Z`) masuk
8 Oktober. Membandingkan tanggal UTC mentah akan membalik keduanya.

### 28.3 Aturan hitung setiap angka

| Angka (layar) | Ruas | Himpunan | Rumus |
|---|---|---|---|
| Pesanan hari ini | `todayOrderCount` | Pesanan tidak dihapus, waktu acuan hari ini WIB | Jumlah, **termasuk** *Dibatalkan* |
| Menunggu | `waitingOrderCount` | Sama | Status bukan `Completed` **dan** bukan `Cancelled` (`LAB-DEC-205`) |
| Selesai | `completedOrderCount` | Sama | Status `Completed` |
| Persentase selesai / Tingkat penyelesaian | `completionPercent` | Sama | `round(Selesai ÷ Pesanan hari ini × 100)`, bilangan bulat, pembulatan setengah ke atas; **0** bila Pesanan hari ini 0. Satu angka untuk kedua kartu — tidak dihitung dua kali |
| CITO | `citoOrderCount` | Sama | Pesanan yang lolos rumus 28.2 bahan 1; **termasuk** yang *Dibatalkan* (sejalan dengan *Pesanan hari ini*) |
| Total pesanan tercatat | `totalRecordedOrderCount` | Seluruh pesanan tidak dihapus, **sepanjang waktu** | Jumlah, termasuk *Dibatalkan* |
| Hasil menunggu validasi | `awaitingValidationCount` | 28.2 bahan 2 | Jumlah pemeriksaan |
| Pemeriksaan per disiplin | `disciplines[].examinationCount` | Pesanan tidak dihapus dan **tidak** `Cancelled`, waktu acuan di tahun terpilih | (i) `LabExamination` tidak dihapus, bukan `Voided`/`Cancelled`, **ditambah** (ii) `LabOrderedProcedure` tidak dihapus berstatus `Ordered` (belum masuk wadah). Permintaan `Fulfilled` sudah terwakili barisnya di (i) |
| Belum tergolong | `unclassifiedExaminationCount` | Sama | Pemeriksaan yang disiplin pesanan **dan** katalognya kosong |
| Jenis laboratorium | `activeDisciplineCount` | Sama | Banyaknya dari tiga disiplin yang `examinationCount`-nya > 0 (0–3); *belum tergolong* tidak dihitung |
| Tren bulanan | `monthlyOrders[]` | Pesanan tidak dihapus, status bukan `Cancelled` dan bukan `Draft` (`LAB-DEC-207`) | Jumlah per bulan WIB, tahun terpilih dan tahun sebelumnya; selalu 12 baris, bulan tanpa pesanan bernilai 0 |
| Pesanan terbaru | `recent-orders` | Pesanan tidak dihapus, **semua status** | 10 teratas urut waktu acuan terbaru, lalu `CreateDateTime` terbaru, lalu `Id` |

**Disiplin sebuah pemeriksaan** = disiplin pesanan, jatuh ke `MstProcedure.LabDiscipline` bila kosong — aturan yang sama
dengan `VAL-126` dan antrean validasi.

**Kenapa pesanan *Dibatalkan* keluar dari grafik.** Membatalkan pesanan **tidak** ikut membatalkan pemeriksaan maupun
permintaannya (dibuktikan: nol penulisan `LabExaminationStatus.Cancelled` di jalur pembatalan `LabOrderService`).
Tanpa syarat pesanan, pemeriksaan pesanan batal tetap terhitung.

**Contoh lengkap** (data tiruan, Rabu 2026-10-08 pukul 09.15 WIB):

| Fakta | Angka |
|---|---|
| 12 pesanan sejak 00.00 WIB: 3 *Selesai*, 1 *Dibatalkan*, 8 lainnya; 2 pesanan memuat permintaan CITO (satu belum ada wadah) | Pesanan hari ini **12**, Menunggu **8**, Selesai **3 (25%)**, CITO **2**, Tingkat penyelesaian **25%** |
| 4.812 pesanan sejak sistem dipakai | Total pesanan tercatat **4.812** |
| 7 baris di Antrean Validasi tahap *Menunggu Validasi* | Hasil menunggu validasi **7** |
| Tahun 2026: PK 1.240, Mikro 310, PA 95 pemeriksaan, 0 belum tergolong | Grafik tiga batang; Jenis laboratorium **3** |
| Mei 2026: 402 pesanan non-batal; Mei 2025: 361 | Titik Mei tahun terpilih di atas tahun sebelumnya |

### 28.4 Class diagram

```mermaid
classDiagram
    direction LR
    class LabOrderController {
        <<Diperbarui>>
        +GetDashboardToday() IActionResult
        +GetDashboardYearly(LabDashboardYearlyQuery) IActionResult
        +GetDashboardRecentOrders() IActionResult
    }
    class LabDashboardService {
        <<Baru>>
        +GetTodayAsync(asOf?) LabDashboardTodayResponse
        +GetYearlyAsync(year?, asOf?) LabDashboardYearlyResponse
        +GetRecentOrdersAsync() List~LabDashboardRecentOrderResponse~
        -WithCito(IQueryable~LabOrder~) IQueryable~LabOrder~
    }
    class LabWorklistService {
        <<Diperbarui>>
        +GetValidationQueueAsync(query) PagedResult
        +CountAwaitingValidationAsync() int
        -ValidationQueueSource(stage, disciplines) IQueryable~LabExamination~
    }
    class LabExaminationService {
        <<Sudah ada>>
        +HasResultStatus(status)$ Expression
    }
    class AppDateTimeHelper {
        <<Sudah ada>>
        +OperationalDate()$ DateTime
        +OperationalDateToUtc(date)$ DateTime
    }
    LabOrderController --> LabDashboardService
    LabDashboardService --> LabWorklistService : hitung menunggu validasi
    LabWorklistService --> LabExaminationService : rumus status hasil
    LabDashboardService --> AppDateTimeHelper : batas hari/tahun WIB
```

```mermaid
classDiagram
    direction LR
    class LabDashboardTodayResponse {
        <<Baru>>
        +string operationalDate
        +DateTime generatedAt
        +int todayOrderCount
        +int waitingOrderCount
        +int completedOrderCount
        +int completionPercent
        +int citoOrderCount
        +int totalRecordedOrderCount
        +int awaitingValidationCount
    }
    class LabDashboardYearlyResponse {
        <<Baru>>
        +int year
        +int previousYear
        +DateTime generatedAt
        +List~LabDashboardDisciplineCountResponse~ disciplines
        +int unclassifiedExaminationCount
        +int activeDisciplineCount
        +List~LabDashboardMonthlyOrderResponse~ monthlyOrders
    }
    class LabDashboardDisciplineCountResponse {
        <<Baru>>
        +string discipline
        +int examinationCount
    }
    class LabDashboardMonthlyOrderResponse {
        <<Baru>>
        +int month
        +int orderCount
        +int previousYearOrderCount
    }
    class LabDashboardRecentOrderResponse {
        <<Baru>>
        +Guid labOrderId
        +string orderNumber
        +string? medicalRecordNumber
        +string? patientName
        +List~string~ procedureNames
        +string? discipline
        +string orderStatus
        +DateTime requestedAt
    }
    LabDashboardYearlyResponse *-- LabDashboardDisciplineCountResponse
    LabDashboardYearlyResponse *-- LabDashboardMonthlyOrderResponse
```

### 28.5 Penjelasan setiap class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|:---:|
| `LabDashboardService` | **Baru** | `Areas/HealthServices/LaboratoryManagement/Services/LabDashboardService.cs` | Menghitung ketiga bagian Beranda (28.3). Seluruhnya `AsNoTracking`, proyeksi, tanpa menulis apa pun. Parameter `asOf` opsional hanya untuk uji (sama dengan `GetCitoOverdueAsync`) | `LabOrderController` | Tidak |
| `LabWorklistService` | **Diperbarui** | `.../Services/LabWorklistService.cs` | (1) Kueri dasar `GetValidationQueueAsync` — syarat `Where` sebelum `onlyCito`/pencarian — **diangkat** ke method privat `ValidationQueueSource(stage, disciplines)`; **perilaku antrean tidak berubah**. (2) Method baru `CountAwaitingValidationAsync()` = `ValidationQueueSource(AwaitingValidation, seluruh disiplin yang dapat dirilis).CountAsync()` | `LabDashboardService`; antrean validasi | Tidak |
| `LabOrderController` | **Diperbarui** | `.../Controllers/LabOrderController.cs` | Tiga action GET baru (28.6). Atribut sama dengan `GetSummary`: `[AccessAction("Read", "Read Lab Order", …)]`, `[AccessPermission("LabOrder", "Read")]`. Pemeriksaan `VAL-154` di action tahunan | HTTP | Tidak |
| `LabDashboardDtos.cs` | **Baru** | `.../DTOs/LabDashboardDtos.cs` | `LabDashboardYearlyQuery` (PagedQuery-sejenis, satu ruas `Year`), lima *Response* (28.4) | Controller, service | — |
| `LabExaminationService.HasResultStatus` | Sudah ada | `.../Services/LabExaminationService.cs:1744` | Dipakai ulang lewat antrean — **tidak** dipanggil langsung oleh Beranda | — | — |
| `LabReleasableDisciplines` | Sudah ada | `.../Constants/LabReleasableDisciplines.cs` | Disiplin yang dapat divalidasi — sumber angka *menunggu validasi* | — | — |
| `AppDateTimeHelper` | Sudah ada | `Helpers/AppDateTimeHelper.cs` | Batas hari dan tahun WIB | — | — |
| `Program.cs` | **Diperbarui** | `Program.cs` (dekat baris 411) | `builder.Services.AddScoped<LabDashboardService>();` | — | — |

**Jenis DTO:**

| Class | Jenis | Ruas |
|---|---|---|
| `LabDashboardYearlyQuery` | Query | `Year` (`int?`) |
| `LabDashboardTodayResponse` | Response | 28.4 |
| `LabDashboardYearlyResponse` | Response | 28.4 |
| `LabDashboardDisciplineCountResponse` | Response (butir) | `Discipline` (nama enum), `ExaminationCount` |
| `LabDashboardMonthlyOrderResponse` | Response (butir) | `Month` (1–12), `OrderCount`, `PreviousYearOrderCount` |
| `LabDashboardRecentOrderResponse` | Response (butir) | 28.4 |

**Enum:** nol enum baru. `LabDiscipline`, `LabOrderStatus`, `LabExaminationStatus`, `LabOrderedProcedureStatus`,
`LabExaminationUrgency`, dan `LabValidationQueueStage` dipakai apa adanya.

### 28.6 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Order")]` — base URL
`api/v1/health-services/laboratory-management/lab-orders`. Rincian request/response ada di `LAB-API-v1` `r44` bagian 39.

| Method | Path | Kegunaan | Hak akses | Kode | Status |
|---|---|---|---|---|---|
| `GET` | `/dashboard/today` | Empat kartu hari ini dan empat kartu fokus operasional (kecuali *Jenis laboratorium*) | `LabOrder : Read` | `200`, `401`, `403` | `Rencana (belum tersedia)` |
| `GET` | `/dashboard/yearly` | Grafik per disiplin, sebaran, *Jenis laboratorium*, tren bulanan | `LabOrder : Read` | `200`, `400`, `401`, `403`, `422` | `Rencana (belum tersedia)` |
| `GET` | `/dashboard/recent-orders` | 10 pesanan terakhir diminta | `LabOrder : Read` | `200`, `401`, `403` | `Rencana (belum tersedia)` |

Route detail memakai `{id:guid}`, sehingga segmen `dashboard/...` tidak bertabrakan dengan `GET /{id}`.

### 28.7 Arsitektur folder, status model, dan migration

```text
NewQuilvianSystemBackend/
├── Areas/HealthServices/LaboratoryManagement/
│   ├── Controllers/LabOrderController.cs      Diperbarui — tiga action GET
│   ├── DTOs/LabDashboardDtos.cs               Baru
│   └── Services/
│       ├── LabDashboardService.cs             Baru
│       └── LabWorklistService.cs              Diperbarui — kueri dasar antrean diangkat; CountAwaitingValidationAsync
└── Program.cs                                 Diperbarui — AddScoped<LabDashboardService>
```

| Hal | Isi |
|---|---|
| Model | **Nol** tabel baru, **nol** kolom baru, **nol** tabel diperbarui |
| Index | **Nol** index baru (`LAB-REQ-021` butir 10). `LabOrder` belum punya index pada `RequestedAt`/`CreateDateTime`; rumus `RequestedAt ?? CreateDateTime` tidak dapat memakai index biasa. Volume hari ini kecil; index ditambahkan sebagai task tersendiri bila pengukuran menunjukkan kueri tahunan > 1 detik |
| Migration | **Nol** |
| Data master awal | **Nol** — Beranda tidak membutuhkan master baru; tanpa data, setiap angka bernilai 0 dan layar tetap terbuka |
| Rollback | Kembalikan empat berkas di atas. Nol data perlu dipulihkan |
| Urutan rilis | Backend boleh lebih dulu — ketiga endpoint aditif dan tidak dipanggil frontend lama. Frontend Beranda baru membutuhkan backend ini |

### 28.8 Cacat as-is yang dicatat — CITO dari pemesanan hilang setelah wadah direncanakan (usulan `LAB-CONFLICT-019`)

> **Diputuskan 2026-10-09** (Amendment Pass putaran 28, `LAB-DEC-225`..`LAB-DEC-228`). Rancangan to-be ada di
> **bagian 29**; tabel di bawah dipertahankan sebagai catatan keadaan as-is.

| Cacat | Akibat | To-be |
|---|---|---|
| `LabSpecimenService.CreateExaminationsAsync` membuat `LabExamination.Urgency = Routine` **tanpa membaca** `LabOrderedProcedure.Urgency` (`LabSpecimenService.cs:249`). Tanda CITO yang dipilih dokter/kiosk lewat `citoExaminations` tidak pernah sampai ke pemeriksaan | Pesanan CITO dari pemesanan: **tidak** berlencana CITO di Daftar Pasien Lab (`hasCito` = `false`), **tidak** tersaring *Hanya cito*, tercetak **Routine** pada label (`lab-print-rules.js:95`), **tidak** didahulukan di Daftar Kerja, **tidak** masuk Pantau Keterlambatan Cito dan laporan TAT cito. Hanya rincian pesanan yang menampilkannya | **Belum diputuskan.** Usulan: salin `Urgency` dari permintaan ke pemeriksaan saat wadah direncanakan, disertai pengisian data lama bagi permintaan `Fulfilled` yang pemeriksaannya masih `Routine` tanpa `UrgencyMarkedAt`. Ini mengubah perilaku lima layar dan menyentuh keselamatan klinis (prioritas cito), sehingga **wajib** diputuskan pemilik modul lewat `/grill-me` Amendment Pass — **tidak** dikerjakan diam-diam di task Beranda |

**Beranda tidak tertahan cacat ini**: rumus 28.2 bahan 1 membaca kedua sumber, sehingga kartu CITO benar sebelum dan
sesudah cacat diperbaiki. Sesudah diperbaiki, rumus tetap sahih tanpa perubahan kontrak.

### 28.9 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Memperluas `GET /lab-orders/summary` | Mengubah arti rekap yang dipertahankan (`LAB-DEC-204`); acuan waktunya berbeda (28.2 bahan 3) |
| Satu endpoint Beranda gabungan | Melanggar `AC-300`; mengganti tahun memuat ulang semuanya |
| Kolom `IsCito`/`HasCito` pada `LabOrder` | Kesegeraan melekat pada pemeriksaan (`LAB-DEC-026`); kolom turunan menjadi sumber kebenaran kedua yang dapat basi |
| Tabel ringkasan harian atau *job* terjadwal | Angka dihitung saat dibaca — pola `S16a` (A7.5). Tabel ringkasan basi tanpa galat |
| Membaca data pengguna/SDM untuk *Petugas Laboratorium* | `LAB-DEC-208` — diganti *Hasil menunggu validasi* |
| Siaran SignalR perubahan pesanan | Ditunda `LAB-DEC-210` |
| Endpoint data pasien tersendiri untuk tabel terbaru | Nama dan No. RM dibaca dalam proyeksi yang sama, cara daftar pantau |
| Memakai rumus CITO baru di daftar pantau sekarang | Mengubah perilaku layar yang `approved` tanpa keputusan; menunggu 28.8 |
| Hitungan *Jenis laboratorium* berdasar master disiplin aktif | Diputuskan: disiplin yang **punya pemeriksaan** di tahun terpilih (BR-140 butir 3) |

### 28.10 Keamanan, privasi, pencatatan, dan uji

| Hal | Isi |
|---|---|
| Akses | Ketiga endpoint `LabOrder : Read` — nol aksi baru (`LAB-DEC-211`). Angka *menunggu validasi* tampil bagi pemegang `LabOrder : Read` walaupun antrean validasinya dijaga `LabWorklist : Read`; yang tampil **hanya angka**, tanpa pasien maupun hasil |
| Privasi | `today` dan `yearly` tanpa identitas pasien. `recent-orders` membawa nama dan No. RM — setara Daftar Pasien Lab dan rincian pesanan (`r38`) yang sudah terbuka bagi `LabOrder : Read`. **Tidak** membawa NIK, tanggal lahir, alamat, telepon, hasil, maupun harga |
| Pencatatan | GET — tidak dicatat ke log audit (konvensi). Nol kolom sensitif masuk logger |
| Observability | Galat tak terduga dibalas `500` lewat penanganan galat bawaan; tidak ada pesan galat yang memuat data pasien |
| Uji unit (harness InMemory) | Contoh 28.3 lengkap; batas WIB 23.30/06.30 (`AC-295`); CITO dari permintaan tanpa wadah dan dari *Tandai Cito*; pesanan batal keluar dari grafik dan tren; 12 bulan selalu ada; `VAL-154` (1999, tahun depan, kosong → tahun berjalan); `CountAwaitingValidationAsync` = `totalData` antrean pada data yang sama |
| Uji regresi | Antrean validasi: hasil, urutan, dan `totalData` sama sebelum dan sesudah pengangkatan kueri dasar |
| Uji HTTP devYoga (baca-saja) | Ketiga endpoint `200` dengan akun analis; akun tanpa `LabOrder : Read` → `403` (`AC-301`); angka *menunggu validasi* = `totalData` antrean |

**Butir yang diminta persetujuannya:** [`LAB-REQ-021`](approval-requests/2026-10-08-permintaan-kontrak-beranda.md) bagian 3.

### 28.11 Traceability bagian 28

| Rancangan | Keputusan | AC |
|---|---|---|
| Susunan Beranda; tiga endpoint terpisah | `LAB-DEC-204`, `LAB-FE-035` | `AC-294`, `AC-300` |
| Hari ini WIB, Menunggu tanpa batal, CITO dua sumber | `LAB-DEC-205` | `AC-295` |
| Hasil menunggu validasi = antrean | `LAB-DEC-208` | `AC-296` |
| Pemeriksaan per disiplin tahun terpilih | `LAB-DEC-206` | `AC-297` |
| Tren pesanan non-batal per bulan | `LAB-DEC-207` | `AC-298` |
| 10 pesanan terbaru | `LAB-DEC-209` | `AC-299` |
| Waktu muat, tanpa realtime | `LAB-DEC-210` | `AC-300` |
| `LabOrder : Read` | `LAB-DEC-211` | `AC-301` |

## 29. Rancangan 2026-10-09 — CITO dari pemesanan sampai ke pemeriksaan (putaran 28, `LAB-CONFLICT-019`)

> **Diimplementasikan 2026-10-09 di working tree** (`BE-LAB-94` ⚠ — `LabSpecimenService.cs` dan migration
> `20261009100000_BackfillLabExaminationUrgencyFromOrderedProcedure`), belum di-commit dan belum diterapkan ke DB.
>
> **Status: kontrak `approved` 2026-10-09** — `LAB-API-v1` `r45` disetujui Yoga Aji Pratama, pemilik modul
> (*"setuju keenam butir"*), lewat [`LAB-REQ-022`](approval-requests/2026-10-09-permintaan-kontrak-cito-wadah.md), **termasuk
> butir 4** (29.6). Rancangan ini **mendahului** implementasi; kode belum diubah.

### 29.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-225`..`LAB-DEC-228` — `approved` 2026-10-09; `AC-318`..`AC-322` |
| Decision log | revision **93** (Amendment Pass putaran 28), F28-1..F28-8 |
| Capability map | revision **8** — diaudit pada BE `f4e79c4e`/FE `f6f23352e`, **berpotensi basi**. Rancangan ini tidak bergantung padanya: seluruh fakta dibaca langsung dari source pada SHA di bawah |
| Arsitektur domain | `LAB-DA-001` — **tidak dirancang ulang.** Nol konsep, relasi, maupun status baru. Kesegeraan tetap melekat pada pemeriksaan (`LAB-DEC-026`) |
| Backend SHA | `e6c0e451` (branch `yoga`), working tree bersih kecuali dokumen putaran 28 |
| Frontend SHA | `8f3d74d18` (branch `YogaV2`), bersih |
| Kontrak as-is | `LAB-API-v1` `r44`, `LAB-STATE-v1` `r10`, `LAB-VAL-v1` `r20`, `LAB-PERM-v1` revision 16, `LAB-INT-v1` `r6` — `approved` |
| Kontrak yang berubah | **Hanya** `LAB-API-v1` → `r45` (catatan perilaku, bagian 40). STATE, VAL, PERM, INT **tidak berubah** |

### 29.1 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai di sini | Dibuat ulang? |
|---|---|:---:|:---:|
| Permintaan pemeriksaan (`LabOrderedProcedure.Urgency`, `FulfilledExaminationId`) | Laboratorium | Ya, **dibaca** saat wadah direncanakan; dibaca perbaikan data lama | Tidak |
| Pemeriksaan (`LabExamination.Urgency`, `UrgencyMarkedAt`, `UrgencyMarkedByUserId`, `Version`) | Laboratorium | Ya, **ditulis** saat dibuat dan oleh perbaikan data lama | Tidak |
| Wadah (`LabSpecimen.SupersededSpecimenId`) | Laboratorium | Ya, dibaca — menautkan wadah pengganti ke wadah yang digantikan | Tidak |
| Riwayat transisi (`LabTransitionHistory`) | Laboratorium | Ya, **ditulis** perbaikan data lama — aksi yang sudah ada `Examination.SetUrgency` | Tidak |
| Pemesanan dokter/kiosk (`citoExaminations`) | Laboratorium (kontrak pemesanan `r7`) | Tidak disentuh — sumber `LabOrderedProcedure.Urgency` | Tidak |

### 29.2 Aturan kesegeraan saat pemeriksaan dibuat

| Jalur | Endpoint pemicu | Kesegeraan pemeriksaan baru | Penanda | Keputusan |
|---|---|---|---|---|
| **Wadah pertama** direncanakan | `POST /lab-specimens/by-order/{labOrderId}` | `Urgency` permintaan yang dipenuhinya — dicocokkan per `ProcedureId` di antara permintaan pesanan itu yang tidak `Cancelled` dan tidak terhapus. Tidak ada permintaan yang cocok (pesanan lama) → `Routine` | **Kosong** | `LAB-DEC-226` |
| **Wadah pengganti** (ambil ulang) | `POST /lab-specimens/{id}/request-recollection` | `Urgency` **terakhir** pemeriksaan yang digantikan (prosedur yang sama di wadah lama) | **Disalin** dari pemeriksaan yang digantikan (`UrgencyMarkedAt`, `UrgencyMarkedByUserId`) | `LAB-DEC-227` |
| Pemeriksaan ditambah manual ke wadah | `POST /lab-examinations/by-order/{labOrderId}` | `Routine` — **tidak berubah** | Kosong | 29.8 |
| *Tandai Cito* / pencabutan | `PUT /lab-examinations/{id}/urgency` | Pilihan dokter — **tidak berubah** (`VAL-03`, `VAL-04`) | Dokter dan waktunya | Di luar scope (`LAB-DEC-225`) |

**Kenapa penanda dikosongkan pada wadah pertama.** `urgencyMarkedAt` hari ini hanya terisi oleh *Tandai Cito*.
Mengisinya dengan dokter pemesan akan membuat pesanan kiosk tercatat seolah ditandai akun kiosk, dan tanda dari
pemesanan tak lagi bisa dibedakan dari tanda susulan. Asal CITO tetap terlacak: permintaan menunjuk pemeriksaannya
lewat `FulfilledExaminationId` (F28-7).

**Kenapa wadah pengganti tidak membaca permintaan.** Sesudah wadah pertama dibuat, dokter boleh menandai atau
mencabut cito. Keadaan terakhir pemeriksaan adalah keputusan klinis terbaru; membaca permintaan akan menghapus
keputusan itu setiap kali pasien ditusuk ulang.

**Contoh.**

| Keadaan sebelum | Peristiwa | Hasil |
|---|---|---|
| Permintaan Hemoglobin `Cito`, Leukosit `Routine` | Analis merencanakan wadah | Hemoglobin `Cito` (penanda kosong), Leukosit `Routine` |
| Hemoglobin `Cito` (penanda kosong); Leukosit ditandai `Cito` oleh dr. Arif pukul 13.20 | Sampel ditolak, diambil ulang | Pengganti: Hemoglobin `Cito` (kosong), Leukosit `Cito` (dr. Arif, 13.20) |
| Hemoglobin dicabut menjadi `Routine` oleh dr. Arif pukul 14.00 | Sampel diambil ulang lagi | Pengganti: Hemoglobin `Routine` (dr. Arif, 14.00) |
| Pesanan lama tanpa baris permintaan | Analis merencanakan wadah | Semua `Routine` — sama seperti hari ini (`AC-322`) |

### 29.3 Class diagram

```mermaid
classDiagram
    direction LR
    class LabSpecimenService {
        +PlanAsync(labOrderId, request) Diperbarui
        +RequestRecollectionAsync(id, request) Diperbarui
        -CreateExaminationsAsync(order, specimen, rencana, actor, now) Diperbarui
        -MarkOrderedProceduresFulfilledAsync(order, dibuat, actor, now) Sudah ada
    }
    class LabExaminationPlan {
        <<record, Baru, private>>
        MstProcedure Procedure
        LabExaminationUrgency Urgency
        DateTime? UrgencyMarkedAt
        Guid? UrgencyMarkedByUserId
    }
    class LabOrderedProcedure {
        <<Sudah ada>>
        Guid ProcedureId
        LabExaminationUrgency Urgency
        LabOrderedProcedureStatus OrderedStatus
        Guid? FulfilledExaminationId
    }
    class LabExamination {
        <<Sudah ada>>
        LabExaminationUrgency Urgency
        DateTime? UrgencyMarkedAt
        Guid? UrgencyMarkedByUserId
        int Version
    }
    LabSpecimenService ..> LabExaminationPlan : menyusun
    LabSpecimenService ..> LabOrderedProcedure : membaca Urgency (wadah pertama)
    LabSpecimenService ..> LabExamination : membaca keadaan terakhir (pengganti), menulis baru
    LabOrderedProcedure --> LabExamination : FulfilledExaminationId
```

### 29.4 Penjelasan setiap class

| Class | Status | Lokasi file | Perubahan |
|---|---|---|---|
| `LabSpecimenService.CreateExaminationsAsync` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Services/LabSpecimenService.cs` | Menerima daftar rencana (prosedur + kesegeraan + penanda), bukan daftar prosedur saja. Membuka transaksi: **tidak** — tetap di dalam transaksi pemanggil. Penandaan `Fulfilled` sesudahnya tidak berubah |
| `LabSpecimenService.PlanAsync` | **Diperbarui** | Sama | Sebelum memanggil `CreateExaminationsAsync`, membaca permintaan pesanan (`LabOrderedProcedures`, bukan `Cancelled`, bukan terhapus) dan memetakan `ProcedureId → Urgency`. Satu kueri tambahan per rencana wadah; penjagaan `VAL-68`/`VAL-69` sudah membaca tabel yang sama — boleh dipakai bersama |
| `LabSpecimenService.RequestRecollectionAsync` | **Diperbarui** | Sama | Kueri `pemeriksaanLama` yang sudah ada kini ikut membawa `Urgency`, `UrgencyMarkedAt`, `UrgencyMarkedByUserId` ke rencana. Nol kueri tambahan |
| `LabExaminationPlan` | **Baru** (record privat) | Di dalam `LabSpecimenService.cs` | Pembawa rencana satu pemeriksaan. Tidak keluar dari service — **bukan** DTO dan tidak terlihat di API |
| `LabExaminationService` | Sudah ada | `.../Services/LabExaminationService.cs` | **Tidak berubah** — `AddAsync` tetap `Routine`; `SetUrgencyAsync` tetap |
| `LabSpecimenController` | Sudah ada | `.../Controllers/LabSpecimenController.cs` | Tidak berubah — atribut `[AccessPermission("LabSpecimen", "Plan")]` dan `[AccessPermission("LabSpecimen", "Accept")]` tetap |
| `LabExaminationResponse` | Sudah ada | `.../DTOs/LabExaminationDtos.cs` | Tidak berubah — `urgency`, `urgencyMarkedAt`, `urgencyMarkedByUserName` sudah ada |
| Migration `BackfillLabExaminationUrgencyFromOrderedProcedure` | **Baru** | `Migrations/<timestamp>_BackfillLabExaminationUrgencyFromOrderedProcedure.cs` | Data saja, tanpa perubahan skema (29.6) |

### 29.5 Arsitektur folder

```text
NewQuilvianSystemBackend/
├── Areas/HealthServices/LaboratoryManagement/
│   ├── Services/LabSpecimenService.cs        Diperbarui — PlanAsync, RequestRecollectionAsync, CreateExaminationsAsync
│   ├── Services/LabExaminationService.cs     Sudah ada — tidak berubah
│   ├── Controllers/LabSpecimenController.cs  Sudah ada — tidak berubah
│   └── DTOs/LabExaminationDtos.cs            Sudah ada — tidak berubah
└── Migrations/
    └── <timestamp>_BackfillLabExaminationUrgencyFromOrderedProcedure.cs   Baru — data saja

QuilvianSystemFrontendDev/   — nol berkas berubah (29.7)
```

### 29.6 Status model, migration, dan perbaikan data lama

**Model:** nol tabel, nol kolom, nol index, nol enum baru. `ApplicationDbContextModelSnapshot` **tidak berubah** —
migration hanya berisi SQL.

**Migration `BackfillLabExaminationUrgencyFromOrderedProcedure`** — mengikuti pola
`20260921032943_BackfillEmergencyDoctorAssignment` (penanda yang dapat dikenali, `Down` hanya membalik baris
berpenanda).

| Butir | Isi |
|---|---|
| Urutan | Sesudah kode 29.4 dirilis atau bersamaan — urutannya tidak penting, karena kode baru tidak bergantung pada data lama dan data lama tidak bergantung pada kode baru |
| Tanpa downtime | **Ya.** Dua pernyataan dalam satu transaksi migration; menyentuh hanya baris yang memenuhi predikat (dev: 0) |
| Predikat (`LAB-DEC-228`) | Permintaan `Urgency = Cito` (2), `OrderedStatus = Fulfilled` (2), tidak terhapus; pemeriksaan tertaut (`FulfilledExaminationId`) `Urgency = Routine` (1), `UrgencyMarkedAt IS NULL`, `ExaminationStatus` bukan `Voided` (3)/`Cancelled` (4), tidak terhapus; pesanan `OrderStatus` bukan `Completed` (5)/`Cancelled` (8) |
| Langkah 1 | `INSERT` satu baris `LabTransitionHistory` per pemeriksaan: `Scope = LabExamination` (3), `Action = 'Examination.SetUrgency'`, `FromStatus = 'Routine'`, `ToStatus = 'Cito'`, **`ReasonCode = 'LAB-CONFLICT-019'`**, `ReasonNote = 'Perbaikan data: CITO dari pemesanan'`, `ActorUserId = Guid.Empty`, `OccurredAt = NOW()`, `CorrelationId = LabOrderId`, `EncounterId` dari pesanan, `Id = gen_random_uuid()`; kolom `IdentityModel` diisi seperti preseden (`CreateBy` dkk. `Guid.Empty`) |
| Langkah 2 | `UPDATE LabExamination SET Urgency = 2, Version = Version + 1, UpdateDateTime = NOW(), UpdateBy = Guid.Empty` dengan predikat yang sama. **Penanda tetap kosong** |
| Idempoten | Ya — sesudah langkah 2 predikat `Urgency = Routine` tidak lagi terpenuhi; jalan kedua menyisipkan dan mengubah 0 baris (`AC-321`) |
| `Version` dinaikkan | Ya — `Version` adalah token konkurensi. Layar yang sedang membuka pemeriksaan itu menerima `409` sekali saat menyimpan, lalu memuat ulang. Lebih aman daripada menimpa diam-diam (butir 5 `LAB-REQ-022`) |
| `Down` | Pemeriksaan yang punya riwayat `ReasonCode = 'LAB-CONFLICT-019'` **dan** masih `Cito` dengan penanda kosong → kembali `Routine`, `Version + 1`; lalu hapus riwayat berpenanda itu. Pemeriksaan yang sesudahnya ditandai/dicabut dokter (penanda terisi) tidak disentuh |
| Hitung kering | Kueri `SELECT count(*)` dengan predikat yang sama, dijalankan baca-saja **sebelum** `database update` di setiap lingkungan. Dev 2026-10-09: **0** |

> **Langkah 3 — perluasan `LAB-REQ-022` butir 4, disetujui 2026-10-09.** Pemeriksaan di wadah pengganti yang
> kehilangan CITO dari pemeriksaan yang digantikannya (cacat kedua, F28-3) ikut dipulihkan. Predikat: wadah
> pengganti (`SupersededSpecimenId` terisi) → pemeriksaan pengganti `Routine` berpenanda kosong, bukan *Gugur*/
> *Dibatalkan*, pesanan bukan *Selesai*/*Dibatalkan*; pemeriksaan **prosedur yang sama** di wadah yang digantikan
> `Cito`. Pengganti mewarisi `Urgency` **dan penanda** pemeriksaan yang digantikan (sama dengan `LAB-DEC-227`), satu
> baris riwayat berpenanda yang sama, `Version + 1`. Dijalankan **sesudah** langkah 1–2, sehingga pemeriksaan yang
> sudah dipulihkan lewat permintaan tidak tersentuh dua kali. **Penggantian berantai** (A → B → C): pemeriksaan
> perantara B sudah *Gugur* sehingga tidak pernah dipulihkan; karena itu sumber kesegeraan C dicari **mundur sepanjang
> rantai** `SupersededSpecimenId` (CTE rekursif, prosedur yang sama) sampai pemeriksaan pertama yang `Cito` atau
> berpenanda terisi. Pemeriksaan perantara tidak diubah. `Down` membalik baris berpenanda — termasuk mengosongkan
> penanda yang disalin. Hitung kering dev 2026-10-09: 1 wadah pengganti, **0** pemeriksaan.

**Data master:** tidak ada.

**Rollback kode:** kembalikan `LabSpecimenService.cs`. Pemeriksaan yang sudah lahir `Cito` sesudah rilis **tetap
Cito** — itu keadaan yang benar menurut permintaannya, dan dokter dapat mencabutnya lewat *Tandai Cito*.

### 29.7 Frontend

**Nol berkas berubah.** Kelima layar membaca `LabExamination.Urgency` dari jawaban yang sudah ada (F28-6):

| Layar | Yang berubah bagi petugas | Kewenangan |
|---|---|---|
| Daftar Pasien Lab (PK, PA, Mikro) | Lencana CITO dan saringan *Hanya cito* kini memuat pesanan CITO dari pemesanan | `LAB-DEC-226` |
| Label cetak | Tabung tercetak CITO | Sama |
| Daftar Kerja | Pemeriksaan CITO dari pemesanan naik ke atas (`LAB-FE-006`) | Sama |
| Pantau Keterlambatan Cito | Ikut terpantau sesudah wadah *Layak* | Sama |
| Laporan operasional TAT | Terhitung sebagai cito | Sama |
| Rincian pesanan | Kolom Kesegeraan menampilkan lencana *Cito* dengan waktu `-` di bawahnya (penanda kosong) | `lab-order-detail-view.jsx:165-181` sudah menangani nilai kosong lewat `formatDateTime` → `-`; nol galat. Mengganti `-` dengan teks seperti *"dari pemesanan"* **opsional**, `DEV_DISCRETION`, bukan syarat rilis |

**Urutan rilis:** backend saja. Tidak ada ketergantungan frontend.

### 29.8 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Kolom baru *asal kesegeraan* (`UrgencySource`) pada pemeriksaan | Asal sudah dapat ditelusuri lewat `FulfilledExaminationId` dan riwayat; kolom baru menuntut migration skema tanpa kebutuhan baca |
| Mengisi penanda dengan dokter pemesan | Ditolak pemilik modul (Q3 putaran 28) |
| Mengubah layar agar membaca dua sumber seperti Beranda | Ditolak pemilik modul (Q1 putaran 28); lima layar dan label cetak harus diubah satu per satu |
| Menautkan `POST /lab-examinations/by-order/{labOrderId}` (tambah manual) ke permintaan | Jalur ini tidak bertaut ke permintaan dan tidak menandai `Fulfilled` hari ini; mengubahnya di luar `LAB-DEC-225`. Pemeriksaan tambahan tetap `Routine` — dokter memakai *Tandai Cito* |
| Memperbaiki pesanan yang sudah *Selesai*/*Dibatalkan* | Ditolak pemilik modul (Q4); sejalan `VAL-04` |
| Satu aksi riwayat baru (`Examination.InheritUrgency`) | Perpindahannya sama dengan *Tandai Cito* (`Routine → Cito`), jadi aksi yang sudah ada `Examination.SetUrgency` dipakai ulang; pembeda cukup `ReasonCode` dan pelaku sistem. Tidak ada layar frontend yang menafsirkan nama aksi riwayat pemeriksaan hari ini |
| Perbaikan data lewat endpoint admin | Tidak ada pemakaian berulang; migration memberi `Down` dan jejak `__EFMigrationsHistory` |

### 29.9 Keamanan, privasi, pencatatan, dan uji

| Hal | Aturan |
|---|---|
| Izin | Tidak berubah — kesegeraan diwarisi di dalam aksi yang sudah dijaga `LabSpecimen : Plan` dan `LabSpecimen : Accept` |
| Privasi | Nol data pasien baru; log tidak menulis isi pemeriksaan |
| Pencatatan | Wadah pertama dan pengganti **tidak** menambah baris riwayat kesegeraan — pemeriksaannya lahir, tidak berpindah. Perbaikan data lama menambah satu baris per pemeriksaan |
| Observabilitas | Migration mencetak jumlah baris lewat `RAISE NOTICE` (opsional, `DEV_DISCRETION`) |

| Lapis | Yang diuji | AC |
|---|---|---|
| Unit backend (harness InMemory) | Wadah pertama: permintaan `Cito`/`Routine` → pemeriksaan sesuai, penanda kosong; pesanan tanpa permintaan → `Routine` | `AC-318`, `AC-322` |
| Unit backend | Ambil ulang: `Cito` dari pemesanan, `Cito` dari *Tandai Cito* (penanda tersalin), cito dicabut (→ `Routine` berpenanda) | `AC-320` |
| SQL migration (PostgreSQL uji, bukan DB bersama) | Predikat, satu baris riwayat, `Version + 1`, jalan kedua 0 baris, `Down` membalik hanya baris berpenanda | `AC-321` |
| HTTP devYoga | Rencana wadah pada pesanan uji ber-CITO → `GET /lab-examinations/by-order/{id}` `urgency = Cito`; daftar pantau `hasCito = true`; kartu CITO Beranda tetap sama | `AC-318`, `AC-322` |
| Peramban | Lencana, saringan *Hanya cito*, label cetak, Daftar Kerja, Pantau Keterlambatan | `AC-318`, `AC-319` |

Pesanan uji ber-CITO dari pemesanan belum ada di dev (F28-8) — butuh izin tulis pemilik modul.

### 29.10 Traceability bagian 29

| Perubahan | Keputusan | Kontrak | AC |
|---|---|---|---|
| Wadah pertama mewarisi kesegeraan permintaan, penanda kosong | `LAB-DEC-226` | `r45` 40.2 | `AC-318`, `AC-319`, `AC-322` |
| Wadah pengganti mewarisi keadaan terakhir beserta penanda | `LAB-DEC-227` | `r45` 40.3 | `AC-320` |
| Perbaikan data lama | `LAB-DEC-228` | `r45` 40.4 | `AC-321` |
| Batas scope | `LAB-DEC-225` | — | — |

## 30. Rancangan 2026-10-09 (kedua) — Rencana ulang sesudah wadah dibatalkan (putaran 29, temuan T1)

> **Status: kontrak `approved` 2026-10-09** — `LAB-API-v1` `r46` disetujui Yoga Aji Pratama lewat
> [`LAB-REQ-023`](approval-requests/2026-10-09-permintaan-kontrak-rencana-ulang.md) (*"setuju kelima butir"*). **Diimplementasikan 2026-10-09** — `BE-LAB-95` ✅ (working tree, belum di-commit).

### 30.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Keputusan | `LAB-DEC-229` — `approved` 2026-10-09; `AC-323`..`AC-325` |
| Decision log | revision **94** (Amendment Pass putaran 29), F29-1, F29-2 |
| Dasar | Bagian 29 (`BE-LAB-94` ⚠ di working tree) — rancangan ini **memperluas** 29.2, bukan menggantinya |
| Backend SHA | `e6c0e451` + working tree `BE-LAB-94` |
| Kontrak yang berubah | **Hanya** `LAB-API-v1` → `r46` (bagian 41, catatan perilaku). Nol tabel, kolom, endpoint, izin, migration |

### 30.1 Aturan kesegeraan saat pemeriksaan dibuat — sesudah amandemen

Satu aturan untuk **ketiga** jalur yang membuat pemeriksaan bersama wadah:

| Langkah | Pemeriksaan | Hasil |
|---:|---|---|
| 1 | Cari **pemeriksaan pendahulu**: pemeriksaan terakhir (`CreateDateTime` terbaru) pada pesanan dan prosedur yang sama, tidak terhapus. Untuk ambil ulang, pendahulunya adalah pemeriksaan di wadah yang digantikan (sudah seperti `BE-LAB-94`) | — |
| 2 | Pendahulu ada **dan berpenanda** (`UrgencyMarkedAt` terisi — dokter pernah memutuskan lewat *Tandai Cito*) | Salin `Urgency` **dan** penandanya |
| 3 | Selain itu — tanpa pendahulu, **atau** pendahulu tanpa penanda | Kesegeraan permintaan (`LAB-DEC-226`); tanpa permintaan → `Routine`; penanda kosong |

**Kenapa langkah 2 menuntut penanda** (butir 2 `LAB-REQ-023`). Pemeriksaan tanpa penanda tidak membawa keputusan dokter apa
pun — kesegeraannya hanya turunan permintaan. Membaca permintaan langsung memberi hasil yang **sama** untuk pemeriksaan
sesudah `BE-LAB-94`, dan hasil yang **benar** untuk pemeriksaan sebelum `BE-LAB-94` yang terlanjur `Routine` karena cacat
(F29-2). Menyalinnya mentah akan menghidupkan kembali cacat itu setiap kali wadah dibatalkan atau sampel diambil ulang.

| Jalur | Pendahulu | Sebelum amandemen (`r45`) | Sesudah (`r46`) |
|---|---|---|---|
| Wadah pertama | Tidak ada | Permintaan | Permintaan — **tidak berubah** |
| Rencana ulang sesudah wadah dibatalkan | Pemeriksaan di wadah yang dibatalkan | Permintaan | **Langkah 2/3** |
| Ambil ulang | Pemeriksaan di wadah yang digantikan | Salin mentah | **Langkah 2/3** — sama untuk data baru; benar untuk data lama (butir 3) |

**Contoh.**

| Pendahulu | Permintaan | Hasil |
|---|---|---|
| Leukosit `Cito`, penanda dr. Arif 13.20 (wadah dibatalkan) | `Routine` | `Cito`, penanda dr. Arif 13.20 (`AC-323`) |
| Hemoglobin `Routine`, penanda pencabutan dr. Arif 14.00 | `Cito` | `Routine`, penanda pencabutan (`AC-324`) |
| Hemoglobin `Routine`, penanda kosong (lahir sebelum `BE-LAB-94`) | `Cito` | `Cito`, penanda kosong (`AC-325`) |
| Tidak ada | `Cito` | `Cito`, penanda kosong |

### 30.2 Class yang terlibat

| Class | Status | Lokasi file | Perubahan |
|---|---|---|---|
| `LabSpecimenService.PlanAsync` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Services/LabSpecimenService.cs` | Sesudah `ResolveOrderedUrgencyAsync`, membaca pendahulu berpenanda per prosedur: satu kueri proyeksi atas `LabExaminations` pesanan itu (`ProcedureId`, `CreateDateTime`, `Urgency`, `UrgencyMarkedAt`, `UrgencyMarkedByUserId`), pilih yang terbaru per prosedur, pakai hanya bila berpenanda |
| `LabSpecimenService.RequestRecollectionAsync` | **Diperbarui** | Sama | Pemeriksaan lama **berpenanda** → salin (tidak berubah); **tanpa penanda** → kesegeraan permintaan (memakai `ResolveOrderedUrgencyAsync` yang sudah ada) |
| `LabExaminationPlan`, `CreateExaminationsAsync` | Sudah ada (`BE-LAB-94`) | Sama | Tidak berubah |

Nol migration: migration `BE-LAB-94` tidak diubah (butir 4).

### 30.3 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Pendahulu dibatasi pada wadah berstatus `Cancelled` saja | `VAL-69` sudah menjamin rencana ulang hanya terjadi bila pemeriksaan sebelumnya tidak lagi hidup; pemeriksaan terakhir pesanan + prosedur sudah tepat sasaran tanpa penyaring tambahan |
| Memperluas migration ke wadah yang dibatalkan sebelum rilis | Pemeriksaan di wadah yang dibatalkan tidak dikerjakan; rencana ulang sesudah rilis sudah memakai aturan baru (butir 4) |
| Riwayat baru saat pemeriksaan lahir | Sama dengan 29.9 — pemeriksaan lahir, tidak berpindah |

### 30.4 Uji

| Lapis | Yang diuji | AC |
|---|---|---|
| Harness InMemory | Rencana ulang: pendahulu `Cito` berpenanda → salin; pencabutan berpenanda → `Routine` berpenanda; pendahulu tanpa penanda + permintaan `Cito` → `Cito` kosong; tanpa pendahulu → permintaan | `AC-323`..`AC-325` |
| Harness InMemory | Ambil ulang: regresi 18 uji `BE-LAB-94` + pemeriksaan lama tanpa penanda (Routine lama, permintaan Cito) → `Cito` | butir 3 |

## 31. Pencatatan susulan 2026-10-14 — Ruas baca v1: kolom tabel (`r47`) dan kartu halaman hasil (`r48`)

**Kontrak** `LAB-API-v1` `r47` (bagian 42, `approved` 2026-10-09 lewat `LAB-REQ-024`) dan `r48` (bagian 43, `approved` susulan
2026-10-14 lewat `LAB-REQ-025`). **Nol tabel, nol kolom, nol migration, nol endpoint, nol izin.** Kodenya sudah ada lebih dulu
(BE `36422a4d`, 2026-10-13). Bagian ini mencatat rancangannya sesudah kode, tanpa mengubah kode.

### 31.1 Yang dibaca

| Respons | Ruas | Sumber | Jalur |
|---|---|---|---|
| `LabMonitoringItemResponse` (`r47`) | `patientEmail`, `clinicName`, `serviceUnitName`, `payerName`, `requestedByName`, `firstCollectedAt`, `firstExaminedAt`, `orderedProcedures` | `MstPatient`, kunjungan, `RegPatientEncounterGuarantor`, pengguna peminta, `LabSpecimen.CollectedAt`, `LabExamination.ExaminedAt`, `LabOrderedProcedure` | `LabMonitoringService`, ketiga daftar pantau |
| `LabOrderDetailResponse` (`r48`) | `clinicName`, `roomName`, `patientClassName`, `paymentType`, `payerName`, `referringDoctorName`, `firstCollectedAt`, `firstExaminedAt` | Navigasi `Encounter` dan tiga sub-query satu baris | `LabOrderService.GetDetailAsync` saja |
| `LabExaminationResultFormResponse` (`r48`) | `resultEnteredByName` | Nama `ResultEnteredByUserId`, ikut kueri nama berkelompok `BE-LAB-76` | `LabExaminationService` |

### 31.2 Aturan rancangan

| Aturan | Isi |
|---|---|
| Satu order terbaca sama di semua layar | `payerName`, `firstCollectedAt`, dan `firstExaminedAt` memakai sumber dan urutan yang sama pada daftar pantau dan rincian order |
| `orderedProcedures` dari permintaan | Dibaca dari `LabOrderedProcedure`, bukan `LabExamination`, supaya pesanan tanpa wadah tetap memuat daftar pemeriksaannya |
| Dokter Perujuk / DPJP | Dokter internal kunjungan lebih dulu; dokter perujuk luar bila kosong |
| Kinerja | Tanpa kueri per baris: daftar pantau memakai sub-query di dalam proyeksi, jalur hasil memakai kueri nama yang sudah ada |

### 31.3 Bukti

HTTP baca-saja 2026-10-14 dengan akun asli dr. Bima dan Gilang terhadap devYoga: `r47` lolos pada tiga disiplin, `r48` 8/8 ruas
pada empat pesanan, dan `resultEnteredByName` terisi. Rinciannya ada di `testing/acceptance-test-matrix.md`, amandemen 2026-10-14.

## 32. Rancangan 2026-10-20 — `S16b-1` Laporan Pembatalan dan `S16b-2` Statistik Pesanan

Bagian ini menurunkan `LAB-DA-001` **revision 11 bagian A8** dan **memperluas bagian 23** (`S16a`) — pola yang
sama, tidak dirancang ulang. Arsitektur domain sudah menetapkan bahwa kedua laporan adalah **pandangan baca** tanpa
konsep tersimpan. Yang dirancang di sini adalah permukaannya: **dua controller** (satu per laporan, karena izinnya
tersendiri), **dua service laporan**, **satu tempat bersama** bagi definisi hitung Beranda (`INV-59`), **satu penulis
`.xlsx`**, **satu penjaga alasan** pada dua jalur batal yang sudah ada, dan **satu index**.

### 32.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — dokumen arsitektur. **Keempat kontraknya dan keenam butir 32.10 disetujui 2026-10-20** |
| Masukan | `00-interview-decisions.md` **revisi 115** (`LAB-DEC-230`..`LAB-DEC-249`, BR-142..BR-156); `LAB-RCG-001` **revision 13** bagian 0H; `LAB-DA-001` **revision 11** bagian A8; capability map **revision 9** (`CAP-P30-01`..`17`) |
| SHA | Backend **`4d3e4f98`** (branch `yoga`), frontend **`7fb1e1d3e`** (branch `YogaV2`) — sama dengan arsitektur domain dan capability map; nol impact scan tambahan |
| Gerbang | Requirement `READY_FOR_DOMAIN_DESIGN` (0H.6); arsitektur `DOMAIN_ARCHITECTURE_READY` (A8.14) — keduanya bagi `S16b-1` dan `S16b-2`, masing-masing independen |
| Yang dirancang | Laporan Pembatalan Order & Pemeriksaan (BR-151); Statistik Pesanan Laboratorium (BR-152, diamandemen BR-153); unduhan `.xlsx` dan pencatat cetak (BR-145, BR-155); alasan wajib pembatalan pemeriksaan dan wadah (BR-148, BR-154) |
| Yang **tidak** dirancang | `S16b-3` (sisa katalog); rincian per kategori (`LAB-COORD-021`); layar batal per pemeriksaan (`LAB-DEC-247`); tata letak layar (`03-frontend-architecture.md`) |
| Skema | **Nol tabel, nol kolom.** **Satu index** pada `LabTransitionHistory (Action, OccurredAt)` (32.6) — usulan, butir 32.10 no. 3 |
| Ketergantungan kode | Pola bagian 23 sudah berjalan (`BE-LAB-82`..`86`); `LabDashboardService.GetYearlyAsync` (`r44`) sumber definisi hitung yang dipindah; `ClosedXML` 0.105.1 sudah terpasang |

### 32.1 Bounded context, invariant, dan batas transaksi

| Butir | Isi |
|---|---|
| Bounded context | `BC-LAB`. **Baca** dari `BC-REG` (jenis kunjungan, unit layanan), `BC-MD` (nama unit), dan data induk pasien (No. RM, nama) — lewat jalur yang sudah dipakai rincian order (`LAB-DEC-166`). `BC-PLAT` menyediakan izin dan pencatat |
| Aggregate | **Nol baru.** Penjaga alasan berjalan **di dalam** aggregate yang sudah ada — `LAB-DC-002` Pemeriksaan dan `LAB-DC-003` Wadah, keduanya di bawah `LAB-DC-001` Pesanan |
| Invariant | `INV-58` satu baris per peristiwa; `INV-59` satu definisi hitung bersama Beranda; `INV-60` setiap pembatalan beralasan; diwarisi `INV-57` (pola satu rumus) |
| Transaksi | Laporan: **nol transaksi tulis**, kueri baca `AsNoTracking`. Pencatat cetak: **nol transaksi basis data** — hanya satu panggilan `AuditAsync`. Penjaga alasan: **tidak menambah transaksi** — ditolak **sebelum** apa pun ditulis, sehingga transaksi batal yang sudah ada tidak pernah dibuka bagi permintaan tanpa alasan |
| Konkurensi | Laporan tidak relevan (nol tulis). Penjaga alasan diperiksa sebelum token `Version` dibaca ulang — penolakan tidak menyentuh baris |
| Rollback | Penjaga alasan: tidak ada yang perlu dibalik — penolakan sebelum tulis. Laporan: nol tulis |

**Tanggal operasional.** Sama dengan 23.1 — `LabOperationalReportService.ResolvePeriod` dipakai ulang apa adanya
(`VAL-147`..`VAL-149`, `LabQueryDateRange`, WIB).

### 32.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Peristiwa batal order/pemeriksaan: aksi, status sebelum, alasan, pelaku, waktu | Laboratorium (`LabTransitionHistory`) | Ya — `S16b-1` | Tidak |
| Pesanan: waktu diminta, status, disiplin, kunjungan | Laboratorium (`LabOrder`) | Ya — keduanya | Tidak |
| Pemeriksaan: status, disiplin katalog, nama snapshot | Laboratorium (`LabExamination`) | Ya — keduanya | Tidak |
| Permintaan yang belum masuk wadah | Laboratorium (`LabOrderedProcedure`) | Ya — `S16b-2` | Tidak |
| Wadah: status, nomor | Laboratorium (`LabSpecimen`) | Ya — detail `S16b-1` | Tidak |
| Jenis kunjungan, unit layanan kunjungan | **Registrasi** (`RegPatientEncounter`) | Ya — **baca** | **Tidak** — tidak disalin, tidak dipetakan (`LAB-DEC-243`) |
| Nama unit layanan | **Master Data** (`MstServiceUnit`) | Ya — **baca** | Tidak |
| No. RM, nama pasien | **Data induk pasien** (`MstPatient`) | Ya — **baca**, `S16b-1` saja | **Tidak** — tidak disalin ke laporan maupun log |
| Nama pelaku | **Platform** (`Users`: `DisplayName`, cadangan `UserName`/`Email`/`UserCode`) | Ya — **baca** | Tidak — jalur nama pelaku `r48` (`LabExaminationService.cs:1054-1061`) |
| Kategori pemeriksaan | Master Data (`MstProcedure.ProcedureCategoryName`) | **Tidak** pada slice ini | — menunggu `LAB-COORD-021` |
| **Ringkasan laporan per periode** | — | — | **Tidak disimpan di mana pun** (A7.5) |
| Tagihan, penjamin, fee, diagnosis | Billing, Registrasi, `medical-fee`, Clinical Management | **Tidak** | — milik `S16b-3` |

### 32.3 Class diagram

**Laporan Pembatalan (`S16b-1`):**

```mermaid
classDiagram
    class LabCancellationReportController {
        <<Baru>>
        +GetFilterMetadata()
        +GetCancelledByOptions()
        +GetList()
        +GetDetail(historyId)
        +Export()
        +LogPrint()
    }
    class LabCancellationReportService {
        <<Baru>>
        +GetListAsync()
        +GetAllForExportAsync()
        +GetDetailAsync()
        +GetCancelledByOptionsAsync()
        +GetFilterMetadataAsync()
    }
    class LabReportXlsxWriter {
        <<Baru>>
        +Write(LabCancellationReportExport)
        +Write(LabOrderStatisticsReportResponse)
    }
    class LabReportOutputLogger {
        <<Baru>>
        +LogExportAsync()
        +LogPrintAsync()
    }
    class LabOperationalReportService {
        <<Sudah ada>>
        +ResolvePeriod()
    }
    LabCancellationReportController --> LabCancellationReportService
    LabCancellationReportController --> LabReportXlsxWriter
    LabCancellationReportController --> LabReportOutputLogger
    LabCancellationReportService --> LabOperationalReportService : periode WIB
```

**Statistik Pesanan (`S16b-2`) dan definisi hitung bersama:**

```mermaid
classDiagram
    class LabOrderStatisticsReportController {
        <<Baru>>
        +GetFilterMetadata()
        +Get()
        +Export()
        +LogPrint()
    }
    class LabOrderStatisticsReportService {
        <<Baru>>
        +GetAsync()
        +GetFilterMetadataAsync()
    }
    class LabOrderDemandQuery {
        <<Baru - dipindah dari LabDashboardService>>
        +CountedOrders()
        +CountedExaminations()
        +PendingOrderedProcedures()
    }
    class LabDashboardService {
        <<Diperbarui>>
        +GetYearlyAsync()
    }
    LabOrderStatisticsReportController --> LabOrderStatisticsReportService
    LabOrderStatisticsReportController --> LabReportXlsxWriter
    LabOrderStatisticsReportController --> LabReportOutputLogger
    LabOrderStatisticsReportService --> LabOrderDemandQuery : INV-59
    LabDashboardService --> LabOrderDemandQuery : INV-59
    class LabReportXlsxWriter {
        <<Baru>>
    }
    class LabReportOutputLogger {
        <<Baru>>
    }
```

**Alasan wajib pembatalan (`LAB-DEC-237`):**

```mermaid
classDiagram
    class LabExaminationService {
        <<Diperbarui>>
        +CancelAsync()
    }
    class LabSpecimenService {
        <<Diperbarui>>
        +CancelAsync()
    }
    class LabCancellationReason {
        <<Baru>>
        +Require(reason)
    }
    LabExaminationService --> LabCancellationReason : VAL-155
    LabSpecimenService --> LabCancellationReason : VAL-155
```

### 32.4 Penjelasan setiap class

**`LabCancellationReportController`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabCancellationReportController.cs` |
| Route dan tag | `api/v1/health-services/laboratory-management/lab-cancellation-reports`; `[Tags("Health Services / Laboratory Management / Lab Cancellation Report")]` |
| Atribut akses | `[AccessController(... ControllerName = "LabCancellationReport" ...)]` di kelas — modul `HEALTH_SERVICE_LABORATORY_MANAGEMENT`, pola `LabOperationalReportController`. `[AccessPermission("LabCancellationReport", "Read")]` pada lima `GET` baca; `[AccessPermission("LabCancellationReport", "Export")]` pada `GET /export` **dan** `POST /print-log` (`LAB-DEC-248`: cetak memakai izin unduh). `AccessType` `Export` = `Read` (`AccessTypes` hanya empat nilai, pola `BE-LAB-86`) |
| Service yang dipakai | `LabCancellationReportService`, `LabReportXlsxWriter`, `LabReportOutputLogger` |
| Validasi | Periode `VAL-147`..`VAL-149` lewat `ResolvePeriod`; paging mengikuti `LabOrderPagedQuery` — `PageSize` **dijepit** ke 1..100 (`Math.Clamp`, `LabOrderService.cs:150`), bukan ditolak; enum penyaring tak dikenal ditolak model binding (`400`) |
| Pencatatan | Unduhan dan cetak lewat `LabReportOutputLogger`; **membuka** daftar **dicatat** `LabCancellationReport.Read` tanpa identitas pasien (32.10 no. 1, disetujui 2026-10-20) |

**`LabCancellationReportService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabCancellationReportService.cs` |
| Fungsi | `GetListAsync(query)` — baris `LabTransitionHistory` dengan `Action` ∈ {`Order.Cancel`, `Examination.Cancel`} dan `OccurredAt` dalam periode (`INV-58`), terbaru di atas, satu halaman; **total per jenis dihitung atas seluruh hasil penyaring**, bukan halaman (`RPT-003`, `AC-332`). `GetAllForExportAsync(query)` — baris yang sama **tanpa** paging (dibatasi `VAL-149`). `GetDetailAsync(historyId)` — satu peristiwa beserta pesanan, pemeriksaan dan wadahnya, dan riwayat transisi pesanan itu. `GetCancelledByOptionsAsync(period)` — pembatal yang ada dalam periode |
| Kolom per baris | Waktu batal (WIB) · jenis (`Order`/`Examination`) · No. order · No. RM · nama pasien · disiplin · pemeriksaan (baris `Examination`: nama snapshot; baris `Order`: jumlah pemeriksaannya) · status sebelum (`FromStatus`) · *sudah layak tagih* (baris `Examination`: `FromStatus` = `ChargeEligible`; baris `Order`: kosong) · alasan (`ReasonNote`, kosong → *Alasan tidak dicatat*) · pembatal · unit layanan |
| Jalur baca | Identitas pasien **sub-kueri** `MstPatient` lewat `Encounter.PatientId` dan unit layanan lewat `Encounter.ServiceUnit` — **sama persis** dengan `LabOrderService.cs:502-520`; nama pembatal lewat kamus nama pelaku pola `LabExaminationService.cs:1054-1061` |
| Penyaring | Periode (wajib), disiplin, jenis, pembatal (`ActorUserId`), unit layanan |
| Yang tidak dibaca | Status pemeriksaan hari ini — baris lahir dari **peristiwa** (F30-18, `ARCH-GAP-LAB-16`); `Specimen.Cancel` bukan baris (`LAB-DEC-238`) |
| Dipanggil siapa | `LabCancellationReportController` |
| Membuka transaksi | **Tidak** |

**`LabOrderStatisticsReportController`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOrderStatisticsReportController.cs` |
| Route dan tag | `api/v1/health-services/laboratory-management/lab-order-statistics-reports`; `[Tags("Health Services / Laboratory Management / Lab Order Statistics Report")]` |
| Atribut akses | `[AccessController(... ControllerName = "LabOrderStatisticsReport" ...)]`; `[AccessPermission("LabOrderStatisticsReport", "Read")]` pada dua `GET` baca; `[AccessPermission("LabOrderStatisticsReport", "Export")]` pada `GET /export` dan `POST /print-log` |
| Service yang dipakai | `LabOrderStatisticsReportService`, `LabReportXlsxWriter`, `LabReportOutputLogger` |
| Validasi | `VAL-147`..`VAL-149`; enum penyaring tak dikenal `400` |
| Pencatatan | Unduhan dan cetak; membuka **tidak** dicatat (A8.9, agregat) |

**`LabOrderStatisticsReportService`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderStatisticsReportService.cs` |
| Fungsi | `GetAsync(query)` — memanggil `LabOrderDemandQuery` untuk periode, lalu mengelompokkan per **jenis kunjungan → unit layanan → disiplin**: jumlah pesanan dan jumlah pemeriksaan (`LAB-DEC-244`). *Sub Total* per jenis kunjungan dan *Total* atas seluruh hasil penyaring |
| Pengelompokan | Disiplin = disiplin order, cadangan disiplin katalog (pola `VAL-126` di Beranda); kosong → kolom *Belum terklasifikasi*. Unit tak ditemukan → *Unit tidak tercatat* (`AC-335`) |
| Identitas pasien | **Tidak dibaca sama sekali** |
| Dipanggil siapa | `LabOrderStatisticsReportController` |
| Membuka transaksi | Tidak |

**`LabOrderDemandQuery`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` — **dipindah** dari isi `LabDashboardService.GetYearlyAsync` (`LabDashboardService.cs:227-290`), bukan ditulis ulang |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderDemandQuery.cs` |
| Fungsi | Tiga pembentuk kueri atas `ApplicationDbContext`, menerima rentang UTC: `CountedOrders(start, end)` — order bukan `Cancelled`/`Draft` menurut `RequestedAt ?? CreateDateTime`; `CountedExaminations(start, end)` — pemeriksaan bukan `Voided`/`Cancelled` pada order bukan `Cancelled`; `PendingOrderedProcedures(start, end)` — permintaan `Ordered` pada order bukan `Cancelled` |
| Kenapa dipindah | `INV-59`: Beranda dan Statistik Pesanan **wajib** menghitung dengan definisi yang sama. Salinan kedua akan bercabang tanpa satu galat pun — persis yang terjadi pada F30-20 |
| `Draft` | Dipindah **apa adanya**: hitungan pemeriksaan tidak menyaring `Draft`, hitungan pesanan menyaring (`ARCH-GAP-LAB-15`, teoretis) |
| Dipanggil siapa | `LabDashboardService` dan `LabOrderStatisticsReportService` |
| Membuka transaksi | Tidak |

**`LabReportXlsxWriter`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabReportXlsxWriter.cs` |
| Fungsi | Menulis respons laporan menjadi `.xlsx` lewat **`ClosedXML`** (`XLWorkbook` → `SaveAs(stream)`, pola `FinanceReceivableAgingReportService.cs:255-372`). Satu lembar; baris pertama judul dan periode; judul kolom Bahasa Indonesia; angka sebagai angka (bukan teks); tanggal-jam WIB. Mengembalikan `LabXlsxFile(byte[] Content, int RowCount)` — pola `LabCsvFile` |
| Isi | **Dibentuk dari respons yang sama dengan layar**, bukan kueri kedua (`RPT-002`, pola `BE-LAB-86`) |
| Dipanggil siapa | Kedua controller laporan baru |
| Membuka transaksi | Tidak |

**`LabReportOutputLogger`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Services/LabReportOutputLogger.cs` |
| Fungsi | `LogExportAsync(report, period, filters, rowCount)` dan `LogPrintAsync(report, period, filters)` → satu `LoggerService.AuditAsync` dengan aksi `<Resource>.Export` / `<Resource>.Print`. **Isi di teks pesan**, sebab pencatat tidak menulis payload: `"<laporan> — <yyyy-MM-dd>..<yyyy-MM-dd> — <penyaring> — <n> baris"` (cetak tanpa jumlah baris). Ruas payload **tidak** bernama `Id`/`Name`/`Path` |
| Dilarang | No. RM, nama pasien, alasan pembatalan, isi berkas (`LAB-DEC-233`, A8.12) |
| Kenapa satu class | Dua controller, empat titik keluaran, satu bentuk log — pola pesan `BE-LAB-86` disatukan supaya tidak bercabang |
| Dipanggil siapa | Kedua controller laporan baru |
| Membuka transaksi | Tidak |

**`LabCancellationReason`**

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/LaboratoryManagement/Constants/LabCancellationReason.cs` |
| Fungsi | `Require(string? reason)` → alasan yang sudah di-*trim*, atau `null` bila kosong/spasi. Pesan bersama `MissingMessage = "Alasan pembatalan wajib diisi."` — **bunyi yang sama** dengan `VAL-74` (`LabOrderService.cs:1707`) |
| Dipanggil siapa | `LabExaminationService.CancelAsync`, `LabSpecimenService.CancelAsync` |

**`LabExaminationService`** — `Diperbarui`: `CancelAsync` (`LabExaminationService.cs:259`) menolak alasan kosong
**sesudah** penjaga `Voided`, `Cancelled`, dan `ReleasedAt` (BR-148 butir 2) dengan `LabExaminationValidationException`
→ **`422`**, kode yang sama dengan `VAL-74`. Nol baris riwayat ditulis bila ditolak (`AC-326`).

**`LabSpecimenService`** — `Diperbarui`: `CancelAsync` (`LabSpecimenService.cs:1201`) menolak alasan kosong
**sesudah** penjaga *sudah dibatalkan*, dengan `LabSpecimenValidationException` → **`422`**. Jalur
`CancelAllForOrderInMemoryAsync` **tidak** berubah — alasannya datang dari order yang sudah wajib beralasan.

**`LabDashboardService`** — `Diperbarui`: `GetYearlyAsync` memanggil `LabOrderDemandQuery`; **nol perubahan perilaku**
Beranda (uji karakterisasi sebelum dan sesudah, pola `BE-LAB-82`).

**`LabFilterMetadataFactory`** — `Diperbarui`: `LabCancellationReport()` (periode wajib; disiplin; jenis
`Order`/`Examination`) dan `LabOrderStatisticsReport()` (periode wajib; jenis kunjungan; disiplin) — bagian **statis**,
pola `LabOperationalReport()` (`LabFilterMetadataFactory.cs:685`). Pilihan **unit layanan** ditambahkan oleh service
laporan (`GetFilterMetadataAsync`) dari `MstServiceUnit` aktif — supaya pembaca laporan tidak membutuhkan izin
`service-units/options` (Analis mendapat `403` di sana, manifest rev 128).

**DTO** — `Areas/HealthServices/LaboratoryManagement/DTOs/LabCancellationReportDtos.cs` (`Baru`):

| Class | Jenis | Ruas |
|---|---|---|
| `LabCancellationReportQuery` | PagedQuery | `startDate`, `endDate` (tanggal, wajib), `discipline` (`LabDiscipline?`), `cancellationKind` (`LabCancellationKind?`), `cancelledByUserId` (`Guid?`), `serviceUnitId` (`Guid?`), `pageNumber` (bawaan 1), `pageSize` (bawaan 25, maks 100) |
| `LabCancellationReportPrintRequest` | Create | Ruas penyaring yang sama tanpa paging |
| `LabCancellationReportResponse` | Response | `period` (`LabReportPeriodResponse`, sudah ada), `totals` (`orderCount`, `examinationCount`, `totalCount`), `items[]`, `pageNumber`, `pageSize`, `totalItems` |
| `LabCancellationReportRow` | Response | `historyId`, `cancelledAt`, `kind`, `labOrderId`, `orderNumber`, `medicalRecordNumber`, `patientName`, `discipline`, `disciplineName`, `labExaminationId`, `examinationName`, `examinationCount`, `fromStatus`, `wasChargeEligible` (`bool?`), `reason`, `isReasonRecorded`, `cancelledByUserId`, `cancelledByName`, `serviceUnitName` |
| `LabCancellationReportDetailResponse` | Response | `row` (`LabCancellationReportRow`), `examinations[]` (`labExaminationId`, `examinationName`, `examinationStatus`), `specimens[]` (`labSpecimenId`, `specimenBarcode`, `specimenStatus`), `history[]` (`action`, `fromStatus`, `toStatus`, `reason`, `actorName`, `occurredAt`) |
| `LabCancelledByOptionResponse` | Option | `userId`, `name` |
| `LabCancellationReportFilterMetadataResponse` | Response | pola `LabOperationalReportFilterMetadataResponse`, ditambah pilihan unit layanan |

`Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderStatisticsReportDtos.cs` (`Baru`):

| Class | Jenis | Ruas |
|---|---|---|
| `LabOrderStatisticsReportQuery` | PagedQuery tanpa halaman | `startDate`, `endDate` (wajib), `encounterType` (`EncounterType?`), `serviceUnitId` (`Guid?`), `discipline` (`LabDiscipline?`) |
| `LabOrderStatisticsReportPrintRequest` | Create | Ruas yang sama |
| `LabOrderStatisticsReportResponse` | Response | `period`, `groups[]` (`encounterType`, `encounterTypeName`, `units[]`, `subtotal`), `total` |
| `LabOrderStatisticsUnitRow` | Response | `serviceUnitId`, `serviceUnitName`, `cells[]`, `orderCount`, `examinationCount` |
| `LabOrderStatisticsCell` | Response | `discipline` (`null` = *Belum terklasifikasi*), `disciplineName`, `orderCount`, `examinationCount` |
| `LabOrderStatisticsTotals` | Response | `orderCount`, `examinationCount`, `cells[]` — dipakai `subtotal` dan `total` |
| `LabOrderStatisticsReportFilterMetadataResponse` | Response | pola `LabOperationalReportFilterMetadataResponse`, ditambah pilihan jenis kunjungan dan unit layanan |
| `LabReportPrintLogResponse` | Response | `loggedAt` — dipakai kedua laporan; ditaruh di `LabCancellationReportDtos.cs` |

**Enum** — `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` (`Diperbarui`):

| Enum | Nilai | Bawaan |
|---|---|---|
| `LabCancellationKind` | `Order = 1`, `Examination = 2` | Tidak ada — kosong berarti keduanya |

### 32.5 Arsitektur folder

```text
Areas/HealthServices/LaboratoryManagement/
├── Constants/
│   └── LabCancellationReason.cs                 # Baru — penjaga VAL-155
├── Controllers/
│   ├── LabCancellationReportController.cs       # Baru
│   └── LabOrderStatisticsReportController.cs    # Baru
├── DTOs/
│   ├── LabCancellationReportDtos.cs             # Baru
│   └── LabOrderStatisticsReportDtos.cs          # Baru
├── Enums/
│   └── LaboratoryEnums.cs                       # Diperbarui — LabCancellationKind
└── Services/
    ├── LabCancellationReportService.cs          # Baru
    ├── LabOrderStatisticsReportService.cs       # Baru
    ├── LabOrderDemandQuery.cs                   # Baru — dipindah dari LabDashboardService
    ├── LabReportXlsxWriter.cs                   # Baru — ClosedXML
    ├── LabReportOutputLogger.cs                 # Baru
    ├── LabDashboardService.cs                   # Diperbarui — memakai LabOrderDemandQuery
    ├── LabExaminationService.cs                 # Diperbarui — VAL-155 pada CancelAsync
    ├── LabSpecimenService.cs                    # Diperbarui — VAL-155 pada CancelAsync
    └── LabFilterMetadataFactory.cs              # Diperbarui — metadata dua laporan
Repositories/Configurations/HealthServices/LaboratoryManagement/
└── LabTransitionHistoryConfiguration.cs         # Diperbarui — satu index (butir 32.10 no. 3)
Migrations/
└── <timestamp>_AddLabTransitionHistoryActionOccurredAtIndex.cs   # Baru — bila butir 32.10 no. 3 disetujui
Program.cs                                       # Diperbarui — AddScoped lima class baru
```

**Utang teknis yang tidak ditiru:** `LabOperationalReportService.ResolvePeriod` berstatus `internal static` di service
laporan `S16a` — dipakai ulang apa adanya, **tidak** dipindah pada slice ini supaya `S16a` tidak tersentuh.

### 32.6 Status model dan dampak migration

| Model | Status | Yang berubah | Dampak migration |
|---|---|---|---|
| `LabTransitionHistory` | `Sudah ada` | **Nol kolom.** Satu index baru `(Action, OccurredAt)` — Laporan Pembatalan menyaring keduanya; index yang ada hanya `(LabOrderId, OccurredAt)`, `LabSpecimenId`, `LabExaminationId`, `EncounterId` (`LabTransitionHistoryConfiguration.cs:22-25`) | `AddLabTransitionHistoryActionOccurredAtIndex` — **bila disetujui** |
| `LabExamination`, `LabSpecimen`, `LabOrder`, `LabOrderedProcedure` | `Sudah ada` | Nol | Nol |
| `RegPatientEncounter`, `MstServiceUnit`, `MstPatient` | `Sudah ada` — milik modul lain | Nol — hanya dibaca | Nol |

### 32.7 Rencana migration dan urutan rilis

| Langkah | Isi | Tanpa henti layanan? | Mundur |
|---:|---|:---:|---|
| 1 | `AddLabTransitionHistoryActionOccurredAtIndex` (bila disetujui) — dibangkitkan di atas snapshot terkini; diterapkan lewat skrip per migration ke devYoga **hanya atas instruksi** | Ya — membuat index mengunci tulis `LabTransitionHistory` sesaat; tabelnya kecil (devYoga: puluhan baris) | `Down` menghapus index; nol data berubah |
| 2 | Deploy kode: `LabOrderDemandQuery` + `LabDashboardService` lebih dulu (nol perubahan perilaku), lalu kedua laporan, lalu penjaga alasan | Ya | Kode |
| 3 | Admin memberi `LabCancellationReport : Read`/`Export` dan `LabOrderStatisticsReport : Read`/`Export` kepada jabatan pembaca | — | Cabut kebijakan |

**Sebelum langkah 3 setiap pengguna menerima `403`** — kedua laporan tertutup sampai admin memberinya (pola
`LAB-PERM-v1` 14.6). **Nol pengisian data lama.** Pembatalan lama tanpa alasan **tidak** diisi surut (`INV-60`).

**Akibat penjaga alasan bagi pemanggil yang sudah ada:** FE **tidak** punya pemanggil batal pemeriksaan/wadah
(`CAP-P30-04`). Pemanggil lain di luar FE, bila ada, mulai menerima `422` untuk alasan kosong — dicatat sebagai
perubahan perilaku pada kompatibilitas kontrak (`LAB-API-v1` `r49` 44.5).

### 32.8 Rencana data master awal

**Nol data induk baru.**

| Data | Isi minimum | Sumber |
|---|---|---|
| Unit layanan (`MstServiceUnit`) | Sudah ada — termasuk *Kamar Bersalin* (`SU-MAT-001`) | Master Data |
| Kebijakan izin dua laporan | Empat aksi bagi jabatan pembaca | Admin, langkah rilis 3 |
| Data uji Rawat Inap/IGD/Kamar Bersalin | Minimal satu order per jenis kunjungan | Tahap uji, **izin tulis tersendiri** (`LAB-RCG-001` r13 0H.4) |

### 32.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel ringkasan laporan | A7.5, A8 — angka tersimpan dapat basi |
| Menambah endpoint ke `LabOperationalReportController` | Resource itu milik `S16a`; izin per laporan (`LAB-DEC-231`) menuntut resource sendiri |
| Salinan rumus hitung Beranda di service laporan | `INV-59` |
| Menulis status `Cancelled` ke pemeriksaan saat order dibatalkan | A8.5 — perilaku lama tidak diubah slice ini |
| Endpoint log terpisah per halaman cetak | Satu panggilan per tekan Cetak cukup (A8.10) |
| PDF dari server (`QuestPDF`) | `LAB-DEC-248` memilih cetak dari layar |
| Rincian per kategori | `LAB-COORD-021` |
| Kolom harga, penjamin, fee | `S16b-3` |
| Daftar alasan terkendali bagi pembatalan | `LAB-DEC-237` butir 4 — teks bebas |

### 32.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Keenam butir disetujui 2026-10-20** oleh Yoga Aji Pratama selaku pemilik modul, bersama `LAB-API-v1` `r49`,
> `LAB-PERM-v1` revision 17, `LAB-VAL-v1` `r21`, dan `LAB-STATE-v1` `r11`, lewat pilihan *"Setuju keenam butir
> (Direkomendasikan)"*. Yang disetujui adalah **kolom "Usulan rancangan"** di bawah.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Jejak membuka Laporan Pembatalan** (`ARCH-GAP-LAB-14`) | **Dicatat** — setiap `GET` daftar menulis satu baris log `LabCancellationReport.Read`: pelaku, periode, penyaring; **tanpa** identitas pasien. Alasannya: satu-satunya layar Lab yang membuka identitas **banyak pasien sekaligus** untuk satu periode | Ikuti konvensi — membuka tidak dicatat; hanya unduhan dan cetak |
| 2 | **Nama resource izin** | `LabCancellationReport` dan `LabOrderStatisticsReport`, masing-masing `Read` dan `Export` | Nama lain — kunci izin terbentuk saat startup dan sulit diganti sesudah admin memberinya |
| 3 | **Index `LabTransitionHistory (Action, OccurredAt)`** | Ditambahkan — laporan menyaring keduanya; aditif, satu migration | Tanpa index — kueri memindai tabel; aman selama tabel kecil |
| 4 | **Detail baris Laporan Pembatalan** | Endpoint detail **di bawah izin laporan** (`GET /{historyId}`) — pembaca laporan tidak perlu `LabOrder : Read` | Tautan ke halaman order yang sudah ada — pembaca butuh izin daftar Lab |
| 5 | **Ukuran halaman** | Bawaan 25, dijepit 1..100 — pola `LabOrderPagedQuery`/`LabOrderService.cs:150` | Lain |
| 6 | **Letak menu** — keputusan tampilan, dicatat di sini supaya disetujui bersama (`03-frontend-architecture.md` amandemen 2026-10-20) | Dua butir baru di grup **Laporan** (BR-137): *Laporan Pembatalan* dan *Statistik Pesanan*, masing-masing tampil hanya bagi pemegang izin `Read`-nya | Pemilik menetapkan label/letak lain |

### 32.11 Keamanan, privasi, dan pencatatan

- **Laporan Pembatalan memuat No. RM dan nama pasien** (`LAB-DEC-240`) — dibaca saat diminta, tidak disalin, **tidak
  pernah** masuk log; izin bawaan tertutup (A8.12).
- **Statistik Pesanan nol identitas pasien** (`AC-335`) — respons dan berkas `.xlsx` diuji tidak memuat No. RM maupun nama.
- Log unduhan, cetak, dan (bila butir 1 disetujui) baca **tidak** memuat identitas pasien maupun alasan pembatalan —
  alasan dapat menyebut kondisi pasien.
- Izin ditegakkan di server pada `POST /print-log`; FE tidak membuka dialog cetak tanpa `200`/`204` dari sana.

### 32.12 Traceability bagian 32

| Yang dirancang | Keputusan | Arsitektur domain | Kontrak (usulan) | AC |
|---|---|---|---|---|
| Laporan Pembatalan | `LAB-DEC-232`, `238`, `239`, `240` | `LAB-DC-063`, `INV-58` | `LAB-API-v1` `r49` 44.2 | `AC-328`..`AC-332` |
| Statistik Pesanan | `LAB-DEC-241`..`246` | `LAB-DC-064`, `LAB-DC-065`, `INV-59` | `r49` 44.3 | `AC-333`..`AC-336` |
| Definisi hitung bersama | `LAB-DEC-242`, `246` | `INV-59` | `r49` 44.5 | `AC-334`, `AC-336` |
| `.xlsx` dan cetak | `LAB-DEC-233`, `248` | A8.9 | `r49` 44.2–44.3; `LAB-PERM-v1` revision 17 | `AC-332`, `AC-337` |
| Izin per laporan | `LAB-DEC-231`, `239`, `245` | A8.8 | `LAB-PERM-v1` revision 17 | `AC-330` |
| Alasan wajib | `LAB-DEC-237`, `247` | `INV-60` | `LAB-VAL-v1` `r21` `VAL-155`; `LAB-STATE-v1` `r11` | `AC-326`, `AC-327` |

## 33. Rancangan 2026-11-25 — `S20-1` penjadwalan ulang pemeriksaan

Bagian ini menurunkan `LAB-DA-001` **revision 12 bagian A9** ke rancangan backend. Arsitektur domain sudah menetapkan
bahwa **pesanan Laboratorium** (`AGG-LAB-01`) memiliki tanggal rencana dan riwayat jadwal ulangnya, **tanpa status baru**,
dengan penjaga lintas modul yang **hanya membaca**. Yang dirancang di sini adalah bentuknya: **satu kolom** pada
`LabOrder`, **satu tabel riwayat baru**, **satu aturan kelayakan bersama**, **dua endpoint baru** dan perluasan lima
endpoint yang sudah ada, **satu aksi izin** beserta seeder pemberian bawaannya, dan **satu migration**.

*Contoh yang dipakai sepanjang bagian ini:* Gula Darah Puasa pesanan `LAB-RSMMC-900031 (nomor samaran)` (status `Confirmed`, satu wadah
`Planned`) direncanakan **Senin 2 Desember 2026**. Senin 07.40 WIB Gilang (Analis) memindahkannya ke **Selasa 3
Desember** dengan alasan *pasien belum puasa*.

### 33.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — dokumen arsitektur. **Keempat kontraknya (`LAB-API-v1` `r50`, `LAB-PERM-v1` revision 18, `LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12`) dan keenam butir 33.10 disetujui 2026-11-25** |
| Masukan | `00-interview-decisions.md` **revisi 143** (`LAB-DEC-251`..`LAB-DEC-277`, BR-157, `AC-338`..`AC-356`); `LAB-RCG-001` **revision 14** bagian 0I; `LAB-DA-001` **revision 12** bagian A9; capability map **revision 10** (`CAP-P32-01`..`15`) |
| SHA | Backend **`4d2c0162`** (branch `yoga`), frontend **`004524f4c`** (branch `YogaV2`) — sama dengan capability map dan arsitektur domain; nol impact scan tambahan |
| Gerbang | Requirement `READY_FOR_DOMAIN_DESIGN` (0I.6); arsitektur `DOMAIN_ARCHITECTURE_READY` (A9.15) |
| Yang dirancang | Tanggal rencana pada pesanan; aksi jadwal ulang beserta riwayatnya; kelayakan jadwal ulang (satu rumus); penanda *Terlewat*; kategori periode *Tanggal Rencana* pada daftar pantau; tanggal rencana pada kiosk; aksi izin `LabOrder : Reschedule` dan seeder bawaannya |
| Yang **tidak** dirancang | `S20-2` pilihan tanggal pada layar dokter poli/IGD/Rawat Inap (`LAB-COORD-023`) — hanya ruas opsional backend-nya; pencabutan CITO pada permintaan (`LAB-DEC-271`); `LAB-OPEN-056`; tata letak layar (`03-frontend-architecture.md`) |
| Skema | **Satu kolom baru** `LabOrder.PlannedDate`; **satu tabel baru** `LabOrderReschedule`; dua index. Satu migration dengan pengisian data lama (33.7) |

### 33.1 Bounded context, invariant, dan batas transaksi

| Butir | Isi |
|---|---|
| Bounded context | `BC-LAB`. **Baca** dari `BC-REG` (status kunjungan) dan `BC-MCU` (ada/tidaknya komponen order MCU yang menautkan pesanan). `BC-PLAT` menyediakan izin, pelaku, dan pencatat |
| Aggregate | `AGG-LAB-01` Pesanan — **diperluas**: `LabOrder.PlannedDate` (`LAB-DC-066`) dan `LabOrderReschedule` (`LAB-DC-067`) berada di dalam batasnya |
| Invariant | `INV-61`..`INV-69` (A9.5); diwarisi `INV-01`, `INV-58`, pola satu rumus `INV-57` |
| Transaksi | **Satu transaksi** per jadwal ulang: perbarui `LabOrder` (`PlannedDate`, `Version++`, `UpdateDateTime`, `UpdateBy`) **dan** sisipkan satu `LabOrderReschedule`, satu `SaveChangesAsync` (`INV-69`). Pembacaan penjaga `BC-REG`/`BC-MCU` terjadi sebelum tulis, di luar kunci |
| Konkurensi | Token `LabOrder.Version` yang sudah ada (`CAP-P32-06`). Bila 33.10 no. 2 disetujui, permintaan membawa `version` dan ditolak `409` bila berbeda — menutup *layar basi* (`ARCH-GAP-LAB-18`) |
| Rollback | Penolakan apa pun terjadi **sebelum** tulis — tidak ada yang perlu dibalik. Kegagalan simpan (`DbUpdateConcurrencyException`) membatalkan kedua tulis bersama |

**Tanggal operasional WIB.** *Hari ini* = `DateOnly.FromDateTime(AppDateTimeHelper.OperationalDate())` — pola MCU
(`McuExaminationService.cs:1574`). Tanggal rencana disimpan sebagai **tanggal murni** (`DateOnly` → kolom `date`), tidak
pernah sebagai waktu tengah malam UTC (`INV-68`, `LAB-DEC-263`).

### 33.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Tanggal rencana pemeriksaan | **Laboratorium** (`LabOrder.PlannedDate`) — **baru** | Ya | — pemiliknya Laboratorium |
| Riwayat jadwal ulang | **Laboratorium** (`LabOrderReschedule`) — **baru** | Ya | — pemiliknya Laboratorium |
| Status pesanan, status sebelum ditahan, versi | Laboratorium (`LabOrder`) | Ya — penjaga | Tidak |
| Status wadah dan status wadah sebelum ditahan | Laboratorium (`LabSpecimen`) | Ya — penjaga `INV-62` | Tidak |
| Kesegeraan permintaan, status permintaan | Laboratorium (`LabOrderedProcedure`) | Ya — penjaga `INV-63` | Tidak |
| Kesegeraan pemeriksaan, status pemeriksaan | Laboratorium (`LabExamination`) | Ya — penjaga `INV-63` | Tidak |
| Riwayat perpindahan status | Laboratorium (`LabTransitionHistory`) | **Tidak** — jadwal ulang tidak ditulis ke sana (33.9) | Tidak |
| Status kunjungan | **Registrasi** (`RegPatientEncounter.EncounterStatus`) | Ya — **baca**, penjaga `INV-64` | **Tidak** |
| Tautan komponen MCU → pesanan Lab | **MCU** (`McuOrderComponent.LabOrderId`) | Ya — **baca** ada/tidaknya, penjaga `INV-65` | **Tidak** — tidak disalin, tidak ditulis |
| Nama pelaku jadwal ulang | **Platform** (`Users`) | Ya — **baca** | Tidak — jalur nama pelaku `r48` |
| Kebijakan izin per departemen–jabatan | **Platform** (`SysAccessPolicies`) | Ya — seeder **menambah** baris bagi aksi baru | Tidak |

### 33.3 Class diagram

**Diagram 1 — pesanan dan riwayatnya (milik `BC-LAB`).**

```mermaid
classDiagram
    class LabOrder {
        <<Diperbarui>>
        +Guid Id
        +Guid EncounterId
        +LabOrderStatus OrderStatus
        +LabOrderStatus? StatusBeforeHold
        +DateTime? RequestedAt
        +DateOnly PlannedDate «baru»
        +Guid? CoveringMcuOrderId
        +int Version
    }
    class LabOrderReschedule {
        <<Baru>>
        +Guid Id
        +Guid LabOrderId
        +DateOnly PreviousPlannedDate
        +DateOnly NewPlannedDate
        +string Reason
        +Guid ActorUserId
        +DateTime OccurredAt
    }
    class LabSpecimen {
        <<Sudah ada>>
        +LabSpecimenStatus SpecimenStatus
        +LabSpecimenStatus? StatusBeforeHold
    }
    class LabOrderedProcedure {
        <<Sudah ada>>
        +LabExaminationUrgency Urgency
        +LabOrderedProcedureStatus OrderedStatus
    }
    class LabExamination {
        <<Sudah ada>>
        +LabExaminationUrgency Urgency
        +LabExaminationStatus ExaminationStatus
    }
    LabOrder "1" --> "0..*" LabOrderReschedule : riwayat jadwal ulang
    LabOrder "1" --> "0..*" LabSpecimen
    LabOrder "1" --> "1..*" LabOrderedProcedure
    LabOrder "1" --> "0..*" LabExamination
```

**Diagram 2 — aturan, layanan, dan controller.**

```mermaid
classDiagram
    class LabRescheduleEligibility {
        <<Baru · static>>
        +Evaluate(snapshot, today) LabRescheduleVerdict
        +IsOverdue(snapshot, today) bool
    }
    class LabRescheduleVerdict {
        <<Baru · record>>
        +bool CanReschedule
        +string? BlockReasonCode
        +string? BlockReason
    }
    class LabOrderService {
        <<Diperbarui>>
        +CreateAsync(...) «PlannedDate»
        +CreateByExaminationsAsync(...) «PlannedDate»
        +RescheduleAsync(id, request) «baru»
        +GetRescheduleHistoryAsync(id) «baru»
        +GetKioskPendingByPatientAsync(...) «PlannedDate»
    }
    class LabMonitoringService {
        <<Diperbarui>>
        +GetByDisciplineAsync(query) «PlannedDate, includeOverdue, penanda»
    }
    class LabOrderController {
        <<Diperbarui>>
        +Reschedule(id, body) «baru»
        +GetRescheduleHistory(id) «baru»
    }
    class LabOrderReschedulePermissionSeeder {
        <<Baru · static>>
        +SeedAsync(services)
    }
    LabOrderController --> LabOrderService
    LabOrderService --> LabRescheduleEligibility
    LabMonitoringService --> LabRescheduleEligibility
    LabRescheduleEligibility --> LabRescheduleVerdict
```

**Diagram 3 — penjaga lintas context (hanya baca).**

```mermaid
classDiagram
    class LabOrder {
        <<BC-LAB · Diperbarui>>
    }
    class RegPatientEncounter {
        <<BC-REG · Sudah ada · baca>>
        +EncounterStatus EncounterStatus
    }
    class McuOrderComponent {
        <<BC-MCU · Sudah ada · baca>>
        +Guid? LabOrderId
    }
    LabOrder "0..*" --> "1" RegPatientEncounter : EncounterId
    McuOrderComponent "0..*" ..> "0..1" LabOrder : LabOrderId dibaca
```

### 33.4 Penjelasan setiap class

| Class | Status | Lokasi file | Tanggung jawab |
|---|---|---|---|
| `LabOrder` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Models/LabOrder.cs` | Satu properti baru `PlannedDate` (`DateOnly`, wajib). Navigasi baru `ICollection<LabOrderReschedule> Reschedules` |
| `LabOrderReschedule` | **Baru** | `Areas/HealthServices/LaboratoryManagement/Models/LabOrderReschedule.cs` | Satu baris per jadwal ulang yang berhasil; tidak pernah diubah atau dihapus. `[Table("LabOrderReschedule", Schema = "public")]`, mewarisi `IdentityModel` |
| `LabOrderConfiguration` | **Diperbarui** | `Repositories/Configurations/HealthServices/LabOrderConfiguration.cs` — **utang teknis:** berkas ini tinggal di akar `HealthServices/`, sedangkan konfigurasi Lab lain di `HealthServices/LaboratoryManagement/`; **jangan dipindah** di task ini | `PlannedDate` → `HasColumnType("date")`, wajib; index `IX_LabOrder_PlannedDate` |
| `LabOrderRescheduleConfiguration` | **Baru** | `Repositories/Configurations/HealthServices/LaboratoryManagement/LabOrderRescheduleConfiguration.cs` | FK `LabOrderId` → `LabOrder` `DeleteBehavior.Restrict`; `PreviousPlannedDate`/`NewPlannedDate` `date`; `Reason` `varchar(1000)` wajib; index `(LabOrderId, OccurredAt)` |
| `ApplicationDbContext` | **Diperbarui** | `Repositories/ApplicationDbContext.cs` | `DbSet<LabOrderReschedule> LabOrderReschedules` |
| `LabRescheduleEligibility` | **Baru** | `Areas/HealthServices/LaboratoryManagement/Services/LabRescheduleEligibility.cs` | **Satu rumus** kelayakan (`INV-67`): menerima potret pesanan (status, status sebelum ditahan, status wadah + status wadah sebelum ditahan, CITO aktif, status kunjungan, bertaut MCU) dan *hari ini*; mengembalikan `LabRescheduleVerdict`. Statis, tanpa akses basis data — potretnya disusun pemanggil dengan proyeksi |
| `LabRescheduleVerdict` | **Baru** | Berkas yang sama | `CanReschedule`, `BlockReasonCode`, `BlockReason` (pesan bagi pengguna) |
| `LabOrderService` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs` | `RescheduleAsync` (**baru**, membuka satu transaksi tulis); `GetRescheduleHistoryAsync` (**baru**, baca); `CreateAsync` dan `CreateByExaminationsCoreAsync` mengisi `PlannedDate` (bawaan hari ini, `VAL-166`); `GetByIdAsync` menambah ruas tanggal rencana dan kelayakan; `GetKioskPendingByPatientAsync` menambah tanggal rencana dan penanda |
| `LabMonitoringService` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Services/LabMonitoringService.cs` | Kategori periode `PlannedDate`; `includeOverdue`; ruas baris tanggal rencana, *Terlewat*, kelayakan |
| `LabOrderController` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Controllers/LabOrderController.cs` | `PUT {id}/reschedule` (`[AccessAction("Reschedule", "Reschedule Lab Order", AccessType = AccessTypes.Update)]`, `[AccessPermission("LabOrder", "Reschedule")]`); `GET {id}/reschedules` (`[AccessPermission("LabOrder", "Read")]`). Pemetaan galat sama dengan `Cancel`: `KeyNotFoundException` → `404`, `LabOrderConflictException` dan `LabConcurrencyException` → `409`, `LabOrderValidationException` → `422` |
| `LabMonitoringController` | **Sudah ada** — tidak berubah | `Areas/HealthServices/LaboratoryManagement/Controllers/LabMonitoringController.cs` | Ruas baru mengalir lewat `LabMonitoringQuery`/`LabMonitoringItemResponse` |
| `LabOrderDtos` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderDtos.cs` | `RescheduleLabOrderRequest` (**baru**, jenis *Status*); `LabOrderRescheduleResponse` (**baru**, *Response*); `CreateLabOrderRequest` dan `CreateLabOrderByExaminationsRequest` + `PlannedDate?`; `LabOrderDetailResponse` + ruas tanggal rencana dan kelayakan; `LabKioskPendingOrderItemResponse` + `PlannedDate`, `IsEarly`, `IsOverdue` |
| `LabMonitoringDtos` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/DTOs/LabMonitoringDtos.cs` | `LabMonitoringQuery.IncludeOverdue`; `LabMonitoringItemResponse` + ruas tanggal rencana, *Terlewat*, kelayakan |
| `LabDateCategory` | **Diperbarui** | `Areas/HealthServices/LaboratoryManagement/Enums/LabDateCategory.cs` | Nilai baru `PlannedDate = 4`. Nilai kosong tetap berarti `OrderDate` (`LAB-DEC-277`) |
| `LabOrderReschedulePermissionSeeder` | **Baru** | `Areas/HealthServices/LaboratoryManagement/Seeders/LabOrderReschedulePermissionSeeder.cs` | Sekali jalan: bila `LabOrder : Reschedule` belum pernah punya baris kebijakan (termasuk yang dicabut), salin setiap kebijakan aktif `LabOrder : Hold` ke `Reschedule` pada departemen–jabatan yang sama. Pola `OperatingRoomHandoverPermissionSeeder` (`LAB-DEC-274`) |
| `Program.cs` | **Diperbarui** | `Program.cs` | `RunStartupSeederAsync("LabOrderReschedulePermissionSeeder", …)` **sesudah** `AccessMenuSeeder` (aksi lahir di sana), di samping baris seeder Kamar Operasi (`Program.cs:2930`) |

**Isi `LabRescheduleEligibility.Evaluate` — urutan penilaian dan alasannya.** Urutan ini juga urutan penjaga pada
`RescheduleAsync`, supaya penanda dan penolakan selalu memberi alasan yang sama (`INV-67`).

| Urutan | Syarat | `BlockReasonCode` | Pesan bagi pengguna | Dasar |
|---:|---|---|---|---|
| 1 | Pesanan bertaut MCU | `McuLinked` | *Pesanan ini bagian MCU; jadwal ulang dilakukan petugas MCU.* | `INV-65` |
| 2 | Status pesanan bukan `Requested`/`Confirmed`, dan bukan `OnHold` ber-`StatusBeforeHold` `Requested`/`Confirmed` | `StatusNotEligible` | *Pesanan berstatus {status} tidak dapat dijadwalkan ulang.* | `INV-62` |
| 3 | Ada wadah (selain `Cancelled`/`RecollectionRequired`) yang status efektifnya — `StatusBeforeHold` bila `OnHold` — bukan `Planned`; `Rejected` termasuk | `SampleTaken` | *Sampel sudah diambil; batalkan wadah atau ambil ulang lebih dulu.* — untuk `Rejected`: *Sampel ditolak; minta ambil ulang lebih dulu.* | `INV-62`, `LAB-DEC-275`, `276` |
| 4 | Kunjungan `Completed`/`Cancelled`/`NoShow` | `EncounterClosed` | *Kunjungan pesanan ini sudah selesai; pesan ulang pada kunjungan baru.* | `INV-64` |
| 5 | CITO aktif | `ActiveCito` | *Pesanan memuat pemeriksaan CITO; minta dokter mencabut tanda CITO lebih dulu, atau batalkan lalu pesan ulang.* | `INV-63` |

**Contoh.** Gula Darah Puasa `LAB-RSMMC-900031 (samaran)` (`Confirmed`, wadah `Planned`, kunjungan `Registered`, tanpa CITO, tanpa
MCU) → `CanReschedule = true`. Satu jam kemudian wadahnya `Collected` → `CanReschedule = false`, `SampleTaken`.

**`IsOverdue`** = `PlannedDate < hari ini` **dan** `Evaluate(...).CanReschedule` menurut syarat 2 dan 3 saja (pesanan
masih sebelum sampel). Syarat 1, 4, dan 5 tidak memengaruhi *Terlewat* — pesanan MCU atau CITO yang tidak datang tetap
perlu terlihat (`LAB-DEC-260`). *Contoh:* rencana Senin, hari ini Rabu, belum ada wadah diambil → *Terlewat 2 hari*.

### 33.5 Arsitektur folder

```text
NewQuilvianSystemBackend/
├── Areas/HealthServices/LaboratoryManagement/
│   ├── Controllers/
│   │   ├── LabOrderController.cs                       # Diperbarui — 2 endpoint baru
│   │   └── LabMonitoringController.cs                  # Sudah ada — tidak berubah
│   ├── DTOs/
│   │   ├── LabOrderDtos.cs                             # Diperbarui
│   │   └── LabMonitoringDtos.cs                        # Diperbarui
│   ├── Enums/
│   │   └── LabDateCategory.cs                          # Diperbarui — PlannedDate = 4
│   ├── Models/
│   │   ├── LabOrder.cs                                 # Diperbarui — PlannedDate
│   │   └── LabOrderReschedule.cs                       # Baru
│   ├── Seeders/
│   │   └── LabOrderReschedulePermissionSeeder.cs       # Baru
│   └── Services/
│       ├── LabOrderService.cs                          # Diperbarui
│       ├── LabMonitoringService.cs                     # Diperbarui
│       └── LabRescheduleEligibility.cs                 # Baru
├── Repositories/
│   ├── ApplicationDbContext.cs                         # Diperbarui — DbSet
│   └── Configurations/HealthServices/
│       ├── LabOrderConfiguration.cs                    # Diperbarui — di akar HealthServices/: utang teknis, jangan dipindah
│       └── LaboratoryManagement/
│           └── LabOrderRescheduleConfiguration.cs      # Baru
├── Migrations/
│   └── <timestamp>_AddLabOrderPlannedDateAndReschedule.cs  # Baru (+ Designer, snapshot)
└── Program.cs                                          # Diperbarui — satu baris seeder
```

### 33.6 Status model dan dampak migration

| Model | Status | Yang berubah | Dampak migration |
|---|---|---|---|
| `LabOrder` | **Diperbarui** | **Satu kolom:** `PlannedDate` `date` **NOT NULL**, tanpa nilai bawaan basis data (diisi aplikasi). **Satu index:** `IX_LabOrder_PlannedDate` | Tambah kolom nullable → isi data lama → ubah ke NOT NULL → index (33.7) |
| `LabOrderReschedule` | **Baru** | Seluruh kolom (data dictionary bagian 24) | `CreateTable` + FK `Restrict` + index `(LabOrderId, OccurredAt)` |
| `LabSpecimen`, `LabOrderedProcedure`, `LabExamination`, `LabTransitionHistory` | `Sudah ada` | Nol | Nol |
| `RegPatientEncounter`, `McuOrderComponent` | `Sudah ada` — milik modul lain | Nol — hanya dibaca | Nol |

### 33.7 Rencana migration dan urutan rilis

**Migration tunggal `AddLabOrderPlannedDateAndReschedule`**, dibangkitkan di atas snapshot terkini; diterapkan ke devYoga
lewat skrip per migration **hanya atas instruksi pemilik**.

| Langkah dalam `Up` | Isi |
|---:|---|
| 1 | `AddColumn` `LabOrder.PlannedDate` `date` **nullable** |
| 2 | Isi data lama: `UPDATE "LabOrder" SET "PlannedDate" = (COALESCE("RequestedAt", "CreateDateTime") AT TIME ZONE 'Asia/Jakarta')::date WHERE "PlannedDate" IS NULL` — tanggal diminta **WIB** (`LAB-DEC-253`). **Tidak** menulis `LabOrderReschedule` (A9.10) |
| 3 | `AlterColumn` `PlannedDate` menjadi **NOT NULL** |
| 4 | `CreateIndex` `IX_LabOrder_PlannedDate` |
| 5 | `CreateTable` `LabOrderReschedule` + FK + index |

| Rilis | Isi | Tanpa henti layanan? | Mundur |
|---:|---|:---:|---|
| 1 | Migration | Ya bila tabel `LabOrder` kecil — `UPDATE` menyentuh setiap baris dan `AlterColumn NOT NULL` memindai tabel; devYoga ±30 order. **Produksi:** jalankan di luar jam sibuk Lab | `Down`: hapus tabel `LabOrderReschedule`, index, dan kolom — **riwayat jadwal ulang ikut hilang**; lakukan hanya sebelum fitur dipakai |
| 2 | Deploy kode: pembuatan pesanan mengisi `PlannedDate` → kelayakan, daftar pantau, kiosk → endpoint jadwal ulang → seeder izin | Ya | Kode sebelumnya; kolom tetap ada (aman — kode lama tidak membacanya, tetapi **pesanan baru dari kode lama akan gagal NOT NULL**: kembali mundur kode **harus** bersama `Down`, atau kolom diubah nullable lebih dulu) |
| 3 | Langkah rilis: admin memberi `LabOrder : Reschedule` kepada jabatan **Kepala Instalasi Laboratorium** lewat Role Access — **baca set jabatan lebih dulu**, POST menimpa seluruh set (`LAB-DEC-274`) | — | Cabut kebijakan |

**Contoh pengisian data lama.** Pesanan contoh `LAB-RSMMC-900025` (samaran) diminta `2026-10-08 18:30 UTC` (= 9 Oktober 01.30 WIB) → `PlannedDate`
**2026-10-09**, bukan 2026-10-08.

### 33.8 Rencana data master awal

**Nol data induk baru.**

| Data | Isi minimum | Sumber |
|---|---|---|
| Kebijakan `LabOrder : Reschedule` | Setiap jabatan pemegang `LabOrder : Hold` — di devYoga: *Analis Laboratorium* | Seeder sekali jalan (33.4) |
| Kebijakan Kepala Instalasi | `LabOrder : Reschedule` bagi *Kepala Instalasi Laboratorium* | Langkah rilis 3 |
| Data uji | Pesanan `Confirmed` berwadah `Planned` bertanggal lampau; pesanan bertaut MCU di luar paket; pesanan CITO belum berwadah; wadah `Rejected` lalu ambil ulang | Tahap uji, **izin tulis tersendiri** (`LAB-RCG-001` r14 0I.4) |

### 33.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Menulis jadwal ulang ke `LabTransitionHistory` | `ToStatus` wajib dan bermakna perpindahan status; laporan pembatalan dan Beranda menyaring tabel itu. Tabel tersendiri menutup `ARCH-GAP-LAB-17` tanpa menyentuh `INV-58` — **usulan 33.10 no. 1** |
| Status `Rescheduled` pada `LabOrderStatus` | `LAB-DEC-257`, A9.8 |
| Kolom `RescheduleCount` tersimpan | Dihitung dari `LabOrderReschedule` — angka tersimpan dapat basi |
| Kolom *Terlewat* tersimpan atau job harian | A7.5, `LAB-DEC-260` — dihitung saat dibaca |
| Kolom jam/sesi pada tanggal rencana | `LAB-DEC-263` |
| Endpoint pencabutan CITO permintaan | `LAB-DEC-271` |
| Penjaga tanggal pada perencanaan/pengambilan wadah | `LAB-DEC-259` — penanda, bukan penghalang |
| Tulis ke `McuOrderComponent` | `LAB-DEC-272` |
| `AvailableActions` pada DTO Lab | `LAB-DEC-273` — pola Lab memakai penanda kelayakan + izin |
| Pilihan tanggal pada layar dokter | `S20-2`, `LAB-COORD-023` |

### 33.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Keenam butir disetujui 2026-11-25** oleh Yoga Aji Pratama selaku pemilik modul, bersama `LAB-API-v1` `r50`,
> `LAB-PERM-v1` revision 18, `LAB-VAL-v1` `r22`, dan `LAB-STATE-v1` `r12`, lewat pesan *"setuju semua sesuai rekomendasi,
> lanjut plan-module-delivery"*. Yang disetujui adalah **kolom "Usulan rancangan"** di bawah.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Tempat riwayat jadwal ulang** (`ARCH-GAP-LAB-17`) | **Tabel baru `LabOrderReschedule`** dengan kolom tanggal lama dan baru | Memperluas `LabTransitionHistory` dengan dua kolom tanggal nullable dan aksi `Order.Reschedule` (`FromStatus` = `ToStatus`) — setiap pembaca riwayat wajib menyaring aksi itu |
| 2 | **Versi pada permintaan jadwal ulang** (`ARCH-GAP-LAB-18`) | `version` **opsional** pada `RescheduleLabOrderRequest`; bila dikirim dan berbeda → `409` *Pesanan ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.* (`VAL-165`). FE selalu mengirimnya | Tanpa versi — dua petugas dapat saling menimpa tanggal; keduanya tetap tercatat |
| 3 | **Riwayat sebagai endpoint tersendiri** | `GET {id}/reschedules` (`LabOrder : Read`); detail pesanan hanya membawa `rescheduleCount` | Riwayat ditanam di `LabOrderDetailResponse` — respons detail membesar bagi setiap pemanggil |
| 4 | **Pencatatan teknis** | `InfoAsync` *"Pesanan {OrderNumber} dijadwalkan ulang dari {lama} ke {baru} oleh pengguna {ActorUserId}."* — **tanpa** alasan dan identitas pasien (alasan dapat menyebut kondisi pasien); isi di teks pesan, bukan payload | Mencatat alasan juga — berisiko memuat data klinis di log |
| 5 | **Isi awal pesanan lama bukan peristiwa** (A9.10) | Pengisian migration **tidak** menulis `LabOrderReschedule`; `rescheduleCount` pesanan lama = 0 | Menulis satu peristiwa *isi awal* per pesanan — riwayat berisi baris tanpa keputusan manusia |
| 6 | **Daftar pantau: `includeOverdue`** | Parameter `includeOverdue` (bawaan `false`) — hanya berlaku bersama `dateCategory=PlannedDate`; layar daftar kerja mengirim `true` | Pesanan terlewat dicari dengan memperlebar periode — melanggar maksud `LAB-DEC-260` |

### 33.11 Keamanan, privasi, dan pencatatan

- **Izin ditegakkan di server.** `PUT {id}/reschedule` dijaga `LabOrder : Reschedule`; penanda `canReschedule` dihitung
  **tanpa** melihat izin dan tidak pernah dipakai sebagai pengganti pemeriksaan izin (`INV-67`).
- **Alasan jadwal ulang dapat menyebut kondisi pasien** (*belum puasa*, *hemolisis*) — ditampilkan hanya kepada pemegang
  `LabOrder : Read`, **tidak** masuk log (33.10 no. 4).
- **Kiosk** (`KioskReadPolicy`) menerima `plannedDate`, `isEarly`, `isOverdue` — **tanpa** alasan dan **tanpa** riwayat.
- Penjaga lintas modul hanya membaca; nol tulis ke Registrasi atau MCU.

### 33.12 Traceability bagian 33

| Rancangan | Keputusan | Arsitektur domain | Kontrak | AC |
|---|---|---|---|---|
| `LabOrder.PlannedDate`, isi awal | `LAB-DEC-252`, `253`, `263` | `LAB-DC-066`, `INV-68` | `LAB-API-v1` `r50` 45.3, 45.4 | `AC-338`, `AC-339` |
| `LabOrderReschedule`, `RescheduleAsync` | `LAB-DEC-252`, `256`, `264` | `LAB-DC-067`, `INV-61`, `INV-66`, `INV-69` | `r50` 45.3; `LAB-VAL-v1` `r22` | `AC-338`, `AC-342`, `AC-349` |
| `LabRescheduleEligibility` | `LAB-DEC-261`, `270`..`273`, `275`, `276` | `LAB-DC-068`, `INV-62`..`INV-65`, `INV-67` | `r22`; `LAB-STATE-v1` `r12` | `AC-341`, `AC-347`, `AC-348`, `AC-350`, `AC-353`, `AC-355` |
| Status tidak berubah | `LAB-DEC-257` | A9.8 | `r12` | `AC-343` |
| Daftar pantau: kategori, *Terlewat*, penanda | `LAB-DEC-258`, `260`, `273`, `277` | `LAB-DC-069`, `INV-67` | `r50` 45.5 | `AC-344`, `AC-346`, `AC-353`, `AC-356` |
| Penanda bukan penghalang | `LAB-DEC-259` | `INV-68` | — (nol penjaga) | `AC-345` |
| Kiosk | `LAB-DEC-266` | A9.11 | `r50` 45.6 | `AC-351` |
| `LabOrder : Reschedule`, seeder | `LAB-DEC-254`, `274` | A9.9 | `LAB-PERM-v1` rev 18 | `AC-340`, `AC-354` |
| Riwayat terbaca | `LAB-DEC-268` | A9.10 | `r50` 45.3 | `AC-352` |
| Ruas opsional pembuatan pesanan | `LAB-DEC-253`, `269` | A9.11 | `r50` 45.4 | `AC-339` |

## 34. Rancangan 2026-11-27 — `S17-1` penyerahan hasil Laboratorium kepada pasien (`BE-LAB-41`)

Bagian ini menurunkan `LAB-DA-001` **revision 13 bagian A10** ke rancangan backend dan **menggantikan bagian 13**
(rancangan `LabResultDelivery` 2026-09-17) dengan mempertahankan intinya: log pengiriman, angka turunan, snapshot nomor
tujuan, dan peringatan FK pelaku 13.7. Yang dirancang: **satu aggregate baru** (`AGG-LAB-04` Dokumen Hasil untuk Pasien)
dalam **empat tabel**, **dua tabel setelan** milik Laboratorium, **satu pembangkit dokumen** PDF, **satu aturan gerbang
bersama**, **dua belas endpoint baru** dalam dua controller, perluasan baris daftar pantau, **lima aksi izin baru**, dan
**satu migration**.

*Contoh yang dipakai sepanjang bagian ini:* order `LAB-RSMMC-900040` (nomor samaran; Darah Lengkap + Gula Darah Puasa,
Patologi Klinik) dinyatakan *Selesai* Senin 2 Desember 2026 10.05 WIB; dokumen versi 1 bernomor `PK-26-000123-V1` terbit.
Patologi Klinik sudah diaktifkan Kepala Instalasi pukul 08.00. Pukul 10.20 Gilang (Analis) mengirim lewat WhatsApp ke
`6281234567890` dan mencatat **Terkirim**.

### 34.0 Identitas dan gerbang masukan

| Butir | Isi |
|---|---|
| Status | **`draft`** — dokumen arsitektur. **Keempat kontraknya (`LAB-API-v1` `r51`, `LAB-PERM-v1` revision 19, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13`) dan kedua belas butir 34.10 disetujui 2026-11-27** |
| Masukan | `00-interview-decisions.md` **revisi 147** (`LAB-DEC-278`..`LAB-DEC-298`, `AC-357`..`AC-376`); `LAB-RCG-001` **revision 16** bagian 0J; `LAB-DA-001` **revision 13** bagian A10; capability map **revision 11** (`CAP-P34-01`..`18`) |
| SHA | Backend **`693941d5`** (branch `yoga`), frontend **`48680f6de`** (branch `YogaV2`). Capability map dipindai pada `cce1dbf5`/`11b3aaece`; pergeserannya diperiksa terbatas pada closure pass putaran 35 — nol perubahan pada butir ini |
| Gerbang | Requirement `READY_FOR_DOMAIN_DESIGN` (0J.9); arsitektur `DOMAIN_ARCHITECTURE_READY` (A10.15) |
| Yang dirancang | Dokumen hasil berversi dan arsipnya; *Preview*; gerbang penyerahan; aktivasi per disiplin; daftar pemeriksaan sensitif dan persetujuan kedua; salinan WhatsApp bersandi; pencatatan kirim; angka *Terkirim ke Pasien* dan *Perlu kirim ulang*; izin dan seeder |
| Yang **tidak** dirancang | `S17-2` halaman verifikasi QR publik dan tautan aman (`LAB-COORD-015`); gerbang WhatsApp otomatis (`LAB-COORD-011`); pemicu versi 2 (koreksi `S6`, `LAB-COORD-018`); Patologi Anatomi (`LAB-DEC-288`); tata letak layar (`03-frontend-architecture.md`) |
| Skema | **Enam tabel baru**, nol kolom pada tabel yang ada. Satu migration tanpa pengisian data lama (34.7) |

### 34.1 Bounded context, invariant, dan batas transaksi

| Butir | Isi |
|---|---|
| Bounded context | `BC-LAB`. **Baca** dari data induk pasien (nomor WhatsApp, tanggal lahir, No. RM, nama — lewat kunjungan), `BC-MD` (jenis pemeriksaan). `BC-PLAT` menyediakan `QuestPDF`, `QRCoder`, penyimpanan privat, izin, pelaku, pencatat |
| Aggregate | **`AGG-LAB-04` baru**: `LabPatientResultDocument` (root) + `LabPatientResultVersion` + `LabPatientResultApproval` + `LabPatientResultDelivery`. `AGG-LAB-01` Pesanan **hanya dibaca** |
| Invariant | `INV-70`..`INV-81` (A10.5); pola satu rumus `INV-57`/`INV-67` |
| Transaksi | **Terbit versi:** satu transaksi menulis dokumen (bila belum ada) + versi; berkas ditulis **sebelum** commit, dihapus bila commit gagal. **Persetujuan:** satu sisipan. **Catat kirim:** satu sisipan. **Aktivasi:** satu sisipan peristiwa. Tidak ada transaksi yang menyentuh `LabOrder` |
| Konkurensi | Keunikan `(DocumentId, VersionNumber)` dan satu dokumen per order (index unik tersaring) menjaga terbit ganda; `ClientRequestId` unik menjaga klik ganda catat kirim (34.10 no. 4); `LabPatientResultDocument.Version` sebagai token konkurensi saat versi berganti kelak |
| Rollback | Penolakan apa pun terjadi sebelum tulis. Kegagalan bangkit PDF atau simpan berkas → nol baris versi; order tetap *Selesai* (`LAB-DEC-183` butir 5) |

**Kapan versi 1 terbit (`ARCH-GAP-LAB-20`, usulan 34.10 no. 1).** Sesudah `PUT /lab-orders/{id}/complete` **berhasil
commit**, `LabOrderService.CompleteAsync` memanggil `LabPatientResultDocumentService.TryIssueFirstVersionAsync` di luar
transaksi penyelesaian; kegagalannya dicatat dan **tidak** mengubah respons `complete`. Setiap pembaca dokumen
(ringkasan, berkas, persiapan WhatsApp) memanggil `EnsureIssuedAsync` yang menerbitkan bila belum ada — sehingga order
yang sudah *Selesai* sebelum fitur ini (devYoga: order lama) memperoleh versi 1 saat pertama dibuka, **tanpa** pengisian
data lama. `IssuedAt` = waktu terbit sebenarnya; waktu selesai order tetap dibaca dari pesanan.

**Isi dokumen dibekukan.** Hasil yang dirilis terkunci (`VAL-143`), sehingga PDF yang dibangkitkan kapan pun dari hasil
dirilis berisi sama. PDF versi disimpan **sekali** dan dilayani dari arsip, tidak dibangkitkan ulang.

### 34.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Dokumen hasil untuk pasien, versinya, persetujuan, catatan pengiriman | **Laboratorium** (`AGG-LAB-04`) — **baru** | Ya | — pemiliknya Laboratorium |
| Aktivasi penyerahan per disiplin | **Laboratorium** (`LabPatientDeliveryActivation`) — **baru** | Ya | — |
| Daftar pemeriksaan sensitif | **Laboratorium** (`LabSensitiveProcedure`) — **baru**, merujuk `MstProcedure` | Ya | **Tidak** — penanda tidak ditulis ke `MstProcedure` |
| Status *Selesai*, disiplin, nomor cetak, nomor order | Laboratorium (`LabOrder`) | Ya — **baca** | Tidak |
| Hasil, validasi, rilis, perilis | Laboratorium (`LabExamination` dan hasil Mikrobiologi) | Ya — **baca** (isi dokumen, `INV-74`) | Tidak |
| Setelan disiplin (label konsultan, awalan nomor cetak) | Laboratorium (`LabDisciplineSetting`) | Ya — **baca** (kepala dokumen) | Tidak — **tidak** diperluas (34.10 no. 2) |
| Dokumen hasil per rilis di rekam medis | **Rekam Medis** (`LAB-DC-057`) | **Tidak** | Tidak — dokumen pasien bukan dokumen RM kedua |
| Nomor WhatsApp, tanggal lahir, No. RM, nama pasien | **Manajemen Pasien** (`MstPatient`) | Ya — **baca** lewat kunjungan | **Tidak** — nomor disalin hanya sebagai snapshot catatan kirim |
| Jenis pemeriksaan | **Master Data** (`MstProcedure`) | Ya — **baca** | Tidak |
| Pelaku | **Platform** (`Users`) | Ya — **baca** | Tidak |
| Kebijakan izin per departemen–jabatan | **Platform** (`SysAccessPolicies`) | Ya — seeder **menambah** baris | Tidak |
| Berkas PDF | **Platform** (penyimpanan privat, `FileStorage:PrivateRootPath`) | Ya — tulis/baca berkas | Tidak — metadata di `LabPatientResultVersion` |

### 34.3 Class diagram

**Diagram 1 — aggregate `AGG-LAB-04` (milik `BC-LAB`).**

```mermaid
classDiagram
    class LabPatientResultDocument {
        <<Baru · root>>
        +Guid Id
        +Guid LabOrderId
        +LabDiscipline Discipline
        +int CurrentVersionNumber
        +int Version
    }
    class LabPatientResultVersion {
        <<Baru>>
        +Guid Id
        +Guid DocumentId
        +int VersionNumber
        +string DocumentNumber
        +LabPatientResultVersionStatus Status
        +DateTime IssuedAt
        +string VerificationToken
        +DateTime? TokenRevokedAt
        +string StoragePath
        +string FileSha256
        +long FileSizeBytes
    }
    class LabPatientResultApproval {
        <<Baru>>
        +Guid Id
        +Guid VersionId
        +LabPatientResultApprovalDecision Decision
        +string? Reason
        +Guid DecidedByUserId
        +DateTime DecidedAt
    }
    class LabPatientResultDelivery {
        <<Baru>>
        +Guid Id
        +Guid DocumentId
        +Guid VersionId
        +LabPatientResultDeliveryChannel Channel
        +LabPatientResultDeliveryOutcome Outcome
        +LabPatientResultDeliveryFailureReason? FailureReason
        +string? FailureNote
        +string DestinationSnapshot
        +Guid RecordedByUserId
        +DateTime RecordedAt
        +Guid ClientRequestId
    }
    class LabOrder {
        <<Sudah ada · baca>>
        +LabOrderStatus OrderStatus
        +LabDiscipline Discipline
        +string? LabReportNumber
    }
    LabOrder "1" --> "0..1" LabPatientResultDocument
    LabPatientResultDocument "1" --> "1..*" LabPatientResultVersion
    LabPatientResultVersion "1" --> "0..*" LabPatientResultApproval
    LabPatientResultVersion "1" --> "0..*" LabPatientResultDelivery
```

**Diagram 2 — setelan Laboratorium.**

```mermaid
classDiagram
    class LabPatientDeliveryActivation {
        <<Baru · peristiwa>>
        +Guid Id
        +LabDiscipline Discipline
        +bool Enabled
        +string Reason
        +bool SensitiveListConfirmed
        +Guid ChangedByUserId
        +DateTime ChangedAt
    }
    class LabSensitiveProcedure {
        <<Baru · rujukan>>
        +Guid Id
        +Guid ProcedureId
        +string? Note
        +string? RemovalReason
    }
    class MstProcedure {
        <<BC-MD · Sudah ada · baca>>
        +Guid Id
    }
    MstProcedure "1" --> "0..1" LabSensitiveProcedure : ditandai sensitif
```

**Diagram 3 — aturan, layanan, dan controller.**

```mermaid
classDiagram
    class LabPatientDeliveryGate {
        <<Baru · static>>
        +Evaluate(snapshot) LabPatientDeliveryVerdict
    }
    class LabPatientDeliveryVerdict {
        <<Baru · record>>
        +bool CanDeliver
        +string? BlockReasonCode
        +string? BlockReason
    }
    class LabWhatsAppNumberNormalizer {
        <<Baru · static>>
        +TryNormalize(raw) string?
    }
    class LabPatientResultDocumentService {
        <<Baru>>
        +TryIssueFirstVersionAsync(orderId)
        +EnsureIssuedAsync(orderId)
        +GetSummaryAsync(orderId)
        +GetPreviewAsync(orderId)
        +GetVersionFileAsync(orderId, n, purpose)
        +GetWhatsAppPreparationAsync(orderId)
        +GetWhatsAppFileAsync(orderId, n)
        +RecordDeliveryAsync(orderId, request)
        +DecideApprovalAsync(orderId, n, request)
    }
    class LabPatientResultPdfRenderer {
        <<Baru>>
        +RenderFinal(content, version) byte[]
        +RenderPreview(content) byte[]
        +LockForEditing(pdf, userPassword?) byte[]
    }
    class LabPatientResultFileStore {
        <<Baru>>
        +SaveAsync(bytes) StoredFile
        +OpenAsync(path) Stream
    }
    class LabPatientDeliverySettingService {
        <<Baru>>
        +GetAsync()
        +ChangeActivationAsync(discipline, request)
        +GetActivationHistoryAsync(discipline)
        +AddSensitiveProcedureAsync(request)
        +RemoveSensitiveProcedureAsync(id, request)
    }
    class LabPatientResultController { <<Baru>> }
    class LabPatientDeliverySettingController { <<Baru>> }
    class LabOrderService { <<Diperbarui>> +CompleteAsync «memicu terbit» }
    class LabMonitoringService { <<Diperbarui>> +GetByDisciplineAsync «angka, penanda, gerbang» }
    LabPatientResultController --> LabPatientResultDocumentService
    LabPatientDeliverySettingController --> LabPatientDeliverySettingService
    LabPatientResultDocumentService --> LabPatientDeliveryGate
    LabPatientResultDocumentService --> LabPatientResultPdfRenderer
    LabPatientResultDocumentService --> LabPatientResultFileStore
    LabPatientResultDocumentService --> LabWhatsAppNumberNormalizer
    LabMonitoringService --> LabPatientDeliveryGate
    LabOrderService --> LabPatientResultDocumentService
    LabPatientDeliveryGate --> LabPatientDeliveryVerdict
```

### 34.4 Penjelasan setiap class

| Class | Status | Lokasi file | Tanggung jawab |
|---|---|---|---|
| `LabPatientResultDocument` | **Baru** | `Areas/HealthServices/LaboratoryManagement/Models/LabPatientResultDocument.cs` | Root `AGG-LAB-04`: satu per order (`INV-70`). `[Table("LabPatientResultDocument", Schema = "public")]`, mewarisi `IdentityModel`. Navigasi `Versions`, `Deliveries` |
| `LabPatientResultVersion` | **Baru** | `…/Models/LabPatientResultVersion.cs` | Satu terbitan beku: nomor dokumen, status, token, berkas. Tidak pernah dihapus; hanya `Status`, `TokenRevokedAt`, `SupersededAt` yang berubah, dan hanya saat versi berikutnya terbit (`INV-72`) |
| `LabPatientResultApproval` | **Baru** | `…/Models/LabPatientResultApproval.cs` | Satu keputusan penyetuju kedua per baris; tidak pernah diubah (`INV-74`) |
| `LabPatientResultDelivery` | **Baru** — menggantikan rancangan `LabResultDelivery` bagian 13 | `…/Models/LabPatientResultDelivery.cs` | Satu upaya kirim; tidak pernah diubah atau dihapus (`INV-75`) |
| `LabPatientDeliveryActivation` | **Baru** | `…/Models/LabPatientDeliveryActivation.cs` | Satu baris per perubahan aktivasi; keadaan kini = baris terbaru per disiplin; tanpa baris = **nonaktif** (`INV-80`) |
| `LabSensitiveProcedure` | **Baru** | `…/Models/LabSensitiveProcedure.cs` | Penanda sensitif milik Lab atas satu `MstProcedure`; pencabutan = tanda hapus beralasan, penandaan ulang = baris baru |
| Enum `LabPatientResultVersionStatus`, `LabPatientResultApprovalDecision`, `LabPatientResultDeliveryChannel`, `LabPatientResultDeliveryOutcome`, `LabPatientResultDeliveryFailureReason` | **Baru** | `…/Enums/LabPatientResultEnums.cs` | Nilai di 34.6 |
| `LabPatientResultDocumentConfiguration` + tiga konfigurasi anak, `LabPatientDeliveryActivationConfiguration`, `LabSensitiveProcedureConfiguration` | **Baru** | `Repositories/Configurations/HealthServices/LaboratoryManagement/` | FK, index, `DeleteBehavior.Restrict` (data dictionary bagian 25) |
| `ApplicationDbContext` | **Diperbarui** | `Repositories/ApplicationDbContext.cs` | Enam `DbSet` |
| `LabPatientDeliveryGate` | **Baru** | `…/Services/LabPatientDeliveryGate.cs` | **Satu rumus gerbang** (`INV-73`), statis tanpa akses basis data; potret disusun pemanggil dengan proyeksi. Urutan penilaian di bawah |
| `LabPatientDeliveryVerdict` | **Baru** | Berkas yang sama | `CanDeliver`, `BlockReasonCode`, `BlockReason` |
| `LabWhatsAppNumberNormalizer` | **Baru** | `…/Services/LabWhatsAppNumberNormalizer.cs` | Aturan `LAB-DEC-292` disalin dari `normalizeWhatsAppPhone` FE — satu aturan di backend, FE tidak menormalkan ulang |
| `LabPatientResultContentReader` | **Baru** | `…/Services/LabPatientResultContentReader.cs` | Merakit isi dokumen per order dari hasil **dirilis** PK/Mikrobiologi — adapter atas `LabMedicalRecordDocumentSource` dan proyeksi formulir hasil (`CAP-P34-03`), satu kueri per order (tanpa N+1) |
| `LabPatientResultPdfRenderer` | **Baru** | `…/Services/LabPatientResultPdfRenderer.cs` | Templat lembar hasil pasien (`LAB-EVD-005`, `CAP-P34-04`) dengan `QuestPDF` + QR `QRCoder`; *Preview* bertanda air *BELUM FINAL — bukan untuk pasien* tanpa QR; `LockForEditing` = pola `EncryptPdf` Payroll (`CAP-P34-02`): kunci pemilik acak, `AllowContentExtraction/Annotation/Assembly/FillingForms = false`, `AllowPrinting = true`; sandi pembuka hanya bagi salinan WhatsApp |
| `LabPatientResultFileStore` | **Baru** | `…/Services/LabPatientResultFileStore.cs` | Pola `RadOrderImageService.TryResolvePrivateRoot` (`CAP-P34-11`): menolak folder privat di dalam folder publik; jalur relatif `lab-patient-results/{yyyy}/{MM}/{guid}.pdf`; SHA-256 dan ukuran |
| `LabPatientResultDocumentService` | **Baru** | `…/Services/LabPatientResultDocumentService.cs` | Terbit (membuka transaksi), ringkasan, berkas, persiapan dan berkas WhatsApp, catat kirim (sisipan), keputusan persetujuan (sisipan). Seluruh tindakan memeriksa ulang gerbang |
| `LabPatientDeliverySettingService` | **Baru** | `…/Services/LabPatientDeliverySettingService.cs` | Aktivasi (sisipan peristiwa), riwayat aktivasi, daftar sensitif (tambah/cabut) |
| `LabPatientResultController` | **Baru** | `…/Controllers/LabPatientResultController.cs` | Tujuh endpoint (`LAB-API-v1` `r51` 46.2). Galat: `KeyNotFoundException` → `404`; `LabPatientResultConflictException` → `409` dengan `code`; `LabPatientResultValidationException` → `422` |
| `LabPatientDeliverySettingController` | **Baru** | `…/Controllers/LabPatientDeliverySettingController.cs` | Lima endpoint (46.3) |
| `LabPatientResultDtos` | **Baru** | `…/DTOs/LabPatientResultDtos.cs` | DTO 46.2–46.3 |
| `LabMonitoringDtos` | **Diperbarui** | `…/DTOs/LabMonitoringDtos.cs` | `LabMonitoringItemResponse` + `PatientResultSentCount`, `PatientResultNeedsResend`, `PatientDeliveryAvailable`, `PatientDeliveryBlockReasonCode`, `PatientDeliveryBlockReason` |
| `LabMonitoringService` | **Diperbarui** | `…/Services/LabMonitoringService.cs` | Ruas baru diproyeksikan **di dalam proyeksi yang sama** (pelajaran `BE-LAB-33`, bagian 13.1) |
| `LabOrderService` | **Diperbarui** | `…/Services/LabOrderService.cs` | `CompleteAsync` memanggil `TryIssueFirstVersionAsync` sesudah commit |
| `LabPatientResultPermissionSeeder` | **Baru** | `…/Seeders/LabPatientResultPermissionSeeder.cs` | Sekali jalan: salin kebijakan aktif `LabOrder : Hold` ke `LabPatientResult : Send` dan `LabPatientResult : Print` (34.10 no. 8) — pola `LabOrderReschedulePermissionSeeder` |
| `Program.cs` | **Diperbarui** | `Program.cs` | Daftar DI layanan baru; `RunStartupSeederAsync("LabPatientResultPermissionSeeder", …)` sesudah `AccessMenuSeeder` |
| Konfigurasi | **Diperbarui** | `appsettings.json` | `LabPatientResult:VerificationBaseUrl` (kosong bawaan — 34.10 no. 12); `FileStorage:PrivateRootPath` **sudah ada** |

**Isi `LabPatientDeliveryGate.Evaluate` — urutan dan pesan.** Urutan ini juga urutan penjaga pada setiap tindakan
penyerahan, supaya penanda dan penolakan selalu memberi alasan yang sama (`INV-73`).

| Urutan | Syarat | `BlockReasonCode` | Pesan bagi pengguna | Dasar |
|---:|---|---|---|---|
| 1 | Disiplin order Patologi Anatomi, **atau kosong** (`LabOrder.Discipline` nullable — pesanan lama) | `DisciplineNotSupported` | *Penyerahan hasil Patologi Anatomi belum tersedia.* / *Disiplin order ini belum ditetapkan; hasil tidak dapat diserahkan.* | `LAB-DEC-288`; fail-closed |
| 2 | Order bukan `Completed` | `OrderNotCompleted` | *Hasil baru dapat diserahkan sesudah seluruh pemeriksaan dirilis dan order berstatus Selesai.* | `INV-71` |
| 3 | Order *Selesai* tetapi versi berlaku belum ada (terbit gagal) | `DocumentNotReady` | *Dokumen hasil sedang disiapkan. Coba lagi beberapa saat.* | 34.1 |
| 4 | Disiplin belum diaktifkan | `DeliveryNotActivated` | *Penyerahan hasil ke pasien belum diaktifkan untuk {Patologi Klinik/Mikrobiologi}.* | `LAB-DEC-295` |
| 5 | Order memuat pemeriksaan tak-batal yang `ProcedureId`-nya ada di daftar sensitif **dan** keputusan terbaru versi berlaku bukan *Disetujui* | `SensitiveApprovalPending` / `SensitiveApprovalRejected` | *Menunggu persetujuan penyerahan hasil sensitif.* / *Penyerahan hasil sensitif ditolak: {alasan}.* | `INV-73`, `INV-74` |

Daftar sensitif dibaca **saat dinilai**, tidak dibekukan pada versi: pemeriksaan yang ditandai sensitif sesudah versi
terbit tetap menahan penyerahan berikutnya (fail-closed).

**Penjaga tambahan khusus kirim WhatsApp** (bukan bagian gerbang, sebab cetak/unduh tidak memerlukannya):

| Urutan | Syarat | Kode | Pesan | Dasar |
|---:|---|---|---|---|
| 6 | Nomor WhatsApp data induk kosong | `PatientPhoneMissing` | *Nomor WhatsApp pasien belum tercatat — perbarui di data pasien.* | `INV-77` |
| 7 | Nomor gagal dinormalkan | `PatientPhoneInvalid` | *Nomor WhatsApp pasien tidak valid — perbarui di data pasien.* | `LAB-DEC-292` |
| 8 | Tanggal lahir kosong | `PatientBirthDateMissing` | *Tanggal lahir pasien belum tercatat — perbarui di data pasien.* | `INV-78` |

**Contoh.** `LAB-RSMMC-900040`: PK aktif, tanpa pemeriksaan sensitif, versi 1 berlaku → `CanDeliver = true`. Seandainya
order itu memuat *Anti-HIV* yang ditandai sensitif dan belum disetujui → `CanDeliver = false`, `SensitiveApprovalPending`.

### 34.5 Arsitektur folder

```text
NewQuilvianSystemBackend/
├── Areas/HealthServices/LaboratoryManagement/
│   ├── Controllers/
│   │   ├── LabPatientResultController.cs                 # Baru — 7 endpoint
│   │   └── LabPatientDeliverySettingController.cs        # Baru — 5 endpoint
│   ├── DTOs/
│   │   ├── LabPatientResultDtos.cs                       # Baru
│   │   └── LabMonitoringDtos.cs                          # Diperbarui — 5 ruas baris
│   ├── Enums/
│   │   └── LabPatientResultEnums.cs                      # Baru — 5 enum
│   ├── Models/
│   │   ├── LabPatientResultDocument.cs                   # Baru
│   │   ├── LabPatientResultVersion.cs                    # Baru
│   │   ├── LabPatientResultApproval.cs                   # Baru
│   │   ├── LabPatientResultDelivery.cs                   # Baru
│   │   ├── LabPatientDeliveryActivation.cs               # Baru
│   │   └── LabSensitiveProcedure.cs                      # Baru
│   ├── Seeders/
│   │   └── LabPatientResultPermissionSeeder.cs           # Baru
│   └── Services/
│       ├── LabPatientDeliveryGate.cs                     # Baru
│       ├── LabWhatsAppNumberNormalizer.cs                # Baru
│       ├── LabPatientResultContentReader.cs              # Baru
│       ├── LabPatientResultPdfRenderer.cs                # Baru
│       ├── LabPatientResultFileStore.cs                  # Baru
│       ├── LabPatientResultDocumentService.cs            # Baru
│       ├── LabPatientDeliverySettingService.cs           # Baru
│       ├── LabOrderService.cs                            # Diperbarui — CompleteAsync
│       └── LabMonitoringService.cs                       # Diperbarui — proyeksi baris
├── Repositories/
│   ├── ApplicationDbContext.cs                           # Diperbarui — 6 DbSet
│   └── Configurations/HealthServices/LaboratoryManagement/
│       ├── LabPatientResultDocumentConfiguration.cs      # Baru
│       ├── LabPatientResultVersionConfiguration.cs       # Baru
│       ├── LabPatientResultApprovalConfiguration.cs      # Baru
│       ├── LabPatientResultDeliveryConfiguration.cs      # Baru
│       ├── LabPatientDeliveryActivationConfiguration.cs  # Baru
│       └── LabSensitiveProcedureConfiguration.cs         # Baru
├── Migrations/
│   └── <timestamp>_AddLabPatientResultDelivery.cs        # Baru (+ Designer, snapshot)
├── appsettings.json                                      # Diperbarui — LabPatientResult:VerificationBaseUrl
└── Program.cs                                            # Diperbarui — DI + satu baris seeder
```

**Utang teknis yang dicatat, tidak dirapikan:** `TryResolvePrivateRoot` kini akan berada di **empat** salinan (Pasien,
Rujukan, Radiologi, Lab) — layanan bersama milik platform (`LAB-COORD-019`). `EncryptPdf` Payroll `private static` —
disalin, tidak diangkat ke berkas Payroll.

### 34.6 Status model dan dampak migration

| Model | Status | Yang berubah | Dampak migration |
|---|---|---|---|
| `LabPatientResultDocument` | **Baru** | Seluruh kolom (data dictionary 25.1) | `CreateTable`; FK `LabOrderId` `Restrict`; index unik tersaring `(LabOrderId) WHERE "IsDelete" = false` |
| `LabPatientResultVersion` | **Baru** | Seluruh kolom (25.2) | `CreateTable`; FK `DocumentId` `Restrict`; unik tersaring `(DocumentId, VersionNumber)`; unik tersaring `(VerificationToken)` |
| `LabPatientResultApproval` | **Baru** | Seluruh kolom (25.3) | `CreateTable`; FK `VersionId` `Restrict`, `DecidedByUserId` → `AspNetUsers` `Restrict`; index `(VersionId, DecidedAt)` |
| `LabPatientResultDelivery` | **Baru** | Seluruh kolom (25.4) | `CreateTable`; FK `DocumentId`, `VersionId` `Restrict`, `RecordedByUserId` → `AspNetUsers` `Restrict`; index `(DocumentId, Outcome)`; unik tersaring `(ClientRequestId)` |
| `LabPatientDeliveryActivation` | **Baru** | Seluruh kolom (25.5) | `CreateTable`; FK `ChangedByUserId` → `AspNetUsers` `Restrict`; index `(Discipline, ChangedAt)` |
| `LabSensitiveProcedure` | **Baru** | Seluruh kolom (25.6) | `CreateTable`; FK `ProcedureId` → `MstProcedure` `Restrict`; unik tersaring `(ProcedureId) WHERE "IsDelete" = false` |
| `LabOrder`, `LabExamination`, `LabDisciplineSetting`, `MstPatient`, `MstProcedure` | `Sudah ada` | **Nol** | Nol |

**Enum baru** (`LabPatientResultEnums.cs`), seluruhnya tanpa nilai bawaan — wajib diisi:

| Enum | Nilai |
|---|---|
| `LabPatientResultVersionStatus` | `Current = 1`, `Superseded = 2` |
| `LabPatientResultApprovalDecision` | `Approved = 1`, `Rejected = 2` |
| `LabPatientResultDeliveryChannel` | `WhatsAppManual = 1` — kanal lain menambah nilai, bukan kolom (bagian 13.4) |
| `LabPatientResultDeliveryOutcome` | `Sent = 1`, `Failed = 2` — `Pending`/`Delivered` hanya bersama gerbang otomatis kelak (`LAB-DEC-283`, `298`) |
| `LabPatientResultDeliveryFailureReason` | `NotRegisteredOnWhatsApp = 1`, `PatientRefused = 2`, `Other = 3` |

**Peringatan FK pelaku (bagian 13.7, `BE-EXT-05`) tetap berlaku.** `DecidedByUserId`, `RecordedByUserId`, dan
`ChangedByUserId` **wajib** dan selalu orang — tidak ada tindakan sistem pada ketiga tabel itu. Terbit versi adalah
tindakan sistem dan tidak menulis kolom pelaku.

### 34.7 Rencana migration dan urutan rilis

**Migration tunggal `AddLabPatientResultDelivery`**, dibangkitkan di atas snapshot terkini; enam `CreateTable` beserta
FK dan index. **Nol pengisian data lama** — order yang sudah *Selesai* memperoleh versi 1 saat pertama dibuka (34.1).
Diterapkan ke devYoga lewat skrip per migration **hanya atas instruksi pemilik**.

| Rilis | Isi | Tanpa henti layanan? | Mundur |
|---:|---|:---:|---|
| 1 | Migration | **Ya** — hanya tabel baru | `Down`: hapus keenam tabel — **seluruh versi, persetujuan, catatan kirim, dan jejak aktivasi hilang**; lakukan hanya sebelum aktivasi. Berkas di penyimpanan privat **tidak** ikut terhapus — hapus manual bila perlu |
| 2 | Deploy kode + konfigurasi `FileStorage:PrivateRootPath` (sudah ada) | Ya | Kode sebelumnya; tabel tetap ada dan tidak dibaca |
| 3 | Seeder izin berjalan saat startup | Ya | Cabut kebijakan lewat Role Access |
| 4 | **Langkah rilis:** admin memberi `LabPatientDeliverySetting : Read/Update` kepada *Kepala Instalasi Laboratorium* — baca set jabatan lebih dulu; POST menimpa seluruh set | — | Cabut kebijakan |
| 5 | **Aktivasi (bukan rilis teknis):** sesudah nota `LAB-OPEN-057` dijawab — Kepala Instalasi mengisi daftar sensitif, menunjuk penyetuju (`LabPatientResult : Approve` lewat Role Access), mengisi `VerificationBaseUrl`, lalu mengaktifkan per disiplin | — | Menonaktifkan disiplin |

### 34.8 Rencana data master awal

| Data | Isi minimum | Sumber |
|---|---|---|
| Aktivasi | **Nol baris** — tanpa baris berarti nonaktif; itu memang keadaan awal yang benar | `LAB-DEC-295` |
| Daftar pemeriksaan sensitif | **Ditetapkan Kepala Instalasi** (`LAB-OPEN-048`) — boleh kosong, tetapi aktivasi mewajibkan penegasan `sensitiveListConfirmed` | `LAB-DEC-294` |
| Kebijakan `LabPatientResult : Send/Print` | Setiap jabatan pemegang `LabOrder : Hold` — di devYoga: *Analis Laboratorium* | Seeder (34.4) |
| Kebijakan `LabPatientResult : Approve` | Ditunjuk Kepala Instalasi — **tidak** diberikan otomatis | `LAB-DEC-182`, `297` |
| Kebijakan `LabPatientDeliverySetting : Read/Update` | *Kepala Instalasi Laboratorium* | Langkah rilis 4 |
| Konfigurasi `LabPatientResult:VerificationBaseUrl` | Alamat dasar halaman verifikasi kelak — pemilik platform | 34.10 no. 12 |
| Data uji | Order PK *Selesai* berpasien dengan nomor `+62…` dan `08…`; pasien tanpa nomor; order bersensitif; order Mikrobiologi `Sementara`; order PA | Tahap uji, **izin tulis tersendiri** |

### 34.9 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Kolom `SentToPatientCount` pada `LabOrder` | Bagian 13.1 — angka turunan dari catatan kirim (`INV-76`) |
| Tabel `LabResultDelivery` di luar dokumen (rancangan bagian 13) | Catatan wajib menunjuk versi; tempatnya di dalam `AGG-LAB-04` (A10.16) |
| Status `Pending`/`Delivered`, antrean versi koreksi | `LAB-DEC-283`, `298` |
| Kolom aktivasi pada `LabDisciplineSetting` | `PUT lab-discipline-settings/{discipline}` menimpa baris utuh dengan `LabDisciplineSetting : Update`; aktivasi wajib berizin tersendiri dan berjejak (`LAB-DEC-296`) — usulan 34.10 no. 2 |
| Penanda sensitif pada `MstProcedure` | Milik `BC-MD`; Lab tidak menulis data induk modul lain |
| Membekukan *memuat sensitif* pada versi | Daftar dibaca saat dinilai — fail-closed (34.4) |
| Menyimpan salinan WhatsApp bersandi | `LAB-DEC-290` |
| Menyimpan PDF *Preview* | Bukan versi (`LAB-DEC-287`) |
| Endpoint verifikasi QR tanpa login | `S17-2`, `LAB-COORD-015`, `LAB-DEC-291` |
| Isian nomor tujuan lain, batas jumlah kirim | `LAB-DEC-282`, `281` |
| Pendaftaran dokumen pasien ke rekam medis | A10.3 — dokumen RM per rilis sudah ada |
| Pembangkit PDF per rilis pemeriksaan | Satu dokumen per order (`LAB-DEC-067`) |
| Job latar penerbitan versi | Terbit sesudah *Selesai* + pemulihan saat diminta cukup (34.1); nol infrastruktur antrean di Lab |
| Endpoint ubah/hapus catatan kirim atau persetujuan | `INV-74`, `INV-75` |

### 34.10 Keputusan yang diminta pada persetujuan kontrak

> **✅ Kedua belas butir disetujui 2026-11-27** oleh Yoga Aji Pratama selaku pemilik modul, bersama `LAB-API-v1` `r51`,
> `LAB-PERM-v1` revision 19, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13`, dan butir frontend F-1 (a)/F-2 (a), lewat pilihan
> *"Setujui semua (Recommended)"*. Yang disetujui adalah **kolom "Usulan rancangan"** di bawah.

| No | Hal | Usulan rancangan | Bila tidak disetujui |
|---:|---|---|---|
| 1 | **Saat terbit versi 1** (`ARCH-GAP-LAB-20`) | Sesudah `complete` berhasil commit (kegagalan tidak memengaruhi `complete`) **dan** pemulihan saat dokumen pertama kali dibaca; order lama memperoleh versi 1 saat dibuka, tanpa pengisian data | Di dalam transaksi `complete` — kegagalan PDF menggagalkan penyelesaian order, bertentangan `LAB-DEC-183` butir 5 |
| 2 | **Tempat aktivasi** (`ARCH-GAP-LAB-21`) | Tabel peristiwa `LabPatientDeliveryActivation` (baris terbaru = keadaan kini) | Kolom pada `LabDisciplineSetting` + tabel jejak — setelan disiplin harus dipecah izinnya |
| 3 | **Kewenangan daftar sensitif** (`ARCH-GAP-LAB-21`) | Sama dengan aktivasi: `LabPatientDeliverySetting : Update` | Aksi tersendiri — satu izin lagi untuk Kepala Instalasi |
| 4 | **Klik ganda *Terkirim*** (`ARCH-GAP-LAB-22`) | `clientRequestId` (GUID dari layar) **wajib**; kiriman ulang dengan id sama → `200` berisi catatan yang sama, nol baris baru (`VAL-172`) | Tanpa kunci — dua klik menghasilkan dua catatan dan angka ganda |
| 5 | **Cetak dan unduh** (`ARCH-GAP-LAB-23`) | **Satu** aksi `LabPatientResult : Print` untuk keduanya (`purpose=print|download`); dicatat lewat pencatat teknis pola `LabReportOutputLogger` — pelaku, order, versi, tujuan | Dua aksi terpisah, atau tabel jejak akses tersendiri |
| 6 | **Penyimpanan berkas** (`ARCH-GAP-LAB-24`) | Pola per area Radiologi di `FileStorage:PrivateRootPath/lab-patient-results/…` + SHA-256; layanan bersama tetap `LAB-COORD-019` | Menunggu layanan bersama platform — `BE-LAB-41` tertahan implementasinya |
| 7 | **Nomor dokumen** (`ARCH-GAP-LAB-25`) | `{nomor cetak}-V{n}` (mis. `PK-26-000123-V1`); bila nomor cetak kosong → `{OrderNumber}-V{n}` | Penomoran tersendiri per tahun — satu layanan nomor lagi |
| 8 | **Pemberian bawaan** | Seeder sekali jalan: pemegang `LabOrder : Hold` memperoleh `Send` dan `Print`; `Approve` **tidak** diberikan otomatis; `LabPatientDeliverySetting` lewat langkah rilis | Seluruhnya lewat Role Access manual |
| 9 | **Teks pesan WhatsApp** | Tetap di backend, **tanpa nama pasien dan tanpa hasil**: *"Yth. Pasien, berikut hasil pemeriksaan Laboratorium {nama rumah sakit} nomor {nomor dokumen}. Berkas dilindungi sandi: tanggal lahir pasien 8 angka (HHBBTTTT)."* | Menyebut nama pasien — terbaca bila nomor ternyata milik orang lain |
| 10 | **Nomor WhatsApp pada ringkasan** | Ringkasan (`LabExamination : Read`) menampilkan nomor **tersamar** `6281****7890`; nomor utuh hanya pada persiapan WhatsApp (`LabPatientResult : Send`) dan catatan kirim | Nomor utuh bagi setiap pembaca hasil |
| 11 | **Persetujuan sesudah *Disetujui*** | Versi yang sudah disetujui tidak dapat ditolak lagi (`VAL-177`); penolakan dapat disusul persetujuan (`LAB-DEC-297`) | Penyetuju dapat mencabut persetujuan — butuh status ketiga |
| 12 | **Isi QR** | URL `{VerificationBaseUrl}/{token}`; **aktivasi ditolak** selama `VerificationBaseUrl` kosong (`VAL-178`) — supaya QR yang beredar tidak pernah berganti alamat | QR berisi token saja — halaman kelak tidak dapat dibuka dari pemindai biasa |

### 34.11 Keamanan, privasi, dan pencatatan

- **Izin ditegakkan di server**; gerbang dihitung **tanpa** melihat izin dan tidak pernah menggantikan pemeriksaan izin.
- **Data sensitif:** nomor WhatsApp, tanggal lahir, isi hasil, alasan penolakan/gagal. Tidak satu pun masuk log;
  `InfoAsync` memuat pelaku, nomor order, versi, kode hasil saja — isi di **teks pesan**, bukan payload
  (`LoggerService` mengabaikan payload). Contoh: *"Pengiriman hasil LAB-RSMMC-900040 versi 1 dicatat Terkirim oleh
  pengguna {UserId}."*
- **Berkas** dilayani hanya lewat endpoint terautentikasi; respons `Cache-Control: no-store`; nama berkas tanpa nama
  pasien (`PK-26-000123-V1.pdf`).
- **Salinan WhatsApp:** sandi pembuka tidak dikirim ke layar maupun log; berkas temporer enkripsi di `Path.GetTempPath()`
  dihapus di `finally` (pola Payroll).
- **Token** 32 byte `RandomNumberGenerator`, base64url; tidak pernah dicatat; tidak pernah diturunkan dari data lain.
- **Kiosk dan pengguna tanpa login:** nol endpoint.

### 34.12 Strategi uji

| Lapis | Yang diuji |
|---|---|
| Unit | `LabPatientDeliveryGate` (lima kode dan urutannya); `LabWhatsAppNumberNormalizer` (tabel `LAB-DEC-292`); nomor dokumen; teks pesan |
| Harness (salinan scratchpad, SQLite) | Terbit idempoten (dua panggilan → satu versi); `complete` tetap berhasil bila PDF gagal; catat kirim + `clientRequestId` ganda; persetujuan oleh perilis ditolak; aktivasi tanpa penegasan daftar ditolak; angka dan *Perlu kirim ulang* dari catatan. **Ingat:** harness SQLite mencabut indeks unik tersaring — uji bentrok wajib menegakkan kunci unik sendiri |
| Provider-real (PostgreSQL portabel) | Index unik tersaring dan FK `Restrict` |
| HTTP devYoga (izin pemilik) | `403` tanpa izin; gerbang tertutup sebelum aktivasi; PDF terbuka tanpa sandi (cetak) dan butuh sandi (WhatsApp); berkas tidak dapat diedit |

### 34.13 Traceability bagian 34

| Rancangan | Keputusan | Arsitektur domain | Kontrak | AC |
|---|---|---|---|---|
| `LabPatientResultDocument`/`Version`, terbit | `LAB-DEC-284`, `289` | `LAB-DC-071`..`074`, `INV-70`..`72` | `r51` 46.2; `LAB-STATE-v1` `r13` | `AC-366` |
| Gerbang satu rumus | `LAB-DEC-139`, `287`, `288`, `293`..`297` | `LAB-DC-077`, `INV-73` | `LAB-VAL-v1` `r23` | `AC-357`, `AC-365`, `AC-370`, `AC-373` |
| *Preview* | `LAB-DEC-287` | `LAB-DC-082` | `r51` 46.2 | `AC-358` |
| Salinan WhatsApp, sandi | `LAB-DEC-279`, `290` | `LAB-DC-081`, `INV-78` | `r51` 46.2 | `AC-367` |
| Nomor tujuan | `LAB-DEC-282`, `292` | `LAB-DC-083`, `INV-77` | `r23` | `AC-359`, `AC-362`, `AC-369` |
| Catatan kirim, angka, *Perlu kirim ulang* | `LAB-DEC-066`, `281`, `283`, `285`, `298` | `LAB-DC-076`, `078`, `INV-75`, `76` | `r51` 46.2, 46.4 | `AC-360`, `AC-361`, `AC-363`, `AC-376` |
| Persetujuan kedua | `LAB-DEC-182`, `294`, `297` | `LAB-DC-075`, `INV-74` | `r51`; `r23` | `AC-373`..`AC-375` |
| Aktivasi, daftar sensitif | `LAB-DEC-294`..`296` | `LAB-DC-079`, `080`, `INV-80` | `r51` 46.3 | `AC-370`..`AC-372` |
| Izin | `LAB-DEC-286`, `296`, `297` | A10.9 | `LAB-PERM-v1` rev 19 | `AC-364`, `AC-371` |
| Token QR | `LAB-DEC-140`, `184`, `291` | `LAB-DC-073`, `INV-79` | `r51` | `AC-368` |
| Arsip privat, jejak cetak/unduh | `LAB-DEC-185` | `LAB-DC-074`, `INV-81` | `r51`; rev 19 | — |

## 35. Rancangan 2026-12-08 — `S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan

> **Ringkasnya: nol perubahan backend.** Tidak ada tabel, kolom, index, migration, endpoint, DTO, service, izin, maupun
> seeder baru — baik di Laboratorium maupun di Manajemen Pasien. Bagian ini ada untuk membukukan **alasannya**, endpoint
> yang sudah ada dan dipakai apa adanya, serta hal yang sengaja tidak dibuat, supaya tidak diusulkan ulang.

### 35.0 Identitas dan gerbang masukan

| Field | Nilai |
|---|---|
| Status | **`draft`** — butir `F21-1`..`F21-7` pada `03-frontend-architecture.md` amandemen 2026-12-08 **disetujui 2026-12-08**; `LAB-INT-v1` `r7` dan `LAB-PERM-v1` revision 20 `approved` |
| Slice | `S21-1` (perluasan `S13a`) |
| Masukan | decisions rev 149 (`LAB-DEC-299`..`LAB-DEC-309`, `BR-158`, `AC-377`..`AC-386`); capability map revision 12 (`CAP-P37-01`..`12`) |
| Source SHA | BE **`1a112875`** / FE **`583d7e3a1`** — sama dengan capability map revision 12 |
| Gerbang requirement / domain | Tidak diulang (`F21-1`): `S13a` `READY_FOR_DOMAIN_DESIGN` (`LAB-RCG-001`); `LAB-DA-001` `INV-23` — *Laboratorium tidak boleh menulis ke tabel kunjungan, pasien, katalog, tarif, maupun cakupan penjamin* — tetap dipenuhi |
| Kontrak | `LAB-API-v1` `r51`, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13` **tidak berubah**. `LAB-INT-v1` `r7` bagian 11 (`INT-11`) dan `LAB-PERM-v1` revision 20 bagian 22 — **`draft`**, keduanya hanya pembukuan, nol perubahan kode backend |

### 35.1 Bounded context, invariant, dan batas transaksi

| Hal | Isi |
|---|---|
| Bounded context | `BC-LAB` membaca pasien; `BC-PAT` (Manajemen Pasien) membuat pasien. Batas tidak bergeser |
| Invariant | `INV-23` tetap. Laboratorium hanya **membaca** pasien lewat `patient-search` miliknya |
| Transaksi | Satu-satunya tulis — `POST …/patients/admin` — sepenuhnya milik Manajemen Pasien, satu transaksi di penangan yang sudah ada. Laboratorium tidak membuka transaksi apa pun dalam alur ini |
| Rollback | Tidak relevan bagi Laboratorium. Simpan pasien yang gagal tidak meninggalkan data (perilaku Manajemen Pasien yang ada) |

### 35.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai `S21-1` | Dibuat ulang? |
|---|---|---|---|
| Data induk pasien (`MstPatient`: `Id`, `MedicalRecordNumber`, nama, NIK, tanggal lahir) | Manajemen Pasien | **Ya** — dibuat oleh halaman Tambah Pasien; dibaca Lab lewat `patient-search` | **Tidak** — Lab tidak membuat tabel, salinan, atau DTO tulis pasien |
| Nomor rekam medis | Manajemen Pasien (alokasi `PatientController.cs:548-573`) | Ya — terbit saat Simpan, dibawa kembali lewat alamat | Tidak |
| Kebijakan izin (`SysAccessPolicies`, `Patient : Create`) | Platform / admin Role Access | Ya — **dibaca** frontend lewat `GET /api/v1/auth/permissions` | Tidak; pemberian izin ke jabatan Lab = keputusan admin |
| Kunjungan, pesanan, specimen | Registrasi / Laboratorium | Tidak berubah — Penerimaan berjalan seperti biasa sesudah pasien terpilih | Tidak |

### 35.3 Class diagram (seluruhnya `Sudah ada`)

```mermaid
classDiagram
    class LabPatientRegistrationController {
        <<Sudah ada - Laboratorium>>
        +SearchPatients(LabPatientSearchQuery) GET patient-search
    }
    class PatientController {
        <<Sudah ada - Manajemen Pasien>>
        +CreatePatient(CreatePatientRequest) POST kiosk-policy
        +CreatePatientForAdmin(CreatePatientRequest) POST admin
    }
    class AccessPermissionFilter {
        <<Sudah ada - Platform>>
        +OnAuthorizationAsync()
    }
    class PatientCreateResponse {
        <<Sudah ada>>
        +Guid Id
        +string MedicalRecordNumber
    }
    PatientController ..> AccessPermissionFilter : CreatePatientForAdmin diperiksa Patient-Create
    PatientController ..> PatientCreateResponse : jawaban kedua jalur
    LabPatientRegistrationController ..> AccessPermissionFilter : LabPatientRegistration-Read
```

### 35.4 Penjelasan setiap class

| Class | Status | Lokasi file | Peran dalam `S21-1` |
|---|---|---|---|
| `LabPatientRegistrationController.SearchPatients` | Sudah ada | `Areas/HealthServices/LaboratoryManagement/Controllers/LabPatientRegistrationController.cs:50-53` | Mencari pasien baru berdasarkan No. RM sesudah kembali. Tidak berubah |
| `PatientController.CreatePatientForAdmin` | Sudah ada | `Areas/HealthServices/PatientManagement/MasterData/Controllers/PatientController.cs:818-827` | Jalur simpan berizin `Patient : Create`; **meneruskan ke `CreatePatient`** dengan permintaan yang sama — sehingga butir 1 `LAB-COORD-024` cukup diubah di frontend Manajemen Pasien |
| `PatientController.CreatePatient` | Sudah ada | `PatientController.cs:494-509` | Jalur kiosk (`KioskRead`) yang dipakai halaman Tambah Pasien hari ini. Tidak diubah; berhenti dipakai halaman staf sesudah butir 1 |
| `PatientController.ValidateRequestAsync` | Sudah ada | `PatientController.cs:2607-2627` | Menolak NIK ganda: `409` `PATIENT_IDENTITY_ALREADY_EXISTS` |
| `PatientCreateResponse` | Sudah ada | `Areas/HealthServices/PatientManagement/MasterData/DTOs/PatientDtos.cs:458` | `Id` dan `MedicalRecordNumber` = isi alamat kembali (butir 2) |
| `AccessPermissionFilter` / `AccessPermissionService.HasAccessAsync` | Sudah ada | `Filters/AccessPermissionFilter.cs`; `Services/Security/AccessPermissionService.cs` | SuperAdmin lolos tanpa kebijakan (kecuali penegakan klinis dinyalakan); **Administrator tidak** (`F38-3`) |

**Endpoint yang dipakai apa adanya**

`[Tags("Health Services / Laboratory Management / Lab Patient Registration")]` — base URL
`/api/v1/health-services/laboratory-management/lab-patient-registrations`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `GET` | `/patient-search` | Cari pasien terdaftar | `[AccessPermission("LabPatientRegistration", "Read")]` | Query `search` (No. RM pasien baru), `pageNumber`, `pageSize` ≤ 50 | `LabPatientSearchResponse[]` (`patientId`, `medicalRecordNumber`, nama, tanggal lahir, …) | `200`, `401`, `403` |

`[Tags("Health Services / Patient Management / Master Data / Patient")]` — base URL
`/api/v1/health-services/patient-management/master-data/patients` — **milik Manajemen Pasien**

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `POST` | `/admin` | Simpan pasien baru oleh staf (sesudah butir 1) | `[AccessPermission("Patient", "Create")]` | `CreatePatientRequest` | `PatientCreateResponse` (`Id`, `PatientCode`, `MedicalRecordNumber`, …) | `200`, `400`, `401`, `403`, `409` (`PATIENT_IDENTITY_ALREADY_EXISTS`), `503` |
| `POST` | `/` dan `/kiosk` | Simpan pasien — jalur kiosk | `[Authorize(Policy = "KioskRead")]` | sama | sama | sama; `403` bagi staf non-admin |

### 35.5 Arsitektur folder

Nol berkas backend berubah. Tidak ada utang teknis baru.

### 35.6 Status model dan dampak migration

Nol model baru, nol model diperbarui, nol kolom. Tidak ada migration.

### 35.7 Rencana migration dan urutan rilis

Tidak ada migration. Urutan rilis diatur di frontend (`F21-4`): task butir 1 Manajemen Pasien lebih dulu, lalu jalan
pintas Laboratorium. **Langkah rilis non-kode:** admin Role Access memberi `Patient : Create` kepada jabatan yang boleh
mendaftarkan pasien dari Penerimaan, **termasuk** jabatan Administrator yang hari ini menyimpan lewat jalur kiosk —
keputusan admin/rumah sakit, bukan Laboratorium.

### 35.8 Rencana data master awal

Tidak ada master baru. Yang dibutuhkan hanya pemberian izin di atas; tanpa itu jalan pintas tetap aman (tombol nonaktif
beralasan).

### 35.9 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Endpoint Laboratorium untuk membuat pasien (`POST /lab-patient-registrations/patients`) | Melanggar `INV-23`, `AC-45`, `LAB-DEC-300`; menduplikasi aturan pasien ganda dan alokasi No. RM milik Manajemen Pasien |
| Endpoint Laboratorium untuk membaca pasien per ID | Ditolak `LAB-DEC-308`: `patient-search` per No. RM sudah cukup, dan izin baca pasien per ID belum dimiliki petugas Lab |
| Menambah `[AccessPermission("Patient","Create")]` pada `POST /patients` (jalur kiosk) | Akan mematahkan kiosk pasien baru yang tidak memegang izin itu; jalur berizin sudah ada (`/admin`) |
| Penanda "dibuat dari Laboratorium" pada data pasien | Tidak ada keputusan yang memintanya; asal pembuatan sudah tercatat audit Manajemen Pasien |
| Feature flag rilis | Ditolak `F21-4` — urutan penggabungan cukup |

### 35.10 Keamanan, privasi, dan pencatatan

| Hal | Isi |
|---|---|
| Izin | Penegak sebenarnya tetap backend: `/admin` memeriksa `Patient : Create`; tombol Lab hanya cermin tampilan |
| Privasi | Alamat kembali membawa `patientId` dan No. RM, **bukan** nama/NIK/tanggal lahir; Penerimaan membuangnya dari alamat sesudah dibaca (`F21-3`). Data pribadi isian awal hanya di `sessionStorage` tab, sekali baca, 30 menit |
| Log | Nol log Laboratorium baru. Simpan pasien dicatat Manajemen Pasien seperti sekarang. Penolakan `403` dicatat `AccessPermissionFilter` (`AccessDenied`) |

### 35.11 Strategi uji

Nol uji backend baru. Bukti backend yang dibutuhkan diambil lewat uji rilis dengan akun nyata (`T-S21-08`, `AC-385`) dan
pemeriksaan statis bahwa source Laboratorium tidak memanggil endpoint tulis pasien (`T-S21-09`, `AC-383`).

### 35.12 Traceability bagian 35

| Keputusan | Dicatat di |
|---|---|
| `LAB-DEC-300`, `AC-45`, `AC-383` | 35.2, 35.9 |
| `LAB-DEC-301`, `LAB-DEC-307`, `LAB-DEC-309` | 35.4, 35.7, 35.10 |
| `LAB-DEC-304`, `LAB-DEC-308` | 35.4 (`patient-search`, `PatientCreateResponse`), 35.9 |
| `LAB-COORD-024` butir 1 dan 2 | 35.4 |

## 36. Rancangan 2026-12-10 — `S4e` validasi dan rilis Patologi Anatomi

> **Status: `approved`** 2026-12-10 — kontrak `LAB-API-v1` `r52` dan kesepuluh butir 36.10 disetujui Yoga Aji Pratama; butir 7 *tingkat temuan tidak dicetak*, butir 8 *ditolak* (`LAB-DEC-324`).

### 36.0 Identitas dan gerbang masukan

| Field | Value |
|---|---|
| Slice | `S4e` — `LAB-DEC-174`, `LAB-DEC-318`..`LAB-DEC-323`, BR-160 |
| Masukan | decisions rev 153; `LAB-DA-001` rev 14 bagian A11; capability map rev 12; source BE working tree sesudah merge `b1bc9449` |
| Kontrak | `LAB-API-v1` `r52` (`api-contract.md` 47), `LAB-STATE-v1` `r14`, `LAB-VAL-v1` `r24` (`VAL-181`..`VAL-188`; `VAL-126`, `VAL-145`, `VAL-180` berubah bunyi), `LAB-PERM-v1` revision 21, `LAB-INT-v1` `r8` |
| Pemakaian nyata | Tertahan `LAB-SIGN-002`, `LAB-REQ-027`, `LAB-REQ-028`; pengangkatan `RM-DEC-058` lewat `LAB-COORD-025` |

### 36.1 Bounded context, invariant, dan batas transaksi

Seluruhnya di `Laboratory Operations`. Satu tindakan = satu `SaveChangesAsync` (pola 20.1):

| Tindakan | Yang tersimpan bersama | Penjaga konkurensi |
|---|---|---|
| Validasi | Kolom validasi laporan, `Version`+1, satu riwayat order | `LabPathologyReport.Version` (token baru) |
| Rilis | Kolom rilis laporan, `Version`+1; **setiap pemeriksaan terhitung** pesanan menerima kolom validasi dan rilis yang sama, `Version`+1, satu riwayat per pemeriksaan; satu riwayat order; **satu** `MrcClinicalDocumentIntegrity` `PathologyAnatomyResult` | Token laporan **dan** token setiap pemeriksaan; index unik `(DocumentKind, DocumentId)` rekam medis |
| *Kembalikan* | Final dan kolom validasi laporan dikosongkan, `Version`+1, satu riwayat order beralasan | Token laporan |

Invariant `INV-82`..`INV-88` (A11.7). `Version` bentrok atau `23505` → `409` *"Laporan ini baru saja diubah orang lain. Muat
ulang lalu coba lagi."*

### 36.2 Tabel kepemilikan data

| Tabel | Pemilik | Perubahan |
|---|---|---|
| `LabPathologyReport` | Laboratorium | **+11 kolom** (36.6) |
| `LabExamination` | Laboratorium | Nol kolom; kolom validasi/rilis yang ada **diisi** saat laporan dirilis (stempel `LAB-DC-085`) |
| `LabTransitionHistory` | Laboratorium | Baris baru, nol kolom |
| `MrcClinicalDocumentIntegrity` | Rekam Medis | Baris baru jenis `PathologyAnatomyResult` lewat `ClinicalDocumentIntegrityService` |
| `LabPatientResult*` (`S17-1`) | Laboratorium | Nol kolom; order PA kini dilayani |

### 36.3 Class diagram

```mermaid
classDiagram
    class LabPathologyReportController {
        +Validate(labOrderId) 200
        +Release(labOrderId) 200
        +Return(labOrderId, LabResultReturnRequest) 200
    }
    class LabPathologyReportSignOffService {
        +ValidateAsync(labOrderId)
        +ReleaseAsync(labOrderId, deviceInfo, ipAddress)
        +ReturnAsync(labOrderId, LabResultReturnRequest)
    }
    class LabPathologyReportService {
        +SaveReportAsync() penjaga VAL-181/182
        +ReopenAsync() penjaga VAL-181/182
        +BuildReportResponseAsync() ruas pengesahan
    }
    class LabClinicalPrivilegeResolver
    class ClinicalDocumentIntegrityService
    class LabWorklistService {
        +GetValidationQueueAsync() + butir laporan PA
        +CountAwaitingValidationAsync() + laporan PA
    }
    class LabMedicalRecordDocumentSource {
        Kinds + PathologyAnatomyResult
    }
    class LabPatientResultContentReader {
        + PathologyItems
    }
    class LabPatientResultPdfRenderer {
        + ComposeAnatomicalPathology
    }
    LabPathologyReportController --> LabPathologyReportSignOffService : Baru
    LabPathologyReportController --> LabPathologyReportService : Sudah ada
    LabPathologyReportSignOffService --> LabClinicalPrivilegeResolver : Sudah ada
    LabPathologyReportSignOffService --> ClinicalDocumentIntegrityService : Sudah ada
```

### 36.4 Penjelasan setiap class

| Class | Status | Perubahan |
|---|---|---|
| `LabPathologyReport` | Diperluas | Kolom pengesahan (36.6); `INV-36` tetap — nol kolom status |
| `LabPathologyReportConfiguration` | Diperluas | `Version` token konkurensi; `MaxLength(200)` dua snapshot jabatan; index `ReleasedAt` |
| `LabClinicalPrivilegeCodes` | Diperluas | `ValidationAnatomicalPathology = "LAB-VAL-PA"`, `ReleaseAnatomicalPathology = "LAB-REL-PA"`; `For()` memetakan PA |
| `LabReleasableDisciplines` | Diperluas | + `AnatomicalPathology` — laporan, Beranda, `resultProgress`, antrean (`LAB-DEC-322`) |
| `LabPathologyReportSignOffService` | **Baru** | Tiga tindakan BR-160; urutan pemeriksaan 36.5 |
| `LabPathologyReportService` | Diperluas | Penjaga `VAL-181`/`VAL-182`; respons membawa ruas pengesahan dan nama penulis |
| `LabPathologyReportController` | Diperluas | Tiga endpoint `r52` 47.2; `503` untuk `LabPrivilegeReadException` |
| `LabResultValidationService` | Diubah | Pemeriksaan PA ditolak **eksplisit** sebelum daftar disiplin dirilis dibaca, bunyi `VAL-126` `r52` — sebab PA kini ada di `LabReleasableDisciplines` |
| `LabWorklistService` | Diperluas | Antrean = butir pemeriksaan (PK/Mikro) ∪ butir laporan (PA), urutan cito lalu `waitingSince` di atas gabungan; `VAL-145` menerima `AnatomicalPathology`; kartu Beranda ikut |
| `LabOrderService` | Diubah | Penjaga penyelesaian membaca `ValidatedAt`/`ReleasedAt` laporan bagi baris PA; `INV-88` pada jalur yang menambah pemeriksaan |
| `LabMedicalRecordDocumentSource` | Diperluas | Mengaku `PathologyAnatomyResult`; daftar dan rincian dari laporan PA terrilis; probe tertunda tidak berubah |
| `LabPatientDeliverySettingService` | Diubah | `DeliverableDisciplines` + PA; penolakan PA dicabut |
| `LabPatientResultContentReader` | Diperluas | `PathologyItems` dari isian laporan menurut urutan formulir |
| `LabPatientResultPdfRenderer` | Diperluas | `ComposeAnatomicalPathology` (36.10 butir 7) |

### 36.5 Urutan pemeriksaan per tindakan

**Validasi** — `POST …/pathology-report/validate`, tanpa body:
1. Pesanan ada dan berdisiplin PA (`404`; `422` `VAL-92` yang ada).
2. Pesanan tidak batal (`VAL-127`).
3. Laporan ada dan Final (`VAL-183` `422`); belum divalidasi (`VAL-125` `409`); belum dirilis (`VAL-133` `409`).
4. Lapis orang — kode `LAB-VAL-PA` (`VAL-128` `403` bersebab; `503` bila tak terbaca).
5. Tulis; respons laporan.

**Rilis** — `POST …/pathology-report/release`, tanpa body; body berisi `exceptionReasonId`/`exceptionNote` → `VAL-184`:
1–2 sama. 3. Tervalidasi (`VAL-133` `422`); belum dirilis (`409`). 4. Penulis tercatat (`VAL-185` `422`). 5. Lapis orang
`LAB-REL-PA`. 6. Empat mata ketat: pelaku ≠ penulis dan ≠ pemvalidasi (`VAL-186` `422`). 7. Daftarkan rekam medis
(gagal → `VAL-137` `422`, nol perubahan). 8. Stempel pemeriksaan terhitung + tulis laporan; satu `SaveChangesAsync`.

**_Kembalikan_** — `POST …/pathology-report/return`, `LabResultReturnRequest`:
1–2 sama. 3. Tervalidasi (`VAL-134` `422`); belum dirilis (`409` *"Laporan yang sudah dirilis hanya dapat diubah lewat
koreksi."*). 4. Lapis orang: `LAB-VAL-PA` **atau** `LAB-REL-PA` (`VAL-138`). 5. Alasan (`VAL-135`). 6. Tulis.

**Penjaga laporan** pada jalur yang ada: simpan atau buka kembali laporan *Tervalidasi* → `VAL-181` `409`
*"Laporan ini sudah divalidasi. Minta pemvalidasi atau perilis mengembalikannya bila perlu diubah."*; laporan *Dirilis* →
`VAL-182` `409` *"Laporan yang sudah dirilis hanya dapat diubah lewat koreksi."*

### 36.6 Status model dan dampak migration

| Kolom baru `LabPathologyReport` | Tipe | Null | Arti |
|---|---|:---:|---|
| `ValidatedAt` | `timestamptz` | Ya | Waktu validasi |
| `ValidatedByUserId` | `uuid` | Ya | Pemvalidasi — tanpa FK (`REG-ACTOR-FK`) |
| `ValidatedByPositionId` | `uuid` | Ya | Jabatan pemegang aksi `Validate` saat itu |
| `ValidatedByPositionNameSnapshot` | `varchar(200)` | Ya | Nama jabatan saat itu |
| `ValidatedByPrivilegeId` | `uuid` | Ya | Penunjukan Human Resource yang dipakai |
| `ReleasedAt` | `timestamptz` | Ya | Waktu rilis |
| `ReleasedByUserId` | `uuid` | Ya | Perilis — tanpa FK |
| `ReleasedByPositionId` | `uuid` | Ya | — |
| `ReleasedByPositionNameSnapshot` | `varchar(200)` | Ya | — |
| `ReleasedByPrivilegeId` | `uuid` | Ya | — |
| `Version` | `integer` | Tidak, bawaan `0` | Token konkurensi |

**Nol** kolom alasan pengecualian — PA tidak punya jalur pengecualian (`INV-83`). Index baru `IX_LabPathologyReport_ReleasedAt`.
Baris lama: seluruh kolom baru kosong, `Version` 0 — laporan Final yang sudah ada langsung masuk tahap *Menunggu Validasi*.
Nol pengisian data.

### 36.7 Rencana migration dan urutan rilis

Satu migration, `AddLabPathologyReportSignOff`, aditif. **Pembuatan dan penerapannya menunggu konfirmasi pemilik
modul tersendiri** (aturan repository). Urutan: migration → kode backend → frontend → langkah rilis (Role Access tiga aksi
`LabExaminationResult` bagi jabatan Sp.PA; kode PA di katalog HR; dua Sp.PA ditetapkan; aktivasi penyerahan PA oleh
Kepala Instalasi).

### 36.8 Rencana data master awal

Nol data induk baru. Kode `LAB-VAL-PA`/`LAB-REL-PA` dicatat pada kredensial HR oleh pemiliknya (`LAB-REQ-027`); di
devYoga untuk uji lewat jalur yang sama dengan PK/Mikro (rev 96) **atas izin tulis tersendiri**.

### 36.9 Yang sengaja tidak dibuat

| Tidak dibuat | Sebab |
|---|---|
| Kolom status laporan | `INV-36` — keadaan tetap diturunkan |
| Jalur pengecualian empat mata PA | `LAB-DEC-174`, `INV-83` |
| Koreksi laporan terrilis, versi 2 dokumen | `S6` |
| Penanda kritis PA, gambar, HL7, dua bahasa | `S5`, `DEC-LAB-016`, `LAB-COORD-012`, `LAB-COORD-013` |
| Aksi izin baru | Tiga aksi `LabExaminationResult` dipakai ulang (A11.8) |

### 36.10 Keputusan yang diminta pada persetujuan kontrak

| No | Usulan rancangan | Kenapa |
|---:|---|---|
| 1 | **Stempel rilis pada pemeriksaan** (`LAB-DC-085`): rilis laporan mengisi kolom validasi dan rilis setiap pemeriksaan terhitung pesanan itu | Seluruh pembaca `ReleasedAt` (penyelesaian order, Daftar Kerja, cito, laporan TAT, Beranda, probe rekam medis, batal sesudah rilis) langsung benar tanpa cabang PA. Harga: dua tempat fakta (`ARCH-GAP-LAB-27`), dijaga satu transaksi |
| 2 | **Antrean berbutir campuran:** satu baris per laporan PA; `examinationId` menjadi **boleh kosong**, ruas baru `pathologyReportId`; `procedureName` = nama pemeriksaan pesanan dipisah koma | Yang ditindak satu laporan; frontend sudah membuka halaman per `labOrderId` |
| 3 | **Rilis PA tanpa body**; body berisi alasan pengecualian ditolak `VAL-184` | Penanda pengecualian tidak boleh pernah tercatat pada PA |
| 4 | **Penulis = pengguna yang memfinalkan** (`FinalizedByUserId`) | Satu-satunya pelaku tercatat yang menyatakan diagnosis selesai |
| 5 | Penanda tangan dokumen rekam medis = **perilis** | Sama dengan `r34` butir 6 |
| 6 | Kode PA **usulan** `LAB-VAL-PA`/`LAB-REL-PA` | Final lewat `LAB-REQ-027`; bila berubah hanya konstanta disunting |
| 7 | **Templat PDF PA:** kop dan identitas sama dengan PK; judul *HASIL PEMERIKSAAN PATOLOGI ANATOMI*; nomor laporan PA; tabel dua kolom *isian — nilai* menurut urutan formulir, nilai teks panjang dibungkus; tanda tangan pemvalidasi dan perilis; **tingkat temuan (Normal/Perlu Perhatian/Kritis) tidak dicetak** | Tingkat temuan sensitif dan dilarang muncul di layar non-klinis (`LabPathologyReport.FindingStatus`) |
| 8 | **`INV-88` arah sementara:** jalur yang menambah pemeriksaan pada pesanan PA ber-laporan terrilis menolak `VAL-188` `409` | `LAB-OPEN-058` belum diputuskan |
| 9 | **Ringkasan berkas rekam medis:** judul *Hasil Patologi Anatomi — {nama pemeriksaan}*; ringkasan = isian **terakhir** formulir (lazimnya Kesimpulan), dipotong 300 karakter; rincian = seluruh isian sebagai bagian, ditambah pemvalidasi dan perilis | Data induk parameter PA tidak punya penanda *kesimpulan* |
| 10 | **Hasil dan Riwayat PA** memakai daftar pantau yang sama; ruas penyerahan (`patientDeliveryAvailable`, `patientResultSentCount`) kini terisi bagi PA | `LAB-DEC-323` |

### 36.11 Keamanan, privasi, dan pencatatan

Log audit tanpa isi laporan, tanpa tingkat temuan, tanpa catatan pengembalian, tanpa nama pasien
(`loggerservice-abaikan-payload`: isi wajib di teks pesan — yang ditulis hanya id laporan, id order, kode alasan).
Lapis orang fail-closed (`503`).

### 36.12 Strategi uji

Harness InMemory/SQLite (pola `BE-LAB-73`/`78`): AC-392..AC-401, kontrol negatif minimal dua (mutasi empat mata, mutasi
stempel). HTTP devYoga dengan akun asli sesudah migration diterapkan **atas izin tersendiri**; dua akun Sp.PA dibutuhkan
untuk `AC-394`.

### 36.13 Traceability bagian 36

| Butir | Keputusan | Invariant | AC |
|---|---|---|---|
| Satuan laporan | `LAB-DEC-085`, `LAB-DEC-318` | `INV-82` | `AC-392` |
| Validasi | `LAB-DEC-174`, `LAB-DEC-319` | `INV-84` | `AC-393` |
| Rilis | `LAB-DEC-174`, `LAB-DEC-319` | `INV-83` | `AC-394` |
| *Kembalikan* | `LAB-DEC-320` | `INV-85` | `AC-395` |
| Penjaga dan stempel | BR-160 butir 5–6 | `INV-85`..`INV-87` | `AC-396` |
| Rekam medis | `LAB-DEC-321` | `INV-87` | `AC-397`, `AC-398` |
| Laporan dan Beranda | `LAB-DEC-322` | — | `AC-399` |
| Penyerahan ke pasien | `LAB-DEC-323` | `INV-70`..`INV-81` | `AC-400`, `AC-401` |

## 37. Rancangan 2026-12-10 — `S5` nilai kritis dan pelaporannya

> **Status: `approved`** 2026-12-10 — kontrak `LAB-API-v1` `r53`, `LAB-VAL-v1` `r25`, `LAB-STATE-v1` `r15`, `LAB-PERM-v1`
> revision 22, `LAB-INT-v1` `r9`, kedua belas butir 37.10, dan butir `F23-*` disetujui Yoga Aji Pratama
> (*"setujui semua, lanjut plan-module-delivery"*). Pembuatan dan penerapan migration tetap menunggu izin tersendiri.

### 37.0 Identitas dan gerbang masukan

| Field | Value |
|---|---|
| Slice | `S5` — `LAB-DEC-004`, `103`, `136`, `137`, `151`, `175`..`177`, `183`, **`LAB-DEC-326`..`LAB-DEC-338`**, BR-161 beserta amandemen putaran 42 |
| Masukan | decisions **rev 156**; capability map **rev 13** (`CAP-P41-01`..`25`); `LAB-DA-001` **rev 15** bagian A12 (`AGG-LAB-05`, `LAB-DC-088`..`099`, `INV-89`..`INV-101`, `INT-12`, `INT-13`, `ARCH-GAP-LAB-30`..`36`) |
| Kesiapan domain | `DOMAIN_ARCHITECTURE_READY` (A12.14) |
| Source | BE `b1bc9449` + working tree `S4e`; FE `ca4d2335e` + working tree `S4e`. Tidak berubah sejak impact scan rev 13 |
| Kontrak yang diusulkan | `LAB-API-v1` `r53` (48), `LAB-VAL-v1` `r25` (27, `VAL-189`..`VAL-204`), `LAB-STATE-v1` `r15` (17), `LAB-PERM-v1` revision 22 (24), `LAB-INT-v1` `r9` (13, `INT-12`, `INT-13`) |
| Pemakaian nyata | Tertahan isi klinis `LAB-OPEN-041` (aturan MB), `LAB-OPEN-046` (kondisi PA), `LAB-OPEN-047` (angka batas waktu dan penerima), `LAB-SIGN-002`; **bagian lonceng** tertahan `LAB-COORD-026` (`LAB-DEC-337`) |

**Alur dalam satu paragraf.** Analis menyimpan hasil → `LabCriticalFlagEvaluator` menilai hasil terhadap batas/aturan
yang **disetujui dan berlaku pada saat simpan** → kolom penanda pemeriksaan terisi, antrean mendahulukannya. Perilis
merilis → di transaksi rilis yang sama `LabCriticalEventOpener` membuat satu kejadian, menyalin tingkat batas waktu dari
setelan yang berlaku, dan menulis percobaan pemberitahuan *tertunda* bagi dokter pemesan dan DPJP. Sesudah rilis
tersimpan, `LabCriticalEventWorker` mengirim percobaan tertunda ke pusat pemberitahuan HR, mencatat eskalasi yang jatuh
tempo, dan menerapkan perubahan batas kritis terjadwal. Petugas mencatat laporan baca ulang lewat
`LabCriticalEventService` → kejadian tuntas → order dapat diselesaikan.

### 37.1 Bounded context, invariant, dan batas transaksi

Seluruhnya di `Laboratory Operations` (`BC-LAB`). Pusat pemberitahuan tetap milik `BC-HR`; DPJP dibaca dari Rawat Inap.

| Tindakan | Yang tersimpan bersama (satu `SaveChangesAsync`) | Penjaga konkurensi |
|---|---|---|
| Simpan hasil PK/MB (jalur yang ada) | Nilai hasil **+** `IsCritical`, `CriticalSource`, `CriticalEvaluatedAt` pemeriksaan | `LabExamination.Version` (yang ada) |
| Simpan laporan PA (jalur yang ada) | Isian laporan + tingkat temuan **+** kondisi kritis terpilih (`LabPathologyReportCriticalCondition` diganti utuh) | `LabPathologyReport.Version` (`S4e`) |
| Rilis PK/MB (`LabResultValidationService`) | Kolom rilis, riwayat, dokumen rekam medis (yang ada) **+** bila `IsCritical`: `LabCriticalEvent`, `LabCriticalEventLevel` 0..*n*, `LabCriticalNotificationAttempt` *Pending* 0..*n* | Token pemeriksaan; index unik `LabCriticalEvent.LabExaminationId` (`INV-89`) |
| Rilis laporan PA (`LabPathologyReportSignOffService`) | Seperti `S4e` **+** kejadian bila `FindingStatus = Critical` | Token laporan dan pemeriksaan; index unik `LabCriticalEvent.LabPathologyReportId` |
| Catat laporan baca ulang | `LabCriticalReadBackReport` per kejadian (1..*n* bila dikelompokkan, 37.10 butir 5); `LabCriticalEvent.Version`+1 setiap kejadian | `LabCriticalEvent.Version`; index unik `LabCriticalReadBackReport.LabCriticalEventId` (`INV-93`) |
| Catat catatan tambahan | `LabCriticalReadBackAddendum` | Tanpa token — hanya ditambahkan |
| Catat percobaan WhatsApp manual | `LabCriticalNotificationAttempt` saluran `WhatsAppManual` | Tanpa token |
| Pekerja — eskalasi satu tingkat | `LabCriticalEscalation` + percobaan *Pending* penerima tingkat itu; `LabCriticalEvent.Version`+1 | `LabCriticalEvent.Version` **dan** index unik `(LabCriticalEventId, LevelNumber)` (`INV-94`) |
| Pekerja — kirim pemberitahuan | Panggilan `IHrdNotificationService` (menyimpan sendiri, di luar transaksi Lab) → lalu kolom hasil percobaan | Baris percobaan dikunci `FOR UPDATE SKIP LOCKED`; `DedupKey` HR (`INV-96`) |
| Pekerja — terapkan batas terjadwal | Kolom `CriticalLow`/`CriticalHigh`/`IsCritical` batas + `AppliedAt` pengajuan | `LabValueBoundChangeRequest.Version` |
| Pengajuan nilai keselamatan (empat sasaran) | Baris pengajuan/versi; saat disetujui: riwayat bertanggal berlaku + `EffectiveUntil` versi yang digantikan | Token `Version` baris pengajuan; index unik tersaring *satu pengajuan terbuka per sasaran* (`VAL-32`, `VAL-199`) |

**Laporan baca ulang dan eskalasi pada detik yang sama** (A12.5): keduanya menaikkan `LabCriticalEvent.Version`. Yang
kalah menerima bentrok token: petugas melihat `409` `VAL-204` lalu membaca ulang (eskalasi sudah tercatat, laporan tetap
dapat dicatat); pekerja membaca ulang lalu **tidak** mencatat eskalasi karena kejadian sudah tuntas (`INV-94`).

**Pemberitahuan tidak pernah di dalam transaksi rilis** (`INV-96`): `IHrdNotificationService` memanggil
`SaveChangesAsync` sendiri pada `ApplicationDbContext` bersama, sehingga memanggilnya di tengah rilis akan ikut
menyimpan perubahan rilis yang belum lengkap. Rilis hanya menulis baris *Pending*; pengiriman milik pekerja.

### 37.2 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai S5 | Dibuat ulang? |
|---|---|---|---|
| Kejadian kritis dan anggotanya (6 tabel baru) | Laboratorium — `AGG-LAB-05` | Tulis | **Baru** |
| Setelan batas waktu pelaporan kritis (3 tabel baru) | Laboratorium | Tulis | **Baru** (`LabDisciplineSetting` tidak diperluas — setelan berversi dan berpengajuan, 37.9) |
| Kondisi kritis PA + pilihan pada laporan (2 tabel baru) | Laboratorium | Tulis | **Baru** |
| `LabExamination` | Laboratorium | +3 kolom penanda | Tidak |
| `LabValueBoundChangeRequest`, `LabValueBoundHistory` | Laboratorium | +2 dan +1 kolom | Tidak |
| `LabMicrobiologyCriticalRule` | Laboratorium | +12 kolom pengajuan dan keberlakuan | Tidak |
| `LabValueBound`, `LabValueOption`, `LabMicrobiologyIsolate`, `LabIsolateSusceptibility`, `LabPathologyReport` | Laboratorium | Baca (`LabPathologyReport.FindingStatus`) | Tidak — nol kolom |
| `HrdNotification` | Human Resource | Tulis **lewat** `IHrdNotificationService`; baca `IsRead`/`ReadAt` | **Tidak** — nol kotak pemberitahuan Lab (A12.15) |
| `ApplicationUser.WorkforceProfileId`, `MstDoctor`, `ApplicationUserOrganization` | Identitas / HR / Master | Baca: dokter → akun, pemegang jabatan | Tidak |
| `InpEpisode`, `InpDoctorAssignment` | Rawat Inap | Baca DPJP (`INT-13`) | Tidak |
| `RegPatientEncounter` | Registrasi | Baca status dan dokter kunjungan | Tidak |
| `LabTransitionHistory` | Laboratorium | Tidak bertambah jenis — pembukaan kejadian bukan transisi order (A12.9) | Tidak |
| `MrcClinicalDocumentIntegrity` | Rekam Medis | Tidak — kejadian bukan dokumen klinis (A12.10) | Tidak |

### 37.3 Class diagram

**Diagram 1 — kejadian kritis (`AGG-LAB-05`).**

```mermaid
classDiagram
    class LabCriticalEventController {
        +GetFilterMetadata() 200
        +GetSummary() 200
        +GetPaged(LabCriticalEventPagedQuery) 200
        +GetById(id) 200
        +GetByOrder(labOrderId) 200
        +GetRecipientOptions(id) 200
        +RecordReadBack(id, RecordLabCriticalReadBackRequest) 200
        +AddAddendum(id, AddLabCriticalReadBackAddendumRequest) 201
        +PrepareWhatsApp(id, doctorId) 200
        +RecordWhatsAppAttempt(id, RecordLabCriticalWhatsAppAttemptRequest) 201
    }
    class LabCriticalEventService
    class LabCriticalEventOpener {
        +OpenIfCriticalAsync(examination, releasedAt)
        +OpenIfCriticalAsync(pathologyReport, releasedAt)
    }
    class LabCriticalRecipientResolver {
        +ResolvePrimaryAsync(labOrder) 
        +ResolveLevelAsync(levelSnapshot)
    }
    class LabCriticalEventWorker {
        PeriodicTimer 1 menit
    }
    class LabCriticalNotificationDispatcher {
        +DispatchPendingAsync()
        +EscalateDueAsync()
        +ApplyScheduledBoundChangesAsync()
    }
    class IHrdNotificationService
    class LabConfirmingDoctorResolver
    class LabResultValidationService
    class LabPathologyReportSignOffService
    class LabOrderService
    LabCriticalEventController --> LabCriticalEventService : Baru
    LabCriticalEventService --> LabConfirmingDoctorResolver : Sudah ada
    LabResultValidationService --> LabCriticalEventOpener : Baru
    LabPathologyReportSignOffService --> LabCriticalEventOpener : Baru
    LabCriticalEventOpener --> LabCriticalRecipientResolver : Baru
    LabCriticalEventWorker --> LabCriticalNotificationDispatcher : Baru
    LabCriticalNotificationDispatcher --> IHrdNotificationService : Sudah ada (HR)
    LabCriticalNotificationDispatcher --> LabCriticalRecipientResolver
    LabOrderService --> LabCriticalEvent : baca penjaga INV-95
```

**Diagram 2 — penanda dan nilai keselamatan.**

```mermaid
classDiagram
    class LabCriticalFlagEvaluator {
        +EvaluateClinicalPathologyAsync(examination, savedAt)
        +EvaluateMicrobiologyAsync(examination, savedAt)
    }
    class LabExaminationService {
        +SaveResultAsync() memanggil penilai
    }
    class LabMicrobiologyResultService {
        +SaveAsync() memanggil penilai
    }
    class LabMicrobiologyCriticalRuleService {
        +IsCritical(organism, antibiotic, result, at)
        +IsIsolateCritical(organism, at)
        +ProposeAsync() ApproveAsync() RejectAsync() WithdrawAsync()
    }
    class LabCriticalBoundApprovalService {
        +SubmitAsync() + EffectiveFrom
        +ApproveAsync() terapkan atau jadwalkan
    }
    class LabCriticalSlaService {
        +ProposeAsync() ApproveAsync() RejectAsync() WithdrawAsync()
        +GetInForceAsync(discipline, at)
    }
    class LabPathologyCriticalConditionService {
        +ProposeAsync() ApproveAsync() RejectAsync() WithdrawAsync()
        +GetOptionsAsync(at)
    }
    class LabSafetyProposalRules {
        <<static>>
        +EnsureNotSelfDecision()
        +ResolveEffectiveAt()
    }
    LabExaminationService --> LabCriticalFlagEvaluator : Baru
    LabMicrobiologyResultService --> LabCriticalFlagEvaluator : Baru
    LabCriticalFlagEvaluator --> LabMicrobiologyCriticalRuleService : Diperluas
    LabCriticalBoundApprovalService --> LabSafetyProposalRules
    LabCriticalSlaService --> LabSafetyProposalRules
    LabPathologyCriticalConditionService --> LabSafetyProposalRules
    LabMicrobiologyCriticalRuleService --> LabSafetyProposalRules
```

### 37.4 Penjelasan setiap class

Lokasi akar: `Areas/HealthServices/LaboratoryManagement/` (disingkat `LM/`); configuration di
`Repositories/Configurations/HealthServices/LaboratoryManagement/`.

**Model dan configuration**

| Class | Status | Lokasi file | Isi |
|---|---|---|---|
| `LabCriticalEvent` | **Baru** | `LM/Models/LabCriticalEvent.cs` + `LabCriticalEventConfiguration.cs` | Akar `AGG-LAB-05` (37.6) |
| `LabCriticalEventLevel` | **Baru** | `LM/Models/LabCriticalEventLevel.cs` + configuration | Salinan tingkat batas waktu saat rilis (`INV-91`) |
| `LabCriticalNotificationAttempt` | **Baru** | `LM/Models/LabCriticalNotificationAttempt.cs` + configuration | Percobaan pemberitahuan sekaligus kotak keluar pekerja |
| `LabCriticalReadBackReport` | **Baru** | `LM/Models/LabCriticalReadBackReport.cs` + configuration | Laporan baca ulang lima isian |
| `LabCriticalReadBackAddendum` | **Baru** | `LM/Models/LabCriticalReadBackAddendum.cs` + configuration | Catatan tambahan |
| `LabCriticalEscalation` | **Baru** | `LM/Models/LabCriticalEscalation.cs` + configuration | Satu baris per (kejadian, tingkat) |
| `LabCriticalSlaVersion`, `LabCriticalSlaLevel`, `LabCriticalSlaRecipient` | **Baru** | `LM/Models/…` + configuration | Setelan batas waktu berversi per disiplin |
| `LabPathologyCriticalCondition` | **Baru** | `LM/Models/LabPathologyCriticalCondition.cs` + configuration | Data induk kondisi kritis PA berversi |
| `LabPathologyReportCriticalCondition` | **Baru** | `LM/Models/LabPathologyReportCriticalCondition.cs` + configuration | Kondisi terpilih pada laporan |
| `LabExamination` | Diperbarui | `LM/Models/LabExamination.cs` | +`IsCritical`, `CriticalSource`, `CriticalEvaluatedAt` |
| `LabValueBoundChangeRequest` | Diperbarui | `LM/Models/LabValueBoundChangeRequest.cs` | +`EffectiveFrom`, `AppliedAt` |
| `LabValueBoundHistory` | Diperbarui | `LM/Models/LabValueBoundHistory.cs` | +`EffectiveAt` |
| `LabMicrobiologyCriticalRule` | Diperbarui | `LM/Models/LabMicrobiologyCriticalRule.cs` | +12 kolom pengajuan/keberlakuan (37.6) |
| `ApplicationDbContext` | Diperbarui | `Repositories/ApplicationDbContext.cs` | 11 `DbSet` baru |

**Enum** (`LM/Enums/LaboratoryEnums.cs`, disimpan sebagai `integer`)

| Enum | Nilai | Bawaan |
|---|---|---|
| `LabCriticalFlagSource` | `None = 0`, `ClinicalPathologyNumeric = 1`, `ClinicalPathologyOption = 2`, `MicrobiologyIsolate = 3`, `MicrobiologySusceptibility = 4` | `None` |
| `LabSafetyChangeKind` | `Add = 1`, `Replace = 2`, `Retire = 3` | — (wajib) |
| `LabCriticalRecipientRole` | `OrderingDoctor = 1`, `Dpjp = 2`, `EscalationLevel = 3`, `ManualWhatsApp = 4` | — |
| `LabCriticalNotificationChannel` | `InApp = 1`, `WhatsAppManual = 2` | — |
| `LabCriticalNotificationOutcome` | `Pending = 0`, `Sent = 1`, `NoAccount = 2`, `Failed = 3`, `GaveUp = 4` | `Pending` |
| `LabCriticalReportChannel` | `Telephone = 1`, `InPerson = 2`, `Other = 3` | — |
| `LabCriticalSlaRecipientKind` | `Position = 1`, `User = 2` | — |
| `LabCriticalEventState` | `Open`, `Overdue`, `Escalated`, `Resolved` — **hanya di respons**, diturunkan (A12.7) | — |
| `LabBoundChangeStatus` (yang ada) | `Submitted`, `Approved`, `Rejected`, `Withdrawn` — **dipakai ulang** oleh keempat sasaran pengajuan | `Submitted` |

**Service**

| Class | Status | Lokasi | Fungsi | Dipanggil oleh | Transaksi |
|---|---|---|---|---|---|
| `LabCriticalFlagEvaluator` | **Baru** | `LM/Services/` | Menilai PK (angka dan pilihan) dan MB (isolat dan kepekaan) terhadap nilai yang **disetujui dan berlaku pada `savedAt`** (`INV-98`, `INV-100`); mengisi tiga kolom penanda; **tidak** menilai bila pemeriksaan sudah dirilis (`INV-101`) | `LabExaminationService`, `LabMicrobiologyResultService` saat simpan | Tidak — ikut transaksi pemanggil |
| `LabCriticalEventOpener` | **Baru** | `LM/Services/` | Membuat kejadian, salinan tingkat (`LabCriticalSlaService.GetInForceAsync(discipline, releasedAt)`), ringkasan beku, percobaan *Pending* penerima utama. Idempoten: kejadian yang sudah ada untuk sumber yang sama dibiarkan | Kedua titik rilis | Tidak — ikut transaksi rilis |
| `LabCriticalRecipientResolver` | **Baru** | `LM/Services/` | Dokter pemesan menurut `LAB-DEC-338`; DPJP menurut `INT-13` dan `LAB-OPEN-060` (37.10 butir 7); dokter → akun lewat `WorkforceProfileId`; penerima jabatan → pengguna `ApplicationUserOrganization` aktif | Opener, dispatcher | Baca saja |
| `LabCriticalEventService` | **Baru** | `LM/Services/` | Daftar pantau, rincian, per pesanan, pilihan penerima, laporan baca ulang (+ kelompok), catatan tambahan, persiapan dan pencatatan WhatsApp | Controller | Ya — satu `SaveChangesAsync` per tindakan |
| `LabCriticalNotificationDispatcher` | **Baru** | `LM/Services/` | Tiga pekerjaan per putaran (37.5): kirim, eskalasi, terapkan batas terjadwal | Pekerja | Ya — satu unit kerja per kejadian/percobaan |
| `LabCriticalEventWorker` | **Baru** | `LM/Services/LabCriticalEventWorker.cs` | `BackgroundService`, `PeriodicTimer` 1 menit, cakupan DI baru tiap putaran; pola `CliTransfusionReactionNoticeWorker` | `Program.cs` bila `runBackgroundJobs` | — |
| `LabCriticalSlaService` | **Baru** | `LM/Services/` | Versi setelan: ajukan, setujui, tolak, tarik; versi berlaku pada waktu *t* | Controller, opener | Ya |
| `LabPathologyCriticalConditionService` | **Baru** | `LM/Services/` | Kondisi kritis PA: ajukan (tambah/ganti/pensiunkan), putuskan, pilihan berlaku | Controller, `LabPathologyReportService` | Ya |
| `LabSafetyProposalRules` | **Baru** | `LM/Services/LabSafetyProposalRules.cs` (statis) | `VAL-33` pengusul ≠ penyetuju; `VAL-190` berlaku mulai; waktu efektif = `max(EffectiveFrom, DecidedAt)` | Keempat service pengajuan | — |
| `LabCriticalBoundApprovalService` | Diubah | `LM/Services/` | +`EffectiveFrom`; pengajuan bernilai **sama** dengan nilai tersimpan **diterima** bila nilai itu belum disetujui (`LAB-DEC-334` — pengesahan nilai lama) dan menulis riwayat; persetujuan menulis riwayat `EffectiveAt`; bila berlaku sekarang → kolom batas diubah seketika (`AppliedAt` terisi), bila ke depan → *terjadwal* | Controller yang ada, dispatcher | Ya |
| `LabValueBoundService` | Diubah | `LM/Services/` | Buat batas nilai: `CriticalLow`/`CriticalHigh` terisi atau pilihan `IsCritical = true` → `VAL-189`. Rincian membawa `criticalApprovalState` (37.10 butir 3) dan daftar *belum disetujui* bagi Kepala Instalasi | Controller yang ada | Ya |
| `LabMicrobiologyCriticalRuleService` | Diubah | `LM/Services/` | Tulis langsung → pengajuan (`Add`/`Replace`/`Retire`); `IsCritical(…, at)` dan `IsIsolateCritical(organism, at)` hanya memakai baris **disetujui** yang berlaku pada *at* | Controller, penilai, `LabMicrobiologyResultService` | Ya |
| `LabExaminationService` | Diubah | `LM/Services/` | Simpan hasil PK memanggil penilai; respons hasil membawa ruas penanda dan ringkas kejadian. Mesin batas saat simpan (`LoadNormalRangesAtResultAsync`) mendapat saudara `LoadCriticalBoundsAtAsync` yang membaca riwayat **disetujui** menurut `EffectiveAt` | Controller yang ada | Ya (yang ada) |
| `LabMicrobiologyResultService` | Diubah | `LM/Services/` | Simpan memanggil penilai; respons per isolat +`isCritical`; per baris kepekaan dinilai pada `CriticalEvaluatedAt` pemeriksaan, bukan saat dibaca | Controller yang ada | Ya (yang ada) |
| `LabPathologyReportService` | Diubah | `LM/Services/` | Simpan/finalkan menerima `criticalConditionIds`; `VAL-201` | Controller yang ada | Ya (yang ada) |
| `LabResultValidationService` | Diubah | `LM/Services/` | Rilis memanggil opener sebelum `SaveChangesAsync` (`INV-89`) | Controller yang ada | Ya (yang ada) |
| `LabPathologyReportSignOffService` | Diubah | `LM/Services/` | Sama, bila `FindingStatus = Critical` | Controller yang ada | Ya (yang ada) |
| `LabWorklistService` | Diubah | `LM/Services/` | Antrean Validasi: `isCritical` per butir; urutan 37.10 butir 4 | Controller yang ada | Baca |
| `LabOrderService` | Diubah | `LM/Services/` | `ReadCompletionBlockersAsync` + jenis `CriticalEventUnreported` (`VAL-202`); ringkas kejadian pada rincian order | Controller yang ada | Ya (yang ada) |

**Controller** (seluruhnya `[ApiController]`, `[Authorize]`, `[AccessPermission]` per action; `filters/metadata` dan
`summary` dideklarasikan **tepat sesudah konstruktor**; tanpa `<summary>` XML pada action)

| Controller | Status | Lokasi | Route | Service |
|---|---|---|---|---|
| `LabCriticalEventController` | **Baru** | `LM/Controllers/LabCriticalEventController.cs` | `api/v1/health-services/laboratory-management/lab-critical-events` | `LabCriticalEventService` |
| `LabCriticalSlaController` | **Baru** | `LM/Controllers/LabCriticalSlaController.cs` | `…/lab-critical-sla-versions` | `LabCriticalSlaService` |
| `LabPathologyCriticalConditionController` | **Baru** | `LM/Controllers/LabPathologyCriticalConditionController.cs` | `…/lab-pathology-critical-conditions` | `LabPathologyCriticalConditionService` |
| `LabMicrobiologyCriticalRuleController` | Diubah | yang ada | `…/lab-microbiology-critical-rules` | POST/PUT/DELETE menjadi pengajuan; +approve/reject/withdraw |
| `LabCriticalBoundApprovalController` (nama berkas yang ada) | Diubah | yang ada | `…/lab-value-bounds/{id}/critical-change-requests` | Body + `effectiveFrom` |
| `LabValueBoundController` | Diubah | yang ada | `…/lab-value-bounds` | +`GET /critical-approval-backlog` |
| `LabPathologyReportController`, `LabWorklistController`, `LabOrderController`, `LabExaminationController`, `LabMicrobiologyResultController` | Diubah (ruas respons) | yang ada | — | — |

**DTO** (`LM/DTOs/LabCriticalEventDtos.cs`, `LabCriticalSlaDtos.cs`, `LabPathologyCriticalConditionDtos.cs`; ruas
lengkap di `api-contract.md` 48)

| DTO | Jenis |
|---|---|
| `LabCriticalEventPagedQuery` | PagedQuery — `discipline`, `state`, `search` (nomor order/nama pasien), `openedFrom`, `openedTo` |
| `LabCriticalEventListItemResponse`, `LabCriticalEventDetailResponse`, `LabCriticalEventSummaryResponse`, `LabCriticalEventFilterMetadataResponse` | Response |
| `LabCriticalRecipientOptionsResponse` | Option |
| `RecordLabCriticalReadBackRequest` | Create |
| `AddLabCriticalReadBackAddendumRequest` | Create |
| `LabCriticalWhatsAppPreparationResponse`, `RecordLabCriticalWhatsAppAttemptRequest` | Response / Create |
| `ProposeLabCriticalSlaVersionRequest`, `LabCriticalSlaVersionResponse`, `LabCriticalSlaPagedQuery` | Create / Response / PagedQuery |
| `ProposeLabPathologyCriticalConditionRequest`, `LabPathologyCriticalConditionResponse`, `LabPathologyCriticalConditionOption` | Create / Response / Option |
| `DecideLabSafetyProposalRequest` | Status — `decisionNote`; dipakai keputusan SLA, kondisi PA, aturan MB (pola `DecideCriticalBoundChangeRequest`) |
| `SubmitCriticalBoundChangeRequest` (yang ada) | Diperbarui — +`effectiveFrom` |
| `LabMicrobiologyCriticalRuleRequest` (yang ada) | Diperbarui — +`proposalReason`, `effectiveFrom` |

### 37.5 Urutan pemeriksaan per tindakan

**Simpan hasil PK** (jalur yang ada, langkah ditambahkan sebelum tulis): hasil belum dirilis → `savedAt = now` →
`LoadCriticalBoundsAtAsync(bound, savedAt)` membaca riwayat `CriticalLow`/`CriticalHigh`/`CriticalOptions` yang
`ApprovedByUserId` terisi dan `EffectiveAt <= savedAt`, terbaru per ruas → angka `< low` atau `> high`, atau kode
pilihan ada di daftar kritis → `IsCritical = true` dengan sumbernya; selain itu `false`, `None`. Batas tanpa riwayat
disetujui (*belum disetujui*) tidak pernah menandai (`INV-98`, `AC-412`).

**Simpan hasil MB**: untuk setiap isolat — aturan *hanya kuman* (antibiotik **dan** interpretasi kosong) yang disetujui dan
berlaku pada `savedAt` cocok dengan kuman → isolat kritis (`MicrobiologyIsolate`); untuk setiap baris kepekaan — aturan
lain → kritis (`MicrobiologySusceptibility`). Satu saja → pemeriksaan kritis (`INV-100`, `AC-414`).

**Rilis** (kedua titik): langkah rilis yang ada lengkap → bila sumber kritis: (1) kejadian sudah ada untuk sumber ini →
lewati (rilis ulang tidak membuat kejadian kedua, `AC-404`); (2) setelan berlaku pada `releasedAt` → salin tingkat, `DueAt`
tingkat *n* = `releasedAt` + jumlah menit tingkat 1..*n*; tanpa setelan → nol tingkat, `SlaVersionId` kosong (*tanpa
batas waktu*, `INV-91`); (3) penerima utama → satu percobaan per penerima unik (akun sama tidak digandakan): punya akun →
*Pending*; tanpa akun → *NoAccount* dengan nama tersalin (`AC-416`); (4) simpan bersama rilis. Pelanggaran unik `23505`
pada kejadian → rilis `409` `VAL-187`/`VAL-204` (dua perilis serentak; yang kalah membaca ulang).

**Catat laporan baca ulang** — `POST …/lab-critical-events/{id}/read-back-report`:
1. Kejadian ada (`404`). 2. Belum tuntas (`VAL-191` `409`). 3. Penerima: tepat satu dari *pilihan* (`recipientDoctorId`
atau `recipientUserId`) atau *ketikan* (`recipientName`); `recipientRole` wajib (`VAL-192`). 4. Sarana *Lainnya* →
keterangan wajib (`VAL-193`). 5. `readBackConfirmed = true` dan `readBackText` terisi (`VAL-194`). 6. `reportedAt` ≥ saat
kejadian dibuka dan ≤ sekarang + 1 menit toleransi jam perangkat (`VAL-195`). 7. `additionalEventIds` (bila ada): setiap
kejadian sepesanan, belum tuntas (`VAL-196`). 8. Pelapor = akun login, nama dan jabatan disalin; ruas pelapor di body
diabaikan (`AC-408`). 9. Tulis satu laporan per kejadian, isi sama, `RecordingBatchId` sama; `Version`+1 tiap kejadian.

**Catat catatan tambahan** — kejadian sudah tuntas (`VAL-197` `409` bila belum); isi dan alasan wajib (`VAL-197` `422`).
Laporan asli tidak disentuh (`INV-93`).

**WhatsApp manual** — persiapan: dokter terpilih punya nomor WhatsApp (`VAL-203`); teks templat tanpa data klinis
(37.10 butir 9). Pencatatan: hasil *Sent*/*Failed* oleh petugas berizin `Report`; tidak menuntaskan (`INV-92`).

**Pekerja, setiap 1 menit** (`LabCriticalNotificationDispatcher`; berhenti bersih saat aplikasi berhenti):
1. **Kirim.** Ambil ≤ 50 percobaan `InApp` *Pending* atau *Failed* dengan `NextAttemptAt <= now`, kunci `FOR UPDATE SKIP
   LOCKED`. Kelompokkan per (pesanan, pengguna penerima) → satu `HrdNotificationRequest` per kelompok, `DedupKey` =
   `LAB-CRIT:{id percobaan pertama}`. Berhasil → semua anggota kelompok *Sent*, `HrdNotificationId` disalin. Gagal →
   *Failed*, `AttemptCount`+1, `NextAttemptAt` = 1, 2, 4, 8 menit; sesudah percobaan ke-5 → *GaveUp* dan tampil di
   daftar pantau (37.10 butir 8). Panggilan ulang sesudah aplikasi mati di tengah jalan tidak menggandakan karena
   `DedupKey` sama (`INV-96`).
2. **Eskalasi.** Ambil kejadian belum tuntas yang punya tingkat `DueAt <= now` tanpa eskalasi; per kejadian: kunci, baca
   ulang, pastikan belum tuntas dan tingkat sebelumnya sudah tercatat → tulis `LabCriticalEscalation` (penerima terurai
   saat itu) + percobaan *Pending* per pengguna; jabatan tanpa pemegang → satu percobaan *NoAccount* bernama jabatan.
   Beberapa tingkat yang sama-sama jatuh tempo dicatat berurutan pada putaran yang sama (`INV-94`, `AC-406`).
3. **Terapkan batas terjadwal.** Pengajuan batas kritis *Approved*, `AppliedAt` kosong, waktu efektif ≤ now → salin ke
   kolom batas, isi `AppliedAt`. Penilaian hasil tidak bergantung langkah ini (riwayat sudah bertanggal berlaku); langkah
   ini hanya menyegarkan nilai tampilan batas.

**Penyelesaian order** — `ReadCompletionBlockersAsync` menambah satu butir per kejadian belum tuntas pesanan itu:
`kind = CriticalEventUnreported`, nama pemeriksaan (PA: *Laporan Patologi Anatomi*). Ada butir → `409` (`VAL-146` dan/atau
`VAL-202`) (`INV-95`, `AC-402`).

**Pengajuan nilai keselamatan** (empat sasaran, satu pola): ajukan → alasan wajib (`VAL-31`), `effectiveFrom` kosong atau
≥ sekarang − 1 menit (`VAL-190`), satu pengajuan terbuka per sasaran (`VAL-32`/`VAL-199`), isi sah (`VAL-106`, `VAL-198`,
`VAL-200`) → *Submitted*. Setujui → pemegang `LabCriticalBound : Approve`, bukan pengusul (`VAL-33`), belum diputuskan
(`VAL-34`) → waktu efektif = `max(effectiveFrom, now)`; versi yang digantikan/dipensiunkan mendapat `EffectiveUntil` =
waktu efektif itu. Tolak → sama tanpa perubahan nilai. Tarik → hanya pengusul (`VAL-35`).

### 37.6 Status model dan dampak migration

**Tabel baru** (rincian seluruh kolom: `erd/data-dictionary.md` bagian 26; semuanya mewarisi `IdentityModel`, index unik
tersaring `"IsDelete" = false`, `DeleteBehavior.Restrict` pada setiap FK):

| Tabel | Kolom pokok | Index / constraint |
|---|---|---|
| `LabCriticalEvent` | `LabOrderId` FK, `LabExaminationId` FK?, `LabPathologyReportId` FK?, `Discipline`, `OpenedAt`, `CriticalSummarySnapshot` varchar(500) **sensitif**, `SlaVersionId` FK?, `Version` | Unik tersaring per `LabExaminationId` dan per `LabPathologyReportId` (keduanya `IS NOT NULL`); CHECK tepat satu sumber; index `LabOrderId`; index `(Discipline, OpenedAt)` |
| `LabCriticalEventLevel` | `LabCriticalEventId` FK, `LevelNumber`, `DelayMinutes`, `DueAt`, `RecipientsSnapshot` text (JSON) | Unik `(LabCriticalEventId, LevelNumber)`; index `DueAt` |
| `LabCriticalNotificationAttempt` | `LabCriticalEventId` FK, `RecipientRole`, `LevelNumber`?, `RecipientUserId`?, `RecipientDoctorId`?, `RecipientNameSnapshot`, `Channel`, `Outcome`, `AttemptCount`, `LastAttemptAt`?, `NextAttemptAt`?, `FailureCode`?, `HrdNotificationId`?, `WhatsAppNumberSnapshot`? **sensitif**, `RecordedByUserId`?, `DedupKey`? | Unik tersaring `DedupKey` (`IS NOT NULL`); index `(Channel, Outcome, NextAttemptAt)` |
| `LabCriticalReadBackReport` | `LabCriticalEventId` FK, pelapor (id, nama, jabatan), penerima (`RecipientDoctorId`?, `RecipientUserId`?, `RecipientNameSnapshot`, `RecipientRoleText`), `ReportedAt`, `RecordedAt`, `Channel`, `ChannelNote`?, `ReadBackConfirmed`, `ReadBackText` **sensitif**, `RecordingBatchId`? | **Unik** `LabCriticalEventId` (`INV-93`); CHECK `ReadBackConfirmed = true` |
| `LabCriticalReadBackAddendum` | `ReadBackReportId` FK, `Content` **sensitif**, `Reason`, pelaku, `RecordedAt` | Index `ReadBackReportId` |
| `LabCriticalEscalation` | `LabCriticalEventId` FK, `LevelNumber`, `DueAt`, `RecordedAt`, `RecipientsResolvedSnapshot` text, `RecipientCount` | **Unik** `(LabCriticalEventId, LevelNumber)` (`INV-94`) |
| `LabCriticalSlaVersion` | `Discipline`, `VersionNumber`, pola pengajuan (37.6 bawah) | Unik `(Discipline, VersionNumber)`; unik tersaring `Discipline` `WHERE RequestStatus = Submitted` (`VAL-199`) |
| `LabCriticalSlaLevel` | `SlaVersionId` FK, `LevelNumber` 1..5, `DelayMinutes` 1..1440 | Unik `(SlaVersionId, LevelNumber)` |
| `LabCriticalSlaRecipient` | `SlaLevelId` FK, `RecipientKind`, `DepartmentId`?, `PositionId`?, `UserId`?, `NameSnapshot` | CHECK: `Position` → departemen dan jabatan terisi, pengguna kosong; `User` → sebaliknya |
| `LabPathologyCriticalCondition` | `ConditionCode` varchar(30), `Name` varchar(200), `Description`?, pola pengajuan | Unik tersaring `SupersedesConditionId` `WHERE RequestStatus = Submitted` |
| `LabPathologyReportCriticalCondition` | `LabPathologyReportId` FK, `LabPathologyCriticalConditionId` FK | Unik tersaring pasangan |

**Pola pengajuan bersama** (kolom yang sama pada `LabCriticalSlaVersion`, `LabPathologyCriticalCondition`, dan tambahan
`LabMicrobiologyCriticalRule`): `RequestStatus` (`LabBoundChangeStatus`), `ChangeKind` (`LabSafetyChangeKind`),
`Supersedes…Id` FK diri sendiri?, `ProposalReason` varchar(500), `ProposedByUserId`, `ProposedAt`, `EffectiveFrom`?,
`EffectiveUntil`?, `DecidedByUserId`?, `DecidedAt`?, `DecisionNote` varchar(500)?, `Version`. Baris **berlaku pada t** =
`RequestStatus = Approved` ∧ `ChangeKind ≠ Retire` ∧ waktu efektif ≤ t ∧ (`EffectiveUntil` kosong ∨ `EffectiveUntil` > t).

**Kolom tabel yang ada:**

| Tabel | Kolom | Tipe | Null | Bawaan | Arti |
|---|---|---|:---:|---|---|
| `LabExamination` | `IsCritical` | `boolean` | Tidak | `false` | Penanda kritis (`LAB-DC-088`) |
| | `CriticalSource` | `integer` (`LabCriticalFlagSource`) | Tidak | `0` | Dasar penanda |
| | `CriticalEvaluatedAt` | `timestamptz` | Ya | `null` | Saat simpan yang dinilai; dasar penilaian ulang per baris MB |
| `LabValueBoundChangeRequest` | `EffectiveFrom` | `timestamptz` | Ya | `null` (= saat disetujui) | `LAB-DEC-335` |
| | `AppliedAt` | `timestamptz` | Ya | `null` | Saat nilai disalin ke kolom batas |
| `LabValueBoundHistory` | `EffectiveAt` | `timestamptz` | Ya | `null` (= `OccurredAt`) | Waktu berlaku ruas kritis yang disetujui |
| `LabMicrobiologyCriticalRule` | 12 kolom pola pengajuan di atas (`SupersedesRuleId`) | — | — | — | `IsActive` dipertahankan, **tidak lagi dibaca** penilai (37.9) |

**Pengisian data lama dalam migration** (perlu izin bersama pembuatan migration):

| Data | Pengisian | Dasar |
|---|---|---|
| `LabValueBoundHistory` ruas kritis yang `ApprovedByUserId` terisi | `EffectiveAt = OccurredAt` | Persetujuan lama berlaku seketika |
| Batas kritis yang diisi saat batas dibuat (devYoga 8 dari 10) | **Tanpa** pengisian — tanpa riwayat disetujui, otomatis *belum disetujui* | `LAB-DEC-334` |
| `LabMicrobiologyCriticalRule` yang ada (devYoga 1 aktif) | `RequestStatus = Submitted`, `ChangeKind = Add`, `ProposedByUserId` = pembuat baris (kolom audit), `ProposalReason` = *"Aturan sebelum S5 — menunggu persetujuan"*; baris nonaktif → `Withdrawn` | 37.10 butir 3 |
| `LabExamination` lama | `IsCritical = false`, `CriticalSource = None` | Peralihan BR-161 butir 10 — hasil terrilis sebelum `S5` tidak membuka kejadian |

### 37.7 Rencana migration dan urutan rilis

Satu migration, **`AddLabCriticalEventReporting`**: 11 tabel, 18 kolom pada empat tabel lama, pengisian 37.6. Aditif —
dapat diterapkan tanpa mematikan layanan, **tetapi** kode lama yang masih menulis aturan MB langsung akan membuat baris
dengan kolom pengajuan bawaan; maka migration dan kode backend dirilis bersama. **Mundur:** `Down` menghapus tabel dan
kolom baru; aman hanya sebelum kejadian nyata tercatat — sesudah go-live mundur = rilis kode perbaikan, bukan `Down`.
**Pembuatan dan penerapannya menunggu konfirmasi pemilik modul tersendiri** (aturan repository).

Urutan: migration → model/penilai/penanda (antrean) → kejadian + opener + penjaga order → pekerja + pemberitahuan →
pengajuan empat sasaran → frontend → langkah rilis (Role Access, isi klinis, setelan disetujui, `LAB-COORD-026`).

### 37.8 Rencana data master awal

| Data | Isi awal | Pengisi |
|---|---|---|
| Setelan batas waktu per disiplin | **Kosong** — disiplin tanpa setelan tampil *tanpa batas waktu* dan tidak bereskalasi (`INV-91`) | Kepala Instalasi lewat pengajuan (`LAB-OPEN-047`) |
| Kondisi kritis PA | **Kosong** — `VAL-201` hanya menuntut kondisi bila daftar berlaku tidak kosong (37.10 butir 6) | `DR-LAB-003` (`LAB-OPEN-046`) |
| Aturan kritis MB | Baris lama menjadi pengajuan (37.6) | `DR-LAB-002` (`LAB-OPEN-041`) |
| Batas kritis PK | Nilai lama tetap tersimpan, *belum disetujui*; daftar `critical-approval-backlog` untuk pengesahan sekali jalan | Kepala Instalasi |
| Izin baru | Seeder `LabCriticalEventPermissionSeeder` menyalin dari pemegang sumber (37.10 butir 2) | Otomatis saat start |
| devYoga uji | Setelan uji `UJI-S5` (PK 15 menit, tingkat 1 = Kepala Instalasi), satu kondisi PA uji, pengesahan Kalium — **lewat aplikasi atas izin tulis tersendiri** | Sesi UAT |

### 37.9 Yang sengaja tidak dibuat

| Tidak dibuat | Sebab |
|---|---|
| Status *Kritis* pada pemeriksaan atau order; kolom status kejadian | `LAB-DEC-080`; keadaan kejadian diturunkan (A12.7) |
| Kotak pemberitahuan atau lonceng milik Lab | `BC-HR` pemiliknya (`LAB-DEC-337`, `AC-415`) |
| Panggilan `IUnifiedNotificationGatewayService` | Kategori terpaku `WORKFLOW`; `IHrdNotificationService` dipakai langsung (`CAP-P41-14`) |
| Pengiriman pemberitahuan dalam transaksi rilis | `INV-96` (37.1) |
| WhatsApp/email otomatis | `LAB-COORD-017` |
| Penyuntingan/penghapusan laporan baca ulang | `INV-93` |
| Satu tabel pengajuan umum untuk empat sasaran | Batas kritis sudah punya tabel dan endpoint berjalan; tiga sasaran baru memakai **pola baris berversi** (kolom sama) agar baris berlaku pada *t* terbaca tanpa menerapkan ulang pengajuan (37.10 butir 10) |
| Perluasan `LabDisciplineSetting` untuk batas waktu | Setelan bertingkat, berversi, dan berpengajuan; satu baris setelan disiplin tidak dapat menampung riwayat versi |
| Kolom penanda per isolat/per baris kepekaan | Dinilai ulang dari aturan berlaku pada `CriticalEvaluatedAt` — hasilnya tetap, tanpa kolom tambahan |
| `ResolvedAt` pada kejadian | Fakta tuntas = keberadaan laporan baca ulang (index unik) |
| Jadwal jaga HR sebagai penerima eskalasi | `LAB-DEC-329` |
| Kejadian bagi hasil terrilis sebelum `S5` | BR-161 butir 10 |

### 37.10 Keputusan yang diminta pada persetujuan kontrak

| No | Usulan rancangan | Kenapa |
|---:|---|---|
| 1 | **Penyetuju keempat sasaran = `LabCriticalBound : Approve`** yang ada; nol aksi penyetuju baru | Makna bisnisnya satu (A12.8: Kepala Instalasi atau delegasinya); satu pemberian izin |
| 2 | **Seeder izin** menyalin: `LabCriticalEvent : Read` ← pemegang `LabWorklist : Read`; `LabCriticalEvent : Report` ← pemegang `LabExaminationResult : Update` (analis pengisi hasil) **dan** `LabExaminationResult : Validate` (dokter lab) — `LAB-DEC-332`; `LabCriticalSla : Read/Update` ← `LabDisciplineSetting : Read/Update`; `LabPathologyCriticalCondition : Read/Create/Update/Delete` ← `LabPathologyParameter : Read/Create/Update`, dan `Delete` ← `LabPathologyParameter : Update` (parameter PA tidak punya `Delete`) | Pemegang hari ini sudah orang yang tepat; tanpa itu fitur tak terpakai sampai Role Access diatur manual |
| 3 | **Data lama menjadi *belum disetujui*:** batas kritis PK tanpa riwayat disetujui tidak menandai; aturan MB lama menjadi pengajuan (pengusul = pembuatnya) | `LAB-DEC-334`; `LAB-DEC-327` — hari ini nol aturan MB yang pernah melewati pemeriksa kedua |
| 4 | **Urutan Antrean Validasi:** kritis → cito → paling lama menunggu | `LAB-DEC-331` *"mendahulukan seperti cito"*; hasil kritis bukan cito lebih mendesak dari cito biasa |
| 5 | **`ARCH-GAP-LAB-31` diadopsi:** (a) pemberitahuan dikelompokkan per (pesanan, penerima) dalam satu putaran pekerja; (b) satu kali pencatatan boleh menuntaskan beberapa kejadian **sepesanan** (`additionalEventIds`), tetap satu laporan per kejadian berisi sama | Kalium dan Natrium kritis lazim dilaporkan dalam satu telepon |
| 6 | **Kondisi PA wajib hanya bila daftar kondisi berlaku tidak kosong** (`VAL-201`) | Sampai `LAB-OPEN-046` diisi, patolog tetap dapat menandai Kritis |
| 7 | **`LAB-OPEN-060` *episode aktif*:** rawat inap = episode pesanan berstatus `Admitted`/`DischargePending` dengan DPJP aktif (pola `InpAdmissionSourceReader`) → DPJP itu; non-rawat inap = kunjungan bukan `Completed`/`Cancelled`/`NoShow` → dokter kunjungan. Akun yang sama dengan dokter pemesan tidak dikirimi dua kali | Arah sementara putaran 41 |
| 8 | **Kirim ulang:** paling banyak 5 percobaan (jeda 1, 2, 4, 8 menit), lalu *GaveUp* tampil di daftar pantau | Kegagalan pusat pemberitahuan tidak boleh senyap |
| 9 | **Isi pemberitahuan dan teks WhatsApp:** judul *Hasil laboratorium kritis*; isi *"Ada hasil laboratorium kritis untuk pasien Anda (No. order {nomor}). Mohon segera hubungi Laboratorium."* — nomor order disebut, **tanpa** nama pasien, nama pemeriksaan, nilai, diagnosis; prioritas `Critical`; kategori `LAB_CRITICAL` | `INV-97`; nomor order bukan data klinis dan membantu dokter mencari pasien |
| 10 | **Bentuk pengajuan:** batas kritis PK tetap tabel pengajuan yang ada (+berlaku mulai); SLA, aturan MB, dan kondisi PA memakai **baris berversi** berkolom pengajuan sama | 37.9; mesin keberlakuan *pada t* paling sederhana |
| 11 | **`ARCH-GAP-LAB-32` tautan pemberitahuan:** ke halaman berkas rekam medis pasien yang memuat dokumen hasil Lab (dapat dibuka dokter tanpa izin layar Lab); rute pastinya dibaca dari frontend Rekam Medis saat `plan-module-delivery` | Dokter tidak memegang izin layar kerja Lab |
| 12 | **Pemberitahuan dikirim pekerja**, jeda ≤ 1 menit sesudah rilis; tanpa `runBackgroundJobs` tidak ada pengiriman maupun eskalasi | Satu jalur kirim yang dapat dicoba ulang; batas waktu pelaporan lazimnya ≥ 15 menit |

### 37.11 Keamanan, privasi, dan pencatatan

Kolom sensitif (`CriticalSummarySnapshot`, `ReadBackText`, `Content` catatan tambahan, `WhatsAppNumberSnapshot`) **tidak**
masuk log audit maupun respons daftar pantau — hanya rincian kejadian bagi pemegang `LabCriticalEvent : Read`. Log audit
(`LoggerService`, isi di teks pesan — `loggerservice-abaikan-payload`) menulis jenis tindakan, id kejadian, id pesanan,
tingkat, dan jumlah penerima. Pekerja memakai pelaku sistem; log putaran hanya hitungan. Nomor WhatsApp dikembalikan
utuh hanya pada persiapan WhatsApp (petugas berizin `Report`), sama dengan pola `S17-1`.

### 37.12 Strategi uji

Harness InMemory/SQLite (pola `BE-LAB-73`/`78`; awas `harness-sqlite-desimal-teks` untuk batas angka dan
`harness-cabut-indeks-unik-tersaring` untuk `INV-89`/`INV-93`/`INV-94` → wajib `TegakkanKunciUnikAsync`):
`AC-402`..`AC-416`; kontrol negatif minimal tiga (mutasi penilai yang mengabaikan *disetujui*, mutasi eskalasi tanpa
cek tuntas, mutasi penjaga order). Pekerja diuji dengan jam tiruan dan `IHrdNotificationService` tiruan yang gagal dua
kali. HTTP devYoga sesudah migration diterapkan **atas izin tersendiri**, dengan backend `runBackgroundJobs` hidup;
dua akun berbeda untuk pengusul/penyetuju.

### 37.13 Traceability bagian 37

| Butir | Keputusan | Invariant | AC |
|---|---|---|---|
| Penanda PK | `LAB-DEC-331`, `334`, `335` | `INV-98`, `INV-101` | `AC-403`, `AC-412`, `AC-413` |
| Penanda MB | `LAB-DEC-103`, `336` | `INV-100`, `INV-101` | `AC-403`, `AC-414` |
| Penanda PA + kondisi | `LAB-DEC-331`; BR-161 butir 1 | — | `AC-403` |
| Kejadian saat rilis | BR-161 butir 2 | `INV-89`..`INV-91` | `AC-404` |
| Pemberitahuan | `LAB-DEC-328`, `337`, `338` | `INV-96`, `INV-97` | `AC-405`, `AC-415`, `AC-416` |
| Laporan baca ulang | `LAB-DEC-177`, `332` | `INV-92`, `INV-93` | `AC-407`, `AC-408` |
| Catatan tambahan | `LAB-DEC-333` | `INV-93` | `AC-409` |
| Eskalasi | `LAB-DEC-329` | `INV-94` | `AC-406`, `AC-407` |
| Daftar pantau | BR-161 butir 6, 10 | — | `AC-411` |
| Penjaga order | `LAB-DEC-330` | `INV-95` | `AC-402` |
| Pengajuan empat sasaran | `LAB-DEC-175`, `327`, `335` | `INV-99` | `AC-410`, `AC-413` |
## 38. Rancangan 2026-12-16 — `S6-1` koreksi ganti nilai sesudah rilis

> **Status: `approved`** 2026-12-16 — kontrak `LAB-API-v1` `r55`, `LAB-VAL-v1` `r26`, `LAB-STATE-v1` `r16`, `LAB-PERM-v1`
> revision 23, `LAB-INT-v1` `r10`, keenam belas butir 38.10, dan butir `F24-1`..`F24-11` (dialog `F24-2`, menu `F24-4` sesuai
> usulan) disetujui Yoga Aji Pratama (*"saya setujui lanjutkan"*). Pembuatan dan penerapan migration tetap menunggu izin tersendiri.

### 38.0 Identitas dan gerbang masukan

| Field | Value |
|---|---|
| Slice | `S6-1` — `LAB-DEC-340`..`LAB-DEC-353`, BR-162 beserta amandemen putaran 44; keputusan pengikat `LAB-DEC-003`, `007`, `080`, `082`, `138`, `171`, `174`, `178`, `179`, `180`, `298`, `315`, `338`; `LAB-DEC-020` **`superseded`** oleh `LAB-DEC-349` |
| Masukan | decisions **rev 159** (amendment pass putaran 43 + closure pass putaran 44, `AC-417`..`AC-430`); capability map **rev 14** (`CAP-P43-01`..`28`); `LAB-DA-001` **rev 16** bagian A13 (`AGG-LAB-06`, `LAB-DC-100`..`105`, `INV-102`..`INV-116`, `ARCH-GAP-LAB-37`..`43`) |
| Kesiapan domain | `DOMAIN_ARCHITECTURE_READY` (A13.14) |
| Source | BE `120cceed`, FE `e822eaef3` — sama dengan impact scan rev 14 (diperiksa ulang 2026-12-16 sebelum desain) |
| Kontrak yang diusulkan | `LAB-API-v1` `r55` (bagian 50), `LAB-VAL-v1` `r26` (bagian 28, `VAL-205`..`VAL-222`), `LAB-STATE-v1` `r16` (bagian 18), `LAB-PERM-v1` revision 23 (bagian 25), `LAB-INT-v1` `r10` (bagian 14) |
| Pemakaian nyata | Tertahan `RM-DEC` (`LAB-COORD-027`, `INV-114`) bagi seluruh disiplin; `LAB-SIGN-002` bagi PK/MB (`LAB-DEC-350`); isi daftar alasan `LAB-OPEN-061`; bagian lonceng `LAB-COORD-026` |

**Alur dalam satu paragraf.** Pemegang kode `LAB-VAL-{disiplin}` membuka hasil terrilis → `POST lab-result-corrections`
membawa **isi usulan lengkap** (bentuk sama dengan formulir simpan hasil disiplinnya) dan kode alasan → baris
`LabResultCorrectionRequest` *Submitted* tersimpan; sejak itu gerbang penyerahan memberi `CorrectionPending` dan
penyelesaian order menolak dengan butir `CorrectionPending`. Pemegang kode `LAB-REL-{disiplin}` membuka daftar *Koreksi
Menunggu* → `POST …/{id}/approve` → dalam **satu** `SaveChangesAsync`: versi 1 disalin dari kolom hasil bila belum ada,
versi berlaku lama *Superseded*, kolom hasil diganti isi usulan, penanda kritis dinilai dengan aturan **saat itu**, versi
baru *Current*, kejadian kritis lama yang belum dilaporkan ditutup *digantikan koreksi*, kejadian baru dibuka bila
kritis, baris percobaan lonceng *Pending* ditulis bila tidak kritis, pengajuan *Approved*. Sesudah tersimpan: log audit,
lalu dokumen pasien versi berikutnya diterbitkan bila order sudah *Selesai*; pekerja `S5` mengirim lonceng.

### 38.1 Bounded context, invariant, dan batas transaksi

Seluruhnya di `Laboratory Operations` (`BC-LAB`). Rekam Medis membaca lewat pembaca sumber milik Lab (`INT-08`); pusat
pemberitahuan milik `BC-HR` (`INT-12`); penunjukan kewenangan klinis milik `BC-HR` Credentialing.

| Tindakan | Yang tersimpan bersama (satu `SaveChangesAsync`) | Penjaga konkurensi |
|---|---|---|
| Ajukan koreksi | `LabResultCorrectionRequest` *Submitted* | Index unik tersaring *satu pengajuan terbuka per hasil* (`INV-103`); token `Version` pemeriksaan/laporan dibandingkan dengan `expectedResultVersion` |
| Setujui koreksi | Keputusan pengajuan; `LabResultVersion` versi 1 (bila belum ada) + versi baru; versi lama `Superseded`; kolom hasil pemeriksaan/laporan (PK: nilai; MB: temuan + isolat + kepekaan lewat `ReplaceIsolatesAsync`; PA: isian laporan, tingkat temuan, kondisi kritis); tiga kolom penanda kritis; `LabCriticalEvent` lama → `SupersededAt` + percobaannya *Superseded*; `LabCriticalEvent` baru + tingkat + percobaan *Pending* (bila kritis); `LabResultCorrectionNotificationAttempt` *Pending* (bila tidak kritis); `LabTransitionHistory` | `LabResultCorrectionRequest.Version`; `LabExamination.Version` / `LabPathologyReport.Version`; index unik versi berlaku (`INV-107`); index unik kejadian per (sumber, versi) (`INV-110`) |
| Tolak koreksi | Keputusan pengajuan (`Rejected` + alasan) | `LabResultCorrectionRequest.Version` |
| Tarik koreksi | Keputusan pengajuan (`Withdrawn`) | `LabResultCorrectionRequest.Version` |
| Ubah aktivasi disiplin | Satu baris `LabResultCorrectionActivation` baru (berhistori) | Pola `LabPatientDeliveryActivation`: baris terbaru per disiplin dibaca dalam transaksi |
| Sesudah persetujuan tersimpan | Log audit; `EnsureIssuedAsync` bila order *Selesai* dan dokumen sudah ada (versi n+1, `INV-112`) | Di **luar** transaksi persetujuan (`INV-106`); gagal → gerbang `DocumentNotReady` dan dicoba lagi pada pembacaan berikutnya |
| Pekerja — kirim lonceng koreksi | Panggilan `IHrdNotificationService` lalu kolom hasil percobaan | Baris percobaan dikunci `FOR UPDATE SKIP LOCKED`; `DedupKey` HR (pola `INV-96`) |

**Kenapa persetujuan menyentuh tiga aggregate sekaligus** — ditetapkan A13.5, tidak dirancang ulang di sini: versi koreksi
kritis tanpa kejadiannya, atau kejadian lama yang tetap menahan order sesudah nilainya diganti, tidak boleh terjadi walau
sesaat. Menulis baris percobaan *Pending* di dalam transaksi **bukan** mengirim (pola `S5` 37.1): pengiriman milik
pekerja.

**Balapan pengajuan dengan penyelesaian order (`ARCH-GAP-LAB-42`) — usulan: tanpa kunci tambahan.** Bila pengajuan dan
*Selesaikan order* tersimpan pada detik yang sama, hasil akhirnya *order Selesai dengan satu pengajuan terbuka* — keadaan
yang **sah** dan sama persis dengan pengajuan yang masuk sedetik sesudah order selesai (`LAB-DEC-344`: order Selesai
tetap Selesai). Dokumen versi 1 yang terbit saat itu langsung tertahan gerbang `CorrectionPending`; sesudah disetujui,
versi 2 terbit. Tidak ada keadaan ilegal yang perlu dicegah dengan kunci pesanan (38.10 butir 5).

### 38.2 Tabel kepemilikan data

| Kelompok data | Pemilik | Dipakai `S6-1` | Dibuat ulang? |
|---|---|---|---|
| Pengajuan koreksi dan percobaan loncengnya (2 tabel baru) | Laboratorium — `AGG-LAB-06` | Tulis | **Baru** |
| Versi hasil (1 tabel baru) | Laboratorium — anggota `AGG-LAB-01` | Tulis | **Baru** |
| Aktivasi koreksi per disiplin (1 tabel baru) | Laboratorium | Tulis | **Baru** — `LabPatientDeliveryActivation` **tidak** diperluas (38.9) |
| `LabExamination` | Laboratorium | Tulis kolom hasil + penanda saat disetujui; **nol kolom baru** | Tidak |
| `LabMicrobiologyIsolate`, `LabIsolateSusceptibility` | Laboratorium | Diganti utuh lewat `ReplaceIsolatesAsync` yang ada | Tidak — nol kolom |
| `LabPathologyReport`, `LabPathologyReportValue`, `LabPathologyReportCriticalCondition` | Laboratorium | Tulis isian, tingkat temuan, kondisi saat disetujui; **nol kolom baru** | Tidak |
| `LabCriticalEvent` | Laboratorium — `AGG-LAB-05` | +3 kolom; index unik diganti | Tidak |
| `LabCriticalNotificationAttempt` | Laboratorium | +1 nilai enum hasil (`Superseded`) | Tidak — nol kolom |
| `LabPatientResultVersion` | Laboratorium — `AGG-LAB-04` | +1 kolom penunjuk koreksi | Tidak |
| `LabResultCorrectionReason`, `LabFourEyesExceptionReason` | Laboratorium | Baca (daftar alasan dan pengecualian empat mata) | Tidak |
| `LabTransitionHistory` | Laboratorium | Tulis satu jenis tindakan baru (`CorrectResult`) | Tidak |
| `LabFieldChangeLog` | Laboratorium | **Tidak** ditulis — versi hasil sudah riwayatnya (38.9) | Tidak |
| `WfpClinicalPrivilege` (lewat `LabClinicalPrivilegeResolver`) | Human Resource — Credentialing | Baca `LAB-VAL-*`, `LAB-REL-*` | Tidak |
| `HrdNotification` | Human Resource | Tulis **lewat** `IHrdNotificationService` | **Tidak** — nol kotak pemberitahuan Lab |
| `InpEpisode`, `InpDoctorAssignment`, `RegPatientEncounter`, `MstDoctor` | Rawat Inap / Registrasi / Master | Baca penerima lewat `LabCriticalRecipientResolver` | Tidak |
| `MrcClinicalDocumentIntegrity` | Rekam Medis | **Tidak** didaftarkan ulang per versi (`INV-114`); aturan addendum milik `BC-MRC` | Tidak |
| Pasien, dokter, tarif, tagihan | Modul masing-masing | Nol perubahan (`INV-116`) | Tidak |

### 38.3 Class diagram

**Diagram 1 — pengajuan koreksi (`AGG-LAB-06`).**

```mermaid
classDiagram
    class LabResultCorrectionController {
        +GetFilterMetadata() 200
        +GetPaged(LabResultCorrectionPagedQuery) 200
        +GetById(id) 200
        +GetByOrder(labOrderId) 200
        +Submit(SubmitLabResultCorrectionRequest) 201
        +Approve(id, ApproveLabResultCorrectionRequest) 200
        +Reject(id, RejectLabResultCorrectionRequest) 200
        +Withdraw(id, WithdrawLabResultCorrectionRequest) 200
    }
    class LabResultCorrectionService {
        +SubmitAsync()
        +ApproveAsync()
        +RejectAsync()
        +WithdrawAsync()
        +ReadQueueAsync()
        +ReadByOrderAsync()
        +CountAwaitingForUserAsync()
    }
    class LabResultContentCodec {
        +CaptureCurrent(examination) LabResultContent
        +CaptureCurrent(report) LabResultContent
        +ApplyAsync(target, content)
        +AreEqual(a, b) bool
    }
    class LabResultCorrectionRequest {
        +Guid Id
        +Guid LabOrderId
        +Guid? LabExaminationId
        +Guid? LabPathologyReportId
        +LabDiscipline Discipline
        +LabBoundChangeStatus RequestStatus
        +int BaseVersionNumber
        +string ProposedContentSnapshot
        +Guid ReasonId
        +Guid ProposedByUserId
        +DateTime ProposedAt
        +Guid? DecidedByUserId
        +DateTime? DecidedAt
        +bool IsSelfApproval
        +int? ResultingVersionNumber
        +int Version
    }
    class LabResultCorrectionNotificationAttempt {
        +Guid LabResultCorrectionRequestId
        +LabCriticalRecipientRole RecipientRole
        +LabCriticalNotificationOutcome Outcome
        +int AttemptCount
        +string? DedupKey
    }
    class LabResultVersion {
        +Guid? LabExaminationId
        +Guid? LabPathologyReportId
        +int VersionNumber
        +LabResultVersionStatus Status
        +LabResultVersionOrigin Origin
        +string ContentSnapshot
        +bool IsCritical
        +DateTime EffectiveAt
    }
    LabResultCorrectionController --> LabResultCorrectionService
    LabResultCorrectionService --> LabResultContentCodec
    LabResultCorrectionService --> LabClinicalPrivilegeResolver
    LabResultCorrectionService --> LabFourEyesExceptionPolicy
    LabResultCorrectionService --> LabCriticalFlagEvaluator
    LabResultCorrectionService --> LabCriticalEventOpener
    LabResultCorrectionService --> LabCriticalRecipientResolver
    LabResultCorrectionService --> LabPatientResultDocumentService
    LabResultCorrectionRequest "1" --> "0..*" LabResultCorrectionNotificationAttempt
    LabResultCorrectionRequest "1" --> "0..1" LabResultVersion : melahirkan
```

**Diagram 2 — aktivasi, gerbang, dan titik sentuh `S5`/`S17-1`.**

```mermaid
classDiagram
    class LabResultCorrectionSettingController {
        +Get() 200
        +ChangeActivation(discipline, ChangeLabResultCorrectionActivationRequest) 200
        +GetActivationHistory(discipline) 200
    }
    class LabResultCorrectionSettingService {
        +IsActiveAsync(discipline)
        +ChangeAsync()
    }
    class LabResultCorrectionActivation {
        +LabDiscipline Discipline
        +bool Enabled
        +string Reason
        +bool ClinicalSignOffConfirmed
        +string? ClinicalSignOffReference
    }
    class LabCriticalEvent {
        +int ResultVersionNumber
        +DateTime? SupersededAt
        +Guid? SupersededByCorrectionRequestId
    }
    class LabCriticalEventActivity {
        +IsActive() Expression
    }
    class LabPatientDeliveryGate {
        +Evaluate(snapshot) verdict
    }
    class LabPatientResultVersion {
        +Guid? LabResultCorrectionRequestId
    }
    class LabCriticalNotificationDispatcher {
        +SendDueAsync()
        +EscalateDueAsync()
        +SendCorrectionDueAsync()
    }
    LabResultCorrectionSettingController --> LabResultCorrectionSettingService
    LabResultCorrectionSettingService --> LabResultCorrectionActivation
    LabCriticalEventActivity ..> LabCriticalEvent
    LabPatientDeliveryGate ..> LabResultCorrectionRequest : CorrectionPending
    LabCriticalNotificationDispatcher ..> LabResultCorrectionNotificationAttempt
```

### 38.4 Penjelasan setiap class

Lokasi akar: `Areas/HealthServices/LaboratoryManagement/` (disingkat `LM/`); configuration di
`Repositories/Configurations/HealthServices/LaboratoryManagement/`.

**Model dan configuration**

| Class | Status | Lokasi file | Isi |
|---|---|---|---|
| `LabResultCorrectionRequest` | **Baru** | `LM/Models/LabResultCorrectionRequest.cs` + `LabResultCorrectionRequestConfiguration.cs` | Akar `AGG-LAB-06` (38.6) |
| `LabResultCorrectionNotificationAttempt` | **Baru** | `LM/Models/LabResultCorrectionNotificationAttempt.cs` + configuration | Lonceng koreksi tidak kritis sekaligus kotak keluar pekerja (`LAB-DC-104`) |
| `LabResultVersion` | **Baru** | `LM/Models/LabResultVersion.cs` + configuration | Versi hasil beku (`LAB-DC-101`) |
| `LabResultCorrectionActivation` | **Baru** | `LM/Models/LabResultCorrectionActivation.cs` + configuration | Aktivasi per disiplin berhistori (`LAB-DC-103`) |
| `LabCriticalEvent` | Diperbarui | `LM/Models/LabCriticalEvent.cs` + `LabCriticalEventConfiguration.cs` | +`ResultVersionNumber`, `SupersededAt`, `SupersededByCorrectionRequestId`; index unik per sumber **diganti** per (sumber, versi) |
| `LabPatientResultVersion` | Diperbarui | `LM/Models/LabPatientResultVersion.cs` + configuration | +`LabResultCorrectionRequestId` |
| `ApplicationDbContext` | Diperbarui | `Repositories/ApplicationDbContext.cs` | 4 `DbSet` baru |

**Enum** (`LM/Enums/LaboratoryEnums.cs`, disimpan sebagai `integer`)

| Enum | Nilai | Bawaan |
|---|---|---|
| `LabResultVersionStatus` | `Current = 1`, `Superseded = 2` | `Current` |
| `LabResultVersionOrigin` | `FirstRelease = 1`, `Correction = 2` | — (wajib) |
| `LabBoundChangeStatus` (yang ada) | `Submitted`, `Approved`, `Rejected`, `Withdrawn` — **dipakai ulang** sebagai status pengajuan koreksi (pola `S5` 37.4) | `Submitted` |
| `LabCriticalRecipientRole` (yang ada) | Dipakai `OrderingDoctor`, `Dpjp` | — |
| `LabCriticalNotificationOutcome` (yang ada) | **+`Superseded = 5`** — percobaan kejadian yang digantikan koreksi dihentikan; juga dipakai lonceng koreksi (`Pending`, `Sent`, `NoAccount`, `Failed`, `GaveUp`) | `Pending` |
| `LabCriticalEventState` (respons saja) | **+`SupersededByCorrection`** (A13.7) | — |
| `LabResultCorrectionDecisionAction` (respons saja) | `Approve`, `Reject`, `Withdraw` — tombol yang boleh tampil bagi pengguna | — |

**Service**

| Class | Status | Lokasi | Fungsi | Dipanggil oleh | Transaksi |
|---|---|---|---|---|---|
| `LabResultCorrectionService` | **Baru** | `LM/Services/` | Ajukan, setujui, tolak, tarik (38.5); daftar menunggu; riwayat per order; hitung kartu Beranda per kode rilis pengguna | Controller, `LabDashboardService` | Ya — satu `SaveChangesAsync` per tindakan |
| `LabResultContentCodec` | **Baru** | `LM/Services/LabResultContentCodec.cs` | Memotret isi berlaku menjadi `LabResultContent` (JSON skema 1); membandingkan dua isi (`VAL-210`); menerapkan isi ke kolom hasil memakai jalur simpan yang ada (`LabExaminationService` angka/pilihan, `LabMicrobiologyResultService.ReplaceIsolatesAsync`, `LabPathologyReportService` isian dan kondisi) **tanpa** menyentuh fakta isi pertama, validasi, dan rilis (`INV-108`) | `LabResultCorrectionService` | Tidak — ikut transaksi pemanggil |
| `LabResultCorrectionSettingService` | **Baru** | `LM/Services/` | Baca keadaan tiga disiplin; ubah aktivasi (`VAL-219`); riwayat | Controller, `LabResultCorrectionService` | Ya |
| `LabFourEyesExceptionPolicy` | **Baru** (diangkat) | `LM/Services/LabFourEyesExceptionPolicy.cs` | Isi `ResolveFourEyesExceptionAsync` yang hari ini `private` di `LabResultValidationService:585` dipindah ke sini **tanpa** perubahan perilaku; validasi dan rilis memanggilnya, koreksi juga (`CAP-P43-04`) | `LabResultValidationService`, `LabResultCorrectionService` | Baca |
| `LabCriticalEventActivity` | **Baru** | `LM/Services/LabCriticalEventActivity.cs` (statis) | **Satu** pengertian kejadian *aktif*: `ReadBackReport == null && SupersededAt == null` (`INV-110`) | Seluruh pembaca kejadian (di bawah) | — |
| `LabClinicalPrivilegeResolver` | Sudah ada | `LM/Services/` | Kode `LAB-VAL-*`/`LAB-REL-*` berlaku saat itu; gagal baca → `LabPrivilegeReadException` → `503` | `LabResultCorrectionService` | Baca |
| `LabCriticalFlagEvaluator` | Diubah | `LM/Services/` | +`EvaluateForCorrection(content, at)`: menilai isi **usulan** dengan aturan disetujui yang berlaku pada `at` = saat persetujuan (`LAB-DEC-342`); penjaga *tidak menilai bila sudah dirilis* (`INV-101`) **tetap** bagi jalur simpan biasa | `LabResultCorrectionService` | Tidak |
| `LabCriticalEventOpener` | Diubah | `LM/Services/` | Kunci idempoten menjadi (sumber, `ResultVersionNumber`); +`OpenForCorrectionAsync(source, versionNumber, openedAt)` dengan setelan batas waktu berlaku pada `openedAt` | Titik rilis (versi 1), `LabResultCorrectionService` | Tidak — ikut transaksi |
| `LabCriticalEventReader` | Diubah | `LM/Services/` | `ReadByExaminationsAsync` memilih kejadian **versi berlaku**, bukan yang tertua; `ReadUnresolvedForCompletionAsync` memakai `LabCriticalEventActivity`; `ReadByOrderAsync` membawa keadaan `SupersededByCorrection` | Layar, penjaga order | Baca |
| `LabCriticalEventService` | Diubah | `LM/Services/` | Daftar pantau `Unresolved` mengecualikan yang digantikan; laporan baca ulang atas kejadian digantikan → `409` `VAL-218` | Controller yang ada | Ya (yang ada) |
| `LabCriticalNotificationDispatcher` | Diubah | `LM/Services/` | Eskalasi dan kirim memakai `LabCriticalEventActivity`; **+langkah ke-4** `SendCorrectionDueAsync` (38.5) | `LabCriticalEventWorker` | Ya (pola yang ada) |
| `LabOrderService` | Diubah | `LM/Services/` | `ReadCompletionBlockersAsync` + jenis `CorrectionPending` (`VAL-220`) | Controller yang ada | Ya (yang ada) |
| `LabPatientDeliveryGate` | Diubah | `LM/Services/` | +kode `CorrectionPending` sesudah `OrderNotCompleted`; versi berlaku lebih tua dari persetujuan koreksi terakhir → `DocumentNotReady` (`INV-109`, `INV-112`) | Layanan dokumen pasien | — |
| `LabPatientResultDocumentService` | Diubah | `LM/Services/` | `EnsureIssuedAsync` menerbitkan versi n+1 bila koreksi disetujui sesudah versi berlaku terbit: versi lama `Superseded` + `TokenRevokedAt` dalam satu simpan, `LabResultCorrectionRequestId` terisi (`INV-112`); `const int versionNumber = 1` (`:222`) diganti nomor berikutnya | Ringkasan dokumen, `LabResultCorrectionService` sesudah simpan | Ya (yang ada) |
| `LabPatientResultContentReader` | Diubah | `LM/Services/` | Per hasil: `revisedAt` = `EffectiveAt` versi berlaku bila nomornya ≥ 2; dokumen: nomor dokumen yang digantikan bila ada (`INV-113`) | Pembangkit PDF | Baca |
| `LabMedicalRecordDocumentSource` | Diubah | `LM/Services/` | `IsCorrected` = versi berlaku ≥ 2 (empat tempat `:127`, `:193`, `:306`, `:385`); isi tetap dibaca langsung dari kolom hasil (= versi berlaku); bagian *riwayat versi* — **tertahan `RM-DEC`** (`LAB-COORD-027`) | Rekam Medis | Baca |
| `LabDashboardService` | Diubah | `LM/Services/` | `today` + `awaitingCorrection` (38.5) | Controller yang ada | Baca |
| `LabExaminationService`, `LabMicrobiologyResultService`, `LabPathologyReportService` | Diubah (ruas respons) | `LM/Services/` | Respons hasil + objek `correction` (`api-contract.md` 50.6) | Controller yang ada | Baca |
| `LabResultValidationService`, `LabPathologyReportSignOffService` | Diubah (kecil) | `LM/Services/` | Memanggil `LabFourEyesExceptionPolicy`; opener versi 1 (`ResultVersionNumber = 1`) | Controller yang ada | Ya (yang ada) |

**Controller** (seluruhnya `[ApiController]`, `[Authorize]`, `[AccessPermission]` per action; `filters/metadata`
dideklarasikan **tepat sesudah konstruktor**; tanpa `<summary>` XML pada action)

| Controller | Status | Lokasi | Route | Service |
|---|---|---|---|---|
| `LabResultCorrectionController` | **Baru** | `LM/Controllers/LabResultCorrectionController.cs` | `api/v1/health-services/laboratory-management/lab-result-corrections` | `LabResultCorrectionService` |
| `LabResultCorrectionSettingController` | **Baru** | `LM/Controllers/LabResultCorrectionSettingController.cs` | `…/lab-result-correction-settings` | `LabResultCorrectionSettingService` |
| `LabOrderController` | Diubah (ruas respons) | yang ada | `…/lab-orders/dashboard/today`, `{id}/complete` | — |
| `LabExaminationController`, `LabPathologyReportController`, `LabPatientResultController`, `LabCriticalEventController` | Diubah (ruas respons dan kode baru) | yang ada | — | — |

**DTO** (`LM/DTOs/LabResultCorrectionDtos.cs`, `LabResultCorrectionSettingDtos.cs`; ruas lengkap di `api-contract.md` 50)

| DTO | Jenis |
|---|---|
| `LabResultCorrectionPagedQuery` | PagedQuery — `discipline`, `status` (bawaan `Submitted`), `search`, `proposedFrom`, `proposedTo` |
| `LabResultCorrectionListItemResponse`, `LabResultCorrectionDetailResponse`, `LabResultCorrectionFilterMetadataResponse` | Response |
| `LabOrderResultCorrectionsResponse` | Response — per hasil: versi berlaku, versi-versi, pengajuan |
| `LabResultContent` | Bagian request/response — `clinicalPathology` / `microbiology` / `pathology`, tepat satu terisi |
| `SubmitLabResultCorrectionRequest` | Create |
| `ApproveLabResultCorrectionRequest`, `RejectLabResultCorrectionRequest`, `WithdrawLabResultCorrectionRequest` | Status |
| `LabResultCorrectionSettingResponse`, `LabResultCorrectionActivationHistoryItem` | Response |
| `ChangeLabResultCorrectionActivationRequest` | Update |
| `LabResultCorrectionSummary` | Bagian respons hasil (`correction`) |
| `LabDashboardTodayResponse` (yang ada) | Diperbarui — +`awaitingCorrection` |
| `LabOrderCompletionBlockedItem` (yang ada) | Diperbarui — +konstanta `KindCorrectionPending` |

**Seeder:** `Seeders/LabResultCorrectionPermissionSeeder.cs` — pola `LabCriticalEventPermissionSeeder` (38.8).

### 38.5 Urutan pemeriksaan per tindakan

**Ajukan** — `POST …/lab-result-corrections`:
1. Tepat satu sasaran (`labExaminationId` **atau** `labPathologyReportId`), dan bentuk isi cocok dengan disiplinnya
   (`VAL-209` `422`).
2. Sasaran ada (`404`); disiplin diturunkan dari sasaran, bukan dari body.
3. Disiplin aktif (`LabResultCorrectionSettingService.IsActiveAsync`) — tidak → `409` `VAL-205` berisi arahan prosedur
   manual; **nol** baris tersimpan (`INV-105`, `AC-427`).
4. Hasil sudah dirilis (`ReleasedAt` terisi) — tidak → `409` `VAL-206` arahan *Kembalikan ke analis* (`INV-102`).
5. Pengaju memegang `LAB-VAL-{disiplin}` berlaku hari ini (`LabClinicalPrivilegeResolver`) — tidak → `403` `VAL-211`;
   gagal baca → `503`.
6. Alasan: `reasonId` aktif; `RequiresNote` → `reasonNote` wajib (`VAL-208` `422`).
7. `expectedResultVersion` = token `Version` pemeriksaan/laporan saat ini — beda → `409` `VAL-217`.
8. Isi usulan sah menurut aturan simpan hasil disiplinnya — PK: `VAL` batas angka dan pilihan milik batas nilai yang
   sama; MB: `VAL-83`..`VAL-91`, `VAL-120`; PA: `VAL-92`..`VAL-102`, `VAL-201` (`VAL-209` `422`).
9. Isi usulan berbeda dari isi berlaku (`LabResultContentCodec.AreEqual`) — sama → `422` `VAL-210`
   (`ARCH-GAP-LAB-43`).
10. Tidak ada pengajuan *Submitted* lain atas hasil itu → `409` `VAL-207`; index unik tersaring menangkap balapan
    (`23505` → `409` `VAL-207`).
11. Tulis pengajuan: `BaseVersionNumber` = nomor versi berlaku (1 bila belum ada baris versi), `ProposedContentSnapshot`
    = JSON skema 1, potret pengaju (id, jabatan, kewenangan), alasan beserta salinannya.

**Setujui** — `POST …/{id}/approve`:
1. Pengajuan ada (`404`), masih *Submitted* (`409` `VAL-214`), token `version` cocok (`409` `VAL-217`).
2. Penyetuju memegang `LAB-REL-{disiplin}` berlaku hari ini → bila tidak `403` `VAL-212`; gagal baca `503`.
3. Penyetuju = pengaju: PA → `409` `VAL-213` selalu; PK/MB → `selfApprovalExceptionReasonId` aktif wajib, catatan
   wajib bila alasannya menuntut (`LabFourEyesExceptionPolicy`) → `422` `VAL-213`. Disiplin harus tetap aktif saat
   disetujui (`VAL-205`) — penonaktifan sesudah pengajuan menahan persetujuan, tetapi tidak menghapus pengajuan.
4. Isi usulan disahkan ulang terhadap data induk **saat ini** (pilihan atau kuman bisa saja sudah dinonaktifkan) —
   gagal → `422` `VAL-209` *"Isi usulan tidak lagi sah: {rincian}. Tolak pengajuan ini lalu ajukan ulang."*
5. Muat sasaran dengan token; `BaseVersionNumber` = versi berlaku (selalu benar selama `INV-103`; dijaga juga).
6. Belum ada baris versi → tulis **versi 1** dari kolom hasil saat ini: `Origin = FirstRelease`, `EffectiveAt =
   ReleasedAt`, `ApprovedByUserId = ReleasedByUserId`, penanda kritis dari kolom pemeriksaan/laporan (`ARCH-GAP-LAB-37`).
7. Versi berlaku → `Superseded`, `SupersededAt = now`.
8. `LabResultContentCodec.ApplyAsync` mengganti kolom hasil. **Tidak** diubah: `ResultEnteredAt`/`ByUserId`,
   `FinalizedAt`, `ValidatedAt`/`By*`, `ReleasedAt`/`By*`, pengecualian rilis, `ResultValueBoundId` (`INV-108`,
   `ARCH-GAP-LAB-39`), `ExaminationStatus`, status pesanan, fakta tagih (`INV-116`).
9. `LabCriticalFlagEvaluator.EvaluateForCorrection(content, now)` → `IsCritical`, `CriticalSource`, `CriticalEvaluatedAt
   = now` pada kolom pemeriksaan **dan** pada versi baru. PA: kritis = tingkat temuan *Kritis* pada isi usulan.
10. Tulis versi baru: `VersionNumber = Base + 1`, `Origin = Correction`, `EffectiveAt = now`, `ApprovedByUserId`,
    `LabResultCorrectionRequestId`.
11. Kejadian kritis sumber ini yang **aktif** (versi mana pun) → `SupersededAt = now`, `SupersededByCorrectionRequestId`;
    percobaannya yang `Pending`/`Failed` → `Superseded`, `NextAttemptAt = null`. Kejadian tuntas tidak disentuh.
12. Versi baru kritis → `LabCriticalEventOpener.OpenForCorrectionAsync(sumber, versi baru, now)`: jam batas waktu
    mulai `now`, setelan berlaku pada `now`, penerima utama `LAB-DEC-338` (`INV-110`, `AC-418`).
    Versi baru **tidak** kritis → satu `LabResultCorrectionNotificationAttempt` per penerima unik dari
    `LabCriticalRecipientResolver` (dokter pemesan, DPJP); tanpa akun → `NoAccount` bernama tersalin (`AC-419`).
13. PA: token `Version` pemeriksaan PA order itu ikut dinaikkan dalam simpan yang sama; fakta rilis keduanya tidak
    berubah (`INV-115`).
14. `LabTransitionHistory`: satu baris per pemeriksaan sasaran (PA: per pemeriksaan PA order, pola rilis laporan
    `S4e`), `Action = "CorrectResult"`, `FromStatus = "Released v{n}"`, `ToStatus = "Released v{n+1}"`, `ReasonCode` =
    kode alasan koreksi, `CorrelationId` = id pengajuan.
15. Pengajuan → `Approved`, pemutus (id, jabatan, kewenangan), `DecidedAt`, `IsSelfApproval` + alasan pengecualian,
    `ResultingVersionNumber`.
16. `SaveChangesAsync` sekali. `23505` pada index versi berlaku atau kejadian → `409` `VAL-217`.
17. **Sesudah tersimpan:** log audit; bila pesanan *Completed* dan dokumen pasien sudah ada →
    `LabPatientResultDocumentService.EnsureIssuedAsync` (galat ditelan dan dicatat; gerbang tetap `DocumentNotReady`
    sampai terbit — tidak pernah menyerahkan versi lama).

**Tolak** — `POST …/{id}/reject`: langkah 1–2 Setujui; `decisionNote` wajib (`VAL-215` `422`); pengaju tidak dapat
menolak usulannya sendiri dan diarahkan ke *Tarik* (`409` `VAL-216`, 38.10 butir 8). → `Rejected`. Nol perubahan pada
hasil.

**Tarik** — `POST …/{id}/withdraw`: *Submitted* (`VAL-214`), token (`VAL-217`), pelaku = pengaju (`403` `VAL-216`),
memegang `LabResultCorrection : Submit`. Catatan opsional. → `Withdrawn`. Nol perubahan pada hasil.

**Penyelesaian order** — `ReadCompletionBlockersAsync` menambah satu butir per pengajuan *Submitted* atas hasil pesanan
itu: `kind = CorrectionPending`, nama pemeriksaan (PA: *Laporan Patologi Anatomi*) → `409` (`VAL-220`, `AC-420`).

**Gerbang penyerahan** (`LabPatientDeliveryGate`, urutan baru): `DisciplineNotSupported` → `OrderNotCompleted` →
**`CorrectionPending`** (ada pengajuan *Submitted* atas hasil **mana pun** di pesanan; pesan menyebut nama pemeriksaan
yang dikoreksi, `AC-430`) → `DocumentNotReady` (belum ada versi, **atau** `IssuedAt` versi berlaku < `DecidedAt`
koreksi disetujui terakhir pada pesanan itu) → `DeliveryNotActivated` → `Sensitive*`. Satu rumus untuk ringkasan, daftar
pantau, cetak, unduh, salinan bersandi, dan catat kirim (`CAP-P43-17`).

**Kartu Beranda** — `GET lab-orders/dashboard/today` + `awaitingCorrection`:
`LabClinicalPrivilegeResolver` membaca kode `LAB-REL-*` pengguna yang berlaku hari ini → nol kode → `status =
"NoReleaseAuthority"`, `count = null` (kartu disembunyikan); gagal baca → `status = "Unavailable"`, `count = null`
(*tidak dapat dimuat*); selain itu `status = "Available"`, `count` = pengajuan *Submitted* pada disiplin-disiplin itu
(`AC-429`). `awaitingValidationCount` tidak berubah.

**Pekerja — langkah ke-4 `SendCorrectionDueAsync`** (putaran 1 menit yang sama dengan `S5`): ambil ≤ 50
`LabResultCorrectionNotificationAttempt` *Pending*/*Failed* dengan `NextAttemptAt <= now`, kunci `FOR UPDATE SKIP LOCKED`;
satu `HrdNotificationRequest` per percobaan, `DedupKey = LAB-CORR:{id percobaan}`; jeda kirim ulang 1, 2, 4, 8 menit;
sesudah percobaan ke-5 → `GaveUp` (38.10 butir 9). Isi tanpa nilai (`INV-97`).

### 38.6 Status model dan dampak migration

**Tabel baru** (rincian seluruh kolom: `erd/data-dictionary.md` bagian 27; semuanya mewarisi `IdentityModel`, index unik
tersaring `"IsDelete" = false`, `DeleteBehavior.Restrict` pada setiap FK):

| Tabel | Kolom pokok | Index / constraint |
|---|---|---|
| `LabResultCorrectionRequest` | `LabOrderId` FK, `LabExaminationId` FK?, `LabPathologyReportId` FK?, `Discipline`, `RequestStatus`, `BaseVersionNumber`, `ProposedContentSnapshot` text **sensitif**, `ContentSchemaVersion`, alasan (`ReasonId` FK, salinan kode/nama, `ReasonNote` **sensitif**), pengaju (id, jabatan, salinan nama jabatan, kewenangan, `ProposedAt`), pemutus (sama + `DecidedAt`), `DecisionNote` **sensitif**, `IsSelfApproval`, `SelfApprovalExceptionReasonId` FK?, salinannya, `SelfApprovalExceptionNote`, `ResultingVersionNumber`?, `Version` | Unik tersaring `LabExaminationId` `WHERE RequestStatus = 1` dan `LabPathologyReportId` `WHERE RequestStatus = 1` (`INV-103`); CHECK tepat satu sasaran; CHECK `IsSelfApproval` → alasan pengecualian terisi; index `(Discipline, RequestStatus, ProposedAt)`; index `LabOrderId`; index `(RequestStatus, DecidedAt)` untuk kueri laporan kelak (`LAB-DEC-348`) |
| `LabResultVersion` | `LabOrderId` FK, `LabExaminationId` FK?, `LabPathologyReportId` FK?, `Discipline`, `VersionNumber`, `Status`, `Origin`, `ContentSnapshot` text **sensitif**, `ContentSchemaVersion`, `IsCritical`, `CriticalSource`, `CriticalEvaluatedAt`?, `EffectiveAt`, `ApprovedByUserId`, `LabResultCorrectionRequestId` FK?, `SupersededAt`? | Unik `(LabExaminationId, VersionNumber)` dan `(LabPathologyReportId, VersionNumber)` tersaring `IS NOT NULL`; unik tersaring *satu versi berlaku* per sasaran `WHERE Status = 1` (`INV-107`); CHECK tepat satu sasaran; CHECK `Origin = Correction` ↔ pengajuan terisi; index `LabOrderId` |
| `LabResultCorrectionActivation` | `Discipline`, `Enabled`, `Reason`, `ClinicalSignOffConfirmed`, `ClinicalSignOffReference`?, `ChangedByUserId`, `ChangedAt` | Index `(Discipline, ChangedAt)`; CHECK disiplin PK/MB + `Enabled` → `ClinicalSignOffConfirmed = true` |
| `LabResultCorrectionNotificationAttempt` | `LabResultCorrectionRequestId` FK, `RecipientRole`, `RecipientUserId`?, `RecipientDoctorId`?, `RecipientNameSnapshot`, `Outcome`, `AttemptCount`, `LastAttemptAt`?, `NextAttemptAt`?, `FailureCode`?, `HrdNotificationId`?, `DedupKey`? | Unik tersaring `DedupKey` `IS NOT NULL`; unik tersaring `(LabResultCorrectionRequestId, RecipientUserId)` `IS NOT NULL` (satu lonceng per penerima); index `(Outcome, NextAttemptAt)` |

**Kolom tabel yang ada:**

| Tabel | Kolom | Tipe | Null | Bawaan | Arti |
|---|---|---|:---:|---|---|
| `LabCriticalEvent` | `ResultVersionNumber` | `integer` | Tidak | `1` | Versi hasil sumber kejadian (`INV-110`) |
| | `SupersededAt` | `timestamptz` | Ya | `null` | Saat ditutup *digantikan koreksi* |
| | `SupersededByCorrectionRequestId` | `uuid` FK → `LabResultCorrectionRequest` | Ya | `null` | Pengajuan yang menutupnya; CHECK keduanya terisi bersama |
| `LabPatientResultVersion` | `LabResultCorrectionRequestId` | `uuid` FK → `LabResultCorrectionRequest` | Ya | `null` | Koreksi yang memicu versi dokumen ini; `null` = versi pertama |

**Index yang diganti:** `LabCriticalEvent` unik tersaring `LabExaminationId` → unik tersaring `(LabExaminationId,
ResultVersionNumber)`; demikian pula `LabPathologyReportId`. CHECK `CK_LabCriticalEvent_OneSource` tetap.

**Pengisian data lama dalam migration** (perlu izin bersama pembuatan migration):

| Data | Pengisian | Dasar |
|---|---|---|
| `LabCriticalEvent` lama (devYoga 7, seluruhnya tuntas) | `ResultVersionNumber = 1` lewat nilai bawaan | Kejadian lama lahir dari rilis pertama |
| Hasil terrilis lama | **Tanpa** baris versi — versi 1 disalin saat koreksi pertama disetujui | `ARCH-GAP-LAB-37` |
| `LabResultCorrectionActivation` | **Tanpa** baris — ketiadaan baris = nonaktif | `LAB-DEC-350` |
| `LabPatientResultVersion` lama (devYoga 2) | `LabResultCorrectionRequestId = null` | Versi pertama |

### 38.7 Rencana migration dan urutan rilis

Satu migration, **`AddLabResultCorrection`**: 4 tabel, 4 kolom pada dua tabel lama, 2 index unik diganti. Aditif —
dapat diterapkan tanpa mematikan layanan: index pengganti lebih longgar dari yang lama (unik per sumber ⊂ unik per
(sumber, versi)), sehingga kode lama tetap benar terhadap skema baru. Penggantian index dilakukan `DROP` lalu `CREATE` di
satu transaksi migration; jendela tanpa index unik tidak terlihat dari luar transaksi. **Mundur:** `Down` menghapus
tabel dan kolom baru dan memasang ulang index lama — **gagal** bila sudah ada dua kejadian untuk satu sumber (artinya
koreksi kritis sudah pernah disetujui); sesudah go-live mundur = rilis kode perbaikan, bukan `Down`. **Pembuatan dan
penerapannya menunggu konfirmasi pemilik modul tersendiri** (aturan repository).

Urutan: migration → model/enum/izin/seeder → aktivasi + `LabFourEyesExceptionPolicy` diangkat → ajukan/tarik + daftar →
setujui/tolak (versi, penanda, kejadian, lonceng) + pengertian *aktif* di seluruh pembaca kejadian → gerbang, penjaga
order, dokumen pasien versi n+1, isi PDF → pembaca rekam medis (`IsCorrected`) → kartu Beranda → frontend → langkah
rilis (`RM-DEC`, `LAB-SIGN-002`, `LAB-OPEN-061`, Role Access, aktivasi).

### 38.8 Rencana data master awal

| Data | Isi awal | Pengisi |
|---|---|---|
| Aktivasi koreksi | **Ketiga disiplin nonaktif** (nol baris) | Kepala Instalasi lewat layar setelan; PK/MB sesudah `LAB-SIGN-002` |
| Daftar alasan koreksi (`LabResultCorrectionReason`) | Yang ada: `SAMPEL-TERTUKAR`, `SALAH-KETIK` (devYoga). **`SAMPEL-TERTUKAR` disarankan dinonaktifkan atau diberi `RequiresNote`** sebab sampel tertukar antarpasien adalah wilayah `S6-2` (`DEC-LAB-034`), bukan ganti nilai — keputusan isi daftar milik `LAB-OPEN-061` | `LAB-OPEN-061` — pemilik modul + dokter penanggung jawab |
| Alasan pengecualian empat mata | Yang ada: `SHIFT-TUNGGAL` | Tidak berubah |
| Izin baru | Seeder `LabResultCorrectionPermissionSeeder` menyalin sekali per aksi: `LabResultCorrection : Read` ← pemegang `LabExaminationResult : Validate` **atau** `Release`; `Submit` ← pemegang `LabExaminationResult : Validate`; `Approve` ← pemegang `LabExaminationResult : Release`; `LabResultCorrectionSetting : Read/Update` ← pemegang `LabPatientDeliverySetting : Read/Update` (38.10 butir 3) | Otomatis saat start |
| devYoga uji | Penunjukan kedua `LAB-REL-PK` (hari ini satu pemegang PK dan satu MB, `CAP-P43-05`), aktivasi PA uji, satu alasan uji — **lewat aplikasi atas izin tulis tersendiri** | Sesi UAT |

### 38.9 Yang sengaja tidak dibuat

| Tidak dibuat | Sebab |
|---|---|
| Status hasil baru (*Dikoreksi*, *Menunggu koreksi*) pada pemeriksaan/laporan/order | `LAB-DEC-080`; A13.15 — hasil tetap *Dirilis*, yang berganti versi berlakunya |
| Kolom `CurrentVersionNumber`/`IsCorrected`/`LastCorrectedAt` pada `LabExamination` atau `LabPathologyReport` | `LAB-DC-102` diturunkan, **tidak disimpan** (A13.4); dibaca dari `LabResultVersion` (index unik versi berlaku) |
| Isi hasil dipindah seluruhnya ke tabel versi | Memaksa mengubah lebih dari sepuluh pembaca (`CAP-P43-21`, `22`, `25`); kolom hasil tetap mencerminkan versi berlaku (`ARCH-GAP-LAB-37`) |
| Baris versi 1 untuk semua hasil terrilis lama (pengisian data) | Hasil yang tidak pernah dikoreksi tidak membutuhkannya; disalin saat koreksi pertama |
| Tabel anak versi per isolat/per isian PA | Versi beku dibaca sebagai satu kesatuan dan tidak pernah dikueri per baris; JSON skema bernomor cukup dan tetap lengkap bagi laporan kelak (`LAB-DEC-348`) |
| Perluasan `LabPatientDeliveryActivation` (kolom jenis setelan) | Kolom `SensitiveListConfirmed` khas penyerahan; dua setelan yang dipegang orang yang sama tetap dua keputusan berbeda (`ARCH-GAP-LAB-38`) |
| Penulisan `LabFieldChangeLog` per ruas saat koreksi | Versi hasil sudah riwayat lengkap; jejak per ruas akan menggandakan isi klinis (`CAP-P43-09`) |
| Kedaluwarsa atau eskalasi pengajuan | `INV-111` |
| Endpoint ubah isi pengajuan | Pengaju menarik lalu mengajukan ulang; isi yang dinilai penyetuju tidak boleh berubah di bawah tangannya |
| Addendum rekam medis bagi koreksi Lab | `LAB-DEC-349` |
| Pendaftaran keutuhan rekam medis per versi | `INV-114` — tetap satu per hasil |
| Dokumen pasien sebagian (hanya pemeriksaan yang tidak dikoreksi) | `LAB-DEC-353` |
| Pengiriman lonceng di dalam transaksi persetujuan | `INV-106` |
| Daftar pantau koreksi bagi dokter / catatan telepon wajib | `LAB-DEC-343` |
| Laporan jumlah dan alasan koreksi | `LAB-DEC-348` — data disimpan, layar laporan tidak |
| Perubahan tagihan | `INV-116` |

### 38.10 Keputusan yang diminta pada persetujuan kontrak

> ✅ **Keenam belas butir disetujui** Yoga Aji Pratama, 2026-12-16 (*"saya setujui lanjutkan"*).

| No | Usulan rancangan | Kenapa |
|---:|---|---|
| 1 | **`ARCH-GAP-LAB-37` — kolom hasil tetap mencerminkan versi berlaku; `LabResultVersion` menyimpan salinan beku setiap versi; versi 1 disalin saat koreksi pertama disetujui** | Nol perubahan bagi lebih dari sepuluh pembaca; nol migrasi data hasil lama |
| 2 | **`ARCH-GAP-LAB-38` — tabel aktivasi tersendiri `LabResultCorrectionActivation`** berpola `LabPatientDeliveryActivation`; PK/MB hanya dapat diaktifkan dengan centang *teken klinis `LAB-SIGN-002` sudah ada* + rujukan dokumennya | Pemegang sama (Kepala Instalasi, `LAB-DEC-295`), keputusan berbeda; centang membuat `LAB-DEC-350` dapat diaudit |
| 3 | **Izin:** resource baru `LabResultCorrection` (`Read`, `Submit`, `Approve`) dan `LabResultCorrectionSetting` (`Read`, `Update`); seeder seperti 38.8 | Lapis jabatan terpisah dari validasi/rilis harian (A13.8); lapis orang tetap kode klinis |
| 4 | **`ARCH-GAP-LAB-39` — batas nilai acuan (normal) versi koreksi = batas hasil asli** (`ResultValueBoundId` tidak berubah; rujukan dibaca seperti hasil asli) | Pasien, umur, dan sampelnya sama; hanya angka yang salah |
| 5 | **`ARCH-GAP-LAB-42` — tanpa kunci tambahan** antara pengajuan dan penyelesaian order (38.1) | Hasil balapan adalah keadaan sah (`LAB-DEC-344`) |
| 6 | **`ARCH-GAP-LAB-43` — isi usulan yang sama persis dengan isi berlaku ditolak `422` `VAL-210`** | Mencegah versi kosong makna yang tetap memicu lonceng dan versi dokumen |
| 7 | **Bentuk isi usulan = isi lengkap disiplinnya** — PK satu nilai (angka **atau** pilihan) + kualifier; MB temuan + seluruh isolat dan kepekaannya (pengganti utuh); PA seluruh isian + tingkat temuan + kondisi kritis | `LAB-DEC-340` *isi lengkap*; sama dengan formulir simpan hasil sehingga validasinya dipakai ulang |
| 8 | **Penolakan oleh pengaju sendiri tidak diterima** — pengaju memakai *Tarik* (`VAL-216`) | Menjaga arti *Ditolak* = keputusan orang kedua, penting bagi laporan mutu kelak |
| 9 | **Lonceng koreksi tidak kritis:** judul *Hasil laboratorium dikoreksi*; isi *"Hasil laboratorium untuk pasien Anda (No. order {nomor}) telah dikoreksi. Silakan buka hasil terbaru."*; prioritas `Normal`; kategori `LAB_CORRECTION`; tautan sama dengan `S5` 37.10 butir 11; kirim ulang paling banyak 5 kali lalu `GaveUp` | `INV-97`; pola `S5` yang sudah disetujui |
| 10 | **Daftar *Koreksi Menunggu* dibaca semua pemegang `LabResultCorrection : Read`**, tidak disaring kode rilis; hanya **kartu Beranda** yang disaring (`LAB-DEC-352`) dan tombol Setujui/Tolak hanya aktif bagi pemegang kode rilis disiplin itu | `LAB-DEC-345` *daftar terlihat*; penyaringan per orang hanya diputus untuk kartu |
| 11 | **Isi usulan disahkan ulang saat persetujuan** (data induk bisa berubah selama menunggu); gagal → penyetuju menolak lalu pengaju mengajukan ulang | Versi berlaku tidak boleh menunjuk pilihan/kuman yang tidak lagi sah |
| 12 | **Penonaktifan disiplin tidak membatalkan pengajuan terbuka**, tetapi menahan persetujuannya (`VAL-205`); pengajuan tetap dapat ditolak atau ditarik | `INV-111`; penonaktifan bukan keputusan atas isi |
| 13 | **Gerbang `CorrectionPending` ditempatkan sesudah `OrderNotCompleted`** dan menyebut nama pemeriksaan; versi dokumen yang lebih tua dari koreksi terakhir → `DocumentNotReady` | `LAB-DEC-353`; tidak pernah menyerahkan versi lama |
| 14 | **Isi versi disimpan sebagai JSON skema bernomor** (`ContentSchemaVersion = 1`) pada pengajuan dan versi | 38.9; skema dikunci di `api-contract.md` 50.3 |
| 15 | **Kejadian kritis dikunci per (sumber, `ResultVersionNumber`)** — nomor, bukan FK ke `LabResultVersion` | Versi 1 tidak punya baris sampai koreksi pertama (butir 1) |
| 16 | **Riwayat versi di rekam medis ditunda sampai `RM-DEC`**; Lab menyiapkan `IsCorrected` dan isi versi berlaku lebih dulu | `LAB-COORD-027`; Lab tidak menetapkan tampilan milik `BC-MRC` |

### 38.11 Keamanan, privasi, dan pencatatan

Kolom sensitif (`ProposedContentSnapshot`, `ContentSnapshot`, `ReasonNote`, `DecisionNote`, `SelfApprovalExceptionNote`)
**tidak** masuk log audit maupun respons daftar *Koreksi Menunggu* — hanya rincian pengajuan dan riwayat per order, bagi
pemegang izin bacanya. Log audit (`LoggerService`, isi di teks pesan — `loggerservice-abaikan-payload`) menulis jenis
tindakan, id pengajuan, id pemeriksaan/laporan, id pesanan, disiplin, nomor versi lama dan baru, kode alasan, penanda
rangkap — **tanpa** nilai, nama pasien, maupun nama pemeriksaan (pola `INV-97`). Respons `403`/`409` tidak membocorkan
isi hasil. Lonceng tanpa nilai. Retensi: pengajuan dan versi tidak pernah dihapus (A13.6).

### 38.12 Strategi uji

Harness InMemory/SQLite (pola `BE-LAB-73`/`78`; **wajib** `TegakkanKunciUnikAsync` untuk `INV-103`, `INV-107`, dan
index kejadian per versi — `harness-cabut-indeks-unik-tersaring`; awas `harness-sqlite-desimal-teks` untuk nilai PK):
`AC-417`..`AC-430` per disiplin. Kontrol negatif minimal empat: mutasi gerbang yang mengabaikan pengajuan terbuka,
mutasi persetujuan yang menimpa `ReleasedAt`, mutasi pembaca kejadian yang lupa `SupersededAt`, mutasi rangkap PA yang
diterima. Pekerja dengan jam tiruan dan `IHrdNotificationService` tiruan yang gagal dua kali. HTTP devYoga sesudah
migration diterapkan **atas izin tersendiri**, dengan dua akun pemegang kode rilis berbeda (penunjukan kedua — 38.8).
Frontend: `03-frontend-architecture.md` amandemen 2026-12-16.

### 38.13 Traceability bagian 38

| Butir | Keputusan | Invariant | AC |
|---|---|---|---|
| Ajukan dan alasan | `LAB-DEC-340`, `178`, `179`, `082` | `INV-102`, `INV-103`, `INV-104` | `AC-425` |
| Aktivasi per disiplin | `LAB-DEC-350` | `INV-105` | `AC-427` |
| Penahanan dokumen dan tanda | `LAB-DEC-341`, `353` | `INV-109` | `AC-417`, `AC-430` |
| Penilaian ulang kritis | `LAB-DEC-342` | `INV-110` | `AC-418` |
| Lonceng koreksi | `LAB-DEC-343` | `INV-97`, `INV-106` | `AC-419` |
| Penjaga penyelesaian | `LAB-DEC-344` | `INV-109` | `AC-420` |
| Daftar menunggu dan kartu | `LAB-DEC-345`, `352` | `INV-111` | `AC-421`, `AC-429` |
| Persetujuan dan rangkap | `LAB-DEC-346` | `INV-104`, `INV-106` | `AC-422` |
| Versi hasil | `LAB-DEC-349` | `INV-107`, `INV-108`, `INV-115` | `AC-425` |
| Dokumen pasien | `LAB-DEC-347`, `351` | `INV-112`, `INV-113` | `AC-423`, `AC-428` |
| Data laporan kelak | `LAB-DEC-348` | — | `AC-424` |
| Rekam medis | `LAB-DEC-349` | `INV-114` | `AC-426` |
| Tagihan | — | `INV-116` | — |

## Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 32 | 2026-12-16 | **Bagian 38 — rancangan `S6-1` koreksi ganti nilai sesudah rilis**, dari decisions rev 159 (`LAB-DEC-340`..`353`, BR-162 + amandemen putaran 44, `AC-417`..`430`), capability map rev 14, dan `LAB-DA-001` rev 16 A13. Satu migration aditif (`AddLabResultCorrection`: 4 tabel baru — pengajuan, versi hasil, aktivasi, percobaan lonceng; 4 kolom pada `LabCriticalEvent` dan `LabPatientResultVersion`; index unik kejadian per sumber diganti per (sumber, versi)), nol kolom pada `LabExamination`/`LabPathologyReport` (kolom hasil tetap mencerminkan versi berlaku), dua controller dan tiga service baru, `ResolveFourEyesExceptionAsync` diangkat, satu pengertian kejadian *aktif* di seluruh pembaca. Enam belas butir 38.10, termasuk usulan `ARCH-GAP-LAB-37`/`38`/`39`/`42`/`43`, **disetujui** 2026-12-16 | `approved` |
| 31 | 2026-12-10 | **Bagian 37 — rancangan `S5` nilai kritis dan pelaporannya**, dari decisions rev 156 (`LAB-DEC-326`..`338`, BR-161 + amandemen putaran 42) dan `LAB-DA-001` rev 15 A12. Satu migration (`AddLabCriticalEventReporting`: 11 tabel baru, 18 kolom pada empat tabel lama, pengisian data lama); aggregate `AGG-LAB-05`; penilai penanda; opener kejadian di kedua titik rilis; pekerja latar (kirim, eskalasi, terapkan terjadwal); pengajuan bertanggal berlaku empat sasaran; tiga resource izin baru. Dua belas butir 37.10 **disetujui 2026-12-10** bersama kontrak dan `F23-*` | `approved` |
| 30 | 2026-12-10 | **Bagian 36 — rancangan `S4e` validasi dan rilis Patologi Anatomi**, dari decisions rev 153 (`LAB-DEC-318`..`323`, BR-160) dan `LAB-DA-001` rev 14 A11. Satu migration aditif (`AddLabPathologyReportSignOff`, 11 kolom), satu service baru (`LabPathologyReportSignOffService`), tiga endpoint, nol aksi izin baru; `LabReleasableDisciplines` + PA; stempel rilis pemeriksaan PA; antrean berbutir campuran; pembaca rekam medis PA; templat PDF PA. Sepuluh butir 36.10 **disetujui 2026-12-10** | `approved` |
| 29 | 2026-12-08 | **Persetujuan dibukukan:** butir `F21-1`..`F21-7`, `LAB-INT-v1` `r7` (`INT-11`), dan `LAB-PERM-v1` revision 20 `approved` oleh Yoga Aji Pratama — *"setujui semua, lanjut plan-module-delivery"*. Isi bagian 35 tidak berubah | `draft` |
| 28 | 2026-12-08 | **Bagian 35 — rancangan `S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan**, dari decisions rev 149 (`LAB-DEC-299`..`309`) dan capability map revision 12. **Nol perubahan backend:** nol tabel, kolom, migration, endpoint, DTO, izin, seeder. Membukukan endpoint yang dipakai apa adanya (`patient-search`; `POST …/patients/admin` milik Manajemen Pasien yang meneruskan ke penangan `CreatePatient` yang sama), kepemilikan data pasien, dan yang sengaja tidak dibuat (endpoint tulis/baca-per-ID pasien di Laboratorium, `AccessPermission` pada jalur kiosk, feature flag). Gerbang requirement/domain tidak diulang (`F21-1`) | `draft` |
| 27 | 2026-11-27 | **Persetujuan dibukukan:** keempat kontrak bagian 34 dan kedua belas butir 34.10 `approved` oleh Yoga Aji Pratama — terbit versi 1 sesudah `complete` + pemulihan saat dibaca, tabel peristiwa aktivasi, daftar sensitif berizin aktivasi, `clientRequestId`, satu aksi `Print` + log, penyimpanan pola Radiologi, nomor `{nomor cetak}-V{n}`, seeder `Send`/`Print` dari `Hold`, teks pesan tanpa nama pasien, nomor tersamar, persetujuan final sesudah *Disetujui*, aktivasi menuntut `VerificationBaseUrl` | `draft` |
| 26 | 2026-11-27 | **Bagian 34 — rancangan `S17-1` penyerahan hasil kepada pasien (`BE-LAB-41`)**, dari `LAB-DA-001` rev 13 A10 dan `LAB-RCG-001` rev 16 0J; **menggantikan bagian 13** dengan mempertahankan intinya. Aggregate baru `AGG-LAB-04` dalam empat tabel (`LabPatientResultDocument`, `…Version`, `…Approval`, `…Delivery`) + dua tabel setelan (`LabPatientDeliveryActivation`, `LabSensitiveProcedure`); nol kolom pada tabel lama. Pembangkit PDF (`QuestPDF` + pola kunci Payroll), arsip privat pola Radiologi, gerbang satu rumus `LabPatientDeliveryGate` (lima kode), normalisasi nomor WhatsApp di backend; dua belas endpoint dalam dua controller; lima ruas baris daftar pantau; lima aksi izin + seeder salin dari `LabOrder : Hold`; satu migration tanpa pengisian data. Versi 1 terbit sesudah `complete` commit + pemulihan saat dibaca. Dua belas butir 34.10 menunggu persetujuan bersama `LAB-API-v1` `r51`, `LAB-PERM-v1` rev 19, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13`. BE `693941d5`, FE `48680f6de` | `draft` |
| 25 | 2026-11-25 | **Persetujuan dibukukan:** keempat kontrak bagian 33 dan keenam butir 33.10 `approved` oleh Yoga Aji Pratama — tabel riwayat `LabOrderReschedule`, `version` opsional (`VAL-165`), endpoint riwayat tersendiri, log tanpa alasan/identitas pasien, isi awal bukan peristiwa, `includeOverdue` | `draft` |
| 24 | 2026-11-25 | **Bagian 33 — rancangan `S20-1` penjadwalan ulang pemeriksaan**, dari `LAB-DA-001` rev 12 A9. Satu kolom `LabOrder.PlannedDate` (`date`, wajib, isi awal dari waktu diminta WIB); satu tabel baru `LabOrderReschedule`; satu aturan kelayakan bersama `LabRescheduleEligibility`; `PUT {id}/reschedule` dan `GET {id}/reschedules`; perluasan pembuatan pesanan, detail, daftar pantau (`PlannedDate`, `includeOverdue`), dan kiosk; `LabOrder : Reschedule` + seeder salin dari `Hold`; satu migration. Enam butir 33.10 menunggu persetujuan bersama `LAB-API-v1` `r50`, `LAB-PERM-v1` rev 18, `LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12` | `draft` |
| 23 | 2026-10-20 | **Persetujuan dibukukan:** keempat kontrak bagian 32 dan keenam butir 32.10 `approved` oleh Yoga Aji Pratama. Butir 1 — pembukaan Laporan Pembatalan **dicatat** — menutup `ARCH-GAP-LAB-14` | `draft` |
| 22 | 2026-10-20 | **Laporan Pembatalan dan Statistik Pesanan dirancang** (bagian 32), menurunkan `LAB-DA-001` rev 11 A8 dan `LAB-RCG-001` rev 13 0H. Dua controller dan dua service laporan (izin per laporan), `LabOrderDemandQuery` dipindah dari `LabDashboardService` (`INV-59`), `LabReportXlsxWriter` (`ClosedXML`), `LabReportOutputLogger` (unduh dan cetak), penjaga `VAL-155` pada batal pemeriksaan/wadah. Nol tabel, nol kolom; satu index usulan. Enam butir 32.10 menunggu persetujuan. BE `4d3e4f98`, FE `7fb1e1d3e` | `draft` |
| 21 | 2026-10-14 | **Ruas baca v1 dibukukan susulan** (bagian 31): `r47` daftar pantau dan `r48` kartu halaman hasil. Kodenya sudah ada lebih dulu (BE `36422a4d`, 2026-10-13). Nol tabel/kolom/migration/endpoint/izin. Bukti HTTP 2026-10-14 dengan akun asli dr. Bima dan Gilang | `draft` |
| 20 | 2026-10-09 | **Rencana ulang sesudah wadah dibatalkan dirancang** (bagian 30), menurunkan `LAB-DEC-229` (putaran 29, temuan T1 `BE-LAB-94`). Satu aturan untuk rencana pertama, rencana ulang, dan ambil ulang: pendahulu **berpenanda** → salin; selain itu → permintaan. Nol tabel/kolom/endpoint/izin/migration; kontrak usulan `r46` (`LAB-REQ-023`) | `draft` |
| 19 | 2026-10-09 | **CITO dari pemesanan sampai ke pemeriksaan dirancang** (bagian 29); **kontrak `r45` `approved` 2026-10-09 lewat `LAB-REQ-022`**, butir 4 menambah langkah 3 perbaikan data (29.6), menurunkan `LAB-DEC-225`..`LAB-DEC-228` (putaran 28). Wadah pertama mewarisi `Urgency` permintaan dengan penanda kosong; wadah pengganti mewarisi keadaan terakhir pemeriksaan lama beserta penanda; tambah manual tetap `Routine`. Satu record privat `LabExaminationPlan`, nol tabel/kolom/endpoint/izin; satu migration data `BackfillLabExaminationUrgencyFromOrderedProcedure` (idempoten, `Down` berpenanda `ReasonCode = 'LAB-CONFLICT-019'`). Hitung kering dev 2026-10-09: 0 baris (permintaan CITO) dan 0 baris (pengganti yang kehilangan *Tandai Cito*). Nol berkas frontend. 28.8 ditandai *diputuskan* | `draft` |
| 18 | 2026-10-08 | **Data ringkasan Beranda Lab dirancang** (bagian 28), menurunkan `LAB-DEC-204`..`LAB-DEC-211` (BR-140, putaran 25). Keempat bahan audit dijawab dari kode: CITO pesanan dari **dua sumber** (`LabOrderedProcedure` dan `LabExamination`); *hasil menunggu validasi* = antrean validasi tahap *Menunggu Validasi* tanpa penyaring (PK dan Mikro; PA menunggu `S4e`); **tiga endpoint baca baru**, `summary` tidak berubah; batas hari/tahun WIB lewat `AppDateTimeHelper`. Satu service baru, satu pengangkatan kueri antrean tanpa perubahan perilaku. **Nol tabel, nol kolom, nol index, nol migration.** Satu cacat as-is dicatat: CITO dari pemesanan hilang saat wadah direncanakan (28.8, usulan `LAB-CONFLICT-019`) — tidak diperbaiki di sini. Kontrak usulan `LAB-REQ-021` | `draft` |
| 17 | 2026-10-08 | **Lingkup kunci Lunas dibukukan** (bagian 27), menurunkan `LAB-DEC-222`..`LAB-DEC-224` (putaran 27). Langkah 5 baru pada `LabPaymentClearanceRules`: rawat inap dan IGD yang belum lunas → `Deferred` *Ditagih Kemudian*, lolos; jenis lain dan jenis tak terbaca tetap dikunci. **Nol tabel, nol kolom, nol migration.** Kontrak usulan `LAB-REQ-020` | `draft` |
| 16 | 2026-10-08 | **Alur Lab dari kiosk sampai hasil mengikuti FE v1 dibukukan** (bagian 26), menurunkan `LAB-DEC-212`..`LAB-DEC-221` (BR-141). Implementasi mendahului kontrak (BE `6564e04d`). Dua endpoint baca baru, enam ruas respons, `orderedProcedures` kini diisi, `VAL-152`/`VAL-153`; adapter sementara Billing `INT-09` dicatat sebagai utang teknis. **Nol tabel, nol kolom, nol migration.** Satu cacat as-is: status `Confirmed` tidak dihitung kiosk (26.6). Kontrak usulan `LAB-REQ-019` | `draft` |
| 15 | 2026-10-07 | **Daftar dokter pemeriksa dan jejak konfirmasi dirancang** (bagian 25), menurunkan `LAB-DEC-200`..`LAB-DEC-203` (BR-139). Daftar dokter yang sudah ada diperiksa lebih dulu (25.2) — tidak ada yang dapat dipakai tanpa membuka izin master SDM. Satu endpoint baca di `LabOrderController` dijaga `LabOrder : Confirm`; lima ruas `r13` diisi `GetDetailAsync`; satu predikat bersama `VAL-73`. Nol tabel, kolom, migration, aksi izin. Usulan `LAB-API-v1` `r41`, `LAB-PERM-v1` revision 14 — **menunggu `LAB-REQ-017`** | `draft` |
| 14 | 2026-10-07 | **Urutan Konfirmasi v1 dirancang** (bagian 24), menurunkan `LAB-DEC-193`..`LAB-DEC-197`. Konfirmasi juga sah pada `Accepted` tanpa mengubah status; `start-process` wajib terkonfirmasi (`VAL-151`) dan menolak status salah dengan `409` (melebur `BE-LAB-89`); hak Konfirmasi menjadi `LabOrder : Confirm`. Nol tabel, kolom, migration, endpoint baru. Usulan kontrak `LAB-API-v1` `r40`, `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, `LAB-PERM-v1` revision 13 — **menunggu `LAB-REQ-016`** | `draft` |
| 13 | 2026-09-25 | **`S16a` tiga laporan operasional dirancang** (bagian 23), menurunkan `LAB-DA-001` rev 10 bagian A7. **Nol tabel, nol kolom; satu index** `LabSpecimen.DecidedAt`. Satu controller, satu service, satu penulis CSV tanpa pustaka baru. **Dua pemindahan logika tanpa perubahan perilaku** supaya `INV-57` dan `VAL-126` tetap satu sumber: batas waktu cito ke `LabCitoTurnaroundPolicy`, disiplin yang dapat dirilis ke `LabReleasableDisciplines`. Satu resource izin baru `LabOperationalReport` dengan `Read` dan `Export`. Delapan butir diminta pada persetujuan (23.10), termasuk format CSV berpemisah titik koma, batas periode 366 hari, dan letak menu (butir 8, ditambahkan 2026-09-28 — rujukan frontend sudah menyebutnya) | `draft` |
| 12 | 2026-09-25 | **Penjaga penyelesaian order dirancang** (bagian 22), menurunkan `LAB-DEC-154` yang menutup `LAB-CONFLICT-014`. `PUT /lab-orders/{id}/complete` ditolak `409` beserta rincian selama ada pemeriksaan tidak batal yang belum dirilis; pemeriksaan tanpa jalur validasi menahan order. **Nol tabel, nol kolom, nol migration, nol permission.** Empat butir diminta pada persetujuan (22.7), termasuk bunyi pesan yang disesuaikan dari tangkapan dan perbaikan `400` → `409` bagi order bukan `InProcess`. Satu risiko balapan dengan penambahan pemeriksaan dicatat, tidak ditutup (22.6). Baris `LAB-CONFLICT-014` pada 20.12 ditandai tertutup | `draft` |
| 11 | 2026-09-25 | **`S4d-1` validasi dan rilis hasil Mikrobiologi dirancang** (bagian 21), menurunkan `LAB-DA-001` rev 9 bagian A6. **Memperluas bagian 20, tidak menyalinnya.** **Nol tabel, nol kolom, nol migration** — ke-14 kolom `BE-LAB-70` melayani setiap disiplin per pemeriksaan. Yang berubah: `VAL-126` menerima Mikrobiologi dan hanya menolak Patologi Anatomi; penjaga baru `VAL-144` menolak hasil `Sementara`; dua kode kewenangan Mikrobiologi dengan fungsi `For()` yang **tidak** memberi kode apa pun bagi Patologi Anatomi — fail-closed berlapis; ruas *Petugas Otorisasi* dan *Validasi oleh* pada respons Mikrobiologi — hari ini **sengaja kosong** — terisi; antrean menerima dua disiplin dan **mengeluarkan** hasil `Sementara`. **Impact scan dijalankan** karena kedua SHA bergeser (`31b12f07`, `0bcd15724`): **nol berkas** Laboratorium, Rekam Medis, kredensial HR, atau keamanan berubah; satu akibat teknis — snapshot migration bergeser oleh migration Gizi dan Farmasi, sehingga `BE-LAB-70` wajib dibangkitkan di atas snapshot baru. Lima keputusan diminta pada persetujuan (21.10) | `draft` |
| 10 | 2026-09-25 | **`S4` validasi dan rilis hasil Patologi Klinik dirancang** (bagian 20), menurunkan `LAB-DA-001` rev 8 bagian A5 atas decisions rev 74 dan capability map rev 5. **Dua tabel baru, 14 kolom baru pada `LabExamination`, nol status baru.** Validasi, rilis, dan *Kembalikan ke analis* sebagai tiga aksi pada resource `LabExaminationResult`, sehingga pemegang `Update` (analis) tidak otomatis memegangnya. Lapis orang dibaca dari kredensial Human Resource **fail-closed** — berbeda sengaja dari preseden Kamar Operasi. Rilis dan pendaftaran rekam medis **atomik** dalam satu penyimpanan. **Satu temuan mengubah rancangan:** token `Version` tidak dinaikkan pada penulisan hasil, sehingga Reopen dan Validasi pada detik yang sama dapat sama-sama berhasil; `S4` memperbaikinya untuk Reopen dan meneruskan sisanya ke `MVP-8`. **Satu pertentangan baru dicatat, tidak diputuskan:** `LAB-CONFLICT-014`, *Selesai* manual versus *Selesai* turunan. Sepuluh keputusan diminta pada persetujuan kontrak (20.10), termasuk bunyi penanda yang tercetak dan penanda tangan dokumen rekam medis | `draft` |
| 9 | 2026-09-24 | **Perluasan pengisian hasil Patologi Klinik dan perbaikan `S4b` dirancang** (bagian 19), menurunkan `LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-146`, `LAB-DEC-147`, `LAB-DEC-149`, dan `LAB-FE-015` atas decisions rev 71 dan capability map rev 5. **Nol tabel, nol kolom, nol migration skema.** Satu enum respons baru `LabReferenceFlag`; satu jalur baca hasil per order; lima tindakan hasil pindah ke resource turunan `LabExaminationResult`; route Final/Reopen/konsultasi menjadi netral disiplin — **perubahan yang memecah kompatibilitas, konsumennya satu berkas frontend, dan butuh persetujuan eksplisit** (19.10). **`S4` validasi dan rilis dihentikan** karena `DEC-LAB-011` masih `BLOCKING`. Yang paling perlu dijaga saat rilis: **urutan pemberian kebijakan** (19.7) — kebijakan hanya dapat diberikan sesudah deploy, dan menyalinnya otomatis dari `LabExamination : Update` justru membuka kembali celah `LAB-CONFLICT-012`. **Catatan pembukuan:** bagian 16-18 (2026-09-21) ditambahkan tanpa baris riwayat dan tanpa menaikkan header; tidak ditambal di sini | `draft` |
| 8 | 2026-09-18 | **`S4c` dirancang ulang seluruhnya** (bagian 15), menurunkan `LAB-DA-001` rev 7 bagian A4. Bagian 14 untuk Mikrobiologi **tetap berlaku apa adanya**. **Tujuh tabel baru, satu enum baru — dan TIGA KOLOM DICABUT dari rencana bagian 14.** Pencabutan itu butir terpenting revision ini: `PathologyMacroscopic`, `PathologyMicroscopic`, dan `PathologyConclusion` dirancang bagian 14.9 sebagai kolom pada `LabExamination`, dan `LAB-DEC-085` memindahkan hasil PA ke tingkat pesanan — sehingga ketiganya **nol dipakai siapa pun**. **`BE-LAB-45` belum dikerjakan, jadi pencabutannya nol biaya**; bila sudah dibangun, yang tertinggal adalah tiga kolom `varchar(4000)` tanpa penulis dan tanpa pembaca — **persis `BE-EXT-04`** yang sudah pernah dibayar modul ini. **Dua kolom lain yang diminta artifact juga ditolak:** `IssuedAt` dan `EffectiveAt` **nol disimpan**, sebab keduanya diturunkan dari `FinalizedAt` dan `LabSpecimen.CollectedAt` (`INV-38`) — menyimpannya berarti dua sumber kebenaran untuk satu kejadian. **Tujuh index unik, dan ketujuhnya WAJIB PARSIAL** dengan pembatas `IsDelete = false`: penghapusan di sistem ini bersifat penandaan, dan tujuh index berarti **tujuh kesempatan mengulang `LAB-CONFLICT-005`**. **Konteks klinis dibuat sebagai tabel tersendiri, bukan kolom pada `LabOrder`** — tabel itu dipakai tiga disiplin, dan seluruh ruasnya nullable supaya pesanan lama nol terdampak (`ARCH-GAP-LAB-07`). **Bagian 15.12 diberi peringatan tersendiri:** tiga dari empat data induk bersifat tetap dan dapat diseed, **tetapi pemetaan jenis pemeriksaan tidak** — dan tanpa isinya nol pemeriksaan PA punya kategori, `INV-39` melarang sistem menebak, sehingga **halaman hasil PA kosong sama sekali** | `draft` |
| 7 | 2026-09-18 | **Pengisian hasil Mikrobiologi dan Patologi Anatomi dirancang** (bagian 14), menurunkan `LAB-DA-001` revision 6 yang menyerahkan `S4b` dan `S4c` berstatus `DOMAIN_ARCHITECTURE_READY`. **Empat tabel baru, empat kolom baru, dua enum baru, satu enum diperluas — dan nol status hasil**, yang terakhir ditegakkan sebagai `INV-29` dan dicatat juga pada daftar "yang sengaja tidak dibuat" justru karena ia yang paling mungkin diusulkan ulang implementer. **Patologi Anatomi nol tabel baru:** laporannya `VALUE_OBJECT`, sehingga menjadi tiga kolom pada `LabExamination` sederajat dengan `ResultNumeric` milik Patologi Klinik. **Dua data induk baru — `LabOrganism` dan `LabAntibiotic` — berprefix `Lab` dan di dalam submodul**, mengikuti `LAB-OPEN-021`, bukan meniru `MstLabRejectionReason` yang memakai pola lama dan bukan pula merapikannya. **Bagian 14.16 diberi peringatan tersendiri dan itu disengaja:** kedua data induk wajib punya endpoint tulisnya sejak hari pertama, sebab `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan tabel data induk tanpa cara mengisinya adalah kegagalan yang **sudah berulang dua kali** di modul ini — dan `LabDummyDataSeeder.cs` justru sedang dalam keadaan terhapus (staged). **Satu jebakan teknis ditemukan sebelum sempat dibangun:** index unik `(LabMicrobiologyIsolateId, LabAntibioticId)` wajib **partial**, dibatasi pada baris yang belum ditandai hapus — sebab penghapusan di sistem ini bersifat penandaan, dan baris tertandai hapus akan tetap menempati kunci itu; persis cacat yang sudah pernah ditemukan `LAB-CONFLICT-005`. **Impact scan dijalankan** karena kedua SHA bergeser: backend naik satu commit (`5ee03294`, `OrderNumber` dan kiosk) dan frontend satu commit (`f89b728b7`), **nol** di antaranya menyentuh rancangan ini. **Temuan ketiganya yang paling perlu diketahui:** `S4a` — pola acuan seluruh bagian ini — **nol ada pada commit mana pun**; kolom hasilnya hanya hidup di working tree. Dicatat sebagai `LAB-SRC-UNCOMMITTED`, sekelas `LAB-RDY-C04` | `draft` |
| 6 | 2026-09-17 | **Penyimpanan pengiriman hasil ke pasien dirancang** (bagian 13), menurunkan `LAB-DEC-066` yang menetapkan **angkanya** tetapi menyerahkan **tempatnya** ke sini. **Counter telanjang ditolak, dan alasannya terukur:** aturan "kegagalan tidak menambah angka" berarti pada bentuk counter, pengiriman yang gagal **nol meninggalkan jejak** — petugas melihat `0` dan tidak dapat membedakan "belum pernah dicoba" dari "sudah tiga kali gagal", padahal `LAB-DEC-066` sendiri mengandaikan keadaan kedua ada karena ia menyediakan tombol kirim ulang khusus untuk sesudah kegagalan. Gantinya **log pengiriman** dengan counter sebagai **turunan**, sehingga angkanya tidak dapat melenceng dari kejadiannya — pola yang sudah dipakai `SpecimenCount` dan `AcceptedSpecimenCount`. **Nomor tujuan disimpan sebagai snapshot**, bukan penunjuk: nomor pasien dapat berubah, dan ketika berubah, catatan pengiriman lama ikut berubah artinya tanpa satu pun baris disunting — untuk pengiriman data klinis ke kanal pihak ketiga, "ke mana sebenarnya ia pergi" adalah pertanyaan audit. **Ruas `Channel` ada walaupun nilainya satu**, karena counternya khusus WhatsApp dan kanal kedua kelak tidak boleh ikut menaikkannya tanpa keputusan tersendiri. **Status ketiga sengaja tidak dirancang:** ada-tidaknya `Queued` ditentukan bentuk gerbang yang belum ada — gerbang serentak nol membutuhkannya, gerbang bertitipan wajib memilikinya beserta webhook dan penunjuk pesan penyedia. **Migration-nya sengaja TIDAK dibuat**, dan itu butir terpenting bagian ini: tabelnya hari ini nol punya penulis (`LAB-COORD-011`) **dan** nol punya pembaca (`S17`/`LAB-SIGN-001`). Modul ini sudah membayar harga persis kesalahan itu lewat `BE-EXT-04` — dua kolom berdiri tanpa satu pun cara mengisinya, 16 dari 16 sesi `null`, dan `BE-EXT-04b` harus dibuat menyusul. Mendirikannya sekarang mengulangnya dengan **kedua sisi** kosong sekaligus | `draft` |
| 5 | 2026-09-15 | **Amandemen pemesanan per disiplin** (bagian 12), menurunkan `LAB-DEC-055`, `LAB-DEC-056`, dan `LAB-DEC-057`. Satu tabel baru `LabOrderedProcedure` yang memisahkan **apa yang dipesan** dari **apa yang dikerjakan dari sebuah wadah** — dua konsep yang selama ini menumpang pada `LabExamination`. `LabExamination` **tidak berubah sama sekali**, dan unique index `(SpecimenId, ProcedureId)` yang sudah membatalkan `BE-LAB-23` tidak disentuh. Satu endpoint pemesanan massal yang memecah pesanan per disiplin; `POST /lab-orders` yang sudah ada tidak diubah bentuk maupun perilakunya. `VAL-68` dan `VAL-69` dibuat **aditif** — hanya berlaku bagi pesanan yang memiliki baris terpesan, sehingga pesanan lama tidak berubah perilakunya. Titik sambung kiosk dibiarkan terbuka tanpa kontrak karena `LAB-COORD-008` dan `LAB-COORD-009` belum dijawab | `draft` |
| 4 | 2026-09-14 | **Amandemen Penerimaan Sampling/Specimen** (bagian 11), menurunkan `LAB-DEC-038`..`042` dan `045`. Satu tabel baru `LabSpecimenType` — memakai prefix `Lab`, bukan `Mst`, sesuai baris riwayat registry 2026-09-02. Lima kolom nullable ditambahkan ke `LabSpecimen`. **`LabExamination` tidak berubah sama sekali**: Qty diperbanyak menjadi baris di lapisan service, bukan disimpan sebagai kolom. Titik kunci `LAB-DEC-039` terbukti **sudah berjalan** sebagai `VAL-18` dan tidak dibangun ulang. Satuan volume **dipakai ulang** dari `MstMeasurement.IsForLaboratory`, bukan daftar baru — dan pengisian kelima barisnya dinyatakan sebagai pekerjaan Master Data agar `LAB-DEBT-001` tidak berulang. Dua titik sambung dibiarkan terbuka tanpa kontrak terkunci karena `LAB-REQ-005` belum dijawab | `draft` |
| 1 | 2026-09-01 | Arsitektur backend pertama untuk enam slice yang lolos kedua gerbang. Delapan model ditetapkan, tiga di antaranya diperbarui dan lima baru. Tiga utang teknis struktur folder ditemukan dan dicatat tanpa dirapikan | `draft` |
