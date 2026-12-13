# Laporan Perubahan Backend — `BE-BKC-091`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-BKC-091` |
| Judul | Entri kasir berjasa: DTO, validasi, hash, penggabungan, dan respons |
| Slice | Gelombang Revisi 2.4 — Jasa Medis pada Item Tagihan (`MVP-38`) |
| Roadmap | `roadmap/backend-roadmap.md` § `BE-BKC-091` |
| Trace | `FR-BKC-288`, `FR-BKC-290`, `FR-BKC-292` (bagian pelaksana); `BKC-DEC-171`, `172`, `176`, `178`; `BKC-DES-098`, `099`, `100`, `102`, `103` |
| Contract version | `BIL-API-2.1`; `BIL-VALIDATION-2.1` `BIL-VAL-161`..`167` |
| Dependency | `BE-BKC-089` ✅ (kolom dan constraint sudah ada) |
| Klasifikasi | `MEDIUM` — mengubah aturan penggabungan baris katalog dan rumus hash idempotensi |
| Task mode | `BACKEND`, branch `Yasmina` |
| Commit backend saat dikerjakan | `c61afe3e3` (branch `Yasmina`) |
| Model | Claude Sonnet 5.5 |
| Tanggal | 5 Desember 2026 |
| Status | 🟡 **SEBAGIAN** — cakupan 1–6 terpasang di source. `dotnet build` dan verifikasi proses bisnis di PostgreSQL dev **belum dijalankan** (instruksi tetap pemilik: tanpa build otomatis) |

---

## Ringkasan untuk Pembaca Umum

Kasir kini dapat menandai sebuah biaya sebagai **layanan berjasa** dan memilih siapa pelaksananya, misalnya
"Konsultasi Dokter Spesialis" oleh dr. Rina. Data itu tersimpan di baris tagihan dan tampil di detail invoice
beserta nama dokternya. Bila dr. Rina dan dr. Budi sama-sama mengerjakan tarif yang sama untuk pasien yang sama,
keduanya tercatat sebagai **dua baris terpisah**, tidak lagi digabung menjadi satu baris atas nama dr. Rina.

Bagian dokter (`DoctorShare`) pada task ini **masih nol** untuk semua baris. Pengisiannya dari Medical Fee adalah
pekerjaan `BE-BKC-092`. Angka tagihan karena itu tidak berubah sama sekali.

## 1. Perubahan yang Dikerjakan

| Cakupan roadmap | Yang dikerjakan | Lokasi |
| --- | --- | --- |
| 1. Empat field request | `IsFeeBearing`, `PerformerType`, `PerformerReferenceId`, `PerformerRoleCode` pada `AddCatalogChargeRequest`, `AddOtherChargeRequest`, `UpsertChargeRequest`; diteruskan pada kedua jalur kasir | `Dtos/BillingInvoiceDtos.cs`; `BillingInvoiceService.AddCatalogChargeAsync`, `AddOtherChargeAsync` |
| 2. Validasi `BIL-VAL-161`..`166` sebelum transaksi | `ValidatePerformer` (tanpa basis data) dan `EnsurePerformerActiveAsync` (`MstDoctor`/`MstWorkforceProfile`, `AsNoTracking`) dipanggil di `UpsertChargeAsync` sebelum `BeginTransactionAsync` | `BillingInvoiceService.cs` |
| 3. `ApplySource` menulis pelaksana | Empat kolom pelaksana + `DoctorShareResolution = NOT_APPLICABLE`, `DoctorShareSharingRuleId = null` | `ApplySource` |
| 4. Hash (`BKC-DES-099`) | Ruas `FEE_BEARING`, jenis, id, dan peran pelaksana ditambahkan **hanya** bila berjasa | `ComputePayloadHash` |
| 5. Replay dan gabung | Replay `catalog-charges` membandingkan empat kolom pelaksana item tanda terima → beda = `409` (`BIL-VAL-167`); gabung hanya bila keempat kolom sama (`BKC-DES-098`); jalur gabung mengirim `DoctorShare = 0` (`BKC-DES-100`) | `AddCatalogChargeAsync` |
| 6. Respons | `isFeeBearing`, `performerType`, `performerReferenceId`, `performerRoleCode`, `performerDisplayName` pada `InvoiceItemResponse`; nama dimuat sekali per detail invoice | `MapItems`, `MapDetailAsync`, `LoadPerformerNamesAsync` |

Berkas yang berubah: `Areas/HealthServices/BillingManagement/Billing/Dtos/BillingInvoiceDtos.cs`,
`Areas/HealthServices/BillingManagement/Billing/Services/BillingInvoiceService.cs`. Tanpa migration, tanpa endpoint baru,
tanpa perubahan hak akses.

### 1.1 Urutan validasi pelaksana

| Urutan | Kondisi | Pesan | Kode |
| ---: | --- | --- | --- |
| 0 | Tidak berjasa dan seluruh field pelaksana kosong | — lolos, perilaku lama | — |
| 1 | `SourceDomain` bukan `ADHOC`/`ADHOC_CATALOG` | "Pelaksana untuk sumber layanan ini belum didukung." (`BIL-VAL-166`) | `422` |
| 2 | Tidak berjasa tetapi ada field pelaksana | "Pelaksana hanya diisi bila layanan ditandai berjasa." (`BIL-VAL-164`) | `422` |
| 3 | Berjasa tanpa jenis atau rujukan | "Pilih tenaga medis pelaksana untuk layanan berjasa." (`BIL-VAL-161`) | `422` |
| 4 | Jenis bukan `DOCTOR`/`WORKFORCE` | "Jenis pelaksana tidak dikenal." (`BIL-VAL-162`) | `422` |
| 5 | Kode peran tidak cocok `^[A-Z0-9_]{1,30}$` | "Kode peran pelaksana tidak valid." (`BIL-VAL-165`) | `422` |
| 6 | Pelaksana tidak ada, dihapus, atau nonaktif | "Tenaga medis pelaksana tidak ditemukan atau sudah tidak aktif." (`BIL-VAL-163`) | `422` |

Normalisasi sebelum validasi: jenis dipangkas dan dijadikan huruf besar, teks kosong dan `Guid.Empty` dianggap tidak
diisi, kode peran hanya dipangkas (huruf kecil tetap ditolak `BIL-VAL-165`).

### 1.2 Keputusan implementasi yang perlu diketahui

| Keputusan | Alasan |
| --- | --- |
| DTO baru **tanpa** atribut `MaxLength` | Model binding `[ApiController]` akan menjawab `400`; kontrak meminta `422` lewat `BIL-VAL-162`/`165` |
| `DoctorShareResolution = NOT_APPLICABLE` juga ditulis saat baris lama diperbarui versi sumbernya | Sejalan dengan `BKC-DES-101` (pembaruan versi menulis ulang kolom jejak). Baris yang tidak tersentuh tetap `NULL` |
| `performerDisplayName` memakai rujukan yang tidak dihapus, tanpa syarat aktif | Kontrak: `null` hanya bila tidak berjasa atau rujukan dihapus. Dokter yang kemudian nonaktif tetap bernama |
| Layar edit penjamin (`GET /{id}/edit-context`, `BillingPayerEditService`) membawa empat field pelaksana tetapi `performerDisplayName = null` | Respons itu bukan `InvoiceDetailResponse`; kontrak `BIL-API-2.1` hanya menyebut detail invoice. Bila layar itu butuh nama, cukup memanggil pemuat nama yang sama |
| Validasi keberadaan pelaksana berjalan **sebelum** pemeriksaan replay di `UpsertChargeAsync` | Bunyi cakupan 2. Akibatnya kiriman ulang `other-charges`/`from-source` setelah dokternya dinonaktifkan dijawab `422`, bukan replay. `catalog-charges` tidak terdampak karena replay-nya diperiksa lebih dulu di `AddCatalogChargeAsync` |

## 2. Dampak Kontrak, Database, dan Keamanan

- **API:** aditif sesuai `BIL-API-2.1`. Pemanggil lama yang tidak mengirim field baru: perilaku, angka, dan hash identik.
- **Database:** tidak ada perubahan skema. Baris berjasa tanpa pelaksana sudah ditolak validasi sebelum mencapai
  `CK_BilInvoiceItem_PerformerRequired`.
- **Hak akses:** tidak berubah (`BillingInvoice : Create` / `Read`).
- **Query tambahan:** satu `AnyAsync` per entri berjasa; paling banyak dua query nama per detail invoice, dan nol query
  bila invoice tidak punya baris berjasa.
- **Data sensitif:** tidak ada yang ditulis ke log.

## 3. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Area `HealthServices/BillingManagement/Billing`, prefix `Bil` (`ACTIVE`), `TOUCHED LEGACY`. Tanpa entity baru, tanpa repository generik, tanpa akses `ApplicationDbContext` di controller |
| Review diff/scope | Hanya dua berkas di atas. Seluruh enam call site `MapDetail` diganti `MapDetailAsync`; `MapItems` tetap kompatibel (parameter nama opsional) |
| Keseimbangan kurung `BillingInvoiceService.cs` | `{}` 265/265, `()` seimbang (pemeriksaan skrip) |
| Diagnostik IDE | Nol galat dilaporkan untuk `BillingInvoiceService.cs`; language server **mungkin belum** menganalisis berkas, jadi bukan pengganti build |
| `dotnet restore` + `dotnet build` | **NOT RUN** — instruksi tetap pemilik: tanpa build otomatis |
| Verifikasi proses bisnis di PostgreSQL dev | **NOT RUN** — butuh aplikasi berjalan |
| `AUTOMATED TEST` | NOT APPLICABLE — backend tidak memelihara project test otomatis (`rules/backend/TEST_POLICY.md`) |

## 4. Acceptance Criteria

| No | Skenario | Bukti source | Status |
| ---: | --- | --- | --- |
| 1 | `BIL-AT-237` katalog berjasa dengan dokter aktif tersimpan; detail membawa field pelaksana dan nama | `ApplySource`, `MapItems`, `LoadPerformerNamesAsync` | Terpetakan; runtime NOT RUN |
| 2 | `BIL-AT-238` berjasa tanpa pelaksana `422`, nol baris, nol tanda terima, kedua endpoint | `ValidatePerformer` dipanggil sebelum transaksi dan sebelum apa pun disimpan | Terpetakan; runtime NOT RUN |
| 3 | `BIL-AT-239` entri tidak berjasa sama seperti sebelumnya; hash sama dengan rumus lama | `ComputePayloadHash`: ruas tambahan hanya di dalam `if (performer.IsFeeBearing)` | Terpetakan; runtime NOT RUN |
| 4 | `BIL-AT-245` kelima isian salah → `422` dengan pesan validation matrix | Tabel 1.1; pesan disalin persis | Terpetakan; runtime NOT RUN |
| 5 | `BIL-AT-246` dr. Rina, dr. Budi, dr. Rina → dua baris; kunci pertama dengan dokter lain `409` | Predikat gabung `performer.Matches(x)`; pemeriksaan replay `BIL-VAL-167` | Terpetakan; runtime NOT RUN |
| 6 | `BIL-AT-248` `from-source` domain `LABORATORY` dengan field pelaksana `422` | `ValidatePerformer` langkah 1 (`BIL-VAL-166`) | Terpetakan; runtime NOT RUN |

**Definition of Done:** cakupan 1–6 terpasang ✅; kriteria terpetakan ke source ✅ tetapi belum terbukti runtime 🟡;
build lulus 🟡 NOT RUN; laporan ✅.

## 5. Langkah Uji untuk Pemilik

1. `dotnet build`.
2. `POST .../invoices/catalog-charges` dengan `isFeeBearing: true`, `performerType: "DOCTOR"`, dan id dokter aktif →
   `200`; item membawa `performerDisplayName`.
3. Ulangi tanpa `performerReferenceId` → `422` "Pilih tenaga medis pelaksana…", dan tidak ada baris baru.
4. Tarif yang sama: dr. A, dr. B, lalu dr. A → dua baris (dr. A kuantitas 2).
5. Kirim ulang `Idempotency-Key` langkah 2 dengan dokter lain → `409`.
6. `POST .../from-source` domain `LABORATORY` dengan `isFeeBearing: true` → `422` "Pelaksana untuk sumber layanan ini
   belum didukung."
7. Entri katalog dan lain-lain **tanpa** field baru → hasil sama seperti sebelum task ini.

## 6. Task Berikutnya

`BE-BKC-092` kini hanya menunggu task ini terverifikasi (`BE-BKC-090` sudah ✅). `FE-BKC-047` dan `FE-BKC-049` dapat
mulai memakai kontrak `BIL-API-2.1` yang kini tersedia di source. `BE-MDF-015` (Medical Fee) juga menunggu task ini.
Tidak ada stage, commit, atau push yang dilakukan.
