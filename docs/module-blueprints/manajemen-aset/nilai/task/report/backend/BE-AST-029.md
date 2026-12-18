# Laporan Perubahan Backend — `BE-AST-029`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-029` |
| Judul | Pengirim kejadian ke Akuntansi, bawaan mati |
| Slice | `NLI-S2` (gelombang `MVP-4`) |
| Roadmap | `nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-029` |
| Trace | `AST-DEC-015`, `038`; `AST-DES-034`; `contracts/api-contract.md` 2.8; `contracts/state-transition-matrix.md` §5; `contracts/integration-contract.md` §2; `testing/acceptance-test-matrix.md` `AT-NLI-11`, `12`, `38`, `39` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`). Kepala berkas kontrak masih tertulis `draft`; sama dengan task sebelumnya, manifest yang berlaku |
| Dependency | `BE-AST-027` 🟡 (yang dipakai di sini sudah terbukti: tabel `AstAccountingOutbox`, `AssetAccountingEventService`, baris `Held` dari proses November 2026) |
| Klasifikasi | `STANDARD` — tanpa migration; uji runtime menulis permanen ke DB dev atas persetujuan Rizki (bagian 3.5) |
| Task mode | `BACKEND` — Rizki 17 Des 2026 menyetujui urutan `BE-AST-029` → `BE-AST-030` → `FE-AST-023` ("lanjut saya setuju dengan rekomendasi anda") |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{Services,Controllers,DTOs}/`; `AssetManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Dikerjakan di atas `b12c4ad6` (branch `rizkiG`); **belum di-commit** |
| Tanggal | 17 Desember 2026 |
| Status | ✅ SELESAI 17 Desember 2026 — keempat kriteria teruji runtime pada DLL 10:36:02 WIB: fase 0 mati **12/12**, fase a gagal dan coba ulang **11/11**, fase b Akuntansi asli **11/11**, fase c kembali mati **5/5** (total 39/39). QBE Strict 8 berkas `PASS`. Tanpa migration |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AssetManagement` / `Valuation` |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset`, prefix `Ast`, `ACTIVE` |
| Keberlakuan | `NEW CODE` — semua berkas yang disentuh adalah kode modul ini sendiri (`BE-AST-015`, `027`, `031`) |
| QBE yang berlaku | `QBE-SVC-*`, `QBE-API-*`, `QBE-PERM-*` (resource `AssetAccountingOutbox` `Read`, `Retry`), `QBE-NAM-001`, `002`, `QBE-MOD-001..003` |
| Tidak berlaku | `QBE-DB-*` dan `QBE-ENT-*` — tanpa migration, tanpa entity baru |

---

## 1. Masalah yang diselesaikan

Proses penyusutan, persetujuan perubahan nilai, dan aset hibah sudah menulis kejadian ke kotak keluar
`AstAccountingOutbox` (`BE-AST-015`, `027`, `028`), tetapi belum ada yang mengirimnya ke Akuntansi. Kejadian
menumpuk berstatus `Held`.

Task ini membuat pengirimnya (`AST-DES-034`). Syarat dari Rizki sebagai pemilik Aset dan Akuntansi:

- bawaannya mati, dan nyala per kode kejadian (`AST-DEC-038`);
- kejadian tidak boleh tercatat dua kali di Akuntansi;
- kiriman yang gagal dapat dicoba ulang oleh Kepala Akuntansi;
- kredensial tidak boleh bocor ke data maupun log.

---

## 2. Perubahan yang dikerjakan

### 2.1 Berkas

| Berkas | Perubahan |
| --- | --- |
| `Valuation/Services/AssetAccountingDispatchWorker.cs` | Baru (528 baris). `AssetAccountingPayload` membentuk pesan, membaca jawaban, dan menyaring galat. `AssetAccountingDispatchWorker` (`BackgroundService`) adalah pengirimnya |
| `Valuation/Services/AssetAccountingOutboxService.cs` | Baru (298 baris) — metadata, ringkasan per kode, daftar kotak keluar, coba ulang |
| `Valuation/Controllers/AssetAccountingOutboxController.cs` | Baru — `GET filters/metadata`, `GET summary`, `GET /`, `POST {id}/retry` |
| `Valuation/DTOs/AssetAccountingOutboxDtos.cs` | Baru — `AccountingOutboxPagedQuery`, `AccountingOutboxItemResponse`, ringkasan per kode |
| `Valuation/Services/AssetAccountingEventService.cs` | `AssetAccountingDispatchOptions`: + `Enabled`, `PollIntervalSeconds`, `BatchSize`, `MaxAttempts`, `HttpTimeoutSeconds`, `BaseUrl`, `AccessToken`, dan penentu kode yang dinyalakan. `ResolveInitialStatus` → `Pending` hanya bila pengirim nyala **dan** kodenya terdaftar |
| `Valuation/Services/AssetValuationRules.cs` | + `AST-VAL-NLI-050`, pesan "Kiriman ke Akuntansi tidak ditemukan.", label status kiriman, jenis kejadian, dan jenis dokumen sumber |
| `Valuation/Services/AssetBookService.cs` | `AssetDocumentType` `private` → `public` (dipakai label dokumen sumber) |
| `AssetManagementServiceCollectionExtensions.cs` | + `AssetAccountingOutboxService` dan `AddHostedService<AssetAccountingDispatchWorker>()` |

Tanpa baris komentar. `Program.cs` tidak disentuh. Tanpa migration. `git diff --stat`: 4 berkas diubah (+68/−2) dan
4 berkas baru.

### 2.2 Aturan di source

| Aturan | Source |
| --- | --- |
| `Enabled` bawaan `false`: pekerja berhenti saat mulai dan mencatat "Nol baris dikirim", sebelum `HttpClient` dibuat | `ExecuteAsync` |
| Pekerja hanya jalan pada `Runtime:Role` `All` atau `Worker`, butuh `BaseUrl` http/https, dan berhenti bila daftar kode kosong | `ExecuteAsync`, `TryResolveEndpoint` |
| Kode "dinyalakan" = `Enabled` dan kodenya ada di `EnabledEventCodes` serta dikenal modul. Baris baru berkode lain ditulis `Held` | `AssetAccountingDispatchOptions.IsDispatching`, `ResolveInitialStatus` |
| Tiap siklus: baris `Held` berkode yang dinyalakan dilepas menjadi `Pending`, lalu paling banyak `BatchSize` baris `Pending` dikirim urut waktu dicatat | `RunCycleAsync` |
| Satu baris = satu scope, satu transaksi, satu percobaan; baris dikunci `FOR UPDATE SKIP LOCKED` dan statusnya dibaca ulang; kegagalan satu baris tidak menghentikan siklus | `DispatchOneAsync` |
| `Held` tidak pernah menambah `AttemptCount` dan tidak pernah menjadi `Failed` | `RunCycleAsync` hanya mengirim `Pending` |
| Jawaban 200/201 → `Acknowledged`, `AccountingEventId` dari `data.accountingEventId`, `LastError` dikosongkan | `DispatchOneAsync`, `ReadAccountingEventId` |
| Jawaban lain atau galat jaringan → `AttemptCount`+1, `LastAttemptAt`, `LastError`; percobaan ke-`MaxAttempts` (bawaan 5) → `Failed`. Baris yang percobaannya sudah di batas ditandai `Failed` tanpa dikirim | `DispatchOneAsync` |
| `LastError` = `HTTP {kode}: {pesan Akuntansi}` atau `{jenis galat}: {pesan}`; tidak pernah memuat isi pesan yang dikirim; token konfigurasi, pola `Bearer …`, dan pola JWT disamarkan `***`; paling panjang 1.000 karakter | `SendAsync`, `AssetAccountingPayload.Sanitize` |
| Pesan ke `POST {BaseUrl}/api/v1/corporate/accounting/accounting-events` dengan `Authorization: Bearer {AccessToken}`; 12 isian wajib kontrak Akuntansi + `Components` dan `SubledgerBalance` bila ada | `AssetAccountingPayload.Build` |
| `EventNumber` = `AST-EVT-{Id}` (tetap di setiap percobaan); `SourceModule` `AssetManagement`; `LegalEntityId` dari pengaturan modul; `CorrelationId` = id baris; `CausationId` = id dokumen sumber; `EventOccurredAt` = waktu baris dicatat | `AssetAccountingPayload.Build` |
| Coba ulang hanya untuk `Failed`, selain itu 409 `AST-VAL-NLI-050`; id tidak ada → 404 `AST-NLI-NOT-FOUND`; baris dikunci `FOR UPDATE`; `AttemptCount` direset 0 | `AssetAccountingOutboxService.RetryAsync` |
| Log pekerja dan audit hanya memuat id baris, kode kejadian, nomor percobaan, kode HTTP, dan status — tanpa nominal, komponen, atau saldo. Setiap percobaan dan setiap coba ulang menjadi baris audit `AssetAccountingOutbox.Dispatch` / `.Retry` | `DispatchOneAsync`, `RetryAsync` |

### 2.3 Hak akses

| Endpoint | `AccessController` | `AccessAction` | `AccessPermission` |
| --- | --- | --- | --- |
| `filters/metadata`, `summary`, `GET /` | `CORPORATE_ASSET_MANAGEMENT_VALUATION` · "Accounting Outbox", `ControllerName = "AssetAccountingOutbox"`, `SortOrder = 7` | `Read` "Read Accounting Outbox" `AccessTypes.Read` | `AssetAccountingOutbox`, `Read` |
| `POST {id}/retry` | sama | `Retry` "Retry Accounting Outbox" `AccessTypes.Update` | `AssetAccountingOutbox`, `Retry` |

Tanpa `IsInRole`, nama peran, atau `UserType`. Matriks izin memberi `Read` kepada kolom 1 dan Kepala Akuntansi, serta
`Retry` kepada Kepala Akuntansi. Pemberiannya dilakukan admin di layar Akses Role. Field `canRetry` pada tiap baris
bernilai benar hanya bila baris `Failed` dan pengguna punya izin `Retry`.

### 2.4 Opsi konfigurasi `AssetManagement:AccountingDispatch`

| Kunci | Bawaan | Catatan |
| --- | --- | --- |
| `Enabled` | `false` | Lapis 1 |
| `EnabledEventCodes` | kosong | Lapis 2; kode di luar enam kode modul diabaikan |
| `BaseUrl` | kosong | Alamat backend tempat Akuntansi berjalan; jalur penerima tetap |
| `AccessToken` | kosong | Token akun layanan berizin `AccountingEvent : Receive` (`DEP-AST-04`); dari user-secrets/variabel lingkungan, tidak di `appsettings` |
| `PollIntervalSeconds` | 60 | Paling kecil 10 |
| `BatchSize` | 50 | |
| `MaxAttempts` | 5 | Kontrak integrasi §2 |
| `HttpTimeoutSeconds` | 30 | Paling kecil 5 |

Opsi dibaca saat aplikasi mulai, jadi perubahan perlu restart. Nilai konfigurasi uji tidak dicatat di dokumen ini.

### 2.5 Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| + `GET accounting-outbox/filters/metadata` dan `GET accounting-outbox/summary` (jumlah per status dan per kode, `dispatchEnabled`, `maxAttempts`, kode yang dinyalakan) | Pola layar daftar modul aset; `FE-AST-023` butuh menampilkan "Ditahan" untuk kode yang belum dinyalakan |
| Daftar: + `search`, `sourceDocumentId`, `sortDirection`; halaman memakai `pageNumber` (kontrak menyebut `page`) | Sama dengan endpoint daftar lain di modul; `sourceDocumentId` untuk status kirim per proses penyusutan |
| `AccountingOutboxItemResponse` memuat label Indonesia, nomor dokumen sumber, pusat biaya, komponen, saldo subledger, `eventNumber`, `isCodeDispatching`, `canRetry` | Kebutuhan layar; nominal tetap terbatas pada pemegang `AssetAccountingOutbox : Read` |
| Coba ulang baris yang kodenya sudah tidak dinyalakan → `Held`, bukan `Pending` | State §5 mendefinisikan `Held` = kode belum dinyalakan. Diperiksa lewat kode saja, tidak lewat runtime |
| `ResolveInitialStatus` mensyaratkan `Enabled` | `AT-NLI-11`: pengiriman dimatikan → baris `Held` |
| Riwayat setiap percobaan disimpan di log audit, bukan di tabel percobaan | Matriks audit §3 menuntut "setiap percobaan dan galat". Model `BE-AST-027` hanya punya `LastError`, dan tabel percobaan butuh migration. Audit memuat nomor percobaan dan galatnya |
| Isian tambahan `CostCenterId`, `DocumentDate`, `SourceDocumentType`, `SourceDocumentId` lewat `AdditionalFields` Akuntansi | Pusat biaya belum dipakai Akuntansi (`DEP-AST-01`); isian tersimpan di `RawPayload` tanpa penanda data pasien |
| Nama opsi `BaseUrl` (bukan URL penuh) dan `AccessToken` | Arsitektur 5.6 menyebut `BaseUrl` dan "kredensial"; Finance memakai nama lain untuk hal yang sama |

---

## 3. Verifikasi

Skrip dan keluaran uji: `QuilvianSystemFrontendDev/test-with-agy/asset-management/be-ast-029-20261217/` (tidak masuk
git). Login memakai sandi dari env `QUILVIAN_*`; node dijalankan lewat `jalankan.ps1`. SQL hanya `SELECT` dengan
`default_transaction_read_only=on`.

### 3.1 Statis dan build

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE `-Mode Strict` 8 berkas task | `Files evaluated: 8`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `PASS` | `PASS` |
| Baris komentar baru | 0 — di source dan skrip uji | `PASS` |
| Build untuk uji | Dijalankan Rizki: DLL 10:36:02 WIB, sesudah suntingan BE terakhir 10:17:15; proses API mulai 10:36:22 dan tiga kali restart sesudahnya tanpa build (10:39:28, 10:53:12, 11:06:41). Jumlah warning tidak dilaporkan | `PASS` |

### 3.2 Cara uji

Rizki memilih "uji penuh di DB dev". Pengirim dinyalakan sementara lewat user-secrets (tidak masuk git) untuk satu
kode, `AST-PENURUNAN-NILAI`. Kode itu hanya punya satu baris, pengajuan `AST-NLI-000003`.

| Fase | Konfigurasi | Waktu (WIB) | Hasil |
| --- | --- | --- | --- |
| 0 | Bawaan (mati) | 10:37:04–10:37:08 | **12/12** |
| a | Nyala, satu kode, `BaseUrl` ke port tertutup `127.0.0.1:9`, jeda 10 s | 10:44:13–10:45:06 | **11/11** |
| b | Sama, `BaseUrl` `https://localhost:7184` (Akuntansi asli), token superadmin 60 menit | 11:04:01–11:04:15 | **11/11** |
| c | Kunci dihapus, kembali bawaan | 11:07:47–11:07:48 | **5/5** |

Sertifikat HTTPS dev di PC ini belum dipercaya Windows. Port HTTP 5107 dialihkan ke HTTPS dan pengalihannya membuang
header `Authorization`. Atas permintaan Rizki, agent menjalankan `dotnet dev-certs https --trust` dan Rizki menyetujui
dialog Windows ("Successfully trusted the existing HTTPS certificate."). Di server sungguhan, alamat Akuntansi memakai
sertifikat resmi.

### 3.3 Hasil per fase

| Kelompok | Hasil |
| --- | --- |
| `T01`–`T02` metadata, ringkasan | 4 status berlabel Indonesia, 6 jenis kejadian; `dispatchEnabled` `false`, 5 `Held`, tidak ada kode dinyalakan |
| `T03`–`T06` daftar | 5 baris `Held`, percobaan 0, tanpa waktu kirim, galat, dan `AccountingEventId`. Nomor `AST-EVT-{32 heksa}` = id baris. Dokumen sumber terisi: "Penyusutan November 2026", `AST-NLI-000003`, `AST-ALKMED-000003`. Penyusutan membawa pusat biaya dan komponen |
| `T07` saringan | Status, jenis, dokumen sumber (proses November → 3), cari nomor pengajuan → 1, halaman 2 dari 3 |
| `T08`–`T09` | Coba ulang baris `Held` → 409 `AST-VAL-NLI-050` "Hanya kiriman yang gagal yang dapat dicoba ulang.", baris tidak berubah. Id tidak ada → 404 `AST-NLI-NOT-FOUND` |
| `T10` hak akses | Akun "Uji Penyetuju Aset" (Logistik × Staff Logistik) → 403 untuk metadata, ringkasan, daftar, dan coba ulang |
| `0-START` | Log: "Pengirim kejadian Aset ke Akuntansi dinonaktifkan … Nol baris dikirim." |
| `A01` | `dispatchEnabled` `true`, hanya `AST-PENURUNAN-NILAI` dinyalakan; log "1 kiriman Aset Ditahan dilepas menjadi Menunggu Kirim" |
| `A02`–`A03` | Percobaan 1–4 tetap `Pending`, percobaan ke-5 → `Failed`; audit mencatat kelima percobaan berselang 10 s, tanpa nominal |
| `A04` | `LastError` = "HttpRequestException: No connection could be made because the target machine actively refused it. (127.0.0.1:9)" |
| `A06` | 4 baris berkode lain tetap `Held`, percobaan 0, walaupun pengirim nyala |
| `A07`–`A09` | Coba ulang → 200 `Pending`, percobaan direset 0, pesan "Kiriman dikembalikan ke antrean pengiriman ke Akuntansi.", audit "percobaan direset dari 5 ke 0". Coba ulang kedua → 409. Pekerja mencoba lagi dari 1 sampai `Failed` di 5 |
| `B01`–`B02` | Baris `Failed` dari fase a dicoba ulang → `Pending` |
| `B03`–`B04a` | Percobaan 1 → Akuntansi 422 "Kejadian AST-EVT-F1E0… diterima tetapi ditahan (EVENT_TYPE_NOT_REGISTERED)…", karena jenis kejadian Aset belum terdaftar (`DEP-AST-02`). Percobaan 2 → 200 → `Acknowledged`, `AccountingEventId` `7003bbbd-59cb-498c-9d73-7ac2d0ebc819`, `LastError` kosong |
| `B05` | Kejadian di Akuntansi: nomor, `SourceModule` `AssetManagement`, kode, ID transaksi sumber, versi, jumlah, `IDR`, komponen `MBL` sama dengan kiriman; status Tertahan `EVENT_TYPE_NOT_REGISTERED` |
| `B06` `AT-NLI-39` | Dua kali kirim, Akuntansi menyimpan **satu** kejadian (API dan SQL baca-saja) |
| `B07`–`B08` | 4 baris lain tetap `Held`; coba ulang baris `Acknowledged` → 409 |
| `C01`–`C03` | `dispatchEnabled` `false`; baris uji tetap `Acknowledged`; 4 baris lain `Held`; log "dinonaktifkan" |
| `*-LOG` | Setiap fase: log pengirim dan audit kotak keluar tanpa token |

### 3.4 Bukti DB (baca-saja)

`cek-db-sesudah-c.txt` (11:07 WIB):

- `AstAccountingOutbox`:
  - `AST-PENURUNAN-NILAI` 1 baris status 3, `AttemptCount` 2, `AccountingEventId` `7003bbbd…`, `LastError` kosong;
  - `AST-PENYUSUTAN` 3 baris dan `AST-PEROLEHAN-HIBAH` 1 baris tetap status 2, percobaan 0.
- `AccAccountingEvent` `SourceModule = AssetManagement`: tepat 1 baris `AST-EVT-F1E0AC5ECA5B4812A3549CDB08439ACD`, status 2 (Tertahan), sumber `IMP:2fb5bd8e-…`.

### 3.5 Data yang ditulis

| Data | Isi | Dasar |
| --- | --- | --- |
| `AstAccountingOutbox` | Baris `f1e0ac5e-…` (`AST-PENURUNAN-NILAI`, `AST-NLI-000003`) dari `Held` menjadi `Acknowledged` | Pilihan Rizki "uji penuh di DB dev" |
| `AccAccountingEvent` | 1 kejadian Tertahan dari `AssetManagement`, beserta catatan percobaannya di sisi Akuntansi | Sama |
| User-secrets | Kunci `AssetManagement:AccountingDispatch:*` ditambah lalu dihapus; isi akhir sama persis dengan cadangan (11/11 kunci); cadangan dihapus | Sama |
| Sertifikat dev | Ditambahkan ke Root CurrentUser lewat `dotnet dev-certs https --trust` | Permintaan Rizki |

Tanpa SQL tulis dan tanpa perubahan role-access. Agent tidak menjalankan `dotnet build`, `dotnet run`, `dotnet ef`, atau
migration.

### 3.6 Cakupan skenario uji kartu

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-11` pengiriman dimatikan → `Held`, percobaan 0 | `PASS` — `T02`, `T03`, `C01`–`C03` |
| `AT-NLI-12` dinyalakan, Akuntansi 201 → `Acknowledged`, `AccountingEventId` terisi | `PASS` dengan catatan. Akuntansi asli menjawab 422 lalu 200 (kiriman ulang), bukan 201, karena jenis kejadian belum terdaftar (`DEP-AST-02`). Cabang 200 dan 201 satu kode yang sama (`B03`) |
| `AT-NLI-38` 422 lima kali → `Failed`; coba ulang → `Pending` | `PASS` dengan catatan. Gagal lima kali diuji lewat port tertutup (`A02`). Jawaban 422 terbukti dihitung sebagai percobaan gagal (`B04`). Akuntansi asli tidak menjawab 422 lima kali: kiriman ulang kejadian yang sudah diterima dibalas 200. Coba ulang → `Pending` (`A07`, `B02`) |
| `AT-NLI-39` baris yang sama dikirim dua kali → satu kejadian | `PASS` — `B06` |
| `V-BE` | `PASS` — QBE, build, runtime 39/39 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

---

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
|---|---|---|---|
| 1. `Enabled=false` bawaan; nol HTTP saat mati | `AssetAccountingDispatchOptions.Enabled`; `ExecuteAsync` kembali sebelum `HttpClient` dibuat | `0-START`, `C-START`; Akuntansi 0 kejadian `AssetManagement` sebelum fase b (`cek-db-awal.txt`) | ✅ |
| 2. Kode di luar `EnabledEventCodes` tetap `Held` tanpa menambah percobaan | `IsDispatching`, `RunCycleAsync` | `A06`, `B07` (pengirim nyala, 4 baris tetap `Held` percobaan 0) | ✅ |
| 3. 200/201 → `Acknowledged`; gagal ke-`MaxAttempts` → `Failed`; coba ulang manual | `DispatchOneAsync`, `RetryAsync` | `A02`, `A07`–`A09`, `B02`–`B04a` | ✅ |
| 4. `LastError` tanpa kredensial dan tanpa payload | `SendAsync`, `Sanitize` | `A04`, `B04`; `*-LOG` | ✅ |

| DoD | Status |
|---|---|
| `V-BE` QBE | Terpenuhi (8 berkas `PASS`) |
| `V-BE` build dan uji | Terpenuhi — DLL 10:36:02, runtime 39/39 |
| Laporan, roadmap, traceability | Ditulis 17 Des |
| Commit | Belum — menunggu perintah Rizki |

---

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Belum teruji runtime | (1) Penyamaran token di `LastError`: jalur galat uji tidak memuat token, jadi penyamaran hanya diperiksa lewat kode. (2) Coba ulang baris yang kodenya sudah dimatikan → `Held`. (3) `Runtime:Role` selain `All`/`Worker`. (4) Batas waktu jawaban. (5) Siklus yang memuat lebih dari satu baris |
| Perilaku yang perlu diketahui | (1) Selama `DEP-AST-02` belum ada, setiap kejadian Aset dijawab 422 lalu 200 di siklus berikutnya. Di Aset statusnya `Acknowledged`, di Akuntansi kejadiannya Tertahan sampai jenis kejadian dan aturan postingnya didaftarkan. (2) Kejadian Tertahan dari uji ini (penurunan nilai `AST-NLI-000003`) dapat diproses Akuntansi menjadi jurnal di DB dev begitu `AST-PENURUNAN-NILAI` didaftarkan |
| Risiko tersisa | (1) `AccessToken` uji adalah JWT superadmin 60 menit. Penyalaan sungguhan butuh akun layanan berizin `AccountingEvent : Receive` dengan token yang tidak cepat kedaluwarsa (`DEP-AST-04`, `BE-AST-032`). (2) Transaksi baris tetap terbuka selama panggilan HTTP (pola Finance), paling lama `HttpTimeoutSeconds`. (3) `SourceTransactionId` Aset boleh sampai 150 karakter, Akuntansi menerima 100. Data saat ini paling panjang 83; yang lebih panjang akan `Failed` dengan 400. (4) Jumlah warning build tidak tercatat |
| Kosmetik | Pesan audit untuk jawaban 422 berisi titik ganda ("…memproses ulang.. Status"), karena pesan Akuntansi sudah diakhiri titik. Tidak mengubah data; tidak diperbaiki agar DLL yang diuji sama dengan source |
| Perubahan sampingan | `AssetBookService.AssetDocumentType` menjadi `public`; tidak ada yang lain |
| Interupsi | (1) Fase 0 pertama gagal sambung karena API masih memuat model EF; diulang sesudah port 7184 terbuka. (2) Fase b menunggu sertifikat dev dipercaya; percobaan pertama Rizki gagal di dialog Windows, lalu agent menjalankan perintahnya dan Rizki menyetujui dialog |

`git status --short` backend di akhir task:

```text
 M Areas/Corporate/AssetManagement/AssetManagementServiceCollectionExtensions.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetAccountingEventService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetBookService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationRules.cs
?? Areas/Corporate/AssetManagement/Valuation/Controllers/AssetAccountingOutboxController.cs
?? Areas/Corporate/AssetManagement/Valuation/DTOs/AssetAccountingOutboxDtos.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetAccountingDispatchWorker.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetAccountingOutboxService.cs
```

Ditambah dokumen: laporan ini, roadmap BE nilai, dan traceability.

---

## 6. Langkah berikutnya

1. Rizki: commit dan push bila sudah sesuai.
2. `BE-AST-030` — saldo subledger dan rekonsiliasi. Kejadiannya akan memakai pengirim ini; `SubledgerJson` wajib berbentuk `{ AccountingPeriodCode, ControlAccountCode }`.
3. `FE-AST-023` — layar rekonsiliasi dan kotak keluar memakai endpoint 2.8 dari task ini.
4. `BE-AST-032` ⛔ `GATE-AST-ACC`: akun layanan pengirim (`DEP-AST-04`) dan pendaftaran jenis kejadian (`DEP-AST-02`) sebelum penyalaan.
