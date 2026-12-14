# Kontrak & Pelaksanaan — Matriks Uji Penerimaan

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-TEST` · `last_changed_in: 1.2` · status **`approved`** · `approved_by` pengguna sesi · `approved_at` 2026-12-14 (`PBJ-DEC-150`). Versi 1.0: `approved`, `approved_by` pengguna sesi, `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `PBJ-AC-038`..`045`; `PBJ-KP-STATE`, `-VAL`, `-PERM`, `-INT` 1.0. **1.2:** `PBJ-KP-PERM` 1.1 bagian 4.1; `PBJ-DEC-142`, `143`, `149`; `FR-KP-063`..`065`; `03-frontend-architecture.md` amandemen A-1 bagian 4.4 |
| Lingkungan uji | `QuilvianNewDevSukma`; aktor non-SuperAdmin dibuat lewat API; matriks `Wfl` uji dipasang lalu dikembalikan (pola `AT-PS`); paket `ORDERED` disiapkan lewat alur `pemilihan-penyedia` |

## Riwayat versi

| Versi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| 1.0 | 3 Desember 2026 | `approved` (`PBJ-DEC-140`) | `AT-KP-01`..`64` |
| 1.2 | 11 Desember 2026 | `approved` (`PBJ-DEC-150`, 14 Desember 2026) | Bagian 7 baru: `AT-KP-65`..`68` lampiran addendum, pemeriksaan, dan NCR di layar. Bagian 1–6 tidak berubah. Isi tidak berubah di 1.1 |

Jenis test: **API** = panggilan endpoint + pemeriksaan DB baca-saja; **Layar** = uji layar dengan aktor berizin; **Build** =
build/QBE/EF.

## 1. Kontrak dan persetujuan

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-01` | `PBJ-AC-038` | Buat kontrak untuk paket `AWARDED` | API | 409 `PBJ-VAL-161` |
| `AT-KP-02` | `PBJ-AC-038`, `PBJ-DEC-115` | Buat kontrak paket `ORDERED` Rp 41.250.000 | API | 201; `originalValue` = nilai penetapan; barang tersalin; jenis `SPK` dari aturan contoh |
| `AT-KP-03` | `PBJ-DEC-122` | Buat kontrak kedua untuk paket yang sama | API | 409 `PBJ-VAL-162` |
| `AT-KP-04` | `PBJ-DEC-112` | Nonaktifkan semua aturan, buat kontrak | API | 422 `PBJ-VAL-163` |
| `AT-KP-05` | `PBJ-DEC-129`, `012` | Σ kuantitas tahap ≠ kuantitas barang; Σ termin ≠ nilai | API | 422 `PBJ-VAL-165`; 422 `PBJ-VAL-166` |
| `AT-KP-06` | `PBJ-DEC-038` pola | Ajukan saat `PBJ-KTR` tidak aktif | API | 409 `PBJ-VAL-091`; status tetap `DRAFT` |
| `AT-KP-07` | `PBJ-DEC-130` | Disetujui, dikembalikan, ditolak; sesudah ditolak buat kontrak baru | API + Layar | `ACTIVE`; `RETURNED`; `REJECTED` dan kontrak baru diterima |
| `AT-KP-08` | `PBJ-DEC-007` | Pengaju menyetujui kontraknya sendiri | API | Ditolak; tidak ada tugas bagi pengaju |

## 2. Monitoring dan termin

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-10` | `PBJ-DEC-119` | Geser tahap 1 dari 10 ke 20 Mei (akhir 31 Mei); lalu ke 5 Juni | API | 200 + jejak `MANUAL`; 422 `PBJ-VAL-167` |
| `AT-KP-11` | `PBJ-DEC-119` | Tanggal janji lewat tanpa BAST | API + Layar | Tahap "terlambat n hari" di daftar Keterlambatan |
| `AT-KP-12` | `PBJ-DEC-118`, `D-KP-04` | BAST pertama tercatat; lalu pemeriksaannya dibatalkan | API | Termin syarat `BAST_COUNT = 1` → `CONDITION_MET`; kembali `PLANNED` |
| `AT-KP-13` | `PBJ-DEC-118` | Status bayar termin | API | "Belum tersedia" (Finance belum dapat mencari PO menurut nomor) |

## 3. Pemeriksaan, BAST, NCR

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-20` | `PBJ-AC-042` | Pencatat kontrak mencatat pemeriksaan | API + Layar | 403 `PBJ-VAL-171` |
| `AT-KP-21` | `PBJ-AC-043` | Pemeriksaan barang tanpa GR; GR yang sama dua kali di paket yang sama | API | 422 `PBJ-VAL-172`; 409 `PBJ-VAL-173` |
| `AT-KP-22` | `D-KP-03` | 10 dikirim: 8 diterima, 2 ditolak + NCR kritis | API | Pemeriksaan, BAST (8 unit, urutan 1), NCR kritis terbuka |
| `AT-KP-23` | `D-KP-03` | Seluruh kiriman ditolak tanpa NCR kritis | API | 422 `PBJ-VAL-175` |
| `AT-KP-24` | `PBJ-DEC-129` | Diterima melebihi sisa kuantitas | API | 422 `PBJ-VAL-174` |
| `AT-KP-25` | `PBJ-DEC-120` | Tutup NCR tanpa catatan; dengan catatan | API | 422 `PBJ-VAL-179`; `CLOSED` |
| `AT-KP-26` | `D-KP-05` | Batalkan pemeriksaan yang NCR-nya masih terbuka | API | 409 `PBJ-VAL-178` |
| `AT-KP-27` | `PBJ-DEC-129` | Jasa dua tahap, hasil tahap 1 "diterima dengan catatan" | API | BAST jasa urutan 1; tahap 1 diserahterimakan |

## 4. Addendum

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-30` | `PBJ-AC-039` | Addendum nilai dengan termin belum disesuaikan | API | 422 `PBJ-VAL-166` |
| `AT-KP-31` | `PBJ-DEC-116` | Addendum menaikkan nilai melewati sisa pagu salah satu unit | API | `isOverBudget: true`; instance `Wfl` memuat langkah `PBJ_OVER_BUDGET` |
| `AT-KP-32` | `PBJ-AC-040` | Addendum +10% disetujui (IGD 10, Rawat Inap 5) | API + DB | Komitmen `PBJ_PACKAGE_AWARD` per unit naik proporsional; Σ = nilai kontrak baru; termin dan tahap diganti |
| `AT-KP-33` | `PBJ-DEC-116` | Kuantitas baru < kuantitas sudah ber-BAST | API | 422 `PBJ-VAL-170` |
| `AT-KP-34` | `G-K09` | Addendum kedua saat addendum pertama masih berjalan | API | 409 `PBJ-VAL-168` |
| `AT-KP-35` | `PBJ-DEC-094` pola | Addendum disetujui saat garis pagu unit belum ada; pagu disusun; sinkron ulang | API | Tetap `PENDING_APPROVAL` + riwayat `APPLY_FAILED`; sesudah sinkron `APPROVED` |

## 5. Penyelesaian dan pemutusan

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-40` | `PBJ-AC-041` | Selesaikan saat 5 unit belum ber-BAST | API | 422 `PBJ-VAL-176` |
| `AT-KP-41` | `PBJ-DEC-121` | Semua ber-BAST, tanpa NCR kritis terbuka | API + Layar | `COMPLETED` langsung; tidak dapat dibuka ulang (409 `PBJ-VAL-160` untuk aksi apa pun) |
| `AT-KP-42` | `PBJ-DEC-120` | Semua ber-BAST, NCR kritis terbuka; pengecualian disetujui | API | `COMPLETION_PENDING_APPROVAL` → `COMPLETED` |
| `AT-KP-43` | `PBJ-AC-044` | Pemutusan disetujui saat 5 dari 15 unit ber-BAST | API + DB | `TERMINATED`; komitmen aktif Σ = Rp 13.750.000; termin belum terpenuhi `NOT_APPLICABLE`; baris PR tidak muncul di daftar siap paket |
| `AT-KP-44` | `PBJ-DEC-126` | Pemutusan ditolak | API | Kembali `ACTIVE`; komitmen tidak berubah |

## 6. Hak akses, cakupan, fondasi

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-50` | `PBJ-AC-045` | Pemeriksa dan unit peminta tanpa `ReadPrice` membuka detail, termin, addendum | API (respons mentah) | Tidak ada nilai uang; `canViewPrice: false` |
| `AT-KP-51` | Cakupan unit | Pengguna unit lain tanpa `ReadAllUnits` membuka kontrak | API | 404 |
| `AT-KP-52` | `PBJ-DEC-125` | Butir menu PO dan Serah Terima Barang oleh pengguna tanpa izin Finance | Layar | Daftar nomor PO/GR tampil; tautan Finance tidak tampil |
| `AT-KP-60` | `PBJ-DEC-123` | Registry submodule `Contract` `ACTIVE` sebelum model pertama | Build | Baris registry; QBE Strict `PASS` |
| `AT-KP-61` | — | Build backend dan frontend | Build | Berhasil |
| `AT-KP-62` | Kamus data | Skema 15 tabel cocok dengan `data/data-dictionary.md` | Build | Migration + snapshot; index dan CHECK bagian 7 |
| `AT-KP-63` | `PBJ-FE-001`, `PBJ-DEC-114` | Setiap layar `-01`..`-17` terjangkau dari butir menu atau layar induk | Layar | Tangkapan layar per butir menu |
| `AT-KP-64` | — | Seeder aturan contoh dan empat definisi `Wfl` idempoten | API + DB | Dua kali jalan tanpa duplikat |

## 7. Lampiran dokumen pelaksanaan (1.2)

Fixture lewat API dengan aktor non-SuperAdmin: Tim Pengadaan (`ProcurementContractAddendum : Update`, `ProcurementAttachment :
Read, Upload`, `ReadPrice`), pemeriksa (`ProcurementInspection : Create`, `ProcurementNonConformance : Create`,
`ProcurementAttachment : Read, Upload`, tanpa `ReadPrice`), dan pembaca tanpa `ReadPrice`. Kontrak `ACTIVE` lewat matriks
`Wfl` uji yang dipasang lalu dicabut; data uji dibersihkan (soft-delete).

| ID | Requirement | Skenario | Jenis | Bukti yang diharapkan |
| --- | --- | --- | --- | --- |
| `AT-KP-65` | `FR-KP-063`, `PBJ-KP-PERM` 1.1 bagian 4.1 | Addendum draf dari kontrak `ACTIVE`: Tim Pengadaan mengunggah naskah berkategori `ADDENDUM` di Detail Addendum, lalu mengajukan; pembaca tanpa `ReadPrice` membuka addendum yang sama | Layar | Unggah 201 dan berkas tampil; sesudah diajukan panel hanya baca; pembaca tanpa `ReadPrice` hanya ditawari Lainnya dan tidak melihat naskah |
| `AT-KP-66` | `FR-KP-064`, `PBJ-DEC-149` | Pemeriksaan `RECORDED`: pemeriksa mengunggah `FOTO` dari tombol Lampiran baris pemeriksaan di tab Pemeriksaan & BAST, lalu `BAST` dari Detail BAST; pemeriksaan yang seluruhnya ditolak (tanpa BAST) membuka Lampiran dari tab | Layar | Unggah 201 ×2; daftar lampiran pemeriksaan sama di `-03` dan `-14`; pemeriksaan tanpa BAST punya tombol Lampiran |
| `AT-KP-67` | `FR-KP-065`, `PBJ-DEC-143` | NCR `OPEN`: pemeriksa mengunggah dua `FOTO` di Detail NCR, lalu menutup NCR | Layar | Unggah 201 ×2; sesudah ditutup panel hanya baca dan kedua foto tetap dapat diunduh |
| `AT-KP-68` | `FR-KP-063`..`065`, `PBJ-FE-003` | Jendela tertutup dan tolakan server: (a) pemeriksaan `CANCELLED` dan kontrak `COMPLETED` → panel `-03`, `-14`, `-15` hanya baca; (b) Tim Pengadaan tanpa `ProcurementInspection : Create` membuka pemeriksaan `RECORDED` → hanya baca; (c) berkas palsu → 422 `PBJ-VAL-081`; (d) pemeriksaan dibatalkan di tab lain lalu unggah dari layar yang masih terbuka → 409 `PBJ-VAL-083` | Layar | (a), (b) tanpa tombol Unggah, Ganti versi, Tarik; unduh 200. (c), (d) pesan server tampil di panel; sesudah 409 dokumen dimuat ulang dan panel menjadi hanya baca |
