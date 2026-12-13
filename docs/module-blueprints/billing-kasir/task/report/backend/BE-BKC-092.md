# Laporan Perubahan Backend — `BE-BKC-092`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-BKC-092` |
| Judul | `DoctorShare` dari Medical Fee lewat port |
| Slice | Gelombang Revisi 2.4 — Jasa Medis pada Item Tagihan (`MVP-38`) |
| Roadmap | `roadmap/backend-roadmap.md` § `BE-BKC-092` |
| Trace | `FR-BKC-289`, `FR-BKC-292` (asal nilai, audit); `BKC-DEC-168`, `169`, `170`, `175`, `177`; `BKC-DES-095`, `096`, `097`, `100`, `101`; `INV-MF-1`, `INV-MF-2`, `INV-MF-5` |
| Contract version | `BIL-INTEGRATION-1.9` `BIL-INT-023`; `BIL-VALIDATION-2.1` `BIL-VAL-168`; `BIL-PERMISSION-1.7`; `BIL-API-2.1` |
| Dependency | `BE-BKC-091` 🟡 (source terpasang, build belum); `BE-BKC-090` ✅ |
| Klasifikasi | `HIGH` — mengubah `UpsertChargeAsync`, jalur pencatatan bersama seluruh charge |
| Task mode | `BACKEND`, branch `Yasmina` |
| Commit backend saat dikerjakan | `c61afe3e3` (branch `Yasmina`; perubahan `BE-BKC-091`/`093` di working tree yang sama belum di-commit) |
| Model | Claude Sonnet 5.5 |
| Tanggal | 5 Desember 2026 |
| Status | 🟡 **SEBAGIAN** — cakupan 1–7 terpasang di source dan kedelapan kriteria terpetakan ke kode. `dotnet build` dan verifikasi runtime di PostgreSQL dev **belum dijalankan** (instruksi tetap pemilik: tanpa build otomatis) |

---

## Ringkasan untuk Pembaca Umum

Saat kasir mencatat layanan berjasa, misalnya konsultasi dr. Rina Rp 1.000.000, Billing kini bertanya ke Medical Fee
berapa persen bagian dokternya. Bila Medical Fee menjawab 40%, bagian dokter tercatat Rp 400.000 beserta id aturan yang
dipakai. Bila Medical Fee belum punya aturan, sedang gangguan, atau terlalu lama menjawab (lebih dari 2 detik), bagian
dokter dicatat Rp 0 dan **tagihan tetap tersimpan**. Setiap baris mencatat asal nilainya, sehingga belakangan dapat
dibedakan antara "memang tidak ada aturan" dan "Medical Fee tidak terjangkau".

Layanan yang tidak berjasa, dan seluruh biaya dari jalur lain (klinis, ambulans, MCU), tidak berubah sama sekali.

## 1. Perubahan yang Dikerjakan

| Berkas | Titik | Isi |
| --- | --- | --- |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingInvoiceService.cs` | Konstruktor (baris 33–64) | Dua parameter opsional baru di akhir: `IBillingDoctorShareResolver? doctorShareResolver`, `IConfiguration? configuration`. Tanpa port → `NullBillingDoctorShareResolver`. Batas waktu dari `BillingDoctorShare:TimeoutMilliseconds`; kosong atau ≤ 0 → 2000 ms |
| | `UpsertChargeAsync` (baris 2226) | `ResolveDoctorShareAsync` dipanggil setelah validasi pelaksana dan **sebelum** `BeginTransactionAsync` (baris 2241). Hash tetap dihitung dari request |
| | `UpsertChargeAsync` (baris 2356, 2435) | Hasil diteruskan ke `ApplySource` pada pembaruan versi sumber dan pada baris baru; penanda `doctorShareWritten` hanya menyala pada kedua titik itu, tidak pada replay |
| | `UpsertChargeAsync` (baris 2486) | Setelah commit: `BillingInvoice.DoctorShareUnavailable` untuk baris yang ditulis dengan asal `UNAVAILABLE` |
| | `AuditAsync` (baris 2732) | Payload `CreateCharge`/`UpsertCharge` ditambah `IsFeeBearing` dan `DoctorShareResolution`; tanpa `PerformerReferenceId` |
| | `ApplySource` (baris 2767) | Parameter baru `DoctorShareOutcome`; menulis `DoctorShare`, `DoctorShareResolution`, `DoctorShareSharingRuleId` dari hasil itu. Baris lama `item.DoctorShare = request.DoctorShare` dihapus |
| | `DoctorShareOutcome`, `ResolveDoctorShareAsync`, `ComputeDoctorShare`, `AuditDoctorShareUnavailableAsync` (baris 2810–2975) | Record hasil privat, penentuan asal nilai, rumus `BKC-DES-096`, dan peristiwa audit |
| | `MapItems` (baris 3243) | `DoctorShareResolution = x.DoctorShareResolution` |
| | Jalur gabung `AddCatalogChargeAsync` | Hanya komentar yang diperbarui: baris berjasa yang digabung dihitung ulang atas kuantitas gabungan karena versi sumbernya naik |
| `Areas/HealthServices/BillingManagement/Billing/Dtos/BillingInvoiceDtos.cs` | `InvoiceItemResponse` (baris 334) | `public string? DoctorShareResolution` |

Kontrak port (`IBillingDoctorShareResolver.cs`, `NullBillingDoctorShareResolver.cs`) dan `appsettings*.json` tidak
disentuh.

### 1.1 Kapan Medical Fee ditanya

| Keadaan baris | Port dipanggil? | `DoctorShareResolution` | `DoctorShare` | Peristiwa audit |
| --- | --- | --- | --- | --- |
| Tidak berjasa | Tidak | `NOT_APPLICABLE` | Nilai dari pemanggil (perilaku lama) | — |
| Berjasa tanpa `TariffId` | Tidak | `NOT_APPLICABLE` | Nilai dari pemanggil | — |
| Pemanggil sudah memegang transaksi (MCU) | Tidak | `NOT_APPLICABLE` | Nilai dari pemanggil | — |
| Port menjawab `Resolved` dengan persentase 0–100 dan id aturan | Ya | `MEDICAL_FEE` | Rumus `BKC-DES-096` | — |
| Port menjawab `NoRule` | Ya | `NO_RULE` | 0 | — |
| Port menjawab `Unavailable` | Ya | `UNAVAILABLE` | 0 | `Cause` = `NOT_INSTALLED` (port bawaan) atau `UNAVAILABLE` |
| Batas waktu habis | Ya | `UNAVAILABLE` | 0 | `Cause` = `TIMEOUT` |
| Port melempar exception, atau jawabannya tidak sesuai kontrak | Ya | `UNAVAILABLE` | 0 | `Cause` = `ERROR` |
| Ternyata replay (versi sumber sama, isi sama) | Ya, sebelum transaksi | Hasil diabaikan, baris tidak ditulis ulang | — | — |

Tanggal layanan yang dikirim ke port = tanggal `OccurredAt` menurut WIB (`AppTimezoneOffset`, UTC+7).

### 1.2 Keputusan implementasi yang perlu diketahui

1. **Port Medical Fee yang sebenarnya sudah terpasang di source.** `Program.cs:1951` mengganti port bawaan dengan
   `MedicalFeeDoctorShareResolver` (`BE-MDF-016`, laporan `medical-fee/task/report/backend/BE-MDF-016.md`). Roadmap
   menganggap keadaan produksi masih memakai port bawaan. Itu tidak lagi berlaku: begitu source ini di-build dan
   di-deploy, baris berjasa dari kasir langsung mendapat `DoctorShare` dari aturan Medical Fee. Kriteria 7 tetap
   dibuktikan untuk port bawaan (bagian 4), tetapi lihat risiko pada bagian 6.
2. **Deteksi batas waktu.** Port Medical Fee mematuhi kontrak "tidak melempar": pembatalan diubahnya sendiri menjadi
   `Unavailable`. Karena itu sebab `TIMEOUT` ditetapkan dari token batas waktu Billing, tidak hanya dari
   `OperationCanceledException`. Port ditunggu sampai selesai, tidak ditinggal, karena ia memakai `ApplicationDbContext`
   scoped yang sama dengan Billing. Batas waktu efektif karena port meneruskan token ke setiap kuerinya.
3. **Pembatalan oleh pemanggil** (request HTTP dibatalkan) tidak dicatat sebagai `UNAVAILABLE`.
   `cancellationToken.ThrowIfCancellationRequested()` menghentikan pencatatan seperti perilaku lama.
4. **Jawaban `Resolved` yang tidak sah** (tanpa persentase, di luar 0–100, tanpa id aturan, atau `Guid.Empty`) disimpan
   sebagai `UNAVAILABLE` dengan sebab `ERROR`. Dengan begitu `CK_BilInvoiceItem_DoctorShareResolution`
   (`MEDICAL_FEE` ⇔ id aturan terisi) tidak pernah dilanggar dan baris tetap tersimpan (`INV-MF-1`).
5. **Rumus** memakai pola yang sama dengan `BillingCalculationService.Money` (`decimal.Round(…, 2, AwayFromZero)`),
   ditulis ulang karena `Money` bersifat private. Hasilnya dibatasi nilai kotor yang dibulatkan ke bawah dua desimal, agar
   `CK_BilInvoiceItem_Amounts` (`DoctorShare` ≤ gross) tidak pernah dilanggar.
6. **Konstruktor kompatibel.** Kedua parameter baru opsional dan berada di akhir. Konstruksi manual dengan tujuh
   argumen positional (empat berkas di `Tests/QuilvianSystemBackend.PharmacyTests/`) tetap sah dan berjalan dengan port
   bawaan serta batas waktu 2000 ms. DI menyuntikkan port yang terdaftar dan `IConfiguration`.
7. **Log tambahan yang bukan peristiwa audit:** `BillingInvoice.DoctorShareTimeout` (Warning) dan
   `BillingInvoice.DoctorShareResolveFailed` (Error). Payload-nya hanya `SourceDomain`, `PerformerType`, `CorrelationId`,
   dan batas waktu atau `Outcome`. Tanpa nama pelaksana dan tanpa persentase.
8. **Port juga dipanggil untuk permintaan yang ternyata replay**, karena replay baru diketahui di dalam transaksi.
   Hasilnya diabaikan dan tidak ada peristiwa `DoctorShareUnavailable`. Biayanya paling banyak tiga kueri baca-saja
   Medical Fee per replay berjasa.

## 2. Dampak Kontrak, Database, dan Keamanan

| Aspek | Dampak |
| --- | --- |
| API | Aditif: `doctorShareResolution` pada setiap item respons detail invoice. `null` untuk baris yang tercatat sebelum kolomnya ada. Persentase dan id aturan tidak dibawa |
| Request | Tidak berubah. `doctorShare` pada request tetap diterima, tetapi untuk baris berjasa bertarif tidak dipakai (`BKC-DES-100`) |
| Database | Tanpa migration. Kolom dan constraint sudah ada sejak `BE-BKC-089` (`AddBilInvoiceItemPerformerAndDoctorShareTrace`) |
| Endpoint, permission | Tidak ada yang baru |
| Audit | Peristiwa baru `BillingInvoice.DoctorShareUnavailable` (payload `InvoiceId`, `InvoiceItemId`, `SourceDomain`, `PerformerType`, `Cause`, `CorrelationId`, `ActorUserId`). `NoRule` dan `NOT_APPLICABLE` tanpa peristiwa, sesuai `BIL-PERMISSION-1.7` |
| Konfigurasi | Kunci opsional `BillingDoctorShare:TimeoutMilliseconds`; tidak ditambahkan ke `appsettings`, bawaan 2000 ada di kode |
| Data sensitif | Tidak ada nama pelaksana, `PerformerReferenceId`, atau persentase pada audit maupun log |

## 3. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Area `HealthServices/BillingManagement/Billing`, prefix `Bil` (`ACTIVE`), `TOUCHED LEGACY`. Tanpa entity baru, tanpa repository generik, tanpa akses `ApplicationDbContext` di controller |
| Review diff/scope | Hanya dua berkas source Billing. Port, implementasi Medical Fee, dan `Program.cs` tidak disentuh. Call site `ApplySource` tinggal dua, keduanya sudah membawa hasil port |
| Keseimbangan kurung (skrip statis) | `BillingInvoiceService.cs` `{}` 251/251, `()` 1534/1534, `[]` 39/39; `BillingInvoiceDtos.cs` seimbang |
| Diagnostik IDE | Tidak ada galat atau peringatan yang dilaporkan untuk `BillingInvoiceService.cs`. Ini **bukan** pengganti build karena language server mungkin belum menganalisis berkasnya |
| `dotnet restore` + `dotnet build` | **NOT RUN** — instruksi tetap pemilik: tanpa build otomatis |
| Proses bisnis dan runtime di PostgreSQL dev | **NOT RUN** — butuh build, migration `BE-BKC-089` sudah diterapkan di dev, dan port pengganti sementara (lihat bagian 5) |
| `AUTOMATED TEST` | NOT APPLICABLE — backend tidak memelihara project test otomatis (`rules/backend/TEST_POLICY.md`) |

## 4. Acceptance Criteria

| No | Skenario | Bukti di kode | Status |
| --- | --- | --- | --- |
| 1 | (`BIL-AT-231`) 40% atas Rp 1.000.000 → Rp 400.000, `MEDICAL_FEE`, id aturan tersimpan | `ComputeDoctorShare`: 1.000.000 × 40 / 100 = 400.000,00; batas 1.000.000,00. `ApplySource` menulis id aturan | Terpetakan; runtime NOT RUN |
| 2 | (`BIL-AT-232`..`234`) `Unavailable`, exception, lambat → baris tercatat Rp 0, `UNAVAILABLE`, satu peristiwa audit, transaksi tidak batal | Port dipanggil di baris 2226, sebelum transaksi di baris 2241; ketiga jalur kembali ke `DoctorShareOutcome.Unavailable`; satu panggilan `AuditDoctorShareUnavailableAsync` setelah commit | Terpetakan; runtime NOT RUN |
| 3 | (`BIL-AT-235`) `NoRule` → Rp 0, `NO_RULE`, finalisasi berhasil | `DoctorShareOutcome.NoRule()`; kode finalisasi tidak diubah | Terpetakan; finalisasi NOT RUN |
| 4 | (`BIL-AT-242`) 0,5 × Rp 20.010,01 pada 100% → Rp 10.005,00 | Gross 10.005,005 → dibulatkan 10.005,01 → dibatasi `Round(10.005,005, 2, ToZero)` = 10.005,00 | Terpetakan lewat hitungan; runtime NOT RUN |
| 5 | (`BIL-AT-243`) baris `UNAVAILABLE` diperbarui versi sumber saat port menjawab 40% → nilai terisi | Versi lebih baru memanggil `ApplySource(existingItem, …, doctorShare, …)` yang menulis ulang ketiga kolom | Terpetakan; runtime NOT RUN |
| 6 | (`BIL-AT-247`) check-in MCU berjasa di dalam transaksinya → port tidak dipanggil, `NOT_APPLICABLE` | `if (_dbContext.Database.CurrentTransaction != null) return NotApplicable` sebelum port dipanggil | Terpetakan; runtime NOT RUN |
| 7 | Dengan `NullBillingDoctorShareResolver`, angka tagihan identik dengan sebelum task ini | Baris tidak berjasa memakai `request.DoctorShare` seperti dulu. `IsFeeBearing = true` hanya bisa datang dari jalur kasir (`AddCatalogChargeAsync`, `AddOtherChargeAsync`), dan keduanya selalu mengirim `DoctorShare = 0`. Jembatan klinis, ambulans, dan MCU tidak mengisi `IsFeeBearing`. Dengan port bawaan, baris berjasa tercatat 0 (`UNAVAILABLE`, `NOT_INSTALLED`): angka sama, hanya asal nilainya yang kini tercatat | **Terbukti lewat pembacaan kode**; runtime NOT RUN |
| 8 | (`BIL-AT-240`, `241`) finalisasi tagihan ber-`DoctorShare` Rp 400.000 menerbitkan `BilApHandoff` dengan rumus lama; diskon dokter Rp 100.000 diterima, Rp 500.000 ditolak | `BillingArApHandoffService` (sekitar baris 204) dan kebijakan diskon dokter tidak diubah | Tidak diubah kode; pembuktian runtime NOT RUN |

**Definition of Done:**

- Cakupan 1–7 terpasang ✅.
- Kriteria 1–6 dan 8 terpetakan ke kode, sedangkan runtime NOT RUN. Alasannya: build belum dijalankan dan port pengganti belum dipasang di dev.
- Kriteria 7 terbukti lewat pembacaan kode; pembuktian runtime belum ada.
- `dotnet build` 🟡 NOT RUN.
- Laporan ✅.

## 5. Langkah Uji untuk Pemilik

1. `dotnet restore` dan `dotnet build` pada project aplikasi.
2. Pastikan migration `AddBilInvoiceItemPerformerAndDoctorShareTrace` sudah diterapkan di basis data dev.
3. Kriteria 1–6: pasang sementara implementasi `IBillingDoctorShareResolver` pengganti yang menjawab sesuai skenario
   (40%, `NoRule`, `Unavailable`, melempar exception, dan menunda lebih dari 2 detik sambil menghormati token). Daftarkan
   hanya di lingkungan verifikasi dengan `Replace` setelah baris `Program.cs:1951`, lalu lepas. Port pengganti ini **tidak
   boleh** di-commit dan **tidak boleh** berupa controller, endpoint, atau runner (`TEST_POLICY.md` bagian 2).
   Alternatifnya, pakai `MedicalFeeDoctorShareResolver` asli dengan data kesepakatan dan aturan Medical Fee di dev.
4. Untuk setiap skenario, catat entri katalog berjasa lewat kasir, lalu periksa:
   - `doctorShare` dan `doctorShareResolution` pada respons detail invoice;
   - kolom `DoctorShareSharingRuleId` di `BilInvoiceItem`;
   - log `BillingInvoice.DoctorShareUnavailable`, yang harus muncul tepat satu kali per baris `UNAVAILABLE`.
5. Kriteria 4: entri kuantitas 0,5 dengan harga Rp 20.010,01 dan aturan 100% → `doctorShare` 10.005,00.
6. Kriteria 6: check-in MCU dengan paket berjasa. Kolomnya harus `NOT_APPLICABLE`, dan log Medical Fee tidak mencatat
   pemanggilan.
7. Kriteria 7: jalankan dengan port bawaan, yaitu dengan menonaktifkan sementara baris `Replace` di lingkungan verifikasi.
   Bandingkan angka tagihan dengan sebelum task ini.
8. Kriteria 8: finalisasi tagihan yang memuat `DoctorShare` Rp 400.000, lalu periksa `BilApHandoff` dan persetujuan diskon
   dokter.

## 6. Risiko dan Catatan Terbuka

| Risiko | Keterangan | Pemilik |
| --- | --- | --- |
| **Pembayaran ganda jasa dokter** | `BillingArApHandoffService` menjumlahkan `DoctorShare` seluruh baris aktif dan menerbitkan `BilApHandoff` atas nama dokter kunjungan (`RegPatientEncounter.DoctorId`). Medical Fee juga menghitung jasa dari baris yang sama. Karena `MedicalFeeDoctorShareResolver` sudah terdaftar, setelah build baris berjasa kasir langsung bernilai bukan nol. Utang Billing pun ikut terbit, padahal penegasan `BKC-DEC-173` (`MdfFinanceHandoff` satu-satunya sumber utang jasa) belum ada. Selain itu, penerimanya dokter kunjungan, bukan pelaksana baris. Perilaku ini sengaja tidak diubah (kriteria 8) | Pemilik Medical Fee dan Finance |
| Jalur pencatatan bersama | Kesalahan pada `UpsertChargeAsync` berdampak ke seluruh charge. Mitigasi: baris tidak berjasa tidak memanggil port, dan setiap kegagalan port berakhir di `UNAVAILABLE` tanpa membatalkan transaksi | Backend Engineering |
| Latensi | Setiap baris berjasa bertarif menambah paling banyak tiga kueri baca-saja Medical Fee sebelum transaksi, dibatasi 2 detik | Backend Engineering |
| Kalimat roadmap usang | Pengantar gelombang Revisi 2.4 menyebut perilaku angka sama "sampai Medical Fee memasang implementasinya". Implementasinya kini sudah terpasang di source. Kalimat itu bukan wewenang laporan ini untuk diubah | Pemilik roadmap |

## 7. Task Berikutnya

- Build dan verifikasi runtime `BE-BKC-091`, `BE-BKC-092`, dan `BE-BKC-093` sekaligus, karena ketiganya berbagi working
  tree yang sama.
- `FE-BKC-049` dapat membaca `doctorShareResolution` setelah build backend.
- Keputusan `BKC-DEC-173` sebelum fitur ini dipakai di produksi.

Tidak ada stage, commit, push, migration, atau eksekusi basis data yang dilakukan.
