# Frontend Roadmap — Modul Radiologi

| Field | Value |
|---|---|
| Roadmap ID | `RAD-RM-FE-001` |
| Revision | `10` — 2026-12-03: kolom *Keadaan* kartu `FE-RAD-09`, `10`, `14`, `16`, `17`, `18` dirapikan ke *Selesai*, sesuai bagian 0.1. Sebelumnya `9` — uji layar data dan akun sungguhan (`RAD-EVD-002`): enam batas verifikasi ditutup, lima cacat diperbaiki, 2026-10-15. Sebelumnya `8` — `FE-RAD-18` dibuka dan dibangun: laporan operasional, Tarif Tindakan, Template Hasil, Ubah Pemeriksaan, Cetak Film, 2026-10-15. Sebelumnya `6` — `RAD-DEC-021`/`022` (ikut v1): `FE-RAD-17` selesai, `FE-RAD-15` ditutup, menu dan tab v1 bertanda, 2026-10-15. Sebelumnya `5` — `FE-RAD-16` (Beranda) selesai; `FE-RAD-15` tertahan keputusan, 2026-10-15. Sebelumnya `4` — paritas v1 (`RAD-EVD-001`): `FE-RAD-14`..`FE-RAD-17` dibuka, `FE-RAD-14` selesai, 2026-10-15. Sebelumnya `3` — sisa `FE-RAD-09` selesai, 2026-10-14 |
| Status | `approved` |
| Blueprint | `RAD-BP-001` revision 9, status `approved` |
| Frontend SHA baseline | `f66ed1885` |
| Kontrak terkunci | `RAD-ARCH-FE-001`, `RAD-API-001`, `RAD-STATE-001`, `RAD-VAL-001`, `RAD-PERM-001` — seluruhnya `approved` 2026-09-10 |
| Owner | Yoga Aji Pratama |
| `approved_by` / `approved_at` | Yoga Aji Pratama, 2026-09-10 |
| Tanggal | 2026-09-10 |

> **Keadaan awal.** Frontend Radiologi **belum ada sama sekali** (`RAD-CAP-029`). Tidak ada satu
> pun halaman, service, atau state yang memanggil endpoint radiologi. Seluruhnya dibangun dari
> nol, mengikuti pola modul Laboratorium yang sudah terbukti berjalan.

> **Batas dokumen ini.** Roadmap bukan izin menulis kode. Setiap task memerlukan wewenang
> `FRONTEND MODE` tersendiri saat dikerjakan.

> **Tambahan 2026-09-11 — `RAD-CONF-001`.** PRD eksternal versi 1.0 diperiksa terhadap modul
> terbangun, dan empat penghambat frontend sudah dibereskan di backend: konteks pasien ikut pada
> setiap balasan pesanan, pesanan punya `OrderNumber`, `GET /rad-orders` menerima 19 parameter
> penyaring, dan rincian pesanan memuat konfirmator beserta waktunya. Akibatnya layar daftar
> pasien **tidak boleh lagi** memanggil registrasi sekali per baris, dan penyaringan **tidak
> boleh** dikerjakan di browser. Sisa ketidaksesuaian terhadap PRD beserta tujuh pertanyaan
> keputusan ada pada `05-prd-conformance-gap.md`; sampai keputusannya turun, roadmap ini tidak
> berubah.

---

## 0. Ringkasan Task Frontend dan Status — per 2026-10-14

> **Mulai baca status dari sini.** Status diambil dari laporan di
> [`task/report/frontend/`](../task/report/frontend/) lalu dicocokkan dengan source backend branch
> `yoga` dan frontend branch `YogaV2` per 2026-10-14. Rincian tiap task tetap ada pada blok task
> dan laporannya.

**Arti status:**

| Status | Arti |
|---|---|
| **Selesai** | Kode selesai dan DoD terbukti |
| **Selesai — batas verifikasi** | Kode dan uji unit selesai. Satu butir pembuktian di layar masih menunggu data atau akun. Kodenya tidak perlu disentuh lagi |
| **Selesai sebagian — tertahan backend** | Bagian yang punya endpoint selesai. Sisa DoD menunggu endpoint yang belum ada |

### 0.1 Angka pokok

| Golongan | Jumlah | Task |
|---|---:|---|
| Nomor task frontend | **18** | `FE-RAD-01`..`FE-RAD-13` dari roadmap (13), `FE-RAD-14`..`FE-RAD-17` dari paritas v1 `RAD-EVD-001` (4), `FE-RAD-18` dari fitur bertanda `RAD-DEC-022` (1) |
| **Selesai** | **18** | Seluruhnya, termasuk `FE-RAD-15` (ditutup — lihat bagian 5c). Batas verifikasi enam task ditutup 2026-10-15 oleh uji layar data sungguhan `RAD-EVD-002` |
| Selesai — batas verifikasi | **0** | — |
| **Siap dikerjakan** | **0** | — |

18 + 0 = **18**. Fitur v1 yang belum ada di V2 dipasang dengan penanda "Fitur belum tersedia" (`RAD-DEC-022`):
sejak 2026-10-15 tinggal Setup → Kategori dan Parameter, tab Pasien Luar, Foto PACS, AI — daftarnya di
`rad-pending-feature-constants.jsx`. Laporan/Pemeriksaan, Tarif Tindakan, Template Hasil, Ubah Pemeriksaan, dan
Cetak Film dicabut dari daftar itu — dibangun `FE-RAD-18`. **Unggah Gambar dicabut dari daftar itu 2026-10-15** — dibangun (`BE-RAD-22`,
panel Gambar Radiologi). Uji layar dengan data devYoga (peran Radiografer disimulasikan) 17/17 — `FE-RAD-17` 6.1.

### 0.2 Seluruh task menurut gelombang

| Task | Judul | Gelombang | Status | Catatan |
|---|---|---|---|---|
| `FE-RAD-01` | Fondasi modul | `MVP-1` | **Selesai** | Halaman dan menu yang sengaja ditunda ikut dibuat `FE-RAD-02` — [laporan](../task/report/frontend/FE-RAD-01.md) |
| `FE-RAD-02` | Layar kelola alat pencitraan | `MVP-1` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-02.md) |
| `FE-RAD-03` | Layar kelola butir keselamatan | `MVP-1` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-03.md) |
| `FE-RAD-04` | Layar aturan keselamatan dan papan kesiapan alat | `MVP-1` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-04.md) |
| `FE-RAD-05` | Buat pesanan radiologi | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-05.md) |
| `FE-RAD-06` | Antrian pesanan masuk | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-06.md) |
| `FE-RAD-07` | Daftar kerja per alat | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-07.md) |
| `FE-RAD-08` | Verifikasi pasien dan gerbang keselamatan | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-08.md) |
| `FE-RAD-09` | Pengambilan citra, mutu, dan bahan terpakai | `MVP-3` | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). Empat transisi disambungkan ke `BE-RAD-17` 2026-10-14; API tiruan 24/24; **tahan–lanjutkan–batal terhadap backend sungguhan 11/11**. Tersisa *Tandai Perlu Diulang* sungguhan — butuh aturan keselamatan `Active` — [laporan](../task/report/frontend/FE-RAD-09.md) bagian 11 |
| `FE-RAD-10` | Daftar bacaan menunggu dan penulisan draf | `MVP-3` | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). Celah backend ditutup `BE-RAD-16`: bacaan `Pending` kini lahir saat mutu citra diterima, sehingga penyaring *Menunggu Draf* pada daftar bacaan punya data. Belum diamati di layar — [laporan](../task/report/frontend/FE-RAD-10.md) |
| `FE-RAD-11` | Pengesahan dan perilisan bacaan | `MVP-3` | **Selesai** | Penghalang yang disebut laporannya ternyata sudah tertutup sejak 2026-09-11 (`BE-RAD-16` bagian 1.1) — [laporan](../task/report/frontend/FE-RAD-11.md) |
| `FE-RAD-12` | Koreksi berversi dan riwayat versi | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-12.md) |
| `FE-RAD-13` | Hasil bacaan di rekam medis | `MVP-4` | **Selesai** | [laporan](../task/report/frontend/FE-RAD-13.md) |
| `FE-RAD-14` | Menu v1, Daftar Pasien Radiologi, dan Riwayat Pemeriksaan | paritas v1, bagian 5c | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). Layar terhadap API tiruan 31/31; 17 uji unit baru. Terhadap backend sungguhan menunggu migration `BE-RAD-18` — [laporan](../task/report/frontend/FE-RAD-14.md) |
| `FE-RAD-15` | Riwayat Pemeriksaan — Rekap Billing per pasien | paritas v1, bagian 5c | **Selesai — ditutup** | Rekap Billing v1 halaman yatim (tak ada tautan dari alur hidup) — tidak dibangun. Tarif tampil lewat Rincian Pasien `FE-RAD-17`; aksi Riwayat v1 (Detail, Cetak Hasil) dikerjakan `FE-RAD-17` |
| `FE-RAD-16` | Beranda Radiologi | paritas v1, bagian 5c | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). API tiruan; 7 uji unit baru. Terhadap devYoga menunggu migration `BE-RAD-18` — [laporan](../task/report/frontend/FE-RAD-16.md) |
| `FE-RAD-17` | Detail Pasien Radiologi, Print Hasil/Label, Rincian Pasien | paritas v1, bagian 5c | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). Ikut v1 (`RAD-DEC-021`): Konfirmasi membuka Detail; Petugas/Dokter Pemeriksa; Kirim Hasil `wa.me`; cetak tiga dokumen; aksi Riwayat; menu dan tab bertanda. API tiruan 63/63 — [laporan](../task/report/frontend/FE-RAD-17.md) |
| `FE-RAD-18` | Laporan operasional, Tarif Tindakan, Template Hasil, Ubah Pemeriksaan, Cetak Film | fitur bertanda, bagian 5c | **Selesai** | Ditutup 2026-10-15 oleh uji akun sungguhan [`RAD-EVD-002`](../evidence/2026-10-15-uji-layar-data-sungguhan.md). Lima halaman laporan + dua Setup; Detail Pasien tanpa penanda Cetak Film/Ubah Pemeriksaan; pemilih template di draf. API tiruan 86/86; uji unit Radiologi 217/217. Terhadap devYoga menunggu migration — [laporan](../task/report/frontend/FE-RAD-18.md) |

### 0.3 Yang masih terbuka

- **Batas verifikasi `FE-RAD-09`** tinggal *Tandai Perlu Diulang* sungguhan; terbuka begitu ada aturan keselamatan
  `Active` sehingga study dapat diambil citranya lalu ditolak mutunya.
- **Batas verifikasi `FE-RAD-10`** dapat ditutup tanpa mengubah kode: terima mutu satu study di dev,
  lalu pastikan bacaannya muncul pada daftar dengan status *Menunggu Draf*. ~~Komentar usang di
  `rad-report-constants.jsx`~~ — diperbaiki 2026-10-15.
- **Pemakaian sungguhan** seluruh alur tetap menunggu aturan keselamatan aktif (`DEC-RAD-005`,
  `RAD-OPEN-012`), izin dokter radiolog, dan katalog pemeriksaan — bukan pekerjaan frontend; daftar lengkapnya
  di roadmap backend bagian 0.3.
- Per 2026-10-15 **tidak ada pekerjaan kode frontend Radiologi yang terbuka**.

---

## 1. Ringkasan

13 task frontend. Setiap task menghasilkan layar yang dapat dipakai orang, bukan potongan
lapisan.

| Gelombang | Task | Epic | Hasil yang dapat dipakai |
|---|---|---|---|
| `MVP-1` | `FE-RAD-01` s/d `FE-RAD-04` | `EPIC RAD-06` | Admin dapat mendaftarkan alat dan mengesahkan aturan keselamatan |
| `MVP-3` | `FE-RAD-05` s/d `FE-RAD-12` | `EPIC RAD-05`, `RAD-02`, `RAD-03` | Satu pasien dapat berjalan dari pesanan sampai hasil dirilis |
| `MVP-4` | `FE-RAD-13` | `EPIC RAD-04`, `RAD-07` | Dokter membaca hasil dari rekam medis; radiografer memakai daftar kerja |

**Paralel dengan backend diizinkan** karena seluruh contract version sudah `approved` dan
hash-nya terkunci pada `blueprint-manifest.md` revision 9.

---

## 2. Kewenangan UI

Sebagian besar keputusan tampilan berstatus `DEV_DISCRETION`, karena **tidak ada brief UI yang
disetujui** untuk Radiologi. Syaratnya mengikuti pola Laboratorium dan design token project.

Yang **bukan** `DEV_DISCRETION` adalah sembilan ketentuan mengikat pada `RAD-ARCH-FE-001`
bagian 5. Setiap task di bawah menyebut ketentuan mana yang berlaku padanya.

---

## 3. Gelombang `MVP-1` — Pengelolaan Data Induk

### `FE-RAD-01` — Fondasi modul

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-06` |
| Contract | `RAD-API-001`, `RAD-ARCH-FE-001` bagian 2 |
| Yang dikerjakan | Service Axios, Redux slice, konstanta, dan kerangka route mengikuti pola `laboratory-management`. Belum ada layar berisi |
| Acceptance criteria | Pemanggilan endpoint radiologi berhasil lewat service; penanganan galat mengikuti pola yang ada |
| Test | Unit service dan slice |
| Dependency | `BE-RAD-03` tersedia di lingkungan pengembangan |
| Risiko | Rendah. **Jangan** membuat Axios instance baru atau abstraksi generik |
| Owner | Frontend |
| Definition of Done | Struktur folder sesuai pola Laboratorium; tidak ada base component baru |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-01.md`. Sembilan berkas baru, dua diubah; 9 test baru lulus, 753 test repository lulus, lint bersih. Berkas `page.jsx` dan entri menu sengaja menyusul bersama `FE-RAD-02` |

### `FE-RAD-02` — Layar kelola alat pencitraan

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-06` |
| Requirement | `FR-RAD-051` |
| Contract | `RAD-API-001` grup *Master Data / Rad Modality*; `RAD-VAL-001` bagian 3 |
| Acceptance criteria | AC-5 |
| Test | `UAT-12` — menonaktifkan alat yang masih dipakai ditolak beserta pesannya |
| Dependency | `FE-RAD-01`, `BE-RAD-04` |
| Ketentuan mengikat | — |
| Risiko | Rendah |
| Owner | Frontend |
| Definition of Done | Alat baru dapat didaftarkan lewat layar, tanpa menyentuh database |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-02.md`. 13 berkas baru, 2 diubah; 13 test baru lulus, 766 test repository lulus, lint 0 error. Layar ditempatkan di `master-data/rad-modalities` mengikuti preseden master data Laboratorium — alasannya pada laporan bagian 1. Verifikasi manual `UAT-12` `NOT FEASIBLE`: belum ada satu pun aturan keselamatan `Active` untuk memicu penolakan `409` |

### `FE-RAD-03` — Layar kelola butir keselamatan

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-06` |
| Contract | `RAD-API-001` grup *Master Data / Rad Safety Requirement* |
| Acceptance criteria | Turunan AC-5 |
| Test | Butir yang masih dipakai tidak dapat dinonaktifkan |
| Dependency | `FE-RAD-01`, `BE-RAD-05` |
| Risiko | Rendah |
| Owner | Frontend |
| Definition of Done | Butir keselamatan dapat dikelola lewat layar |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-03.md`. 13 berkas baru, 2 diubah; 13 test baru lulus, 779 test repository lulus, lint 0 error. **Delta kontrak dicatat:** balasan daftar backend tidak memuat `sortOrder` maupun penanda pemakaian, sehingga kolomnya sengaja tidak dibuat — pemakaian dilayani lewat penyaring dan peringatan pada formulir ubah. Verifikasi manual jalur penolakan `NOT FEASIBLE`: belum ada aturan keselamatan `Active` |

### `FE-RAD-04` — Layar aturan keselamatan dan papan kesiapan alat

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-06` |
| Requirement | `FR-RAD-050` |
| Decision | `RAD-DEC-005` |
| Contract | `RAD-API-001` grup *Master Data / Rad Safety Rule*; `RAD-STATE-001` bagian 5 |
| Yang dikerjakan | Susun draf, ajukan pengesahan, sahkan, tolak, nonaktifkan. **Papan kesiapan alat** dari `GET /coverage` |
| Acceptance criteria | AC-17 |
| Test | `UAT-03` — admin mengesahkan aturannya sendiri ditolak; peringatan alat tanpa aturan aktif tampil |
| Dependency | `FE-RAD-01`, `BE-RAD-03` |
| **Ketentuan mengikat** | Bagian 5 butir 5 — layar **wajib** menampilkan peringatan untuk setiap alat tanpa aturan aktif |
| Risiko | Sedang. Tanpa peringatan itu, ketiadaan aturan baru diketahui saat pasien sudah di depan alat |
| Owner | Frontend |
| Definition of Done | Peringatan tampil; tombol Sahkan tidak muncul bagi yang tidak berwenang |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-04.md`. 13 berkas baru, 2 diubah; 18 test baru lulus, 797 test repository lulus, lint 0 error. Ketentuan mengikat bagian 5 butir 5 dipenuhi dengan **empat** keadaan papan kesiapan — gagal, belum pernah dimuat, ada yang belum tercakup, dan seluruhnya tercakup — supaya papan kosong tidak pernah terbaca "semua alat aman". Verifikasi manual `UAT-03` `NOT FEASIBLE`: tidak ada akun pemegang `RadSafetyRule : Approve` karena penanggung jawab klinis belum ditunjuk (`RAD-OPEN-001`) |

> **Gelombang `MVP-1` selesai 2026-09-11.** Keempat task `FE-RAD-01` sampai `FE-RAD-04`
> terlaporkan. Yang menahan modul dipakai sekarang **bukan lagi frontend**: layar pengesahan
> sudah siap, tetapi belum ada orang yang berwenang menekan Sahkan — `RAD-OPEN-001` dan
> `DEC-RAD-005` masih terbuka.

---

## 4. Gelombang `MVP-3` — Alur Pemeriksaan dan Hasil Bacaan

### `FE-RAD-05` — Buat pesanan radiologi

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-05`, `RAD-07` |
| Requirement | `FR-RAD-042`, `FR-RAD-064` |
| Decision | `RAD-DEC-013` |
| Contract | `RAD-API-001` grup *Rad Order* |
| Yang dikerjakan | Layar dokter memesan pemeriksaan, termasuk **penanda cito** |
| Acceptance criteria | AC-42 |
| Test | Tombol Simpan ditekan dua kali hanya menghasilkan satu pesanan |
| Dependency | `FE-RAD-01`, `BE-RAD-12` |
| **Ketentuan mengikat** | Bagian 9 — pencegahan kiriman ganda |
| Risiko | Rendah |
| Owner | Frontend |
| Definition of Done | Pesanan terkirim sekali; penanda cito tersimpan |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-05.md`. 6 berkas baru, **nol berkas bersama disentuh**; 8 test baru lulus, 805 test repository lulus, lint 0 error. Ketentuan mengikat bagian 9 dipenuhi dengan **dua** penjaga: tombol dinonaktifkan, plus ref penjaga sinkron — `actionLoading` baru benar setelah render berikutnya, sehingga dua klik berdekatan masih sempat lolos tanpa penjaga kedua. Daftar pemeriksaan disaring `isRadiology=true` agar pesanan radiologi tidak dapat dibuat untuk tindakan laboratorium. Verifikasi manual `NOT FEASIBLE`: menuntut kunjungan aktif dan sesi dokter |

### `FE-RAD-06` — Antrian pesanan masuk

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-05` |
| Contract | `RAD-API-001` grup *Rad Order*; `RAD-STATE-001` bagian 1 |
| Yang dikerjakan | Layar petugas pendaftaran radiologi: terima, jadwalkan, tolak, batalkan |
| Acceptance criteria | Transisi sesuai `RAD-STATE-001` bagian 1 |
| Test | Tindakan yang tidak sah tidak ditawarkan di layar |
| Dependency | `FE-RAD-01` |
| Risiko | Rendah |
| Owner | Frontend |
| Definition of Done | Seluruh transisi sah dapat dijalankan dari layar |
| **Keadaan** | **Selesai 2026-09-11** — laporan `task/report/frontend/FE-RAD-06.md`. 6 berkas baru, 2 diubah; 15 test baru lulus, 820 test repository lulus, lint 0 error. Grup menu **Radiologi** lahir di sini. **Dua delta kontrak–backend ditemukan**, satu di antaranya cacat: `HoldAsync` menerima status terminal sehingga `StatusBeforeHold` dapat menyimpan `Completed`, dan `Lanjutkan` mengembalikan pesanan ke status terminal lewat pintu samping. Layar sengaja lebih ketat; **jalur API belum diperbaiki dan perlu keputusan pemilik modul** |

### `FE-RAD-07` — Daftar kerja per alat

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-07` |
| Requirement | `FR-RAD-060`, `FR-RAD-062`, `FR-RAD-063` |
| Decision | `RAD-DEC-012`, `RAD-DEC-013` |
| Contract | `RAD-API-001` endpoint `GET /worklist` |
| Yang dikerjakan | Layar radiografer memilih alat lalu melihat pekerjaan hari itu |
| Acceptance criteria | AC-36, **AC-39**, AC-40 — **diperbaiki 2026-09-14**. Tertulis `AC-38` sejak revision 1, padahal `testing/acceptance-test-matrix.md` tidak pernah memuat nomor itu; yang dimaksud `AC-39` (pesanan cito di urutan pertama), yang isinya persis `UAT-13` |
| Test | `UAT-13` — pesanan cito di urutan pertama; `UAT-14` — daftar kerja tanpa memilih alat ditolak |
| Dependency | `FE-RAD-01`, `BE-RAD-13` |
| **Ketentuan mengikat** | Bagian 5 butir 9 — penanda cito wajib terlihat tanpa membuka rincian, dan pesanan cito wajib di urutan atas |
| Risiko | Sedang. Cito yang tenggelam di tengah daftar sama saja dengan tidak ditandai |
| Owner | Frontend |
| Definition of Done | Petugas dapat berpindah antar daftar alat tanpa berganti halaman |
| **Keadaan** | **Selesai 2026-09-14** — laporan `task/report/frontend/FE-RAD-07.md`. 6 berkas baru, 2 diubah; 9 test baru lulus, 829 test repository lulus, lint 0 error. Ketentuan mengikat bagian 5 butir 9 dipenuhi dengan **tidak mengurutkan** — urutan cito berasal dari server, dan layar hanya memeriksa bahwa urutan itu masih utuh lalu memperingatkan bila rusak. **Temuan:** balasan daftar kerja tidak memuat identitas pasien, sehingga layar ini belum cukup untuk memanggil pasien — perlu keputusan pemilik modul |

### `FE-RAD-08` — Verifikasi pasien dan gerbang keselamatan

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-05` |
| Requirement | `FR-RAD-040` |
| Decision | `RAD-DEC-002` |
| Contract | `RAD-API-001` grup *Rad Study*; `RAD-VAL-001` bagian 4 |
| Yang dikerjakan | Layar verifikasi identitas; isian butir keselamatan yang **mengikuti alat** |
| Acceptance criteria | AC-6 |
| Test | `UAT-10` — butir MRI dan CT-Scan berbeda; `UAT-02` — alat tanpa aturan aktif ditolak beserta pesannya |
| Dependency | `FE-RAD-01`, `BE-RAD-06` |
| **Ketentuan mengikat** | Bagian 10 — isian wajib dapat dioperasikan dengan papan ketik, karena radiografer sering memakai sarung tangan |
| Risiko | **Menyentuh keselamatan pasien.** Butir yang ditampilkan wajib berasal dari master, **jangan** ditanam di frontend |
| Owner | Frontend |
| Definition of Done | Butir mengikuti alat; pesan penolakan menyebut butir yang menahan |
| **Keadaan** | **Selesai 2026-09-14** — laporan `task/report/frontend/FE-RAD-08.md`. 6 berkas baru, 4 diubah; 14 test baru lulus, 843 test repository lulus, lint 0 error. Definition of Done dipenuhi dengan membaca butir dari **`study.safetyChecks`**, bukan dari katalog `GET /safety-requirements` — katalog memuat butir seluruh rumah sakit dan akan menampilkan butir MRI pada CT-Scan. **Dua temuan:** kontrak `RAD-VAL-001` bagian 4 menyebut `409` sedangkan jalur API menjawab `422`; dan study dapat **terkunci permanen** ketika aturan keselamatan berubah setelah study dibuat — keduanya perlu keputusan pemilik modul |

### `FE-RAD-09` — Pengambilan citra, mutu, dan bahan terpakai

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-05` |
| Requirement | `FR-RAD-041` |
| Contract | `RAD-API-001` grup *Rad Study*; `RAD-STATE-001` bagian 2 |
| Yang dikerjakan | Mulai, selesai, hentikan acquisition; nilai mutu; catat bahan terpakai; tampilkan penanda pengulangan |
| Acceptance criteria | AC-41 |
| Test | Penanda "Pengulangan dari study ke-1" beserta sebabnya terlihat di daftar study |
| Dependency | `FE-RAD-08` |
| **Ketentuan mengikat** | Bagian 5 butir 7 — penanda pengulangan wajib terlihat |
| Risiko | Sedang. Petugas perlu tahu pasien sudah pernah disinari sebelumnya |
| Owner | Frontend |
| Definition of Done | Seluruh transisi study dapat dijalankan; penilaian mutu tidak dapat dikirim ganda |
| **Keadaan** | **Selesai** (batas verifikasi ditutup 2026-10-15 oleh uji akun sungguhan `RAD-EVD-002`, revisi 9; bagian 0.1). Catatan semula: **Selesai sebagian 2026-09-14** — laporan `task/report/frontend/FE-RAD-09.md`. 4 berkas baru, 4 diubah; 16 test baru lulus, 859 test repository lulus, lint 0 error. Ketentuan mengikat bagian 5 butir 7 dipenuhi dengan penanda yang **tidak pernah disembunyikan** — muncul selama `repeatOfStudyId` terisi, walaupun nomor urut study asalnya tidak dapat disebut. Layar tumbuh di route `FE-RAD-08`, bukan route baru. **Definition of Done tertahan:** empat transisi pada `RAD-STATE-001` bagian 2 — Tahan, Lanjutkan, Batalkan, dan Tandai Perlu Diulang — **tidak punya endpoint**, dan `RepeatRequired` tidak pernah ditulis di mana pun. **Temuan kedua:** `GET /rad-studies/filters/metadata` tidak menerbitkan `RadAbortCause`, `RadRepeatCause`, maupun `RadConsumptionItemType`, sehingga ketiganya terpaksa disalin ke frontend. Keduanya perlu keputusan pemilik modul |

### `FE-RAD-10` — Daftar bacaan menunggu dan penulisan draf

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-02` |
| Requirement | `FR-RAD-010` |
| Contract | `RAD-API-001` grup *Rad Report*; `RAD-VAL-001` bagian 1 |
| Yang dikerjakan | Daftar study layak yang belum dibaca; layar tulis dan ubah draf |
| Acceptance criteria | Kesimpulan wajib diisi; draf hanya dapat diubah penulisnya |
| Test | Menyimpan draf tanpa kesimpulan ditolak beserta pesannya |
| Dependency | `FE-RAD-01`, `BE-RAD-09` |
| **Ketentuan mengikat** | Bagian 5 butir 6 — isi bacaan **tidak boleh** disimpan di penyimpanan browser |
| Risiko | Sedang. Data medis |
| Owner | Frontend |
| Definition of Done | Tidak ada isi bacaan tersisa di penyimpanan browser setelah halaman ditutup |
| **Keadaan** | **Selesai** (batas verifikasi ditutup 2026-10-15 oleh uji akun sungguhan `RAD-EVD-002`, revisi 9; bagian 0.1). Catatan semula: **Selesai sebagian 2026-09-14** — laporan `task/report/frontend/FE-RAD-10.md`. 11 berkas baru, 4 diubah; 17 test baru lulus, 876 test repository lulus, lint 0 error. Ketentuan mengikat bagian 5 butir 6 dipenuhi dan **dibuktikan lewat lima uji penjaga yang membaca source**, dan penjaganya sendiri diuji dengan melanggarnya lalu dikembalikan. Ditemukan pula **dua** `BaseTextField` di repository — yang di `base-text-field.jsx` punya prop `persist` yang menulis ke `sessionStorage`; layar bacaan dijaga agar tidak memakainya. **Separuh deliverable tertahan:** `EnsurePendingReportAsync` **tidak punya satu pun pemanggil**, sehingga bacaan berstatus `Pending` tidak pernah ada, `GET /rad-reports?reportStatus=Pending` selalu kosong, rekap `MenungguDraf` selalu nol, dan "daftar study layak yang **belum** dibaca" tidak punya sumber data. Ini penghalang `BE-RAD-08` yang masih terbuka. Layar menyatakan keterbatasannya apa adanya; jalan menulis bacaan disediakan dari konsol study. Perlu keputusan pemilik modul |

### `FE-RAD-11` — Pengesahan dan perilisan bacaan

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-02` |
| Requirement | `FR-RAD-011`, `FR-RAD-012` |
| Decision | `RAD-DEC-003`, `RAD-DEC-015` |
| Contract | `RAD-STATE-001` bagian 3; `RAD-PERM-001` bagian 5.1 |
| Yang dikerjakan | Tombol Sahkan dan Rilis; penyembunyian tombol sesuai kewenangan |
| Acceptance criteria | AC-1, AC-2 |
| Test | `UAT-04` radiolog mengesahkan sendiri berhasil; `UAT-05` residen mengesahkan sendiri ditolak; `UAT-11` dua radiolog bersamaan |
| Dependency | `FE-RAD-10`, `BE-RAD-08` |
| **Ketentuan mengikat** | Bagian 5 butir 1 — tombol Sahkan wajib disembunyikan atau dinonaktifkan bagi penulis draf yang bukan radiolog |
| Risiko | **Inti keselamatan.** Penyembunyian tombol hanya membantu; penolakan sebenarnya tetap di backend |
| Owner | Frontend |
| Definition of Done | Tombol tersembunyi bagi yang tidak berwenang; pesan `409` konkurensi ditangani |
| **Keadaan** | **Selesai 2026-09-14** — laporan `task/report/frontend/FE-RAD-11.md`. 1 berkas baru, 5 diubah; 14 test baru lulus, 890 test repository lulus, lint 0 error tanpa warning baru. Ketentuan mengikat bagian 5 butir 1 dipenuhi **tanpa menyentuh daftar kewenangan** — `usePermission` sengaja mengembalikan `allowed` benar selama daftarnya belum diketahui, sehingga menggantungkan aturan pengesahan sendiri padanya akan membuat tombol Sahkan sempat tampil justru saat dilarang; yang dipakai adalah `authorUserId` dan `authorRoleSnapshot` yang sudah terbawa balasan. `UAT-11` ternyata diselesaikan kunci penasihat Postgres `pg_advisory_xact_lock`, bukan galat konkurensi: permintaan kedua menunggu lalu ditolak `409 RAD_INVALID_TRANSITION`. **Temuan yang menentukan:** `RadReport : ActAsRadiologist` **tidak dapat diberikan kepada peran mana pun** karena `AccessMenuSeeder` hanya menyemai pasangan yang menempel pada endpoint sedangkan penanda ini sengaja tanpa endpoint — akibatnya Sahkan, Rilis, dan penulisan draf sebagai radiolog **pasti ditolak untuk setiap akun**. Layar menyatakannya sebagai persoalan konfigurasi, bukan menyembunyikannya. Penghalang `BE-RAD-08`/`BE-RAD-09` yang masih terbuka; perlu keputusan pemilik modul |

### `FE-RAD-12` — Koreksi berversi dan riwayat versi

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-03` |
| Requirement | `FR-RAD-020`, `FR-RAD-021` |
| Contract | `RAD-API-001` endpoint `/amendments` dan `/versions` |
| Yang dikerjakan | Layar tulis koreksi; tampilan riwayat versi beserta alasan koreksinya |
| Acceptance criteria | AC-18 |
| Test | `UAT-06` versi 1 masih dapat dibuka dan isinya tidak berubah; `UAT-07` mengubah versi rilis ditolak |
| Dependency | `FE-RAD-11`, `BE-RAD-10` |
| **Ketentuan mengikat** | Bagian 5 butir 8 — alasan koreksi wajib ditampilkan bersama versi bacaan |
| Risiko | Sedang. Pembaca harus tahu mengapa hasilnya berubah |
| Owner | Frontend |
| Definition of Done | Riwayat versi terbaca; cara menampilkannya `DEV_DISCRETION` |
| **Keadaan** | **Selesai 2026-09-14** — laporan `task/report/frontend/FE-RAD-12.md`. 2 berkas baru, 6 diubah; 14 test baru lulus, 904 test repository lulus, lint 0 error tanpa warning baru. Ketentuan mengikat bagian 5 butir 8 dipenuhi dengan alasan koreksi yang **diberi ruang sendiri** tepat di bawah nomor versinya, dan koreksi yang tidak membawa alasan **dinyatakan sebagai kejanggalan** alih-alih ruang kosong. `UAT-06` dipenuhi dengan membaca `currentVersionNumber`, **bukan nomor versi tertinggi** — `CreateAmendmentAsync` sengaja tidak menaikkannya, sehingga selama koreksi disusun versi berlaku dan versi kerja berbeda, dan layar yang menandai "terbaru" sebagai "berlaku" akan menampilkan draf yang belum diperiksa siapa pun. Isi tiap versi disembunyikan lebih dulu karena `GET /{id}/versions` mengirim isi lengkap seluruh versi sekaligus; berkasnya ditambahkan ke penjaga penyimpanan sehingga kini delapan berkas bacaan dijaga. **Satu jebakan ditemukan dan diperbaiki:** `authorRole` koreksi perlu ruas tersendiri — memakai ulang milik draf pertama membuat setiap koreksi ditolak `RAD_AUTHOR_ROLE_REQUIRED`. **Tidak dapat dicapai siapa pun** selama `ActAsRadiologist` belum dapat diberikan: tanpa pengesahan tidak ada perilisan, dan tanpa perilisan tidak ada yang dapat dikoreksi |

---

## 5. Gelombang `MVP-4` — Penyajian ke Rekam Medis

### `FE-RAD-13` — Hasil bacaan di rekam medis

| Field | Isi |
|---|---|
| Epic | `EPIC RAD-04` |
| Requirement | `FR-RAD-030`, `FR-RAD-031`, `FR-RAD-032` |
| Decision | `RAD-DEC-006` |
| Contract | `RAD-INT-001` bagian 2; `RAD-API-001` endpoint `GET /by-encounter` |
| Yang dikerjakan | Penyajian hasil bacaan pada rekam medis dan CPPT, **dibaca langsung** tanpa salinan |
| Acceptance criteria | AC-19, AC-20 |
| Test | `UAT-08` gangguan menampilkan pesan, bukan daftar kosong; `UAT-09` koreksi langsung terlihat |
| Dependency | `FE-RAD-12`, `BE-RAD-11` |
| **Ketentuan mengikat** | Bagian 5 butir 2, 3, dan 4 — draf tidak tampil ke dokter pengirim; versi yang tampil wajib versi berlaku; gangguan wajib dibedakan dari kekosongan |
| Risiko | **Tertinggi di roadmap frontend.** Daftar kosong terbaca "pasien tidak punya pemeriksaan" — kesimpulan salah yang berbahaya |
| Owner | Frontend |
| Definition of Done | Dua keadaan dibedakan dengan pesan berbeda; tidak ada penyimpanan sementara isi bacaan |
| **Keadaan** | **Selesai 2026-09-14** — laporan `task/report/frontend/FE-RAD-13.md`. 4 berkas baru, 4 diubah; 16 test baru lulus, 920 test repository lulus, lint 0 error tanpa warning baru. Ketentuan mengikat butir 4 dipenuhi dengan **empat** keadaan yang urutan pemeriksaannya dibuat eksplisit — kegagalan diperiksa **sebelum** kekosongan, dan pesan gangguannya menyatakan apa yang tidak boleh disimpulkan, bukan sekadar "coba lagi". Butir 2 dan 3 dipenuhi dengan menampilkan **hanya `currentVersion`** plus lapis kedua yang menolak versi bukan-`Released`: `GET /{id}` **tidak menyaring apa pun** dan membawa draf koreksi beserta isinya, sementara `currentVersionNumber` sengaja tidak dinaikkan — sehingga versi bernomor tertinggi bisa jadi draf yang belum diperiksa siapa pun. **Dua temuan:** `GET /by-encounter` tidak membawa isi bacaan sama sekali sehingga isinya diambil per bacaan saat dibuka; dan layar `medical-record-management` **tidak punya `encounterId`** sehingga penyajian di sana belum dikerjakan — yang ada baru tab pada workspace dokter. Keduanya perlu keputusan pemilik modul. **Task terakhir roadmap frontend Radiologi** |

---

## 5c. Paritas v1 — `RAD-EVD-001`

Dibuka atas instruksi pemilik modul Yoga Aji Pratama, 2026-10-14 (`RAD-DEC-018`..`RAD-DEC-020`): layar ikut v1
tayang, pengaman V2 tetap. Menu v1 di urutan teratas, menu khusus V2 di bawahnya — pola paritas Lab `FE-LAB-49`.

### `FE-RAD-14` — Menu v1, Daftar Pasien Radiologi, dan Riwayat Pemeriksaan

| Field | Isi |
|---|---|
| Asal | `RAD-EVD-001` bagian 2.2, 2.4, 3; Fase 1 |
| Contract | `RAD-API-001` revision 13 (`BE-RAD-18`) |
| Yang dikerjakan | Rute `rad-patients` dan `rad-history`; dua butir menu teratas grup Radiologi; lima tab (RJ, RI, IGD, Persiapan, Perjanjian), kolom per tab sesuai v1 tayang, penyaring cari + cito (+ periode di Riwayat), paginasi 10 baris; aksi Konfirmasi, Buka Pemeriksaan, Batalkan Order; centang *Pasien Butuh Persiapan* pada form pesanan |
| Selisih sengaja dari v1 | Tab **Gawat Darurat** ditambahkan (v1 tidak menampilkan pesanan IGD di mana pun); **Pasien Luar** dipasang bertanda "Fitur belum tersedia" (v1 data contoh; diubah `RAD-DEC-022`); Print Hasil/Label, Rincian, Kirim Hasil menyusul `FE-RAD-17` — tombolnya tidak dibuat dulu; penanda persiapan diisi pemesan, bukan diturunkan dari master pemeriksaan seperti v1 |
| Test | `tests/unit/rad-patient-list-rules.test.mjs` (9 uji); verifikasi layar API tiruan 31/31 |
| **Keadaan 2026-10-15** | **Selesai** (batas verifikasi ditutup 2026-10-15 oleh uji akun sungguhan `RAD-EVD-002`, revisi 9; bagian 0.1). Catatan semula: Terhadap backend sungguhan menunggu migration `BE-RAD-18` diterapkan — [laporan](../task/report/frontend/FE-RAD-14.md) |

### `FE-RAD-15` — Riwayat Pemeriksaan: Rekap Billing per pasien

Layar Riwayat (tab, kolom seragam + Status Pemeriksaan, tanpa batas hari ini) sudah terbawa `FE-RAD-14`. Sisanya
*Rekap Billing* per pasien v1: info pasien, daftar pemeriksaan **beserta tarifnya**, total, dan cetak.
**Tertahan keputusan `RAD-OPEN-017`**: tagihan Radiologi V2 sudah terbit di Billing (per study), tetapi ringkasan
tagihan kunjungan sengaja tidak pernah mengembalikan harga per item di luar kasir (`EncounterBillingSummaryService`,
`BE-RJE-014`). Apakah petugas Radiologi boleh melihat tarif per pemeriksaan adalah keputusan pemilik Billing.

### `FE-RAD-16` — Beranda Radiologi

| Field | Isi |
|---|---|
| Rute | `/health-services/radiology-management/overview` (`RADIOLOGY_ROUTES.overview`); menu **Beranda** teratas grup Radiologi, seperti v1 |
| Contract | `GET /rad-orders/dashboard` — `RAD-API-001` revision 14 (`BE-RAD-19`) |
| Isi | Kartu Total Booking/Rawat Jalan/Rawat Inap/Pemeriksaan Lunas; status Menunggu/Diproses/Selesai/CITO; tren kunjungan 30 hari; komposisi pasien (pie, legenda berangka); lima booking terbaru. Baca saja |
| Selisih sengaja dari v1 | Irisan **Gawat Darurat** pada komposisi dan keterangan kartu; muat ulang manual (v1 otomatis 30 menit) dengan keterangan jam muat; baris terbaru tidak dapat diklik, sama dengan v1 |
| Test | `tests/unit/rad-dashboard-rules.test.mjs` (7 uji); verifikasi layar API tiruan |
| **Keadaan 2026-10-15** | **Selesai** (batas verifikasi ditutup 2026-10-15 oleh uji akun sungguhan `RAD-EVD-002`, revisi 9; bagian 0.1). Catatan semula: batas verifikasi — [laporan](../task/report/frontend/FE-RAD-16.md) |

### `FE-RAD-17` — Detail Pasien Radiologi, Print Hasil/Label, Rincian Pasien

Detail dari aksi Konfirmasi v1 (`RAD-EVD-001` bagian 2.3, 7.1). **Selesai** — batas verifikasi ditutup 2026-10-15 oleh `RAD-EVD-002`. Catatan semula (2026-10-15):
rute `rad-patients/[radOrderId]`; Informasi Pasien, Informasi Order (+ tarif, Petugas Radiologi), tabel pemeriksaan
(Cito, Pemeriksaan, No. Foto, Foto PACS bertanda, Dokter Pemeriksa, Hasil → konsol, Cetak Film bertanda, Aksi);
Simpan dan Konfirmasi (simpan penunjukan lalu `accept`). Aksi baris Daftar Pasien: Konfirmasi (→ Detail), Buka
Pemeriksaan, Batalkan Order, Kirim Hasil, Print Hasil (hanya bacaan rilis), Rincian Pasien, Print Label. Riwayat:
Detail, Cetak Hasil. Menu Laporan/Pemeriksaan/Setup dan tab Pasien Luar bertanda belum tersedia.

### `FE-RAD-18` — Fitur bertanda yang dibangun

Instruksi pemilik modul 2026-10-15 (`RAD-DEC-022`), backend `BE-RAD-24`..`26`. **Selesai** — batas verifikasi ditutup 2026-10-15 oleh `RAD-EVD-002`. Catatan semula:
rute `reports/[report]` untuk lima laporan v1 (rentang tanggal WIB, baris jumlah, Unduh CSV, Cetak);
`setup/tarif-tindakan` (baca-saja, "Belum diatur" bila tanpa tarif); `setup/template-hasil` (kelola template,
`RadReport : Validate`); Detail Pasien — centang Cetak Film (optimistis, dikembalikan bila ditolak) dan aksi Ubah
Pemeriksaan (modal pemeriksaan pengganti + alasan wajib; nonaktif bila study sudah ada); layar draf bacaan — pemilih
template yang hanya mengisi ruas kosong. Menu Setup → Kategori/Parameter tetap bertanda.

### `FE-RAD-15` — ditutup

Rekap Billing v1 (`/Radiologi/Rekap-Billing-Radiologi/[id]`) tidak ditautkan dari alur hidup mana pun, jadi tidak
dibangun (`RAD-DEC-021`). Tarif per pemeriksaan tampil di Rincian Pasien.

---

## 6. Peta Dependency

```text
FE-RAD-01 ─┬─> FE-RAD-02
           ├─> FE-RAD-03
           ├─> FE-RAD-04
           ├─> FE-RAD-05
           ├─> FE-RAD-06
           ├─> FE-RAD-07
           ├─> FE-RAD-08 ──> FE-RAD-09
           └─> FE-RAD-10 ──> FE-RAD-11 ──> FE-RAD-12 ──> FE-RAD-13
```

---

## 7. Ketentuan Mengikat dan Task yang Menanggungnya

Sembilan ketentuan pada `RAD-ARCH-FE-001` bagian 5 tidak boleh diserahkan ke selera developer.

| No | Ketentuan | Task penanggung |
|---:|---|---|
| 1 | Tombol Sahkan disembunyikan bagi penulis bukan-radiolog | `FE-RAD-11` |
| 2 | Bacaan belum dirilis tidak tampil ke dokter pengirim | `FE-RAD-13` |
| 3 | Versi yang tampil wajib versi berlaku | `FE-RAD-13` |
| 4 | Gangguan dibedakan dari kekosongan | `FE-RAD-13` |
| 5 | Peringatan alat tanpa aturan aktif | `FE-RAD-04` |
| 6 | Isi bacaan tidak disimpan di penyimpanan browser | `FE-RAD-10` |
| 7 | Penanda pengulangan terlihat | `FE-RAD-09` |
| 8 | Alasan koreksi ditampilkan bersama versi | `FE-RAD-12` |
| 9 | Penanda cito terlihat dan di urutan atas | `FE-RAD-07` |

---

## 8. Yang Tidak Ada di Roadmap Ini

| Yang tidak dikerjakan | Alasan |
|---|---|
| Layar temuan kritis dan kotak pemberitahuan | `S11` menunggu `DEC-RAD-002` |
| Layar pelewatan gerbang keselamatan darurat | `S5` menunggu `DEC-RAD-001` |
| Daftar pantau keterlambatan pesanan cito | Ditunda `RAD-DEC-013`; `RAD-OPEN-009` |
| Layar penugasan petugas ke pemeriksaan | Daftar kerja tetap per alat (`RAD-DEC-012`). Pilihan Petugas Radiologi dan Dokter Pemeriksa v1 **dipasang** di Detail Pasien (`RAD-DEC-021`) |
| Penampil citra | PACS — kolom dan tombol v1 **dipasang bertanda "Fitur belum tersedia"**, sama dengan v1 (`RAD-DEC-022`) |
| Base component atau hook generik baru | Dilarang `AGENTS.md` frontend |

---

## 9. Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 1 | 2026-09-10 | Roadmap frontend pertama. 13 task, 3 gelombang, dari 7 epic yang disetujui. | `draft` |
| 2 | 2026-10-14 | Bagian **0** *Ringkasan Task Frontend dan Status* ditambahkan untuk pelacakan: 13 nomor task — 11 selesai, 1 selesai dengan batas verifikasi (`FE-RAD-10`, celahnya ditutup `BE-RAD-16`), 1 selesai sebagian tertahan backend (`FE-RAD-09`). Blok task tidak diubah. | `approved` |
| 3 | 2026-10-14 | Sisa `FE-RAD-09` selesai sesudah `BE-RAD-17`; statusnya naik menjadi *Selesai — batas verifikasi*. Angka bagian 0: 11 selesai, 2 batas verifikasi. | `approved` |
| 4 | 2026-10-15 | Paritas v1 (`RAD-EVD-001`): bagian 5c membuka `FE-RAD-14`..`FE-RAD-17`. `FE-RAD-14` selesai dengan batas verifikasi (menunggu migration `BE-RAD-18`). `FE-RAD-17` tertahan karena bertentangan dengan `RAD-DEC-012`. Bagian 8 mencatat keduanya. Angka bagian 0: 17 nomor task. | `approved` |
| 5 | 2026-10-15 | `FE-RAD-16` Beranda selesai dengan batas verifikasi. `FE-RAD-15` tertahan `RAD-OPEN-017` (harga per item). Angka bagian 0: 11 selesai, 4 batas verifikasi, 2 tertahan. | `approved` |
| 6 | 2026-10-15 | Ikut v1 (`RAD-DEC-021`, `RAD-DEC-022`): `FE-RAD-17` selesai dengan batas verifikasi; `FE-RAD-15` ditutup (Rekap Billing v1 yatim); menu Laporan/Pemeriksaan/Setup, tab Pasien Luar, dan bagian Detail Pasien tanpa fitur V2 dipasang bertanda. Angka: 12 selesai, 5 batas verifikasi. | `approved` |
| 7 | 2026-10-15 | Uji layar data devYoga 17/17; panel Gambar Radiologi (`BE-RAD-22`) menggantikan penanda Unggah Gambar; layar API tiruan 69/69. Angka tidak berubah. | `approved` |
| 8 | 2026-10-15 | `FE-RAD-18` dibuka dan dibangun atas instruksi pemilik modul: laporan operasional, Tarif Tindakan, Template Hasil, Ubah Pemeriksaan, Cetak Film; penanda tinggal Kategori, Parameter, Pasien Luar, PACS, AI. API tiruan 86/86. Angka: 18 nomor — 12 selesai, 6 batas verifikasi. | `approved` |
| 9 | 2026-10-15 | Uji layar dengan data devYoga dan akun sungguhan (Bayu = Radiografer, dr. Arya = Kepala Instalasi) — `RAD-EVD-002`: alur penuh rencana → keselamatan → citra → tolak mutu → *Tandai Perlu Diulang* → ulangi → hentikan → ulangi → mutu layak → bacaan *Menunggu Draf* → draf bertemplate → sahkan → rilis → Print Hasil. Lima cacat ditemukan dan diperbaiki (enum teks ditolak backend, modal Ulangi/Hentikan tak terkirim, total daftar bacaan, pilihan Ubah Pemeriksaan 403, Tarif Tindakan tanpa paginasi). Batas verifikasi `FE-RAD-09`/`10`/`14`/`16`/`17`/`18` ditutup. Angka: 18 selesai. | `approved` |
| 10 | 2026-12-03 | Perapian label atas instruksi pemilik modul: kolom *Keadaan* kartu `FE-RAD-09`, `10`, `14`, `16` dan paragraf pembuka `FE-RAD-17`, `18` masih bertuliskan *selesai sebagian*/*batas verifikasi*, padahal revisi 9 dan bagian 0.1 sudah menutupnya. Nol perubahan kode; angka bagian 0 tetap 18/18 selesai. | `draft` |
