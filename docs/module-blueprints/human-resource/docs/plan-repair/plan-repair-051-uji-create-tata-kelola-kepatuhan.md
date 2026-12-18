# PLAN-REPAIR-051 — Uji create Tata Kelola & Kepatuhan: K3RS, hubungan industrial, kredensial, dan kinerja klinis

| Field | Nilai |
| --- | --- |
| Tanggal | 16–17 Desember 2026 |
| Modul | Sumber Daya Manusia — Tata Kelola & Kepatuhan |
| Ditemukan saat | Analisis dan uji create dengan data nyata ([PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md](../PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md)) |
| Repository terdampak | NewQuilvianSystemBackend dan QuilvianSystemFrontendDev. Tanpa migration |
| Status | Selesai, lulus uji live di backend uji `:7185` pada 17 Desember 2026. Backend `:7184` masih memakai versi lama dan perlu dibangun ulang |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

M1–M20 sudah direncanakan di dokumen planning. M21–M33 ditemukan saat pengerjaan dan pengujian.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | **Catatan medis dan laporan rahasia tersimpan sebagai teks biasa** walau layarnya berkata terenkripsi | P0 | Dienkripsi dengan kunci server; bila enkripsi gagal, penyimpanan ditolak | ✅ |
| M2 | Hasil MCU ditolak bila uraiannya panjang; bisa diisi dua kali | P0 | Uraian klinis disimpan di penilaian laik kerja; isi kedua ditolak; saringan profil risiko berfungsi | ✅ |
| M3 | Laporan tertusuk jarum berkata "dokter sudah diberi tahu" padahal tidak ada yang diberi tahu; jam obat tertukar jam simpan | P0 | Pemberitahuan nyata ke pemegang hak obat pencegahan, dan kalimatnya menyebut jumlah yang benar; jam pemberian disimpan | ✅ |
| M4 | Radar serologi menampilkan "Selesai" tanpa hasil tes | P1 | Status dibaca dari hasil tes; bulan yang sama tidak bisa dicatat dua kali | ✅ |
| M5 | Lokasi, akar masalah, dan tindakan korektif kecelakaan kerja hilang | P0 | Disimpan dan bisa dibuka lagi lewat Rincian | ✅ |
| M6 | Perawat yang dilarang shift malam tetap bisa dijadwalkan malam | P1 | Aturan roster B9 menolak dengan nomor suratnya; berlaku juga untuk siaga | ✅ |
| M7 | Keluhan pegawai tidak bisa dibaca dan dimediasi SDM; uraian terpotong | P0 | Tab Keluhan Pegawai, mediasi bertahap, dan hasilnya terbaca pelapor | ✅ |
| M8 | Laporan rahasia tidak bisa dibuka siapa pun | P1 | Form kirim, kotak masuk, jejak setiap pembukaan, dan tindak lanjut | ✅ |
| M9 | Perjanjian Bersama bipartit tidak pernah bisa disimpan | P0 | Status Notulen Tercatat membuka tombolnya; daftar hadir ikut tersimpan | ✅ |
| M10 | Rekomendasi BAP berupa teks bebas sehingga insiden selalu berakhir "selesai tanpa sanksi" | P1 | Menjadi pilihan; BAP terkunci sesudah disimpan | ✅ |
| M11 | Pegawai tidak bisa membaca dan membanding SP miliknya sendiri | P1 | Tab Surat Peringatan Saya; banding diputus Direktur Utama | ✅ |
| M12 | SP dan skorsing bisa dibuat dari BAP pegawai lain; pembuatnya tidak tercatat | P1 | Pegawai dan BAP wajib cocok; pelaku dari akun yang login | ✅ |
| M13 | Komite kredensial kosong sehingga tidak ada permohonan yang bisa dikirim | P0 | Tiga komite terisi saat aplikasi menyala | ✅ |
| M14 | Tidak ada tombol menunjuk Mitra Bestari; pleno dan pengesahan tidak ada di menu | P0 | Tombol Tunjuk Mitra Bestari dan tab Penilaian Saya, Sidang Pleno, Pengesahan SPK-RKK | ✅ |
| M15 | Perawat tidak bisa mengajukan kredensialnya sendiri | P0 | Form membaca data milik sendiri; hanya boleh atas nama sendiri | ✅ |
| M16 | Rapor OPPE dibuat untuk 92 orang termasuk satpam; dokter tanpa infeksi bernilai 0 | P0 | Hanya 12 dokter aktif; infeksi dan insiden makin kecil makin baik; rapor terkunci sesudah disahkan | ✅ |
| M17 | FPPE tidak bisa dibuat karena syarat pengalaman pendamping selalu gagal | P0 | Pengalaman dihitung dari STR/SIP tertua; pendamping wajib dokter dan bukan dirinya sendiri | ✅ |
| M18 | Kewenangan bisa diperpanjang walau rapor tiga tahun belum ada | P1 | Ditolak, kecuali Direktur mencatat diskresi tertulis | ✅ |
| M19 | Penolakan yang sah dijawab "kerusakan server" | P1 | Dijawab 400, 403, 404, atau 422 beserta alasannya | ✅ |
| M20 | Batas isian berbeda dari server; tautan pemberitahuan menuju halaman yang tidak ada | P2 | Disamakan dan dibetulkan | ✅ |
| M21 | **Rekam kesehatan setiap pegawai menampilkan titer 150 dan dosis radiasi 0**, yaitu angka tetap di kode | P0 | Dihitung dari catatan vaksin dan dosis yang sebenarnya | ✅ |
| M22 | Hasil pemeriksaan fisik saat kembali bekerja dibuang | P1 | Disimpan terenkripsi pada penilaian laik kerja baru | ✅ |
| M23 | Menyimpan Ubah Karyawan milik pegawai yang sudah dipromosikan ditolak, dan jabatannya akan kembali ke yang lama | P0 | Jabatan mengikuti penempatan yang berlaku; SK ikut memperbarui data induk | ✅ |
| M24 | Pegawai yang insidennya "Selesai Tanpa Sanksi" masih bisa diskors | P1 | Ditolak | ✅ |
| M25 | **STR dan SIP dokter tidak bisa didaftarkan**, karena pilihannya hanya memuat karyawan | P0 | Pilihan tenaga kesehatan memuat karyawan dan dokter | ✅ |
| M26 | Tautan bukti PSV yang bukan alamat web dijawab "kesalahan internal" | P1 | Tertahan di form; server menjawab 422 dengan alasannya | ✅ |
| M27 | **Perawat bisa mengajukan dan disahkan memegang kewenangan dokter** | P0 | Pilihan tindakan hanya untuk profesi pemohon; server menolak tindakan profesi lain dan komite yang salah | ✅ |
| M28 | **Mengisi profesi di Ubah Karyawan diam-diam mengganti email login**, sehingga pegawai tidak bisa masuk | P0 | Email login hanya berganti bila emailnya memang diubah; berlaku juga untuk dokter dan tenaga eksternal | ✅ |
| M29 | **PDF RKK memuat kode acak, bukan nama tindakan**, dan tidak ada tombol untuk membukanya | P0 | Nama tindakan dibekukan saat ditandatangani; tombol Unduh SPK dan Unduh RKK di tab Permohonan | ✅ |
| M30 | Dokter penilai tidak bisa membuka lembar penilaian sejawat, karena hak mencatat jejaknya tidak dipegang siapa pun | P0 | Jejak mengikuti hak menilai; pelaku dan alamat IP diambil server, bukan kiriman browser | ✅ |
| M31 | **SDM tidak bisa memilih dokter saat membuat FPPE**; Direktur juga tidak bisa di Rapor Komposit | P0 | Pilihan dokter mengikuti hak layarnya; alamat lama khusus mesin kiosk | ✅ |
| M32 | Dosis 101 mSv tersimpan sebagai 100 tanpa pemberitahuan | P1 | Pembatas otomatis pada dosis dan titer dilepas; form menampilkan galat | ✅ |
| M33 | Sebelas hal kecil di tampilan (bagian 3) | P2 | Dirapikan | ✅ |

---

## 2. Penyebab dan perbaikan

Path backend relatif terhadap `Areas/Corporate/HumanResource/`, path frontend relatif terhadap `src/`.

### M1 — Enkripsi yang tidak pernah berjalan

Kunci AES di kode berukuran 31 byte. AES menolak ukuran itu, kodenya menangkap galat, lalu menyimpan teks asli.
Penggantinya `Shared/HumanResource/Helpers/SensitiveTextProtector.cs`, memakai ASP.NET Data Protection. Teks tersimpan
diawali `DP1:`. Teks lama yang belum terenkripsi tetap bisa dibaca.

Kunci disimpan di `DataProtection:KeysPath`. Tanpa kunci itu, catatan medis **tidak bisa dibaca lagi**. Lihat bagian 5.

### M23 — Dua sumber jabatan

SK promosi memperbarui profil dan penempatan, tetapi bukan `MstEmployee`. Form Ubah Karyawan mengirim jabatan dari
`MstEmployee`, sehingga menyimpannya membatalkan promosi. Contoh: Rani tercatat Perawat IGD di data induk dan Kepala
Ruangan di penempatan. Sekarang SK ikut memperbarui data induk (`HrdPersonnelActionOrderService`), dan form memakai
penempatan yang sedang berlaku (`EmployeeController`).

Lima pegawai punya selisih seperti ini. Data Rani sudah lurus sesudah uji. Empat lainnya (Siti Nurhaliza, Mira Safitri,
Dina Uji, Yoga Uji) lurus sendiri saat datanya disimpan berikutnya.

### M25, M31 — Dokter bukan karyawan

Dokter disimpan di `MstDoctor`, terpisah dari `MstEmployee`. Pilihan bernama `workforceProfiles` ternyata membaca endpoint
karyawan, jadi dokter tidak pernah muncul. Endpoint `master-data/doctors/options` dijaga aturan khusus mesin kiosk, jadi
petugas SDM selalu ditolak. Tiga endpoint baru memakai satu query yang sama:

| Method | Path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| GET | `/api/v1/corporate/hrd/credentialing/licenses/staff/options` | Data STR/SIP, penunjukan Mitra Bestari | `ProfessionalLicense:Read` |
| GET | `/api/v1/corporate/hrd/clinical-performance/fppe/doctors/options` | Penugasan FPPE | `FppeFocusedEvaluation:Read` |
| GET | `/api/v1/corporate/hrd/credentialing/recredentialing/doctors/options` | Rapor Komposit | `RecredentialingQuality:Read` |

### M27 — Parameter yang diterima tetapi tidak dipakai

`GetWhitebookCatalogAsync` menerima kode komite, tetapi query-nya tidak memakainya. Pada putaran pertama uji, Novi mengajukan
baris pertama yang tampil, yaitu tindakan dokter penyakit dalam, dan semua tahap meloloskannya. Rumpun profesi setiap komite
kini ada di `CredentialingCommitteeScope.cs`, dan server memeriksanya saat permohonan dibuat.

### M28 — Email login

`EmployeeController.UpdateEmployee` selalu menyalin email pegawai ke akun tanpa memperbarui kolom pencarian login. Pegawai
masih bisa masuk sekali dengan email lama. Saat masuk, kolom itu ikut diperbarui, dan email lama berhenti berlaku.

---

## 3. Hal kecil yang dirapikan (M33)

| Layar | Sebelum | Sesudah |
| --- | --- | --- |
| Pembatasan Tugas | 181 hari dan tanggal yang sama baru ditolak server | Tertahan di form |
| Tindak Disiplin (Direktur) | Muncul "tidak memiliki akses" | Riwayat dibuka lewat tombol di daftar |
| Putusan banding | Tidak menyebut pemutusnya | "Banding ditolak oleh dr. Hendra …" |
| Skorsing | "Akses dibekukan" padahal baru terkunci beberapa menit kemudian | "paling lambat 15 menit lagi" |
| Sidang Pleno | "Tetap bisa disahkan" padahal ditolak server | Tombol mati sampai dua penilaian masuk |
| Pengajuan Kredensial | Kotak centang bertuliskan "Status Aktif" menurun | Kotak centang biasa; kategori berbahasa Indonesia |
| Dasbor OPPE dan Rapor Komposit | Judul kartu pecah per huruf | Nilai kartu dipendekkan |
| Dasbor OPPE | Tidak ada jalan ke lembar penilaian | Tombol Nilai |
| Menu Konsol Tertusuk Jarum | Tampil untuk semua pegawai, lalu ditolak | Hanya petugas; pegawai melapor dari Layanan Saya |
| Radar booster | Kode `LowAntiHbsTiter` | "Titer anti-HBs di bawah 10 mIU/mL" |
| Kirim ke SIMRS | "Diterapkan … namun tidak ada yang diubah" | "Belum diterapkan", beserta langkah berikutnya |

---

## 4. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Uji browser, data nyata | K3-01 s.d. K3-08, HI-01 s.d. HI-08, KK-01 s.d. KK-08, KN-01 s.d. KN-06, dan S-01: semua lulus |
| Unit test backend | 836 test: 825 lulus, 11 gagal. Ke-11-nya kegagalan lama (sebelum perubahan: 806 test, 11 gagal yang sama) |
| Unit test frontend | 6.534 test: 6.362 lulus, 172 gagal. 169 kegagalan lama; 3 sisanya (hemodialisis dan rawat inap) hanya gagal bila dijalankan pukul 00.00–07.00 WIB, dan lulus bila jamnya dimajukan |
| ESLint dan pemeriksa CSS | 0 galat; 42 berkas, 0 temuan |
| `npm run build` | Lulus (`✓ Compiled successfully`, exit 0) |

Yang **belum** dibuktikan lewat layar:

- **Dokter menerima rapornya sendiri (Terima Rapor).** Akun dr. Bagus tidak bisa direset karena SuperAdmin. Aturannya
  dibuktikan unit test, dan penolakan untuk dokter lain sudah diuji langsung.
- **Batas hak dokter K3RS.** Langkah dokter K3RS memakai akun superadmin uji, karena dr. Rendy juga SuperAdmin.

### Kejadian saat uji

Pada HI-05, skrip uji mencoba menskors Novi dengan dugaan server akan menolak. Server menerimanya (inilah M24). Skorsing itu
dipulihkan lewat tombol resmi 27 detik kemudian, sebelum akun Novi terkunci. Catatannya `SKORS/HRD/202612/0002`, berstatus
Dipulihkan.

---

## 5. Yang perlu dilakukan sebelum go-live

1. **Kunci enkripsi.** Produksi memakai folder kunci sendiri di luar repository, dicadangkan bersama database. Tiga kunci
   pengembangan saat ini tersimpan di Git (`DataProtectionKeys/`) dan tidak boleh dipakai produksi.
2. **Hak akses** pada planning 5.2 diulang, ditambah `RecredentialingQuality:DispatchSimrs` untuk Direktur Utama.
3. **Profesi pegawai** diisi. Tanpa profesi, Mitra Bestari tidak bisa ditunjuk.
4. **Katalog Kewenangan Klinis** dilengkapi. Baru ada empat butir, dan Dokter Umum belum punya satu pun.
5. **Hak tanda tangan Exit Clearance** per bagian ditetapkan. Saat ini tidak dipegang siapa pun.
6. **Berkas SPK-RKK hasil uji** di `Storage/uploads/storage/` tidak ikut di-commit. Folder itu belum masuk `.gitignore`.

## 6. Dicatat, tidak dikerjakan

| Hal | Alasan |
| --- | --- |
| Mitra Bestari tidak mendapat pemberitahuan saat ditunjuk | Permohonannya tetap tampil di Penilaian Saya |
| Kasus tertusuk jarum yang lewat 72 jam tidak bisa ditutup | Perlu keputusan K3RS |
| Hak `FppeFocusedEvaluation:SyncPrivilege` hanya dipegang SuperAdmin | Perlu ditetapkan siapa yang memperbarui kewenangan sesudah FPPE |
| PDF SPK dan RKK belum memakai kop surat RS | Perbaikan tampilan dokumen, perlu contoh resmi |
| Kotak centang "Status Aktif" juga ada di Seleksi Berkas rekrutmen | Di luar kelompok menu ini |
