# 09 — Rencana UAT

**Prasyarat:** migrasi 07 diterapkan di DEV, aplikasi versi ini terpasang, izin master farmasi diberikan, dan master farmasi diisi data tervalidasi (06).
**Status seluruh skenario (LOC-01..17, INV-01..12, RAC-01..17, MAP-01..06, PERM-01..02, TPL-01..02, CMP-01, regresi): NOT RUN.** Tidak ada skenario yang boleh ditandai PASS tanpa pengujian nyata.

## Lokasi Persediaan

| ID | Skenario | Hasil yang diharapkan |
| --- | --- | --- |
| UAT-LOC-01 | Tambah Gudang Farmasi (Tipe Gudang, Grup Farmasi) | Tersimpan; routing `General` |
| UAT-LOC-02 | Tambah Depo Rawat Inap (Depo, Farmasi) | Tersimpan; **tidak** otomatis `Pharmacy` |
| UAT-LOC-03 | Tambah Gudang Umum (Gudang, Umum) | Tersimpan; `IsPharmacyLocation = false` |
| UAT-LOC-04 | Kode duplikat (termasuk kode lokasi yang sudah dihapus) | Ditolak 409 |
| UAT-LOC-05 | Tipe atau Grup kosong | Tombol simpan nonaktif; backend menolak 400 |
| UAT-LOC-06 | Ubah lokasi existing | `Id` tetap; field operasional tidak berubah |
| UAT-LOC-07 | Klasifikasikan lokasi lama sesuai matriks 04 | Tidak lagi tampil "Belum diklasifikasikan"; saringan Belum diklasifikasikan berkurang |
| UAT-LOC-08 | Ubah Tipe/Grup/nama depo yang ber-routing `Pharmacy`/`Emergency` | `StorageLocationType` tetap; resep tetap dirutekan ke depo itu |
| UAT-LOC-09 | Buka saldo dan Kartu Stok lokasi yang diubah | Saldo dan riwayat utuh |
| UAT-LOC-10 | Atur routing lokasi baru lewat Konfigurasi Operasional | Setelah `Pharmacy`, depo menerima resep; sebelum itu tidak |
| UAT-LOC-11 | Ubah identitas lokasi melalui form Lokasi Persediaan | Routing existing tetap sama |
| UAT-LOC-12 | Ubah routing melalui Konfigurasi Operasional | Kode, nama, tipe, dan grup tidak berubah |
| UAT-LOC-13 | Kirim request perubahan nama melalui endpoint Konfigurasi Operasional (`PUT drug-storage-locations/{id}`) | Ditolak 400 `IDENTITY_READ_ONLY`; nama tidak berubah |
| UAT-LOC-14 | Kirim request perubahan routing melalui endpoint identitas (`PUT inventory-locations/{id}` + `storageLocationType`) | Routing tidak berubah |
| UAT-LOC-15 | Buka lokasi lama yang belum mempunyai `InventoryLocationType` | Tampil "Belum diklasifikasikan" |
| UAT-LOC-16 | Ubah konfigurasi operasional lokasi lama yang belum diklasifikasikan | Tersimpan tanpa memaksa klasifikasi; identitas tidak berubah. Bila Klinik/Unit Layanan diisi pada lokasi Grup Farmasi, periksa routing Rawat Jalan (05 §4) |

## Master Persediaan

| ID | Skenario | Hasil yang diharapkan |
| --- | --- | --- |
| UAT-INV-01 | Tambah obat dengan satu Generik | Detail menampilkan Generik (master) |
| UAT-INV-02 | Tambah obat kombinasi dengan beberapa Generik | Semua tampil; satu baris penghubung per pasangan |
| UAT-INV-03 | Pilih Produsen | Detail menampilkan Produsen (master); Supplier tidak berubah |
| UAT-INV-04 | Pilih Bentuk Sediaan | Tersimpan sebagai `DosageFormId` |
| UAT-INV-05 | LatinCode tampil setelah memilih Bentuk Sediaan | Nilai dari master, tidak diketik ulang |
| UAT-INV-06 | Pilih satu atau beberapa Rute | Tersimpan; tidak diturunkan dari bentuk sediaan |
| UAT-INV-07 | Kirim Generik/Rute kembar (lewat API) | Ditolak 400 |
| UAT-INV-08 | Pilih master nonaktif untuk data baru | Tidak tampil di pilihan; API menolak 400 |
| UAT-INV-09 | Ubah relasi pada obat existing (tambah/lepas Generik/Rute) | Yang dilepas di-soft-delete; riwayat tetap ada |
| UAT-INV-10 | Tambah barang umum tanpa field farmasi | Tersimpan tanpa error |
| UAT-INV-11 | Buka obat lama yang belum dipetakan | Teks lama tampil berlabel "(teks lama, belum terhubung master)" |
| UAT-INV-12 | Supplier obat | Tetap berfungsi seperti sebelumnya |

## Resep racikan

| ID | Skenario | Hasil yang diharapkan |
| --- | --- | --- |
| UAT-RAC-01 | Pilih instruksi dari Master Instruksi Peracikan | Teks tersisip ke kolom Instruksi Peracikan |
| UAT-RAC-02 | Teks berisi LatinCode dan nama instruksi | Format "m.f. — Misce fiat" (contoh), LatinCode tidak diubah |
| UAT-RAC-03 | Simpan resep racikan | Tersimpan |
| UAT-RAC-04 | Detail resep | Instruksi tampil |
| UAT-RAC-05 | Signa | Tidak berubah oleh pemilih |
| UAT-RAC-06 | Perhitungan dosis/racikan | Tidak berubah |
| UAT-RAC-07 | Dispensing | Berjalan seperti sebelumnya |
| UAT-RAC-08 | Tambah dua instruksi peracikan pada satu resep racikan | Kedua instruksi tersimpan sebagai relasi terstruktur |
| UAT-RAC-09 | Ubah urutan instruksi peracikan | Sequence tersimpan dan urutan tetap sama setelah reload |
| UAT-RAC-10 | Ubah nama master instruksi yang telah digunakan resep | Snapshot resep historis tidak berubah |
| UAT-RAC-11 | Nonaktifkan master instruksi | Tidak dapat dipilih pada resep baru, tetap terbaca pada resep lama (ditandai "master kini nonaktif") |
| UAT-RAC-12 | Hapus instruksi dari resep draft | Tersimpan tanpa mengubah dosis, Signa, dan instruksi lain |
| UAT-RAC-13 | Buka resep lama yang hanya mempunyai teks `CompoundingInstruction` | Teks tetap terbaca, berlabel "teks, belum terhubung master" |
| UAT-RAC-14 | Gunakan template resep racikan | Instruksi template diterapkan sebagai teks catatan; tidak ada relasi otomatis ke master nonaktif; pengguna dapat memilih instruksi master aktif |
| UAT-RAC-15 | Salin resep historis / buat template dari resep historis | Master dirujuk diverifikasi ulang saat dipilih kembali; snapshot resep sumber tidak berubah |
| UAT-RAC-16 | Ubah instruksi pada resep yang tidak boleh diedit | Ditolak sesuai lifecycle (`EnsureEditableAsync`) dan izin existing |
| UAT-RAC-17 | Simulasikan kegagalan penyimpanan salah satu instruksi (mis. Id master tidak valid lewat API) | Tidak ada penyimpanan resep secara sebagian |

## Tambahan FIN-19..24

| ID | Skenario | Hasil yang diharapkan |
| --- | --- | --- |
| UAT-PERM-01 | Pengguna dengan `DrugStorageLocation:Update` tanpa `ConfigureOperation` membuka daftar Lokasi | Tombol Konfigurasi Operasional tidak tampil; PUT lewat API ditolak 403 |
| UAT-PERM-02 | Pengguna dengan `ConfigureOperation` mengubah routing | Tersimpan; identitas tidak berubah |
| UAT-LOC-17 | Buat lokasi baru Grup Farmasi, isi Klinik di Konfigurasi Operasional tanpa mengaktifkan Boleh Dispensing | Resep Rawat Jalan klinik itu tidak dirutekan ke lokasi baru |
| UAT-TPL-01 | Simpan resep racikan berinstruksi sebagai template, lalu buka pratinjau template | Instruksi tampil berurutan |
| UAT-TPL-02 | Nonaktifkan salah satu master, terapkan template | Instruksi aktif terpasang dengan snapshot; yang nonaktif disebut di pesan |
| UAT-CMP-01 | Buka racikan berinstruksi terstruktur di aplikasi versi lama (atau baca kolom teks) | Teks memuat seluruh instruksi berurutan + catatan manual |

## Transisi dan pemetaan data

| ID | Skenario | Hasil yang diharapkan |
| --- | --- | --- |
| UAT-MAP-01 | Verifikasi primary key sebelum dan sesudah pemetaan | Tidak ada perubahan primary key |
| UAT-MAP-02 | Verifikasi saldo persediaan sebelum dan sesudah pemetaan metadata | Saldo tidak berubah |
| UAT-MAP-03 | Verifikasi riwayat transaksi | Seluruh data historis tetap tersedia |
| UAT-MAP-04 | Produk dengan teks generik yang belum dipetakan | Teks lama tetap terbaca; status pemetaan tercatat benar di matriks 04 |
| UAT-MAP-05 | Data yang belum memenuhi constraint final | Data unresolved teridentifikasi; constraint final belum diterapkan |
| UAT-MAP-06 | Barang umum | Tetap dapat dikelola tanpa referensi khusus obat |

## Regresi (setelah migrasi dan deploy yang disetujui)

Stok per lokasi; Kartu Stok; Stock Opname; Retur Persediaan; Transfer Persediaan; Resep Rawat Jalan; Resep Rawat Inap; Resep IGD; Routing Farmasi; Sumber stok Kamar Operasi; Optik; Permission (lima izin baru + `DrugStorageLocation`); Master Supplier; Master Satuan; Konversi Satuan; Hemodialisa (pemakaian obat); Billing obat.

## Checklist pengujian tujuh requirement awal analis

Prasyarat: build lulus, migrasi diterapkan di DEV, aplikasi versi ini terpasang, izin diberikan (lima master + `DrugStorageLocation:ConfigureOperation`), data master tervalidasi.

| Req | Requirement | Checklist | Status |
| --- | --- | --- | --- |
| A | Form Lokasi Persediaan 4 parameter (Kode, Nama, Tipe Gudang/Depo/Unit, Grup Farmasi/Umum) | [ ] Tambah lokasi 4 field → tersimpan · [ ] Kode duplikat ditolak · [ ] Field kosong ditolak · [ ] Lokasi lama tampil "Belum diklasifikasikan" + saringan · [ ] Ubah identitas tidak mengubah routing · [ ] Lokasi baru tidak menerima resep sebelum dikonfigurasi · [ ] Konfigurasi Operasional: identitas baca-saja, butuh izin `ConfigureOperation` · [ ] Saldo/Kartu Stok lokasi tetap | NOT RUN |
| B | Katalog berganti nama "Master Persediaan" | [ ] Menu, judul, breadcrumb "Master Persediaan" · [ ] Data obat lama tampil utuh · [ ] Barang umum tersimpan tanpa field farmasi · [ ] Produsen, Bentuk Sediaan (LatinCode tampil), Generik & Rute multi-pilih tersimpan dan tampil di detail · [ ] Teks lama berlabel "(teks lama…)" | NOT RUN |
| C | Master Generik | [ ] Tambah/ubah/aktif-nonaktif · [ ] Kode unik · [ ] Nonaktif tidak muncul di pilihan obat · [ ] Obat kombinasi dengan >1 generik | NOT RUN |
| D | Master Produsen | [ ] Tambah/ubah/aktif-nonaktif · [ ] Terpisah dari Supplier (Supplier tetap berfungsi) | NOT RUN |
| E | Master Bentuk Sediaan dengan LatinCode wajib | [ ] LatinCode kosong ditolak · [ ] LatinCode tersimpan persis (huruf/titik) · [ ] LatinCode tampil otomatis di form obat | NOT RUN |
| F | Master Instruksi Peracikan | [ ] Tambah/ubah/aktif-nonaktif · [ ] Pilih beberapa instruksi + urutan di resep racikan, tersimpan setelah reload · [ ] Instruksi sama tidak bisa dipilih dua kali · [ ] Ubah nama master → resep lama tetap snapshot · [ ] Nonaktif → tidak bisa dipilih, resep lama tetap terbaca · [ ] Kolom teks memuat instruksi + catatan (aplikasi lama) · [ ] Template: pratinjau instruksi, instruksi nonaktif dilaporkan saat diterapkan · [ ] Signa, dosis, dispensing tidak berubah | NOT RUN |
| G | Master Rute Pemberian | [ ] Tambah/ubah/aktif-nonaktif · [ ] Obat dengan >1 rute · [ ] Rute tidak diturunkan dari bentuk sediaan | NOT RUN |

Regresi wajib bersama checklist ini: resep Rawat Jalan/Rawat Inap/IGD (routing depo), Stock Opname, transfer, retur, Kamar Operasi, Optik, billing obat.
