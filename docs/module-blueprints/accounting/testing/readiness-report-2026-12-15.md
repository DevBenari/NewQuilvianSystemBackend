# Accounting — Penilaian Ulang Kesiapan Sesudah UAT, 15 Desember 2026

| Field | Nilai |
|---|---|
| Menyusul | [`readiness-report-2026-12-14.md`](readiness-report-2026-12-14.md) — bagian yang tidak disebut di sini tetap berlaku |
| Dasar | UAT agen 15 Desember 2026: [`finishing/04-laporan-uat-agen-20261215.md`](../finishing/04-laporan-uat-agen-20261215.md). **UAT dijalankan agen AI atas perintah Rizki, bukan tim independen** |
| Pembaca | Rizki |

## 1. Verdict

# `READY_WITH_CONDITIONS`

Verdict tidak berubah, tetapi isinya berubah. Pada 14 Desember syaratnya antara lain "UAT belum
pernah dijalankan" dan "bagan akun sah belum ada". Sekarang satu tahun buku penuh, Januari sampai
Desember 2026 termasuk tutup tahun ke laba ditahan dan periode 2027, sudah berjalan di buku bersih
PT MDC dengan 179 kasus API dan 30 kasus layar. Tidak ada cacat yang merusak angka atau
membocorkan hak.

Dua syarat teknis yang tersisa pagi tadi sudah tuntas: T-1 diperbaiki dan dikirim Rizki, dan
penjadwal K-5 terbukti berjalan sesudah backend dinyalakan ulang. Yang tersisa adalah persetujuan
akuntan dan penerapan hak di produksi, keduanya bukan pekerjaan kode.

Syarat yang tersisa sebelum pembukuan sungguhan:

1. Akuntan menyetujui draf bagan akun dan katalog aturan posting (K-2). Agen tidak berwenang
   menyetujuinya.
2. ✅ Backend dinyalakan ulang dengan konfigurasi K-5, lalu penyusutan Desember, tutup Desember, dan
   tutup tahun 2026 diuji. Selesai 15 Desember 2026: U10b 11/11 dan U12 19/19 `PASS`.
3. ✅ Badan hukum bawaan layar Accounting diperbaiki (temuan baru T-1). Selesai 15 Desember 2026:
   uji layar 8/8 `PASS`, build FE Rizki berhasil, commit `72237579b` di `RizkiV2` ter-push.
4. Admin menerapkan matriks hak di produksi (K-1).

Pembukuan manual dapat dimulai sesudah syarat 1 dan 4, tanpa menunggu Finance. Pembukuan
otomatis dari Finance tetap menunggu K-3.

## 2. Keadaan setiap syarat

| Syarat | 14 Des | 15 Des | Bukti | Sisa |
|---|---|---|---|---|
| K-1 hak akses | Belum ada peran | Tujuh peran dibuat di DB dev dan terbukti 403 tepat pada 150 endpoint. Matriks produksi tersusun | U02, [`05-matriks-peran-hak.md`](../finishing/05-matriks-peran-hak.md) | Admin menerapkan di produksi |
| K-2 bagan akun dan aturan posting | Belum disusun | Draf 144 akun dan 70 kode kejadian tersusun dan dipakai seluruh UAT; akun kontrol diselaraskan dengan peta Finance | [`02-draf-bagan-akun-rs.md`](../finishing/02-draf-bagan-akun-rs.md), [`03-draf-katalog-kejadian-aturan-posting.csv`](../finishing/03-draf-katalog-kejadian-aturan-posting.csv), U06a | Persetujuan akuntan |
| K-3 cutover Finance | Terbuka | Tidak berubah. Kotak masuk teruji penuh dengan pesan tiruan berbentuk pesan Finance | U06b, U11-14..18 | Permintaan F1–F3 di [`06-daftar-periksa-go-live.md`](../finishing/06-daftar-periksa-go-live.md) |
| K-4 UAT | Belum | **Dijalankan agen**, berlabel, dengan tujuh `FAIL` rancangan uji yang diuji ulang terbuka | Laporan UAT bagian 5 | Rizki dapat meminta UAT pengguna sebelum produksi |
| K-5 konfigurasi penjadwal | Kosong | Bagian `Accounting` di appsettings diisi; backend dinyalakan ulang 15.01 WIB; kedua penjadwal aktif menurut log; draf penyusutan Desember dan jurnal kejadian yang dicoba ulang tercatat atas nama `sistem.penjadwal` | `git diff appsettings.json`, U10b, U12-01, `23a-cek-penjadwal.json` | Isi bagian yang sama di appsettings produksi (go-live B1) |
| K-6 sumber pajak | Belum | Tidak berubah. Layar rekonsiliasi pajak menampilkan sumber "tidak tersedia" sesuai rancangan | U07-10 | Yasmin, F5 |
| K-7 badan hukum per pengguna | Belum | Tidak berubah. Kejadian untuk badan hukum bukan utama ditolak 403 | U06-14 | Platform, F6 |
| K-8 build dan migration | Rizki | Backend berjalan dan melayani seluruh UAT | — | Tetap pada Rizki |

## 3. Syarat baru dari UAT

| # | Syarat | Tingkat | Arah |
|---|---|---|---|
| T-1 | Layar Accounting memakai GUID PT MMC dev sebagai badan hukum bawaan setiap sesi baru | Tinggi bila GUID produksi berbeda | Kode diperbaiki 15 Des 2026: hook membaca `isDefault`, tiga daftar menunggu badan hukum terisi; uji layar 8/8 `PASS`; build Rizki berhasil, commit `72237579b` ter-push. Selesai |
| T-3 | Tanda kontrol menolak Jurnal Saldo Awal dan jurnal manual | Urutan kerja | Saldo awal dulu; tanda kontrol dinyalakan saat cutover Finance (go-live D1–D8) |
| A7 | Penyusutan dapat tercatat ganda bila template jurnal berulang dan kejadian `AST-PENYUSUTAN` sama-sama hidup | Keputusan | Pilih satu sumber |

Temuan kecil lain ada di laporan UAT bagian 6 (T-4 sampai T-7). Tidak satu pun menahan verdict.

## 4. Yang belum diuji

Butir yang menunggu K-5 sudah diuji 15 Desember 2026 sore dan badan hukum utama dev sudah
dikembalikan ke PT MMC (laporan UAT bagian 3, U10b, U12, L2). Yang belum diuji tinggal pengirim
Finance sungguhan (K-3), rekonsiliasi pajak dengan sumber sungguhan (K-6), dan performa pada volume
produksi (R-2), seperti di laporan UAT bagian 7.
