# Laporan UAT Accounting — Buku Bersih PT MDC, 15 Desember 2026

| Field | Nilai |
|---|---|
| Label | **UAT dijalankan agen AI atas perintah Rizki 15 Des 2026, bukan tim independen** |
| Perintah | Rizki, 15 Desember 2026: tidak ada tim UAT, agen menjadi penguji sampai Accounting dapat dipakai untuk pembukuan sungguhan, kecuali merge ke integration |
| Buku uji | `LE-MDC-001` PT Metropolitan Diagnostic Centre di DB dev. Buku PT MMC tidak disentuh |
| Bagan akun | [`02-draf-bagan-akun-rs.csv`](02-draf-bagan-akun-rs.csv) — draf, belum disetujui akuntan |
| Aturan posting | [`03-draf-katalog-kejadian-aturan-posting.csv`](03-draf-katalog-kejadian-aturan-posting.csv) — draf, belum disetujui akuntan |
| Bukti mentah | `QuilvianSystemFrontendDev/test-with-agy/accounting/uat-acc-20261215/` — skrip `.mjs`, hasil `.json`, potret layar `layar/*.png`. Folder ini di-gitignore dan hanya ada di PC kantor (R-1) |
| Pembaca | Rizki, akuntan rumah sakit, admin sistem |

## 1. Ringkasan

UAT menjalankan satu siklus pembukuan lengkap pada buku kosong: bagan akun, saldo awal, jurnal
bertingkat, jurnal berulang, kejadian dari Finance, rekonsiliasi subledger, laporan, anggaran,
alokasi biaya, kunci grup akun, tutup buku bulanan Januari sampai Desember 2026, penjadwal jurnal
berulang dan coba ulang kejadian, serta tutup tahun 2026 ke laba ditahan.

| Hasil | Jumlah |
|---|---|
| Kasus API | 179, seluruhnya `PASS` sesudah koreksi (149 sebelum restart K-5, 30 sesudahnya: U10b 11, U12 19) |
| `FAIL` karena rancangan uji, sudah diuji ulang dengan harapan yang benar | 7 (bagian 5) |
| Kasus layar (Playwright, server FE dijalankan Rizki) | 16: 14 `PASS`, 1 `FAIL` karena harapan skrip, 1 `FAIL` berupa temuan kecil FE |
| Kasus layar uji ulang perbaikan T-1 | 8, seluruhnya `PASS` pada putaran kedua |
| Kasus layar sesudah tutup tahun | 5: 4 `PASS`, L23 `FAIL` karena harapan skrip lalu L23b `PASS` |
| Cacat yang merusak angka atau membocorkan hak | 0 |
| Temuan go-live | 1 tinggi di FE (T-1, selesai 15 Des 2026: build FE Rizki berhasil, commit `72237579b` ter-push), sisanya urutan kerja dan konfigurasi (bagian 6) |

Siklus yang menunggu konfigurasi K-5 diuji sesudah Rizki menyalakan ulang backend pada
15 Desember 2026 pukul 15.01 WIB: penyusutan Desember oleh penjadwal, coba ulang kejadian saat
grup akun terkunci, tutup buku Desember, dan tutup tahun 2026 (U10b, U12). Yang masih belum diuji
tinggal butir yang bergantung pada modul lain dan data produksi (bagian 7). Badan hukum utama DB dev
sudah dikembalikan ke PT MMC.

## 2. Cara uji

| Unsur | Isi |
|---|---|
| Pelaku | Tujuh akun peran di departemen HR "Akuntansi": Viewer, Staff, Approver, Manager, Auditor, Administrator, Director. Sandi acak hanya di variabel lingkungan `QUILVIAN_ACC_*` |
| Pengirim Finance | Disimulasikan SuperAdmin lewat `POST accounting-events`, karena pengirim Finance mati bawaan dan akun layanannya belum ada (K-3). Bentuk pesan meniru `FinanceAccountingOutboxService.BuildPayloadJson` |
| Badan hukum utama | Dipindah sementara ke PT MDC atas izin Rizki (`04-utama-ke-mdc.json`), dikembalikan ke PT MMC 15 Des 2026 sesudah tutup tahun diuji (`99-pulihkan-utama-mmc.json`) |
| Penjadwal | Diuji sesudah restart K-5: aktor `sistem.penjadwal` (`5ce0a771-0000-4000-8000-000000000001`), jurnal berulang aktif (poll 3600 detik, jam 02.00), coba ulang kejadian aktif (poll 30 detik, tenggang 120 detik, batas 3) |
| Unit biaya | Enam unit "UAT MDC ..." (Administrasi Umum, Keuangan, Rawat Jalan, Laboratorium, Radiologi, Farmasi) |
| Hitungan pembanding | Saldo dan laba dihitung mandiri di skrip dari transaksi yang dikirim, lalu dibandingkan dengan laporan sistem. Tidak ada angka yang disalin dari layar ke harapan |
| Penulisan data | Hanya lewat API dengan akun peran. Tanpa SQL tulis |

## 3. Hasil per area

| Kode | Area | Berkas hasil | Kasus | Yang terbukti |
|---|---|---|---|---|
| U02 | Matriks hak | `10-uji-matriks-izin.json` | 7 | Ketujuh peran menerima 403 tepat sesuai matriks pada 150 endpoint (Administrator 149) |
| U03 | Saldo awal | `11-saldo-awal.json` | 8 | Jurnal Saldo Awal 28 baris disahkan; neraca saldo seimbang Rp 8.881 jt; neraca 31 Jan seimbang Rp 7.401 jt; sesudah tanda kontrol menyala, jurnal manual ke akun kontrol ditolak 422 |
| U04 | Jurnal bertingkat | `12-jurnal-bertingkat.json`, `putaran1/` | 14 (dua putaran) | Ambang JU: < Rp 25 jt 1 tingkat, ≥ Rp 25 jt 2 tingkat, ≥ Rp 100 jt 3 tingkat; beban tanpa unit ditolak; unit badan hukum lain ditolak; tidak seimbang ditolak; pembalikan penuh |
| U05 | Jurnal berulang | `13-jurnal-berulang.json` | 6 | Template penyusutan 7 baris, 11 siklus Jan–Nov disahkan; terbit ganda ditolak; template ke akun kontrol ditolak |
| U06a | Penyelarasan akun kontrol | `14-selaras-akun-kontrol.json` | 7 | Daftar akun kontrol diselaraskan dengan peta Finance (temuan T-2); reklasifikasi piutang Rp 370 jt tiga tingkat |
| U06b | Kejadian Finance | `15-kejadian-finance.json`, `15b-koreksi-uji-kejadian.json` | 32 | 69 jenis kejadian dan aturan posting; 23 kejadian Februari dijurnal; kiriman ulang tidak menggandakan jurnal; tujuh pesan cacat ditolak di pintu; siklus Tertahan → daftar → aturan → coba ulang; rekonsiliasi subledger Berselisih → pernyataan ulang → Bersih |
| U07 | Laporan | `16-laporan.json` | 12 | Buku besar, laba rugi (bulan dan s.d.), neraca seimbang Rp 7.162,5 jt, rasio, laba rugi unit, rekap pajak, rekonsiliasi pajak, tujuh ekspor CSV, hak baca Viewer |
| U08 | Anggaran | `17-anggaran.json` | 14 | Anggaran 3 tingkat; lima jenis baris salah ditolak; revisi, tolak dengan alasan, hapus; realisasi beban dan target pendapatan |
| U09 | Alokasi biaya | `18-alokasi-biaya.json`, `18b-koreksi-uji-alokasi.json` | 11 | Klasifikasi unit, peta pendapatan, dua aturan, simulasi, jurnal JA tiga langkah, laba rugi unit sesudah alokasi, akun alokasi terkunci |
| U10 | Kunci grup akun | `19-kunci-grup.json` | 19 | Kunci grup 5-3000 Maret menahan pengajuan jurnal manual dan draf hasil kejadian; hanya akun grup; buka kunci wajib alasan; riwayat |
| U11 | Tutup buku | `20-tutup-buku.json` | 19 | Ajukan → tolak beralasan → ajukan ulang → setujui → tutup permanen → buka kembali ke Tutup Sementara; pengaju tidak dapat menyetujui sendiri; kejadian Gagal dan subledger belum lengkap menahan; Januari–November ditutup permanen |
| L | Layar | `21-bukti-layar.json`, `layar/` | 16 | Empat belas layar membaca buku PT MDC tanpa galat halaman atau API |
| U10b | Penjadwal coba ulang kejadian saat grup terkunci | `24-penjadwal-kunci-grup.json` | 11 | Kejadian Langsung Sahkan ke grup terkunci tetap Diterima tanpa jurnal; penjadwal mencoba ulang sendiri (jeda nyata 2, 5, 15 menit); sesudah grup dibuka, jurnal terbit dan disahkan atas nama "Sistem Penjadwal Otomatis"; grup yang tetap terkunci membuat kejadian Gagal sesudah tiga percobaan dan menahan tutup buku; coba ulang Manager sesudah dibuka berhasil. Log mencatat tiga siklus penjadwal yang sama |
| U12 | Desember dan tutup tahun | `25-tutup-tahun.json` | 19 | Draf penyusutan Desember dibuat `sistem.penjadwal` lalu disahkan; periode 2027 hanya oleh Administrator; pratinjau tutup tahun ditolak selama Desember terbuka; Desember Tutup Sementara; pratinjau = laba rugi; JT disusun Manager, tidak dapat disetujui sendiri, disahkan; laba ditahan bergeser tepat sebesar laba bersih; saldo awal 2027 = saldo akhir 2026; Desember Tutup Permanen |
| L2 | Layar sesudah tutup tahun | `26-bukti-layar-tutup-tahun.json`, `26b-ulang-l23.json`, `layar/tutup-tahun/` | 5 + 1 | Sesi baru memakai PT MMC sesudah badan hukum utama dipulihkan; daftar jurnal memuat JT/JP/JU Desember; neraca Januari 2027 seimbang dengan laba ditahan Rp 912,25 jt; layar Tutup Tahun 2026 menampilkan alasan penolakan dari backend |
| T1 | Uji ulang perbaikan T-1 | `22-bukti-perbaikan-t1.json`, `layar/t1/` | 8 | Sesi baru tanpa pilihan tersimpan memakai badan hukum utama backend; pilihan manual tetap dihormati; daftar jurnal, periode, dan aturan posting hanya diminta dengan badan hukum terpilih |

## 4. Jejak angka utama

| Titik | Nilai | Sumber |
|---|---|---|
| Neraca saldo Januari sesudah saldo awal | Debit = Kredit = Rp 8.881.000.000 | U03-03 |
| Laba Februari | Rp 18.100.000; s.d. Februari −Rp 159.900.000 | U07-03 |
| Neraca 28 Februari | Aset Rp 7.162,5 jt = Liabilitas Rp 1.774,4 jt + Ekuitas Rp 5.388,1 jt | U07-06 |
| Alokasi Februari | Pool Rp 18,4 jt habis dibagi; laba perusahaan tetap Rp 18,1 jt | U09-04, U09-09, U09-08b |
| Subledger Maret (lima akun kontrol) | 1-1002 Rp 10,9 jt; 1-1003 Rp 3,65 jt; 1-2001 Rp 327,45 jt; 2-1001 Rp 160 jt; 2-1002 Rp 75 jt — sama persis dengan buku besar | U11-18 |
| Laba rugi 2026 | Pendapatan Rp 128,5 jt − beban Rp 764,25 jt = rugi Rp 635,75 jt; Desember saja −Rp 47,75 jt (penyusutan 47,5 jt + kejadian A 0,25 jt) | U12-04, U12-07 |
| Jurnal penutup | `JT/2026/12/00001` tanggal 31 Des 2026, 27 baris, debit = kredit Rp 784,15 jt | U12-09 |
| Laba ditahan 3-2001 | Rp 1.548 jt → Rp 912,25 jt; total ekuitas tetap Rp 4.912,25 jt | U12-14 |
| Neraca 31 Januari 2027 | Aset Rp 6.686,65 jt = Liabilitas Rp 1.774,4 jt + Ekuitas Rp 4.912,25 jt; laba tahun berjalan Rp 0 | U12-15, L22 |
| Status periode | 2026-01..12 Tutup Permanen; 2027-01..12 Terbuka | U12-19 |

## 5. `FAIL` yang berasal dari rancangan uji

Setiap `FAIL` di bawah ini diselidiki ke source dan kontrak, lalu diuji ulang dengan skrip
terpisah. Berkas `FAIL` aslinya tidak diubah.

| Kasus | Harapan skrip yang salah | Perilaku sistem menurut kontrak | Uji ulang |
|---|---|---|---|
| U06-09 | Mencari jurnal lewat ruas `documentNumber` di daftar jurnal | Daftar jurnal tidak memuat ruas itu; pencarian memakai nomor jurnal dan keterangan | U06-09b `PASS` |
| U06-29 | Saldo untuk akun bukan kontrol tersimpan lalu Gagal | Ditolak 400 di pintu dan tidak tersimpan | U06-29b `PASS` |
| U07 putaran 1 | Farmasi tampil di laba rugi unit; ekspor berupa berkas spreadsheet | Baris bernilai nol semua disembunyikan; ekspor `text/csv` | Putaran 2 12/12 `PASS` |
| U09-08 | Kolom alokasi bertanda biaya | Bertanda dampak pada laba (`api-contract.md` baris 2491–2492) | U09-08b `PASS` |
| U09-10 | Jurnal manual ke akun alokasi ditolak saat disimpan | Ditolak 422 saat diajukan atau disahkan (`api-contract.md` baris 2280) | U09-10b `PASS` |
| L10 | Teks "UAT MDC" muncul di Realisasi Anggaran Beban | Layar menampilkan baris per akun bila filter "Semua unit"; angkanya cocok dengan U08 | Tidak perlu |
| L23 | Tahun buku bawaan layar Tutup Tahun adalah 2026 | Bawaan = tahun sebelum tahun berjalan bila ada, selain itu opsi teratas; PT MDC tidak punya 2025 sehingga 2027 terpilih dan pratinjaunya benar ditolak 409 | L23b dengan 2026 dipilih `PASS` |

Selain itu, nomor kasus di `12-jurnal-bertingkat.json` dan `14-selaras-akun-kontrol.json` sempat
tertimpa id jurnal oleh pembantu laporan. Nomornya dipulihkan, id jurnal dipindah ke `idData`, dan
koreksinya dicatat di bagian `catatan` berkas itu.

## 6. Temuan

### T-1 — Layar Accounting memakai badan hukum bawaan yang ditulis di kode · **Tinggi · go-live · FE · selesai, `72237579b`**

`use-accounting-legal-entity.jsx` memakai `DEFAULT_ACCOUNTING_LEGAL_ENTITY_ID`
(`3bf63974-...`, PT MMC di DB dev) setiap kali `sessionStorage` kosong, yaitu pada setiap tab dan
sesi baru. Badan hukum utama di backend (`MstLegalEntity.IsDefault`) tidak dibaca, padahal
`GET /human-resource/master-data/legal-entities/options` sudah mengirim `isDefault` dan
mengurutkannya paling atas.

**Bukti.** Putaran pertama bukti layar memotret 15 layar buku PT MMC walaupun badan hukum utama
sudah PT MDC (`layar/putaran1-bawaan-mmc/`, `putaran1/21-bukti-layar.json`). Sesudah PT MDC dipilih
di Beranda Akuntansi, keempat belas layar benar (L00).

**Dampak di produksi.** Bila GUID PT MMC di DB produksi berbeda dari DB dev, setiap sesi baru
berlabel "PT Metropolitan Medical Centre" tetapi memanggil API dengan badan hukum yang tidak
dikenal, sampai petugas memilih ulang di Beranda Akuntansi. Tidak ada data yang dapat salah tulis,
karena backend menolak badan hukum yang tidak dikenal atau bukan utama.

**Arah perbaikan.** Bila `sessionStorage` kosong, pakai opsi berpenanda `isDefault` dari daftar
badan hukum, bukan konstanta. Perubahan satu hook bersama, tanpa backend.

**Perbaikan, 15 Desember 2026, atas izin Rizki.** Kode frontend di branch `RizkiV2`, di-commit
Rizki di `72237579b` bersama perubahan tampilan miliknya dan sudah di-push:

| Berkas | Perubahan |
|---|---|
| `src/lib/hooks/corporate/accounting/use-accounting-legal-entity.jsx` | Bila `sessionStorage` kosong, badan hukum bawaan diambil dari opsi berpenanda `isDefault`, lalu disimpan ke `sessionStorage`. Pilihan manual petugas tidak ditimpa. Tanpa pilihan dan tanpa bawaan, nilainya kosong, bukan GUID tertulis |
| `accounting-hero-legal-entity.jsx`, `accounting-legal-entity-select.jsx` | Label cadangan "PT Metropolitan Medical Centre" diganti "Memuat badan hukum...", "Badan hukum terpilih", atau "Belum dipilih" |
| `accounting-constants.jsx` | `DEFAULT_ACCOUNTING_LEGAL_ENTITY_ID` dan `DEFAULT_ACCOUNTING_LEGAL_ENTITY_LABEL` dihapus karena tidak lagi dipakai |
| `use-journal.jsx`, `use-posting-rule.jsx`, `use-accounting-period.jsx` | Satu baris penjaga: daftar tidak diminta selama badan hukum masih kosong |

Penjaga di tiga hook daftar ditambahkan karena uji ulang putaran pertama menemukan sesi baru
mengirim `GET /journals` tanpa `legalEntityId` sebelum bawaan backend tiba. Untuk permintaan seperti
itu backend mengembalikan jurnal lintas badan hukum (`JB/2031/02/00001` milik PT MMC). Permintaan
itu dibatalkan begitu bawaan tiba, tetapi bila jawabannya datang lebih dulu, daftar sempat
menampilkan jurnal badan hukum lain.

Validasi: ESLint pada ketujuh berkas `PASS`. Uji ulang layar `22-bukti-perbaikan-t1.json`
8/8 `PASS` pada server dev Rizki. Putaran pertamanya 3 `FAIL` diarsipkan di `putaran1/`: dua karena
asersi membaca logo RS di sidebar, satu temuan permintaan tanpa badan hukum di atas. Build
frontend oleh Rizki berhasil pada 15 Desember 2026.

### T-2 — Akun kontrol harus sama dengan peta saldo Finance · **Tinggi · data · sudah diperbaiki di draf**

Draf pertama bagan akun menandai tujuh akun kontrol yang tidak sama dengan
`FinSubledgerControlAccountMap`. Akibatnya tiga akun tidak akan pernah menerima saldo dan menahan
tutup buku selamanya. Draf sudah diperbaiki: akun kontrol kini 1-1002, 1-1003, 1-2001, 2-1001,
2-1002, satu untuk setiap kelompok saldo Finance. Penjelasan lengkap ada di
[`02-draf-bagan-akun-rs.md`](02-draf-bagan-akun-rs.md) bagian 5a. U06a menerapkannya pada buku uji.

### T-3 — Urutan menyalakan tanda kontrol · **Tinggi · urutan kerja**

Akun bertanda kontrol menolak jurnal manual, termasuk Jurnal Saldo Awal (U03-07, U03-08). Karena
itu:

1. Saldo awal akun kas kasir, kas kecil, piutang, dan utang dicatat **sebelum** tanda kontrol
   dinyalakan.
2. Selama Finance belum mengirim kejadian (K-3), tanda kontrol dibiarkan mati supaya transaksi
   kasir, piutang, dan utang dapat dibukukan manual.
3. Tanda dinyalakan pada hari cutover Finance, bersamaan dengan kejadian pertama dan saldo
   subledger akhir bulan pertama.

### T-4 — Jenis kejadian dan aturan posting belum terdaftar di luar buku uji · **Sedang · data**

Sebelum UAT, kode kejadian kontrak belum terdaftar. UAT mendaftarkan 70 kode di DB dev (jenis
kejadian berlaku lintas badan hukum) dan membuat aturan posting hanya untuk PT MDC. Di produksi,
keduanya dibuat dari katalog sesudah akuntan menyetujuinya. Kejadian yang datang sebelum itu
Tertahan, tidak hilang, dan dapat dicoba ulang (U06-19..22).

### T-5 — Nama kode penerimaan kasir belum sama dengan Finance · **Sedang · lintas modul**

Katalog memakai kode pecahan `-TUNAI`/`-NONTUNAI` usulan `ACC-DEC-132`, sedangkan source Finance
saat ini mengirim kode tanpa pecahan (OQ-132-1). Salah satu harus menyesuaikan sebelum cutover.
Bila tidak, kejadian penerimaan kasir Tertahan `EVENT_TYPE_NOT_REGISTERED`.

### T-6 — Kejadian yang masih Diterima tidak tampil di daftar periksa · **Rendah · risiko**

Daftar periksa menghitung kejadian Gagal (menahan) dan Tertahan (peringatan), tetapi tidak
kejadian Diterima yang sedang menunggu coba ulang penjadwal, misalnya karena grup akunnya terkunci.
Penjadwal menandainya Gagal sesudah tiga percobaan. U10b mengukur celahnya sekitar 23 menit
(diterima 15.07, Gagal 15.30 WIB), dan hanya selama penjadwal kejadian menyala. Saran SOP:
kosongkan Kotak Masuk Kejadian sebelum mengajukan penutupan.

### T-7 — Temuan kecil

| # | Temuan | Bukti |
|---|---|---|
| a | Tombol "+ Tambah Jurnal" tampil untuk Viewer. Backend tetap menolak 403, jadi hanya tombolnya | L15, U02-VIEWER |
| b | Butir `DEPRECIATION_NOT_RUN` masih berbunyi "penjadwal jurnal berulang belum berdiri", padahal sudah ada. Peringatan, tidak menahan | `20a-cek-periode.json` |
| c | Buka kembali dengan alasan kosong dijawab pesan umum "One or more validation errors occurred." Penolakannya benar | U11-11 |
| d | Tanda terima kejadian Buat Draft berbunyi "dijurnal sebagai JU/..." walau jurnalnya masih Draf | U10-09, U11-14 |
| e | Rasio ROA dan ROE tidak tersedia pada tahun pertama karena tahun buku sebelumnya tidak ada | U07-07 |
| f | Backend tidak memaksa urutan tutup buku per bulan. UAT menutup berurutan | U11 |
| g | Butir `OPEN_CASH_SHIFTS` belum dapat diperiksa karena kejadian `CASH_SHIFT_CLOSED` belum mengalir (G6) | `20a-cek-periode.json` |
| h | Kejadian yang diabaikan pada akun kontrol membuat buku besar berbeda dari subledger, kecuali Finance juga membatalkannya. UAT menguji skenario pembatalan oleh Finance | U11-15, U11-18 |
| i | Tanda kontrol dapat dinyalakan dan dimatikan bebas oleh Administrator; hanya tercatat di log audit | U06a-02 |
| j | Kode unit biaya buatan HR selalu berawalan `CC-MMC-` walau milik PT MDC. Di luar modul Accounting | `03-unit-biaya-mdc.json` |
| k | Pesan susun jurnal penutup memakai format angka Inggris: "Rugi tahun itu Rp 635,750,000" | U12-09 |
| l | Hanya JU yang punya aturan persetujuan bertingkat. JP dan JT, termasuk jurnal penutup Rp 784 jt, cukup disetujui satu Approver. Keputusan akuntan (daftar periksa go-live A4) | U12-01, U12-12 |
| m | Layar Tutup Tahun menampilkan tombol "Buka Pengaturan Akuntansi" untuk setiap 422, termasuk saat tahun sudah ditutup, dan tidak menyebut nomor JT yang sudah disahkan | L23b |
| n | Siklus jurnal berulang yang terlewat saat penjadwal mati tidak diterbitkan susulan; penjadwal hanya menerbitkan periode berjalan. Siklus terlewat diterbitkan manual dari layar Jurnal Berulang | `23a-cek-penjadwal.json` |
| o | Penjadwal melayani semua badan hukum. Di DB dev, template uji lama PT MMC ikut menerbitkan draf Desember (`JP/2026/12/00001`, `JB/2026/12/00001`, `JP/2026/12/00002` milik PT MMC) dan akan terus terbit sesuai tanggalnya | `23a-cek-penjadwal.json` |
| p | Jurnal dari coba ulang manual tercatat dibuat oleh `sistem.penjadwal`, bukan oleh Manager yang menekan coba ulang. Ini rancangan `CobaUlangAsync` (`SystemActorUserId ?? pemanggil`); tindakan Manager tercatat di log audit `AccountingEvent.Retry` | U10b-10 |

## 7. Belum diuji dan alasannya

Tiga butir yang menunggu restart K-5 sudah diuji pada 15 Desember 2026 sore: penyusutan
Desember oleh penjadwal (U12-01, `23a-cek-penjadwal.json`), coba ulang kejadian saat grup terkunci
(U10b), serta tutup Desember dan tutup tahun 2026 beserta periode 2027 (U12). Yang tersisa:

| Butir | Alasan | Langkah |
|---|---|---|
| Pengirim Finance sungguhan dan akun layanan `AccountingEvent : Receive` | K-3 milik Finance dan Platform | Surat lintas modul ([`06-daftar-periksa-go-live.md`](06-daftar-periksa-go-live.md) bagian F) |
| Rekonsiliasi pajak dengan sumber sungguhan | K-6, sumber Finance belum di integration | Uji ulang bersama Yasmin |
| Performa pada volume produksi | R-2 | Sesudah data produksi |

## 8. Data uji yang tertinggal di DB dev

| Data | Keadaan |
|---|---|
| Badan hukum utama | **PT MMC**, dipulihkan 15 Des 2026 (`99-pulihkan-utama-mmc.json`: satu badan hukum utama, ketiganya aktif) |
| Buku PT MDC 2026 | Bagan akun 144 akun, saldo awal, jurnal Jan–Mar dan Des, penyusutan Jan–Des, alokasi Feb, anggaran 2026 v1 Disetujui, jurnal penutup `JT/2026/12/00001`; Januari–Desember Tutup Permanen |
| Periode PT MDC 2027 | Dua belas periode Terbuka, dibangkitkan Administrator uji |
| Kejadian | `UAT-FIN-2602-*`, `UAT-FIN-2603-*`, `UAT-FIN-2612-A1`, `UAT-FIN-2612-B1`, saldo subledger Februari–Desember |
| Draf PT MMC dari penjadwal | `JP/2026/12/00001`, `JB/2026/12/00001`, `JP/2026/12/00002` milik PT MMC, terbit dari template uji lama PT MMC sejak penjadwal hidup. Template PT MMC bertanggal 20–28 akan menerbitkan draf berikutnya. Tidak disentuh agen |
| Jenis kejadian | 70 kode, berlaku untuk semua badan hukum |
| Aturan | Aturan posting PT MDC, aturan persetujuan JU PT MDC (≥ Rp 25 jt 2 tingkat, ≥ Rp 100 jt 3 tingkat), tingkat proses Anggaran PT MDC = 3 |
| Organisasi | Departemen HR "Akuntansi", 7 jabatan, 7 akun pengguna beserta policy hak |
| Unit biaya | Enam unit "UAT MDC ...", sudah dipakai jurnal |
