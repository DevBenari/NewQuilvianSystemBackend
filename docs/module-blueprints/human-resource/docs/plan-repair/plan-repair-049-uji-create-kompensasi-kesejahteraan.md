# PLAN-REPAIR-049 — Uji create Kompensasi & Kesejahteraan: gaji, rekening, kepesertaan, dan tanggungan

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Kompensasi & Kesejahteraan |
| Ditemukan saat | Analisis dan uji create dengan data nyata ([PLANNING_UJI_CREATE_KOMPENSASI_KESEJAHTERAAN.md](../PLANNING_UJI_CREATE_KOMPENSASI_KESEJAHTERAAN.md)) |
| Repository terdampak | NewQuilvianSystemBackend dan QuilvianSystemFrontendDev. Tanpa migration |
| Status | Selesai, lulus uji ulang live 16 Desember 2026 di backend uji `:7185`. Backend `:7184` memakai perbaikan ini sejak 16 Desember 2026 pukul 11.55 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

M1–M10 sudah direncanakan di dokumen planning. M11–M19 ditemukan saat pengerjaan dan pengujian.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Pegawai dan keluarganya tidak bisa dicari saat mendaftarkan benefit | P0 | Izin dipasang ke dua jabatan SDM; bila daftar keluarga gagal dimuat, layar menulis sebabnya | ✅ |
| M2 | Batas tanggungan paket selalu 0, jadi paket Keluarga menolak semua tanggungan | P0 | Field Maksimal Tanggungan (0–10) di form paket; kepesertaan lama mengikuti paketnya | ✅ |
| M3 | Tanggungan dari Layanan Saya tidak dikenali pendaftaran pasien | P0 | Dihubungkan ke data keluarga saat diverifikasi, atau saat kepesertaannya disetujui | ✅ |
| M4 | Tanggungan yang sudah diverifikasi terbaca "menunggu", hubungannya tampil sebagai kode | P1 | Dua kolom status disamakan; kode hubungan dibaca tanpa melihat besar-kecil huruf | ✅ |
| M5 | Plafon khusus golongan tidak pernah dipakai | P1 | Dipakai saat aktivasi dan tampil di dialog Setujui; kelas kamar ikut golongan | ✅ |
| M6 | Pegawai yang baru masuk langsung bisa punya plafon | P1 | Masa kerja minimal diperiksa, dan pesannya menyebut tanggal mulai berhak | ✅ |
| M7 | Verifikasi tanggungan bisa diulang dan mengisi penuh plafon | P1 | Hanya dari status menunggu; pengajuan baru menempel ke kepesertaan yang masih berjalan | ✅ |
| M8 | Paket dari Data Master hilang dari Katalog | P2 | Lapisannya mengikuti jenis benefit | ✅ |
| M9 | Tombol tanpa hak tetap tampil di Kepesertaan | P2 | Disaring sesuai izin akun | ✅ |
| M10 | Kode paket kembar dengan huruf kecil lolos pemeriksaan | P3 | Dibandingkan dengan huruf besar | ✅ |
| M11 | Tanggungan yang didaftarkan SDM berhenti sebagai Draf, tanpa tombol Ajukan | P0 | Langsung diajukan saat didaftarkan; tombol Ajukan untuk yang tertinggal | ✅ |
| M12 | Kode paket ganda dijawab "Terjadi kesalahan pada server" | P1 | Pesan aturan bisnis sampai ke layar | ✅ |
| M13 | Aturan golongan yang dinonaktifkan hilang dan tidak bisa dibuat lagi | P1 | Tetap terlihat sebagai Nonaktif dan bisa diaktifkan lagi | ✅ |
| M14 | **Penetapan gaji tidak bisa disimpan dari layar untuk siapa pun** | P0 | Gaji Dasar terbaca lagi dari Struktur Gaji; tombol Setujui tersedia bila kebijakannya menyala | ✅ |
| M15 | **Tidak ada tombol untuk memverifikasi rekening** | P0 | Tombol Verifikasi pada daftar rekening, hanya untuk petugas selain pembuatnya | ✅ |
| M16 | Jenis Rekening harus diketik dalam kode Inggris | P1 | Menjadi pilihan: Tabungan, Rekening Koran, Giro, Payroll, Lainnya | ✅ |
| M17 | Pesan "berlaku mulai 31 Desember" padahal 1 Januari | P3 | Tanggal diubah ke waktu setempat | ✅ |
| M18 | **Keluarga yang tanggal lahirnya terisi tidak bisa didaftarkan SDM**, dan layar menyebutnya "sudah terdaftar" | P0 | Tanggal lahir disimpan dalam format yang benar; pesan "sudah terdaftar" hanya untuk data kembar | ✅ |
| M19 | Dasbor menghitung 5 paket aktif, Katalog menampilkan 4 | P4 | Paket BPJS tidak dihitung selama BPJS nonaktif | ✅ |

---

## 2. Penyebab dan perbaikan

Path backend relatif terhadap `Areas/Corporate/HumanResource/BenefitManagement/`, path frontend relatif terhadap `src/`.

### M1, M9 — Izin dan tombol

`EmployeeBenefitLookup:Read` tidak dipegang jabatan mana pun. Saat ditolak, layar menulis "belum memiliki anggota
keluarga". Kini galatnya disimpan terpisah (`familyMemberError`) dan ditampilkan. Tombol pada rincian disaring lewat
`EMPLOYEE_BENEFIT_PERMISSIONS`; server tetap memeriksa ulang.

### M2 — Batas tanggungan

Batas dibaca dari paket saat ini, bukan salinan lama pada kepesertaan. Dua jalur (Kepesertaan dan Verifikasi Tanggungan)
memakai batas yang sama. Paket Perorangan dan jenis benefit tanpa tanggungan menolak angka selain 0.

### M3, M4, M7 — Tanggungan dari Layanan Saya

Pendaftaran pasien dan kasir mencari tanggungan lewat data keluarga pegawai. `Services/BenefitDependentFamilyLinker.cs`
mencari anggota keluarga dengan NIK yang sama, atau membuatnya. Pemanggilnya ada dua: saat SDM memverifikasi, dan saat
kepesertaannya menjadi aktif. Yang kedua membuat anak Novi, yang diverifikasi sebelum perbaikan ini, ikut dikenali.

### M5 — Plafon dan kelas kamar menurut golongan

`Services/BenefitPlanCoverageResolver.cs` mencocokkan golongan dan jenis kepegawaian dengan aturan paket. Golongan dibaca
dari penetapan gaji utama yang berlaku. Persetujuan gaji hanya disyaratkan bila
`Payroll:Policy:RequireApprovedSalaryAssignment` menyala (bawaan mati), sama dengan aturan Penggajian.

Kepesertaan yang sudah aktif tidak ikut berubah bila aturannya diubah kemudian.

### M11 — Tanggungan berhenti sebagai Draf

Server menyimpan pendaftaran dari SDM sebagai Draf dan menyediakan langkah "ajukan verifikasi", tetapi tidak satu layar pun
memanggilnya. Dialog bahkan menjanjikan status "Menunggu Verifikasi". Kini satu kali tekan Daftarkan menjalankan keduanya.

### M12, M13 — Katalog paket

Controller paket tidak menerjemahkan galat aturan bisnis; `HrDomainExceptionFilter` dipasang seperti pada controller K3RS.
Menonaktifkan aturan golongan dulu menghapus barisnya, sedangkan indeks uniknya tetap menghitung baris terhapus. Kini
barisnya hanya dinonaktifkan, dan baris yang terlanjur terhapus dipakai lagi.

### M14 — Penetapan gaji

Form menormalkan data pilihan beberapa kali, sehingga nominal gaji terbungkus tiga lapis dan terbaca kosong. Layar lalu
menulis "Gaji Dasar belum dikonfigurasi" dan mematikan tombol Simpan. `unwrapSelectOption` di
`utils/hr/master-data/workforce/workforce-editor-utils.jsx` mengambil data asli dari server.

Tombol **Setujui** hanya muncul bila kebijakan persetujuan gaji menyala, karena penetapan aktif sudah sah tanpa persetujuan
(`PAY-BE-FIX-008`). Tanpa tombol ini, kebijakan itu tidak bisa dinyalakan.

### M15, M16 — Rekening payroll

- Endpoint verifikasi sudah ada sejak `HRD-DEC-052`, tetapi tidak ada tombolnya. Form malah menawarkan centang "Rekening
  terverifikasi" yang selalu ditolak server; centang itu disembunyikan.
- Saat pembuat rekening mencoba memverifikasi sendiri, layar menampilkan kode `SELF_VERIFICATION_PROHIBITED`. Kini
  kalimatnya yang tampil.
- Berlaku untuk Master Karyawan dan Master Dokter.

### M18 — Tanggal lahir

Kolom tanggal lahir di data keluarga bertipe `date`, sedangkan di tanggungan `timestamptz`. Basis data menolak penyimpanan,
lalu semua galat simpan diberi pesan "sudah terdaftar". Penangkapnya kini hanya mengenali data kembar dan bentrok kunci.

---

## 3. Berkas yang berubah

| Repository | Berkas |
| --- | --- |
| Backend, baru | `Services/BenefitPlanCoverageResolver.cs`, `Services/BenefitDependentFamilyLinker.cs`, `Tests/…/BenefitMembershipRulesTests.cs` |
| Backend, diubah | `Constants/HrBenefitConstants.cs`; `Controllers/BenefitPlanController.cs`; `DTOs/BenefitPlanDtos.cs`; `DTOs/EmployeeBenefitEnrollmentDtos.cs`; `Services/` BenefitEnrollment, BenefitInHouse, BenefitPlan, EmployeeBenefitDependent, EmployeeBenefitEnrollment; `MasterData/PayrollAndBenefit/Controllers/BenefitPlanController.cs`; `WorkforceCore/Controllers/WfpBankAccountController.cs` (teks pesan) |
| Frontend, baru | `lib/hooks/hr/workforce-profile/use-workforce-approval-action.js`, `tests/unit/hr-benefit-membership.test.mjs` |
| Frontend, diubah | Form dan daftar paket; rincian, daftar, dan kolom Kepesertaan beserta hook dan slice-nya; dasbor manfaat; konstanta benefit; `workforce-profile-dashboard.jsx`; hook detail karyawan dan dokter; tiga konfigurasi editor profil; `workforce-editor-utils.jsx`; `workforce-profile-all.jsx` |

---

## 4. Uji ulang

Hasil K-01 s.d. K-16 ada di bagian 10 dokumen planning. Uji yang khusus untuk perbaikan ini:

| Perbaikan | Bukti |
| --- | --- |
| M3 | Aqila (diverifikasi sebelum perbaikan) dan Dimas (sesudahnya) sama-sama terbaca `VERIFIED` di pencarian pendaftaran pasien |
| M5 | Wulan (Supervisory) aktif Rp20.000.000 Kelas 1; Novi (kontrak, tanpa aturan) Rp15.000.000 |
| M6 | Hadi, masuk 11 Desember 2026, ditolak: "berlaku mulai 11 Maret 2027" |
| M13 | Aturan yang terlanjur terhapus bisa ditambah lagi, diubah, lalu dinonaktifkan |
| M14 | Gaji Novi dan Wulan tersimpan dari layar; tombol Setujui diuji dengan kebijakan tiruan menyala dan kiriman dicegat |
| M15 | Yudha ditolak 403 dengan kalimat yang jelas; Hartini memverifikasi dua rekening |
| M18 | Suami Endang terdaftar, terverifikasi, lalu diakhiri |
