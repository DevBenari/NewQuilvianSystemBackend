# Laporan Perubahan Backend — `BE-PBJ-PS-017`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-017` |
| Judul | Empat metode untuk `kontrak-pelaksanaan` (revisi 3) |
| Slice | Roadmap backend `pemilihan-penyedia` revisi 3; gelombang `MVP-KP0` sub-modul `kontrak-pelaksanaan` |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 3, kartu `BE-PBJ-PS-017`, gelombang 16; ditunggu `BE-PBJ-KP-004` dan `BE-PBJ-KP-010` |
| Trace | `PBJ-DEC-111`, `116`, `117`, `126`, `137`, `140`; `PBJ-CAP-034`, `035` |
| Contract version | `PBJ-PS-INT` 1.2 (`approved`, `PBJ-DEC-140`, 3 Desember 2026); bentuk masukan/keluaran `kontrak-pelaksanaan/contracts/integration-contract.md` bagian 2 (`PBJ-KP-INT` 1.0) |
| Dependency | `BE-PBJ-PS-013` ✅, `BE-PBJ-PS-014` ✅ |
| Klasifikasi | `MEDIUM` — 4 berkas diubah, 4 metode publik baru, pembagian komitmen penetapan dipindah ke metode bersama; tanpa endpoint, entity, atau migration |
| Task mode | `CROSS-REPO (BE write)`; perintah pemilik "lanjutkan" sesudah roadmap revisi 3, 3 Desember 2026 |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma`; fixture dan konfigurasi `Wfl` uji lewat API (dikembalikan di blok `finally`); pembersihan data uji lewat SQL hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Sourcing/Services/ProcurementAwardService.cs`, `Sourcing/Services/ProcurementPackageService.cs`, `Sourcing/DTOs/AwardDtos.cs`, `Sourcing/DTOs/PackageDtos.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `4e2aef95` (selisih dari `b6e8a7af` hanya dokumen; perubahan task ini belum di-commit) |
| Tanggal | 3 Desember 2026 (kode, QBE, build pengguna, uji runtime) |
| Status | ✅ **SELESAI.** Empat metode `PBJ-PS-INT` 1.2 dan pembagian bersama `AllocateAmountsAsync`. QBE Strict `PASS` 4 berkas; build pengguna `PASS` (`QuilvianSystemBackend.dll` 3 Desember 2026 22.57); review kode terhadap kontrak selesai; uji runtime regresi 15/15 `PASS` (`AT-PS-40`, `41`, `44`, `45`, `46`, `52`, `53`, `54`, `55`); fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`); tidak ada entity baru, sehingga `QBE-MOD-002` tidak terpicu |
| Keberlakuan | `TOUCHED LEGACY` atas service Sourcing yang sudah ada (`ProcurementAwardService`, `ProcurementPackageService`); metode baru `NEW CODE` |
| Arketipe endpoint | Tidak ada endpoint. Empat metode server dipanggil service `kontrak-pelaksanaan` |
| Akses | Tidak ada `[AccessAction]`/`[AccessPermission]` baru. Metode tidak membaca pengguna; cakupan dan penutupan harga menjadi tugas pemanggil (`PBJ-PS-INT` 1.2, `PBJ-DEC-131`) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-SVC-001`, `QBE-DTO-001`, `QBE-VAL-001`, `QBE-PAGE-001` (`ListOrderedAsync` memakai `PagedResult`), `QBE-TXN-001` (realokasi ikut transaksi pemanggil), `QBE-LOG-001` (aktor tercatat di `CreateBy`/`UpdateBy` komitmen; riwayat dokumen dicatat pemanggil `kontrak-pelaksanaan`) |
| Hasil checker | QBE Strict `PASS` (4 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 3 Desember 2026 |

## 1. Masalah yang diselesaikan

Sub-modul `kontrak-pelaksanaan` butuh tiga hal dari `pemilihan-penyedia` tanpa menulis tabelnya sendiri:

1. menyalin paket yang sudah dipesan (barang, harga akhir, vendor, unit, nomor PO) sebagai dasar kontrak;
2. melihat dampak addendum ke pagu tiap unit sebelum diajukan, supaya langkah persetujuan "melewati pagu" bisa aktif;
3. menulis ulang komitmen penetapan sesudah addendum disetujui atau kontrak diputus.

Sebelum task ini, pembagian nilai penetapan ke unit hanya ada di dalam penerap persetujuan penetapan. Bila `kontrak-pelaksanaan`
menulis pembagiannya sendiri, komitmen sesudah addendum bisa berbeda dari komitmen saat penetapan untuk nilai yang sama.

## 2. Aturan yang dibangun

| Metode | Perilaku | Contoh |
| --- | --- | --- |
| `ProcurementPackageService.GetOrderedAsync(packageId)` | Paket `ORDERED` dengan penetapan `APPROVED` → salinan: nomor, judul, tahun, metode, kode jenis pengadaan, nomor PO, penetapan (id, total, vendor), barang urut nomor baris dengan `FinalUnitPrice` dan `LineAmount` penawaran terpilih, unit sumber aktif. Paket tidak ada, bukan `ORDERED`, atau tanpa penetapan disetujui → `null` | PKT-000012 → 1 barang 15 kursi roda Rp 2.750.000, total Rp 41.250.000, unit IGD dan Rawat Inap |
| `ProcurementPackageService.ListOrderedAsync(departmentIds, search, pageNumber, pageSize, excludedPackageIds)` | Paket `ORDERED` tanpa field harga; unit kosong = semua unit, selain itu paket yang memuat sumber unit itu; cari nomor/judul; paket yang dikecualikan disisihkan **sebelum** halaman dipotong; urut PO terbaru; halaman 1.., ukuran dibatasi 1–100 | Unit IGD → PKT-000012 dan PKT-000015; PKT-000012 sudah berkontrak → hanya PKT-000015, total 1 |
| `ProcurementAwardService.PreviewCommitmentReallocationAsync(awardId, amountByPackageItemId)` | Tanpa menulis apa pun. Per garis pagu: komitmen penetapan sekarang, komitmen baru, sisa pagu sesudah seluruh komitmen aktif, `HasBudgetLine`, `Exceeds` bila kenaikan > sisa; `ExceedsAny` bila satu garis saja terlewati (`PBJ-DEC-137`) | IGD Rp 27.500.000 → Rp 30.250.000, sisa Rp 1.000.000 → `Exceeds = true` |
| `ProcurementAwardService.ReallocateCommitmentAsync(awardId, amountByPackageItemId, actorUserId)` | Garis pagu salah satu sumber belum ada → pesan galat, **tidak ada** perubahan. Selain itu `CommitAsync` per garis (`PBJ_PACKAGE_AWARD`, id penetapan); garis lama yang tidak lagi menerima bagian dijadikan 0. Tidak memanggil `SaveChanges`; ikut transaksi pemanggil. Status penetapan dan paket tidak berubah | Pemutusan 5 dari 15 kursi roda: nilai baru Rp 13.750.000 → IGD Rp 9.166.666,67, Rawat Inap Rp 4.583.333,33 |
| Pembagian bersama `AllocateAmountsAsync` | Satu aturan untuk penetapan, pratinjau, dan realokasi: nilai tiap barang dibagi ke sumber menurut kuantitas (2 desimal, `AwayFromZero`), sisa pembulatan ke sumber terakhir, dijumlah per (tahun, unit, kategori, sumber dana) | Sama dengan `AT-PS-44`: Rp 41.250.000 → Rp 27.500.000 + Rp 13.750.000 |
| Syarat masukan pratinjau/realokasi | Penetapan `APPROVED` pada paket `ORDERED` (selain itu `InvalidOperationException`); nilai wajib ada untuk **setiap** barang paket (0 bila tidak ada lagi), tanpa barang asing, tanpa nilai negatif (`ArgumentException`); nilai dibulatkan 2 desimal | Barang yang lupa dikirim → ditolak, bukan dianggap 0 diam-diam |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementAwardService.cs` (`ApplyApprovalAsync`, `AllocateAsync`, `DescribeAsync`, `ProcurementAwardStatusApplier`),
`ProcurementPackageService.cs` (`ActiveSources`, `BuildResponseAsync`, `GetPagedAsync`), `ProcurementBudgetCommitmentService.cs`
(`FindCurrentLineageAsync`, `CommitAsync`, `ReleaseAsync`), `ProcurementBudgetService.cs` (`GetRemainingByCategoryAsync`,
`CommittedByLineageAsync`, konstruktor), model `PrcPackage`, `PrcPackageItem`, `PrcPackageItemSource`, `PrcPackageAward`,
`PrcQuotationLine`, `PrcQuotationLineConfiguration` (index `QuotationId`+`PackageItemId`), `ProcurementManagementServiceCollectionExtensions.cs`
(registrasi scoped), kontrak `PBJ-PS-INT` 1.2 dan `PBJ-KP-INT` 1.0 bagian 2.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Sourcing/Services/ProcurementAwardService.cs` | Diubah | Dependensi `ProcurementBudgetService`; `AllocateAsync` kini membaca baris penawaran lalu memanggil `AllocateAmountsAsync` (isi pembagian dipindah apa adanya); metode publik `PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync`; bantuan privat `LoadOrderedAwardAsync`, `NormalizeAmountsAsync`, `ActiveCommitmentsAsync`; komentar kelas |
| `Sourcing/Services/ProcurementPackageService.cs` | Diubah | Metode publik `GetOrderedAsync`, `ListOrderedAsync` di bagian baru "untuk kontrak-pelaksanaan" |
| `Sourcing/DTOs/AwardDtos.cs` | Diubah | `CommitmentReallocationPreview`, `CommitmentReallocationLine` |
| `Sourcing/DTOs/PackageDtos.cs` | Diubah | `OrderedPackageSnapshot`, `OrderedPackageItemSnapshot`, `OrderedPackageListItem` |

Registrasi DI tidak berubah: `ProcurementBudgetService` dan `ProcurementAwardService` sudah scoped, dan konstruktor
`ProcurementBudgetService` tidak bergantung pada service Sourcing, sehingga tidak ada siklus.

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** tidak ada endpoint, route, atau DTO endpoint yang berubah. DTO baru hanya dipakai di server.
- **Database:** tanpa migration. Realokasi memperbarui baris `PrcBudgetCommitment` lewat `CommitAsync` yang sudah ada.
- **Penetapan:** perilaku penerap `PBJ_PACKAGE_AWARD` dijaga sama: pembagian dipindah ke metode bersama tanpa mengubah urutan baris
  penawaran, urutan sumber, pembulatan, atau penjaga selisih. Dibuktikan ulang lewat regresi `AT-PS-40`, `45` setelah build.
- **Keamanan dan privasi:** metode tidak membaca pengguna; nilai tidak masuk payload logger (tidak ada panggilan logger baru).

## 4. Dokumentasi metode

Task ini tidak menambah endpoint. Keempat metode adalah kontrak antar-service (`PBJ-PS-INT` 1.2 bagian akhir):

| Metode | Masukan | Keluaran | Transaksi |
| --- | --- | --- | --- |
| `Task<OrderedPackageSnapshot?> GetOrderedAsync(Guid packageId, CancellationToken)` | Id paket | Salinan atau `null` | Baca (`AsNoTracking`) |
| `Task<PagedResult<OrderedPackageListItem>> ListOrderedAsync(IReadOnlyCollection<Guid>? departmentIds, string? search, int pageNumber, int pageSize, IReadOnlyCollection<Guid>? excludedPackageIds, CancellationToken)` | Unit, cari, halaman, paket dikecualikan | Halaman ringkasan tanpa harga | Baca |
| `Task<CommitmentReallocationPreview> PreviewCommitmentReallocationAsync(Guid awardId, IReadOnlyDictionary<Guid, decimal> amountByPackageItemId, CancellationToken)` | Id penetapan, nilai baru per barang | Pratinjau per garis pagu | Baca |
| `Task<string?> ReallocateCommitmentAsync(Guid awardId, IReadOnlyDictionary<Guid, decimal> amountByPackageItemId, Guid actorUserId, CancellationToken)` | Sama + aktor | `null` atau pesan galat | Ikut transaksi pemanggil; tanpa `SaveChanges` |

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (4 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat. Peringatan SonarQube yang sudah ada (jumlah parameter konstruktor naik 9 → 10, kompleksitas metode lama) tidak menghalangi |
| Build | `PASS` — `dotnet build` oleh pengguna, `QuilvianSystemBackend.dll` 3 Desember 2026 22.57 (lebih baru dari source task ini) |
| Review kode terhadap `PBJ-PS-INT` 1.2 | Selesai — bagian 6 kriteria (2) |
| Uji runtime regresi | 15/15 `PASS` — backend `dotnet run --no-build` dari build pengguna di `https://localhost:7184` → `QuilvianNewDevSukma`; bagian 5.1 |

### 5.1 Skenario runtime

Dua skrip, aktor non-SuperAdmin dibuat lewat API, izin jabatan lewat API Akses Role, approval uji `PBJ-PAGU`, `PBJ-PR`,
`PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` berupa matriks fallback `SpecificUser` lewat API (bukan nilai SOP) yang dikembalikan di
blok `finally`. SQL hanya `SELECT`.

**Regresi penetapan** (`ps017_rt.py`, fixture `TEST-PBJ PS017`: PR IGD 10 + PR Rawat Inap 5 kursi roda, satu paket HPS
Rp 42.750.000, penawaran V1 Rp 2.750.000/unit dan V2 Rp 2.950.000/unit; pagu IGD disetujui, pagu Rawat Inap sengaja belum ada):

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F-00`, `F-01` | Aksi Akses Role terdaftar; paket `EVALUATION` 15 unit dari dua sumber, HPS Rp 42.750.000 | `PASS` |
| `AT-PS-40` | V2 Rp 44.250.000 tanpa alasan → 422 `PBJ-VAL-141`; dengan alasan → `IsOverHps`, langkah `PBJ-PKT-PENETAPAN-01` + `-02` (bersyarat) | `PASS` |
| `AT-PS-41` | Bukan terendah tanpa alasan → 422 `PBJ-VAL-142` | `PASS` |
| `AT-PS-45` | Penetapan kedua saat penetapan hidup ada → 409 (`PBJ-VAL-128`, paket menunggu persetujuan penetapan) | `PASS` |
| `AT-PS-46` | Disetujui tanpa pagu Rawat Inap → tetap `PENDING_APPROVAL`, `applyError` terisi, riwayat `APPLY_FAILED`, tanpa komitmen; pagu Rawat Inap disetujui lalu sinkron ulang → `APPROVED` | `PASS` |
| `AT-PS-44` | Komitmen aktif `PBJ_PACKAGE_AWARD`: IGD Rp 27.500.000 + Rawat Inap Rp 13.750.000 = Rp 41.250.000 = nilai penetapan | `PASS` |
| `AT-PS-55` | Cabut sebelum PO → `REVOKED`, komitmen dilepas, paket `EVALUATION` | `PASS` |
| `AT-PS-44b` | Penetapan ulang sesudah cabut disetujui langsung → komitmen IGD Rp 27.500.000 + Rawat Inap Rp 13.750.000; paket `AWARDED` | `PASS` |

**Regresi pecah dan batal** (`ps015_rt.py` milik `BE-PBJ-PS-015`, dijalankan ulang tanpa perubahan): `F-00`, `F-01`,
`AT-PS-54a` (pecah semua barang 409 `PBJ-VAL-144`, tanpa alasan 422 `PBJ-VAL-148`, versi basi 409 `PBJ-VAL-090`), `AT-PS-53`
(pecah tongkat: paket baru, sumber PR pindah, penawaran tersalin, HPS terbagi), `AT-PS-54b` (pecah saat penetapan diajukan 409),
`AT-PS-52` (batal `AWARDED`: komitmen 1 → 0, baris PR bebas, PR `APPROVED`; batal `ORDERED` 409 `PBJ-VAL-147`) — 6/6 `PASS`.
Penetapan pada skrip ini juga melewati pembagian baru (`AWARDED` dengan komitmen aktif).

### 5.2 Pembersihan

Fixture kedua skrip dihapus lunak dalam satu transaksi per skrip (`cleanup_ps017.py`, `cleanup_ps015.py`; uji kering lebih dulu):
paket, penetapan, komitmen, pagu, PR, penawaran, RFQ, barang, supplier, policy, pegawai, jabatan, unit (kode diberi akhiran
`-DEL-<run>`); akun uji dinonaktifkan dan dikunci. Matriks uji sudah tidak ada; definisi `PBJ-PAGU`, `PBJ-PR`,
`PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` kembali `Draft`/tidak aktif. Riwayat dokumen, instance `Wfl`, dan nomor yang terpakai
dibiarkan sebagai jejak audit. Backend uji dihentikan.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) QBE Strict `PASS` dan build berhasil | Terpenuhi | Bagian 5 |
| (2a) `GetOrderedAsync` → `null` untuk paket bukan `ORDERED` | Terpenuhi (review) | Saringan `Status == ORDERED` pada kueri kepala; tanpa penetapan disetujui juga `null` |
| (2b) `ListOrderedAsync` tanpa field harga | Terpenuhi (review) | `OrderedPackageListItem` tidak punya field nilai |
| (2c) Pratinjau tidak menulis | Terpenuhi (review) | Semua kueri `AsNoTracking`; tidak ada `Add`, `CommitAsync`, atau `SaveChanges` |
| (2d) Realokasi tanpa `SaveChanges` sendiri | Terpenuhi (review) | Hanya `CommitAsync` (mengubah change tracker); galat pagu dikembalikan sebelum `CommitAsync` pertama |
| (3) Regresi `AT-PS-40`, `45`: komitmen per unit sama (27.500.000 + 13.750.000) | Terpenuhi | `AT-PS-40`, `45` `PASS`; bukti komitmen per unit ada di `AT-PS-44`, `44b` `PASS` — lihat catatan penomoran di bawah |
| (4) Regresi `AT-PS-52`..`54`: batal paket melepas komitmen | Terpenuhi | `AT-PS-52`, `53`, `54a`, `54b` `PASS` |
| Tambahan: `AT-PS-41`, `46`, `55` | Terpenuhi | Jalur penetapan yang memanggil pembagian (sinkron ulang dan penetapan ulang) |
| Bukti fungsional lewat pemanggil (`AT-KP-02`, `31`, `32`, `35`, `43`) | Di luar task ini | Dicatat di `BE-PBJ-KP-004`, `010`, `011`; tidak menahan ✅ |
| DoD: laporan ini | Terpenuhi | Berkas ini |

**Catatan penomoran.** Kriteria (3) kartu task menyebut `AT-PS-40` dan `45` untuk bukti "komitmen per unit 27.500.000 +
13.750.000", padahal di `PBJ-PS-TEST` bukti itu milik `AT-PS-44` (`AT-PS-40` = melebihi HPS, `AT-PS-45` = penetapan kedua).
Builder tidak mengubah kriteria roadmap; ketiganya dijalankan dan lolos. Penyelarasan teks kartu menjadi wewenang
`plan-module-delivery`.

## 7. Delta terhadap kontrak

Penambahan teknis tanpa aturan bisnis baru. Usul diselaraskan pada `PBJ-PS-INT` dan `PBJ-KP-INT` oleh pemilik desain:

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | `ListOrderedAsync` mendapat parameter `excludedPackageIds` (boleh `null`) sebelum `CancellationToken` | `PBJ-KP-INT` menyatakan `kontrak-pelaksanaan` menyaring paket berkontrak hidup; tanpa parameter ini penyaringan terjadi sesudah halaman dipotong, sehingga jumlah dan halaman salah |
| D-2 | Nama parameter halaman `pageNumber`/`pageSize` (kontrak: `page`/`size`); ukuran dibatasi 1–100 | Konvensi `PagedResult` dan saringan daftar Pengadaan |
| D-3 | Pratinjau menambah `CurrentTotal`, `NewTotal`, nama unit/kategori/sumber dana, dan `HasBudgetLine` per garis | Layar addendum menampilkan pratinjau per unit; garis pagu yang belum ada perlu terlihat sebelum diajukan (pola `PBJ-DEC-094`) |
| D-4 | Pratinjau dan realokasi menolak peta nilai yang tidak lengkap atau memuat barang asing, dan membulatkan nilai per barang 2 desimal | Barang yang terlupa tidak boleh diam-diam menjadi 0; kolom komitmen bernilai rupiah 2 desimal |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Keempat metode belum punya pemanggil, sehingga perilaku fungsionalnya baru terbukti lewat `BE-PBJ-KP-004`, `010`, `011`. Pratinjau menghitung komitmen sekarang menurut garis keturunan pagu berlaku; bila garis keturunan pernah berganti, komitmen lama terbaca di `CurrentTotal` tetapi tidak di baris garisnya (realokasi tetap menjadikannya 0) |
| Perubahan sampingan | `NONE` di source. Di DB uji: fixture dihapus lunak; konfigurasi `Wfl` uji dikembalikan |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-001` (fondasi `Contract`; butuh konfirmasi pembuatan berkas migration `AddProcurementContractMasterData`). Delta D-1..D-4 menunggu penyelarasan kontrak oleh pemilik desain |
