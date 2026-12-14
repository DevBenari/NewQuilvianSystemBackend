# PAY-FE-FIX-042 — Menu dan layar Tarif Iuran BPJS `/payroll/policies/bpjs` (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14 (gelombang 2). Backend yang dipakai: [PAY-BE-FIX-043](../backend/PAY-BE-FIX-043.md) (master tarif BPJS, tabel `PrlBpjsProgramRate`). Skema: migration `AddPayrollBpjsAndDoctorServiceTaxGross` sudah dibuat pemilik, tetapi penerapannya ke database belum diverifikasi; tanpa tabel itu layar ini hanya menampilkan galat Backend.

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan Backend yang sudah memasang BE-043 tidak dijalankan). Status UI paling tinggi 🟡.

## Yang sudah ada sebelum pekerjaan ini

Seluruh source layar sudah dikerjakan pemilik pada commit `c36391bcb` (11 Desember 2026), tanpa tes dan tanpa laporan task. Laporan ini menelusuri kode itu terhadap kontrak Backend, lalu menambah tes yang mengunci kontraknya. Tidak ada source layar yang saya ubah untuk task ini.

- Halaman `src/app/payroll/policies/bpjs/page.jsx` dan butir menu **Tarif Iuran BPJS** (kunci `corporatePayrollBpjsRate`, izin `PayrollBpjsRate : Read`) di bawah Payroll › Penghasilan Pegawai, tepat setelah Kebijakan Tarif PPh.
- Daftar versi tarif dengan filter Program, Status, dan jumlah baris, paginasi dari Backend, serta kolom Program/Versi, Porsi Perusahaan, Porsi Pekerja, Batas Upah, Masa Berlaku, Status, dan Aksi.
- Keterangan kelengkapan hari ini dari `GET bpjs-program-rates/effective`: peringatan kuning yang menyebut program tanpa tarif berlaku beserta akibatnya ("Payroll yang memerlukan program itu akan tercatat belum lengkap"), atau pernyataan hijau bila kelima program lengkap.
- Form tambah, ubah, versi baru, dan lihat (satu modal), dengan isian persen perusahaan dan pekerja, batas bawah dan atas upah, tingkat risiko JKK, dasar hukum, nomor versi, tanggal mulai dan akhir.
- Aksi Pensiunkan (alasan wajib) dan Hapus lewat `ConfirmModal`, serta pembaruan otomatis lewat topik realtime `PayrollBpjsRate`.
- Fungsi murni `payroll-bpjs-utils.js`, konstanta `payroll-bpjs-constants.js`, service `payroll-bpjs-service.js`, dan hook `use-payroll-bpjs-rates.js`.

## Yang dikerjakan

1. **Penelusuran kontrak terhadap source Backend** (bukan terhadap salinan di service FE): rute dasar `api/v1/corporate/payroll-management/bpjs-program-rates`, sub-rute `filters/metadata`, `effective`, `{id}`, `{id}/revise`, `{id}/retire`, hak `PayrollBpjsRate` (`Read`, `Create`, `Update`, `Retire`, `Delete`), dan nama setiap properti payload terhadap `SavePayrollBpjsRateRequest`. Seluruhnya cocok. Daftar tarif dibaca dari `totalCount` dan `totalPage` (`PayrollStatutoryPolicyPagedResponse`), sama dengan yang dikirim Backend.
2. **Tes baru** `tests/unit/payroll-bpjs-rates-membership.test.mjs` (21 tes: 9 menyangkut tarif, 3 kontrak dan menu yang dipakai bersama task 043, 6 kepesertaan, 3 klasifikasi tunjangan). Bagian tarif:
   - Pembaca persen: koma dan titik sama-sama diterima, 0 dan 100 sah, di atas 100, negatif, lebih dari empat desimal, dan teks ditolak.
   - Payload: nilai dikirim apa adanya, kosong tetap `null`, nol tetap nol; persen perusahaan dan pekerja wajib; JKK wajib tingkat risiko dan porsi pekerjanya 0 tanpa diisi; program lain tidak membawa tingkat risiko; program, nomor versi, dasar hukum, dan tanggal mulai wajib; tanggal akhir tidak boleh sebelum mulai; batas atas tidak boleh di bawah batas bawah.
   - Form Versi Baru menyalin isi lama tetapi mengosongkan nomor versi dan masa berlaku.
   - Daftar membawa token versi dan aksi dari Backend; program tanpa tarif berlaku dikenali dari respons `effective`.
   - Kontrak: alamat dan hak cocok dengan controller Backend, dan setiap kunci payload ada pada DTO request Backend (dilewati otomatis bila source Backend tidak ada di `../NewQuilvianSystemBackend`).
   - Tidak ada persen tarif atau batas upah sebagai nilai konstanta di kode.

## Berkas

Baru: `tests/unit/payroll-bpjs-rates-membership.test.mjs` (dipakai bersama PAY-FE-FIX-043).

Sudah ada di commit pemilik, ditelusuri tanpa diubah: `src/app/payroll/policies/bpjs/page.jsx`, `src/components/view/payroll/bpjs/payroll-bpjs-rate-list-view.jsx`, `payroll-bpjs-rate-form-modal.jsx`, `payroll-bpjs-rate-table-columns.jsx`, `src/lib/constants/payroll/payroll-bpjs-constants.js`, `src/lib/hooks/payroll/use-payroll-bpjs-rates.js`, `src/lib/services/payroll/payroll-bpjs-service.js`, `src/utils/payroll/payroll-bpjs-utils.js`, `src/lib/realtime/business-realtime-topics.js` (`PAYROLL_BPJS_RATE_TOPICS`), dan butir menu pada `src/utils/menu-sidebar/menu-items.jsx`.

Tidak ada perubahan backend, CSS baru, atau migration.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Hero, filter, tabel, paginasi, toast | REUSE `Hero`, `DataFilter`, `FilterSelect`, `DataTable`, `Pagination`, `ToastStack` | sama dengan layar kebijakan Payroll tetangga (`payroll-policy-list-view`) |
| Form tarif | REUSE `BaseTextField`, `BaseSelectField` dalam satu modal | pola form kebijakan |
| Konfirmasi pensiun dan hapus | REUSE `ConfirmModal` (`requireReason` hanya untuk pensiun; sibuk lewat `loading`, bukan `disabled`) | aturan `ConfirmModal.disabled` mengunci Batal |
| Lencana status | REUSE `StatusBadge` dengan konfigurasi `BPJS_RATE_BADGE_CONFIG` | status Terjadwal, Berlaku, Berakhir, Dipensiunkan |
| Gaya | CSS Module yang sudah ada (`payroll-policy.module.css`, `administrator-region-table.module.css`); tidak ada Tailwind; `check-css-usage` 0 temuan | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST`: `node --import ./tests/helpers/register.mjs --test tests/unit/payroll-bpjs-rates-membership.test.mjs` | 21 dari 21 lulus (termasuk bagian 043) |
| Tes terkait yang sudah ada: `payroll-policy.test.mjs`, `bpjs-feature-deactivation.test.mjs` | 13 dari 13 dan 12 dari 12 lulus |
| ESLint pada `src/components/view/payroll/bpjs`, hook, utils, constants, service, dan halaman | tanpa keluaran (0 galat, 0 peringatan) |
| `check-css-usage.mjs` pada lima berkas JSX di `src/components/view/payroll/bpjs` | `OK — 5 berkas diperiksa, 0 temuan` |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

## Penelusuran kriteria penerimaan (rencana bagian 14, "BE 043 / 044")

| Kriteria | Hasil |
| --- | --- |
| Tarif beririsan ditolak | Penolakan milik Backend. Layar menampilkan pesannya di dalam modal form dan modal tetap terbuka (`form.error`). Belum dicoba terhadap Backend yang berjalan. |
| "Nol sah" berbeda dari "belum diisi" | Terbukti oleh tes payload: `0` dikirim sebagai 0, kosong dikirim sebagai `null`; persen perusahaan dan pekerja wajib diisi (nol boleh). |
| Tidak ada angka tarif di kode | Terbukti oleh tes sumber pada konstanta dan fungsi murni; tidak ada persen atau batas upah bawaan, dan form tarif baru tampil kosong. |

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- Tombol Ubah, Versi Baru, Pensiunkan, dan Hapus di daftar tampil menurut izin pengguna dan status Dipensiunkan, bukan menurut kelayakan tiap baris: item daftar dari Backend tidak membawa tanda "sudah dipakai payroll run". Kelayakan baru pasti saat detail dibuka (form Ubah mengunci isian bila Backend menyatakan `canUpdate` false pada detail) atau saat Backend menolak; penolakan hapus dan pensiun tampil di dalam dialog konfirmasi. Tanda per baris membutuhkan field baru dari Backend dan tidak termasuk task ini.
- Resource `PayrollBpjsRate` (lima aksi) baru. Agar butir menu muncul dan tombol aktif, Administrator harus memberi izinnya lewat Pengaturan › Manajemen Role › Akses Role.
- Kelengkapan hari ini hanya menjawab "ada tarif atau tidak"; bukan pemeriksaan isi tarif terhadap peraturan. Angka tarif sepenuhnya tanggung jawab petugas Payroll beserta dasar hukum yang ia tulis.
- Pembulatan iuran ke rupiah penuh adalah keputusan Backend (rencana bagian 15); tidak tampil di layar tarif.

## UAT manual (belum dijalankan)

1. Prasyarat: migration diterapkan, Backend BE-043 terpasang, izin `PayrollBpjsRate` diberikan.
2. Payroll › Penghasilan Pegawai › Tarif Iuran BPJS: tanpa data, tampil peringatan kuning yang menyebut kelima program belum punya tarif berlaku, dan keadaan kosong "Belum ada tarif BPJS".
3. Tambah tarif Kesehatan: isi persen perusahaan dan pekerja, batas atas upah, dasar hukum, nomor versi, tanggal mulai; simpan. Baris muncul bertatus Berlaku (atau Terjadwal bila tanggal mulai di masa depan) dan program itu hilang dari peringatan.
4. Tambah tarif JKK: porsi pekerja tidak dapat diisi, tingkat risiko wajib dipilih. Ulangi untuk JKM, JHT, dan JP.
5. Tambah tarif dengan rentang tanggal yang beririsan dengan versi program yang sama: Backend menolak, pesannya tampil di modal dan modal tetap terbuka.
6. Isi persen 0 pada porsi pekerja: tersimpan sebagai 0. Kosongkan persen perusahaan: pesan "Isi persen 0 sampai 100…" muncul sebelum kirim.
7. Pada versi yang belum dipakai: Ubah menyimpan; Versi Baru membuka form dengan nomor versi dan tanggal kosong, lalu menyimpan versi baru dan versi lama berakhir sehari sebelumnya.
8. Pada versi yang sudah dipakai payroll run: form Ubah terkunci dengan pemberitahuan; Hapus ditolak Backend dan pesannya tampil di dialog.
9. Pensiunkan tarif: alasan wajib; status menjadi Dipensiunkan dan tombol ubah hilang.
10. Pengguna tanpa hak Create/Update/Retire/Delete: tombol terkait tidak tampil. Pengguna tanpa hak Read: butir menu tidak tampil, dan membuka alamat langsung menampilkan halaman akses ditolak.
11. Dua jendela: ubah dari jendela pertama, jendela kedua memuat ulang sendiri lewat realtime.
12. Periksa pada 1440/1024/768/390 px: tabel tidak meluap, tombol modal tidak terpotong.
