# PAY-FE-FIX-044 — Run: jalan pintas Sahkan Bersyarat, salinan untuk data iuran BPJS, dan slip gaji (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14. Backend yang dipakai: [PAY-BE-FIX-042](../backend/PAY-BE-FIX-042.md), [PAY-BE-FIX-045](../backend/PAY-BE-FIX-045.md), [PAY-BE-FIX-046](../backend/PAY-BE-FIX-046.md), dan [PAY-BE-FIX-047](../backend/PAY-BE-FIX-047.md) (deploy backend lebih dulu).

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend yang sudah memuat DDL tidak dijalankan). Status UI paling tinggi 🟡.

## Yang sudah ada sebelum pekerjaan ini

Sebagian besar sisi run sudah dikerjakan pemilik pada commit `c36391bcb` (11 Desember 2026): layar detail run, bagian detail pegawai, panel PPh sementara, kolom tabel run, modal pajak, dan konstanta run sudah menampilkan tanda dasar PPh belum lengkap, daftar kekurangan, status iuran, dan rincian pengembalian PPh. Commit itu tidak membawa tes dan tidak punya laporan task. Pekerjaan ini tidak menulis ulang bagian itu; yang dikerjakan adalah celah yang masih terbuka, ditambah tes yang mengunci kontraknya.

## Yang dikerjakan

1. **Jalan pintas "Sahkan Bersyarat" dari modal Sahkan yang tertahan.** Backend menolak pengesahan normal (422) untuk run yang dasar PPh-nya belum lengkap, dan satu-satunya jalan adalah pengesahan bersyarat. Daftar run tidak membawa jumlah penerima terdampak (`PayrollRunListItemResponse` tidak memuat `incompleteTaxBasisCount`), sehingga tombol Sahkan Bersyarat tidak bisa ditentukan dari baris tabel. Maka modal Sahkan yang tertahan menawarkannya: `evaluateRunDecision` menambahkan `canApproveConditionally` pada hasil `blocked` hanya bila aksinya `approve`, Backend menyatakan `ApproveConditionally` tersedia (`canApproveConditionally` dari `availableActions`), dan run belum disahkan bersyarat. Tombol "Sahkan Bersyarat" beserta petunjuknya tampil di modal itu; menekannya hanya berpindah ke modal Sahkan Bersyarat (`switchToConditionalApproval` di `use-payroll-run-row-action.js`), tanpa permintaan ke Backend. Kelayakan tetap hanya dari `availableActions`; tidak ada cadangan dari kata status.
2. **Salinan untuk run yang hanya kurang data iuran BPJS.** `isContributionOnlyBasis(detail)` benar bila `incompleteTaxBasisCount > 0` dan run tidak bertanda PPh sementara. Untuk kasus itu:
   - Modal Sahkan Bersyarat memakai subjudul, contoh alasan, dan kalimat pengakuan khusus iuran (bukan salinan histori PPh).
   - Modal Lanjutkan Pengesahan menawarkan "Lengkapi Data Iuran BPJS" (ke Data Penggajian HR) dan "Tarif BPJS" (ke `/payroll/policies/bpjs`) sebagai ganti "Profil Pajak Pegawai"; teks tindak lanjutnya juga diganti.
   - Daftar ringkasan run pada modal Lanjutkan Pengesahan memuat baris jumlah penerima yang dasar PPh-nya belum lengkap.
   - Bila run juga bertanda PPh sementara, salinan histori PPh yang dipakai (tidak berubah).
3. **Slip gaji: bagian "Ditanggung Pemberi Kerja" dan "Catatan PPh 21".**
   - Normalizer slip membaca `employerContributions` (daftar baris, hanya informasi, tidak masuk total) dan `taxBasisNote`. Slip lama menghasilkan daftar kosong dan `null`.
   - Tampilan: tabel "Ditanggung Pemberi Kerja" setelah "Potongan" bila ada baris (kolom sama dengan dua tabel lain agar nominal sejajar), dengan keterangan "Informasi saja. Iuran ini ditanggung pemberi kerja, tidak dihitung sebagai potongan, dan tidak mengurangi gaji bersih." Peringatan "Catatan PPh 21" (`InformationAlert` kuning) setelah ringkasan bila `taxBasisNote` terisi.
   - Untuk administrator tanpa `ViewAmount`, Backend mengirim slip bernilai nol dan menghapus `taxBasisNote`. Tampilan memakai `netPay == null` sebagai tanda "nominal disembunyikan" dan menyembunyikan kedua bagian itu, supaya iuran nol tidak terbaca sebagai "Rp 0".
4. **Rute.** `PAYROLL_ROUTES.bpjsRates = "/payroll/policies/bpjs"` (halaman milik pemilik sudah ada; menu memakai alamat yang sama).
5. **Tes baru** `tests/unit/payroll-bpjs-run-slip.test.mjs` (18 tes): kesamaan nama properti DTO Backend dengan normalizer FE (detail run, detail pegawai, dasar PPh, kekurangan, iuran, hasil PPh, snapshot slip, baris slip); perilaku pengosongan slip di Backend; normalizer (termasuk slip lama); baris tampilan (daftar kekurangan, status iuran, pemisahan pengembalian Rp 0 dan "-Rp 344.430", hasil PPh); logika keputusan (tertahan dengan tawaran, dan kasus tanpa tawaran); tabel kebenaran `isContributionOnlyBasis`; pemeriksaan teks sumber modal, hook, modal pajak, menu, halaman, dan tampilan slip.
6. **Satu asersi usang diperbarui:** `payroll-my-payslips.test.mjs` menghitung tepat dua tabel yang memakai `columns={lineColumns}`; sekarang tiga (tabel baru sengaja memakai kolom yang sama).

## Berkas

Baru: `tests/unit/payroll-bpjs-run-slip.test.mjs`.

Diubah: `src/utils/payroll/payroll-run-utils.js` (`evaluateRunDecision`, `isContributionOnlyBasis`, ringkasan Lanjutkan Pengesahan), `src/lib/hooks/payroll/use-payroll-run-row-action.js` (`switchToConditionalApproval`), `src/components/view/payroll/run/payroll-run-row-action-modal.jsx` (tawaran pada modal tertahan), `src/components/view/payroll/run/payroll-run-tax-modals.jsx` (salinan iuran), `src/lib/constants/payroll/payroll-run-constants.js` (teks), `src/lib/constants/payroll/payroll-constants.js` (rute Tarif BPJS), `src/utils/payroll/payroll-payslip-utils.js` (normalizer slip), `src/components/view/payroll/payslip/payroll-payslip-detail-view.jsx` (dua bagian baru), `tests/unit/payroll-my-payslips.test.mjs` (satu angka).

Tidak ada perubahan backend, CSS baru, atau migration.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Tombol "Sahkan Bersyarat" pada modal tertahan | REUSE `BaseButton` (varian peringatan) dan `PayrollNoticeList` | pola modal run yang sama |
| Tabel "Ditanggung Pemberi Kerja" | REUSE `PayrollSection` + `DataTable` (`pagination={false}`) dengan `lineColumns` yang sama | sejajar dengan tabel Penghasilan dan Potongan |
| Catatan PPh 21 | REUSE `InformationAlert` (`variant="warning"`) | pola peringatan halaman payroll lain |
| Gaya | tidak ada CSS baru, tidak ada Tailwind; `check-css-usage` 0 temuan; grep tidak menemukan warna literal, class Tailwind, atau `style={{}}` pada tiga berkas JSX | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` set luas 55 berkas (`node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 810 tes: 730 lulus, 80 gagal. Himpunan 80 kegagalan identik (nama per nama) dengan keadaan setelah PAY-FE-FIX-045, dan tidak ada nama yang tidak ada di baseline sebelum FE-045 (86 gagal). **Tidak ada kegagalan baru.** |
| `payroll-bpjs-run-slip.test.mjs` + `payroll-my-payslips.test.mjs` | 25 dari 25 lulus (18 + 7) |
| ESLint pada 10 berkas yang saya ubah/buat | 0 galat dan 0 peringatan (`--quiet` dan `--max-warnings=0`) |
| `check-css-usage.mjs` (3 berkas JSX) | `OK — 3 berkas diperiksa, 0 temuan` |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes kontrak mencocokkan nama properti dengan DTO source backend (dilewati otomatis bila source backend tidak ada di `../NewQuilvianSystemBackend`), bukan dengan salinan di service FE.

80 kegagalan yang tersisa sudah ada sebelum pekerjaan ini dan bukan dari perubahan ini. Satu di antaranya menyentuh area yang sama dan saya catat: `FE: hook dan kolom: approvalMode Conditional dengan alasan dan pernyataan; tombol hanya untuk run PPh sementara` (usang karena pemilik mengubah kolom tabel run di `c36391bcb`). Kegagalan lain pada modal pajak run (misalnya popup PPh dan Lanjutkan Pengesahan) juga sudah ada di baseline; penyebabnya tidak saya telusuri di sini.

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- Jalan pintas bergantung pada `availableActions` dari BE-042/045 (termasuk DDL-nya). Bila backend lama masih berjalan, `ApproveConditionally` tidak ada dan tawaran tidak muncul (gagal aman: pengguna tetap melihat alasan tertahan). Bagian slip bergantung pada BE-046: slip yang diterbitkan sebelum itu tidak punya `employerContributions` dan tidak menampilkan bagian baru.
- Daftar run dan baris daftar pegawai tidak membawa tanda dasar PPh belum lengkap per baris (Backend tidak mengirimnya), jadi tandanya baru terlihat di detail run dan detail pegawai, serta lewat modal tertahan. Bila dikehendaki tanda per baris, itu perubahan backend (field baru pada item daftar) dan tidak termasuk task ini.
- Pada modal Sahkan Bersyarat untuk kasus hanya-iuran, daftar pegawai terdampak kosong karena daftar itu berasal dari data PPh sementara; jumlahnya tetap muncul di ringkasan Lanjutkan Pengesahan.
- Bagian "Ditanggung Pemberi Kerja" memakai kolom Penghasilan/Potongan apa adanya; bila Backend kelak mengirim keterangan khusus per program, tampilannya perlu ditinjau.
- PAY-FE-FIX-041 dan PAY-FE-FIX-046 tidak disentuh. Source layar Tarif BPJS dan kepesertaan (FE 042/043) ada di commit pemilik `c36391bcb` tetapi belum punya laporan task.

## UAT manual (belum dijalankan)

1. Run dengan dasar PPh lengkap: Sahkan berjalan normal dan tidak ada tombol Sahkan Bersyarat.
2. Run Submitted dengan data iuran BPJS belum lengkap: tekan Sahkan → modal menjelaskan alasan tertahan, ada petunjuk dan tombol "Sahkan Bersyarat"; tombol itu membuka modal Sahkan Bersyarat dengan salinan iuran (tanpa permintaan baru ke Backend); isi alasan dan centang pengakuan → status tetap Submitted, run tidak terkunci dan tidak dikirim ke Finance.
3. Setelah itu: tombol "Lanjutkan Pengesahan" muncul; modalnya menawarkan "Lengkapi Data Iuran BPJS" (ke Data Penggajian HR) dan "Tarif BPJS" (ke `/payroll/policies/bpjs`), serta menampilkan jumlah penerima yang dasar PPh-nya belum lengkap.
4. Run bertanda PPh sementara (histori PPh): salinan lama tetap dipakai, tombol "Profil Pajak Pegawai" tetap ada.
5. Run yang sudah disahkan bersyarat, dan pengguna tanpa hak Sahkan: tidak ada tawaran Sahkan Bersyarat.
6. Detail pegawai Desember dengan pengembalian PPh: baris PPh 21 Rp 0 dan baris pengembalian "-Rp 344.430"; gaji bersih naik sebesar itu.
7. Slip gaji (Slip Gaji Saya dan slip dari Payroll): bagian "Ditanggung Pemberi Kerja" tampil setelah Potongan dan tidak mengubah Total Potongan maupun Gaji Bersih; peringatan "Catatan PPh 21" tampil bila ada catatan.
8. Slip lama (diterbitkan sebelum BE-046): tidak ada bagian baru dan tidak ada galat.
9. Administrator tanpa `ViewAmount`: kedua bagian baru tidak tampil, tidak ada "Rp 0" yang menyesatkan.
10. Periksa pada 1440/1024/768/390 px: tabel pemberi kerja tidak meluap, tombol modal tidak terpotong.
