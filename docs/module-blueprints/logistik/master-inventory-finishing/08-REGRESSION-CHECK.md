# 08 — Pemeriksaan Regresi (Statis)

**Cakupan:** FIN-01 s.d. FIN-16.
**Yang dijalankan:** pemeriksaan statis source, pencocokan kontrak frontend–backend, uji unit frontend terisolasi (`node --test`), dan ESLint.
**Yang tidak dijalankan:** `dotnet build`, `dotnet test`, `npm run build`, `npm run dev`, migrasi, uji runtime/browser. **Backend belum terbukti dapat dikompilasi.** Tidak ada regresi runtime yang diklaim lulus.

## 1. Backend — static review

| Pemeriksaan | Hasil |
| --- | --- |
| Entity baru terdaftar di `ApplicationDbContext` | 5 master, `MstDrugGeneric`, `MstDrugMedicationRoute`, `PhmPrescriptionCompoundInstruction` (konfigurasi dimuat `ApplyConfigurationsFromAssembly`) |
| Sisa referensi `MstInventoryLocationProfile` | 0 |
| FK & junction | 8 FK Restrict; penghubung punya unik pasangan bersaring `IsDelete = false` |
| Sequence | Check `Sequence >= 1`; keunikan dijaga service (alasan di 03 §3); disimpan 1..n |
| Soft delete & pemasangan ulang | Melepas = soft delete. Memasang ulang membuat baris baru; index unik bersaring tidak bertabrakan dengan baris terhapus. Pengiriman ulang susunan yang sama dicocokkan per Id master → tidak ada baris ganda (retry/double submit) |
| Audit field | `IdentityModel`: Create/Update/Delete diisi service (`CreateBy/DateTime`, `UpdateBy/DateTime` saat urutan berubah, `DeleteBy/DateTime` saat dilepas) |
| Snapshot | Dibuat dari master saat pemasangan; baris yang dipertahankan tidak di-refresh; bacaan dari snapshot |
| DTO | Request: `compoundingInstructions: [{compoundingInstructionId, sequence}]` (nullable) di `PrescriptionCompoundMutationRequestBase` dan `AutosavePrescriptionCompoundRequest`. Response: `compoundingInstructions[]`, `isStructuredInstructionAvailable` di detail racikan dan workspace |
| Service & DI | `PrescriptionCompoundInstructionService` dibuat langsung oleh pemakai (pola `DrugPharmacyReferenceService`); konstruktor existing tidak berubah, tidak ada registrasi DI baru |
| Transaction boundary | Workspace autosave: di dalam transaksi existing, validasi sebelum mutasi, satu `SaveChanges`; galat → `InvalidOperationException` → transaksi tidak di-commit. Controller racikan Create: di dalam transaksi existing. Update: satu `SaveChanges` (controller existing tanpa transaksi eksplisit; racikan + instruksi tetap atomik dalam satu `SaveChanges`) |
| Concurrency | Autosave memakai `ExpectedUpdatedAt` existing (konflik → 409 existing). Dua permintaan paralel yang memasang instruksi sama pada racikan sama: index unik pasangan menolak yang kedua (galat DB) — tidak terjadi duplikasi |
| Lifecycle & permission | Semua jalur ubah instruksi melewati `PrescriptionAggregateService.EnsureEditableAsync` (resep batal ditolak; rawat inap yang sudah disiapkan/diserahkan ditolak; aturan rawat jalan existing). Izin `PrescriptionCompound:Create/Update` dan izin workspace existing. Tidak ada endpoint baru |
| Template | Membuat template dari resep membawa instruksi terstruktur sebagai teks kompatibilitas (urut Sequence) + catatan bebas; snapshot sumber tidak diubah. Menerapkan template menyalin teks saja; instruksi nonaktif tidak otomatis menjadi relasi baru |
| Salinan resep (`PrescriptionCopyService`) | Tidak membaca instruksi racikan (hanya item & instruksi pemberian) — perilaku existing, tidak diubah. Dicatat sebagai gap informasi, bukan regresi |
| Tenant/hospital scope | Tidak ada kolom tenant pada `MstDrug`, master farmasi, maupun `PhmPrescriptionCompound`; tidak ada scope yang perlu dijaga |
| Lokasi — explicit mapping | `inventory-locations` hanya 4 field. `PUT drug-storage-locations/{id}` tidak menulis nama, grup, `IsPharmacyLocation`; nilai berbeda ditolak 400 `IDENTITY_READ_ONLY` (`DescribeIdentityChange`) |
| Kompatibilitas request lama | Field `compoundingInstructions` tidak dikirim → tidak diubah dan tidak menyentuh tabel baru |
| Kompatibilitas response | Hanya penambahan field |
| Snapshot migrasi | Belum memuat objek baru (sesuai 07) |

### Query yang membutuhkan schema baru

| Objek | Akibat bila aplikasi jalan sebelum migrasi |
| --- | --- |
| `MstDrugStorageLocation.InventoryLocationType` | Semua query lokasi gagal (42703) → stok, Kartu Stok, Stock Opname, retur, transfer, resep, Operasi, Optik terganggu |
| `MstDrug.ManufacturerId`, `DosageFormId` | Semua query obat gagal → resep, dispensing, billing obat, Optik, Klinis, Hemodialisa terganggu |
| 5 master + 2 penghubung obat | Endpoint master farmasi 503 `BLOCKED_SCHEMA`; detail obat `isPharmacyReferenceAvailable = false` |
| `PhmPrescriptionCompoundInstruction` | Bacaan resep tetap jalan (`isStructuredInstructionAvailable = false`); penyimpanan yang mengirim instruksi gagal utuh |

Kesimpulan: **tidak boleh di-deploy tanpa migrasi.**

## 2. Frontend — static review

| Pemeriksaan | Hasil |
| --- | --- |
| Form Lokasi Persediaan | Tetap 4 field; service tidak mengirim routing |
| Konfigurasi Operasional | Mode ubah: nama, grup, penanda farmasi baca-saja (`readOnly`, label "(baca-saja)"), handler menolak perubahan field itu, panel "Identitas Lokasi (baca-saja)" menampilkan kode/nama/tipe/grup; label routing "Routing Operasional" |
| Master Persediaan & 5 master | Tidak berubah sejak FIN-12 |
| Editor racikan | Daftar "Instruksi Peracikan" (pilih dari master aktif, Naik/Turun/Hapus), textarea "Catatan Peracikan Tambahan"; base component `FilterSelect`, `BaseButton`, `BaseTextAreaField`; tanpa modal bertingkat dan tanpa drag-and-drop |
| Detail resep | Daftar snapshot urut Sequence, tanda "master kini nonaktif"; catatan bebas terpisah; resep lama: "Instruksi Peracikan (teks, belum terhubung master)" |
| Loading / error / empty | Daftar instruksi: "Memuat instruksi...", pesan gagal muat, "Belum ada instruksi terpilih", BLOCKED_SCHEMA bila tabel belum ada |
| Kompatibilitas API | `compoundingInstructions` hanya dikirim bila `isStructuredInstructionAvailable !== false` |
| Picker teks FIN-08 | Dihapus (digantikan keputusan 06) |

ESLint (10 berkas yang diubah/dibuat pada FIN-13..16): **0 error, 2 warning** — keduanya pola existing `react-hooks/set-state-in-effect` pada `useEffect` yang sudah ada di HEAD (editor racikan baris 150, editor lokasi baris 647).

## 3. Uji unit frontend

Berkas: `pharmacy-master-data`, `prescription-compound-instruction` (baru), `master-data-sidebar-grouping`, `logistics-module-navigation`, `logistics-reports`, `logistics-v2-features`, `stock-opname`, `stock-request-approval`, `inpatient-prescription-compound-builder`, `outpatient-prescription-parity`. Tambahan: `pharmacy-financial-clearance-notice` (membaca util workspace) 12/12 lulus.

| Hasil | Jumlah |
| --- | --- |
| Total | 133 (sebelumnya 123 + 10 uji baru) |
| PASS | 127 |
| BASELINE_FAILURE | 6 — sama persis dengan baseline FIN-12 |
| NEW_REGRESSION | 0 |

### Baseline failure

| Uji | Penyebab | Bukti bukan regresi |
| --- | --- | --- |
| MD-01, MD-05 (9 grup) | Grup ke-10 "Rehabilitasi" dari modul Rehab | Gagal juga di HEAD |
| MD-02 (40 item) | Item Jasa Medis + grup Rehabilitasi dari modul lain | HEAD: 44 |
| MD-04 (sisa 4 item Tarif) | Grup Tarif berisi 6 item | Sama di HEAD |
| Prescription Selected Card (Rawat Inap) | Teks "Bersihkan Draf" tidak ada di komponen Rawat Inap | Berkas tidak diubah |
| Outpatient Prescription Parity | Header tab Rawat Jalan | Berkas tidak diubah |

### Perubahan ekspektasi uji

Satu uji pada `pharmacy-master-data.test.mjs` ("instruksi peracikan disisipkan ke kolom teks") diganti karena **requirement-nya digantikan keputusan 06**, bukan agar lulus: kini memeriksa daftar terstruktur, label catatan bebas, dan bahwa picker teks sudah tidak ada. Jumlah uji di berkas itu tetap 16.

### Uji baru (`prescription-compound-instruction.test.mjs`, 10 kasus, semua PASS)

1. Beberapa instruksi; instruksi identik tidak ditambah dua kali.
2. Ubah urutan; Sequence 1..n = urutan tampil; hapus.
3. Payload hanya Id + Sequence (snapshot tidak dikirim).
4. Respons dibaca dari snapshot, urut Sequence, master nonaktif tetap tampil.
5. Autosave: berisi, `[]` = hapus eksplisit, tidak dikirim bila BLOCKED_SCHEMA; catatan bebas tetap di teks.
6. Resep lama hanya teks tetap terbaca, tidak dianggap terhubung master.
7. Detail resep menampilkan snapshot dan membedakan teks lama.
8. Konfigurasi Operasional: identitas baca-saja dan tidak dapat diubah.
9. Lokasi lama tampil "Belum diklasifikasikan", tidak ditebak dari nama/routing.
10. Form utama Lokasi tidak mengirim routing.

## 4. Uji backend — disiapkan, NOT RUN

| ID | Skenario | Harapan |
| --- | --- | --- |
| BE-RAC-01 | Autosave racikan baru dengan 2 instruksi aktif | 2 baris, snapshot dari master, Sequence 1,2 |
| BE-RAC-02 | Kirim urutan tertukar | Sequence diperbarui, snapshot tetap |
| BE-RAC-03 | Ubah nama master lalu baca resep | Snapshot lama |
| BE-RAC-04 | Pilih master nonaktif untuk racikan baru | 400 |
| BE-RAC-05 | Pertahankan master yang dinonaktifkan setelah terpasang | Diterima |
| BE-RAC-06 | Field tidak dikirim | Baris tidak berubah |
| BE-RAC-07 | `[]` | Semua baris aktif di-soft-delete |
| BE-RAC-08 | Instruksi/Sequence kembar | 400 |
| BE-RAC-09 | Lepas lalu pasang kembali instruksi sama | Baris baru; tidak melanggar index unik |
| BE-RAC-10 | Resep yang tidak boleh diedit | 400 dari `EnsureEditableAsync`; tidak ada perubahan |
| BE-RAC-11 | Galat validasi instruksi di tengah autosave | Tidak ada perubahan racikan/obat (rollback transaksi) |
| BE-RAC-12 | Tabel belum ada; GET workspace | 200, `isStructuredInstructionAvailable = false` |
| BE-LOC-01 | PUT drug-storage-locations dengan nama berbeda | 400 `IDENTITY_READ_ONLY`, nama tetap |
| BE-LOC-02 | PUT drug-storage-locations dengan nilai identitas sama + routing baru | 200, routing berubah, identitas tetap |
| BE-LOC-03 | PUT inventory-locations dengan field `storageLocationType` tambahan | Routing tidak berubah |
| BE-LOC-04 | PUT drug-storage-locations dengan `isPharmacyLocation` berbeda | 400 |

Proyek uji backend Farmasi utuh tidak dapat dikompilasi karena berkas Billing/Finance di luar lingkup; uji di atas perlu ditempatkan di proyek uji terisolasi dan dijalankan setelah izin build diberikan.

## 5. Regresi modul existing (dependency statis)

| Modul / transaksi | Query, include, DTO, atau kontrak yang berubah | Butuh schema baru |
| --- | --- | --- |
| Stok per lokasi, Kartu Stok, Stock Opname, Transfer, Retur | Tidak ada perubahan logika; entity lokasi memetakan 1 kolom baru | Ya (kolom lokasi) |
| Farmasi — Resep RJ/RI/IGD, workspace | Request/response racikan bertambah field opsional; GET workspace memuat instruksi terpisah (dijaga) | Ya (kolom obat); tabel instruksi dijaga |
| Resep racikan | Autosave/controller memanggil service instruksi bila field dikirim; perhitungan, Signa, dosis, harga, dispensing, stok tidak disentuh | Ya bila field dikirim |
| Template resep | Create-from-prescription membaca instruksi (dijaga) untuk teks kompatibilitas | Tidak wajib |
| Salinan resep | Tidak berubah | — |
| Dispensing, Billing obat | Tidak berubah; entity obat memetakan 2 kolom baru | Ya (kolom obat) |
| Operasi, Optik | Tidak berubah; memakai entity lokasi/obat | Ya |
| Routing depo | `PharmacyDepotRoutingService` tidak berubah; lihat risiko Rawat Jalan (05 §4) | Ya (kolom lokasi) |
| Supplier, Satuan, Konversi satuan | Tidak berubah | Tidak |

Regresi runtime seluruh modul di atas: **NOT RUN**.

## 6. Pembaruan FIN-19..24

| Pemeriksaan | Hasil |
| --- | --- |
| Uji unit frontend (set yang sama + `pharmacy-financial-clearance-notice`) | 148 total, **142 PASS**, 6 BASELINE_FAILURE (sama seperti di atas), **0 NEW_REGRESSION**. Uji baru FIN-19/22/24: 3 kasus, PASS |
| ESLint berkas FE yang diubah FIN-19..24 | 0 error; 6 warning, seluruhnya pola `useEffect`/ref yang sudah ada di HEAD |
| Backend | Statis saja. Belum dikompilasi |
| Perubahan perilaku yang disengaja | PUT `drug-storage-locations/{id}` butuh `ConfigureOperation`; lokasi baru `IsAllowDispensing = false`; teks `CompoundingInstruction` racikan/template berisi teks gabungan |

Uji backend tambahan (NOT RUN): BE-PERM-01 PUT tanpa `ConfigureOperation` → 403; BE-PERM-02 POST routing `Pharmacy` tanpa izin → 403, `General` → 200; BE-TPL-01 simpan template dengan instruksi nonaktif → 400; BE-TPL-02 terapkan template berinstruksi nonaktif → instruksi aktif terpasang, nonaktif di `skippedInstructions`; BE-CMP-01 gabungan teks > 1000 → 400 tanpa perubahan; BE-CMP-02 teks diubah aplikasi lama → catatan tampil utuh; BE-LOC-05 lokasi baru tidak terpilih routing Rawat Jalan walau Klinik diisi.

## 7. Hasil build dan uji (dijalankan 1 Desember 2026 dengan izin pemilik)

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build -p:SkipMigrationMetadata=true` backend | **Berhasil**, 0 error |
| Uji backend baru `PrescriptionCompoundInstructionTests` (8 kasus: snapshot & urutan, retry tanpa baris ganda, kembar & master nonaktif, master nonaktif setelah terpasang, null/[]/pasang ulang, teks gabungan & catatan manual, proteksi identitas lokasi, izin `ConfigureOperation`) | **8/8 PASS** |
| Seluruh uji Farmasi (proyek terisolasi, tanpa 13 berkas Billing/Finance usang milik modul lain) | 961 kasus, **940 PASS**, 21 gagal — seluruhnya baseline modul lain (FinanceEmployeeBenefitArAutoIntakeService 7, WorkforceBenefitOwnerAcceptance 11, FinanceReceivableInstallmentPlanList 2, EmployeeBenefitReceivableReport 1), sama dengan baseline 25 November 2026. `PermissionMatrixTests` PASS |
| `npm run build` frontend | **Berhasil** (compiled, 993 halaman statis) |
| Uji unit frontend | 142/148, 6 baseline (lihat §6) |

Uji runtime terhadap PostgreSQL, migrasi, dan UAT: **belum** (menunggu migrasi oleh pihak berwenang).
