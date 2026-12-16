# Daftar Periksa Go-Live Accounting

| Field | Nilai |
|---|---|
| Status | Disusun sesudah UAT agen 15 Desember 2026 ([`04-laporan-uat-agen-20261215.md`](04-laporan-uat-agen-20261215.md)) |
| Tujuan | Urutan kerja supaya Accounting dapat dipakai untuk pembukuan sungguhan |
| Pembaca | Rizki, akuntan rumah sakit, admin sistem, Yasmin (Finance), Platform |
| Aturan | Kerjakan berurutan per bagian. Urutan di bagian D wajib, karena tanda kontrol menolak jurnal manual |

## A. Keputusan akuntan

Lembar isian untuk akuntan: [`07-lembar-keputusan-akuntan.md`](07-lembar-keputusan-akuntan.md).

| # | Butir | Bahan | Pemilik | Selesai bila |
|---|---|---|---|---|
| A1 | Setujui bagan akun | [`02-draf-bagan-akun-rs.csv`](02-draf-bagan-akun-rs.csv) dan penjelasannya, termasuk pertanyaan bagian 6 | Akuntan | Persetujuan tertulis dicatat Rizki |
| A2 | Setujui katalog kejadian dan aturan posting | [`03-draf-katalog-kejadian-aturan-posting.csv`](03-draf-katalog-kejadian-aturan-posting.csv) | Akuntan | Sama |
| A3 | Tetapkan akun laba ditahan | Draf memakai `3-2001` Saldo Laba Ditahan | Akuntan | Dicatat di A1 |
| A4 | Tetapkan ambang persetujuan jurnal per jenis | UAT memakai JU: ≥ Rp 25 jt 2 tingkat, ≥ Rp 100 jt 3 tingkat. JP, JT, JB, dan JA belum punya aturan sehingga cukup satu Approver; di UAT jurnal penutup tahun Rp 784 jt disahkan dengan satu persetujuan (laporan UAT T-7l) | Akuntan | Angka diputuskan untuk setiap jenis, termasuk JT |
| A5 | Tetapkan tingkat persetujuan anggaran dan penutupan periode | UAT: anggaran 3 tingkat, penutupan 1 tingkat | Akuntan | Angka diputuskan |
| A6 | Tetapkan tanggal mulai buku dan saldo awal per akun | Saldo awal tidak ada di draf | Akuntan | Neraca saldo awal seimbang |
| A7 | Pilih **satu** sumber jurnal penyusutan | Template jurnal berulang (diuji U05) **atau** kejadian `AST-PENYUSUTAN` dari modul Aset. Bila keduanya jalan, penyusutan tercatat ganda. Kejadian Aset saat ini hanya tertahan di outbox Aset dan belum ada di katalog | Akuntan dan Rizki | Satu sumber dicatat |
| A8 | Tetapkan unit biaya pusat laba dan unit penunjang serta dasar alokasinya | UAT: enam unit, dua aturan alokasi | Akuntan | Klasifikasi dan aturan diputuskan |

## B. Konfigurasi dan source

| # | Butir | Pemilik | Keadaan 15 Des 2026 |
|---|---|---|---|
| B1 | Bagian `Accounting` di appsettings: kedua `SystemActorUserId` = `sistem.penjadwal` (`5ce0a771-0000-4000-8000-000000000001`), `RecurringJournalScheduler:Enabled = true` | Rizki | Sudah diisi di appsettings dev, belum di-commit |
| B2 | Nyalakan ulang backend, lalu pastikan log memuat "Penjadwal coba ulang kejadian akuntansi aktif" dan bukan "Penjadwal jurnal berulang dinonaktifkan" | Rizki | **Selesai di dev** 15 Des 2026: Rizki menyalakan ulang backend 15.01 WIB; log 15.02 WIB memuat "Penjadwal jurnal berulang aktif" (poll 3600 detik, jam 02.00) dan "Penjadwal coba ulang kejadian akuntansi aktif" (poll 30 detik, tenggang 120 detik, batas 3). Siklus pertama menerbitkan 4 draf atas nama `sistem.penjadwal`. Produksi menyusul bersama B1 |
| B3 | Badan hukum utama (`IsDefault`) = badan hukum rumah sakit yang dibukukan | Admin sistem | Dev: dikembalikan ke PT MMC 15 Des 2026 sesudah tutup tahun diuji. Sejak B4, layar Accounting mengikuti badan hukum utama ini |
| B4 | Perbaiki badan hukum bawaan layar Accounting supaya membaca `isDefault`, bukan GUID tertulis (temuan T-1) | Rizki (FE) | **Selesai** 15 Des 2026: ESLint `PASS`; uji layar `22-bukti-perbaikan-t1.json` 8/8 `PASS` di server dev; build Rizki berhasil; commit `72237579b` di `RizkiV2`, ter-push (laporan UAT, T-1) |
| B5 | Build dan migration sesudah merge terakhir (K-8) | Rizki | Ikuti laporan kesiapan 14 Desember 2026 bagian K-8 |

## C. Hak akses

| # | Butir | Bahan | Pemilik |
|---|---|---|---|
| C1 | Buat departemen dan tujuh jabatan Accounting, tautkan pengguna | [`05-matriks-peran-hak.md`](05-matriks-peran-hak.md) bagian 1 dan 6 | Admin sistem |
| C2 | Centang 56 pasangan hak menurut matriks | Bagian 4 matriks | Admin sistem |
| C3 | Uji cepat per peran | Bagian 6 langkah 4 matriks | Admin sistem |
| C4 | Akun layanan Finance hanya dengan `AccountingEvent : Receive` | Bagian 5 matriks | Platform (bagian F) |

## D. Mengisi buku — urutan wajib

| # | Langkah | Layar | Catatan |
|---|---|---|---|
| D1 | Isi bagan akun yang disetujui. **Semua tanda kontrol mati** | Master Data → COA | UAT: 144 akun |
| D2 | Bangkitkan periode tahun buku, isi pengaturan akuntansi (laba ditahan) dan akun alokasi | Periode Akuntansi, Pengaturan Akuntansi | — |
| D3 | Isi aturan persetujuan dan tingkat proses (A4, A5) | Aturan Persetujuan | Hanya Administrator |
| D4 | Catat Jurnal Saldo Awal, ajukan, setujui, sahkan | Jurnal | Neraca saldo dan neraca harus seimbang (U03) |
| D5 | Daftarkan jenis kejadian dan aturan posting dari katalog yang disetujui | Jenis Kejadian, Aturan Posting | Kejadian yang datang sebelum ini Tertahan, tidak hilang |
| D6 | Aktifkan template jurnal berulang bila A7 memilih template | Jurnal Berulang | Penjadwal menerbitkannya tiap tanggal siklus (B2) |
| D7 | Selama Finance belum cutover, bukukan transaksi kas, piutang, dan utang manual | Jurnal | Tanda kontrol tetap mati |
| D8 | Pada hari cutover Finance: nyalakan tanda kontrol tepat pada lima akun yang sama dengan pemetaan saldo Finance | Master Data → COA | `1-1002`, `1-1003`, `1-2001`, `2-1001`, `2-1002`. Lihat [`02-draf-bagan-akun-rs.md`](02-draf-bagan-akun-rs.md) bagian 5a |
| D9 | Sejak bulan cutover, Finance mengirim saldo subledger lima akun itu pada tanggal akhir bulan | — | Tanpa saldo, tutup bulan tertahan (U11-17) |

## E. Rutinitas tutup bulan

| # | Langkah | Pemegang |
|---|---|---|
| E1 | Kotak Masuk Kejadian bersih: tidak ada Gagal, Tertahan, atau Diterima yang menunggu (temuan T-6). Kejadian Gagal dicoba ulang, atau diabaikan dengan alasan bila Finance juga membatalkannya | Manager |
| E2 | Semua draf dan jurnal menunggu persetujuan disahkan, ditolak, atau dihapus | Staff, Approver, Manager |
| E3 | Jalankan alokasi biaya bulan itu | Staff, lalu Approver dan Manager untuk jurnal JA |
| E4 | Opsional: kunci grup akun yang sudah selesai direviu | Manager |
| E5 | Baca daftar periksa tutup buku; semua penghalang nol | Manager |
| E6 | Ajukan penutupan | Manager |
| E7 | Setujui penutupan (periode menjadi Tutup Sementara) | Director |
| E8 | Tutup permanen sesudah jurnal penyesuaian selesai | Manager |
| E9 | Akhir tahun: tutup Desember sampai Tutup Sementara, susun jurnal penutup tahun, sahkan, lalu tutup permanen. Periode tahun berikutnya dibangkitkan Administrator. Di layar Tutup Tahun, pilih tahun buku secara eksplisit karena bawaannya tahun sebelum tahun berjalan atau tahun terbaru (diuji U12) | Manager, Approver, Administrator |
| E10 | Bila penjadwal jurnal berulang sempat mati, terbitkan manual siklus yang terlewat dari layar Jurnal Berulang. Penjadwal hanya menerbitkan periode berjalan (laporan UAT T-7n) | Staff atau Manager |

## F. Permintaan lintas modul

| # | Untuk | Permintaan | Syarat |
|---|---|---|---|
| F1 | Yasmin (Finance) | Isi `FinSubledgerControlAccountMap`: `KAS-KASIR` → `1-1002`, `KAS-KECIL` → `1-1003`, `PIUTANG` tanpa segmen → `1-2001`, `UTANG-SUPPLIER` → `2-1001`, `UTANG-JASA-MEDIS` tanpa segmen → `2-1002` | K-3, `ACC-DEC-107` |
| F2 | Yasmin (Finance) | Samakan kode penerimaan kasir: Finance memakai kode pecahan `-TUNAI`/`-NONTUNAI` (`ACC-DEC-132`), atau katalog Accounting kembali ke kode tanpa pecahan (OQ-132-1) | K-3, temuan T-5 |
| F3 | Yasmin dan Platform | Nyalakan pengirim Finance (`Finance:AccountingDispatch`), penjadwal snapshot saldo (`Finance:SubledgerSnapshotScheduler`), dan penanda shift kasir (`Finance:CashierShiftMarkerScheduler`) dengan alamat kotak masuk Accounting dan bearer akun layanan C4 | K-3 G3, G4, G6 |
| F4 | Yasmin | Kirim pembalikan atau pembatalan dari Finance bila transaksi asal batal, supaya Accounting tidak perlu mengabaikan kejadian akun kontrol (temuan T-7h) | Kebiasaan kerja |
| F5 | Yasmin | Merge sumber transaksi pajak Finance ke integration, lalu uji ulang rekonsiliasi pajak `F144`..`F152` bersama Rizki | K-6 |
| F6 | Platform | Penyaringan badan hukum per pengguna. Sampai ada, Accounting hanya untuk satu badan hukum aktif | K-7 |

## G. Membereskan DB dev sesudah UAT

| # | Langkah | Pemilik |
|---|---|---|
| G1 | Sesudah penyusutan Desember oleh penjadwal, tutup Desember, dan tutup tahun 2026 diuji: kembalikan badan hukum utama ke PT MMC (`99-pulihkan-utama-mmc.mjs`). **Selesai** 15 Des 2026 | Agen atas perintah Rizki |
| G3 | Penjadwal yang kini hidup ikut menerbitkan draf dari template uji lama PT MMC (`JP/2026/12/00001`, `JB/2026/12/00001`, `JP/2026/12/00002` milik PT MMC sudah terbit). Nonaktifkan template itu bila drafnya tidak diinginkan di DB dev | Rizki |
| G2 | Data buku PT MDC, departemen "Akuntansi", tujuh akun peran, dan enam unit biaya UAT dibiarkan sebagai data uji permanen kecuali Rizki meminta lain | Rizki |
