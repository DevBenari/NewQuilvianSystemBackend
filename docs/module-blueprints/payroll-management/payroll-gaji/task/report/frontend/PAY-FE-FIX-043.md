# PAY-FE-FIX-043 — Kepesertaan BPJS per orang dan klasifikasi dasar upah di Jenis Tunjangan (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14 (gelombang 2). Backend yang dipakai: [PAY-BE-FIX-044](../backend/PAY-BE-FIX-044.md) (kepesertaan BPJS, tabel `PrlBpjsMembership`, dan field klasifikasi dasar upah pada jenis tunjangan dan kebijakan transport). Skema: migration `AddPayrollBpjsAndDoctorServiceTaxGross` sudah dibuat pemilik, tetapi penerapannya ke database belum diverifikasi; tanpa itu bagian ini hanya menampilkan galat Backend.

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan Backend yang sudah memasang BE-044 tidak dijalankan). Status UI paling tinggi 🟡.

## Penyimpangan penempatan dari rencana

Rencana menyebut "tab kepesertaan di Data Penggajian HR (`/hr/workforce-core/payroll-data`)". Source yang dikerjakan pemilik menaruh bagian **Kepesertaan BPJS** di halaman Payroll **Detail Profil Penggajian** (`/payroll/workforce-compensations/[id]`, `payroll-compensation-detail-view.jsx`), bukan di halaman HR. Alasannya terbukti di kode: halaman HR itu monitoring baca-saja, dan `tests/unit/workforce-payroll-data.test.mjs` mengunci bahwa layar HR tidak punya jalur mutasi dan tidak bergantung pada modul Payroll. Mencatat kepesertaan (mutasi) di halaman itu akan melanggar kunci tersebut. Penempatan ini saya biarkan; bila pemilik tetap ingin kepesertaan terlihat di HR, itu butuh keputusan terpisah (tampilan baca-saja di HR atau melonggarkan kunci tes).

## Yang sudah ada sebelum pekerjaan ini

Seluruh source sudah dikerjakan pemilik pada commit `c36391bcb` (11 Desember 2026), tanpa tes dan tanpa laporan task. Laporan ini menelusuri kode itu terhadap kontrak Backend, lalu menambah tes yang mengunci kontraknya. Tidak ada source layar yang saya ubah untuk task ini.

**A. Kepesertaan BPJS per orang**

- Bagian **Kepesertaan BPJS** (`payroll-bpjs-membership-section.jsx`) di Detail Profil Penggajian: daftar riwayat per program dengan program, status (Terdaftar, Tidak ikut, Dikecualikan beserta alasannya), nomor, masa berlaku, upah terdaftar, nominal khusus, dan aksi Ubah, Akhiri, Hapus.
- Peringatan **"Belum dicatat untuk hari ini"** yang menyebut program tanpa catatan berlaku beserta akibatnya ("Payroll akan menandai data iuran orang ini belum lengkap"), dari `unrecordedPrograms` Backend.
- Modal **Catat Kepesertaan** dan **Ubah** (`payroll-bpjs-membership-modal.jsx`): program (terkunci saat ubah), status, nomor, tanggal mulai dan akhir, lalu untuk status Terdaftar: upah terdaftar dan nominal khusus perusahaan serta pekerja (nominal pekerja hanya untuk Kesehatan, JHT, dan JP) dengan alasan wajib bila ada nominal khusus; untuk Tidak ikut atau Dikecualikan: alasan wajib. Nomor lama dari profil asuransi dipakai sebagai isi awal dengan petunjuk "Periksa sebelum menyimpan".
- Form **Akhiri kepesertaan** (tanggal akhir dan alasan) memanggil `POST …/{id}/end`; versi yang sudah dipakai payroll run hanya dapat diakhiri.
- Gerbang izin `PayrollBpjsMembership` (`Read` untuk melihat, `Create`, `Update`, `Delete`); tanpa `Read`, bagian tidak tampil sama sekali dan tidak memuat data (bila Backend tetap menjawab 403, pesan izin yang kurang ditampilkan). Pembaruan otomatis lewat topik realtime `PayrollBpjsMembership`.

**B. Klasifikasi dasar upah BPJS pada tunjangan**

- Modul `payroll-bpjs-classification.js`: pilihan "Belum diklasifikasikan / Ya / Tidak", konversi ke boolean atau `null`, teks tampilan, dan validasi yang mencerminkan Backend: **Tunjangan Tetap** dan **Masuk Dasar Upah BPJS** diisi bersamaan atau dikosongkan bersamaan, dan hanya tunjangan tetap yang boleh masuk dasar upah.
- Dua isian itu ada di form dan detail **Jenis Tunjangan** (`/payroll/master-data/allowance-type`) dan **Kebijakan Tunjangan Transportasi**. Pada kebijakan transport ditambah aturan bahwa tunjangan tetap hanya untuk cara hitung Bulanan Tetap dan tidak berbasis kehadiran (pesan galat sebelum kirim).
- "Belum diklasifikasikan" dikirim sebagai `null`, bukan "Tidak" (nilai "Tidak" tetap terbaca "Tidak" saat form dibuka lagi).

## Yang dikerjakan

1. **Penelusuran kontrak terhadap source Backend** (bukan terhadap salinan di service FE): rute dasar `api/v1/corporate/payroll-management/workforce-profiles/{workforceProfileId}/bpjs-memberships`, sub-rute `filters/metadata`, `{id}`, `{id}/end`, hak `PayrollBpjsMembership` (`Read`, `Create`, `Update`, `Delete`), dan nama setiap properti payload terhadap `SavePayrollBpjsMembershipRequest`, `UpdatePayrollBpjsMembershipRequest`, dan `EndPayrollBpjsMembershipRequest` (termasuk `ExpectedRowVersion`). Seluruhnya cocok.
2. **Tes baru** `tests/unit/payroll-bpjs-rates-membership.test.mjs` (21 tes bersama task 042). Bagian task ini:
   - Kepesertaan Terdaftar: upah terdaftar harus lebih dari 0 bila diisi (kosong sah); nomor dibersihkan; nominal khusus kosong berarti tidak ada nilai khusus, **0 adalah nilai sah dan tetap butuh alasan**; program tanpa porsi pekerja (JKK, JKM) tidak mengirim nominal khusus pekerja.
   - Tidak ikut atau Dikecualikan: alasan wajib dan upah serta nominal khusus tidak ikut terkirim walau form sempat diisi.
   - Program, status, dan tanggal mulai wajib; tanggal akhir tidak boleh sebelum mulai.
   - Daftar membawa `unrecordedPrograms`; nomor lama hanya dipakai sebagai isi awal (Kesehatan dari nomor kesehatan, program lain dari nomor ketenagakerjaan).
   - Klasifikasi pada Jenis Tunjangan: kosong bersamaan menjadi `null`; satu terisi satu kosong ditolak; tidak tetap tetapi masuk dasar upah ditolak; Ya/Ya dan Tidak/Tidak lolos dengan boolean yang benar; nilai tersimpan terbaca kembali ke form ("Tidak" tetap "false", belum ditetapkan tetap kosong).
   - Kontrak: alamat dan hak cocok dengan controller Backend; setiap kunci payload ada pada DTO request Backend; butir menu dan pemasangan bagian kepesertaan di Detail Profil Penggajian terbukti dari sumber.
   - Klasifikasi pada Kebijakan Tunjangan Transportasi sudah dikunci tes lama `payroll-transport-allowance-policy.test.mjs` (aturan bersamaan, hanya tetap boleh masuk, hanya Bulanan Tetap tanpa kehadiran, payload, pembacaan balik); tidak diubah.

## Berkas

Baru: `tests/unit/payroll-bpjs-rates-membership.test.mjs` (dipakai bersama PAY-FE-FIX-042).

Sudah ada di commit pemilik, ditelusuri tanpa diubah: `src/components/view/payroll/bpjs/payroll-bpjs-membership-section.jsx`, `payroll-bpjs-membership-modal.jsx`, `src/components/view/payroll/compensation/payroll-compensation-detail-view.jsx` (pemasangan bagian), `src/lib/hooks/payroll/use-payroll-bpjs-membership.js`, `src/lib/services/payroll/payroll-bpjs-service.js`, `src/utils/payroll/payroll-bpjs-utils.js`, `src/lib/constants/payroll/payroll-bpjs-constants.js`, `src/lib/constants/payroll/payroll-bpjs-classification.js`, `src/lib/constants/payroll/master-data/allowance-type/allowance-type-constants.jsx`, `src/utils/payroll/master-data/allowance-type/allowance-type-utils.jsx`, `src/lib/constants/payroll/master-data/transport-allowance-policy/transport-allowance-policy-constants.jsx`, `src/lib/realtime/business-realtime-topics.js` (`PAYROLL_BPJS_MEMBERSHIP_TOPICS`).

Tidak ada perubahan backend, CSS baru, atau migration.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Bagian kepesertaan | REUSE `DataTable`, `StatusBadge`, `InformationAlert`, `BaseButton` dalam kartu yang sama dengan bagian lain di Detail Profil Penggajian | pola bagian Tunjangan Pegawai di layar yang sama |
| Modal catat, ubah, akhiri | REUSE `BaseTextField`, `BaseSelectField`, `BaseDateField`, `BaseTextAreaField` dalam satu modal dengan dua bentuk (form dan akhiri) | pola form payroll lain |
| Pilihan klasifikasi | REUSE `BaseSelectField` dengan opsi `BPJS_CLASSIFICATION_OPTIONS` | field master data biasa |
| Gaya | CSS Module yang sudah ada; tidak ada Tailwind; `check-css-usage` 0 temuan | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST`: `node --import ./tests/helpers/register.mjs --test tests/unit/payroll-bpjs-rates-membership.test.mjs` | 21 dari 21 lulus |
| Tes terkait yang sudah ada: `payroll-transport-allowance-policy.test.mjs`, `bpjs-feature-deactivation.test.mjs` | 18 dari 18 dan 12 dari 12 lulus |
| ESLint pada `src/components/view/payroll/bpjs`, hook, utils, constants, service, dan halaman | tanpa keluaran (0 galat, 0 peringatan) |
| `check-css-usage.mjs` pada lima berkas JSX di `src/components/view/payroll/bpjs` | `OK — 5 berkas diperiksa, 0 temuan` |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

## Penelusuran kriteria penerimaan (rencana bagian 14, "BE 043 / 044")

| Kriteria | Hasil |
| --- | --- |
| "Nol sah" berbeda dari "belum diisi" | Terbukti oleh tes: nominal khusus 0 dikirim sebagai 0 dan menuntut alasan; kosong dikirim sebagai `null`; klasifikasi kosong dikirim `null`, bukan `false`. |
| Program belum dicatat tidak diam-diam dianggap tidak ikut | Layar menampilkan peringatan "Belum dicatat untuk hari ini" dari Backend; "Tidak ikut" dan "Dikecualikan" harus dicatat eksplisit dengan alasan. |
| Tidak ada angka tarif di kode | Terbukti oleh tes sumber pada konstanta dan fungsi murni. Layar kepesertaan tidak menghitung iuran. |

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- Penempatan di halaman Payroll berbeda dari rencana (lihat bagian di atas); HR tidak melihat kepesertaan di halamannya.
- Tombol Ubah, Akhiri, dan Hapus per baris mengikuti `actions` dari Backend (`canUpdate`, `canEnd`, `canDelete`), sehingga versi terpakai otomatis hanya menawarkan Akhiri.
- Resource `PayrollBpjsMembership` (empat aksi) baru. Agar bagian ini tampil dan tombolnya aktif, Administrator harus memberi izinnya lewat Pengaturan › Manajemen Role › Akses Role; tanpa izin Read, bagian tidak tampil sama sekali.
- Klasifikasi baru ada di dua layar (Jenis Tunjangan dan Kebijakan Transportasi). Tunjangan lain (Shift, On-Call, Risiko) belum punya isiannya; itu di luar task ini dan di luar kontrak BE-044.
- Mengisi klasifikasi tidak mengubah gaji atau PPh yang sudah dihitung; ia hanya dibaca mesin pada hitung berikutnya (PAY-BE-FIX-045).
- Nomor lama dari profil asuransi hanya isi awal; petugas harus memeriksanya sebelum menyimpan.

## UAT manual (belum dijalankan)

1. Prasyarat: migration diterapkan, Backend BE-044 terpasang, izin `PayrollBpjsMembership` dan `PayrollBpjsRate` diberikan, tarif BPJS sudah diisi (task 042).
2. Payroll › Penghasilan Pegawai › Profil Penggajian › buka satu pegawai: bagian **Kepesertaan BPJS** tampil; tanpa catatan, peringatan kuning menyebut kelima program belum dicatat.
3. **Catat Kepesertaan** Kesehatan, Terdaftar: nomor terisi awal dari profil asuransi bila ada (dengan petunjuk periksa), isi tanggal mulai, simpan. Baris muncul; program itu hilang dari peringatan.
4. Ulangi untuk JKK: nominal khusus pekerja tidak tampil. Isi nominal khusus perusahaan 0 tanpa alasan: pesan "Alasan nominal khusus wajib diisi." muncul; isi alasan, simpan.
5. Catat JHT sebagai Tidak ikut tanpa alasan: ditolak; isi alasan, simpan. Upah terdaftar dan nominal khusus tidak tampil untuk status ini.
6. Catat dua kepesertaan program yang sama dengan rentang beririsan: Backend menolak, pesannya tampil di modal dan modal tetap terbuka.
7. **Akhiri** kepesertaan: isi tanggal akhir dan alasan; tanggal akhir sebelum tanggal mulai ditolak. Pada versi yang sudah dipakai payroll run, hanya Akhiri yang tersedia dan keterangan "Sudah dipakai payroll run…" tampil.
8. Pengguna tanpa `PayrollBpjsMembership : Read`: bagian tidak tampil dan tidak ada permintaan data ke Backend. Tanpa `Create`: tombol Catat Kepesertaan tidak tampil.
9. Payroll › Master Data › Jenis Tunjangan › tambah: pilih Tunjangan Tetap "Ya" saja, simpan: pesan bahwa kedua isian diisi bersamaan. Pilih Tetap "Tidak" dan Masuk Dasar Upah "Ya": ditolak. Pilih Ya/Ya: tersimpan; buka detail dan edit: kedua pilihan terbaca "Ya". Pilih Tidak/Tidak: terbaca "Tidak", bukan "Belum diklasifikasikan".
10. Kebijakan Tunjangan Transportasi: pilih tunjangan tetap pada cara hitung berbasis kehadiran: ditolak sebelum kirim.
11. Periksa pada 1440/1024/768/390 px: bagian, tabel, dan modal tidak meluap.
