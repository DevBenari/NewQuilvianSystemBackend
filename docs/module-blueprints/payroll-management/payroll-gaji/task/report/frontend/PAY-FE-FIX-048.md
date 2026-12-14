# PAY-FE-FIX-048 — Isian bruto pajak massal pada rincian tindakan dokter (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14. Backend yang dipakai: [PAY-BE-FIX-049](../backend/PAY-BE-FIX-049.md) (endpoint isian bruto pajak, hak `SetTaxGross`). Melanjutkan [PAY-FE-FIX-046](PAY-FE-FIX-046.md) butir 3 dan [PAY-FE-FIX-047](PAY-FE-FIX-047.md) (butir audit nomor 9).

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend yang sudah men-deploy BE-049/050 tidak dijalankan). Status UI paling tinggi 🟡.

## Asal task ini

Nomor PAY-FE-FIX-048 **tidak ada di rencana** (task frontend hanya sampai 047, yang didaftarkan pada pekerjaan sebelumnya). Pemilik ditanya dan memilih **"Isian bruto pajak massal"**, butir frontend nyata yang tersisa dari PAY-FE-FIX-046. Task ini didaftarkan sebagai 048 di rencana.

Alasan butir ini penting: setelah deploy BE-049, semua pembayaran jasa dokter dari tagihan lama tertahan (`FIN_TAX_GROSS_MISSING`) sampai bruto pajak setiap rincian terisi. Layar PAY-FE-FIX-046 hanya mengisi **satu baris per simpan**, padahal seorang dokter bisa punya puluhan rincian tindakan dalam satu periode.

## Kontrak dengan Backend (dibaca dari source, bukan dari salinan di FE)

`PUT api/v1/health-services/medical-fee-management/service-fees/{id}/tax-gross`, hak `MedicalFeeServiceFees : SetTaxGross`, badan `{ expectedRowVersion?, lines: [{ detailId, grossAmount, discountAmount, reason }] }`. Sama dengan isian satu baris; tidak ada endpoint atau field baru. Sifat Backend yang membentuk rancangan layar (`MedicalFeeAdjustmentService.SetTaxGrossAsync`):

| Sifat | Akibat pada layar |
| --- | --- |
| Semua baris disimpan dalam satu transaksi serializable; satu baris ditolak berarti tidak ada yang tersimpan | Modal menyatakannya di teksnya; tidak ada keadaan "sebagian tersimpan" yang harus ditampilkan |
| `Reason` wajib per baris (10 sampai 450 karakter) | Layar meminta **satu alasan bersama** dan mengulangnya pada setiap baris yang diisi |
| Satu rincian tidak boleh muncul dua kali dalam satu permintaan | Satu baris tabel = satu `detailId`; tes memeriksa tidak ada duplikat |
| Komponen tidak boleh melebihi nilai tindakan baris; diskon tidak boleh melebihi komponen | Dicegah per baris di layar dengan aturan yang sama dengan formulir satu baris |
| Sesudah ada pembayaran, nilai yang sudah terisi tidak dapat diubah; baris kosong tetap boleh diisi | Isian massal hanya menawarkan baris yang **masih kosong**, jadi tidak pernah menyentuh nilai terkunci |
| `fee.RowVersion` berubah pada setiap simpan | Layar mengirim `expectedRowVersion` dari hasil jasa terkini; satu permintaan massal berarti satu pembaruan versi |

## Yang dikerjakan

**Tombol.** Di drawer Rincian Tindakan (penerima dokter, hasil jasa Approved atau HandedOff, pengguna punya `SetTaxGross`), di bawah peringatan "N rincian belum punya bruto pajak", muncul tombol **"Isi Bruto Pajak Sekaligus (N)"** bila baris kosong **dua atau lebih** (`TAX_GROSS_RULES.bulkMinRows`). Untuk satu baris tetap dipakai aksi per baris.

**Modal.** Satu modal lebar memuat tabel semua rincian yang masih kosong: tanggal, tindakan, nilai tindakan, isian **Komponen Jasa Dokter (Rp)**, isian **Diskon Ditanggung Dokter (Rp)**, dan pratinjau **Bruto Pajak** per baris. Di bawahnya: ringkasan "N dari M baris diisi. Total bruto pajak baris yang diisi: Rp …" dan satu isian **Alasan pengisian** (10 sampai 450 karakter).

Aturan isian:

- Baris yang komponen dan diskonnya sama-sama kosong **dilewati**; tidak dikirim dan tetap kosong (tetap menahan pembayaran).
- Baris dianggap diisi bila komponen **atau** diskon diketik. Diskon tanpa komponen ditolak di baris itu.
- Tombol simpan nonaktif selama tidak ada baris yang diisi.
- Validasi sebelum kirim memakai aturan yang sama dengan formulir satu baris (komponen ≥ 0 dan ≤ nilai tindakan, dua desimal, diskon ≤ komponen, alasan). Galat tampil di bawah isian barisnya; galat alasan di bawah kotak alasan.
- Satu permintaan `PUT` membawa semua baris yang diisi. Berhasil: toast "Bruto pajak N rincian tindakan berhasil disimpan…", modal tertutup, daftar dan versi hasil jasa dimuat ulang. Ditolak Backend: pesan tampil lewat jalur galat yang sudah ada dan modal tetap terbuka dengan isian utuh.

**Tidak diubah.** Aksi satu baris, isian bruto pajak koreksi, kontrak Backend, dan izin. Koreksi tidak ikut isian massal (jumlahnya sedikit dan tiap koreksi punya arah bertanda).

**Dipecah dari formulir lama.** `validateTaxGrossForm` kini tersusun dari `validateTaxGrossAmounts` (dua angka) dan `validateTaxGrossReason`, dipakai bersama oleh formulir satu baris dan isian massal. Hasilnya untuk formulir satu baris tidak berubah (urutan kunci galat sama; diperiksa tes).

## Berkas

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/medical-fee/fee-period/fee-period-constants.jsx` | `TAX_GROSS_RULES.bulkMinRows`; salinan `TAX_GROSS_COPY.bulk*` |
| `src/utils/health-services/medical-fee/fee-period/fee-period-utils.jsx` | `validateTaxGrossAmounts`, `validateTaxGrossReason`; `getMissingTaxGrossDetails`, `isBulkTaxGrossRowTouched`, `getBulkTaxGrossFilledRows`, `summarizeBulkTaxGross`, `validateBulkTaxGrossForm`, `hasBulkTaxGrossErrors`, `buildBulkTaxGrossPayload` |
| `src/lib/hooks/health-services/medical-fee/fee-period/use-medical-fee-period-workspace.jsx` | State, baris, ringkasan, dan penangan modal massal; pesan sukses mengikuti jumlah baris tersimpan lewat ref |
| `.../fee-period/workspace/medical-fee-period-service-fee-columns.jsx` | `buildBulkTaxGrossColumns` dan sel isian `BulkTaxGrossInput` |
| `.../fee-period/workspace/medical-fee-period-workspace-view.jsx` | Tombol di drawer dan modal massal |
| `tests/unit/medical-fee-tax-gross.test.mjs` | 8 tes baru (nomor 28 sampai 35); satu asersi diperbarui (jumlah `AdaptedDataTable` 4 menjadi 5) |

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Tombol "Isi Bruto Pajak Sekaligus" | REUSE `BaseButton variant="primary" size="sm"` (teks saja, tanpa prop `icon`) | pola tombol view yang sama |
| Modal | REUSE `ConfirmModal` (`variant="info"`, `size="xl"`, isi lewat `children`, `confirmProps.disabled` untuk syarat simpan) | pola modal isian satu baris pada view yang sama |
| Tabel isian | REUSE `DataTable` lewat `AdaptedDataTable` (paginasi mati) dengan `column.render` | adaptor dari PAY-FE-FIX-046 dan 047 |
| Isian di dalam sel | REUSE `BaseInputField` dengan `label=""` dan `aria-label` per baris | `base-form-control.jsx` menyatakan `label: ""` untuk "sel tabel yang kolomnya sudah berjudul" |
| Alasan, galat umum | REUSE `BaseTextAreaField`, `InformationAlert variant="danger"` | dipakai di view yang sama |
| Gaya | tidak ada CSS baru, tidak ada Tailwind, tidak ada nilai visual literal | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik. Bentuk (satu modal berisi tabel, satu alasan bersama) adalah pilihan yang disajikan kepada pemilik pada pertanyaan cakupan dan diterima.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` `tests/unit/medical-fee-tax-gross.test.mjs` | 35 dari 35 lulus (27 lama + 8 baru): kontrak Backend (transaksi serializable, tolak target ganda, `Reason` per baris), baris yang boleh diisi, baris diisi atau dilewati, validasi per baris dan alasan, validasi satu baris tidak berubah, badan permintaan (urutan, alasan sama, tanpa `adjustmentId`, tanpa duplikat), ringkasan tanpa derau desimal, bentuk source tombol/modal/hook |
| Seluruh tes medical-fee yang sudah ada (`medical-fee*.test.mjs`, `payroll-medical-fee-path`) | 109 dari 109 lulus |
| Set luas 57 berkas (`node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 854 tes: 775 lulus, 79 gagal. Dibanding setelah PAY-FE-FIX-047 (846 tes, 767 lulus, 79 gagal): +8 tes baru, **tidak ada kegagalan baru**, daftar nama 79 kegagalan sama persis (dibandingkan dengan `diff`) |
| ESLint, 5 berkas source dan berkas tes | 0 galat. Dua peringatan `react-hooks/set-state-in-effect` pada `use-medical-fee-period-workspace.jsx` sudah ada di HEAD (baris bergeser menjadi 312 dan 515); tidak ada peringatan baru. Satu galat `react/display-name` yang sempat muncul pada fungsi render sel diperbaiki dengan komponen bernama |
| `check-css-usage.mjs` | Berkas kolom 0 temuan. `medical-fee-period-workspace-view.jsx` 11 temuan, **sama persis dengan sebelumnya** (varian `BaseButton` lama dan `StatusBadge variant`); tidak ada yang dari baris baru |
| Akhiran baris | LF pada semua berkas yang diubah (CR = 0) |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes kontrak mencocokkan perilaku dengan source Backend, bukan dengan salinan di FE, dan dilewati otomatis bila source Backend tidak ada. Tes bentuk source memeriksa teks `.jsx` karena `.jsx` ber-JSX tidak dapat diimpor di Node; itu **bukan** bukti tampilan.

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px, terutama modal `xl` dengan tabel berisi dua kolom isian: lebar kolom 200 px per isian, tombol modal tidak terpotong, gulir modal bila baris banyak.
- **Semua atau tidak sama sekali.** Satu baris yang ditolak Backend membatalkan seluruh permintaan. Pesan Backend tidak menyebut baris mana yang bermasalah; layar mencegah sebagian besar penyebab (batas komponen, diskon, desimal, alasan) sebelum kirim, sedangkan penyebab lain (status hasil jasa berubah, sudah dibayar, versi data kedaluwarsa 409) berlaku untuk seluruh permintaan.
- **Satu alasan untuk semua baris.** Catatan audit setiap baris berisi alasan yang sama (`Manual: <alasan>`). Bila baris perlu alasan berbeda, isi lewat aksi satu baris.
- Layar tidak mengisi komponen otomatis dari nilai tindakan atau persentase. Ini disengaja: komponen kosong tidak boleh dianggap seluruh tarif (K-18). Petugas tetap mengetik angka per baris; yang berkurang adalah jumlah simpan dan alasan yang diulang, bukan jumlah angka yang harus diketik.
- Daftar tidak dipaginasi dan semua baris kosong dirender sekaligus; untuk ratusan baris modal bisa terasa berat. Belum ada batas jumlah baris di Backend maupun di layar.
- Rincian radiologi tidak tampil di drawer (MF-DEC-015), sehingga tidak ikut isian massal. Koreksi disetujui yang bruto pajaknya kosong tetap diisi satu per satu di drawer Riwayat & Koreksi.
- Setelah isian parsial, baris yang dilewati tetap kosong dan pembayaran ke Finance tetap tertahan sampai semuanya terisi; pesan sukses menyatakannya.
- Hak `MedicalFeeServiceFees : SetTaxGross` harus diberikan lewat Akses Role, dan kolom BE-049 harus sudah diterapkan pemilik sebelum Backend dijalankan (lihat PAY-FE-FIX-046).

## UAT manual (belum dijalankan)

Prasyarat: kolom BE-049 diterapkan, Backend BE-049/050 ter-deploy, akun uji punya hak `SetTaxGross`, ada hasil jasa dokter berstatus Approved dengan sedikitnya lima rincian tindakan dari tagihan lama (komponen kosong).

1. Jasa Medis › Periode › ruang kerja › Rincian Tindakan dokter itu: peringatan "N rincian belum punya bruto pajak" dan tombol **Isi Bruto Pajak Sekaligus (N)**. Pada dokter dengan hanya satu baris kosong, tombol tidak ada.
2. Klik tombol: modal memuat semua baris kosong (tanggal, tindakan, nilai tindakan), dua isian per baris, dan "0 dari N baris diisi". Tombol simpan nonaktif.
3. Isi komponen `600.000` dan diskon `50.000` pada satu baris: kolom Bruto Pajak baris itu menjadi Rp 550.000, ringkasan menjadi "1 dari N baris diisi", total Rp 550.000, tombol simpan aktif. Hapus isian: kembali nonaktif.
4. Isi dua baris lagi, biarkan sisanya kosong, tulis alasan "Sesuai rincian tarif Januari", simpan: toast menyebut "3 rincian tindakan", modal tertutup, tiga baris tampil berangka, sisanya masih "Belum diisi" dan peringatan menyebut jumlah yang tinggal.
5. Uji penolakan di layar: komponen melebihi nilai tindakan baris; diskon melebihi komponen; diskon tanpa komponen; tiga desimal; alasan kurang dari 10 karakter; semua baris kosong lalu coba simpan (tombol nonaktif). Setiap kasus menampilkan pesan di barisnya (atau di kotak alasan) dan tidak mengirim permintaan.
6. Buka modal dari dua jendela: simpan dari jendela pertama, lalu simpan dari jendela kedua tanpa memuat ulang: Backend menolak dengan 409 "muat ulang halaman"; pesan tampil dan isian tetap utuh.
7. Setelah Finance membayar sebagian utang dokter itu: modal hanya menawarkan baris yang masih kosong dan berhasil menyimpannya; baris yang sudah terisi tidak muncul.
8. Hasil jasa berstatus Calculated atau Verified, akun tanpa hak `SetTaxGross`, dan penerima perawat: tombol tidak tampil.
9. Finance › Pembayaran Jasa Tenaga Medis untuk dokter itu setelah semua baris terisi: peringatan `FIN_TAX_GROSS_MISSING` hilang dan "Bruto pajak (dasar PPh 21)" tampil.
10. Periksa pada 1440/1024/768/390 px: modal dan tabel tidak meluap, tombol modal tidak terpotong, isian dapat diketik tanpa kehilangan fokus.
