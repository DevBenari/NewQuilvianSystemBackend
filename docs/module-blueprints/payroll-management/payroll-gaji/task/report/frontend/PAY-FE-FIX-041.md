# PAY-FE-FIX-041 — Form kebijakan dokter: formula tenaga ahli dan "Lengkapi formula" (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 10 dan 11.3. Backend yang dipakai: [PAY-BE-FIX-040](../backend/PAY-BE-FIX-040.md) dan [PAY-BE-FIX-041](../backend/PAY-BE-FIX-041.md) (deploy backend lebih dulu; PAY-BE-FIX-041 tidak membawa tabel atau kolom baru, jadi tidak ada DDL untuk task ini).

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend yang sudah men-deploy BE-040/041 tidak dijalankan). Status UI paling tinggi 🟡.

## Yang sudah ada sebelum pekerjaan ini

Hampir seluruh sisi layar sudah dikerjakan pemilik pada commit `c36391bcb` (11 Desember 2026), tanpa tes dan tanpa laporan task:

- Bagian "Formula Tenaga Ahli (Dokter / Konsultan)" pada form kebijakan, hanya untuk kategori tenaga ahli: isian persen dasar pengenaan dan pilihan cara penerapan tarif (pilihan dari metadata Backend, cadangan konstanta hanya `PER_PAYMENT`).
- Aksi "Simpan Formula" (beserta alasan wajib) yang memanggil `PUT tax-policies/{id}/non-employee-formula`, hanya bila Backend menyatakan `actions.canCompleteNonEmployeeFormula` dan pengguna berhak `PayrollTaxPolicy : Update`.
- Pembaca formula `readExpertFormula` (persen lebih dari 0 sampai 100, kedua isian diisi bersama), payload yang mengirim `useOfficialReference: true` untuk tenaga ahli beserta `nonEmployeeBasisPercent` dan `nonEmployeeMethod`, aturan nama kebijakan ("Tenaga Ahli" atau "Dokter"), dan nama bawaan tenaga ahli.
- Service, hook, dan normalizer yang membawa semua itu.

Pekerjaan ini tidak menulis ulang bagian itu. Yang dikerjakan adalah celah kecil yang masih ada, ditambah tes yang mengunci kontraknya dan perbaikan satu tes lama yang usang akibat perubahan tersebut.

## Yang dikerjakan

1. **Pemberitahuan untuk versi lama bercara kumulatif.** Backend tidak lagi menawarkan cara kumulatif (K-04) dan menolak menyimpannya (pesan: "Cara kumulatif tahun berjalan sudah tidak dipakai. Gunakan per masa pajak (PER_PAYMENT)."). Versi lama yang masih menyimpannya akan tampak di layar dengan kolom "Cara Penerapan Tarif" kosong (nilai di luar pilihan tampil sebagai placeholder), tanpa penjelasan. Sekarang muncul peringatan kuning di bagian formula yang menjelaskan bahwa cara lama sudah ditutup, pilih "Per masa pajak" untuk menyimpan, dan versi yang sudah dipakai tidak dapat diubah (buat kebijakan tenaga ahli baru). FE tidak mengubah cara itu secara diam-diam: nilai lama tetap diteruskan sampai pengguna menggantinya, dan Backend yang menolak.
2. **Petunjuk dasar pengenaan.** Satu baris petunjuk di bagian formula: "Acuan PMK 168/2023: dasar pengenaan 50% dari bruto. Angka ini isian Anda; layar tidak menghitung pajak." Sesuai petunjuk pada rencana bagian 10. Hanya teks; tidak ada angka yang dipakai untuk menghitung atau mengisi otomatis.
3. **Nama bawaan ikut kategori.** Memilih "tenaga ahli" sudah mengganti nama bawaan pegawai tetap, tetapi mengembalikan kategori ke "pegawai tetap" membiarkan nama "…Tenaga Ahli (Dokter)" sehingga Backend menolak (422, nama terbaca kategori lain). Sekarang nama bawaan tenaga ahli dikembalikan ke nama bawaan pegawai tetap; pada arah balik ini hanya nama yang persis sama dengan nama bawaan tenaga ahli yang ditukar, nama ketikan pengguna tidak disentuh. (Arah ke tenaga ahli tetap memakai aturan lama pemilik: nama kosong atau memuat "Pegawai Tetap" diganti.) Nama bawaan pegawai tetap dipindahkan menjadi konstanta `EXPERT_FORMULA_TEXT.permanentDefaultTitle` (sebelumnya ditulis dua kali).
4. **Tes baru** `tests/unit/payroll-tax-policy-expert-formula.test.mjs` (9 tes):
   - Kontrak dengan source backend: route dasar, `PUT {id}/non-employee-formula`, hak `PayrollTaxPolicy : Update`, properti request `BasisPercent`/`Method`/`Reason`, properti `NonEmployeeBasisPercent`/`NonEmployeeMethod` pada request simpan dan detail, `CanCompleteNonEmployeeFormula`, opsi cara di metadata hanya `PER_PAYMENT` dan tidak ada `CUMULATIVE` (dilewati otomatis bila source backend tidak ada).
   - Pembaca formula: kosong boleh, kosong ditolak bila diwajibkan, 0/negatif/lebih dari 100/teks ditolak, hanya satu isian ditolak, koma desimal diterima, 100 sah, cara lama diteruskan apa adanya.
   - Payload tenaga ahli: referensi resmi dipakai, formula ikut bila diisi dan tidak ikut (kuncinya tidak dikirim) bila kosong, nama wajib memuat Tenaga Ahli atau Dokter; kategori lain dan PPh 23 tidak pernah mengirim sisa isian formula.
   - Form dan detail: formula tersimpan terbaca ke form, formula kosong tetap kosong (bukan 0), aksi Lengkapi Formula hanya dari Backend.
   - Layar (teks sumber): bagian formula hanya untuk tenaga ahli, "Simpan Formula" hanya bila aksi Backend true dan pengguna berhak Update, alasan wajib, dialog menutup hanya bila berhasil dan menampilkan galat Backend apa adanya bila gagal, pemberitahuan cara lama, petunjuk PMK, dan penukaran nama bawaan.
5. **Satu tes lama diperbaiki.** `payroll-tax-policy-auto-effective.test.mjs` ("payload PPh 21: mendukung seluruh kategori subjek pajak…") gagal di baseline karena mengharapkan `useOfficialReference: false` untuk tenaga ahli dan memakai judul tanpa kata "Tenaga Ahli". Keduanya sudah tidak berlaku sejak BE-040/041 (judul wajib memuat kata itu; tabel tarif resmi dipakai untuk pegawai tetap dan tenaga ahli). Asersinya diselaraskan; kategori lain tetap `false`.

## Berkas

Baru: `tests/unit/payroll-tax-policy-expert-formula.test.mjs`.

Diubah: `src/components/view/payroll/policy/payroll-policy-form-modal.jsx` (pemberitahuan cara lama, petunjuk PMK, penukaran nama bawaan), `src/lib/constants/payroll/payroll-policy-constants.js` (`permanentDefaultTitle`, `pmkHint`, `legacyMethodNotice`), `tests/unit/payroll-tax-policy-auto-effective.test.mjs` (satu tes).

Tidak ada perubahan backend, CSS baru, atau migration.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Pemberitahuan cara lama | REUSE `InformationAlert` (`variant="warning"`) | dipakai di form yang sama untuk daftar kekurangan |
| Petunjuk PMK | REUSE `span` dengan class `styles.hint` yang sudah ada di bagian itu | sejajar dengan petunjuk formula yang ada |
| Gaya | tidak ada CSS baru, tidak ada Tailwind; `check-css-usage` 0 temuan; grep tidak menemukan warna literal atau `style={{}}` | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` set luas 56 berkas (`node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 819 tes: 740 lulus, 79 gagal. Dibanding setelah PAY-FE-FIX-044 (810 tes, 730 lulus, 80 gagal): +9 tes baru, **tidak ada kegagalan baru**, dan satu kegagalan lama hilang (tes usang di butir 5). Baseline sebelum PAY-FE-FIX-045 adalah 86 gagal. |
| `payroll-tax-policy-expert-formula.test.mjs` + `payroll-tax-policy-auto-effective.test.mjs` | 17 dari 17 lulus |
| ESLint pada 4 berkas yang saya ubah/buat | 0 galat dan 0 peringatan (`--max-warnings=0`) |
| `check-css-usage.mjs` (`payroll-policy-form-modal.jsx`) | `OK — 1 berkas diperiksa, 0 temuan` |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes kontrak mencocokkan alamat (`[Route]` controller), hak, dan nama properti dengan source backend, bukan dengan salinan di service FE; tes itu dilewati otomatis bila source backend tidak ada di `../NewQuilvianSystemBackend`.

79 kegagalan yang tersisa sudah ada sebelum pekerjaan ini dan tidak berasal dari perubahan ini.

## Penelusuran kriteria penerimaan (rencana bagian 14)

| Kriteria | Hasil |
| --- | --- |
| Kebijakan dokter bisa dibuat lewat layar | Layar mengirim `useOfficialReference: true`, `calculationType: NON_EMPLOYEE_EXPERT`, nama yang memuat Tenaga Ahli/Dokter, dan formula bila diisi. Terbukti oleh tes payload dan kontrak; belum dicoba terhadap Backend yang berjalan. |
| "Lengkapi formula" ditolak bila formula sudah terisi | Penolakan 409 ada di Backend. Layar tidak menawarkan aksinya bila `canCompleteNonEmployeeFormula` false; bila terjadi balapan, galat 409 tampil di dalam dialog dan dialog tetap terbuka. |
| Jasa Rp10.000.000, 50%, ber-NPWP menghasilkan PPh Rp250.000 | Perhitungan milik Backend/Finance (BE-040/041). Layar hanya memastikan 50 dan `PER_PAYMENT` terkirim. Perlu UAT hitung contoh. |

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- Daftar kebijakan tidak menandai versi tenaga ahli yang formulanya masih kosong. Item daftar dari Backend (`PayrollStatutoryPolicyListItemResponse`) tidak membawa tanda itu, sehingga pengguna baru melihatnya setelah membuka kebijakan (petunjuk "Versi ini belum memiliki formula…" dan tombol "Simpan Formula" di bagian formula). Formula kosong sama sekali juga tidak muncul sebagai "kekurangan" di Backend (`ValidateCompleteness` hanya melaporkan formula yang terisi separuh), jadi panel kekurangan di atas form tidak menandainya. Lencana pada daftar membutuhkan field baru di Backend dan tidak termasuk task ini.
- Pada versi yang formulanya kosong, tombol "Simpan Kebijakan" tetap tampil di samping "Simpan Formula". Bila versi itu sudah dipakai, simpan lewat form utama ditolak Backend (409) dan pesannya tampil; jalur yang benar adalah "Simpan Formula". Tidak dibedakan di layar karena FE tidak tahu apakah versinya sudah dipakai.
- Alasan pengisian formula hanya tercatat di audit log Backend; tidak ada kolom dan tidak ada tampilan riwayatnya.
- Dua pembayaran seorang dokter dalam sebulan dihitung gabungan (K-04) oleh Backend (BE-050), bukan oleh layar ini. Isian bruto pajak jasa dokter dikerjakan di PAY-FE-FIX-046.
- Petunjuk "50% dari bruto" adalah teks panduan dari rencana. Bila regulasi berubah, teks ini harus ikut ditinjau karena tidak diambil dari Backend.

## UAT manual (belum dijalankan)

1. Menu Payroll › Kebijakan Tarif PPh (`/payroll/policies/tax`) › tombol tambah kebijakan: pilih PPh 21, kategori "Tenaga Ahli (Dokter)". Nama bawaan berganti menjadi "Kebijakan PPh 21 Tenaga Ahli (Dokter)", bagian "Formula Tenaga Ahli" tampil dengan petunjuk PMK, pilihan cara hanya "Per masa pajak (pembayaran sebulan digabung)".
2. Kembalikan kategori ke "Pegawai Tetap": nama bawaan kembali ke "Kebijakan PPh 21 Pegawai Tetap 2026" dan bagian formula hilang. Ketik nama sendiri, ganti kategori: nama ketikan tidak berubah.
3. Isi persen 50 dan cara "Per masa pajak", simpan: kebijakan tersimpan. Ulangi dengan persen 0, 101, dan teks: pesan "Isi persen lebih dari 0 sampai 100." Ulangi dengan hanya satu isian: pesan "diisi bersama".
4. Simpan tanpa formula (kedua isian kosong): tersimpan. Buka kebijakan itu: bagian formula menampilkan petunjuk "Versi ini belum memiliki formula…", isian alasan wajib, dan tombol "Simpan Formula" (tidak ada panel kekurangan di atas form). Isi, simpan: dialog tertutup, toast "Formula tenaga ahli berhasil disimpan."
5. Buka lagi versi yang formulanya sudah terisi: tombol "Simpan Formula" tidak ada. Coba lewat dua jendela (balapan): jendela kedua mendapat galat 409 di dalam dialog.
6. Pengguna tanpa hak Update: bagian formula tampil baca-saja dan tidak ada "Simpan Formula".
7. Versi lama bercara kumulatif (bila ada di data): peringatan kuning tampil, kolom cara tampak kosong; pilih "Per masa pajak" lalu simpan: berhasil untuk versi yang belum dipakai, ditolak 409 untuk yang sudah dipakai.
8. Hitung contoh di Finance: jasa Rp10.000.000, dasar 50%, ber-NPWP menghasilkan PPh Rp250.000 (perhitungan Backend).
9. Periksa pada 1440/1024/768/390 px: bagian formula dan peringatan tidak meluap, tombol dialog tidak terpotong.
