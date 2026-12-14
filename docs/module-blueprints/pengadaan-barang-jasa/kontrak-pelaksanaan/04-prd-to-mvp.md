# Kontrak & Pelaksanaan — PRD ke MVP

## 1. Identitas dokumen

| Field | Nilai |
| --- | --- |
| Produk / modul | Quilvian · Pengadaan Barang & Jasa (`PBJ-BP-001`) · sub-modul `kontrak-pelaksanaan` (`PBJ-KP`) |
| Kontrak | `PBJ-KP-MVP` · `last_changed_in: 1.2` · status **`approved`** · `approved_by` pengguna sesi · `approved_at` 2026-12-14 (`PBJ-DEC-150`). Versi 1.0: `approved`, `approved_by` pengguna sesi, `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Repository target | `NewQuilvianSystemBackend` @`b6e8a7af`, `V2QuilvianSystemFrontendDev` @`9e5b174e2` |
| Cakupan | K-08 SPK/Kontrak/Termin/Addendum/Arsip, K-09 Monitoring, K-10 Pemeriksaan/BAST/NCR/Penyelesaian: dari paket "Sudah dipesan" sampai paket selesai atau diputus |

### Riwayat versi

| Versi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| 1.0 | 3 Desember 2026 | `approved` (`PBJ-DEC-140`) | PRD awal |
| 1.2 | 11 Desember 2026 | `approved` (`PBJ-DEC-150`, 14 Desember 2026) | `EPIC KP-07`: `FR-KP-062` menyebut jendela unggah arsip (`PBJ-DEC-142`); `FR-KP-063`..`065` baru untuk lampiran addendum, pemeriksaan, dan NCR di layar (`PBJ-DEC-143`, `149`; `PBJ-KP-PERM` 1.1 bagian 4.1). `UAT-KP-13`..`15`, satu butir Definition of Done, dan catatan pengiriman di bagian 20. Masukan: `03-frontend-architecture.md` amandemen A-1. Tanpa kemampuan, entity, endpoint, atau izin baru. Nomor versi mengikuti set kontrak; isi PRD tidak berubah di 1.1 |

## 2. Ringkasan eksekutif

Sesudah vendor ditetapkan dan PO dibuat di BLM, rumah sakit belum punya catatan resmi di Quilvian tentang SPK/kontrak, jadwal
kirim, pemeriksaan, dan serah terima. Sub-modul ini mencatat kontrak dari paket yang sudah dipesan, memantau kiriman dan pekerjaan
per tahap, mencatat pemeriksaan dan BAST bersama unit penerima, mengelola ketidaksesuaian, dan menutup paket. Addendum dan
pemutusan menyesuaikan komitmen pagu secara otomatis. Utang dan pembayaran tetap di Finance.

## 3. Masalah produk

| Masalah | Akibat hari ini |
| --- | --- |
| Kontrak dan SPK disimpan di luar sistem | Tidak terlihat kontrak mana yang berjalan, kapan berakhir, berapa nilainya |
| Keterlambatan vendor tidak tercatat | Evaluasi vendor hanya mengandalkan ingatan (`PBJ-DEC-044`) |
| Pemeriksaan barang tidak terhubung ke paket | Barang cacat bisa diterima tanpa jejak tindak lanjut |
| Addendum tidak menyesuaikan pagu | Sisa pagu unit tidak sesuai kenyataan |
| Vendor gagal di tengah jalan | Paket dan komitmennya menggantung |

## 4. Visi produk

Setiap paket yang dipesan punya satu kontrak yang dapat ditelusuri sampai BAST terakhir: siapa memeriksa, apa yang ditolak, apa
tindak lanjutnya, dan berapa komitmen pagu yang tersisa.

## 5. Batas MVP

| Titik | Isi |
| --- | --- |
| Mulai | Paket `ORDERED` (nomor PO BLM tercatat, `PBJ-DEC-111`) |
| Akhir | Kontrak `COMPLETED` (paket selesai) atau `TERMINATED` (paket selesai sebagian) |
| Di luar | PO/GR (BLM), utang dan pembayaran (Finance), register aset, penilaian vendor per kontrak (`manajemen-vendor`) |

## 6. Pelaku sasaran

| Pelaku | Kebutuhan |
| --- | --- |
| Tim Pengadaan | Mencatat kontrak, jadwal, termin, addendum; memantau; menyelesaikan |
| Manajer Pengadaan | Menyelesaikan dan memutus kontrak; mengatur aturan SPK/Kontrak |
| Pemeriksa (teknisi, apoteker, unit pemakai) | Memeriksa kiriman, mencatat BAST dan NCR |
| Penyetuju | Menyetujui kontrak, addendum, pemutusan, pengecualian |
| Keuangan | Melihat termin dan nilai kontrak |
| Unit Peminta | Melihat status dan jadwal kebutuhannya (tanpa nilai) |

## 7. Pemilihan kemampuan MVP

| Kemampuan | ID asal | Disposisi | Keputusan |
| --- | --- | --- | --- |
| Mesin persetujuan | `PBJ-CAP-001` | `EXISTING / REUSE` | `PBJ-DEC-007` |
| Nomor dokumen | `PBJ-CAP-003`, `037` | `EXISTING / REUSE` | — |
| Lampiran arsip | `PBJ-CAP-004`, `038` | `EXTEND` | `PBJ-DEC-012` |
| Kontrak, termin, addendum | `PBJ-CAP-031` | `MISSING / NEW` | `PBJ-DEC-012`, `111`, `112`, `115`..`118`, `128`, `130` |
| Pemeriksaan, BAST, NCR, penyelesaian | `PBJ-CAP-032` | `MISSING / NEW` | `PBJ-DEC-013`, `113`, `120`..`122`, `129` |
| Monitoring | `PBJ-CAP-033` | `MISSING / NEW` | `PBJ-DEC-114`, `119` |
| Paket `ORDERED` | `PBJ-CAP-034` | `EXTEND` (`pemilihan-penyedia`) | `PBJ-DEC-111` |
| Komitmen pagu | `PBJ-CAP-035` | `EXTEND` (`pemilihan-penyedia`) | `PBJ-DEC-117`, `126` |
| Persetujuan kontrak/addendum | `PBJ-CAP-036` | `EXTEND` (definisi baru) | `PBJ-DEC-116`, `126` |
| Registry submodule | `PBJ-CAP-040` | `MISSING / NEW` | `PBJ-DEC-123` |

## 8. Kemampuan yang ditunda

| Kemampuan | Alasan | Pengganti selama MVP |
| --- | --- | --- |
| Status bayar termin dari Finance | Finance belum dapat mencari PO menurut nomor dan data BLM belum masuk (`PBJ-CAP-014`, `016`, `FIN-OQ-141`) | Tampil "Belum tersedia"; Keuangan melihat di Finance |
| Pencocokan nomor GR ke GR Finance | `PBJ-CAP-039` | Nomor GR disimpan sebagai teks, unik per paket |
| Denda keterlambatan | `PBJ-DEC-119` | Jumlah hari terlambat |
| Data jaminan, uang muka, retensi | `PBJ-DEC-128` | Arsip lampiran |
| NCR garansi sesudah selesai | `PBJ-DEC-121` | Di luar sistem |
| Notifikasi aktif (jatuh tempo kirim) | `PBJ-OQ-015` | Tanda di daftar Jadwal Kirim dan Keterlambatan |
| Evaluasi vendor per kontrak | `manajemen-vendor` `S-V7` | Data keterlambatan dan NCR tersedia (`PBJ-KP-INT` bagian 3) |

## 9. Alur bisnis target

`flowcharts/00-alur-utama.md` (normal), `flowcharts/kontrak-dan-addendum.md`, `flowcharts/pemeriksaan-dan-penyelesaian.md`.

## 10. Epic dan functional requirement

### `EPIC KP-01` — Konfigurasi · disposisi `MISSING / NEW`

- **FR-KP-001** Admin mengelola aturan SPK/Kontrak per metode dan rentang nilai; rentang aktif bermetode sama tidak tumpang tindih (`PBJ-DEC-112`).
- **FR-KP-002** Aturan contoh `IsSample` tersedia sampai SOP (`PBJ-OQ-042`).

### `EPIC KP-02` — Kontrak dan persetujuan · disposisi `MISSING / NEW` + `EXTEND` (`pemilihan-penyedia`)

- **FR-KP-010** Kontrak dibuat hanya dari paket `ORDERED` tanpa kontrak hidup; barang dan nilai disalin dari penetapan (`PBJ-DEC-111`, `115`, `122`).
- **FR-KP-011** Jenis SPK/Kontrak ditentukan aturan (`PBJ-DEC-112`).
- **FR-KP-012** Data minimum, jadwal bertahap, dan termin dengan Σ = nilai (`PBJ-DEC-012`, `128`, `129`).
- **FR-KP-013** Persetujuan `PBJ-KTR`; dikembalikan/ditarik/ditolak mengikuti pola penetapan (`PBJ-DEC-130`).

### `EPIC KP-03` — Monitoring · disposisi `MISSING / NEW`

- **FR-KP-020** Daftar pesanan, jadwal kirim, progres jasa, keterlambatan (dihitung), perubahan jadwal, kendala (`PBJ-DEC-114`, `119`).
- **FR-KP-021** Geser jadwal dalam masa kontrak beralasan; melewati akhir kontrak wajib addendum (`PBJ-DEC-119`).
- **FR-KP-022** Termin "syarat terpenuhi" dari jumlah BAST; status bayar "Belum tersedia" di MVP (`PBJ-DEC-118`).

### `EPIC KP-04` — Pemeriksaan, BAST, NCR · disposisi `MISSING / NEW`

- **FR-KP-030** Pemeriksaan barang dengan nomor GR wajib dan unik per paket; jasa per tahap (`PBJ-DEC-113`, `129`).
- **FR-KP-031** Pemeriksa ≠ pencatat kontrak (`PBJ-DEC-122`).
- **FR-KP-032** BAST dua pihak untuk yang diterima; NCR Kritis/Minor untuk yang tidak sesuai; seluruhnya ditolak wajib NCR kritis (`PBJ-DEC-120`, `D-KP-03`).
- **FR-KP-033** NCR ditutup pemeriksa dengan catatan tindak lanjut (`PBJ-DEC-120`).

### `EPIC KP-05` — Addendum · disposisi `MISSING / NEW` + `EXTEND` (`pemilihan-penyedia`)

- **FR-KP-040** Addendum nilai, waktu, lingkup barang kontrak yang ada; termin usulan Σ = nilai usulan; kuantitas ≥ yang sudah diterima (`PBJ-DEC-116`, `D-KP-02`).
- **FR-KP-041** Kenaikan yang melewati sisa pagu menambah langkah bersyarat, tidak ditolak (`PBJ-DEC-116`).
- **FR-KP-042** Addendum disetujui memperbarui komitmen penetapan per unit (`PBJ-DEC-117`).

### `EPIC KP-06` — Penyelesaian dan pemutusan · disposisi `MISSING / NEW`

- **FR-KP-050** Selesai bila semua ber-BAST dan tanpa NCR kritis terbuka; pengecualian lewat `Wfl`; tidak dapat dibuka ulang (`PBJ-DEC-120`, `121`).
- **FR-KP-051** Pemutusan lewat persetujuan; komitmen = nilai ber-BAST; termin belum terpenuhi tidak berlaku; sisa kebutuhan lewat PR baru (`PBJ-DEC-126`, `127`).

### `EPIC KP-07` — Tampilan baca, akses, arsip · disposisi `MISSING / NEW` + `EXTEND` (lampiran)

- **FR-KP-060** Nilai tertutup tanpa izin baca harga, di respons server (`PBJ-DEC-131`).
- **FR-KP-061** Tampilan baca PO dan GR di Pengadaan; tautan Finance hanya bila berizin (`PBJ-DEC-125`).
- **FR-KP-062** Arsip kontrak dengan kategori tetap; kategori bernilai tertutup harga. Unggah dan tarik selama kontrak Draf,
  Dikembalikan, atau Aktif; selain itu hanya baca (`PBJ-DEC-142`; teks 1.2, perilaku sudah dikirim `FE-PBJ-KP-009`).
- **FR-KP-063** (1.2) Naskah addendum dan berkas pendukungnya dapat dilampirkan di Detail Addendum selama addendum Draf atau
  Dikembalikan dan kontraknya Aktif, oleh pemegang `ProcurementContractAddendum : Update`. Kategori Naskah addendum tertutup
  harga (`PBJ-DEC-131`). Disposisi `EXTEND` (panel lampiran `Common`; backend sudah tersedia di `BE-PBJ-KP-005`).
- **FR-KP-064** (1.2) Foto, BAST bertanda tangan, dan berkas lain dapat dilampirkan ke pemeriksaan dari baris pemeriksaan di
  tab Pemeriksaan & BAST Detail Kontrak dan dari Detail BAST, selama pemeriksaan Tercatat dan kontraknya belum final, oleh
  pemegang `ProcurementInspection : Create` (`PBJ-DEC-143`, `149`). Disposisi `EXTEND`.
- **FR-KP-065** (1.2) Foto dan berkas lain dapat dilampirkan di Detail NCR selama NCR Terbuka dan kontraknya belum final, oleh
  pemegang `ProcurementNonConformance : Create` (`PBJ-DEC-143`). Disposisi `EXTEND`.

## 11. Model status yang diusulkan

`contracts/state-transition-matrix.md`: kontrak (9 status), addendum (5), termin (3), pemeriksaan/BAST (2), NCR (2), kendala (2).

## 12. Sasaran arsitektur

`02-backend-architecture.md`: 15 tabel baru di submodule `Contract` (`Prc`) dan `MasterData` (`Mst`); 6 controller; 8 service;
4 definisi `Wfl`; 6 deret nomor; empat metode baru di `pemilihan-penyedia`.

## 13. Sasaran kemampuan API

`contracts/api-contract.md`: 5 grup transaksi + 1 master (9 endpoint baku).

## 14. Matriks kewenangan

`contracts/permission-audit-matrix.md`: 5 resource, penanda `ReadAllUnits` dan `ReadPrice`, bundel peran (`PBJ-DEC-139`).

## 15. Batas integrasi dan billing

Tidak ada tagihan pasien. Konsekuensi uang hanya komitmen pagu lewat service pemilik (`PBJ-DEC-117`, `126`); termin informatif
(`PBJ-DEC-012`). PO, GR, faktur, dan pembayaran tetap di BLM/Finance (`PBJ-DEC-001`).

## 16. Guardrail regulasi

Kontrak RS swasta mengikuti SOP internal (`PBJ-DEC-006`, `112`). Barang alkes/obat cacat tidak boleh lolos: NCR kritis menahan
penyelesaian kecuali pengecualian disetujui (`PBJ-DEC-013`, `120`).

## 17. Kebutuhan non-fungsional

| ID | Kebutuhan |
| --- | --- |
| `NFR-KP-001` | Nilai tidak masuk payload log |
| `NFR-KP-002` | Tanggal tanpa zona = WIB |
| `NFR-KP-003` | Daftar memakai saringan standar `PBJ-FE-004` dan halaman ≤ 100 baris |
| `NFR-KP-004` | Aksi status idempoten (versi data, `Idempotency-Key` pada ajukan) |
| `NFR-KP-005` | Respons daftar ≤ 2 detik untuk 1.000 kontrak di dev |

## 18. Skenario UAT

| ID | Epic | Jalur | Skenario | Hasil yang diharapkan |
| --- | --- | --- | --- | --- |
| `UAT-KP-01` | KP-01 | Berhasil | Admin mengganti aturan contoh dengan aturan SOP | Aturan baru aktif; contoh nonaktif |
| `UAT-KP-02` | KP-02 | Berhasil | Tim Pengadaan mencatat SPK kursi roda dua tahap dan dua termin, lalu disetujui | SPK berjalan; nomor `SPK-…` |
| `UAT-KP-03` | KP-02 | Gagal | Mencatat kontrak untuk paket yang belum dipesan | Ditolak "hanya untuk paket yang sudah dipesan" |
| `UAT-KP-04` | KP-03 | Berhasil | Tahap 1 terlambat 3 hari | Tampil di Keterlambatan "terlambat 3 hari" |
| `UAT-KP-05` | KP-03 | Gagal | Menggeser jadwal melewati akhir kontrak tanpa addendum | Ditolak, diminta addendum waktu |
| `UAT-KP-06` | KP-04 | Berhasil | Teknisi memeriksa 10 kursi roda: 8 baik, 2 rusak | BAST 8 unit; NCR kritis 2 unit "ganti" |
| `UAT-KP-07` | KP-04 | Gagal | Pencatat kontrak mencoba memeriksa | Ditolak |
| `UAT-KP-08` | KP-05 | Berhasil | Addendum menambah satu kunjungan pemeliharaan AC melewati sisa pagu | Langkah "melewati pagu" muncul; setelah disetujui komitmen naik |
| `UAT-KP-09` | KP-05 | Gagal | Addendum mengurangi kuantitas di bawah yang sudah diterima | Ditolak |
| `UAT-KP-10` | KP-06 | Berhasil | Menyelesaikan kontrak dengan NCR kritis terbuka lewat pengecualian | Pengecualian disetujui; kontrak selesai |
| `UAT-KP-11` | KP-06 | Berhasil | Memutus kontrak sesudah 5 dari 15 unit diterima | Kontrak diputus; komitmen menjadi nilai 5 unit |
| `UAT-KP-12` | KP-07 | Berhasil | Unit peminta membuka kontraknya | Status dan jadwal tampil tanpa nilai |
| `UAT-KP-13` | KP-07 | Berhasil | Teknisi melampirkan BAST bertanda tangan dari Detail BAST-000004 dan dua foto rangka bengkok ke NCR-000003 yang masih terbuka | Berkas tersimpan dan tampil di lampiran pemeriksaan PMR-000007 dan di NCR-000003 |
| `UAT-KP-14` | KP-07 | Gagal | Teknisi mencoba menambah foto ke NCR yang sudah ditutup, dan ke pemeriksaan sesudah kontrak Selesai | Tombol unggah tidak tersedia; lampiran lama tetap dapat diunduh |
| `UAT-KP-15` | KP-07 | Berhasil | Tim Pengadaan melampirkan naskah addendum bertanda tangan ke addendum draf, lalu mengajukannya | Naskah tersimpan; sesudah diajukan, lampiran hanya dapat dibaca |

## 19. Definition of Done

| Butir | Jawaban |
| --- | --- |
| Registry submodule `Contract` `ACTIVE` sebelum model pertama | ya / belum (`AT-KP-60`) |
| Satu paket berjalan dari `ORDERED` sampai kontrak `COMPLETED` di dev | ya / belum (`AT-KP-02`, `07`, `22`, `41`) |
| Pemeriksa ≠ pencatat kontrak; pengaju ≠ penyetuju | ya / belum (`AT-KP-20`, `08`) |
| Komitmen = nilai kontrak sesudah addendum; = nilai ber-BAST sesudah pemutusan | ya / belum (`AT-KP-32`, `43`) |
| NCR kritis menahan penyelesaian tanpa pengecualian | ya / belum (`AT-KP-42`) |
| Nilai tertutup tanpa izin baca harga | ya / belum (`AT-KP-50`) |
| Seeder idempoten; aturan contoh terisi | ya / belum (`AT-KP-64`) |
| Setiap layar terjangkau dari menu atau layar induk | ya / belum (`AT-KP-63`) |
| Lampiran addendum, pemeriksaan, dan NCR dapat diunggah dari layar selama jendela unggah terbuka, dan hanya dibaca di luarnya (1.2) | ya / belum (`AT-KP-65`..`68`) |
| Build backend dan frontend sukses; skema sesuai kamus data | ya / belum (`AT-KP-61`, `62`) |
| Regresi `pemilihan-penyedia` sesudah empat metode integrasi baru | ya / belum |

## 20. Urutan pengiriman dan pertanyaan terbuka

| Gelombang | Epic | Syarat |
| --- | --- | --- |
| `MVP-KP0` | Registry `Contract`; `KP-01`; skema; empat metode `pemilihan-penyedia` (task roadmap `pemilihan-penyedia`) | Approval desain ini + baris registry |
| `MVP-KP1` | `KP-02`, `KP-07` (akses dan arsip) | `MVP-KP0` |
| `MVP-KP2` | `KP-03`, `KP-04` | `MVP-KP1` |
| `MVP-KP3` | `KP-05`, `KP-06` | `MVP-KP2` |
| `POST-MVP` | Bagian 8 | — |

Amandemen 1.2: `FR-KP-063`..`065` termasuk `KP-07` (`MVP-KP1`), tetapi dikirim sesudah `MVP-KP3` lewat `FE-PBJ-KP-010`,
seperti `FE-PBJ-KP-009` untuk `FR-KP-062`. Set 1.2 disetujui 14 Desember 2026 (`PBJ-DEC-150`); backend sudah tersedia sejak `BE-PBJ-KP-005`.

| Pertanyaan | Pemilik | Memblokir |
| --- | --- | --- |
| `PBJ-OQ-042` nilai aturan SPK/Kontrak dari SOP | Pengguna sesi | Pemakaian nyata, bukan development |
| `PBJ-OQ-019` penyetuju kontrak, addendum, pemutusan, pengecualian | Pengguna sesi + admin `Wfl` | Pemakaian nyata |
| `PBJ-OQ-015` SLA, notifikasi, retensi arsip | Pengguna sesi | `POST-MVP` |
| Usulan `D-KP-01`..`05`, `G-K04`..`G-K06`, `G-K09`, `G-K10`, `G-K12`, `G-K13`, `G-K16`; bundel peran | Pengguna sesi | **Ditutup** `PBJ-DEC-132`..`139` (3 Desember 2026) |
