# Pengadaan Barang & Jasa — Penilaian Kelengkapan Kebutuhan

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 1, `decision_revision 3` (`PBJ-DEC-001`..`026`) |
| Revisi penilaian | `8` — revisi 8 (3 Desember 2026) menutup blocker `kontrak-pelaksanaan`, bagian 13 (`READY_FOR_DOMAIN_DESIGN`); revisi 7 revisi 7 (3 Desember 2026) menambah sub-modul `kontrak-pelaksanaan`, bagian 12 (`PARTIALLY_READY`, blocker `PBJ-OQ-053`); revisi 6 revisi 6 (26 November 2026) menutup blocker `pemilihan-penyedia`, bagian 11 (`READY_FOR_DOMAIN_DESIGN`); revisi 5 menambah sub-modul `pemilihan-penyedia`, bagian 10 (`PARTIALLY_READY`); revisi 4 (17 November 2026) menutup blocker `manajemen-vendor`, bagian 9; revisi 3 menambah sub-modul `manajemen-vendor`, bagian 8; revisi 2 = blocker revisi 1 ditutup `PBJ-DEC-027`..`030` |
| Tanggal | 12 November 2026 |
| Scope | Sub-modul `perencanaan-permintaan` (K-01..K-04) dan fondasi tingkat modul yang dibutuhkannya |
| Bukti yang dipakai | (1) Jawaban pemilik pada `00-interview-decisions.md`, wewenang tertinggi; (2) BRD & PRD v1.0 DRAFT, berstatus **PROPOSAL** karena belum disahkan; (3) `01-existing-capability-map.md` revisi 1 @`100c011d`/`763d665b` untuk kemampuan yang sudah ada. SOP rumah sakit **belum diterima** (`PBJ-OQ-019`). Baseline `indonesia-hospital-domain-reference` tidak dipakai |
| Verdict keseluruhan | **`READY_FOR_DOMAIN_DESIGN`** (revisi 2); revisi 1 = `PARTIALLY_READY` |

> **Cara membaca.** Setiap butir diberi status bukti:
> - `CONFIRMED`: dikonfirmasi pemilik.
> - `PROPOSED`: usulan BRD atau usulan agent, belum dikonfirmasi.
> - `MISSING`: belum ada informasinya.
> - `CONFLICT`: sumber saling bertentangan.
>
> Setiap gap diberi dampak:
> - `BLOCKING`: harus diputuskan dulu.
> - `NON_BLOCKING_STANDARD`: usulan standar yang aman, tetap terlihat.
> - `CONFIGURABLE_DEFAULT`: dijadikan pengaturan dengan nilai awal.

---

## 1. Slice yang dinilai

| Slice | Isi | Keputusan pendukung |
| --- | --- | --- |
| `S-F1` | Perluasan mesin approval `Wfl` untuk jenis dokumen Pengadaan | `PBJ-DEC-005`, `007`, `016`, `019`, `026` |
| `S-F2` | Katalog barang/jasa dan jenis pengadaan | `PBJ-DEC-022`, `024` |
| `S-F3` | Lampiran berkas Pengadaan | `PBJ-DEC-023` |
| `S-F4` | Penomoran dokumen | `PBJ-DEC-025` |
| `S-F5` | Pembatasan data per unit | `PBJ-DEC-020` |
| `S-01` | Rencana kebutuhan tahunan, konsolidasi, revisi (K-01 tanpa rencana paket) | `PBJ-DEC-003`, `014` |
| `S-01P` | Rencana Paket Pengadaan (submenu 2.4) | — |
| `S-02` | Pagu anggaran dan sisa pagu (K-02) | `PBJ-DEC-009` |
| `S-03` | Permintaan Pengadaan: pengajuan, verifikasi, mendesak, riwayat (K-03) | `PBJ-DEC-007`, `014`, `016` |
| `S-04` | Cek stok manual (K-04) | `PBJ-DEC-008` |

## 2. Temuan per dimensi

Kolom berisi status bukti. `—` berarti dimensi tidak berlaku secara material, dengan alasan di bagian 2.1.

| Dimensi | S-F1 | S-F2 | S-F3 | S-F4 | S-F5 | S-01 | S-01P | S-02 | S-03 | S-04 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 01 Tujuan | C | C | C | C | C | C | P | C | C | C |
| 02 Aktor | C | P (G-07) | C | C | P (G-08) | P (G-05) | M | P (G-05) | C | **M (G-01)** |
| 03 Pemicu/prasyarat | C | C | C | C | C | P | M | P | C | **M (G-01)** |
| 04 Alur utama | C | P | C | C | C | P | M | P | **M (G-01)** | **M (G-01)** |
| 05 Alur alternatif | C | P | C | C | P | P (G-05) | M | P | P (G-04) | C |
| 06 Data minimum | P | C | P | C | C | P | M | P | P | C |
| 07 Aturan/validasi | C | C | P (G-09) | C | C | P | M | **M (G-03)** | **M (G-02, G-03)** | C |
| 08 Status | C | P | P | C | — | P (G-05) | M | P | **M (G-01)** | C |
| 09 Peran/otorisasi | C | P (G-07) | C | — | P (G-08) | P | M | P | C | **M (G-01)** |
| 10 Dependency | C | C | C | C | C | C | **CONFLICT (G-06)** | C | C | C |
| 11 Integrasi | C | C | — | C | C | — | — | P (G-10) | — | C |
| 12 Hasil akhir | C | C | C | C | C | P | M | C | **M (G-01)** | C |
| 13 Batal/koreksi | C | P | C | C | — | P (G-05) | M | P | P (G-04) | P |
| 14 Audit/histori | C | P | C | C | C | P (G-05) | M | P | C | C |
| 15 Notifikasi | P (G-11) | — | — | — | — | — | — | — | P (G-11) | — |
| 16 Billing | — | — | — | — | — | — | — | — | — | — |
| 17 Keselamatan klinis | — | — | — | — | — | — | — | — | P | — |
| 18 Pelaporan | C | P | — | — | — | C | M | C | C | C |

C = `CONFIRMED`, P = `PROPOSED`, M = `MISSING`.

### 2.1 Dimensi yang tidak berlaku

- **16 Billing:** pengadaan tidak membuat tagihan pasien. Dampak keuangannya (komitmen anggaran) dicatat di dimensi 07/12 `S-02`. Utang tetap di Finance (`PBJ-DEC-012`).
- **17 Keselamatan klinis:** tidak ada data klinis pasien. Satu-satunya titik sentuh adalah PR mendesak untuk alat medis kritis (`S-03`). Jalurnya sudah dikonfirmasi (`PBJ-DEC-016`), dan tidak ada persetujuan setelah kejadian.
- **11 Integrasi** tidak berlaku untuk `S-F3`, `S-01`, `S-03`: semuanya internal Quilvian.

## 3. Gap dan dampaknya

| Gap | Slice | Status | Uraian | Dampak | Keputusan |
| --- | --- | --- | --- | --- | --- |
| `G-01` | S-03, S-04 | `MISSING` | **Urutan langkah PR belum diputuskan:** kapan verifikasi kebutuhan oleh Tim Pengadaan, kapan cek stok, kapan approval matriks, dan siapa yang mencatat cek stok. BRD hanya mengusulkan "PR → cek stok → verifikasi & anggaran → approval". Urutan ini menentukan status PR dan siapa yang boleh bertindak di tiap status. **Contoh beda hasil:** bila cek stok dilakukan setelah approval, PR 20 kursi roda disetujui senilai 20 unit padahal 5 unit dipenuhi dari stok, sehingga nominal yang menentukan jenjang approval menjadi salah | `BLOCKING` (status, otorisasi, nominal approval) | `PBJ-OQ-026` |
| `G-02` | S-03 | `MISSING` | **Hubungan PR dengan baris rencana:** apakah PR "mengurangi" sisa kuantitas rencana, dan apakah PR yang melebihi sisa rencana dianggap "Di luar rencana"? **Contoh:** rencana IGD 2027 = 10 monitor. PR pertama 6 unit, PR kedua 6 unit. Apakah PR kedua dianggap 4 unit dalam rencana dan 2 di luar rencana? | `BLOCKING` (relasi data, aturan `PBJ-DEC-014`) | `PBJ-OQ-028` |
| `G-03` | S-02, S-03 | `MISSING` | **Perilaku PR bila estimasi melebihi sisa pagu**, dan **kapan komitmen dicatat.** `PBJ-DEC-009` menyebut komitmen = nilai penetapan vendor, sehingga PR belum mengikat pagu. Namun belum diputuskan apakah PR tetap boleh diajukan bila estimasinya lebih besar dari sisa pagu. **Contoh:** sisa pagu Radiologi Rp 30 juta, PR baru Rp 45 juta: ditolak, diberi peringatan, atau perlu jenjang approval tambahan? | `CONFIGURABLE_DEFAULT`, dengan nilai awal yang harus dikonfirmasi | `PBJ-OQ-029` |
| `G-04` | S-03 | `PROPOSED` | Pembatalan dan koreksi PR. Usulan: pengusul boleh membatalkan selama belum disetujui; setelah disetujui dan sebelum masuk paket, hanya Tim Pengadaan dengan alasan; PR yang dikembalikan (`RETURNED`) kembali ke draft dan riwayatnya disimpan; PR yang ditolak tidak bisa dihidupkan lagi | `NON_BLOCKING_STANDARD` | Dikonfirmasi saat desain |
| `G-05` | S-01, S-02 | `PROPOSED` | Siklus rencana dan pagu. Usulan BRD: unit menyusun rencana, Tim Pengadaan mengonsolidasi, matriks menyetujui; rencana yang disetujui tidak boleh ditimpa, sehingga perubahan dibuat sebagai versi revisi yang juga disetujui; pagu disusun Tim Pengadaan/Keuangan per unit × kategori × tahun dan disetujui lewat matriks | `NON_BLOCKING_STANDARD` | Dikonfirmasi saat desain |
| `G-06` | S-01P | `CONFLICT` | **"Rencana Paket Pengadaan" (submenu 2.4) dan "Paket" pada sub-modul `pemilihan-penyedia`.** BRD memakai paket untuk dua hal: rencana paket di menu 2, dan paket yang dieksekusi di menu 4/6 (status `PLANNING → PREPARATION → ...`). Pada bentuk `COMPOSITE`, dua sub-modul **tidak boleh** memiliki tabel yang sama (`bentuk-blueprint.md` 4.2). Perlu diputuskan apakah rencana paket adalah entity perencanaan sendiri yang kelak "diwujudkan" menjadi paket, atau paket yang sama milik `pemilihan-penyedia`. Ini juga menentukan batas serah PR → paket (`CONVERTED_TO_PACKAGE`) | `BLOCKING` (kepemilikan data lintas sub-modul) | `PBJ-OQ-027` |
| `G-07` | S-F2 | `PROPOSED` | Pengelola katalog: Tim Pengadaan menambah dan menonaktifkan; kode unik dibuat server (`KTL-00045`); barang yang sudah dipakai tidak dihapus, hanya dinonaktifkan; daftar kategori dikonfigurasi | `NON_BLOCKING_STANDARD` | — |
| `G-08` | S-F5 | `PROPOSED` | Peran lintas unit (Tim Pengadaan, Auditor, Keuangan) diberikan lewat izin khusus "lihat semua unit". Pengguna dengan beberapa penempatan memilih unit saat membuat PR, dari unit penempatannya saja | `NON_BLOCKING_STANDARD` | — |
| `G-09` | S-F3 | `PROPOSED` | Nilai awal tipe dan ukuran berkas. Usulan: PDF, JPG, PNG, DOCX, XLSX; maksimal 10 MB per berkas | `CONFIGURABLE_DEFAULT` | — |
| `G-10` | S-02 | `PROPOSED` | Sumber dana: belum ada master. Usulan: daftar sumber dana dikonfigurasi di Pengadaan (mis. Operasional, Investasi) | `CONFIGURABLE_DEFAULT` | — |
| `G-11` | S-F1, S-03 | `PROPOSED` | Notifikasi: penyetuju diberi tahu saat tugas masuk, pengusul saat keputusan keluar, memakai gerbang notifikasi `Wfl` yang ada (`UnifiedNotificationGatewayService`). Isi notifikasi tanpa nominal | `NON_BLOCKING_STANDARD` | — |
| `G-12` | Semua | `MISSING` | Prefix entity dan Area di registry (`PBJ-OQ-002`). Desain boleh memakai usulan `Prc` / `Corporate/ProcurementManagement` dengan tanda "menunggu registry" | Memblokir **implementasi**, bukan desain | `PBJ-OQ-002` |
| `G-13` | S-F1 | `PROPOSED` | Nilai awal matriks (`PBJ-OQ-019`): jenjang dan ambang dari SOP | `CONFIGURABLE_DEFAULT` | `PBJ-OQ-019` |

## 4. Log keputusan pemblokir

| Decision ID | Pertanyaan | Slice terdampak | Bukti saat ini | Usulan | Dampak | Pemilik | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PBJ-OQ-026` | Urutan verifikasi, cek stok, dan approval PR; siapa yang mencatat cek stok | S-03, S-04 | BRD A6 (PROPOSAL) | Pengajuan → verifikasi Tim Pengadaan (kelengkapan + cek stok + hitung kebutuhan beli) → approval matriks atas **nilai kebutuhan beli** → selesai | Status PR, otorisasi, nominal penentu jenjang | Pengguna sesi | `OPEN` |
| `PBJ-OQ-027` | Rencana Paket (2.4) entity perencanaan sendiri, atau paket yang sama milik `pemilihan-penyedia`? | S-01P, batas PR → paket | BRD B3 2.4, B4.2 | Rencana paket milik `perencanaan-permintaan`; paket eksekusi milik `pemilihan-penyedia` dan dibuat **dari** rencana paket atau PR yang disetujui | Kepemilikan tabel lintas sub-modul | Pengguna sesi | `OPEN` |
| `PBJ-OQ-028` | Apakah PR mengurangi sisa rencana, dan bagaimana kelebihannya diperlakukan? | S-03 | `PBJ-DEC-014` | PR mengurangi sisa kuantitas baris rencana; bagian yang melebihi sisa ditandai "Di luar rencana" per baris | Relasi data, laporan penyimpangan | Pengguna sesi | `OPEN` |
| `PBJ-OQ-029` | PR melebihi sisa pagu: tolak, peringatan, atau jenjang tambahan? | S-02, S-03 | `PBJ-DEC-009` | Boleh diajukan dengan peringatan, dan matriks menambah jenjang "melebihi pagu" (dapat dikonfigurasi) | Aturan approval | Pengguna sesi | `OPEN` |

## 5. Kesiapan per slice

| Slice | Kesiapan | Alasan |
| --- | --- | --- |
| `S-F1` Perluasan `Wfl` | `READY_FOR_DOMAIN_DESIGN` | Semua keputusan ada; nilai awal matriks bisa dikonfigurasi |
| `S-F2` Katalog | `READY_FOR_DOMAIN_DESIGN` | `G-07` standar |
| `S-F3` Lampiran | `READY_FOR_DOMAIN_DESIGN` | `G-09` dapat dikonfigurasi |
| `S-F4` Penomoran | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-F5` Pembatasan unit | `READY_FOR_DOMAIN_DESIGN` | `G-08` standar |
| `S-01` Rencana kebutuhan, konsolidasi, revisi | `READY_FOR_DOMAIN_DESIGN` | `G-05` standar dan tetap terlihat |
| `S-01P` Rencana Paket | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-027` |
| `S-02` Pagu | `READY_FOR_DOMAIN_DESIGN` untuk struktur pagu; aturan PR melebihi pagu ikut `S-03` | `PBJ-OQ-029` hanya memengaruhi validasi PR |
| `S-03` Permintaan Pengadaan | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-026`, `PBJ-OQ-028`, `PBJ-OQ-029` |
| `S-04` Cek stok manual | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-026` |

**Verdict sub-modul `perencanaan-permintaan`: `PARTIALLY_READY`.**

- **Boleh lanjut ke desain:** `S-F1`..`S-F5`, `S-01`, dan struktur `S-02`.
- **Harus berhenti:** `S-01P`, `S-03`, `S-04`.
- **Ketergantungan:** `S-03` bergantung pada `S-F1`..`S-F5`, `S-01`, dan `S-02`. `S-04` adalah langkah di dalam `S-03`. `S-01P` bergantung pada keputusan batas sub-modul `pemilihan-penyedia`.

Karena PR (`S-03`) adalah inti sub-modul ini, sebaiknya keempat keputusan di bagian 4 ditutup lebih dulu
lewat `grill-me`, lalu seluruh sub-modul dirancang sekaligus. Ini menghindari rancangan fondasi yang
harus diubah lagi.

## 6. Handoff

| Field | Nilai |
| --- | --- |
| Skill berikutnya | `grill-me` (amendment pass) untuk `PBJ-OQ-026`..`029`, lalu `design-business-module` |
| `hospital-domain-architect` | Tidak dipakai: `DOMAIN_ARCHITECTURE_NOT_RUN`. Alasan: kemampuan ini administratif, tanpa data klinis maupun billing pasien. Lintas konteksnya (Wfl, Master Data, Finance) sudah diputuskan eksplisit di `PBJ-DEC-019`..`021` |
| `requirement_readiness` | `PARTIALLY_READY` |
| Blocker terbuka | `PBJ-OQ-026`, `027`, `028`, `029` (desain); `PBJ-OQ-002` (implementasi) |

---

## 7. Revisi 2 — setelah blocker ditutup (12 November 2026)

| Decision ID | Ditutup oleh | Gap |
| --- | --- | --- |
| `PBJ-OQ-026` | `PBJ-DEC-027` | `G-01` → `CONFIRMED` |
| `PBJ-OQ-027` | `PBJ-DEC-028` | `G-06` → `CONFIRMED` |
| `PBJ-OQ-028` | `PBJ-DEC-029` | `G-02` → `CONFIRMED` |
| `PBJ-OQ-029` | `PBJ-DEC-030` | `G-03` → `CONFIRMED` |

| Slice | Kesiapan revisi 2 |
| --- | --- |
| `S-F1`..`S-F5`, `S-01`, `S-02` | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |
| `S-01P` Rencana Paket | `READY_FOR_DOMAIN_DESIGN` |
| `S-03` Permintaan Pengadaan | `READY_FOR_DOMAIN_DESIGN` |
| `S-04` Cek stok manual | `READY_FOR_DOMAIN_DESIGN` |

**Verdict sub-modul `perencanaan-permintaan`: `READY_FOR_DOMAIN_DESIGN`.**

Butir yang **tetap `PROPOSED`** dan wajib tampil sebagai usulan (bukan kebijakan terkonfirmasi) di desain:
`G-04` (pembatalan/koreksi PR), `G-05` (siklus rencana dan pagu), `G-07` (pengelola katalog), `G-08`
(peran lintas unit), `G-11` (notifikasi). Nilai yang dapat dikonfigurasi: `G-09` (tipe/ukuran berkas),
`G-10` (sumber dana), `G-13` (nilai awal matriks dari SOP). Pemblokir implementasi yang tersisa: `PBJ-OQ-002`.

**Handoff:** `design-business-module`, dengan `requirement_readiness: READY_FOR_DOMAIN_DESIGN` dan
`domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di bagian 6).

---

## 8. Revisi 3 — sub-modul `manajemen-vendor` (17 November 2026)

| Field | Nilai |
| --- | --- |
| Scope | Sub-modul `manajemen-vendor`: K-06 data pendamping vendor dan K-11 penilaian vendor (`PBJ-DEC-043`) |
| Bukti yang dipakai | (1) Jawaban pemilik di `00-interview-decisions.md`: `PBJ-DEC-010`, `015`, `021`, `026`, `043`..`054`, `PBJ-ASM-001`..`004` (disetujui 17 November 2026) — wewenang tertinggi; (2) BRD & PRD v1.0 DRAFT menu 5 dan 10 — **PROPOSAL**; (3) `01-existing-capability-map.md` `PBJ-CAP-009`..`011`, dicek ulang terhadap backend `c6b86a6e` (tidak ada commit pada `MstSupplier`/`SupplierController`/`SupplierDtos` sejak `100c011d`); (4) source `SupplierController.cs` baris 469 dan 575 (lihat `G-V08`) |
| `indonesia-hospital-domain-reference` | Tidak dipakai: aturan legalitas vendor diputuskan langsung oleh pemilik; tidak ada baseline yang menggantikannya |
| Verdict | **`PARTIALLY_READY`** |

### 8.1 Slice yang dinilai

| Slice | Isi | Keputusan pendukung |
| --- | --- | --- |
| `S-V1` | Profil pendamping vendor dan kategori vendor | `PBJ-DEC-010`, `051`, `052`, `053` |
| `S-V2` | Dokumen legalitas: unggah, verifikasi, masa berlaku, kedaluwarsa | `PBJ-DEC-045`, `046`; `PBJ-ASM-001`, `002` |
| `S-V3` | Status pengadaan: Dibatasi, usulan blokir/buka blokir lewat approval | `PBJ-DEC-021`, `047`, `054`; `PBJ-ASM-003` |
| `S-V4` | Tampilan rekening tersamarkan | `PBJ-DEC-015`; `PBJ-AC-009` |
| `S-V5` | Riwayat vendor | `PBJ-ASM-004` |
| `S-V6` | Penilaian berkala manual dan rekomendasi | `PBJ-DEC-044`, `048`, `049`, `050` |
| `S-V7` | Evaluasi per kontrak, rekap keterlambatan dan NCR otomatis | `PBJ-DEC-044` (sengaja ditunda) |

### 8.2 Temuan per dimensi

| Dimensi | S-V1 | S-V2 | S-V3 | S-V4 | S-V5 | S-V6 | S-V7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 01 Tujuan | C | C | C | C | C | C | C |
| 02 Aktor | C | C | C | C | C | C | M |
| 03 Pemicu/prasyarat | C | C | C | C | C | C | M |
| 04 Alur utama | C | C | C | C | P | C | M |
| 05 Alur alternatif | P (G-V02) | C | **CONFLICT (G-V08)** | C | P | P (G-V05) | M |
| 06 Data minimum | P (G-V01) | P (G-V03) | C | C | P | **M (G-V06)** | M |
| 07 Aturan/validasi | C | C | C | C | — | **CONFLICT (G-V06)** | M |
| 08 Status | — | C | C | — | — | C | M |
| 09 Peran/otorisasi | C | C | **CONFLICT (G-V08)** | C | C | C | M |
| 10 Dependency | C | C | C | C | P | C | **M (G-V09)** |
| 11 Integrasi | C | — | **CONFLICT (G-V08)** | C | — | — | M |
| 12 Hasil akhir | C | C | C | C | C | C | M |
| 13 Batal/koreksi | P (G-V02) | C | P (G-V07) | — | — | C | M |
| 14 Audit/histori | C | C | P (G-V08) | — | P | C | M |
| 15 Notifikasi | — | P (G-V04) | P (G-V04) | — | — | — | — |
| 16 Billing | — | — | — | — | — | — | — |
| 17 Keselamatan klinis | — | P | — | — | — | — | — |
| 18 Pelaporan | P (G-V10) | P (G-V10) | P (G-V10) | — | C | P (G-V10) | M |

C = `CONFIRMED`, P = `PROPOSED`, M = `MISSING`.

**Dimensi yang tidak berlaku:** 16 Billing — vendor tidak membuat tagihan pasien; pembayaran vendor tetap di Finance
(`PBJ-DEC-012`). 17 Keselamatan klinis — tidak ada data pasien; titik sentuhnya hanya bahwa vendor alkes/obat dengan izin
mati tidak dapat dipilih, dan itu sudah diputuskan (`PBJ-DEC-045`).

### 8.3 Gap dan dampaknya

| Gap | Status | Dampak | Uraian |
| --- | --- | --- | --- |
| `G-V01` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Isi profil pendamping di luar kategori, dokumen, dan status (mis. kontak khusus pengadaan) belum disebut. Usulan: identitas dan kontak tetap dibaca dari `MstSupplier`; profil Pengadaan hanya kategori, dokumen, status, riwayat |
| `G-V02` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Melepas kategori dari vendor. Usulan: boleh, riwayat mencatatnya; dokumen wajib kategori yang dilepas tidak lagi memengaruhi kelayakan |
| `G-V03` | `PROPOSED` | `CONFIGURABLE_DEFAULT` | Daftar jenis dokumen dan dokumen wajib per kategori diisi dari SOP (`PBJ-OQ-019`). **Akibat penting `PBJ-DEC-045`:** bila daftar wajib sudah diisi saat aplikasi mulai dipakai, seluruh vendor lama tanpa dokumen langsung tidak dapat dipilih. Usulan: daftar wajib dimulai kosong per kategori dan diaktifkan bertahap setelah dokumen vendor diunggah |
| `G-V04` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Pengingat kedaluwarsa 30 hari dan pemberitahuan hasil approval blokir: tanda di daftar dulu (`PBJ-ASM-002`), notifikasi aktif mengikuti `PBJ-OQ-015` |
| `G-V05` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Draf penilaian boleh dihapus pembuatnya sebelum final; panjang periode penilaian dapat diatur (bawaan semester) |
| `G-V06` | `CONFLICT` | **`BLOCKING`** | `PBJ-DEC-049` menetapkan **satu** penilaian berlaku per vendor per periode, sedangkan `PBJ-DEC-050` menetapkan kriteria **per kategori vendor**, dan satu vendor boleh punya banyak kategori (`PBJ-DEC-052`). **Contoh:** PT Sehat Medika berkategori Alat Kesehatan (kriteria A) dan Umum (kriteria B); set kriteria mana yang dipakai penilaian Semester I 2027? Jawabannya menentukan kunci unik penilaian dan bentuk datanya |
| `G-V07` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Hanya satu usulan blokir/buka blokir terbuka per vendor; usulan dapat ditarik pengusul sebelum diputuskan |
| `G-V08` | `CONFLICT` | **`BLOCKING`** | `PBJ-DEC-021` menetapkan status blokir bersumber satu dan berubah **lewat approval Pengadaan**, dengan alasan dan penyetuju tersimpan. Namun layar Master Data Supplier yang ada masih menulis `IsBlacklisted` dan `BlacklistReason` langsung dari isian (`SupplierController.cs` baris 469 dan 575). Bila keduanya hidup, vendor bisa diblokir atau dibuka tanpa approval dan tanpa riwayat Pengadaan |
| `G-V09` | `MISSING` | `NON_BLOCKING_STANDARD` (untuk slice lain) | Sumber data keterlambatan dan NCR baru ada di `kontrak-pelaksanaan` yang belum dirancang. Sudah diputuskan ditunda (`PBJ-DEC-044`); tidak menahan `S-V1`..`S-V6` |
| `G-V10` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Laporan vendor (vendor kedaluwarsa, rekap penilaian) mengikuti nama submenu menu 10 yang belum tercatat (`PBJ-OQ-033`); hanya memengaruhi desain layar |

### 8.4 Log keputusan pemblokir

| Decision ID | Pertanyaan | Slice terdampak | Bukti saat ini | Usulan baseline | Dampak | Pemilik | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PBJ-OQ-035` | Untuk vendor berkategori lebih dari satu, penilaian berkala dibuat per vendor (dengan set kriteria apa) atau per vendor × kategori? | `S-V6` | `PBJ-DEC-049` vs `PBJ-DEC-050`, `052` | Penilaian per vendor × kategori × periode, karena kriteria dan dokumen wajib juga per kategori | Kunci unik, bentuk data penilaian, laporan | Pengguna sesi (Product Owner Pengadaan) | `OPEN` |
| `PBJ-OQ-036` | Setelah Pengadaan aktif, apakah layar Master Data Supplier masih boleh mengubah `IsBlacklisted` langsung? | `S-V3` | `PBJ-DEC-021` vs `SupplierController.cs` 469/575 | Kunci kolom blokir di Master Data: hanya dibaca di sana, perubahan lewat usulan Pengadaan; atau tetap boleh tetapi tercatat ke riwayat vendor sebagai "diubah di Master Data" | Kepemilikan kolom lintas modul, otorisasi, integritas riwayat, perubahan modul Administrator | Pengguna sesi (pemilik Master Data Supplier, `PBJ-DEC-026`) | `OPEN` |

### 8.5 Kesiapan per slice

| Slice | Kesiapan | Alasan |
| --- | --- | --- |
| `S-V1` Profil dan kategori | `READY_FOR_DOMAIN_DESIGN` | `G-V01`, `G-V02` standar |
| `S-V2` Dokumen legalitas | `READY_FOR_DOMAIN_DESIGN` | `G-V03` dapat dikonfigurasi; `G-V04` standar |
| `S-V3` Status Dibatasi/Diblokir | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-036` |
| `S-V4` Rekening tersamarkan | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-V5` Riwayat vendor | `READY_FOR_DOMAIN_DESIGN` untuk kejadian Pengadaan; asal perubahan blokir menunggu `PBJ-OQ-036` | `PBJ-ASM-004` |
| `S-V6` Penilaian berkala | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-035` |
| `S-V7` Evaluasi per kontrak | `LATER SLICE` — di luar gelombang ini | Ditunda `PBJ-DEC-044`; menunggu desain `kontrak-pelaksanaan` |

**Verdict sub-modul `manajemen-vendor`: `PARTIALLY_READY`.**

- **Boleh lanjut ke desain:** `S-V1`, `S-V2`, `S-V4`, `S-V5` (kejadian Pengadaan).
- **Harus berhenti:** `S-V3` (`PBJ-OQ-036`), `S-V6` (`PBJ-OQ-035`).
- **Ketergantungan:** kelayakan vendor untuk dipilih menggabungkan `S-V2` (legalitas) dan `S-V3` (status), sehingga
  kontrak kelayakan untuk `pemilihan-penyedia` baru lengkap setelah `PBJ-OQ-036`. `S-V5` mencatat kejadian `S-V2`, `S-V3`,
  dan `S-V6`.

Kedua keputusan itu kecil dan dipegang pemilik yang sama. Sebaiknya keduanya ditutup lewat `grill-me` lebih dulu, lalu
seluruh sub-modul dirancang sekaligus, supaya kontrak kelayakan vendor tidak dirancang dua kali.

### 8.6 Handoff

| Field | Nilai |
| --- | --- |
| Skill berikutnya | `grill-me` (amendment pass) untuk `PBJ-OQ-035`, `PBJ-OQ-036`, lalu `design-business-module` untuk `manajemen-vendor` |
| `hospital-domain-architect` | Tidak dipakai (`DOMAIN_ARCHITECTURE_NOT_RUN`): kemampuan administratif tanpa data klinis maupun billing pasien; lintas konteks (Master Data Supplier, Finance, `Wfl`) sudah diputuskan eksplisit (`PBJ-DEC-010`, `015`, `021`) |
| `requirement_readiness` | `PARTIALLY_READY` |
| Butir tetap `PROPOSED` | `G-V01`, `G-V02`, `G-V04`, `G-V05`, `G-V07`, `G-V10` |
| Nilai dapat dikonfigurasi | `G-V03` (jenis dan dokumen wajib per kategori), `PBJ-OQ-034` (kriteria dan bobot), `PBJ-OQ-019` (penyetuju blokir) |
| Standar layar | `PBJ-FE-004` berlaku untuk semua daftar sub-modul ini |

---

## 9. Revisi 4 — blocker `manajemen-vendor` ditutup (17 November 2026)

| Decision ID | Ditutup oleh | Gap |
| --- | --- | --- |
| `PBJ-OQ-035` | `PBJ-DEC-059` | `G-V06` → `CONFIRMED` (penilaian per vendor × kategori × periode) |
| `PBJ-OQ-036` | `PBJ-DEC-060` | `G-V08` → `CONFIRMED` (kolom blokir Master Data dikunci) |
| — | `PBJ-DEC-061` | `G-V03` → `CONFIRMED` (dokumen wajib dimulai kosong, diaktifkan bertahap) |

| Slice | Kesiapan revisi 4 |
| --- | --- |
| `S-V1`, `S-V2`, `S-V4` | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |
| `S-V3` Status Dibatasi/Diblokir | `READY_FOR_DOMAIN_DESIGN` — termasuk perubahan kecil modul Administrator (`PBJ-DEC-060`) |
| `S-V5` Riwayat vendor | `READY_FOR_DOMAIN_DESIGN` |
| `S-V6` Penilaian berkala | `READY_FOR_DOMAIN_DESIGN` |
| `S-V7` Evaluasi per kontrak | `LATER SLICE` (tidak berubah, `PBJ-DEC-044`) |

**Verdict sub-modul `manajemen-vendor`: `READY_FOR_DOMAIN_DESIGN`** untuk `S-V1`..`S-V6`.

Butir yang tetap `PROPOSED` dan wajib tampil sebagai usulan di desain: `G-V01`, `G-V02`, `G-V04`, `G-V05`, `G-V07`, `G-V10`.
Nilai yang dapat dikonfigurasi: jenis dan dokumen wajib per kategori (`PBJ-DEC-061`), kriteria dan bobot (`PBJ-OQ-034`),
penyetuju blokir (`PBJ-OQ-019`). Pertanyaan terbuka yang hanya memengaruhi layar: `PBJ-OQ-033` (nama submenu menu 10).

**Handoff:** `design-business-module` untuk sub-modul `manajemen-vendor`, dengan `requirement_readiness:
READY_FOR_DOMAIN_DESIGN` dan `domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di bagian 8.6).

---

## 10. Revisi 5 — sub-modul `pemilihan-penyedia` (26 November 2026)

| Field | Nilai |
| --- | --- |
| Scope | Sub-modul `pemilihan-penyedia`: K-05 Persiapan Pengadaan dan K-07 Penawaran & Pemilihan Penyedia, termasuk persetujuan paket (bagian paket menu 11.3) dan pencatatan nomor PO BLM (`PBJ-DEC-066`) |
| Bukti yang dipakai | (1) Jawaban pemilik di `00-interview-decisions.md`: `PBJ-DEC-066`..`082`, `PBJ-ASM-005`..`009` (semuanya disetujui 26 November 2026), ditambah keputusan modul yang berlaku (`PBJ-DEC-006`, `007`, `009`, `011`, `022`..`025`, `028`, `031`, `045`..`047`, `052`, `054`) — wewenang tertinggi; (2) BRD & PRD v1.0 DRAFT menu 4, 6, 11 — **PROPOSAL**; (3) `01-existing-capability-map.md` revisi 2 bagian 7 @`d5fdc8fa`/`3e5386679`; (4) source: tidak ada konsep pajak di `Areas/Corporate/ProcurementManagement` selain profil vendor (`rg "Tax\|PPN"`: hanya `Vendor/DTOs/VendorDtos.cs`, `Vendor/Services/ProcurementVendorProfileService.cs`), sedangkan `MstSupplier` punya penanda kena pajak dan `taxPercent` (laporan `FE-PBJ-VD-004` T-2). SOP rumah sakit **belum diterima** (`PBJ-OQ-005`, `PBJ-OQ-019`) |
| `indonesia-hospital-domain-reference` | Tidak dipakai: aturan pemilihan penyedia RS swasta mengikuti SOP internal (`PBJ-DEC-006`), dan keputusan pemilik sudah rinci. Larangan "memecah paket untuk menghindari metode" yang dikenal di pengadaan pemerintah **tidak** dianggap berlaku; ia hanya menjadi alasan mengajukan `PBJ-OQ-040` |
| Verdict | **`PARTIALLY_READY`** |

### 10.1 Slice yang dinilai

| Slice | Isi | Keputusan pendukung |
| --- | --- | --- |
| `S-P1` | Pembentukan paket dari baris PR yang disetujui; rencana paket sebagai rujukan; pecah paket | `PBJ-DEC-066`, `070`, `071`, `082` |
| `S-P2` | Persiapan: spesifikasi, HPS, metode berkonfigurasi, checklist dokumen | `PBJ-DEC-068`, `069`, `073`; `PBJ-ASM-007` |
| `S-P3` | Persetujuan persiapan dan penetapan lewat `Wfl`, termasuk jenjang bersyarat | `PBJ-DEC-007`, `072`, `073`, `068` |
| `S-P4` | RFQ dan penawaran: undangan ke vendor layak, batas waktu, pencatatan penawaran dan lampirannya | `PBJ-DEC-067`, `081`; `PBJ-ASM-006` |
| `S-P5` | Evaluasi teknis oleh evaluator yang ditunjuk | `PBJ-DEC-074`, `079` |
| `S-P6` | Perbandingan harga dan negosiasi | `PBJ-DEC-073`; `PBJ-ASM-005` |
| `S-P7` | Penetapan penyedia, cek ulang kelayakan, komitmen pagu per baris PR | `PBJ-DEC-070`, `072`, `076`, `078` |
| `S-P8` | Nomor PO BLM dan status "Sudah dipesan" | `PBJ-DEC-011`; `PBJ-ASM-009` |
| `S-P9` | Pemilihan gagal dan pembatalan paket | `PBJ-DEC-075`, `077` |
| `S-P10` | Kerahasiaan harga, bundel peran, cakupan evaluator | `PBJ-DEC-079`, `080` |

### 10.2 Temuan per dimensi

| Dimensi | S-P1 | S-P2 | S-P3 | S-P4 | S-P5 | S-P6 | S-P7 | S-P8 | S-P9 | S-P10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 01 Tujuan | C | C | C | C | C | C | C | C | C | C |
| 02 Aktor | C | P (G-P05) | C | C | C | C | C | C | C | C |
| 03 Pemicu/prasyarat | C | C | C | C | C | C | C | C | C | C |
| 04 Alur utama | **M (G-P01)** | C | C | P (G-P06) | C | P (G-P04) | P (G-P04) | C | C | — |
| 05 Alur alternatif | **M (G-P01)** | P (G-P11) | C | P (G-P02) | C | C | P (G-P08) | C | C | — |
| 06 Data minimum | P (G-P11, G-P12) | **M (G-P03)** | C | **M (G-P03)** | C | **M (G-P03)** | **M (G-P03)** | C | C | C |
| 07 Aturan/validasi | **M (G-P01)** | C | C | C | C | C | P (G-P04) | C | C | C |
| 08 Status | P (G-P01) | C | C | C | C | — | P (G-P08, G-P09) | C | C | — |
| 09 Peran/otorisasi | C | P (G-P05) | C | C | C | C | C | C | C | C |
| 10 Dependency | P (G-P13) | C | C | C | C | — | C | C | C | P (G-P14) |
| 11 Integrasi | C | — | C | P (G-P06) | — | — | C | C | C | — |
| 12 Hasil akhir | C | C | C | C | C | C | C | C | C | C |
| 13 Batal/koreksi | P (G-P01) | C | C | C | C | — | P (G-P09) | — | C | — |
| 14 Audit/histori | C | C | C | C | C | P (G-P04) | C | C | C | C |
| 15 Notifikasi | — | — | P (G-P07) | P (G-P07) | P (G-P07) | — | P (G-P07) | — | — | — |
| 16 Billing | — | — | — | — | — | — | **M (G-P03)** | — | — | — |
| 17 Keselamatan klinis | — | P (G-P10) | — | — | P (G-P10) | — | — | — | — | — |
| 18 Pelaporan | C | — | — | — | — | — | C | — | — | — |

C = `CONFIRMED`, P = `PROPOSED`, M = `MISSING`, — = tidak berlaku secara material untuk slice itu.

**Dimensi yang tidak berlaku secara material:**

- **16 Billing.** Tidak ada tagihan pasien. Satu-satunya konsekuensi uang adalah komitmen pagu (`PBJ-DEC-009`, `078`), dan makna angkanya bergantung pada `G-P03`. Utang dan pembayaran vendor tetap di Finance.
- **17 Keselamatan klinis.** Tidak ada data pasien. Titik sentuhnya: spesifikasi alkes/obat yang salah dapat sampai ke pasien. Hal itu ditangani evaluasi teknis (`PBJ-DEC-074`) dan kelayakan legalitas vendor (`PBJ-DEC-045`), lihat `G-P10`.
- **15 Notifikasi.** Tidak ada pemberitahuan ke vendor, karena tidak ada portal (`PBJ-DEC-067`).
- **18 Pelaporan.** Laporan pembelian 11.4 ditunda `POST-MVP` (`02-module-map.md` bagian 3); yang wajib adalah keterlusuran "direncanakan vs dipaketkan" (`PBJ-DEC-082`) dan jumlah komitmen = nilai penetapan (`PBJ-AC-032`).

### 10.3 Gap dan dampaknya

| Gap | Status | Dampak | Uraian |
| --- | --- | --- | --- |
| `G-P01` | `MISSING` | **`BLOCKING`** | **Kapan dan bagaimana paket boleh dipecah.** `PBJ-DEC-070` meminta paket dipecah bila barang lebih menguntungkan dari vendor berbeda, dan contohnya terjadi **setelah** penawaran diketahui. Belum diputuskan: (a) apakah pecah boleh setelah RFQ dikirim dan penawaran dicatat; (b) apakah penawaran dan HPS bagian baris ikut pindah ke paket baru, atau paket baru mulai dari persiapan; (c) apakah metode paket hasil pecah dihitung ulang dari HPS barunya. **Contoh risiko:** paket HPS Rp 180 juta (metode contoh "Pembandingan Penawaran", minimal 3 penawaran) dipecah menjadi dua paket Rp 90 juta. Bila metode dihitung ulang, keduanya bisa turun ke metode yang lebih longgar. Jawabannya menentukan lifecycle paket, pemilik data penawaran, dan aturan persetujuan |
| `G-P02` | `PROPOSED` | `NON_BLOCKING_STANDARD` | Vendor yang hanya menawar sebagian baris. Usulan: penawaran sebagian tetap boleh dicatat, tetapi vendor hanya dapat ditetapkan bila menawar **semua** baris paket (turunan `PBJ-DEC-070`). Penawaran sebagian menjadi bahan keputusan pecah paket (`G-P01`) |
| `G-P03` | `MISSING` | **`BLOCKING`** | **Dasar pajak (PPN) untuk HPS, harga penawaran, nilai penetapan, dan komitmen pagu.** Harga perkiraan PR dan pagu di `perencanaan-permintaan` tidak punya konsep pajak, sedangkan `MstSupplier` membedakan supplier kena pajak dan persentasenya. **Contoh risiko:** HPS Rp 42.750.000 disusun tanpa PPN. PT Sehat Medika (kena PPN 11%) menawar Rp 41.250.000 belum termasuk PPN, yang berarti Rp 45.787.500 termasuk PPN. Tergantung dasarnya, penawaran itu lolos atau melebihi HPS (`PBJ-DEC-073`), dan komitmen pagu tercatat Rp 41,25 juta atau Rp 45,79 juta, padahal nilai "ditagih" dari Finance (`PBJ-DEC-009`) termasuk pajak. Menentukan makna setiap angka uang di sub-modul ini dan konsistensinya dengan pagu |
| `G-P04` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Aturan memilih pemenang.** Usulan: pemenang bawaan adalah harga akhir terendah di antara penawaran sah, *Lulus*, dan layak. Memilih yang bukan terendah boleh dengan alasan wajib; alasan tampil bagi penyetuju penetapan. Tabel perbandingan menyimpan peringkat saat penetapan diajukan. **Dikonfirmasi bersama blocker**, karena ini aturan bisnis yang terlihat oleh auditor |
| `G-P05` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Penyusun dan dasar HPS.** Usulan: HPS disusun Tim Pengadaan, diawali dari harga perkiraan baris PR, wajib dilampiri sekurang-kurangnya satu dasar harga (penawaran pembanding, harga kontrak lalu, atau daftar harga) |
| `G-P06` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Pengiriman RFQ.** Usulan: sistem mencatat vendor yang diundang, tanggal kirim, dan batas waktu, serta menyediakan dokumen RFQ yang dapat diunduh; pengirimannya ke vendor tetap di luar sistem (email), konsisten dengan `PBJ-DEC-067` |
| `G-P07` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Notifikasi internal.** Usulan: tugas persetujuan lewat notifikasi `Wfl` yang sudah ada (pola `PBJ-DEC-033` `G-11`, tanpa nominal); tanda "batas waktu RFQ < 1 hari" dan "ditugaskan sebagai evaluator" tampil di daftar dulu; notifikasi aktif mengikuti `PBJ-OQ-015` |
| `G-P08` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Vendor menjadi tidak layak setelah persetujuan terakhir** (`PBJ-UNK-002`). Usulan fail-closed: penerap status tidak menerapkan penetapan, komitmen tidak dicatat, paket kembali ke tahap penetapan dengan keterangan "Persetujuan tidak dapat diterapkan: vendor tidak layak", dan Tim Pengadaan memilih vendor lain atau mengajukan ulang setelah dokumen vendor diverifikasi. Keputusan `Wfl` tetap tercatat |
| `G-P09` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Koreksi penetapan yang sudah disetujui sebelum nomor PO.** Usulan: penetapan disetujui terkunci; koreksi dilakukan dengan "tarik penetapan" (alasan wajib) yang melepas komitmen dan mengembalikan paket ke tahap penetapan, lalu penetapan diajukan ulang. Pembatalan paket penuh tetap lewat `PBJ-DEC-077` |
| `G-P10` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Kecukupan teknis alkes/obat.** Untuk metode yang tidak mewajibkan evaluasi teknis, spesifikasi hanya diperiksa Tim Pengadaan. Usulan: aturan "wajib evaluasi teknis" pada metode (`PBJ-DEC-068`) dapat juga dinyalakan per kategori barang (mis. Alat Kesehatan) sebagai pengaturan |
| `G-P11` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Satu paket, satu jenis pengadaan.** Usulan: paket hanya berisi baris dengan jenis pengadaan yang sama, karena jenis menentukan dokumen wajib dan jalur serah terima di `kontrak-pelaksanaan` (`PBJ-DEC-024`), dan selaras dengan satu vendor satu PO (`PBJ-DEC-070`) |
| `G-P12` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Satu paket, satu tahun anggaran.** Usulan: paket hanya berisi baris PR dengan tahun anggaran sama, supaya komitmen tidak melintasi tahun pagu |
| `G-P13` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Perubahan di `perencanaan-permintaan`** untuk rujukan paket per baris PR dan tiga metode integrasi yang belum ada (`PBJ-CAP-019`..`021`). Bukan keputusan bisnis baru (sudah `PBJ-DEC-071`, `082`); harus dirancang sebagai amendment `PBJ-PP-INT` dan diuji regresinya |
| `G-P14` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Visibilitas lampiran per kategori** (`PBJ-CAP-004`) dan cakupan evaluator per penugasan (`PBJ-CAP-026`). Keputusannya sudah ada (`PBJ-DEC-079`, `080`); yang kurang adalah perluasan fondasi lampiran milik `perencanaan-permintaan` |

### 10.4 Log keputusan pemblokir

| Decision ID | Pertanyaan | Slice terdampak | Bukti saat ini | Usulan baseline | Dampak | Pemilik | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PBJ-OQ-040` | Kapan paket boleh dipecah, apa yang ikut pindah, dan apakah metode dihitung ulang? | `S-P1`, `S-P4`, `S-P7` | `PBJ-DEC-070` (contoh pecah setelah penawaran), `PBJ-DEC-068` (metode dari HPS) | Pecah boleh sampai sebelum penetapan diajukan, dengan alasan wajib. Baris beserta bagian HPS dan penawarannya pindah ke paket baru tanpa RFQ ulang. **Metode dan aturannya tetap mengikuti paket asal** dan tidak dihitung ulang, sehingga pecah tidak bisa dipakai untuk turun metode. Penetapan tiap paket disetujui sendiri | Lifecycle paket, kepemilikan data penawaran, aturan persetujuan, integritas kontrol metode | Pengguna sesi (Product Owner Pengadaan) | `OPEN` |
| `PBJ-OQ-041` | Apakah HPS, harga penawaran, nilai penetapan, dan komitmen pagu termasuk PPN? | `S-P2`, `S-P4`, `S-P6`, `S-P7` (dan makna pagu `perencanaan-permintaan`) | Tidak ada konsep pajak di Pengadaan; `MstSupplier` punya penanda kena pajak dan persentase | Semua angka uang Pengadaan **termasuk PPN** (nilai yang akan dibayar), karena pagu dan nilai "ditagih" Finance juga nilai bayar. Penawaran mencatat harga sebelum pajak dan PPN-nya terpisah sebagai informasi, lalu perbandingan dan batas HPS memakai harga termasuk PPN | Makna data uang, validasi batas HPS, nilai komitmen, konsistensi dengan Finance | Pengguna sesi (Product Owner Pengadaan); Keuangan bila perlu | `OPEN` |

### 10.5 Kesiapan per slice

| Slice | Kesiapan | Alasan |
| --- | --- | --- |
| `S-P1` Pembentukan paket | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-040` |
| `S-P2` Persiapan | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-041` (makna HPS) |
| `S-P3` Persetujuan | `READY_FOR_DOMAIN_DESIGN` | Struktur dua persetujuan dan jenjang bersyarat sudah dikonfirmasi; nominalnya mengikuti `PBJ-OQ-041` tanpa mengubah struktur |
| `S-P4` RFQ dan penawaran | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-041` (bentuk harga penawaran), `PBJ-OQ-040` (penawaran ikut pindah) |
| `S-P5` Evaluasi teknis | `READY_FOR_DOMAIN_DESIGN` | `G-P10` standar |
| `S-P6` Perbandingan dan negosiasi | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-041` |
| `S-P7` Penetapan dan komitmen | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-040`, `PBJ-OQ-041` |
| `S-P8` Nomor PO | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-P9` Gagal dan batal | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-P10` Hak akses dan kerahasiaan | `READY_FOR_DOMAIN_DESIGN` | `G-P14` adalah perluasan fondasi, bukan keputusan |

**Verdict sub-modul `pemilihan-penyedia`: `PARTIALLY_READY`.**

- **Boleh lanjut ke desain:** `S-P3`, `S-P5`, `S-P8`, `S-P9`, `S-P10`.
- **Harus berhenti:** `S-P1` (`PBJ-OQ-040`); `S-P2`, `S-P4`, `S-P6` (`PBJ-OQ-041`); `S-P7` (keduanya).
- **Ketergantungan:** jalur uang paket (`S-P2` → `S-P4` → `S-P6` → `S-P7`) adalah inti sub-modul. Slice yang siap pun
  memakai paket dan nilainya, sehingga mendesain sebagian lebih dulu berisiko merancang ulang kontrak paket.

Kedua keputusan kecil dan dipegang pemilik yang sama. Sebaiknya keduanya ditutup lewat `grill-me` lebih dulu, bersama
konfirmasi usulan `G-P04` (aturan memilih pemenang), lalu seluruh sub-modul dirancang sekaligus (pola bagian 8.5).

### 10.6 Handoff

| Field | Nilai |
| --- | --- |
| Skill berikutnya | `grill-me` (closure pass lanjutan) untuk `PBJ-OQ-040`, `PBJ-OQ-041`, dan konfirmasi `G-P04`; lalu `design-business-module` untuk `pemilihan-penyedia` |
| `hospital-domain-architect` | Tidak dipakai (`DOMAIN_ARCHITECTURE_NOT_RUN`): kemampuan administratif tanpa data klinis maupun billing pasien; lintas konteks (`perencanaan-permintaan`, `manajemen-vendor`, `Wfl`, Finance/BLM) sudah diputuskan eksplisit (`PBJ-DEC-071`, `076`, `078`, `082`, `011`) |
| `requirement_readiness` | `PARTIALLY_READY` |
| Butir tetap `PROPOSED` | `G-P02`, `G-P04`..`G-P14` |
| Nilai dapat dikonfigurasi | Metode dan batas nilai (`PBJ-OQ-005`), penyetuju persiapan dan penetapan (`PBJ-OQ-019`), wajib evaluasi teknis per kategori (`G-P10`) |
| Pertanyaan yang hanya memengaruhi layar | `PBJ-OQ-038` (nama 11 submenu menu 4 dan 6) |
| Standar layar | `PBJ-FE-004` berlaku untuk semua daftar sub-modul ini |

---

## 11. Revisi 6 — blocker `pemilihan-penyedia` ditutup (26 November 2026)

| Decision ID | Ditutup oleh | Gap |
| --- | --- | --- |
| `PBJ-OQ-040` | `PBJ-DEC-083` | `G-P01` → `CONFIRMED` (pecah sampai sebelum penetapan diajukan; HPS dan penawaran baris ikut pindah; metode paket asal tetap) |
| `PBJ-OQ-041` | `PBJ-DEC-084` | `G-P03` → `CONFIRMED` (semua angka uang termasuk PPN; PPN penawaran dicatat terpisah sebagai informasi) |
| — | `PBJ-DEC-085` | `G-P04` → `CONFIRMED` (pemenang bawaan harga akhir terendah; selain itu wajib alasan) |

| Slice | Kesiapan revisi 6 |
| --- | --- |
| `S-P1` Pembentukan paket | `READY_FOR_DOMAIN_DESIGN` |
| `S-P2` Persiapan | `READY_FOR_DOMAIN_DESIGN` |
| `S-P3` Persetujuan | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |
| `S-P4` RFQ dan penawaran | `READY_FOR_DOMAIN_DESIGN` |
| `S-P5` Evaluasi teknis | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |
| `S-P6` Perbandingan dan negosiasi | `READY_FOR_DOMAIN_DESIGN` |
| `S-P7` Penetapan dan komitmen | `READY_FOR_DOMAIN_DESIGN` |
| `S-P8`, `S-P9`, `S-P10` | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |

**Verdict sub-modul `pemilihan-penyedia`: `READY_FOR_DOMAIN_DESIGN`** untuk `S-P1`..`S-P10`.

Butir yang tetap `PROPOSED` dan wajib tampil sebagai usulan di desain: `G-P02`, `G-P05`..`G-P14`. Nilai yang dapat
dikonfigurasi: metode dan batas nilai (`PBJ-OQ-005`), penyetuju persiapan dan penetapan (`PBJ-OQ-019`), wajib evaluasi teknis
per kategori (`G-P10`). Pertanyaan yang hanya memengaruhi layar: `PBJ-OQ-038`.

**Usulan baru dari desain (26 November 2026):** `G-P15` `PROPOSED` `NON_BLOCKING_STANDARD` — komitmen pagu butuh garis pagu
yang ada; bila garisnya belum ada saat penetapan disetujui, penetapan tidak diterapkan sampai pagu disusun
(`pemilihan-penyedia/contracts/integration-contract.md` bagian 1). Dikonfirmasi saat approval desain.

**Penutupan saat approval desain (26 November 2026):** seluruh gap `PROPOSED` slice ini dikonfirmasi pemilik dan berubah
menjadi `CONFIRMED`: `G-P05` → `PBJ-DEC-086`, `G-P06` → `087`, `G-P07` → `088`, `G-P10` → `089` (dibangun `POST-MVP`),
`G-P11` → `090`, `G-P12` → `091`, `G-P08` → `092`, `G-P09` → `093`, `G-P15` → `094`; `G-P02`, `G-P13`, `G-P14` tertutup oleh
approval desain `PBJ-DEC-095`. Tabel di atas tetap dibiarkan sebagai catatan penilaian revisi 6.

**Dampak lintas sub-modul yang wajib masuk desain:** amendment `perencanaan-permintaan` untuk rujukan paket per baris PR dan
tiga metode integrasi (`PBJ-DEC-071`, `PBJ-CAP-019`..`021`), label "termasuk PPN" pada harga perkiraan PR dan pagu
(`PBJ-DEC-084`), serta visibilitas lampiran per kategori (`PBJ-CAP-004`).

**Handoff:** `design-business-module` untuk sub-modul `pemilihan-penyedia`, dengan `requirement_readiness:
READY_FOR_DOMAIN_DESIGN` dan `domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di bagian 10.6).

---

## 12. Revisi 7 — sub-modul `kontrak-pelaksanaan` (3 Desember 2026)

| Field | Nilai |
| --- | --- |
| Scope | Sub-modul `kontrak-pelaksanaan`: K-08 SPK, Kontrak, Termin, Addendum, Arsip; K-09 Monitoring Pelaksanaan; K-10 Pemeriksaan, Serah Terima, BAST, NCR, Penyelesaian; bagian kontrak menu 11.3 (`PBJ-DEC-109`) |
| Bukti yang dipakai | (1) Jawaban pemilik di `00-interview-decisions.md`: scope pass `PBJ-DEC-109`..`114` dan closure pass `PBJ-DEC-115`..`125` (disetujui 3 Desember 2026), ditambah keputusan modul yang berlaku: `PBJ-DEC-001`, `007`, `009`, `011`, `012`, `013`, `024`, `044`, `054`, `070`, `074`, `077`, `079`, `084`, `090`; (2) BRD & PRD v1.0 DRAFT menu 7–9 (`00-business-overview.md` bagian 4), berstatus **PROPOSAL**; (3) `01-existing-capability-map.md` revisi 3 bagian 8 @`b6e8a7af`/`9e5b174e2` |
| `indonesia-hospital-domain-reference` | Tidak dipakai: kontrak pengadaan RS swasta mengikuti SOP internal (`PBJ-DEC-006`, `112`), dan keputusan pemilik sudah rinci. Istilah lazim (jaminan pelaksanaan, uang muka, retensi, denda) hanya disebut sebagai usulan yang perlu konfirmasi, bukan kebijakan |
| Verdict | **`PARTIALLY_READY`** |

### 12.1 Slice yang dinilai

| Slice | Isi | Keputusan pendukung |
| --- | --- | --- |
| `S-K1` | SPK/Kontrak dari paket `ORDERED`: jenis menurut aturan SOP, nilai awal = penetapan, satu kontrak per paket, persetujuan lewat `Wfl` | `PBJ-DEC-007`, `012`, `111`, `112`, `115`, `122` |
| `S-K2` | Termin: jadwal, nilai/persen, syarat BAST, status bayar dari Finance | `PBJ-DEC-012`, `118` |
| `S-K3` | Addendum nilai, waktu, lingkup; termin disesuaikan; langkah "melewati pagu"; komitmen penetapan diperbarui | `PBJ-DEC-009`, `116`, `117` |
| `S-K4` | Arsip kontrak (lampiran) | `PBJ-DEC-012`; `PBJ-CAP-038` |
| `S-K5` | Monitoring: pesanan (baca PO), jadwal kirim, perubahan jadwal, keterlambatan, progres jasa, kendala | `PBJ-DEC-114`, `119` |
| `S-K6` | Pemeriksaan barang (nomor GR manual) dan jasa, serah terima pengerjaan, BAST | `PBJ-DEC-013`, `024`, `113`, `122`, `124` |
| `S-K7` | NCR Kritis/Minor, tindak lanjut, penutupan, pengecualian | `PBJ-DEC-013`, `120` |
| `S-K8` | Penyelesaian paket | `PBJ-DEC-121` |
| `S-K9` | Tampilan baca PO/GR, hak akses, pemisahan tugas, data evaluasi vendor | `PBJ-DEC-044`, `122`, `125` |

### 12.2 Temuan per dimensi

| Dimensi | S-K1 | S-K2 | S-K3 | S-K4 | S-K5 | S-K6 | S-K7 | S-K8 | S-K9 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 01 Tujuan | C | C | C | C | C | C | C | C | C |
| 02 Aktor | C | C | C | C | P (G-K04) | C | C | C | C |
| 03 Pemicu/prasyarat | C | C | C | C | C | C | C | C | C |
| 04 Alur utama | P (G-K02) | C | C | C | P (G-K03, G-K04, G-K05) | P (G-K03) | C | C | C |
| 05 Alur alternatif | **M (G-K01)**, P (G-K08) | C | P (G-K09) | — | C | P (G-K06) | C | **M (G-K01)** | — |
| 06 Data minimum | P (G-K02) | C | C | C | P (G-K03) | P (G-K03) | C | C | C |
| 07 Aturan/validasi | C | C | P (G-K10) | C | C | C | C | C | C |
| 08 Status | **M (G-K01)** | C | C | — | C | P (G-K06) | C | **M (G-K01)** | — |
| 09 Peran/otorisasi | P (G-K11) | P (G-K11) | P (G-K11) | P (G-K11) | C | C | C | C | C |
| 10 Dependency | C (`PBJ-CAP-034`) | C | C | C | C | C | C | C | C |
| 11 Integrasi | C | C | — | — | C | C | — | — | C |
| 12 Hasil akhir | C | C | C | C | C | C | C | C | C |
| 13 Batal/koreksi | **M (G-K01)**, P (G-K08) | C | P (G-K09) | C | C | P (G-K06) | C | C | — |
| 14 Audit/histori | C | C | C | C | C | C | C | C | C |
| 15 Notifikasi | P (G-K12) | — | P (G-K12) | — | P (G-K12) | — | — | — | — |
| 16 Billing | — | C | C | — | — | — | — | **M (G-K01)** | — |
| 17 Keselamatan klinis | — | — | — | — | — | P (G-K13) | P (G-K13) | — | — |
| 18 Pelaporan | — | — | — | — | C | — | C | C | C |

C = `CONFIRMED`, P = `PROPOSED`, M = `MISSING`, — = tidak berlaku secara material untuk slice itu.

**Dimensi yang tidak berlaku secara material:**

- **16 Billing.** Tidak ada tagihan pasien. Konsekuensi uang hanya komitmen pagu (`PBJ-DEC-117`) dan termin informatif
  (`PBJ-DEC-118`); utang, faktur, dan pembayaran tetap di Finance (`PBJ-DEC-001`, `012`). Satu-satunya celah adalah nasib komitmen
  bila kontrak diputus (`G-K01`).
- **17 Keselamatan klinis.** Tidak ada data pasien. Titik sentuhnya: alkes/obat cacat yang lolos pemeriksaan dapat sampai ke
  pasien. Ditangani NCR kritis yang menahan penyelesaian (`PBJ-DEC-013`, `120`) dan pemeriksa berizin (`PBJ-DEC-122`); lihat `G-K13`.
- **11 Integrasi.** Integrasi BLM berjalan manual lewat nomor PO dan GR (`PBJ-DEC-011`, `113`); pencocokan otomatis menunggu
  Finance (`FIN-OQ-141`, `PBJ-UNK-002`) dan tidak memblokir.
- **18 Pelaporan.** Laporan menu 11 ditunda `POST-MVP` (K-13); yang wajib adalah data keterlambatan dan NCR untuk evaluasi vendor
  (`PBJ-DEC-044`, `PBJ-CAP-041`).

### 12.3 Gap dan dampaknya

| Gap | Status | Dampak | Uraian |
| --- | --- | --- | --- |
| `G-K01` | `MISSING` | **`BLOCKING`** | **Pemutusan kontrak (vendor wanprestasi atau pekerjaan dihentikan).** BRD menu 7 dan 9 tidak menyebutnya, keputusan pemilik belum ada, dan paket `ORDERED` tidak dapat dibatalkan di Pengadaan (`PBJ-DEC-077`). Belum diputuskan: (a) apakah kontrak boleh diputus di MVP; (b) status kontrak dan paket sesudahnya (diputus, selesai sebagian); (c) komitmen pagu untuk sisa pekerjaan dilepas atau tetap; (d) baris PR yang belum terpenuhi dikembalikan agar dapat dipaketkan ulang atau tidak; (e) siapa yang menyetujui. Mengubah lifecycle, integritas komitmen, dan alur yang tidak dapat dibalik. **Contoh:** kontrak 15 kursi roda, vendor baru mengirim 5 lalu tutup usaha → 10 sisanya tidak punya jalan keluar di sistem |
| `G-K02` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Data minimum kontrak.** Usulan: nomor sistem, nomor dokumen fisik, tanggal tanda tangan, tanggal mulai dan akhir, nilai, vendor, penanda tangan kedua pihak, ringkasan ketentuan. Jaminan pelaksanaan, uang muka, dan retensi **tidak** dicatat sebagai data di MVP; dokumennya boleh disimpan sebagai arsip |
| `G-K03` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Bentuk jadwal kirim dan BAST.** Usulan: jadwal berisi tahap; tiap tahap punya tanggal janji serta barang dan kuantitas (barang) atau uraian pekerjaan (jasa). Satu kontrak boleh punya beberapa BAST, masing-masing untuk kuantitas yang diterima pada satu tahap. Selaras dengan termin bersyarat "BAST ke-n" (`PBJ-DEC-118`) dan syarat "seluruh kuantitas ber-BAST" (`PBJ-DEC-121`) |
| `G-K04` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Progres jasa.** Usulan: persen progres per tahap pekerjaan, dicatat Tim Pengadaan dari laporan unit pemakai atau vendor, beserta tanggal dan catatan; serah terima pengerjaan tahap menutup tahap itu |
| `G-K05` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Kendala.** Usulan: catatan kendala per kontrak (uraian, tanggal, status Terbuka/Selesai, tindak lanjut), dicatat Tim Pengadaan; tidak memengaruhi status kontrak |
| `G-K06` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Koreksi BAST.** Usulan: BAST yang sudah dicatat tidak diubah; BAST salah dibatalkan beralasan selama paket belum selesai, lalu dibuat BAST baru. Pembatalan BAST membatalkan status "syarat terpenuhi" termin yang bergantung padanya |
| `G-K08` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Kontrak ditolak, dikembalikan, atau ditarik di `Wfl`.** Usulan mengikuti pola penetapan (`PBJ-DEC-072`): dikembalikan → diperbaiki dan diajukan ulang; ditolak → kontrak `REJECTED` final dan paket tetap `ORDERED` tanpa kontrak aktif, sehingga kontrak baru dapat dibuat; ditarik pengaju → draf |
| `G-K09` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Batas addendum.** Usulan: addendum hanya untuk kontrak yang disetujui dan paket belum selesai; satu addendum berjalan pada satu waktu; addendum ditolak tidak mengubah kontrak |
| `G-K10` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Definisi "melewati sisa pagu"** untuk langkah bersyarat (`PBJ-DEC-116`). Usulan: sisa pagu garis = pagu berlaku − komitmen aktif lain (tidak termasuk komitmen paket ini); diperiksa per unit sumber; langkah aktif bila satu garis saja terlewati |
| `G-K11` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Kerahasiaan nilai kontrak.** Usulan: nilai kontrak, termin, dan addendum ditutup bagi pengguna tanpa izin baca harga, pola `PBJ-DEC-079` (`ReadPrice`); unit peminta melihat status kontrak dan jadwal tanpa nilai; lampiran kontrak bernilai berkategori tertutup harga (`PBJ-CAP-038`) |
| `G-K12` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Notifikasi.** Usulan: tugas persetujuan kontrak/addendum lewat notifikasi `Wfl` yang ada; tanda "jatuh tempo kirim ≤ 3 hari" dan "terlambat" tampil di daftar monitoring; notifikasi aktif lain menunggu `PBJ-OQ-015` |
| `G-K13` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Kecukupan pemeriksaan alkes/obat.** Usulan: pemeriksa barang alkes/obat adalah pemegang izin pemeriksaan yang ditunjuk admin (bukan nama peran); temuan cacat wajib NCR Kritis; tanggal kedaluwarsa dan nomor batch tetap di GR BLM |
| `G-K14` | `CONFIRMED` (nilai belum) | `CONFIGURABLE_DEFAULT` | Aturan SPK vs Kontrak dari SOP (`PBJ-DEC-112`, nilai `PBJ-OQ-042`) |
| `G-K15` | `CONFIRMED` (nilai belum) | `CONFIGURABLE_DEFAULT` | Penyetuju kontrak, addendum, dan pengecualian NCR (`PBJ-DEC-007`, nilai `PBJ-OQ-019`) |
| `G-K16` | `PROPOSED` | `NON_BLOCKING_STANDARD` | **Retensi arsip kontrak** mengikuti `PBJ-OQ-015`; selama belum diputuskan, arsip tidak dihapus otomatis |

### 12.4 Log keputusan pemblokir

| Decision ID | Pertanyaan | Slice terdampak | Bukti saat ini | Usulan baseline | Dampak | Pemilik | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PBJ-OQ-053` | Bolehkah kontrak diputus di MVP, dan apa akibatnya pada status kontrak/paket, komitmen pagu sisa, baris PR yang belum terpenuhi, serta siapa yang menyetujui? | `S-K1`, `S-K3`, `S-K8` (dan `S-K2` untuk termin sisa) | BRD menu 7–9 tidak menyebut pemutusan; `PBJ-DEC-077` menutup batal paket sesudah PO; `PBJ-DEC-121` hanya mengenal "Selesai" | Usulan agen (belum keputusan): pemutusan beralasan lewat persetujuan `Wfl`; kontrak "Diputus", paket "Selesai sebagian"; komitmen sisa dilepas; baris PR sisa tidak otomatis kembali (dipaketkan ulang lewat PR baru); NCR terbuka tetap tercatat | Lifecycle kontrak dan paket, integritas komitmen pagu, alur yang tidak dapat dibalik | Pengguna sesi | Terbuka — arahkan ke `grill-me` |

### 12.5 Kesiapan per slice

| Slice | Kesiapan | Alasan |
| --- | --- | --- |
| `S-K1` SPK/Kontrak | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-053` (status akhir kontrak selain "Selesai") |
| `S-K2` Termin | `READY_FOR_DOMAIN_DESIGN` | Termin sisa saat pemutusan mengikuti `PBJ-OQ-053`, tanpa mengubah struktur termin |
| `S-K3` Addendum | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-053` (addendum vs pemutusan untuk pengurangan lingkup besar) |
| `S-K4` Arsip | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-K5` Monitoring | `READY_FOR_DOMAIN_DESIGN` | `G-K03`..`G-K05` standar |
| `S-K6` Pemeriksaan dan BAST | `READY_FOR_DOMAIN_DESIGN` | `G-K03`, `G-K06`, `G-K13` standar |
| `S-K7` NCR | `READY_FOR_DOMAIN_DESIGN` | — |
| `S-K8` Penyelesaian | `BUSINESS_DECISION_REQUIRED` | `PBJ-OQ-053` ("Selesai sebagian") |
| `S-K9` Tampilan baca, akses, data evaluasi | `READY_FOR_DOMAIN_DESIGN` | `G-K11` mengikuti pola yang ada |

**Verdict sub-modul `kontrak-pelaksanaan`: `PARTIALLY_READY`.**

- **Boleh lanjut ke desain:** `S-K2`, `S-K4`..`S-K7`, `S-K9`.
- **Harus berhenti:** `S-K1`, `S-K3`, `S-K8` (`PBJ-OQ-053`).
- **Ketergantungan:** kontrak (`S-K1`) adalah induk semua slice lain; mendesain monitoring dan serah terima tanpa lifecycle kontrak
  yang lengkap berisiko merancang ulang status. Pola `pemilihan-penyedia` (bagian 10.5): tutup satu keputusan kecil itu lewat
  `grill-me` lebih dulu, lalu seluruh sub-modul dirancang sekaligus.

### 12.6 Handoff

| Field | Nilai |
| --- | --- |
| Skill berikutnya | `grill-me` (closure pass lanjutan) untuk `PBJ-OQ-053`; sebaiknya sekaligus mengonfirmasi usulan `G-K02`, `G-K03`, `G-K08`, `G-K11` yang membentuk struktur data; lalu `design-business-module` untuk `kontrak-pelaksanaan` |
| `hospital-domain-architect` | Tidak dipakai (`DOMAIN_ARCHITECTURE_NOT_RUN`): kemampuan administratif tanpa data klinis maupun billing pasien; batas lintas konteks (paket `pemilihan-penyedia`, pagu `perencanaan-permintaan`, PO/GR Finance/BLM, register aset, evaluasi vendor) sudah diputuskan eksplisit (`PBJ-DEC-001`, `044`, `109`, `117`, `124`) |
| `requirement_readiness` | `PARTIALLY_READY` |
| Butir tetap `PROPOSED` | `G-K02`..`G-K06`, `G-K08`..`G-K13`, `G-K16` |
| Nilai dapat dikonfigurasi | Aturan SPK/Kontrak (`PBJ-OQ-042`), penyetuju (`PBJ-OQ-019`), retensi dan SLA (`PBJ-OQ-015`) |
| Pertanyaan yang hanya memengaruhi layar | Tidak ada (`PBJ-DEC-114`, `125` sudah menetapkan menu 7–9) |
| Prasyarat implementasi | Baris registry `ProcurementManagement / Contract` (`PBJ-DEC-123`); `GetOrderedAsync` di `pemilihan-penyedia` (`PBJ-CAP-034`) |
| Standar layar | `PBJ-FE-004` berlaku untuk semua daftar sub-modul ini |

---

## 13. Revisi 8 — blocker `kontrak-pelaksanaan` ditutup (3 Desember 2026)

| Decision ID | Ditutup oleh | Gap |
| --- | --- | --- |
| `PBJ-OQ-053` | `PBJ-DEC-126`, `127` | `G-K01` → `CONFIRMED` (pemutusan lewat persetujuan; kontrak Diputus, paket Selesai sebagian; komitmen dikurangi ke nilai ber-BAST; sisa kebutuhan lewat PR baru) |
| — | `PBJ-DEC-128` | `G-K02` → `CONFIRMED` (data minimum kontrak; jaminan, uang muka, retensi hanya arsip) |
| — | `PBJ-DEC-129` | `G-K03` → `CONFIRMED` (jadwal bertahap; banyak BAST per kontrak) |
| — | `PBJ-DEC-130` | `G-K08` → `CONFIRMED` (pola penetapan untuk kontrak ditolak/dikembalikan/ditarik) |
| — | `PBJ-DEC-131` | `G-K11` → `CONFIRMED` (nilai kontrak tertutup tanpa izin baca harga) |

| Slice | Kesiapan revisi 8 |
| --- | --- |
| `S-K1` SPK/Kontrak | `READY_FOR_DOMAIN_DESIGN` |
| `S-K3` Addendum | `READY_FOR_DOMAIN_DESIGN` |
| `S-K8` Penyelesaian | `READY_FOR_DOMAIN_DESIGN` |
| `S-K2`, `S-K4`..`S-K7`, `S-K9` | `READY_FOR_DOMAIN_DESIGN` (tidak berubah) |

**Verdict sub-modul `kontrak-pelaksanaan`: `READY_FOR_DOMAIN_DESIGN`** untuk `S-K1`..`S-K9`.

Butir yang tetap `PROPOSED` dan wajib tampil sebagai usulan di desain: `G-K04` (progres jasa), `G-K05` (kendala), `G-K06` (koreksi
BAST), `G-K09` (batas addendum), `G-K10` (definisi melewati sisa pagu), `G-K12` (notifikasi), `G-K13` (pemeriksaan alkes/obat),
`G-K16` (retensi arsip). Nilai yang dapat dikonfigurasi: aturan SPK/Kontrak (`PBJ-OQ-042`), penyetuju (`PBJ-OQ-019`), SLA dan
retensi (`PBJ-OQ-015`).

**Handoff:** `design-business-module` untuk sub-modul `kontrak-pelaksanaan`, dengan `requirement_readiness:
READY_FOR_DOMAIN_DESIGN` dan `domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di bagian 12.6). Prasyarat
implementasi tetap: baris registry `ProcurementManagement / Contract` (`PBJ-DEC-123`) dan `GetOrderedAsync` di `pemilihan-penyedia`
(`PBJ-CAP-034`).

**Catatan sesudah approval (3 Desember 2026).** Usulan yang di atas masih `PROPOSED` dikonfirmasi pemilik: `G-K04`, `G-K05`, `G-K12` (`PBJ-DEC-136`), `G-K06` (`PBJ-DEC-134`), `G-K09`, `G-K10` (`PBJ-DEC-137`), `G-K13`, `G-K16` (`PBJ-DEC-138`). Prasyarat registry terpenuhi (`PBJ-DEC-141`); `GetOrderedAsync` beserta tiga metode lain disetujui sebagai `PBJ-PS-INT` 1.2 (`PBJ-DEC-140`), belum dibangun.
