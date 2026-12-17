# Perencanaan & Permintaan — Matriks Uji Penerimaan

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-PP-TEST` · `last_changed_in: 1.8` (`draft`; `AT-PP-93`..`98` isian Jumlah dan Harga Perkiraan, `PBJ-DEC-154`, `PBJ-AC-051`, 2026-12-17; 1.7 hasil yang diharapkan `AT-PP-92` diselaraskan dengan as-is sesudah `BE-PBJ-019`, 2026-12-17; 1.6 `PBJ-DEC-151`, `152`, `144` F-1, 2026-12-14; `AT-PP-87`..`92`, `AT-PP-73` dan `86` diselaraskan; 1.5 `AT-PP-81`..`86`; 1.4 `AT-PP-79`, `80`; 1.3 `AT-PP-67`..`78`) · status: isi sampai 1.5 `approved` (`PBJ-DEC-034`; 1.5 `approved` oleh Pengguna sesi 2026-12-07); 1.6 `approved` oleh Pengguna sesi 2026-12-15 (jawaban "lanjutkan" atas pertanyaan approval 2026-12-15); 1.7 `approved` oleh Pengguna sesi 2026-12-17 (`PBJ-DEC-153`); **1.8 `draft`**, menunggu approval Pengguna sesi (bagian 7) |
| Masukan | `PBJ-PP-API`, `-STATE`, `-VAL`, `-PERM` 1.0. **1.7:** `PBJ-PP-API` 1.8 butir b; `PBJ-DEC-153` c; laporan `BE-PBJ-019` bagian 5.2 dan 7. **1.8:** `PBJ-DEC-154`, `PBJ-AC-051`; `PBJ-PP-VAL` 1.5 bagian 1.1, `PBJ-PP-API` 1.9, `03-frontend-architecture.md` amandemen 17 Desember 2026 (ketiganya `draft`) |
| Kebijakan bukti | Sesuai kebijakan verifikasi repository: **tidak membuat proyek test** dan tidak mensyaratkan `dotnet test`. Bukti berupa build, konformitas QBE, skema EF/basis data, uji API manual (Swagger/HTTP), bukti query basis data, dan uji browser untuk FE |

Jenis bukti: **API** = permintaan HTTP beserta respons tercatat; **DB** = query `SELECT` yang menunjukkan
keadaan baris; **FE** = uji browser (Playwright atau manual) dengan tangkapan layar; **QBE** = laporan pemeriksa
konformitas.

## 1. Permintaan Pengadaan

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-01` | `PBJ-DEC-025`, FR alokasi nomor | Buat PR draft lalu ajukan | API, DB | Draft tanpa nomor; setelah ajukan `RequestNumber` terisi, status `SUBMITTED`, satu baris riwayat `SUBMIT` |
| `AT-PP-02` | `PBJ-VAL-001`, `002`, `006` | Ajukan PR tanpa baris, dengan jumlah 0, dan tanpa alasan | API | Tiga kali 422 dengan kode masing-masing; status tetap `DRAFT`; nomor tidak dialokasikan |
| `AT-PP-03` | `PBJ-VAL-008`, `PBJ-DEC-016` | PR mendesak tanpa alasan | API | 422 `PBJ-VAL-008` |
| `AT-PP-04` | `PBJ-DEC-029` | Rencana 10 unit; PR-1 6 unit diajukan; PR-2 6 unit diajukan dengan alasan | API, DB | PR-2 baris: dalam rencana 4, luar rencana 2, `IsOutOfPlan = true` |
| `AT-PP-05` | `PBJ-VAL-009` | PR-2 tanpa alasan luar rencana | API | 422 `PBJ-VAL-009` |
| `AT-PP-06` | `PBJ-DEC-029` (kembali) | PR-1 dibatalkan, lalu cek sisa | API | `plan-line-options` menunjukkan sisa naik 6 |
| `AT-PP-07` | Kunci bersamaan | Dua PR memakai sisa rencana 4 diajukan hampir bersamaan, masing-masing 4 | API (dua klien), DB | Total dalam rencana kedua PR = 4, bukan 8 |
| `AT-PP-08` | `PBJ-DEC-020`, UAT-03 BRD | Pengguna IGD membuka PR Radiologi | API, FE | 404; daftar IGD tidak memuat PR Radiologi |
| `AT-PP-09` | `PBJ-VAL-090` | Dua pengguna mengubah draft yang sama; yang kedua memakai versi lama | API | Yang kedua 409 `PBJ-VAL-090` |
| `AT-PP-10` | Idempotensi | `submit` dikirim dua kali dengan `Idempotency-Key` sama | API, DB | Satu nomor, satu baris riwayat `SUBMIT` |
| `AT-PP-11` | `PBJ-DEC-042` | Pengusul IGD yang hanya punya izin PR (tanpa `ProcurementBudget : Read`) mengisi form PR | API, FE | `GET purchase-requests/budget-remaining` 200 untuk unit IGD dan 404 untuk unit lain; `GET budgets/remaining` tetap 403; ringkasan "Sisa pagu" tampil di form |

## 2. Verifikasi dan cek stok

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-20` | `PBJ-DEC-027`, `PBJ-AC-004` | 20 kursi roda @Rp 3.000.000; stok dipenuhi 5; selesaikan | API, DB | `PurchaseQuantity = 15`, `PurchaseTotal = 45.000.000`; instance `Wfl` ber-`Amount = 45.000.000`; status `PENDING_APPROVAL` |
| `AT-PP-21` | `PBJ-DEC-027` (stok penuh) | Semua baris dipenuhi stok | API, DB | Status `FULFILLED_FROM_STOCK`; tidak ada instance `Wfl` |
| `AT-PP-22` | `PBJ-VAL-020` | Dipenuhi 8, tersedia 5 | API | 422 `PBJ-VAL-020` |
| `AT-PP-23` | `PBJ-VAL-021` | Selesaikan dengan satu baris belum dicek | API | 422 `PBJ-VAL-021` |
| `AT-PP-24` | `PBJ-VAL-091` | Definisi `PBJ-PR` dinonaktifkan, lalu selesaikan | API, DB | 409; PR tetap `SUBMITTED`; tidak ada instance setengah jadi |
| `AT-PP-25` | `PBJ-DEC-030` | Sisa pagu Rp 30 juta; nilai beli Rp 45 juta | API, DB | `IsOverBudget = true`, `OverBudgetAmount = 15.000.000`; `RequestContext` `Wfl` memuat `PBJ_OVER_BUDGET`; langkah Direktur Keuangan dibuat |
| `AT-PP-26` | Kondisi tidak aktif | PR tidak lewat pagu dan dalam rencana | DB | Langkah ber-kode kondisi tidak dibuat |
| `AT-PP-27` | Verifikator ≠ pengusul | Pengusul yang juga Tim Pengadaan mencoba memverifikasi PR-nya | API, FE | Ditolak (403/409); tombol tersembunyi |
| `AT-PP-28` | Kembalikan | Kembalikan tanpa alasan, lalu dengan alasan | API | 422, lalu `RETURNED` dengan alasan di riwayat |

## 3. Persetujuan (`Wfl`)

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-30` | `PBJ-AC-002` | Pengusul mencoba menyetujui PR sendiri dari kotak masuk | API, FE | Ditolak `Wfl`; PR tetap `PENDING_APPROVAL` |
| `AT-PP-31` | Sinkron disetujui | Semua jenjang menyetujui | API, DB | PR `APPROVED`; riwayat `WF_APPROVED` sekali |
| `AT-PP-32` | Sinkron ditolak / dikembalikan | Penyetuju menolak; pada PR lain mengembalikan | DB | `REJECTED` / `RETURNED` |
| `AT-PP-33` | `PBJ-AC-003` | Matriks diubah setelah PR disetujui | DB | Jejak approval tetap menyimpan jenjang dan nominal lama |
| `AT-PP-34` | Sinkron gagal lalu diulang | Penangan dibuat gagal sementara | DB, log | Keputusan `Wfl` sah; PR `PENDING_APPROVAL`; setelah sinkron ulang `APPROVED` tanpa riwayat ganda |
| `AT-PP-35` | Regresi HR | Ajukan dan setujui cuti dan lembur setelah perubahan `Wfl` | API | Perilaku HR sama seperti sebelumnya (kolom kondisi `null`) |
| `AT-PP-36` | Tarik | Pengusul menarik PR `PENDING_APPROVAL` | API, DB | PR `CANCELLED`; instance `Wfl` `Withdrawn` |

## 4. Rencana, rencana paket, pagu

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-40` | `PBJ-VAL-040` | Buat rencana kedua untuk IGD 2027 | API | 409 |
| `AT-PP-41` | Revisi berversi | Revisi rencana disetujui | DB | v1 `SUPERSEDED`, v2 `IsCurrentVersion`; `LineKey` sama |
| `AT-PP-42` | `PBJ-VAL-042` | Revisi turun di bawah pemakaian PR | API | 422 |
| `AT-PP-43` | `PBJ-VAL-050` | Alokasi dua rencana paket melebihi baris | API | 422 |
| `AT-PP-44` | Konsolidasi | Tiga unit, satu barang | API | Satu baris gabungan, total benar, tiga unit asal |
| `AT-PP-45` | `PBJ-VAL-060`, `062` | Pagu ganda; revisi pagu di bawah komitmen (komitmen diisi lewat DB uji) | API | 409; 422 |
| `AT-PP-46` | Lineage komitmen | Pagu direvisi naik | DB | Sisa = pagu baru − komitmen lama |

## 5. Katalog dan lampiran

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-50` | `PBJ-DEC-022` | Tambah barang | API, DB | Kode `KTL-…` dari NumberSeries |
| `AT-PP-51` | `PBJ-VAL-070`, `071` | Barang serupa; hapus barang terpakai | API | 409; 400 dengan `errors.code` `PBJ-VAL-071` (1.1, `PBJ-DEC-041`) |
| `AT-PP-52` | `PBJ-VAL-005` | PR memakai barang nonaktif | API | 422 |
| `AT-PP-53` | `PBJ-VAL-080`, `081`, UAT-15 BRD | Unggah `.html`; `.pdf` berisi HTML; `.exe` berganti nama | API | 422 semuanya; tidak ada berkas tersimpan |
| `AT-PP-54` | `PBJ-VAL-082` | Berkas 11 MB | API | 422 |
| `AT-PP-55` | Versi lampiran | Unggah pengganti | DB | Versi 2 `IsCurrent`, versi 1 tetap ada |
| `AT-PP-56` | Unduh terlindungi | Pengguna unit lain mengunduh lampiran PR IGD | API | 404 |
| `AT-PP-88` | `PBJ-DEC-144` F-1 (1.6) | Unggah berkas sah ke PR draf oleh pengusul; ulangi `AT-PP-53`/`54`; ganti versi atas versi 1 yang sudah diganti; tarik lampiran dua kali; unggah ke PR unit lain | API | 201 dengan isi `AttachmentResponse` sama seperti sebelumnya; 422 dengan `errors.code` `PBJ-VAL-080`/`081`/`082` dan tidak ada berkas tersimpan; 409 `PBJ-VAL-083` "Lampiran yang akan diganti bukan versi yang berlaku."; 200 lalu 409 `PBJ-VAL-083` "Lampiran ini sudah tidak berlaku."; 404 tanpa `errors.code` (as-built `BE-PBJ-017`) |
| `AT-PP-89` | `PBJ-DEC-152` a, `PBJ-AC-050`, `PBJ-VAL-084` (1.6) | Rekan satu unit pengusul (memegang `ProcurementAttachment : Upload`) mengunggah dan menarik lampiran PR draf milik pengusul; hal yang sama pada SPK draf oleh pemeriksa tanpa `ProcurementContract : Update` | API, DB | 403 dengan `errors.code` `PBJ-VAL-084` dan pesan "Anda tidak berhak mengubah lampiran dokumen ini."; `SELECT` `PrcAttachment` tidak bertambah dan lampiran yang ditarik tetap berlaku; daftar dan unduh tetap 200 |
| `AT-PP-90` | `PBJ-DEC-152` b, `PBJ-AC-050`, `PBJ-VAL-083` (1.6) | Pengusul mengunggah ke PR `SUBMITTED` dan ke PR `APPROVED`; penyusun mengunggah ke rencana kebutuhan `PENDING_APPROVAL`; Tim Pengadaan pemegang `ProcurementContract : Update` mengunggah ke kontrak `PENDING_APPROVAL` | API | Semua 409 `PBJ-VAL-083`. PR `SUBMITTED`: "Pengajuan sedang diproses; …". PR `APPROVED`: "Dokumen sudah final; lampiran tidak dapat diubah.". Rencana: "Rencana kebutuhan sedang menunggu persetujuan; …". Kontrak: "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." Tidak ada berkas tersimpan |
| `AT-PP-91` | `PBJ-ASM-010`, `PBJ-DEC-152` c (1.6) | Pemeriksa tanpa `ProcurementContract : Update` mengunggah ke kontrak `PENDING_APPROVAL`; rekan satu unit mengunggah ke PR `APPROVED` milik orang lain; pengguna unit lain mengunggah ke PR draf IGD | API | 409 `PBJ-VAL-083` dengan pesan sebab keadaan (bukan 403) untuk dua yang pertama; 404 tanpa kode untuk yang ketiga |
| `AT-PP-92` | `PBJ-DEC-152` (konsekuensi, dikoreksi `PBJ-DEC-153` c), `PBJ-FE-003` (1.6; hasil 403 diselaraskan 1.7) | Regresi panel lampiran frontend: unggah yang ditolak 403 `PBJ-VAL-084` (aktor seperti `AT-PP-89`, lewat layar bila tombol tampil, atau lewat balapan izin) dan 409 `PBJ-VAL-083` di layar `kontrak-pelaksanaan` | FE | 403: pesan server "Anda tidak berhak mengubah lampiran dokumen ini." tampil di panel, berkas tidak tersimpan, dokumen induk **tidak** dimuat ulang. `InstanceAxios` mengirim satu event `quilvian:access-denied`; selama penerima event belum dipasang di layout (frontend `51ec9ca78`), tidak ada notifikasi Akses Ditolak global yang terlihat (1.7, `PBJ-PP-API` 1.8 butir b). 409: perilaku `FE-PBJ-KP-009`/`010` tetap (pesan server, dokumen induk dimuat ulang). Tanpa perubahan source frontend. Sampai 1.6 tertulis "notifikasi Akses Ditolak global muncul"; bukti `BE-PBJ-019` (17 Desember 2026) menunjukkan notifikasi itu tidak terlihat, dan pengguna menerimanya |

## 6. Fondasi dan konformitas

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-60` | `QBE-MOD-002/003` | Registry memuat prefix dan Area sebelum model pertama | QBE | Laporan konformitas lulus |
| `AT-PP-61` | Build | Backend dan frontend terbangun | Build | Build sukses (backend dijalankan di latar belakang sesuai durasi build) |
| `AT-PP-62` | Skema | Migration menghasilkan tabel dan index sesuai kamus data | DB | `information_schema` dan `pg_indexes` cocok, termasuk index unik parsial |
| `AT-PP-63` | Menu | Setiap layar terjangkau dari menu atau layar induk | FE | Tangkapan layar setiap butir menu `MVP-*` |
| `AT-PP-64` | Data master | Seeder idempoten dijalankan dua kali | DB | Jumlah baris master sama |
| `AT-PP-65` | `PBJ-DEC-055`, `PBJ-VAL-094` | Saringan `startDate`/`endDate`/`customPeriod` pada setiap daftar; rentang terbalik; periode tak dikenal | API | Hanya data yang dibuat dalam rentang; 422 `PBJ-VAL-094` untuk dua kasus salah; `filters/metadata` memuat `customPeriods` |
| `AT-PP-66` | `PBJ-FE-004`, `PBJ-DEC-056`, `057` | Buka setiap layar daftar Pengadaan | FE | Baris filter satu baris (urutan `PBJ-FE-004`) pada lebar desktop; hero tanpa tombol di luar halaman form/detail; tombol aksi di filter bervarian primary; pengecualian `PBJ-DEC-057` sesuai |
| `AT-PP-67` | `PBJ-DEC-098`, `PBJ-VAL-045` | Pengusul mengajukan rencana untuk unit yang bukan unit HR utamanya | API | 422 `PBJ-VAL-045`; rencana tetap `DRAFT`, tidak ada instance `Wfl` baru |
| `AT-PP-68` | `PBJ-DEC-098` | Rencana diajukan lalu diproses tiga langkah `Wfl` | API | `headApprovalStatus`, `financeReviewStatus`, `finalApprovalStatus`, `currentStepCode` mengikuti langkah berjalan; dokumen `APPROVED` hanya setelah langkah 3 |
| `AT-PP-69` | `PBJ-DEC-101` | Petugas Pengadaan tanpa `ReadAmount` membaca daftar/detail/versi/banding rencana unit lain di tahap Keuangan | API | Dokumen terlihat; seluruh angka `null`, `valuesVisible = false`; `sortBy=estimatedTotal` diabaikan |
| `AT-PP-70` | `PBJ-DEC-101` | Pembaca lintas unit tanpa `Update` mencari rencana unit lain yang masih `DRAFT` atau menunggu Kepala Departemen | API | Tidak muncul di daftar; detail 404 |
| `AT-PP-71` | `PBJ-DEC-101` | Rencana yang sama setelah `APPROVED` | API | Angka tampil untuk Pengadaan |
| `AT-PP-72` | `PBJ-DEC-099` | Keuangan yang ditugaskan mengoreksi 10 @Rp 3.000.000 menjadi 8 @Rp 2.900.000 dengan alasan | API + DB | 200; total baris 23.200.000; riwayat `FINANCE_CORRECT` berisi sebelum–sesudah, alasan, pelaku, waktu; `originalTotal = 30000000` |
| `AT-PP-73` | `PBJ-VAL-046`, `049`, `090`, `PBJ-DEC-102` | (1.6, G-A5) Koreksi oleh petugas Keuangan saat langkah 1 (Kepala Departemen) berjalan; koreksi sesudah langkah Keuangan selesai; oleh petugas Keuangan lain yang tidak ditugaskan; oleh pengusul; dengan `RowVersion` basi | API | 404 tanpa kode (rencana belum terlihat bagi Keuangan sebelum lewat Kepala Departemen); 409 `PBJ-VAL-046`; 403 `PBJ-VAL-046`; 403 `PBJ-VAL-049`; 409 `PBJ-VAL-090`. Sampai 1.5 tertulis "Koreksi saat langkah 1 berjalan → 409"; jalur itu tidak tercapai oleh Keuangan |
| `AT-PP-74` | `PBJ-VAL-002`, `004`, `047`, `048` | Koreksi Qty 0, harga negatif, tanpa alasan, tanpa perubahan | API | 422 dengan kode masing-masing dan `lineNo` |
| `AT-PP-75` | `PBJ-DEC-100` | Petugas Pengadaan (`Update` + `ReadAllUnits`) mengubah dan membatalkan draf unit lain; mencoba hal sama pada `PENDING_APPROVAL` | API | `DRAFT`/`RETURNED`: 200 dan `CANCELLED` dengan riwayat; `PENDING_APPROVAL`: 409 `PBJ-VAL-093` atau 404 |
| `AT-PP-76` | `PBJ-DEC-100` | Batalkan rencana `RETURNED` | API + DB | Instance `Wfl` lama `Cancelled`, rencana `CANCELLED` |
| `AT-PP-77` | `PBJ-DEC-102` | Submenu Pengajuan (tab Pengajuan, Riwayat Pengajuan) dan halaman utama | FE | Tab Pengajuan hanya unit sendiri sebelum lewat Kepala Departemen; Riwayat memuat semua versi unit sendiri; halaman utama memuat rencana yang sudah lewat Kepala Departemen; Edit/Hapus hanya untuk pemegang izin pada `DRAFT`/`RETURNED` |
| `AT-PP-79` | `PBJ-DEC-104` | Lampiran RKB unit lain dibaca pembaca tanpa `ReadAmount` di tahap Keuangan, lalu setelah `APPROVED`; tab Persetujuan dibuka pada tahap Keuangan | API | Tahap Keuangan: daftar lampiran kosong, unduhan 404, persetujuan 200; setelah final: lampiran terdaftar dan dapat diunduh |
| `AT-PP-80` | `PBJ-DEC-103` | Dua unit dengan baris matriks `PBJ-RKB-01` berbeda (jabatan Kepala Departemen masing-masing); unit tanpa baris matriks | API | Tugas langkah 01 jatuh ke pemegang jabatan unit pemohon; unit tanpa baris ditolak saat diajukan, rencana tetap `DRAFT` |
| `AT-PP-78` | `PBJ-DEC-099`, `101` | Halaman Review Keuangan dan tampilan angka tertutup | FE | Nilai awal dan hasil koreksi tampil berdampingan; kolom angka tampil "Tertutup" bila `valuesVisible = false` |
| `AT-PP-81` | `PBJ-DEC-146`, `PBJ-AC-047` | Satu bagian × tahun: v1 `APPROVED` lalu `SUPERSEDED` memuat A, B, C; v2 `APPROVED` berlaku memuat A, B (B dikoreksi Keuangan); v3 revisi `PENDING_APPROVAL` sudah lewat Kepala Departemen menambah D; rencana lain `REJECTED` memuat E | API + DB | `GET need-plans/lines`: A Disetujui penuh, B Disetujui dengan penyesuaian (angka v2, `discussionNote` = alasan koreksi), C Dihapus pada revisi, D Menunggu persetujuan (angka `null`), E Tidak disetujui; setiap `lineKey` muncul sekali |
| `AT-PP-82` | `PBJ-DEC-145`, `147` | `GET need-plans/units` dan `GET need-plans/lines/summary` untuk kelompok `AT-PP-81` | API | `approvedCount` 2, `pendingCount` 1, `historyCount` 2, `totalItemCount` 5, jumlah barang/jasa sesuai `IsGoods`, `approvedTotal` = Σ total A + B; hitungan sama dengan baris `/lines` pada saringan yang sama |
| `AT-PP-83` | `PBJ-DEC-147` | Saringan `neededMonth`, `needType`, `status`, `search`, `departmentId`, `fiscalYear`, halaman; `needType=X` dan `status=X` | API | Baris dan hitungan menyempit sesuai saringan; nilai tak dikenal → 400 |
| `AT-PP-84` | `PBJ-DEC-101`, `PBJ-AC-048` | Pembaca lintas unit tanpa `ReadAmount` dan tanpa `Update`; pembaca tanpa `ReadAllUnits` dari unit lain; pemegang `Update` + `ReadAllUnits` | API | Tanpa `ReadAmount`: baris `PENDING` tanpa angka, kelompok draf/menunggu Kepala Departemen tidak tampil; unit lain tanpa `ReadAllUnits`: 0 baris; pemegang `Update`: kelompok draf tampil dengan `latestStatus` `DRAFT` dan hitungan 0 |
| `AT-PP-85` | `PBJ-DEC-147` | Progres pengadaan: baris disetujui belum dipakai; dipakai PR sebagian; dipakai PR + dialokasikan paket ≥ kuantitas | API | `NOT_STARTED` "Belum diproses", `PARTIAL` "Sebagian diproses", `COMPLETED` "Seluruhnya diproses"; baris bukan disetujui `null` |
| `AT-PP-86` | `PBJ-DEC-145`, `PBJ-AC-046` | Buka Rencana Kebutuhan Tahunan; pindah tab; Lihat Rincian; klik nama barang; Buka Dokumen; Kembali | FE | Kolom, saringan (Kebutuhan hanya di tab rincian), status ringkas, hero bernama bagian dengan Kembali dan Buka Dokumen, panel catatan pembahasan, baris total sesuai saringan; Edit/Hapus tidak ada di baris daftar dan tetap ada di Rincian rencana. **1.6 (`PBJ-DEC-151`):** tab halaman ada di dalam kartu saringan; pilihan Kebutuhan tab Seluruh Rincian berjumlah; layar anak memakai empat kartu ringkasan dan tab Semua/Barang/Jasa, tanpa pilihan Kebutuhan di baris saringan (diuji rinci di `AT-PP-87`) |
| `AT-PP-87` | `PBJ-DEC-151`, `PBJ-AC-049` | Buka Rencana Kebutuhan Tahunan tab Seluruh Rincian; buka Lihat Rincian satu bagian (contoh IGD 2027: 3 barang, 2 jasa); pilih tab Barang lalu Jasa; ganti Status dan Bulan; tekan ↻; buka submenu Pengajuan | FE, API | Tab halaman dan tab Pengajuan/Riwayat Pengajuan berada di dalam kartu saringan. Pilihan Kebutuhan tab Rincian berbunyi "Semua (n) / Barang (n) / Jasa (n)". Di layar anak: empat kartu Total Rincian/Disetujui/Menunggu/Histori sama dengan `totalCount`/`approvedCount`/`pendingCount`/`historyCount` `GET need-plans/lines/summary` untuk saringan dan tab aktif; jumlah tab sama dengan `totalCount` tiga panggilan (`needType` kosong, `GOODS`, `SERVICE`) dan tidak berubah saat tab diganti; berubah saat Status/Bulan diganti; ajakan klik ada di deskripsi kartu saringan; tidak ada pilihan Kebutuhan di baris saringan; ↻ tetap di bagian yang dibuka |

## 7. Isian Jumlah dan Harga Perkiraan (1.8, `PBJ-DEC-154`) · `draft`

Status: `draft`, menunggu approval Pengguna sesi bersama `PBJ-PP-VAL` 1.5 dan `PBJ-PP-API` 1.9. Uji dijalankan dengan
aktor non-SuperAdmin, dan fixture dibuat lewat API. Setiap uji 422 disertai bukti DB bahwa baris tidak berubah. Angka
pada skenario ditulis dengan format Indonesia; di request API, angka dikirim sebagai JSON number bertitik desimal.
Angka yang lebih panjang dari 15 digit dikirim sebagai body JSON mentah, misalnya lewat curl atau Swagger, bukan dari
objek JavaScript. Objek JavaScript dapat mengubah angka sepanjang itu sebelum terkirim.

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-PP-93` | `PBJ-DEC-154` b, c; `PBJ-AC-051` | Simpan rencana kebutuhan draf berisi tiga baris: MRI 1 unit × Rp 25.000.000.000; sarung tangan 100.000 pasang × Rp 2.000; kapas 0,125 kg × Rp 85.000. Lalu Ajukan | API, DB | Simpan 201, Ajukan 200. `PrcNeedPlanLine` menyimpan `Quantity` 1,0000 / 100000,0000 / 0,1250 dan `EstimatedUnitPrice` persis seperti dikirim. `EstimatedTotal` baris Rp 25.000.000.000 / Rp 200.000.000 / Rp 10.625. Tidak ada pembulatan |
| `AT-PP-94` | `PBJ-DEC-154` c, d, e; `PBJ-AC-051`; `PBJ-VAL-003`, `013`, `014`, `015` | `PUT need-plans/{id}` dengan satu pelanggaran per percobaan: (a) 1,5 unit di baris 1; (b) 0,12345 kg di baris 3; (c) Harga 12500,50 di baris 2; (d) Jumlah 100.000.000.000.000 (15 digit bulat); (e) Harga 10.000.000.000.000.000 (17 digit); (f) Jumlah 99.999.999.999.999 × Harga 9.999.999.999.999.999; (g) dua baris yang masing-masing bernilai Rp 6.000.000.000.000.000 | API, DB | (a) 422 `PBJ-VAL-003`, `lineNo` 1; (b) 422 `PBJ-VAL-013`, `lineNo` 3; (c) 422 `PBJ-VAL-014`, `lineNo` 2; (d), (e), (f) 422 `PBJ-VAL-015` dengan pesan Jumlah, Harga, dan nilai baris; (g) 422 `PBJ-VAL-015` pesan total dokumen, `lineNo` `null`. Tidak ada jawaban 500. `RowVersion` dan baris di DB tidak berubah |
| `AT-PP-95` | `PBJ-DEC-154` a; `PBJ-AC-051` | Ulangi kasus (a)–(c), (f), dan (g) `AT-PP-94` pada: Simpan dan Ajukan PR; koreksi Keuangan (`POST need-plans/{id}/finance-corrections`); Simpan dan Ajukan rencana paket (alokasi 1,5 untuk satuan unit, alokasi 0,12345 untuk satuan kg); catat cek stok (Dipenuhi 1,5 unit; Tersedia 0,12345 kg). Cek stok hanya bila disetujui saat approval | API, DB | Kode dan `lineNo` sama dengan `AT-PP-94` sesuai nomor baris tiap dokumen. Galat `PBJ-VAL-002` dan `003` pada Simpan PR mengisi `lineNo`. Rencana paket tidak pernah menjawab `PBJ-VAL-014`. Baris DB tidak berubah |
| `AT-PP-96` | `PBJ-DEC-154` g; `PBJ-AC-051` | Data lama: rencana kebutuhan `APPROVED` dan PR draf yang memuat 1,5 unit atau harga bersen, dibuat lewat API pada build sebelum amendment, atau baris dev yang sudah ada. (a) Buka GET. (b) Buat revisi dari rencana `APPROVED`. (c) `PUT` revisi tanpa memperbaiki baris lama. (d) Ajukan PR draf lama tanpa menyimpan ulang. (e) Perbaiki baris, lalu Simpan dan Ajukan | API, DB | (a) Nilai lama tampil apa adanya. (b) 201; baris disalin apa adanya. (c) 422 `PBJ-VAL-003` atau `014` pada baris lama. (d) 422 dengan kode yang sama. (e) Berhasil. Tidak ada baris lain yang diubah server. Bila fixture data lama tidak dapat dibuat tanpa SQL tulis, catat `NOT FEASIBLE` beserta alasannya |
| `AT-PP-97` | `PBJ-DEC-154` e, f; `PBJ-AC-051`; `03-frontend-architecture.md` amandemen 17 Desember | Layar Rincian rencana draf: tempel "1234567,5" ke Jumlah bersatuan unit; ketik "0,12345" untuk kg; tempel "Rp 12.500,50" ke Harga; ketik "2.5" dan "-5" ke Jumlah; isi MRI Rp 25.000.000.000 × 1; tekan Simpan; pindah fokus dari isian sah "12500" | FE | Setiap teks tampil persis seperti diketik atau ditempel, dengan pesan aturan di sampingnya. Simpan tidak mengirim request selama ada isian salah (dibuktikan lewat jaringan Playwright). Setelah semua diperbaiki, Simpan berhasil. Isian sah "12500" menjadi "Rp 12.500" saat kehilangan fokus, dan payload berisi 12500. Tidak ada digit yang dipotong. Batas `f4402a80b` (6/2/10 digit) tidak berlaku lagi |
| `AT-PP-98` | `PBJ-DEC-154` a, e, g; `PBJ-AC-051` | Ulangi pola `AT-PP-97` di Review Keuangan, Form/Detail PR beserta isian cek stok, Detail Rencana Paket, dan isian "Jumlah dialokasikan" di Konsolidasi. Buka editor revisi yang memuat baris lama (`AT-PP-96`). Buka dokumen yang sudah diajukan. Simulasikan jawaban 422 `PBJ-VAL-015` dengan `lineNo` 2 dan tanpa `lineNo` (Playwright route) | FE | Perilaku sama di semua layar. Baris lama langsung ditandai saat editor terbuka. Tampilan baca-saja tidak menandai apa pun. Jawaban 422 menandai baris 2 atau total dokumen dengan pesan server, isian lain tidak dikosongkan, dan dokumen tidak dimuat ulang |

Uji batas layar 15 digit (`PBJ-PP-API` 1.9, "Batas angka di layar") ditambahkan ke `AT-PP-97` bila batas itu disetujui
saat approval. Contoh kasusnya: tempel "1234567890123456" ke Harga. Isian tampil apa adanya dengan pesan batas layar,
dan Simpan tertahan.
