# Laporan Perubahan Backend — `BE-CRM-111`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-111` |
| Judul | Alur koordinasi pengaduan |
| Slice | `MVP-5`, `EPIC CRM-15` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-111` |
| Trace | `FR-CRM-152`, `153`, `155` s.d. `158`, `164`, `166`; `CRM-DEC-059`, `060`, `068`, `075`; `G-04`; `INV-CRM-07`, `08`, `09`, `11`; `VAL-17`, `VAL-39` s.d. `44`; `AT-86`, `87`, `119` s.d. `121`, `131` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Service Complaint"; validasi `v4`; state `v3` pengaduan; `02-backend-architecture.md` 25.1; matriks izin dan audit `v3` (baris 154, 156) |
| Dependency | `BE-CRM-110` ✅ |
| Klasifikasi | `MEDIUM`: sepuluh endpoint perintah baru, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/ServiceComplaint/` (Controllers, Services, DTOs), `Shared/DTOs/RowVersionRequest.cs`, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit (termasuk `BE-CRM-100` s.d. `110`) |
| Tanggal | 2026-12-16 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-111" (2026-12-16) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `ServiceComplaint` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` |
| QBE ID yang berlaku | `QBE-SVC-001` (controller tipis, logika di service), `QBE-API-001` (`ApiResponse`, 400/404/409), `QBE-PERM-001` (`[AccessController]`/`[AccessAction]`/`[AccessPermission]` per endpoint), larangan generic repository |
| QBE ID tidak berlaku | Entity, configuration, migration, kode bisnis baru: tidak ada |
| Drift SHA | BE `120cceed` = SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu. Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Sesudah dicatat (`BE-CRM-110`), pengaduan belum bisa diproses. Petugas CRM belum dapat menaikkan tingkat, meneruskan ke unit, membetulkan unit yang salah, meninjau jawaban unit, mencatat tanggapan awal dan penyampaian hasil, atau menutup pengaduan.

Aturan yang harus dijaga:

- Target selesai tidak boleh di-reset saat tingkat naik (`INV-CRM-07`).
- Pengaduan bernama tidak boleh ditutup sebelum hasil disampaikan ke pelapor (`CRM-DEC-060`).
- Status Selesai bersifat akhir (`CRM-DEC-075`).
- Dua petugas yang mengubah pengaduan yang sama tidak boleh saling menimpa (`FR-CRM-166`).

## 2. Proses bisnis

1. **Diterima.** Petugas boleh:
   - mengubah tingkat dengan alasan;
   - mencatat tanggapan awal (sekali);
   - mengoreksi uraian, kategori, waktu, atau lokasi kejadian dengan alasan;
   - menutupnya sebagai duplikat dari pengaduan lain.
2. **Teruskan** ke satu departemen aktif. Status menjadi Diteruskan.
3. **Alihkan unit**, bila unitnya salah. Hanya boleh selama unit belum menjawab, dan wajib beralasan. Target tidak berubah.
4. **Jawaban unit** (dikirim lewat `BE-CRM-112`) membuat status menjadi Dijawab. Petugas lalu memilih salah satu:
   - *Terima*: jawaban Diterima, status tetap Dijawab;
   - *Kembalikan* dengan alasan: jawaban Dikembalikan dan tetap tersimpan, status kembali Diteruskan ke unit yang sama.
5. **Sampaikan hasil** ke pelapor bernama: catat cara (telepon, WA, email, surat, tatap muka) dan waktunya. Pelapor anonim tidak punya langkah ini.
6. **Tutup.** Hanya dari Dijawab dengan jawaban Diterima, ditambah:
   - pelapor bernama: penyampaian hasil sudah tercatat;
   - pelapor anonim: keterangan penutupan wajib diisi.

   Status menjadi Selesai (Diselesaikan) dan tidak bisa diubah lagi. Keluhan berikutnya dicatat sebagai pengaduan lanjutan (`parentComplaintId`, `BE-CRM-110`).

Setiap perintah:

- membawa `expectedRowVersion` dari detail terakhir;
- menulis riwayat (kecuali terima jawaban, yang tercatat di baris jawaban);
- memperbarui `rowVersion`;
- mengembalikan detail terbaru.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` baris 267–278.
- `validation-matrix.md`: `VAL-17`, `VAL-35`, `VAL-37`, `VAL-38`, dan `VAL-39` s.d. `44`.
- `state-transition-matrix.md` `v3` pengaduan.
- Matriks izin baris 154–156 dan aturan audit revisi 2.
- `02-backend-architecture.md` 23.1, 24.6, dan 25.1.
- Kamus data `CrmServiceComplaint`, `CrmServiceComplaintEvent`, dan `CrmServiceComplaintResponse`.
- Keputusan dan acceptance: `CRM-DEC-060`, `068`, `075`; `G-04`; `AC-P6-06`, `AC-P6-19`; matriks uji `AT-86`, `87`, `119`–`121`, `131`.
- `CrmServiceComplaintService`/`QueryService` dari `BE-CRM-110`, dan konfigurasi `RowVersion` sebagai token konkurensi (`BE-CRM-101`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `ServiceComplaint/Services/CrmServiceComplaintService.Coordination.cs` (baru) | Sepuluh perintah. Penjaga bersama: 404 → `VAL-42` → `VAL-17`, `RowVersion` baru, riwayat, simpan dengan `DbUpdateConcurrencyException` → `VAL-17` 409, audit tanpa data sensitif |
| `ServiceComplaint/Services/CrmServiceComplaintService.cs` | Menjadi `partial`; keterangan kelas |
| `ServiceComplaint/Controllers/CrmServiceComplaintsController.cs` | Sepuluh aksi. `AccessAction "Update"` (SortOrder 3) dengan `CrmServiceComplaint : Update`; `AccessAction "Close"` (SortOrder 4) dengan `CrmServiceComplaint : Close` |
| `ServiceComplaint/DTOs/CrmServiceComplaintDtos.cs` | Sembilan request perintah (dasar `CrmComplaintCommandRequest` berisi `ExpectedRowVersion`); `PreviousContent` pada baris riwayat; `ResultConveyMethods` pada pilihan formulir |
| `ServiceComplaint/Services/CrmServiceComplaintQueryService.cs` | Memetakan `PreviousContent` dan pilihan cara penyampaian hasil |
| `ServiceComplaint/Services/CrmServiceComplaintLabels.cs` | Label cara penyampaian hasil |
| `Shared/DTOs/RowVersionRequest.cs` (baru) | `RowVersionRequest` (kontrak `v4`), di `Shared` karena juga dipakai Survei, Pengingat, dan Kampanye |
| `Tests/QuilvianSystemBackend.CrmTests/Be111ComplaintCoordinationTests.cs` (baru) | 15 uji |
| `Tests/QuilvianSystemBackend.CrmTests/Be110ServiceComplaintTests.cs` | Uji izin dibatasi ke 7 endpoint baca/catat; validator registri kini menghitung 17 endpoint pengaduan |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-111` ✅ |
| `task/report/backend/BE-CRM-111.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API.** Sepuluh endpoint kontrak `v4` tersedia. `POST /{id}/suspected-incident` dan `/incident-reference` tetap milik `BE-CRM-113`, sesuai kartu roadmap.
- **Database.** Tidak ada perubahan skema. Endpoint memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`), yang **belum diterapkan**.
- **Konkurensi (`AT-131`).** Dua lapis:
  1. pembandingan `expectedRowVersion` sebelum mengubah;
  2. token `RowVersion` pada `UPDATE`, untuk dua permintaan yang membaca versi sama sebelum salah satunya menyimpan.

  Keduanya menjawab 409 `VAL-17`. Bila terjadi tabrakan, riwayat dan jawaban unit ikut batal, karena tersimpan dalam `SaveChanges` yang sama.
- **Audit.** Pesan hanya memuat nomor, id, departemen, tingkat, status dari-ke, dan waktu WIB. Tidak ada uraian, alasan, catatan tanggapan, catatan penyampaian, keterangan penutupan, maupun identitas pelapor.
- **Data sensitif di respons.** `previousContent` (uraian lama, kolom sensitif) tampil di detail bagi pemegang `Read`, sama seperti uraian terkini.

## 4. Dokumentasi endpoint

Base path: `api/v1/corporate/customer-relationship-management/service-complaints`. Semua menjawab 200 `ApiResponse<CrmComplaintDetailResponse>`.

| Method | Path | Izin | Masukan | Galat |
| --- | --- | --- | --- | --- |
| `PUT` | `/{id}/content` | `Update` | `CorrectCrmComplaintContentRequest`: `description`, `categoryId`, `incidentAt?`, `incidentLocation?`, `reason` | 400 (`VAL-35`, `37`, `38`, `44`, `VAL-NOCHANGE`), 404, 409 |
| `POST` | `/{id}/level` | `Update` | `ChangeCrmComplaintLevelRequest`: `level`, `reason` | 400 (`VAL-44`, `VAL-ENUM`, `VAL-NOCHANGE`), 404, 409 (`VAL-40`) |
| `POST` | `/{id}/forward` | `Update` | `ForwardCrmComplaintRequest`: `departmentId` | 400 (`VAL-DEPARTMENT`), 404, 409 |
| `POST` | `/{id}/reassign` | `Update` | `ReassignCrmComplaintRequest`: `departmentId`, `reason` | 400 (`VAL-44`, `VAL-DEPARTMENT`, `VAL-NOCHANGE`), 404, 409 (`VAL-43`) |
| `POST` | `/{id}/responses/{responseId}/accept` | `Update` | `RowVersionRequest` | 404, 409 |
| `POST` | `/{id}/responses/{responseId}/return` | `Update` | `ReturnCrmComplaintResponseRequest`: `reason` | 400 (`VAL-44`), 404, 409 |
| `POST` | `/{id}/initial-response` | `Update` | `RecordCrmInitialResponseRequest`: `respondedAt?`, `note` | 400 (`VAL-INPUT`), 404, 409 |
| `POST` | `/{id}/result-conveyed` | `Update` | `RecordCrmResultConveyedRequest`: `method`, `conveyedAt?`, `note?` | 400 (`VAL-ENUM`, `VAL-INPUT`), 404, 409 |
| `POST` | `/{id}/close` | `Close` | `CloseCrmComplaintRequest`: `anonymousClosureNote?` | 400 (`VAL-41` anonim), 404, 409 (`VAL-41` bernama) |
| `POST` | `/{id}/close-as-duplicate` | `Close` | `CloseCrmComplaintAsDuplicateRequest`: `duplicateOfComplaintId`, `reason?` | 400 (`VAL-INPUT`), 404, 409 |

Semua request juga membawa `expectedRowVersion`.

Urutan pemeriksaan pada setiap perintah:

1. pengaduan tidak ada → 404 "Pengaduan tidak ditemukan.";
2. Selesai → 409 `VAL-42` "Pengaduan ini sudah selesai. Bila pelapor mengeluh lagi, buat pengaduan lanjutan.";
3. versi berbeda → 409 `VAL-17` "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.";
4. syarat status;
5. isian.

Penolakan karena status (409):

| Perintah | Kondisi | Pesan |
| --- | --- | --- |
| Teruskan | Bukan Diterima | "Pengaduan sudah diteruskan ke unit. Gunakan Alihkan unit bila unitnya salah." |
| Alihkan | Diterima | "Pengaduan belum diteruskan ke unit. Teruskan lebih dulu." |
| Alihkan | Dijawab, atau ada jawaban Menunggu/Diterima (`VAL-43`) | "Unit sudah menjawab. Kembalikan jawaban bila perlu, jangan alihkan unit." |
| Terima/kembalikan | Jawaban bukan Menunggu, atau pengaduan bukan Dijawab | "Jawaban unit ini sudah ditinjau." |
| Tanggapan awal | Sudah tercatat | "Tanggapan awal sudah tercatat." |
| Penyampaian hasil | Pelapor anonim | "Pelapor anonim: hasil tidak dapat disampaikan. Isi keterangan penutupan saat menutup pengaduan." |
| Tutup | Diterima/Diteruskan | "Tunggu jawaban unit sebelum menutup, atau tutup sebagai duplikat." |
| Tutup | Jawaban terbaru belum Diterima | "Terima jawaban unit sebelum menutup pengaduan." |
| Tutup | Bernama tanpa penyampaian hasil (`VAL-41`) | "Catat cara dan waktu penyampaian hasil ke pelapor sebelum menutup." |
| Ubah tingkat | Diduga IKP ke selain Merah (`VAL-40`) | "Pengaduan bertanda Diduga IKP harus tetap Merah. Lepas tanda IKP lebih dulu bila memang bukan insiden." |

Riwayat yang ditulis:

| Perintah | Kejadian | Dari → Ke | Alasan |
| --- | --- | --- | --- |
| Ubah tingkat | Tingkat diubah | "Kuning" → "Merah" | Ya |
| Teruskan | Diteruskan | "Diterima" → nama departemen | — |
| Alihkan | Unit dialihkan | departemen lama → baru | Ya |
| Kembalikan jawaban | Jawaban dikembalikan | "Dijawab" → "Diteruskan" | Ya |
| Tanggapan awal | Tanggapan awal | — → "14 Des 2026 10.30" | — |
| Penyampaian hasil | Hasil disampaikan | nilai lama (bila dicatat ulang) → "Telepon, 14 Des 2026 11.00" | — |
| Tutup | Selesai | "Dijawab" → "Selesai" | — |
| Tutup duplikat | Selesai sebagai duplikat | status lama → "Duplikat dari PGD-000001" | Opsional |
| Koreksi isi | Isi dikoreksi | nilai lama → baru per isian yang berubah; uraian lama di `previousContent` | Ya |

Ubah tingkat menghitung ulang `resolutionDueAt` dari `receivedAt` memakai `CalculateTargetsAsync` (`BE-CRM-110`). `initialResponseDueAt` tidak berubah.

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | PASS, 0 error, tidak ada warning di berkas CRM, 4 menit 53 detik |
| `dotnet test Tests/QuilvianSystemBackend.CrmTests` | **107/107 PASS** (92 uji sebelumnya + 15 uji baru) |
| Kontrol negatif, empat mutasi sekaligus | 4 uji yang tepat gagal (rincian di bawah). Berkas dipulihkan dengan mtime baru (`cmp` identik), dibangun ulang, lalu 107/107 PASS lagi |
| `PermissionRegistryValidator` | 0 temuan pada namespace CRM; 17 endpoint pengaduan |
| QBE checker Strict (7 berkas) | PASS, 0 temuan |
| Panggilan HTTP dengan akun asli | **Belum**: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga |

Mutasi pada kontrol negatif dan uji yang menangkapnya:

| Mutasi | Uji yang gagal |
| --- | --- |
| Target ubah tingkat dihitung dari waktu sekarang | Naik ke Merah |
| Galat konkurensi tidak ditangkap | `AT-131` |
| Syarat penyampaian hasil dilewati | `AT-86` |
| Penjaga Selesai dimatikan | `AT-119` |

Rincian uji. Jam uji tetap Senin 14 Des 2026 10.30 WIB, tanpa kalender libur. Jawaban unit (`BE-CRM-112`) disimulasikan dengan menulis baris jawaban dan status Dijawab langsung ke basis data uji.

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| Naik tingkat tidak mereset waktu mulai | Kuning diterima 14 Des 10.00 (selesai Kamis 17 Des 23.59.59). Pada 15 Des 09.00 dinaikkan Merah: selesai **Rabu 23 Des 23.59.59 WIB**. `receivedAt` dan batas tanggapan awal tetap, riwayat Kuning → Merah beserta alasan. Turun ke Hijau: 24 jam dari diterima | ✅ |
| `AT-86` | Lewat controller: tutup pengaduan bernama dengan jawaban Diterima tetapi tanpa penyampaian hasil → 409 dengan pesan `VAL-41`, status tetap Dijawab. Sebelumnya: Diteruskan → 409 "Tunggu jawaban unit…"; jawaban Menunggu → 409. Sesudah penyampaian hasil dicatat → 200, Selesai (Diselesaikan), `closedBy` = pelaku | ✅ |
| `AT-87` | Anonim: penyampaian hasil ditolak 409. Tutup tanpa keterangan → 400 `VAL-41` "Isi keterangan penutupan pengaduan anonim.". Dengan keterangan → Selesai, `resultConveyedAt` kosong, keterangan tersimpan, riwayat "Selesai" | ✅ |
| `AT-119` | Pengaduan Selesai: ubah tingkat, teruskan, koreksi isi, tanggapan awal, penyampaian hasil, tutup, dan tutup duplikat lewat controller → semua 409 `VAL-42`. Status, tingkat, dan versi tidak berubah | ✅ |
| `AT-120` | Lanjutan dengan induk Dijawab lewat controller → 409 "Pengaduan PGD-000001 belum selesai…" | ✅ |
| `AT-121` | Induk ditutup lewat alur penuh (teruskan → jawaban → terima → sampaikan → tutup) 14 Des, tepat waktu. Lanjutan dicatat 18 Des (sesudah target induk lewat) dengan waktu diterimanya sendiri. Induk: `hasFollowUpComplaint` = true, satu tautan lanjutan, `isResolutionLate` = false, status, `closedAt`, dan `rowVersion` tidak berubah | ✅ |
| `AT-131` | Petugas B membaca baris sebelum petugas A menyimpan. A → 200; B (versi sama, lolos pemeriksaan di memori) → **409 `VAL-17` dari token `RowVersion` pada `UPDATE`**. Petugas C yang membaca ulang lalu mengirim versi lama → 409. Hanya satu riwayat "Tingkat diubah" | ✅ |

Uji tambahan:

- `VAL-40`: IKP Merah → Kuning ditolak. `VAL-44`: alasan pendek ditolak. Tingkat sama → `VAL-NOCHANGE`, versi tidak berubah.
- Alur unit:
  - teruskan ke departemen nonaktif → `VAL-DEPARTMENT`; alihkan sebelum diteruskan → 409; teruskan dua kali → 409;
  - alihkan ke departemen yang sama → `VAL-NOCHANGE`; alihkan tanpa alasan → `VAL-44`;
  - alihkan Teknik → Housekeeping: target tetap, riwayat Teknik → Housekeeping;
  - sesudah unit menjawab, alihkan → 409 `VAL-43`;
  - kembalikan jawaban: Diteruskan ke Housekeeping, jawaban lama Dikembalikan beserta alasannya;
  - jawaban yang sudah dikembalikan tidak dapat diterima; jawaban yang tidak ada → 404;
  - jawaban kedua diterima, dan jawaban yang sudah Diterima tidak dapat dikembalikan;
  - detail memuat dua jawaban.
- Tanggapan awal: waktu sebelum diterima → `VAL-INPUT`; dicatat 10.30, riwayat "14 Des 2026 10.30". Pada 16 Des tidak terlambat. Catat kedua → 409.
- Koreksi isi:
  - kategori nonaktif → `VAL-38`; tanpa perubahan → `VAL-NOCHANGE`; uraian pendek → `VAL-35`;
  - koreksi uraian, kategori, dan lokasi: uraian lama di `previousContent`, alasan tersimpan, "Kategori Fasilitas…" → "Kategori Pelayanan…; Lokasi Kamar 305";
  - target dan waktu diterima tidak berubah.
- Tutup duplikat: menunjuk diri sendiri → 400 lewat controller; induk tidak ada → 400. Dari Diteruskan → Selesai (Duplikat), tautan induk, riwayat "Diteruskan" → "Duplikat dari PGD-000001".
- Audit: sepuluh jenis perintah tercatat, dan tidak ada pesan yang memuat uraian, alasan, catatan, nama, atau kontak pelapor.
- Izin: delapan aksi `Update`, dua aksi `Close`, total 17 aksi controller, tanpa `FlagSuspectedIncident` (milik `BE-CRM-113`). Validator registri izin bersih.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-86` | ✅ | § 5 |
| `AT-87` | ✅ | § 5 |
| `AT-119` | ✅ | § 5 |
| `AT-120` | ✅ | § 5 |
| `AT-121` | ✅ | § 5 |
| `AT-131` (kunci ditegakkan) | ✅ | § 5: token `RowVersion` di `UPDATE` harness SQLite |
| Naik tingkat tidak mereset waktu mulai (Merah 15 Des → Rabu 23 Des) | ✅ | § 5 |
| DoD: AT tercantum lulus | ✅ | 107/107 PASS |

## 7. Risiko yang tersisa

1. **Eskalasi Merah belum memberi tahu siapa pun.** Menaikkan tingkat ke Merah belum mengirim pemberitahuan eskalasi ke manajemen (`MstCrmComplaintLevelTarget.EscalateToManagement`). Itu dikerjakan `BE-CRM-113`.
2. **Jawaban unit masih disimulasikan.** Terima/kembalikan diuji dengan jawaban yang ditulis langsung ke basis data. Perilaku menyeluruh baru terbukti setelah `BE-CRM-112` mengirim jawaban lewat endpoint unit.
3. **Bukti konkurensi baru di SQLite.** `AT-131` dibuktikan dengan token konkurensi EF di harness SQLite. Perilaku yang sama di PostgreSQL (kondisi `WHERE "RowVersion" = …` pada `UPDATE`) baru terbukti saat migration diterapkan.
4. **Jawaban Diterima bersifat akhir.** Bila petugas sudah menerima jawaban lalu menilai jawaban itu kurang, pengembalian tidak tersedia, sehingga ia hanya bisa menutup lalu membuat pengaduan lanjutan. Kontrak tidak mengatur kasus ini secara eksplisit (lihat § 8 no. 3).

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **Isian request.** Kontrak menyebut nama sembilan request tanpa merinci isiannya. Isian ditetapkan saat delivery (§ 4). `RowVersionRequest` diletakkan di `Shared/DTOs`.
2. **Cakupan koreksi isi.** Koreksi mencakup uraian, kategori, waktu kejadian, dan lokasi kejadian. Identitas pelapor, saluran, dan tautan media sosial tidak dapat dikoreksi. `previousContent` hanya menyimpan uraian lama, karena kolomnya `string(4000)`, sama dengan panjang uraian. Nilai lama isian lain tercatat di `fromValue` (paling panjang 200 karakter, dipotong dengan "…").
3. **Peninjauan jawaban unit:**
   - hanya jawaban berstatus Menunggu yang dapat diterima atau dikembalikan;
   - jawaban Diterima tidak dapat dikembalikan;
   - penutupan mensyaratkan jawaban **terbaru** berstatus Diterima.
4. **`VAL-43` dibaca harfiah:** "jawaban yang menunggu atau diterima". Pengalihan kembali diizinkan setelah jawaban dikembalikan, karena saat itu tidak ada jawaban yang menunggu maupun yang diterima.
5. **Tanggapan awal** hanya dapat dicatat sekali, agar tanda Terlambat tidak bisa digeser. Waktunya boleh diisi mundur, tetapi tidak sebelum waktu diterima. Hal yang sama berlaku untuk waktu penyampaian hasil.
6. **Penyampaian hasil:**
   - pelapor anonim ditolak 409 (diturunkan dari `CRM-DEC-068`);
   - pelapor bernama boleh mencatat ulang, dan nilai lamanya tersimpan di riwayat.
7. **Terima jawaban tidak menulis riwayat pengaduan,** karena tidak ada jenis kejadian untuknya di enum `CrmComplaintEventType`. Hasil tinjauan tersimpan di baris jawaban (`reviewOutcome`, `reviewedAt`), dan kejadiannya tercatat di audit.
8. **Kode galat tambahan:**
   - `VAL-NOCHANGE`: tingkat sama, departemen sama, atau koreksi tanpa perubahan;
   - `VAL-DEPARTMENT`: departemen tidak ada atau nonaktif; matriks state menyebut 400 tanpa kode;
   - `VAL-INPUT`: catatan dan waktu tanggapan/penyampaian, serta duplikat yang menunjuk diri sendiri atau induk yang tidak ada;
   - `VAL-37`: waktu kejadian di masa depan pada koreksi.
9. **Pesan 409 tambahan di luar matriks:** "Pengaduan sudah diteruskan…", "Pengaduan belum diteruskan…", "Jawaban unit ini sudah ditinjau.", "Tanggapan awal sudah tercatat.", "Pelapor anonim: hasil tidak dapat disampaikan…", "Terima jawaban unit sebelum menutup pengaduan.".
10. **Tutup sebagai duplikat** menerima `reason` opsional (paling panjang 1000 karakter) yang disimpan di riwayat. Tanpa syarat status pada pengaduan induk.
11. **`CrmComplaintFormOptionsResponse`** ditambah `resultConveyMethods`. `CrmComplaintEventItemResponse` ditambah `previousContent`.

## 9. Catatan penutup

Status git: folder `Areas/Corporate/CustomerRelationshipManagement/` dan `Tests/QuilvianSystemBackend.CrmTests/` tetap belum dilacak. Tidak ada stage, commit, push, migration, atau eksekusi database.

Berikutnya: `BE-CRM-112` (kotak masuk unit, bergantung `111`) dan `BE-CRM-113` (Diduga IKP, eskalasi, Terlambat; bergantung `111` dan `104`). Masing-masing butuh approval task tersendiri.
