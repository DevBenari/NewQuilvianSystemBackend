# PAY-FE-FIX-047 — Penutupan sisa PAY-FE-FIX-041 sampai 046 (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14.

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend tidak dijalankan). Status UI paling tinggi 🟡.

## Asal task ini

Nomor PAY-FE-FIX-047 **tidak ada di rencana**: rencana hanya mendefinisikan task frontend 041 sampai 046. Pemilik diberi tiga tafsiran dan memilih **"Tutup sisa FE-041..046"**. Task ini lalu didefinisikan sebagai: (1) mengaudit semua butir "Risiko dan hal yang belum" pada laporan 041 sampai 046; (2) mengerjakan hanya butir yang murni frontend, aman, dan bisa dibuktikan tanpa melihat layar; (3) mencatat sisanya beserta penyebab sebenarnya, bukan menyamarkannya sebagai pekerjaan frontend.

## Hasil audit

| # | Asal | Butir yang tersisa | Penyebab | Hasil |
| --- | --- | --- | --- | --- |
| 1 | FE-046 | Bar "Menampilkan 0 sampai 0 dari 0 data" tampil di keempat tabel ruang kerja Jasa Medis (dua tabel utama bahkan punya `Pagination` sendiri di bawahnya, jadi dobel) | Frontend saja | **Dikerjakan** (di bawah) |
| 2 | FE-046 | `BaseButton variant="outline-*"` dan `icon` pada tombol header ruang kerja (11 temuan `check-css-usage`, sudah ada di HEAD) | Frontend, tetapi mengubah rupa tombol lama dan butuh memilih varian pengganti | Tidak dikerjakan: butuh keputusan varian pengganti dan `VISUAL CHECK` |
| 3 | FE-041 | Daftar kebijakan tidak menandai versi tenaga ahli yang formulanya kosong | Backend: `PayrollStatutoryPolicyListItemResponse` tidak punya field itu | Butuh perubahan Backend |
| 4 | FE-042 | Daftar tarif BPJS tidak menandai versi "sudah dipakai payroll run" | Backend: `PayrollBpjsRateService.ToResponse` dipakai daftar tanpa `IsUsed` dan `Actions`; keduanya hanya diisi `ToDetailAsync` | Butuh perubahan Backend |
| 5 | FE-043 | Kepesertaan BPJS ada di Payroll › Detail Profil Penggajian, bukan di halaman HR | Keputusan pemilik (halaman HR baca-saja dan dikunci tesnya) | Menunggu pemilik |
| 6 | FE-044 | Tanda dasar PPh belum lengkap per baris daftar run dan daftar pegawai | Backend tidak mengirimnya | Butuh perubahan Backend |
| 7 | FE-044 | "Daftar pegawai terdampak kosong" pada modal Sahkan Bersyarat kasus hanya-iuran | Sudah aman: `payroll-run-tax-modals.jsx` menyembunyikan bagiannya bila `rows.length` nol, dan jumlahnya tampil di ringkasan | Bukan cacat; tidak ada tindakan |
| 8 | FE-045 | Status setoran ke BPJS tidak dilacak (K-17) | Keputusan dan fitur baru, bukan sisa | Di luar task |
| 9 | FE-046 | Isian bruto pajak satu baris per simpan; tidak ada isian massal | Butuh keputusan bentuk layar dan aturan alasan bersama | Diputuskan pemilik dan dikerjakan di [PAY-FE-FIX-048](PAY-FE-FIX-048.md) |
| 10 | FE-046 | Tombol Ubah bruto pajak tetap tampil walau utang sudah dibayar sebagian | Backend tidak mengirim status pembayaran per baris | Butuh perubahan Backend |
| 11 | FE-046 | Porsi dokter hanya bisa dicatat dari Menu Pembayaran | Backend tidak punya daftar diskon item yang sudah disetujui per dokter | Butuh endpoint Backend baru |
| 12 | FE-046 | Layar persetujuan pembayaran jasa medis Finance tidak ditemukan | Tidak ada layarnya di frontend | Tidak ada yang bisa diperbaiki |
| 13 | FE-041 | Form Ubah kebijakan PPh tidak membaca `detail.actions.canUpdate` (hanya hak role dari izin dan `mode`) | Belum terbukti menimbulkan masalah: Backend menolak penyimpanan yang tidak sah dan pesannya tampil | Dicatat sebagai pemeriksaan lanjutan, tidak diubah |
| 14 | Semua | Tampilan belum dilihat di peramban pada 1440/1024/768/390 px; UAT belum jalan | Build dan dev server dilarang pada pekerjaan ini | Tetap terbuka |

Dari 14 butir, **satu** murni frontend dan aman dikerjakan; empat butuh perubahan Backend, dua menunggu keputusan pemilik (satu di antaranya, isian massal, kemudian diputuskan dan dikerjakan di PAY-FE-FIX-048), dan sisanya bukan cacat atau di luar lingkup. Karena itu task ini sengaja kecil.

## Yang dikerjakan

### Bar paginasi palsu pada tabel ruang kerja Jasa Medis

Penyebab: `DataTable` base menyalakan bar paginasinya secara bawaan (`pagination = true`) dan menulis `Menampilkan {startRow} sampai {endRow} dari {safeTotalData} data` memakai `totalData` yang bawaannya 0. View ruang kerja tidak pernah meneruskan `totalData` ke `DataTable`. Akibatnya setiap tabel menampilkan "0 sampai 0 dari 0 data", termasuk saat tabel berisi baris. Dua tabel utama (Hasil Jasa Medis, Layanan Belum Terhitung) punya komponen `Pagination` sendiri di `card-footer` yang memakai total sebenarnya, jadi bar palsu itu dobel; dua tabel drawer (Rincian Tindakan, Riwayat & Koreksi) tidak berpaginasi sama sekali.

Perbaikan: `AdaptedDataTable` (berkas lokal dari PAY-FE-FIX-046) kini memberi `pagination = false` sebagai bawaan dan meneruskannya ke `DataTable`; pemanggil tetap boleh menyalakannya. Empat pemanggil di view tidak diubah. Tidak ada CSS atau base component yang diubah.

Dengan begitu, paginasi sebenarnya (komponen `Pagination` pada dua tabel utama) tidak tersentuh.

## Berkas

| Berkas | Perubahan |
| --- | --- |
| `src/components/view/health-services/medical-fee/fee-period/workspace/medical-fee-period-table-adapter.jsx` | `pagination = false` bawaan, diteruskan ke `DataTable`; komentar penjelas |
| `tests/unit/medical-fee-tax-gross.test.mjs` | Satu tes baru (nomor 27): dasar masalah di `data-table.jsx`, bawaan adapter, view tidak menyalakan ulang atau meneruskan `totalData`, dua `Pagination` utama tetap ada |

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Bar paginasi pada tabel ruang kerja | REUSE `DataTable` lewat prop `pagination` yang sudah ada (dipakai 232 berkas lain dengan `pagination={false}`) | prop sah pada base component; tidak ada EXTEND atau NEW |
| Gaya | tidak ada CSS baru, tidak ada Tailwind, tidak ada nilai visual literal | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` `tests/unit/medical-fee-tax-gross.test.mjs` | 27 dari 27 lulus (26 lama + 1 baru) |
| Set luas 57 berkas (56 berkas payroll/BPJS terkait + `medical-fee-tax-gross`; `node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 846 tes: 767 lulus, 79 gagal. Dibanding setelah PAY-FE-FIX-046 (845 tes, 766 lulus, 79 gagal): +1 tes baru, **tidak ada kegagalan baru**, daftar nama 79 kegagalan sama persis (dibandingkan dengan `diff`) |
| ESLint, adapter dan berkas tes | 0 galat, 0 peringatan |
| `check-css-usage.mjs` pada adapter | 0 temuan |
| Akhiran baris | LF pada kedua berkas (CR = 0) |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes memeriksa teks source (`.jsx` ber-JSX tidak dapat diimpor di Node); itu **bukan** bukti tampilan.

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px: pastikan tidak ada lagi tulisan "Menampilkan 0 sampai 0 dari 0 data" di bawah keempat tabel, dan `Pagination` pada dua tabel utama tetap berfungsi (ganti halaman dan jumlah baris).
- Perubahan ini tidak mengubah aturan bisnis, izin, atau alamat API apa pun.
- Butir 2 pada audit (varian tombol lama) sengaja dibiarkan; memperbaikinya mengubah rupa tombol yang tidak bisa dilihat dari sesi ini.
- 79 kegagalan di set luas sudah ada sebelum rangkaian PAY-FE-FIX-041 sampai 047 dan bukan dari pekerjaan ini.

## UAT manual (belum dijalankan)

1. Jasa Medis › Periode › buka ruang kerja: tab Hasil Jasa dan tab Layanan Belum Terhitung hanya menampilkan satu bar paginasi (komponen di card-footer), tanpa "0 sampai 0 dari 0 data".
2. Ganti halaman pada kedua tab: baris berganti dan angka pada `Pagination` benar.
3. Buka Rincian Tindakan dan Riwayat & Koreksi (drawer): tidak ada bar paginasi di bawah tabel.
