# PAY-FE-FIX-046 — Komponen jasa dokter, porsi diskon, isian bruto pajak, dan label bruto pajak (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 10 dan 14. Backend yang dipakai: [PAY-BE-FIX-049](../backend/PAY-BE-FIX-049.md) (kolom baru, endpoint isian bruto pajak, hak `SetTaxGross`, bruto pajak pada pratinjau Finance) dan [PAY-BE-FIX-050](../backend/PAY-BE-FIX-050.md) (PPh 21 dokter satu bulan digabung).

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend yang sudah men-deploy BE-049/050 tidak dijalankan). Status UI paling tinggi 🟡.

## Pembagian pekerjaan

PAY-FE-FIX-046 punya empat butir. Dua sesi mengerjakannya agar tidak saling menimpa berkas:

| Butir | Isi | Dikerjakan oleh | Di laporan ini |
| --- | --- | --- | --- |
| 1 | Isian komponen jasa dokter pada master tarif | sesi `febequilvianv2-3d` | bagian "Bagian Tarif dan Diskon" di akhir |
| 2 | Porsi jasa dokter pada diskon | sesi `febequilvianv2-3d` | bagian "Bagian Tarif dan Diskon" di akhir |
| 3 | Isian bruto pajak pada hasil jasa medis | sesi ini | bagian A di bawah |
| 4 | Label bruto pajak pada pembayaran jasa medis (Finance) | sesi ini | bagian B di bawah |

Kedua sesi memakai berkas yang berbeda: butir 1 dan 2 menyentuh `health-services/master-data` dan `billing-management`; butir 3 menyentuh `health-services/medical-fee/fee-period`; butir 4 menyentuh `finance/payable`. Angka validasi di bawah ini hanya milik butir 3 dan 4; tes dan lint butir 1 dan 2 dilaporkan di bagiannya sendiri.

## Temuan yang memengaruhi cakupan: tombol aksi tabel ruang kerja tidak pernah tampil

`DataTable` base hanya merender sel lewat `column.render` atau `item[column.key]`. Props `actions` dan `renderCell` **tidak dikenalnya** dan hilang diam-diam. View ruang kerja periode Jasa Medis (`medical-fee-period-workspace-view.jsx`) memberikan keduanya pada **empat tabel**, sehingga sebelum pekerjaan ini:

- tidak ada tombol Rincian Tindakan, Riwayat & Koreksi, Verifikasi, Kembalikan ke Calculated, Perbaiki Mapping, Sampingkan, Setujui Koreksi, dan Tolak Koreksi di tabel mana pun;
- lencana status, sel penerima pada Layanan Belum Terhitung, dan warna arah koreksi tidak dirender (tampil sebagai teks mentah dari kolom).

Isian bruto pajak berada di drawer Rincian Tindakan, jadi tanpa memperbaiki ini fiturnya tidak terjangkau. Karena itu pekerjaan ini menambah satu pembungkus kecil yang menerjemahkan `renderCell` dan `actions` yang **sudah ada di view** menjadi `column.render`, dan memakainya pada keempat tabel. Definisi sel dan aksi di view tidak ditulis ulang.

**Akibatnya aksi lama ikut muncul**, termasuk yang tidak berkaitan dengan bruto pajak. Ini perbaikan perilaku yang dimaksud pembuatnya, tetapi UAT harus menguji semuanya (lihat UAT langkah 1).

## Yang dikerjakan

### A. Isian bruto pajak pada hasil jasa medis (Jasa Medis › Periode › ruang kerja)

Kontrak (dibaca dari source Backend, bukan dari salinan di FE): `PUT api/v1/health-services/medical-fee-management/service-fees/{id}/tax-gross`, hak `MedicalFeeServiceFees : SetTaxGross` (jenis akses Update), badan `{ expectedRowVersion?, lines: [{ detailId` **atau** `adjustmentId, grossAmount, discountAmount, reason }] }`, respons berupa daftar rincian tindakan terbaru. Aturan Backend yang dicerminkan sebagai pencegah di layar (Backend tetap menegakkan semuanya): penerima dokter saja; hasil jasa harus `Approved` atau `HandedOff`; komponen tidak negatif dan tidak melebihi nilai tindakan baris; diskon tidak melebihi komponen; dua desimal; alasan 10 sampai 450 karakter; koreksi harus sudah disetujui.

**Drawer Rincian Tindakan**

- Kolom baru **"Bruto Pajak (PPh 21)"** hanya untuk penerima dokter (perawat dan tenaga lain tidak punya bruto pajak, kolomnya tidak ditampilkan). Baris terisi menampilkan angka (komponen dikurangi diskon) beserta "Komponen Rp … − diskon Rp …"; baris kosong menampilkan lencana **"Belum diisi"** beserta alasan dari server (`doctorServiceNote`), bukan tebakan layar. Bruto nol tampil sebagai nilai sah, bukan "belum diisi".
- Peringatan di atas tabel bila ada rincian kosong: "N rincian belum punya bruto pajak (PPh 21). Pembayaran jasa dokter ini ke Finance akan ditolak sampai semua baris terisi…". Teksnya berbeda untuk tiga keadaan: boleh mengisi; hasil jasa belum disetujui (belum boleh); pengguna tanpa hak.
- Aksi baris **Isi Bruto Pajak / Ubah Bruto Pajak** (ikon rupiah) hanya muncul bila pengguna punya hak `SetTaxGross`, penerima dokter, dan hasil jasa `Approved` atau `HandedOff`.

**Drawer Riwayat & Koreksi**

- Kolom **"Bruto Pajak (PPh 21)"** untuk dokter: nilai bertanda (koreksi pengurang tampil negatif), "Belum diisi" bila koreksi sudah disetujui tetapi belum terisi, dan "—" untuk koreksi yang belum disetujui atau ditolak.
- Aksi **Isi Bruto Pajak** pada koreksi yang sudah disetujui, dengan syarat yang sama. Peringatan di atas tabel bila ada koreksi disetujui yang belum terisi (Backend memperlakukannya sama dengan rincian kosong).

**Dialog "Isi Bruto Pajak (PPh 21)"**

Satu dialog untuk rincian maupun koreksi. Isian: Komponen jasa dokter (Rp), Diskon ditanggung dokter (Rp, boleh kosong), Alasan pengisian. Pratinjau "Bruto pajak" (komponen − diskon) muncul hanya bila isiannya sah. Rincian yang sudah terisi dimuat kembali ke formulir; alasan selalu kosong karena setiap simpan butuh alasan baru; koreksi dikosongkan karena Backend hanya menyimpan bruto bersih bertanda (komponen dan diskon aslinya tidak dapat dipulihkan), dan dialog menyatakan itu.

**Perilaku simpan**

- Satu permintaan per baris, supaya alasan dan galat terbaca per baris.
- `expectedRowVersion` dibaca dari daftar hasil jasa **terkini**, bukan salinan saat drawer dibuka, karena Backend mengganti `rowVersion` hasil jasa setiap isian disimpan.
- Sesudah sukses: dialog menutup, toast "Bruto Pajak Tersimpan", rincian pada drawer langsung diperbarui dari respons (hanya bila drawer sedang menampilkan hasil jasa yang sama), serta daftar koreksi dan daftar hasil jasa dimuat ulang.
- Sesudah gagal (400, 404, 409, 422 termasuk "sudah dibayar Finance"): dialog tetap terbuka dan pesan Backend tampil apa adanya pada toast.

**Hak akses.** `SetTaxGross` adalah aksi **baru**; harus diberikan lewat Pengaturan › Manajemen Role › Akses Role. Tanpa hak itu tombol tidak muncul dan peringatan menjelaskan bahwa pengguna tidak punya hak mengisi.

### B. Label bruto pajak pada pembayaran jasa tenaga medis (Finance › Pembayaran Jasa Tenaga Medis)

Sejak BE-049, `grossAmount` pada pratinjau PPh 21 adalah **bruto pajak** (untuk dokter: komponen jasa dokter sebanding bagian utang yang dibayar), bukan lagi jumlah alokasi; jumlah alokasi dikirim terpisah sebagai `allocatedAmount`. Label lama "Bruto dibayar" menjadi menyesatkan.

- Ringkasan memuat dua baris yang berbeda: **"Jumlah utang dibayar"** (dari isian petugas) dan **"Bruto pajak (dasar PPh 21)"** (dari pratinjau). Penjelasan "Dokter: komponen jasa dokter dikurangi diskon yang ditanggung dokter…" tampil hanya bila kedua angka berbeda. Perkiraan transfer bersih tetap jumlah dibayar dikurangi PPh 21 dan potongan lain (sama dengan Backend).
- Rincian resmi draf menambahkan "bruto pajak Rp …" pada baris PPh 21 sistem (dibaca dari `taxableGrossAmount` respons draf).
- Cara hitung `PER_PAYMENT` kini berlabel **"Per masa pajak (pembayaran sebulan digabung)"** (menggantikan "per pembayaran"), sesuai PAY-BE-FIX-050. Label itu disatukan ke satu konstanta; salinan lokal di ringkasan dihapus.
- Galat 422 **`FIN_TAX_GROSS_MISSING`** (pratinjau, simpan draf, ajukan): pesan Backend tetap tampil apa adanya, ditambah petunjuk "Lengkapi di menu Jasa Medis: buka periode jasa medis, pilih penerima, lalu Rincian Tindakan atau Riwayat & Koreksi dan klik Isi Bruto Pajak." Pada pratinjau, galat ini tampil sebagai peringatan berjudul "Bruto pajak jasa dokter belum lengkap" (bukan merah), dan tetap menahan tombol Simpan seperti dua kode pajak lainnya. Bruto pajak **tidak diisi di layar pembayaran**; layar ini hanya mengarahkan.

Respons lama tanpa `allocatedAmount` dianggap sama dengan `grossAmount` agar layar tetap aman.

## Berkas

Baru: `src/components/view/health-services/medical-fee/fee-period/workspace/medical-fee-period-table-adapter.jsx`, `tests/unit/medical-fee-tax-gross.test.mjs`.

Diubah, Jasa Medis: `src/components/view/health-services/medical-fee/fee-period/workspace/medical-fee-period-workspace-view.jsx`, `…/medical-fee-period-service-fee-columns.jsx`, `src/lib/hooks/health-services/medical-fee/fee-period/use-medical-fee-period-workspace.jsx`, `src/lib/state/slice/health-services/medical-fee/medical-fee-period-slice.jsx` (thunk `setServiceFeeTaxGross`), `src/utils/health-services/medical-fee/fee-period/fee-period-utils.jsx`, `src/lib/constants/health-services/medical-fee/fee-period/fee-period-constants.jsx`.

Diubah, Finance: `src/components/view/finance/payable/payment/medical-service-payment-summary.jsx`, `src/lib/hooks/finance/payable/use-medical-service-payment.jsx`, `src/utils/finance/payable/medical-service-payment-utils.jsx`, `src/utils/finance/payable/payment-deduction-utils.js`, `src/lib/constants/finance/payable/payment-constants.jsx`, `src/lib/constants/finance/payable/payment-deduction-constants.js`.

Tidak ada perubahan backend atau migration.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Sel "Bruto Pajak" pada dua tabel | REUSE `DataTable` lewat `column.render`, `StatusBadge status="warning"`, utilitas Bootstrap (`fw-semibold`, `text-muted small mt-1`) | pola sel `PaymentRouteCell` pada berkas kolom yang sama |
| Menampilkan `actions` dan `renderCell` pada empat tabel | **COMPOSE**: pembungkus `AdaptedDataTable` (berkas lokal di folder workspace) yang memetakan keduanya ke `column.render`; tombol aksi `BaseButton variant="ghost" size="sm"` berisi ikon, dengan `title` dan `aria-label` berisi nama aksi | lihat pilihan di bawah |
| Dialog isian | REUSE `ConfirmModal` (`variant="info"`, `size="lg"`, isi lewat `children`) dengan `BaseInputField` (angka) dan `BaseTextAreaField` | pola dialog beralasan dengan isian di `accounting-period-view.jsx` |
| Peringatan kekurangan | REUSE `InformationAlert variant="warning"` | dipakai di view yang sama |
| Finance: baris ringkasan dan peringatan | REUSE `Row` dan `InformationAlert` (dengan `title`) yang sudah ada di komponen ringkasan | komponen yang sama |
| Gaya | tidak ada CSS baru, tidak ada Tailwind, tidak ada warna literal | gerbang CSS |

Catatan pilihan isian angka: `BaseTextField type="number"` **membuang desimal** (normalizer mengambil digit saja), padahal Backend menerima dua desimal, jadi dipakai `BaseInputField` yang meneruskan nilai apa adanya.

**Pilihan untuk menampilkan aksi tabel** (elemen bukan REUSE murni, maka disajikan; tidak ada yang menunggu keputusan karena opsi terpilih tidak mengubah perilaku base component):

1. **`AdaptedDataTable` lokal (dipilih, direkomendasikan).** Tidak menyentuh `DataTable` yang dipakai ratusan layar; definisi aksi di view dipakai apa adanya. Risiko: pola ini hanya berlaku untuk view ini, dan layar lain dengan kesalahan yang sama tidak ikut terperbaiki.
2. EXTEND `DataTable` base agar mengenal `actions` dan `renderCell`. Memperbaiki semua layar yang salah pakai sekaligus, tetapi mengubah perilaku komponen bersama dan butuh regresi visual di layar lain; perlu keputusan pemilik.
3. Menulis ulang keempat tabel dengan `column.render` satu per satu. Hasil sama dengan pilihan 1 tetapi diff jauh lebih besar dan definisi lama dibuang.

Tidak ada elemen `NEW` base component atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` `tests/unit/medical-fee-tax-gross.test.mjs` (baru) | 26 dari 26 lulus: 20 Jasa Medis (kontrak alamat, hak, nama properti, batas alasan, status dengan source Backend; kelayakan; bacaan isian; hitungan kosong; validasi; badan permintaan; slice; bentuk source) dan 6 Finance (kode galat dan field pratinjau dengan source Backend; normalisasi; petunjuk galat; label cara hitung; bruto pada rincian draf; ringkasan dan hook) |
| `finance-medical-service-payment.test.mjs` (sudah ada) | 15 dari 15 lulus |
| Tes medical-fee sudah ada: `medical-fee-period`, `-verification-adjustments`, `-finance-handoff`, `-unresolved-fix-mapping`, `-my-fees`, `payroll-medical-fee-path` (dijalankan bersama `confirm-modal-cancel-guard`) | 79 dari 80 lulus. Satu kegagalan (`confirm-modal-cancel-guard.test.mjs` nomor 3) berasal dari `ENOENT` pada `src/components/view/hr/workforce-core/workforce-payroll-data-edit-modal.jsx`, berkas HR yang tidak ada; tidak berhubungan dengan perubahan ini dan berkas tesnya di luar set luas |
| Set luas 57 berkas (56 berkas payroll/BPJS terkait + tes baru; `node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 845 tes: 766 lulus, 79 gagal. Dibanding setelah PAY-FE-FIX-041 (819 tes, 740 lulus, 79 gagal): +26 tes baru, **tidak ada kegagalan baru**, daftar nama 79 kegagalan sama persis. Tes milik sesi rekan (butir 1 dan 2) tidak termasuk set ini |
| ESLint, 7 berkas Jasa Medis yang saya ubah/buat | 0 galat. 2 peringatan `react-hooks/set-state-in-effect` pada `use-medical-fee-period-workspace.jsx`; **sudah ada di HEAD** (dua peringatan pada dua efek yang sama, baris bergeser dari 285 dan 469), bukan dari perubahan ini |
| ESLint, 6 berkas Finance | 0 galat dan 0 peringatan (`--max-warnings=0`) |
| `check-css-usage.mjs` | Jasa Medis: kolom 0 dan adaptor 0 temuan; `medical-fee-period-workspace-view.jsx` 11 temuan, **jumlah dan jenis sama dengan versi HEAD** (varian `BaseButton` yang tidak sah seperti `outline-warning`, `StatusBadge variant`, dan kelas `Addition`), tidak ada yang berasal dari baris baru. Finance: ringkasan 0 temuan |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes kontrak mencocokkan alamat (`[Route]` controller), hak, nama properti, batas alasan, status, dan kode galat dengan source Backend, bukan dengan salinan di FE; dilewati otomatis bila source Backend tidak ada di `../NewQuilvianSystemBackend`. Tes bentuk source (memakai `AdaptedDataTable`, modal memakai base component) memeriksa teks source karena `.jsx` ber-JSX tidak dapat diimpor di Node; tes itu **bukan** bukti tampilan.

## Penelusuran kriteria penerimaan (rencana bagian 14, "BE 049 / FE 046")

| Kriteria | Hasil |
| --- | --- |
| Komponen kosong tidak pernah dianggap seluruh tarif | Layar tidak pernah mengisi bruto pajak sendiri: baris kosong tampil "Belum diisi" dengan alasan dari server, ada peringatan jumlah baris kosong, dan Finance menampilkan pesan Backend beserta petunjuk. Bruto nol tetap dibedakan dari kosong. Terbukti oleh tes. |
| Contoh bagian 10.1 menghasilkan bruto pajak Rp550.000 | Penghitungan pajak milik Backend. Layar hanya menampilkan komponen dikurangi diskon per baris (angka yang sama dengan rumus Backend) dan angka pratinjau dari server. Perlu UAT hitung contoh (langkah 9 dan 10). |
| Perubahan tarif tidak mengubah tagihan lama | Aturan Backend; layar ini tidak menyentuh tagihan. |
| Bagi hasil tidak berubah | Tidak ada perhitungan bagi hasil di FE; isian bruto pajak hanya mengubah data pajak (Backend: "nilai hak jasa tidak berubah"). |

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px, terutama kolom "Bruto Pajak" yang memuat tiga baris teks dan kolom Aksi yang baru muncul.
- **Aksi lama ikut muncul** (lihat temuan di atas). Hak setiap aksi tetap dijaga oleh hook seperti semula; yang berubah hanya aksi itu kini benar-benar dirender.
- **Beban pengisian manual.** Setelah deploy, semua pembayaran dokter dari utang lama tertahan sampai bruto pajaknya diisi, dan layar mengisi **satu baris per simpan** walau Backend menerima banyak baris dalam satu permintaan. Untuk dokter dengan banyak tindakan ini lambat. Isian massal (satu dialog, banyak baris) tidak dikerjakan karena butuh keputusan bentuk layar dan aturan alasan bersama; bila dibutuhkan, tambahkan sebagai task terpisah. (Dikerjakan kemudian di [PAY-FE-FIX-048](PAY-FE-FIX-048.md) untuk rincian tindakan; koreksi tetap satu per satu.)
- Pembayaran sebagian: nilai yang sudah terisi tidak dapat diubah (Backend 422 "sudah dibayar Finance"); pesannya tampil apa adanya pada toast. Layar tidak tahu status pembayaran sehingga tombol Ubah tetap tampil.
- `expectedRowVersion` dibaca dari daftar hasil jasa terkini yang dimuat ulang sesudah simpan; menyimpan dua baris beruntun sangat cepat bisa mendapat 409 "Silakan muat ulang halaman" sampai daftar selesai dimuat.
- Nilai bruto pajak koreksi hanya menyimpan angka bersih; mengubahnya berarti mengisi ulang komponen dan diskon.
- DataTable base tetap menampilkan bar "Menampilkan 0 sampai 0 dari 0 data" di bawah tabel workspace karena total tidak diteruskan (sudah ada sebelum pekerjaan ini, tidak diubah).
- View ruang kerja masih memakai prop yang tidak sah pada tombol lain (`BaseButton variant="outline-*"` dan `icon`), tidak diubah karena di luar task; tercatat oleh `check-css-usage`.
- Finance: layar persetujuan pembayaran jasa medis tidak ditemukan di source frontend, sehingga galat `FIN_TAX_GROSS_MISSING` pada aksi setujui hanya tampil sebagai pesan Backend bila ada layarnya.
- Izin `MedicalFeeServiceFees : SetTaxGross` harus diberikan lewat Akses Role, dan kolom BE-049 harus sudah diterapkan pemilik (migration `AddPayrollBpjsAndDoctorServiceTaxGross`; penerapannya belum diverifikasi) sebelum Backend dijalankan.

## UAT manual (belum dijalankan)

Prasyarat: kolom BE-049 sudah diterapkan, Backend sudah men-deploy BE-049/050, akun uji punya hak `SetTaxGross`, ada periode Jasa Medis berstatus Approved dengan hasil jasa dokter dari tagihan lama (komponen kosong).

1. Jasa Medis › Periode › buka ruang kerja: tab Hasil Jasa menampilkan kolom **Aksi** dengan ikon Rincian Tindakan, Riwayat & Koreksi, serta Verifikasi/Kembalikan sesuai status dan hak; lencana status tampil. Tab Layanan Belum Terhitung menampilkan Perbaiki Mapping dan Sampingkan. Uji satu per satu karena aksi ini sebelumnya tidak pernah tampil.
2. Buka Rincian Tindakan dokter: peringatan "N rincian belum punya bruto pajak"; baris kosong berlencana "Belum diisi" beserta alasan.
3. Klik ikon Isi Bruto Pajak pada satu baris: isi komponen `600.000`, diskon `50.000`, alasan "Sesuai rincian tarif Januari". Pratinjau "Bruto pajak: Rp 550.000,00". Simpan: toast sukses, baris menampilkan Rp 550.000,00 dan "Komponen Rp 600.000,00 − diskon Rp 50.000,00", peringatan berkurang satu.
4. Uji penolakan di layar: komponen melebihi nilai tindakan; diskon melebihi komponen; alasan kurang dari 10 karakter; tiga desimal. Setiap kasus menampilkan pesan pada isian dan tidak mengirim permintaan.
5. Hasil jasa berstatus Calculated atau Verified: tombol tidak ada dan peringatan menyebut baru dapat diisi setelah disetujui.
6. Akun tanpa hak `SetTaxGross`: tombol tidak ada dan peringatan menyebut tidak punya hak.
7. Penerima perawat atau tenaga lain: kolom "Bruto Pajak" tidak ada.
8. Riwayat & Koreksi: koreksi Approved berarah Pengurang, isi komponen `100.000`: tersimpan sebagai `-Rp 100.000,00`. Koreksi Pending tampil "—" dan tanpa tombol.
9. Sesudah Finance membayar sebagian utang: mengubah rincian yang sudah terisi ditolak Backend (pesan "sudah dibayar Finance" pada toast, dialog tetap terbuka); rincian yang masih kosong tetap bisa diisi.
10. Finance › Pembayaran Jasa Tenaga Medis, pilih dokter dengan bruto belum lengkap: peringatan "Bruto pajak jasa dokter belum lengkap" beserta petunjuk, tombol Simpan tertahan. Setelah semua baris terisi: ringkasan menampilkan "Jumlah utang dibayar" dan "Bruto pajak (dasar PPh 21)" berbeda. Contoh dari BE-049: tarif Rp1.000.000, komponen Rp600.000, diskon dokter Rp50.000 → bruto pajak Rp550.000; bila utang dibayar separuh, bruto pajak Rp275.000.
11. Detail PPh 21 pada ringkasan menyebut "Per masa pajak (pembayaran sebulan digabung)". Setelah draf disimpan, baris PPh 21 resmi menampilkan "bruto pajak …", DPP, tarif, dan versi kebijakan.


## Bagian Tarif dan Diskon (dikerjakan sesi `febequilvianv2-3d`, 14 Desember 2026)

Bagian ini mencakup dua dari empat butir PAY-FE-FIX-046: **(1) isian komponen jasa dokter pada master tarif** dan **(2) porsi jasa dokter pada diskon**. Butir (3) bruto pajak pada hasil jasa medis dan (4) label bruto pajak pada pembayaran jasa medis Finance dikerjakan sesi lain dan dilaporkan di bagian mereka. Backend yang dipakai: [PAY-BE-FIX-049](../backend/PAY-BE-FIX-049.md) (kolom `DoctorServiceAmount` pada tarif dan `DiscountBearer`/`DoctorServicePortionAmount` pada penerapan diskon; DDL ada di migration `AddPayrollBpjsAndDoctorServiceTaxGross`, penerapannya belum diverifikasi). `VISUAL CHECK: NOT RUN`; tanpa build dan tanpa dev server. Status UI paling tinggi 🟡.

### Yang dikerjakan

**1. Master tarif: "Komponen Jasa Dokter".**

- Isian baru pada form tarif, sebelum Harga Member: nominal rupiah opsional, titik sebagai pemisah ribuan dan koma sebagai desimal (maksimal dua desimal), dengan petunjuk bahwa isian ini dasar PPh 21 dokter bukan pegawai dan bahwa kosong berarti pembayaran jasa dokter dari tarif itu tertahan sampai bruto pajaknya diisi.
- Aturan sebelum kirim mencerminkan Backend: tidak boleh negatif, tidak boleh melebihi Harga Normal, kosong sah.
- **Kosong dikirim sebagai 0.** Backend mempertahankan nilai tersimpan bila isian tidak dikirim dan hanya 0 yang mengosongkannya; form selalu memuat nilai tersimpan, jadi kosong berarti petugas mengosongkannya. Pada tarif baru, 0 sama dengan belum diisi. FE tidak pernah mengisi angka sendiri dan tidak menganggap komponen kosong sebagai seluruh tarif.
- Detail tarif menulis **"Belum diisi"** untuk kosong atau 0 (bukan "Rp 0") dan nominal apa adanya bila terisi.

**2. Diskon: penanggung dan "Porsi Dokter" pada Menu Pembayaran.**

- Kartu **Voucher / Promo Aktif** kini menampilkan baris "Penanggung diskon: Rumah Sakit / Dokter / Dokter & Rumah Sakit" dan "Porsi dokter: Rp…" bila ada nilainya. Baris lama tanpa penanda tidak menampilkan baris itu.
- Untuk diskon **per item** yang sudah berlaku, pengguna yang memegang izin `BillingDoctorDiscount : Approve` melihat tombol **Catat Porsi Dokter** (atau **Ubah Porsi Dokter** bila sudah pernah dicatat). Dialognya meminta nominal porsi (0 sampai nominal diskon, maksimal dua desimal) dan alasan wajib (maksimal 500 karakter), lalu memanggil `POST billing-invoices/{id}/discounts/{discountId}/doctor-portion` dengan token versi invoice. Nilai tagihan pasien tidak berubah; hanya pembagian beban diskon.
- Diskon seluruh tagihan dan diskon jasa dokter (sudah ditanggung dokter seluruhnya) tidak ditawari aksinya, sama dengan penolakan Backend. Bahwa pengguna harus dokter pemilik layanan ditegakkan Backend; FE tidak tahu pemiliknya, sehingga penolakannya tampil sebagai pesan Backend apa adanya.
- Hasil respons digabungkan ke detail invoice yang sedang dibuka (daftar diskon dan token versi), lalu layar dimuat ulang.

### Berkas

Baru: `src/components/view/health-services/billing-management/billing-invoices/menu-pembayaran/discount-doctor-portion.jsx`, `src/utils/health-services/billing-management/discount-doctor-portion-utils.js`, `tests/unit/billing-discount-doctor-portion.test.mjs`, `tests/unit/health-services-tariff-doctor-service.test.mjs`.

Diubah: `src/utils/health-services/master-data/tariff-pricing-utils.js`, `src/utils/health-services/master-data/tariff-utils.jsx`, `src/lib/constants/health-services/master-data/tariff-constants.jsx` (butir 1); `src/lib/state/slice/health-services/billing-management/billing-invoice-slice.jsx` (thunk `setBillingDiscountDoctorPortion` dan reducer), `src/components/view/health-services/billing-management/billing-invoices/menu-pembayaran/menu-pembayaran-view.jsx` (memasang komponen pada kartu promo), `src/style/health-services/billing-management/menu-pembayaran.module.css` (satu kelas `appliedPromoBearer`) (butir 2).

Tidak ada perubahan backend atau migration.

### UI GATE (bagian tarif dan diskon)

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Isian Komponen Jasa Dokter | REUSE `BaseTextField` pada `TARIFF_FORM_FIELDS` (`normalizeValue`, `formatDisplayValue`, `description`) | pola isian Persentase Keuntungan yang sudah ada di form yang sama |
| Dialog Porsi Dokter | REUSE `ConfirmModal` (`requireReason`, `maxReasonLength`, isi lewat `children`; syarat simpan lewat `confirmProps.disabled`, sibuk lewat `loading`) dan `BaseTextField` | pola konfirmasi beralasan di Menu Pembayaran |
| Tombol aksi | REUSE `BaseButton variant="secondary"` | varian yang sah (tanpa `outline-*`) |
| Baris penanggung | satu kelas CSS Module baru `appliedPromoBearer` pada modul yang sudah dipakai kartu itu, nilai memakai variabel yang sudah ada | gerbang CSS |
| Komponen baru | file terpisah agar `menu-pembayaran-view.jsx` (sekitar 3.000 baris) tidak bertambah besar | pola `ambulance-charge-panel`, `benefit-allocation-row` di folder yang sama |

Tidak ada elemen `NEW` base component atau `EXTEND` perilaku default, jadi tidak ada keputusan yang menunggu pemilik.

### Validasi (bagian tarif dan diskon)

| Pemeriksaan | Hasil |
| --- | --- |
| `health-services-tariff-doctor-service.test.mjs` | 8 dari 8 lulus (isian, angka, payload, validasi, tampilan, form, kontrak DTO Backend) |
| `billing-discount-doctor-portion.test.mjs` | 9 dari 9 lulus (label penanggung, kelayakan aksi, isian, validasi, payload, thunk dan reducer, kontrak controller dan DTO Backend) |
| Tes tarif yang sudah ada: `health-services-tariff-pricing`, `health-services-unit-cost-tariff` | 19 dari 19 dan 29 dari 29 lulus |
| Tes Billing yang menyentuh berkas yang sama: `billing-manual-cashier-single-step` | 10 dari 10 lulus |
| `billing-charge-performer.test.mjs` | 18 dari 19 lulus. Satu kegagalan (tes 19, "pesan 422 yang dipetakan memang ada di service backend") sudah ada sebelum pekerjaan ini: tes itu hanya membaca source Backend dan pesan "Pilih tenaga medis pelaksana untuk layanan berjasa." tidak lagi ada di `BillingInvoiceService.cs`. Tidak berhubungan dengan perubahan ini. |
| ESLint pada berkas butir 1 dan 2 | 0 galat; satu peringatan React Compiler lama pada `menu-pembayaran-view.jsx` (memoization `isLunas`) yang bukan dari perubahan ini |
| `check-css-usage.mjs` | `discount-doctor-portion.jsx` 0 temuan. `menu-pembayaran-view.jsx` 7 temuan lama (enam kelas yang tidak didefinisikan, serta `BaseButton variant="outline-danger"` pada tombol "Batalkan Voucher" yang diam-diam menjadi biru), tidak diubah karena di luar task |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

### Penelusuran kriteria penerimaan (rencana bagian 14, "BE 049 / FE 046")

| Kriteria | Hasil |
| --- | --- |
| Komponen kosong tidak pernah dianggap seluruh tarif | FE mengirim kosong sebagai 0 (belum diisi) dan menampilkan "Belum diisi"; tidak ada nilai bawaan dan tidak ada penyalinan dari Harga Normal. Terbukti oleh tes. |
| Perubahan tarif tidak mengubah tagihan lama | Aturan Backend (PAY-BE-FIX-049). Layar tidak menyentuh tagihan lama. |
| Contoh bagian 10.1 menghasilkan bruto pajak Rp550.000 | Perhitungan milik Backend; bagian ini hanya mengirim komponen tarif dan porsi diskon. Perlu UAT hitung contoh bersama butir 3 dan 4. |
| Bagi hasil tidak berubah | Diskon hanya mencatat penanggung dan nominal; tidak ada perhitungan bagi hasil di FE. |

### Risiko dan hal yang belum (bagian tarif dan diskon)

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- **Porsi dokter hanya bisa dicatat dari Menu Pembayaran.** Backend tidak punya daftar diskon item yang sudah disetujui per dokter (layar Persetujuan Diskon Dokter hanya memuat yang masih menunggu), jadi dokter pemilik layanan harus membuka Menu Pembayaran dengan akunnya sendiri. Pengguna kasir yang memegang izin `BillingDoctorDiscount : Approve` tetapi bukan dokter pemilik layanan akan ditolak Backend ("Porsi dokter hanya dapat dinyatakan oleh dokter pemilik layanan."). Daftar tersendiri untuk dokter membutuhkan endpoint baru dan tidak dikerjakan (perubahan Backend hanya bila diminta).
- Baris penanggung hanya tampil pada promo yang tercantum di kartu (promo total dan promo item). Diskon jasa dokter (`DOCTOR`) tidak ada di kartu itu, sehingga penanggungnya tidak terlihat di sana.
- Isian Komponen Jasa Dokter tampil di semua form tarif, tidak dibatasi pada tarif tindakan, karena kontrak Backend tidak membatasinya. Petugas hanya perlu mengisinya untuk tarif yang membawa jasa dokter.
- Tarif lama dan utang lama tidak punya komponen jasa dokter; pembayarannya tertahan sampai bruto pajak diisi (butir 3 dan Finance). Mengisi komponen pada master tarif hanya berlaku untuk tagihan yang dibuat sesudahnya.
- Izin baru `MedicalFeeServiceFees : SetTaxGross` milik butir 3 harus diberikan lewat Akses Role; izin `BillingDoctorDiscount : Approve` sudah ada dan dipakai ulang (tanpa izin baru untuk butir 2).

### UAT manual (bagian tarif dan diskon, belum dijalankan)

1. Master Data › Tarif › tambah tarif tindakan dengan Harga Normal Rp200.000: isi Komponen Jasa Dokter `75.000`, simpan; buka detail: "Rp 75.000". Isi `300.000`: pesan tidak boleh melebihi Harga Normal. Isi `75.000,5`: tersimpan dengan lima puluh sen.
2. Tambah tarif lain tanpa mengisi komponen: tersimpan, detail menulis "Belum diisi", bukan "Rp 0".
3. Ubah tarif yang komponennya terisi lalu kosongkan isian dan simpan: detail kembali "Belum diisi" (Backend menerima 0 sebagai pengosongan). Ubah tarif yang sama tanpa menyentuh isian: nilai tetap.
4. Billing › buka Menu Pembayaran invoice dengan diskon per item yang sudah berlaku: kartu promo menampilkan "Penanggung diskon" bila Backend mengirimnya.
5. Login sebagai dokter pemilik layanan (izin `BillingDoctorDiscount : Approve`): tombol **Catat Porsi Dokter** tampil; isi nominal 0, alasan, simpan: penanggung "Rumah Sakit". Ubah menjadi sama dengan nominal diskon: "Dokter". Ubah menjadi sebagian: "Dokter & Rumah Sakit" dan baris "Porsi dokter" tampil.
6. Isi nominal melebihi nominal diskon: tombol simpan nonaktif dan pesan tampil. Kosongkan alasan: tombol simpan nonaktif.
7. Login sebagai kasir pemegang izin tetapi bukan dokter pemilik layanan: pesan penolakan Backend tampil di toast dan layar tidak berubah.
8. Pengguna tanpa izin `BillingDoctorDiscount : Approve`: tombol tidak tampil, baris penanggung tetap tampil.
9. Diskon seluruh tagihan: tidak ada tombol Porsi Dokter.
10. Periksa pada 1440/1024/768/390 px: kartu promo, dialog, dan form tarif tidak meluap.
