# Planning — Tampilan Ringkas Onboarding Pegawai (halaman rincian, 7 tahap)

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Penerimaan & Onboarding › Onboarding Pegawai |
| Halaman | `/hr/lifecycle/onboarding-cases/[id]` |
| Repository terdampak | QuilvianSystemFrontendDev. Backend, database, dan hak akses tidak diubah |
| Permintaan | Tampilan lebih bersih, tidak terlalu banyak tulisan, bagus dan menarik, mudah dipakai |
| Status | Disetujui dan diimplementasikan 15 Desember 2026 (belum di-commit) — lihat bagian 10 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Halaman rincian onboarding memandu SDM membawa pegawai baru dari hari pertama sampai dinyatakan Siap Kerja. Alurnya sudah benar, tetapi layarnya terlalu ramai. Pengukuran pada kasus uji `ONB-2026-000005` (akun Kepala Bagian SDM, layar 1362 px, 15 Desember 2026):

| Tahap | Kata di layar | Tinggi halaman |
| --- | ---: | ---: |
| 1 Penerimaan | 382 | 1.168 px |
| 2 Data Pegawai | 541 | 1.711 px |
| 3 Kontrak | 375 | 1.077 px |
| 4 Penempatan | 349 | 1.048 px |
| 5 Orientasi | 742 | 2.940 px |
| 6 Akses IT | 325 | 1.048 px |
| 7 Siap Kerja | 666 | 2.928 px |

Angka dihitung dari seluruh isi di bawah kotak judul hijau. Kartu tujuh tahap saja memakai 124 kata dan tampil di setiap tahap.

Kondisi sekarang, Tahap 2 dan Tahap 7:

![Tahap 2 sekarang](mockup/onboarding-pegawai/sekarang-tahap-2.png)

![Tahap 7 sekarang](mockup/onboarding-pegawai/sekarang-tahap-7.png)

### 1.1 Temuan

Lokasi frontend relatif terhadap `src/components/view/hr/lifecycle/`, lokasi backend relatif terhadap `Areas/Corporate/HumanResource/LifecycleManagement/Services/`.

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Informasi yang sama diulang. Nama tampil 2 kali, unit 3 kali, progres 1/19 di tiga tempat | `onboarding-case-detail-view.jsx:133`, `:181`, `:198`; `onboarding-wizard-stepper.jsx:51` | Mata harus menyaring sebelum menemukan pekerjaan |
| T2 | Setiap kartu tahap memuat nomor, judul, lencana, dan ringkasan yang terpotong "…" | `onboarding-wizard-stepper.jsx:51` | 124 kata yang tidak terbaca utuh |
| T3 | Ringkasan tahap ditulis dua kali: di kotak abu-abu dan di kartu tahap | `onboarding-case-detail-view.jsx:257` | Teks panjang tanpa informasi baru |
| T4 | Angka "22 penghalang" menghitung 4 syarat dua kali. Syarat yang benar-benar tersisa 18 | `OnboardingCasePolicy.cs:300` menghitung semua butir wajib, lalu `:228`, `:329`, `:387`, `:411` menghitung lagi hadir, kontrak, atasan, dan preceptor | Angka tidak cocok dengan "1 dari 19 selesai" |
| T5 | Tahap 7 menampilkan 22 kotak merah berisi kode teknis seperti `PENDING_REQUIRED_ITEM`, `UnitHead`, dan `Hrd` | `onboarding-wizard/onboarding-wizard-stages-late.jsx:415` | Pengguna SDM tidak memahami kodenya |
| T6 | Panel kanan menyebut "Catat Hadir Hari Pertama" kepada akun yang tidak punya izinnya, tanpa tombol dan tanpa penjelasan | `onboarding-wizard/onboarding-wizard-side-panel.jsx:81` | Pengguna mencari tombol yang tidak ada |
| T7 | Tombol merah Batal Bergabung dan tombol hijau mati Nyatakan Siap Kerja tampil di semua tahap | `onboarding-wizard/onboarding-wizard-side-panel.jsx:56`, `:66` | Tindakan paling berisiko menjadi yang paling mencolok |
| T8 | Tabel Tahap 5 memakai 7 kolom di ruang sempit sehingga muncul geser ke samping | `onboarding-wizard/onboarding-wizard-stages-late.jsx:60` | Nama butir terpotong menjadi 3–4 baris |
| T9 | Sebelum pegawai hadir, 8 dari 9 tombol "Buka" di Tahap 2 menuju halaman yang sama | `HrdOnboardingCaseService.cs:2176` | Sembilan tombol untuk satu tujuan |
| T10 | Tombol "Buka" pada Identitas mengarah ke formulir Tambah Pegawai kosong, padahal data pegawai dibuat otomatis saat hari pertama | `HrdOnboardingCaseService.cs:2213` | Mengundang SDM mengetik ulang data |
| T11 | Tahap 4 menyuruh "Tetapkan Atasan Langsung", tetapi tombolnya hanya ada di tabel Tahap 5 | `onboarding-wizard/onboarding-wizard-stages-early.jsx`, fungsi `StagePlacementContent` | Kepala Unit harus menebak tempatnya |

### 1.2 Contoh di rumah sakit

Hari ini: Kepala Instalasi Gawat Darurat membuka kasus Sari untuk menetapkan atasan langsung. Ia melihat sekitar 350 kata di Tahap 4, perintah "Tetapkan Atasan Langsung", tetapi tidak ada tombolnya. Ia harus pindah ke Tahap 5 dan mencari satu baris di antara 19 baris tabel.

Sesudah: ia membuka Tahap 4, melihat "Atasan langsung: Belum ada", dan menekan **Tetapkan Atasan** di kartu kanan.

---

## 2. Tujuan

Setiap tahap menjawab dua pertanyaan dalam sekali lihat: sudah sampai mana, dan apa yang harus dilakukan sekarang. Rincian tetap ada, tetapi baru terbuka bila diminta.

---

## 3. Gambaran layar

Contoh yang bisa diklik: buka [contoh-tampilan-onboarding-pegawai.html](mockup/onboarding-pegawai/contoh-tampilan-onboarding-pegawai.html) di peramban. Datanya sama dengan kasus uji di atas, dilihat sebagai petugas yang berhak menyelesaikan butir.

### 3.1 Tahap 2 — Data Pegawai

![Usulan Tahap 2](mockup/onboarding-pegawai/usulan-tahap-2-data-pegawai.png)

### 3.2 Tahap 5 — Orientasi

![Usulan Tahap 5](mockup/onboarding-pegawai/usulan-tahap-5-orientasi.png)

### 3.3 Tahap 7 — Siap Kerja

![Usulan Tahap 7](mockup/onboarding-pegawai/usulan-tahap-7-siap-kerja.png)

### 3.4 Tahap lainnya dan ponsel

[Tahap 1](mockup/onboarding-pegawai/usulan-tahap-1-penerimaan.png) · [Tahap 3](mockup/onboarding-pegawai/usulan-tahap-3-kontrak.png) · [Tahap 4](mockup/onboarding-pegawai/usulan-tahap-4-penempatan.png) · [Tahap 6](mockup/onboarding-pegawai/usulan-tahap-6-akses-it.png) · [Ponsel 390 px](mockup/onboarding-pegawai/usulan-ponsel-tahap-2.png)

### 3.5 Susunan layar

| Wilayah | Isi | Menggantikan |
| --- | --- | --- |
| Judul | Nama, jabatan, unit, nomor kasus, tombol Muat Ulang (ikon) dan Kembali | Judul lama |
| Kartu ringkas | Lingkaran progres, status kasus, mulai kerja, kehadiran, koordinator, lencana tenaga klinis | 4 kartu angka dan kartu "Konteks Pegawai & Kesiapan" |
| Jalur tahap | 7 bulatan bernomor dengan nama pendek, menyatu dengan kartu ringkas | 7 kartu tahap |
| Isi tahap | Judul, satu lencana, 3 fakta utama atau daftar centang, lalu tombol "Rincian" | Kotak status, kisi data, dan kotak pemberitahuan |
| Langkah berikutnya | Satu judul, satu keterangan pendek, paling banyak dua tombol, tautan sisa syarat, menu Lainnya | Panel "Panduan & Tindakan Tahap" |

### 3.6 Target jumlah kata

| Tahap | Sekarang | Usulan | Berkurang |
| --- | ---: | ---: | ---: |
| 1 Penerimaan | 382 | 77 | 80% |
| 2 Data Pegawai | 541 | 81 | 85% |
| 3 Kontrak | 375 | 83 | 78% |
| 4 Penempatan | 349 | 68 | 81% |
| 5 Orientasi | 742 | 144 | 81% |
| 6 Akses IT | 325 | 73 | 78% |
| 7 Siap Kerja | 666 | 77 | 88% |

Angka usulan dihitung dari contoh tampilan dengan cara yang sama, dengan bagian "Rincian" tertutup.

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Cakupan | Halaman rincian 7 tahap saja. Daftar kasus sudah cukup bersih | Ikut merapikan daftar kasus |
| 2 | Susunan | Tetap dua kolom sesuai keputusan 25 November 2026, panel kanan dirampingkan menjadi satu langkah berikutnya | Satu kolom penuh dengan tombol di bawah |
| 3 | Nama tahap | Nama pendek: Penerimaan, Data Pegawai, Kontrak, Penempatan, Orientasi, Akses IT, Siap Kerja. Nama lengkap tampil saat disorot dan dibaca pembaca layar | Tetap nama lengkap |
| 4 | Checklist Tahap 5 | Daftar centang dikelompokkan per pemilik (HRD, Kepala Unit, Otomatis). Kelompok milik pengguna terbuka lebih dulu | Tetap tabel, dikurangi menjadi 4 kolom |
| 5 | Saringan Tahap 5 | Tab Belum/Selesai dan kotak cari. Saringan "Lapis Template" dan "Sifat" dihapus. Butir tidak wajib diberi tanda "Opsional" | Simpan saringan lama di balik tombol Saring |
| 6 | Hitungan syarat | Tampilkan syarat unik (18), dihitung di layar dari butir wajib. Izin menekan Nyatakan Siap Kerja tetap dari server | Ubah perhitungan di backend |
| 7 | Batal Bergabung dan Ganti Koordinator | Pindah ke menu Lainnya, dialog konfirmasi tetap | Tetap tampil sebagai tombol |
| 8 | Data rinci | Dipindah ke "Rincian" yang tertutup. Yang benar-benar dihapus hanya waktu evaluasi server, label pemilik per kelompok data, dan kode teknis penghalang | Tampilkan semua |

Keputusan 2 dan 3 menyesuaikan bagian 3.4 dokumen [INSTRUKSI_AGENT_HRD_ONBOARDING_WIZARD.md](instruksi/INSTRUKSI_AGENT_HRD_ONBOARDING_WIZARD.md) (label lengkap dan panel 1/3 layar). Tujuh tahap, urutannya, dan aturan Siap Kerja tidak berubah.

---

## 5. Isi

| No | Tahap | Tampil langsung | Masuk "Rincian" | Langkah berikutnya |
| ---: | --- | --- | --- | --- |
| 1 | Penerimaan | Rencana mulai, hadir hari pertama, hasil MCU, catatan batasan kerja | Nomor serah terima, penawaran, lowongan, kandidat, status pegawai lama, tautan perjalanan rekrutmen | Catat Hadir, atau Batalkan Hadir lewat menu Lainnya |
| 2 | Data Pegawai | 9 kelompok data dengan tanda lengkap/belum | Kode profil, tipe tenaga, NIK, email, dan telepon tersamar | Buka Data Pegawai, atau Jadikan Pegawai untuk kasus lama |
| 3 | Kontrak | Nomor, jenis, masa berlaku, dan 3 langkah: draf, tanda tangan, pindaian | Kategori, masa percobaan, nama berkas, gaji pokok sesuai izin | Buka Kontrak dan Periksa Ulang |
| 4 | Penempatan | Unit, jabatan, atasan langsung | Lokasi, departemen, uraian tugas, penetap atasan, 3 tautan terkait | Tetapkan Atasan bagi Kepala Unit |
| 5 | Orientasi | Butir per pemilik, tenggat, tanda perlu berkas, status pendampingan klinis | Waktu selesai, petugas, bukti, hasil otomatis di tab Selesai | Periksa Ulang |
| 6 | Akses IT | Akun portal mandiri dan akses kerja SIMRS | — | Buka Antrean Akses, Coba Lagi, atau Tandai Selesai |
| 7 | Siap Kerja | Sisa syarat per tahap dengan tombol Buka, catatan penting | Waktu Siap Kerja, atasan terpilih, petugas penetap | Nyatakan Siap Kerja |

### 5.1 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Pengguna berhak bertindak | Tombol utama tampil |
| Pengguna tidak berhak | Tombol tidak tampil, diganti "Menunggu HRD" atau "Menunggu Kepala Unit" |
| Data pegawai belum dibuat | Baris Tahap 2 tanpa tautan; hanya satu tombol di kartu kanan (menutup T9 dan T10) |
| Data pegawai sudah dibuat | Setiap baris Tahap 2 bisa diklik ke kelompok datanya |
| Kelompok data belum diverifikasi, terbatas izin, atau tidak berlaku | Diberi tanda pendek: "Belum diverifikasi", "Terbatas", atau "Tidak berlaku" |
| Nama butir diakhiri tanda kurung | Isi kurung disembunyikan di daftar; nama lengkap tampil di dialog Selesaikan |
| Keterangan butir hanya mengulang nama | Tidak ditampilkan |
| Syarat di luar butir wajib, misalnya konflik atasan atau aturan empat mata | Tetap tampil sebagai baris tersendiri di Tahap 7 dengan bahasa biasa |
| Server mengirim kode penghalang yang belum dikenal | Pesan asli server ditampilkan, bukan disembunyikan |
| Terlambat hadir, pegawai lama, batal bergabung | Lencana tetap tampil di kartu ringkas. Alasan batal tampil di Tahap 1 |
| Sudah Siap Kerja | Progres penuh dan tanggal Siap Kerja. Butir opsional tetap bisa diselesaikan |
| Sedang memuat | Kerangka abu-abu, bukan halaman kosong |

Status tahap tidak hanya dibedakan dengan warna: selesai memakai tanda centang, perlu perhatian memakai tanda seru, dan keduanya punya teks untuk pembaca layar.

### 5.2 Endpoint yang dipakai (tidak berubah)

#### HRD Onboarding Cases

Base URL: `api/v1/corporate/human-resource/onboarding-cases`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/{id}` | Seluruh data halaman | `WorkforceOnboardingCase : Read` |
| GET | `/coordinator-options` | Pilihan koordinator | `WorkforceOnboardingCase : Reassign` |
| POST | `/{id}/first-day-attendance` | Catat Hadir | `WorkforceOnboardingCase : CompleteItem` |
| DELETE | `/{id}/first-day-attendance` | Batalkan Hadir | `WorkforceOnboardingCase : CompleteItem` |
| POST | `/{id}/employee-master` | Jadikan Pegawai | `WorkforceOnboardingCase : CompleteItem` |
| POST | `/{id}/items/{itemId}/complete` | Selesaikan butir, termasuk Tetapkan Atasan | `WorkforceOnboardingCase : CompleteItem` |
| POST | `/{id}/items/{itemId}/uncomplete` | Batalkan centang | `WorkforceOnboardingCase : CompleteItem` |
| GET | `/{id}/items/{itemId}/evidence` | Unduh bukti | `WorkforceOnboardingCase : Read` |
| POST | `/{id}/check-automatic-items` | Periksa Ulang | `WorkforceOnboardingCase : CompleteItem` |
| PUT | `/{id}/coordinator` | Ganti Koordinator | `WorkforceOnboardingCase : Reassign` |
| POST | `/{id}/declare-ready` | Nyatakan Siap Kerja | `WorkforceOnboardingCase : DeclareReady` |
| POST | `/{id}/cancel-join` | Batal Bergabung | `WorkforceOnboardingCase : CancelJoin` |

#### Corporate / Human Resource / Lifecycle Management / Onboarding Access Request

Base URL: `api/v1/corporate/human-resource/onboarding-access-requests`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/{id}/complete` | Tandai akses selesai | `WorkforceOnboardingAccessRequest : Complete` |
| POST | `/{id}/retry` | Coba lagi buat akun | `WorkforceOnboardingAccessRequest : Retry` |

---

## 6. File yang dibuat dan diubah

Semua path relatif terhadap `QuilvianSystemFrontendDev/`.

### 6.1 File baru

| File | Isi |
| --- | --- |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-header.jsx` | Kartu ringkas berisi progres, fakta utama, dan jalur tahap |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-parts.jsx` | Bagian kecil yang dipakai berulang: baris centang, kelompok butir, dan "Rincian" |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `src/components/view/hr/lifecycle/onboarding-case-detail-view.jsx` | Empat kartu angka, kartu konteks, dan kotak status tahap diganti kartu ringkas; navigasi tahap dipendekkan; kerangka saat memuat |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-stepper.jsx` | Kartu tahap menjadi bulatan bernomor |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-side-panel.jsx` | Satu langkah berikutnya per tahap dan menu Lainnya (memakai `RowActionMenu`) |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-stages-early.jsx` | Tahap 1–4 |
| `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-stages-late.jsx` | Tahap 5–7 |
| `src/style/hr/lifecycle/onboarding-case-wizard.module.css` | Gaya baru dengan token warna yang ada; kelas yang tidak dipakai dihapus |
| `src/lib/constants/hr/lifecycle/lifecycle-constants.js` | Nama pendek tahap, label pendek kelompok data, dan teks pendek kode penghalang |
| `src/utils/hr/lifecycle/onboarding-wizard-utils.js` | Fungsi hitung sisa syarat, pengelompokan butir, dan penentu langkah berikutnya |
| `src/lib/hooks/hr/lifecycle/use-onboarding-case-wizard.js` | Saringan bawaan Tahap 5 menjadi "Belum" |
| `tests/unit/onboarding-wizard-utils.test.mjs` | Uji untuk tiga fungsi baru; uji lama tetap berlaku |

Dialog (`onboarding-wizard-dialogs.jsx`) dan komponen dasar bersama tidak diubah, sehingga layar lain tidak terdampak. Penanda uji `data-testid` yang lama dipertahankan.

---

## 7. Urutan pengerjaan

### Fase 1 — Kerangka halaman

1. Fungsi hitung sisa syarat, pengelompokan butir, dan penentu langkah berikutnya beserta uji unitnya.
2. Kartu ringkas, jalur tahap, dan kartu langkah berikutnya.

### Fase 2 — Tahap 1 sampai 4

1. Penerimaan, Data Pegawai, Kontrak, Penempatan.
2. Tombol Tetapkan Atasan di Tahap 4 membuka dialog yang sudah ada.

### Fase 3 — Tahap 5 sampai 7

1. Daftar centang Orientasi per pemilik.
2. Akses IT dan ringkasan Siap Kerja.

### Fase 4 — Pengujian

1. Pemeriksaan bagian 8, lalu hasilnya ditulis di bagian 10.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint dan pemeriksa CSS pada file yang berubah | Tanpa error baru |
| 2 | Unit test dibanding HEAD | Tidak ada test baru yang gagal |
| 3 | `npm run build` | Berhasil |
| 4 | Jumlah kata per tahap | Mendekati bagian 3.6, paling banyak 100 kata; Tahap 5 paling banyak 170 |
| 5 | Kasus `ONB-2026-000005` | Sisa syarat tertulis 18 dan sama di semua tempat |
| 6 | Tiga peran: Kepala Bagian SDM, Staf Administrasi Kepegawaian, Kepala Unit | Tombol tampil sesuai izin; yang tidak berhak melihat "Menunggu …" |
| 7 | Semua tindakan (Catat Hadir, Selesaikan, Periksa Ulang, Siap Kerja, Batal Bergabung, dan lainnya) | Dialog terbuka dan data yang dikirim sama dengan sebelumnya. Permintaan tulis dicegat, database tidak berubah |
| 8 | Kasus Siap Kerja, Batal Bergabung, nonklinis, dan terlambat hadir | Tampil sesuai bagian 5.1 |
| 9 | Ponsel 390 px dan laptop 1366 px | Tidak ada geser ke samping |
| 10 | Papan ketik dan pembaca layar | Tahap bisa dipilih dengan Tab dan Enter; statusnya terbaca |
| 11 | Tautan lama `?stage=contract` dan tombol kembali dari Perjanjian Kerja | Tetap membuka tahap yang benar |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Daftar kasus onboarding | Sudah ringkas: satu ringkasan, satu saringan, satu tabel |
| Tiga butir kembar di checklist: kontrak, MCU, dan preceptor masing-masing muncul dua kali | Berasal dari isi Template Onboarding, bukan tampilan. Bisa dirapikan Bagian SDM lewat menu Template Onboarding |
| Perhitungan penghalang dan teks di backend | Tidak dibutuhkan; layar sudah bisa menghitung syarat unik |
| Halaman lain dengan gaya serupa, misalnya Pendampingan Klinis | Dinilai sesudah pola ini disetujui pemakainya |

---

## 10. Hasil implementasi (15 Desember 2026)

Keempat fase selesai sesuai rekomendasi bagian 4. Hanya frontend yang berubah; belum di-commit.

![Hasil Tahap 2](mockup/onboarding-pegawai/hasil-tahap-2.png)

![Hasil Tahap 5](mockup/onboarding-pegawai/hasil-tahap-5.png)

![Hasil Tahap 7](mockup/onboarding-pegawai/hasil-tahap-7.png)

[Tampilan ponsel Tahap 5](mockup/onboarding-pegawai/hasil-ponsel-tahap-5.png)

### 10.1 Jumlah kata

Kasus `ONB-2026-000005`, akun dan cara ukur sama dengan bagian 1.

| Tahap | Sebelum | Target | Hasil |
| --- | ---: | ---: | ---: |
| 1 Penerimaan | 382 | 77 | 76 |
| 2 Data Pegawai | 541 | 81 | 78 |
| 3 Kontrak | 375 | 83 | 78 |
| 4 Penempatan | 349 | 68 | 66 |
| 5 Orientasi | 742 | 144 | 144 |
| 6 Akses IT | 325 | 73 | 74 |
| 7 Siap Kerja | 666 | 77 | 79 |

### 10.2 Penyimpangan dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Penanda uji lama | Semua dipertahankan | `orientation-reset-filter-btn` dihapus | Tombol Reset Filter tidak ada lagi; kotak cari cukup dikosongkan |
| Peringatan SPK/RKK | Tidak disebut | Hanya di Tahap 7, sebelumnya juga di Tahap 5 | Menghindari pengulangan |
| Tautan baris Tahap 2 | Mengikuti alamat dari server | Alamat memakai token rute privat | UUID mentah membuat editor pegawai membuang sub-halaman sehingga pengguna mendarat di ringkasan profil |
| Keterangan kartu kanan | "Menunggu HRD" / "Menunggu Kepala Unit" | Ditambah "Giliran Anda" bagi yang berhak | Kepala Unit sempat melihat "Giliran HRD" dengan tombol utama |

### 10.3 Pengujian

| Pemeriksaan | Hasil |
| --- | --- |
| ESLint dan pemeriksa CSS proyek | 0 error, 0 temuan |
| Unit test | 6.391 uji, 6.227 lulus, 164 gagal. Daftar yang gagal sama persis dengan sebelum perubahan (6.382 uji, 164 gagal). 9 uji baru lulus semua |
| `npm run build` | Berhasil |
| Sapuan 3 peran, 5 kasus, 7 tahap | 49 layar tanpa galat halaman maupun HTTP |
| Uji tindakan, keadaan khusus, dan tautan | 49 lulus, 0 gagal. Semua permintaan tulis dijawab tiruan, database tidak berubah |
| Lebar 390, 768, dan 1366 px dengan "Rincian" terbuka | 21 layar, tidak ada yang meluap |

Keadaan yang tidak ada di database diuji dengan data tiruan: batal bergabung, terlambat hadir, nonklinis, pegawai lama, akun gagal dibuat, akses SIMRS menunggu, siap disahkan, aturan empat mata, kode penghalang baru, dan galat server.

### 10.4 Catatan

| Hal | Keterangan |
| --- | --- |
| Kepala Bagian SDM melihat "Menunggu HRD" di Tahap 1 | Benar sesuai izin: akun itu tidak memiliki `WorkforceOnboardingCase : CompleteItem`. Yang mencatat kehadiran adalah Staf Administrasi Kepegawaian |
| Skrip uji | `QuilvianSystemFrontendDev/test-with-agy/scripts/onb-1215-*.mjs` |
