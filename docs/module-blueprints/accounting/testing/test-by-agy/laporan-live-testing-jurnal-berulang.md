# Laporan Pengujian Live Browser — Menu Jurnal Berulang (Accounting)

**Quilvian Hospital Information System — Modul Akuntansi (`NewQuilvianSystemBackend` & `QuilvianSystemFrontendDev`)**

| Bidang | Keterangan |
| :--- | :--- |
| **Menu / Fitur Diuji** | Akuntansi → **Jurnal Berulang** (`/corporate/accounting/recurring-journals`) |
| **Tanggal Pengujian** | 14 Desember 2026 |
| **Pelaksana Uji (AI Tester)** | Antigravity AI Assistant |
| **Metode Pengujian** | *Live Browser Testing* secara visual (*Headed Mode* Chrome/Chromium via Playwright) + Verifikasi API Resmi |
| **Lingkungan Frontend** | `http://localhost:3000` (Next.js App Router) |
| **Lingkungan Backend** | `https://localhost:7184/api` (ASP.NET Core) |
| **Akun Pengujian** | `superAdmin@admin.com` (Role: SuperAdmin) |
| **Badan Hukum Aktif** | `PT Metropolitan Medical Centre` (`3bf63974-a754-4b20-81ee-70894f6fb058`) |
| **Lokasi Skrip Otomasi** | `QuilvianSystemFrontendDev/test-with-agy/scripts/uji-jurnal-berulang.mjs` |
| **Lokasi Tangkapan Layar & Log** | `QuilvianSystemFrontendDev/test-with-agy/screenshots/jurnal-berulang/` (`hasil-uji.json` & 22 berkas PNG) |
| **Status Keseluruhan** | **15 Skenario Lulus, 1 Temuan Bug Nyata P2 (`BUG-RJ-001` — Pergeseran Tanggal pada Layar Ubah)** |

---

## 1. Ringkasan Eksekutif & Tujuan Pengujian

Menu **Jurnal Berulang** digunakan oleh tim Akuntansi rumah sakit untuk menyusun **template jurnal bulanan yang berulang secara rutin**—seperti penyusutan peralatan medis IGD, akrual gaji perawat, tagihan listrik/air gedung, pembebanan pemakaian persediaan obat dan alat kesehatan, hingga provisi jasa medis dokter.

Sebelum pengujian ini dilakukan, layar **Daftar Template** hanya memuat **1 baris data** (`UJI-012-D2`), sehingga sulit untuk melihat perbedaan visual status (`Aktif` vs `Tidak Aktif`), jenis jurnal, jadwal terbit, masa berlaku (tanggal batas vs *tanpa batas*), variasi nominal, jumlah penerbitan (`Belum pernah` vs `N kali`), maupun mekanisme paginasi.

Melalui pengujian *live browser* ini, seluruh alur kerja telah dijalankan dan diperkaya menjadi **13 template aktif & tidak aktif** (1 data awal + **12 template skenario rumah sakit nyata** yang disertai **9 dokumen jurnal berstatus `Draft`** hasil penerbitan pada periode `2026-07`, `2026-08`, dan `2026-09`):

1. **Alur Utama (P0)**: Login, verifikasi badan hukum `PT Metropolitan Medical Centre`, pembuatan template 2 baris dan 3 baris lewat formulir antarmuka web, penampilan 13 baris pada layar Daftar Template.
2. **Kepatuhan Bisnis Rumah Sakit (P1)**: Template baru selalu lahir **Tidak Aktif**, aktivasi melalui modal konfirmasi terpisah, akun *Control Account* terkunci otomatis, akun beban wajib mengisi *Unit Biaya*, penolakan jenis `Jurnal Alokasi (JA)` dengan HTTP `422`, dan penerbitan jurnal yang selalu berstatus `Draft`.
3. **Validasi Negatif & Data Ngasal (P2–P3)**: Penolakan form tidak seimbang, penolakan baris berisi Debit & Kredit sekaligus, penolakan tanggal terbit di luar `1..28` (contoh: `31`), penolakan rentang tanggal terbalik (`Berlaku Sampai` < `Berlaku Mulai`), serta pengujian filter status, filter jenis jurnal, pencarian, *empty state*, paginasi `10 baris`, dan halaman rincian beserta tab `Riwayat Penerbitan`.
4. **Temuan Cacat Nyata (`BUG-RJ-001` / P2)**: Ditemukan bug nyata saat melakukan **Ubah Template** (`T08b`) di zona waktu Indonesia (WIB / UTC+7): tanggal `Berlaku Mulai` dan `Berlaku Sampai` bergeser mundur **1 hari** setiap kali template dibuka untuk disunting dan disimpan ulang, akibat fungsi `toDateInputValue` di frontend menggunakan `.toISOString()` (UTC).

---

## 2. Alur Proses Bisnis Jurnal Berulang (Step-by-Step)

Agar mudah dipahami oleh staf akuntansi, HR, dan manajemen rumah sakit, berikut adalah alur kerja menu Jurnal Berulang dari awal hingga jurnal disahkan:

```text
[1. Daftar Template] ──(+ Tambah Template)──> [2. Form Susun Template]
   - Pilih Badan Hukum                           - Isi Kode, Nama, Jenis Jurnal
   - Filter Status / Jenis / Cari                - Atur Jadwal (tgl 1 s/d 28) & Masa Berlaku
                                                 - Isi Min. 2 Baris (Debit = Kredit)
                                                 - Akun Beban wajib pilih Unit Biaya
                                                            │
                                                    (Simpan Template)
                                                            ▼
[4. Jurnal Draft di Layar Jurnal] <──(Terbit Otomatis/Manual)── [3. Halaman Detail Template]
   - Status selalu "Draft"                                        - Status awal: "Tidak Aktif"
   - Tetap wajib diajukan & disahkan                              - Periksa Baris Template
     manual oleh pejabat akuntansi                                - Klik "Aktifkan Template" -> Konfirmasi
                                                                  - Pantau tab "Riwayat Penerbitan"
```

### Contoh Konkret Skenario Rumah Sakit:
Misalkan Bagian Akuntansi RS Metropolitan Medical Centre ingin mencatat **Akrual Gaji dan Tunjangan Keperawatan Bulanan** (`GAJI-KEPERAWATAN`) setiap tanggal **25** sebesar **Rp 80.000.000**:
1. Petugas menekan **`+ Tambah Template`**, mengisi kode `GAJI-KEPERAWATAN`, memilih jenis `Jurnal Umum`, tanggal terbit `25`, berlaku mulai `01 Januari 2026`, dan mengosongkan `Berlaku Sampai` (*tanpa batas akhir*).
2. Pada **Baris Template**, petugas menekan **`+ Tambah Baris`** sehingga menjadi 3 baris:
   - Baris 1 (Debit): `5-2001 Beban Gaji dan Tunjangan` | Unit Biaya: `Pusat Biaya Departemen Keperawatan` | **Rp 45.000.000**
   - Baris 2 (Debit): `5-2001 Beban Gaji dan Tunjangan` | Unit Biaya: `Pusat Biaya Instalasi Rawat Inap` | **Rp 35.000.000**
   - Baris 3 (Kredit): `1-1004 Bank Operasional` | Unit Biaya: *Tidak diperlukan* | **Rp 80.000.000**
3. Panel **Ringkasan Input** di kanan layar otomatis menampilkan badge **`Seimbang`** dengan selisih `Rp 0`, lalu petugas menekan **`Simpan Template`**.
4. Sistem menyimpan template dalam status **`Tidak Aktif`** (agar tidak langsung menerbitkan jurnal sebelum diperiksa). Setelah dicek di halaman Detail, petugas menekan **`Aktifkan Template`** dan mengonfirmasi pada dialog modal.
5. Ketika jadwal terbit berjalan (atau diterbitkan manual per periode), sistem membentuk jurnal **`JU/2026/09/00009`** berstatus **`Draft`**. Petugas dapat mengeklik tab **`Riwayat Penerbitan (3)`** → **`Buka Jurnal`** untuk memeriksa dan mengajukan pengesahan jurnal tersebut di layar Jurnal.

---

## 3. Daftar 13 Data Template pada Layar Jurnal Berulang

Berikut seluruh data template pada badan hukum `PT Metropolitan Medical Centre` yang kini tampil pada layar Daftar Template (1 data awal + 12 data hasil pengujian):

| No | Kode Template | Nama Template | Jenis Jurnal | Jadwal Terbit | Masa Berlaku | Nilai (IDR) | Terbit | Status | Jalur Pembuatan |
| :---: | :--- | :--- | :--- | :--- | :--- | ---: | :---: | :---: | :--- |
| 1 | `ALOKASI-LINEN-KAMAR` | Pembebanan Persediaan Linen & Kamar Pasien Rawat Inap | Jurnal Penyesuaian | Bulanan, tgl 10 | 01 Jan 2026 — 31 Des 2026 | Rp 4.800.000 | Belum pernah | Tidak Aktif | UI Browser (Form + Ubah) |
| 2 | `ALOKASI-UTIL-ICU` | Pembebanan Biaya Utilitas Listrik Unit ICU | Jurnal Umum | Bulanan, tgl 27 | 01 Apr 2026 — 31 Mar 2027 | Rp 6.400.000 | Belum pernah | Aktif | API Resmi |
| 3 | `AMORT-ALKES-RANAP` | Pembebanan Persediaan Alat Kesehatan Rawat Inap | Jurnal Penyesuaian | Bulanan, tgl 28 | 01 Mar 2026 — 31 Des 2026 | Rp 14.200.000 | 1 kali | Aktif | API Resmi + Generate |
| 4 | `AMORT-OBAT-IGD` | Pemakaian Rutin Persediaan Obat Paket IGD | Jurnal Penyesuaian | Bulanan, tgl 15 | 01 Feb 2026 — 31 Des 2026 | Rp 8.750.000 | Belum pernah | Aktif | API Resmi |
| 5 | `BALIK-AKRUAL-UTIL` | Jurnal Pembalik Akrual Utilitas Awal Bulan | Jurnal Pembalik | Bulanan, tgl 1 | 01 Jan 2026 — *tanpa batas* | Rp 7.500.000 | Belum pernah | Aktif | API Resmi |
| 6 | `DROP-KAS-OPERASIONAL` | Pengisian Rutin Kas Besar Operasional Bulanan | Jurnal Umum | Bulanan, tgl 3 | 01 Jan 2026 — 31 Des 2026 | Rp 15.000.000 | Belum pernah | Tidak Aktif | API Resmi |
| 7 | `GAJI-KEPERAWATAN` | Akrual Gaji dan Tunjangan Keperawatan Bulanan | Jurnal Umum | Bulanan, tgl 25 | 01 Jan 2026 — *tanpa batas* | Rp 80.000.000 | 3 kali | Aktif | UI Browser (3 Baris) + Generate |
| 8 | `JASA-MEDIS-DOKTER` | Provisi Beban Jasa Medis Dokter Spesialis | Jurnal Penyesuaian | Bulanan, tgl 26 | 01 Jan 2026 — *tanpa batas* | Rp 35.000.000 | Belum pernah | Aktif | API Resmi |
| 9 | `LISTRIK-AIR-RS` | Tagihan Listrik, Air, dan Telepon Gedung Utama | Jurnal Umum | Bulanan, tgl 20 | 01 Jan 2026 — *tanpa batas* | Rp 28.000.000 | 1 kali | Aktif | UI Browser (3 Baris) + Generate |
| 10 | `REKLAS-PEND-FARMASI` | Reklasifikasi Pendapatan Paket Farmasi Rawat Jalan | Jurnal Penyesuaian | Bulanan, tgl 5 | 01 Mei 2026 — *tanpa batas* | Rp 3.250.000 | 1 kali | Aktif | API Resmi + Generate |
| 11 | `REKLAS-PENUNJANG` | Penyesuaian Pendapatan Penunjang Medis Lab & Radiologi | Jurnal Penyesuaian | Bulanan, tgl 12 | 01 Jun 2026 — 31 Des 2026 | Rp 5.600.000 | 1 kali | Tidak Aktif | API Resmi + Generate + Nonaktif |
| 12 | `SUSUT-MEDIS-IGD` | Penyusutan Bulanan Peralatan Medis IGD | Jurnal Penyesuaian | Bulanan, tgl 28 | 01 Jan 2026 — 31 Des 2027 | Rp 12.500.000 | 2 kali | Aktif | UI Browser + Generate |
| 13 | `UJI-012-D2` | UJI-012 langkah D2 - template Kas Kecil *(data awal)* | Jurnal Umum | Bulanan, tgl 25 | 01 Sep 2026 — *tanpa batas* | Rp 100.000 | 1 kali | Tidak Aktif | Data awal existing |

---

## 4. Matriks Hasil Pengujian Berbasis Risiko (P0 s/d P5)

| ID | Prioritas | Skenario Uji | Hasil yang Diharapkan | Hasil Aktual | Status | Bukti Visual |
| :---: | :---: | :--- | :--- | :--- | :---: | :--- |
| **T01** | **P0** | Login SuperAdmin & buka `/corporate/accounting/recurring-journals` | Halaman terbuka utuh dengan badan hukum `PT Metropolitan Medical Centre`, tanpa blank/HTTP 500. | Halaman terbuka normal (`200 OK`). | **PASS** | `01-daftar-awal.png` |
| **T02** | **P1** | Cek pemberitahuan pada Form Tambah Template | Tampil banner informasi *"Template baru lahir tidak aktif"*. | Banner info tampil jelas di bagian atas formulir. | **PASS** | `02-form-tambah-kosong.png` |
| **T03** | **P1** | Cek akun *Control Account* pada dropdown Akun | Akun *control account* (mis. `1-1002 Kas Kasir`) tampil nonaktif (*disabled*) dan alert penjelasan muncul. | `isControlDisabled: true`, alert informasi *control account* tampil. | **PASS** | `03-akun-control-nonaktif.png` |
| **T04** | **P2** | Uji akun beban wajib Unit Biaya & jumlah tidak seimbang (`5.000.000` vs `3.500.000`) | Unit Biaya menandai *"Wajib dipilih"*, badge **`Belum Seimbang`**, selisih `Rp 1.500.000`, tombol `Simpan Template` terkunci. | Seluruh penjaga berfungsi; tombol Simpan terkunci (`disabled`). | **PASS** | `04-validasi-tidak-seimbang.png` |
| **T05** | **P2** | Uji data ngasal: isi Debit & Kredit `> 0` pada baris yang sama | Muncul peringatan baris agar mengisi salah satu sisi saja dan tombol Simpan terkunci. | Peringatan tampil dan tombol Simpan tetap terkunci. | **PASS** | `05-validasi-debit-kredit-ganda.png` |
| **T06** | **P3** | Uji data ngasal: Tanggal Terbit `31` & `Berlaku Sampai` (`2026-06-01`) < `Berlaku Mulai` (`2026-06-15`) | Muncul pesan galat validasi rentang `1..28` dan urutan tanggal mulai-berakhir. | Kedua pesan validasi inline tampil akurat. | **PASS** | `06-validasi-tanggal-ngasal.png` |
| **T06b** | **P1** | Uji kirim template dengan jenis `Jurnal Alokasi (JA)` | Backend menolak `422 Unprocessable Entity` dan toast galat tampil. | Ditolak `422` dengan pesan *"Jenis jurnal JA hanya dibentuk dari layar Alokasi Biaya."* (`task-167`). | **PASS** | `06b-tolak-jenis-alokasi-422.png` |
| **T07** | **P0** | Buat 4 template lengkap via UI (termasuk 3 baris, unit biaya, masa berlaku) & aktifkan lewat modal | Tersimpan berstatus awal `Tidak Aktif`, lalu status berubah `Aktif` setelah konfirmasi modal. | Ke-4 template tersimpan dan 3 di antaranya berhasil diaktifkan melalui modal konfirmasi. | **PASS** | `07-form-terisi-seimbang.png` s/d `10-detail-aktif.png` |
| **T08** | **P2** | Ubah nama template `ALOKASI-LINEN-KAMAR` melalui layar Ubah | Nama baru tersimpan dan tampil pada judul rincian template. | Nama baru tersimpan dan tampil di header halaman rincian (`200 OK`). | **PASS** | — |
| **T08b** | **P2** | **Temuan Bug Nyata:** Konsistensi tanggal `Berlaku Mulai` / `Berlaku Sampai` saat Ubah Template | Tanggal `Berlaku Mulai` dan `Berlaku Sampai` tidak berubah saat hanya menyunting nama template. | **Tanggal bergeser mundur 1 hari** (`30 Des 2025` → `29 Des 2025`) karena `toDateInputValue` memakai `.toISOString()` UTC. | **FAIL (BUG)** | Rincian di Bagian 6 |
| **T09** | **P1** | Buat 8 template tambahan + terbitkan 9 jurnal `Draft` melalui endpoint resmi | Seluruh template tersimpan dan jurnal yang diterbitkan berstatus `Draft`. | 13 template total di DB dan 9 dokumen jurnal terbit di periode `2026-07` s/d `2026-09`. | **PASS** | — |
| **T10** | **P0** | Muat ulang layar Daftar Template (13 baris) | Seluruh 13 baris tampil dengan kolom lengkap (`No`, `Kode`, `Nama`, `Jenis`, `Jadwal`, `Masa Berlaku`, `Nilai`, `Terbit`, `Status`). | 13 baris tampil lengkap dan rapi di satu tabel. | **PASS** | `11-daftar-13-template-lengkap.png`, `21-tampilan-akhir-daftar-lengkap.png` |
| **T11** | **P2** | Uji Filter Status (`Aktif`, `Tidak aktif`) dan Filter Jenis (`Jurnal Penyesuaian`) | Jumlah baris tersaring sesuai kriteria backend. | `Aktif`: 9 baris, `Tidak aktif`: 4 baris, `Jurnal Penyesuaian`: 7 baris. | **PASS** | `12-filter-status-aktif.png`, `13-filter-status-tidak-aktif.png`, `14-filter-jenis-penyesuaian.png` |
| **T12** | **P2** | Uji Pencarian kata kunci (`SUSUT`, `TIDAK-ADA-999`) & tombol reset filter | Kata kunci `SUSUT` memunculkan 1 baris; kata kunci tak dikenal memunculkan pesan *empty state*. | `SUSUT` → 1 baris; `TIDAK-ADA-999` → tampil *"Tidak ada template yang cocok dengan penyaring."* | **PASS** | `15-pencarian-kosong.png` |
| **T13** | **P2** | Uji Paginasi `10 baris` lintas Halaman 1 dan Halaman 2 | Halaman 1 menampilkan baris `1–10` dan Halaman 2 menampilkan baris `11–13`. | Halaman 1: 10 baris; Halaman 2: 3 baris (`Menampilkan 11 sampai 13 dari 13 data`). | **PASS** | `16-paginasi-halaman-1.png`, `17-paginasi-halaman-2.png` |
| **T14** | **P1** | Double-click baris `GAJI-KEPERAWATAN` → Tab Baris (3) → Tab Riwayat (3) → Buka Jurnal Draft | Halaman Detail memuat 3 baris (`Rp 80.000.000`), 3 riwayat terbit, dan tombol `Buka Jurnal` membuka jurnal `Draft`. | Membuka `/corporate/accounting/journals/...` dengan status `Draft` (`JU/2026/09/00009`). | **PASS** | `18-detail-baris-3-akun.png`, `19-detail-riwayat-penerbitan.png`, `20-jurnal-draft-hasil-terbit.png` |
| **T15** | **P4** | Audit Visual, Layout Responsif, dan Konsol Browser | Bebas horizontal overflow, bebas HTTP 500, bebas runtime JS error. | `overflowX: false`, `http500Count: 0`, `fatalJsErrors: 0` (tercatat 12 log CSP foto profil dev eksternal). | **PASS** | `21-tampilan-akhir-daftar-lengkap.png` |

---

## 5. Spesifikasi Endpoint API (Gaya Swagger)

Seluruh endpoint yang divalidasi selama pengujian berada pada controller berikut:

- **Controller**: `RecurringJournalController`
- **Swagger Group Tag**: `[Tags("Corporate / Accounting / Recurring Journal")]`
- **Base Route**: `/api/v1/corporate/accounting/recurring-journals`

| Method | Path | Deskripsi | Hak Akses (`[AccessPermission]`) | Request | Response |
| :---: | :--- | :--- | :--- | :--- | :--- |
| `GET` | `/` | Mengambil daftar template jurnal berulang berhalaman dengan filter badan hukum, status aktif, jenis jurnal, dan pencarian teks. | `RecurringJournal : Read` | Query: `legalEntityId`, `journalTypeId`, `isActive`, `search`, `pageNumber`, `pageSize` | `200 OK` — `ApiResponse<PagedResult<RecurringJournalListResponse>>` |
| `GET` | `/{id}` | Mengambil rincian satu template beserta seluruh baris debit/kreditnya. | `RecurringJournal : Read` | Path: `id` (Guid) | `200 OK` — `ApiResponse<RecurringJournalDetailResponse>` |
| `GET` | `/{id}/runs` | Mengambil riwayat penerbitan template per periode beserta nomor dan status terkini jurnal yang dihasilkan. | `RecurringJournal : Read` | Path: `id` (Guid) | `200 OK` — `ApiResponse<List<RecurringJournalRunResponse>>` |
| `POST` | `/` | Membuat template baru beserta seluruh barisnya. Template baru selalu dibuat tidak aktif (`IsActive = false`). Menolak `400` bila `< 2` baris atau tidak seimbang, menolak `422` untuk `JA` atau *control account*. | `RecurringJournal : Create` | Body: `CreateRecurringJournalRequest` | `201 Created` — `ApiResponse<RecurringJournalDetailResponse>` |
| `PUT` | `/{id}` | Mengubah kepala dan seluruh baris template (mengganti baris lama secara utuh). | `RecurringJournal : Update` | Path: `id`, Body: `UpdateRecurringJournalRequest` | `200 OK` — `ApiResponse<RecurringJournalDetailResponse>` |
| `PATCH` | `/{id}/activate` | Mengaktifkan template setelah memeriksa ulang kelayakan seluruh baris, akun, dan unit biaya. | `RecurringJournal : Activate` | Path: `id` (Guid) | `200 OK` — `ApiResponse<RecurringJournalDetailResponse>` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan template agar berhenti terbit di siklus berikutnya (jurnal yang sudah terbit tetap utuh). | `RecurringJournal : Activate` | Path: `id` (Guid) | `200 OK` — `ApiResponse<RecurringJournalDetailResponse>` |
| `POST` | `/{id}/generate` | Menerbitkan satu jurnal `Draft` secara manual dari template aktif untuk tanggal/periode akuntansi tertentu. | `RecurringJournal : Generate` | Path: `id`, Body: `GenerateRecurringJournalRequest` (`accountingDate`) | `201 Created` / `200 OK` — hasil penerbitan periode |

---

## 6. Temuan Cacat & Catatan Perbaikan (Defect Findings)

### 6.1 Bug P2 — `BUG-RJ-001`: Tanggal Berlaku Template Bergeser Mundur 1 Hari saat Disunting (`Ubah`)
- **Lokasi Sumber**: `QuilvianSystemFrontendDev/src/utils/corporate/accounting/chart-of-account/chart-of-account-utils.jsx` baris `120–125` (`toDateInputValue`), yang dipanggil oleh `use-recurring-journal-editor.jsx` baris `243–246`.
- **Akar Masalah**:
  ```javascript
  export const toDateInputValue = (value) => {
    if (!value) return "";
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) return "";
    return date.toISOString().slice(0, 10);
  };
  ```
  Backend mengirimkan tanggal sebagai `"2026-01-01T00:00:00"` (tanpa sufiks `Z`). Pada peramban pengguna di Indonesia (WIB / UTC+7), `new Date("2026-01-01T00:00:00")` ditafsirkan sebagai tengah malam waktu lokal (`2026-01-01 00:00:00+07:00`). Pemanggilan `.toISOString()` mengonversinya ke UTC menjadi `"2025-12-31T17:00:00.000Z"` sehingga dipotong menjadi `"2025-12-31"`.
- **Dampak Bisnis**: Setiap kali petugas Akuntansi membuka halaman **Ubah** hanya untuk mengedit nama template, keterangan baris, atau nominal—lalu menekan **Simpan Template**—tanggal `Berlaku Mulai` dan `Berlaku Sampai` diam-diam mundur 1 hari di database.
- **Rekomendasi Perbaikan**: Gunakan pemotongan string tanggal langsung jika format diawali `YYYY-MM-DD` (atau format tanggal lokal `getFullYear()`/`getMonth()`/`getDate()` seperti pada `utils/shared/date-picker-utils.jsx`) alih-alih `.toISOString()`.

### 6.2 Catatan UI/UX & Lingkungan (P4–P5)
1. **Tombol `Duplikasi` dan `Hapus` di Layar Detail**: Kedua tombol tampil dalam kondisi `disabled` permanen dengan tooltip *"Fitur duplikasi/hapus belum didukung oleh backend"*. Ini sudah sesuai transparansi kontrak saat ini, namun secara ergonomis pengguna baru mungkin mengira izin aksesnya kurang bila tidak mengarahkan kursor (*hover*) ke tombol.
2. **Nama Akun `5-2003` vs Akun Kredit Penyusutan**: Pada COA dev saat ini, akun `1-4002 Akumulasi Penyusutan – Alat Medis` bertanda `isControlAccount: true`, sehingga template penyusutan tidak dapat mengkredit `1-4002` secara langsung (terkunci sesuai aturan *Control Account*). Bila penyusutan dicatat modul Aset Tetap, hal ini wajar; namun bila penyusutan manual/berulang ingin memakai akun akumulasi non-subledger, tim Akuntansi perlu meninjau penanda `isControlAccount` pada bagan akun resmi.
3. **Log Konsol CSP Foto Profil (Lingkungan Dev)**: Teramati 12 pesan CSP di konsol karena URL foto profil pengguna SuperAdmin mengarah ke `https://api-dev.quilvian-mmchospital.com/uploads/...`, yang tidak termasuk dalam direktif `img-src` pada `localhost:3000`. Tidak mengganggu fungsionalitas modul Akuntansi maupun menimbulkan error runtime JS (`fatalJsErrors: 0`).
