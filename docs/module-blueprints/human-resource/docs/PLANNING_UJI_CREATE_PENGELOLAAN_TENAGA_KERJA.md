# Planning — Uji Create Pengelolaan Tenaga Kerja (data nyata, termasuk perbaikan yang menghalangi)

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengelolaan Tenaga Kerja (5 grup, 19 menu) |
| Repository terdampak | `NewQuilvianSystemBackend` dan `QuilvianSystemFrontendDev`. Tanpa migration |
| Lingkungan | Frontend `http://localhost:3000` (`HamzahV2`, HEAD `83bc2d501`), backend `https://localhost:7184` (`MHamzah`, HEAD `e187f2f0`), DB dev `QuilvianNewDevHamzah` |
| Status | **Disetujui, diperbaiki, dan diuji 15 Desember 2026** — 24 dari 24 langkah lulus. Backend `:7184` sudah dibangun ulang dan dinyalakan lagi malam itu juga. Hasil di bagian 10 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (masalah dicatat di Plan & Repair nomor 048 → perbaikan → uji ulang) |

---

## 1. Latar belakang

Penjadwalan & Kehadiran sudah lulus uji create
([PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md](PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md)). Kelompok berikutnya
adalah Pengelolaan Tenaga Kerja: cuti, lembur, dan perjalanan dinas (SPPD).

Bedanya dengan kelompok sebelumnya: di sini pemeriksaan kode dan basis data sudah membuktikan bahwa **beberapa tombol
pasti gagal simpan, dan beberapa lainnya berhasil tetapi tidak mengubah saldo**. Karena itu perbaikannya dikerjakan
lebih dulu, baru diuji.

### 1.1 Kondisi data DB dev (dibaca 15 Desember 2026, baca-saja)

| Data | Jumlah | Arti |
| --- | ---: | --- |
| SPPD, uang muka, settlement, klaim non-trip | 0 | Seluruh grup SPPD belum pernah tersimpan satu kali pun |
| Master SPPD: jenis perjalanan, zona, kebijakan, kategori biaya, tarif | 0 | **Penghalang** SPPD, tarif, dan klaim |
| Penyesuaian saldo cuti, alasan penyesuaian | 0 | Menu Penyesuaian Saldo Cuti belum bisa dipakai |
| Alur persetujuan penyesuaian cuti (`LEAVE_ADJUSTMENT`) | Tidak ada | **Penghalang** saat draf diajukan |
| Aturan sisa cuti ke tahun berikutnya | 0 | Tutup tahun belum punya aturan |
| Tiket libur pengganti lembur (CTO) | 0 | Belum pernah terbit |
| Pegawai yang punya saldo cuti 2026 | 46 | Hanya **1** di antaranya ada di buku yang dibaca tombol Tutup Tahun |
| Periode lembur | 2 | November dan Desember 2026, keduanya masih terbuka |

### 1.2 Temuan analisis

Path berikut relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/`, kecuali yang diawali `FE:`.

**Perjalanan dinas (SPPD)**

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Master kosong, lalu server mengisi ID acak. Basis data menolak karena ID itu tidak ada | `BusinessTravelRequestService.cs:214`, `MstTravelAllowanceRateService.cs:135-144,185`, `DirectExpenseClaimService.cs:340` | Buat SPPD, tambah tarif, dan klaim non-trip **selalu gagal** |
| T2 | Pemohon SPPD selalu akun yang masuk, dan hanya dua jabatan SDM yang punya izin membuat | `BusinessTravelRequestsController.cs:43-47` | Perawat atau dokter tidak bisa dibuatkan SPPD |
| T3 | Rincian nota dan foto struk settlement tidak disimpan. Hanya totalnya yang masuk | `TravelSettlementService.cs:130,185` | Keuangan memverifikasi tanpa melihat satu nota pun |
| T4 | Batas uang muka 80% dihitung per pengajuan. Satu SPPD boleh diajukan berkali-kali, pengaju boleh menyetujui sendiri, dan Keuangan bisa mengesahkan sebelum atasan. Klaim non-trip juga bisa diverifikasi tanpa atasan | `TravelAdvanceRequestService.cs:89`, `AdvanceApprovalAndVoucherService.cs:40-51`, `ExpenseVerificationAndPaymentService.cs:35` | Dua pengajuan 80% berarti uang keluar 160% dari anggaran |
| T5 | SPPD yang disetujui hanya dicatat di tabelnya sendiri. Rekap presensi tidak membacanya | `TravelAttendanceAndRosterLockService.cs:61` | Pegawai yang dinas tampil Tidak Ada Scan, lalu menjadi **Absen** saat periode ditutup |
| T6 | Pembekuan hak SPPD hanya melihat settlement yang sudah diserahkan | `TravelBudgetAndConflictValidationService.cs:28` | Terbalik: yang tidak pernah melapor tetap bebas, yang sudah melapor bisa dibekukan karena Keuangan lambat |

**Cuti.** T7 s.d. T10 punya satu penyebab: sistem memakai dua buku saldo. Saldo yang dilihat dan dipakai pegawai ada di
`WfpLeaveBalance`. Fungsi-fungsi berikut membaca dan menulis buku lain, `TrxLeaveBalanceLedger`, yang hampir kosong.

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T7 | Persetujuan Cuti Staf tidak melewati alur persetujuan. Saldo dianggap 0, dan daftarnya berisi semua pengajuan se-rumah sakit | `LeaveApprovalService.cs:185,205,271`, `LeaveBalanceLedgerService.cs:330` | Setujui cuti tahunan gagal "saldo tidak mencukupi". Tolak berhasil, tetapi saldo tetap tertahan dan tugas di Kotak Persetujuan tidak tertutup |
| T8 | Panggilan kembali cuti memulihkan saldo di buku yang salah | `LeaveRecallWorkflowService.cs:296` | Terbukti: Novi dipanggil kembali dua kali (3 hari), saldonya tetap 8, seharusnya 11 |
| T9 | Tombol **Sesuaikan** di Manajemen Saldo Staf mengirim ID kosong ke tiga kolom wajib | `LeaveBalanceLedgerService.cs:543` | Selalu gagal. Jalur ini juga tidak melewati persetujuan |
| T10 | Tombol **Carry-Forward Tutup Tahun** membaca buku yang hampir kosong | `LeaveCarryForwardProcessorService.cs:1959` | Bila ditekan 31 Desember, 45 dari 46 pegawai tidak mendapat sisa cuti, tanpa pesan galat |
| T11 | Kepala unit boleh mengusulkan panggilan kembali, tetapi tidak punya izin melihat daftar staf yang sedang cuti | `FE: leave-recalls-view.jsx`, `SysAccessPolicy` | Tombol Panggil Kembali tidak pernah muncul bagi kepala unit |

**Lembur**

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T12 | Otorisasi Direktur Medik menyimpan ID akun ke kolom yang meminta ID pegawai | `MedicalDirectorOvertimeEscalationService.cs:130` | **Selalu gagal**. Lembur darurat di atas 4 jam tidak bisa dilanjutkan |
| T13 | Pegawai bisa memilih kompensasi Libur Pengganti, tetapi tidak ada tombol yang menerbitkan tiketnya, dan penerbitannya pun akan ditolak basis data | `CompensatoryTimeOffService.cs:143` | Pegawai tidak mendapat uang lembur dan tidak mendapat libur |
| T14 | Dari 8 parameter Kebijakan Lembur, hanya batas harian dan mingguan yang dipakai server. Sisanya masih ditulis tetap di kode | `OvertimeQuotaEnforcementGuard.cs:34` | Mengubah pembulatan, toleransi, masa berlaku CTO, atau cut-off tidak berpengaruh |

**Izin**

| No | Temuan | Dampak |
| ---: | --- | --- |
| T15 | Belum ada jabatan yang boleh membatalkan SPPD, mencairkan uang muka, atau membayar klaim | Tombolnya tidak muncul untuk siapa pun |
| T16 | Bagian SDM memegang langkah Keuangan (sahkan uang muka, verifikasi settlement dan klaim), sedangkan Manajer Finance tidak punya izin SPPD sama sekali | Aturan dua pintu `HRD-DEC-189` tidak berjalan |
| T17 | Otorisasi Direktur Medik dipegang dua jabatan SDM, bukan direksi. Jabatan Direktur Medik belum ada di data | Staf administrasi bisa mengesahkan lembur darurat |

### 1.3 Contoh di rumah sakit

**Hari ini:** Novi (perawat Rawat Inap) sedang cuti tiga hari ketika bangsal penuh, lalu dipanggil kembali bekerja. Sistem
menampilkan "saldo dipulihkan", tetapi saldo cutinya tidak bertambah. Minggu berikutnya Novi ditugaskan mengantar pasien
rujukan ke Bandung. Yudha (Staf Administrasi Kepegawaian) tidak bisa membuatkan SPPD atas nama Novi. Saat mencoba untuk
dirinya sendiri pun, SPPD gagal disimpan.

**Sesudah:** hari cuti yang batal langsung kembali ke saldo Novi. Yudha membuat SPPD atas nama Novi, dan Endang (Kepala
Ruangan) menyetujuinya. Uang muka disahkan Hartini (Kepala Bagian SDM) lalu Manajer Finance, dan rekap presensi Novi
tercatat Bertugas. Sepulang dinas, nota dan fotonya terbaca oleh Keuangan sampai selisihnya ditutup.

---

## 2. Tujuan

Membuat 19 menu Pengelolaan Tenaga Kerja benar-benar bisa dipakai, lalu membuktikannya dengan data sungguhan: dokumen
tersimpan, uang dan saldo cuti bergerak dengan angka yang benar, dan setiap langkah dikerjakan jabatan yang tepat.

---

## 3. Gambaran layar

### 3.1 Form SPPD: pegawai yang bertugas (field baru)

```text
┌─ Rute & Agenda ────────────────────────────────────────────────────┐
│ Pegawai yang Bertugas *  [ Novi Ariyanti, A.Md.Kep.           ▾ ]  │
│                          terisi akun sendiri; bisa diganti petugas │
│ Keperluan Dinas *        [ Pendampingan pasien rujukan           ] │
│ Kota Asal * [ Jakarta ]          Kota Tujuan * [ Bandung ]         │
│ Zona Tujuan * [ Zona 2 — Nasional ▾ ]   Pusat Biaya [ Rawat Inap ▾]│
│ Berangkat * [ 28/12/2026 ]       Pulang * [ 29/12/2026 ]           │
│ ⓘ Persetujuan dikirim ke atasan langsung Novi: Ns. Endang P.       │
└────────────────────────────────────────────────────────────────────┘
```

### 3.2 Tutup tahun cuti: pratinjau lebih dulu

```text
┌─ Tutup Tahun Cuti 2026 → 2027 ─────────────────────────────────────┐
│ Sisa cuti dibawa paling banyak 6 hari, berlaku sampai 30 Juni 2027 │
│                                                                    │
│  Pegawai diproses   46      Dibawa ke 2027   … hari                │
│  Dilewati            …      Hangus           … hari                │
│                                                                    │
│  Pegawai                Sisa 2026   Dibawa   Hangus                │
│  Ns. Endang Purwanti        12         6        6                  │
│  …                                                                 │
│ ⚠ Baru bisa dijalankan mulai 31 Desember 2026.                     │
│                                   [ Tutup ]  [ Jalankan ] (mati)   │
└────────────────────────────────────────────────────────────────────┘
```

Dialog yang sama dipakai tombol Kedaluwarsa 30 Juni.

### 3.3 Manajemen Saldo Staf: Sesuaikan menjadi jalan pintas

```text
Manajemen Saldo Staf ── [Sesuaikan] ──▶ Penyesuaian Saldo Cuti
                                        └ draf terbuka, saldo Novi sudah terpilih
                                        └ isi hari, alasan, dasar SK ─▶ Ajukan ─▶ atasan menyetujui ─▶ saldo berubah
```

### 3.4 Alur data uji

```text
SPPD Yudha ─▶ Hartini setujui ─▶ uang muka 80% ─▶ Hartini ─▶ Manajer Finance ─▶ cair
                  │                                                              │
                  └▶ rekap presensi "Bertugas"      settlement + nota ◀──────────┘
                                                        └▶ verifikasi ─▶ setor balik ─▶ Selesai

Cuti Novi ─▶ Endang setujui ─▶ Endang panggil kembali ─▶ Hartini setujui ─▶ saldo Novi bertambah

Lembur darurat 5 jam ─▶ Direktur Utama beri otorisasi ─▶ Yudha verifikasi ─▶ tiket libur pengganti terbit
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Urutan kerja | **Perbaiki 13 masalah pada bagian 5.1 dulu**, dicatat di PLAN-REPAIR-048, baru uji 24 langkah | Uji dulu; sebagian besar langkah SPPD dan cuti berhenti di langkah pertama |
| 2 | Penulisan data | **Data sungguhan ke DB dev lewat layar** (Chrome headed), sama seperti kelompok sebelumnya | Mencegat kiriman; tidak membuktikan data tersimpan |
| 3 | Buku saldo cuti yang dipakai | **Satu buku saja**: saldo yang dilihat pegawai (`WfpLeaveBalance` dan riwayatnya). `HRD-DEC-110` menyebut tabel `TrxLeaveBalanceLedger`, tetapi pengajuan cuti, pembatalan, dan layar saldo sudah memakai buku pertama | Memindahkan semua fungsi ke buku kedua; mengubah lebih banyak bagian yang sekarang sudah benar |
| 4 | Master SPPD | **Diisi otomatis saat server menyala** (isi pada 5.2), sama seperti alur persetujuan SPPD. Go-live tidak perlu mengisi ulang, dan isian yang sudah diubah admin tidak ditimpa | Mengisi DB dev lewat SQL; harus diulang manual saat go-live |
| 5 | SPPD untuk pegawai di luar SDM | **Petugas SDM memilih pegawai yang bertugas.** Persetujuan tetap ke atasan langsung pegawai itu | Semua pegawai mengajukan sendiri dari Layanan Saya; perlu layar baru dan pembatasan data per pegawai |
| 6 | Pemisahan SDM dan Keuangan | **Manajer Finance** mengesahkan dan mencairkan uang muka, memverifikasi dan menutup settlement, serta memverifikasi dan membayar klaim. Izin itu **dicabut dari dua jabatan SDM** (`HRD-DEC-189`). Pintu atasan tetap di Kepala Bagian SDM | Izin SDM dibiarkan; satu orang bisa mengajukan dan mengesahkan uangnya sendiri |
| 7 | Otorisasi lembur darurat | Beri ke **Direktur Utama** karena jabatan Direktur Medik belum ada, dan cabut dari Staf Administrasi Kepegawaian. Kepala Bagian SDM tetap boleh, sesuai `HRD-DEC-117` | Menunggu jabatan Direktur Medik dibuat |
| 8 | Tombol Sesuaikan (T9) | **Jadikan jalan pintas** ke form Penyesuaian Saldo Cuti, sehingga hanya ada satu jalur dan selalu lewat persetujuan | Memperbaiki jalur langsung tanpa persetujuan |
| 9 | Tutup tahun (T10) | **Pakai mesin resmi yang sudah ada**, dengan pratinjau dan pembatalan. Perlu selesai sebelum 31 Desember 2026 | Tombol dimatikan dulu dan dikerjakan terpisah; risikonya terlewat pada 31 Desember |
| 10 | Libur pengganti (T13) | **Tiket terbit otomatis** saat lembur diverifikasi, sesuai `HRD-DEC-118` (8 jam = 1 hari, berlaku 90 hari) | Pilihan Libur Pengganti disembunyikan sampai dikerjakan terpisah |
| 11 | Penyetuju penyesuaian saldo cuti | **Atasan langsung pembuat draf**: Yudha → Hartini; Hartini → Manajer HR | Dua tahap sampai Direktur Utama; terlalu berat untuk koreksi 1–2 hari |
| 12 | Aksi yang tidak bisa dibatalkan | Tutup periode cuti **hanya November 2026** (tidak ada cuti). Tutup lalu buka periode lembur **November 2026**. **Serahkan ke Payroll tidak dijalankan**, kirimannya dicegat. Tutup tahun hanya pratinjau, kecuali satu pegawai uji yang langsung dibalik | Dijalankan pada Desember; mengunci data yang masih berjalan |
| 13 | Saldo Novi yang kurang 3 hari | **Dikoreksi lewat langkah uji P-15** (+3 hari), sehingga uji sekaligus memperbaiki datanya | Dibiarkan |
| 14 | Izin | Dipasang lewat skrip gabung yang menyimpan cadangan. Seluruh jabatan pada 5.3 sudah diperiksa dan tidak punya izin tersembunyi, jadi aman disimpan lewat Akses Role. Peran SuperAdmin tidak disentuh | – |
| 15 | Bila ada masalah baru | Tidak bisa simpan atau 5xx langsung diperbaiki; masalah kecil dicatat. Menyalakan ulang backend `:7184` ditanyakan dulu | Berhenti di setiap kegagalan |

---

## 5. Isi

### 5.1 Perbaikan sebelum uji (PLAN-REPAIR-048)

| No | Masalah | Prioritas | Perbaikan | Sisi |
| --- | --- | :---: | --- | :---: |
| M1 | SPPD, tarif, dan klaim selalu gagal (T1) | P0 | Master terisi otomatis. Bila master tetap kosong, server menolak dengan pesan yang jelas, bukan mengisi ID acak | BE |
| M2 | SPPD hanya untuk petugas SDM sendiri (T2) | P1 | Field Pegawai yang Bertugas. Pengajuan dikirim atas nama pegawai itu ke atasannya | BE, FE |
| M3 | Nota settlement hilang (T3) | P0 | Nota dan foto struk disimpan, lalu tampil di rincian dengan tombol unduh | BE, FE |
| M4 | Uang muka ganda dan tanpa pemisahan (T4) | P1 | Satu uang muka aktif per SPPD. Pengaju tidak boleh menyetujui sendiri. Keuangan hanya sesudah atasan, dan tidak boleh melebihi yang diminta. Aturan urutan yang sama untuk klaim | BE |
| M5 | Hari dinas tidak masuk presensi (T5) | P1 | SPPD yang disetujui menandai rekap presensi Bertugas; pembatalan melepasnya | BE |
| M6 | Pembekuan terbalik (T6) | P2 | Dibekukan bila SPPD yang disetujui sudah berakhir lebih dari 14 hari tanpa settlement | BE |
| M7 | Persetujuan Cuti Staf (T7) | P0 | Setujui, minta revisi, dan tolak diteruskan ke alur persetujuan resmi. Daftar hanya berisi pengajuan yang menunggu akun itu. Catatan mitigasi staf tetap disimpan | BE |
| M8 | Saldo tidak pulih saat dipanggil kembali (T8) | P0 | Pemulihan memakai buku saldo pegawai, dan tidak bisa dobel | BE |
| M9 | Tombol Sesuaikan (T9) | P0 | Jalan pintas ke draf Penyesuaian. Endpoint lama menjawab dengan petunjuk | BE, FE |
| M10 | Tutup Tahun dan Kedaluwarsa (T10) | P0 | Memakai mesin resmi dengan pratinjau. Tombol Jalankan terbuka mulai 31 Desember dan 30 Juni | BE, FE |
| M11 | Otorisasi Direktur Medik (T12) | P0 | Menyimpan ID pegawai direktur | BE |
| M12 | Tiket libur pengganti tidak terbit (T13) | P1 | Terbit saat lembur terverifikasi, masuk ke buku saldo pegawai dengan jenis cuti Cuti Pengganti Lembur | BE |
| M13 | Keterangan layar yang sudah tidak benar | P4 | "Foto nota belum dapat diunggah" pada settlement dan "Koreksi Kuasa HR belum dapat dibuat" pada Koreksi Presensi dihapus. Keduanya sudah tersedia | FE |

### 5.2 Data master yang diisi otomatis

Nilai berikut **usulan** dan perlu dikonfirmasi rumah sakit.

| Master | Isi | Dasar |
| --- | --- | --- |
| Jenis perjalanan | Perjalanan Dinas Umum | Form belum menyediakan pilihan jenis |
| Zona tujuan | Zona 1 Lokal/Dalam Provinsi, Zona 2 Nasional, Zona 3 Internasional | `HRD-DEC-190` |
| Kebijakan | Uang muka paling banyak 80%, settlement paling lambat 7 hari | `HRD-DEC-189`, `HRD-DEC-191` |
| Kategori biaya dinas | Uang Harian, Transportasi, Penginapan, Biaya Lain (boleh tanpa nota) | `HRD-DEC-192` |
| Kategori klaim non-trip | Transportasi & Kurir, Konsumsi Rapat, Pembelian Cito, Lain-lain | Contoh pada form klaim |
| Alur persetujuan | Penyesuaian Saldo Cuti: atasan langsung pembuat | Keputusan 11 |
| Jenis cuti | Cuti Pengganti Lembur | `HRD-DEC-118` |

Yang diisi lewat layar sebagai bagian uji: tarif uang harian per zona (P-03), alasan penyesuaian cuti, dan aturan sisa
cuti (P-14).

### 5.3 Izin yang diubah

| Jabatan | Ditambah | Dicabut |
| --- | --- | --- |
| Manajer Finance | `BusinessTravelRequest:Read`; `BusinessTravelAdvance:Read, ApproveFinance, Disburse`; `BusinessTravelSettlement:Read, Verify, Close`; `DirectExpenseClaim:Read, Verify, Pay` | – |
| Kepala Bagian SDM | `BusinessTravelRequest:Cancel`; `LeaveAdjustment:Submit, Cancel`; `LeaveCarryForwardRun:Expire, Reverse` | `BusinessTravelAdvance:ApproveFinance`; `BusinessTravelSettlement:Verify, Close`; `DirectExpenseClaim:Verify` |
| Staf Administrasi Kepegawaian | `BusinessTravelRequest:Cancel`; `LeaveAdjustment:Cancel` | `BusinessTravelAdvance:Approve, ApproveFinance`; `BusinessTravelSettlement:Verify, ApproveMissingReceipt`; `DirectExpenseClaim:Approve, Verify`; `OvertimeApproval:MedicalDirectorApprove` |
| Direktur Utama | `OvertimeApproval:MedicalDirectorApprove` | – |
| Kepala Ruangan dan 6 kepala unit lain yang boleh mengusulkan panggilan kembali | `LeaveCalendar:Read` | – |

### 5.4 Langkah uji

Sebuah langkah **berhasil** bila pesan sukses tampil, tidak ada 5xx atau galat halaman, data tetap ada sesudah halaman
dimuat ulang, dan angkanya cocok di DB. Y = Yudha, H = Hartini, E = Endang, N = Novi, F = Bambang Wijaya (Manajer
Finance), D = dr. Hendra (Direktur Utama).

Sesudah izin pada 5.3 dipasang, Yudha tidak lagi melihat tombol setujui. Aturan "pengaju tidak boleh menyetujui sendiri"
karena itu juga dibuktikan lewat unit test.

**A. Pengaturan**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-01 | Pengaturan Penjadwalan | Ubah jeda istirahat 11 → 12 jam, simpan, kembalikan ke 11 | Isi 7 jam | H | Nilai bertahan sesudah dimuat ulang; akhir uji kembali 11 |
| P-02 | Pengaturan Kebijakan Lembur | Ubah batas mingguan 18 → 17 jam, kembalikan ke 18 | Batas mingguan di bawah batas harian | H | Tersimpan; akhir uji kembali 18 |
| P-03 | Matriks Tarif & Kebijakan SPPD | Tambah tarif Zona 1 Rp250.000, Zona 2 Rp500.000, Zona 3 Rp1.500.000 | Nominal 0; kode kosong | H | Peringatan "Tarif resmi belum diatur" hilang |

**B. Perjalanan dinas**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-04 | Formulir SPPD | Y ke Bandung 21–22 Des, Zona 2: tiket 1.200.000, hotel 900.000, lain 100.000 → simpan draf → ubah → ajukan | Pulang sebelum berangkat; tanggal bentrok dengan SPPD lain | Y | Uang harian 2 × 500.000; total **3.200.000**; status Menunggu Persetujuan |
| P-05 | Kotak Persetujuan | Setujui SPPD P-04, unduh surat tugas | – | H | Disetujui; anggaran 3.200.000; rekap presensi Y 21–22 Des Bertugas |
| P-06 | Pusat Penugasan | Buat SPPD **atas nama Novi** 28–29 Des, Zona 1 → ajukan → setujui | – | Y, E | Masuk ke kotak Endang, bukan Hartini |
| P-07 | Uang Muka | Ajukan **2.560.000** (80%) → setujui → sahkan → cairkan dengan nomor referensi | 2.600.000; pengajuan kedua; Y menyetujui sendiri; F mengesahkan sebelum H; tanpa nomor referensi | Y, H, F | Sudah Cair; SPPD menjadi Uang Muka Cair |
| P-08 | Settlement | Nota 2.300.000 dengan foto, tanpa nota 150.000 → ajukan | Tanpa nota 160.000; alasan kurang dari 15 karakter | Y | Total 2.450.000; Lebih Bayar **110.000**; nota dan foto tampil di rincian |
| P-09 | Settlement | Deklarasi susulan 50.000 → setujui | Y menyetujui deklarasinya sendiri | Y, H | Total 2.500.000; Lebih Bayar **60.000** |
| P-10 | Settlement | Verifikasi 2.500.000 → tutup dengan nomor setor balik | Tutup tanpa nomor | F | SPPD Selesai; uang muka Sudah Dipertanggungjawabkan |
| P-11 | Pusat Penugasan | Batalkan SPPD Novi yang sudah disetujui | Alasan kurang dari 15 karakter | Y | Dibatalkan; tanda Bertugas lepas dari rekap |
| P-12 | Klaim Non-Trip | Kurir sampel darah 175.000 → setujui → verifikasi 170.000 → bayar | Nota bulan November; Y menyetujui sendiri | Y, H, F | Sudah Dibayar 170.000 |
| P-13 | Radar Keterlambatan, Dasbor | SPPD Novi bertanggal 27–28 November dibuat lewat API lalu disetujui | Buat SPPD baru untuk Novi | Y | Tampil terlambat 17 hari atau lebih; SPPD baru ditolak karena dibekukan; terbuka lagi sesudah settlement selesai |

**C. Cuti**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-14 | Data Master | Isi 3 alasan: Koreksi Pemulihan Cuti, Saldo Awal Pegawai, Koreksi Salah Input. Isi aturan sisa cuti: paling banyak 6 hari, sampai 30 Juni | Nama kosong | Y | Tampil sebagai pilihan di form penyesuaian |
| P-15 | Penyesuaian Saldo Cuti | Draf +3 hari untuk Novi, dasar dua nomor panggilan kembali → ajukan → setujui | 0 hari; tanggal di luar 2026 | Y, H | Saldo Novi 2026 dari 8 menjadi **11** |
| P-16 | Manajemen Saldo Staf | Tekan **Sesuaikan** pada saldo Novi → draf −1 hari → batalkan | Kurangi melebihi saldo | Y | Saldo Novi sudah terpilih; sesudah batal saldo tetap |
| P-17 | Persetujuan Cuti Staf | Y mengajukan cuti 1 hari kerja → H menyetujui dari menu ini | Alasan tolak kosong | Y, H | Saldo Y dari 12 menjadi 11; tugas di Kotak Persetujuan ikut tertutup |
| P-18 | Pemanggilan Darurat | Novi cuti 2 hari kerja mulai hari uji → E memanggil kembali pada hari kedua → H menyetujui | Tanggal di luar rentang cuti; panggilan kedua untuk cuti yang sama | N, E, H | Saldo Novi berkurang 2, lalu bertambah 1 |
| P-19 | Rekonsiliasi Cuti | Lihat Desember, lalu tutup **November 2026** | – | H | November ditutup dengan 0 permohonan; Desember tidak berubah |
| P-20 | Manajemen Saldo Staf | Pratinjau Tutup Tahun. Jalankan lewat API hanya untuk Endang, lalu balikkan | Jalankan sebelum 31 Desember dari layar | H | Pratinjau memuat 46 pegawai. Endang: dibawa 6, hangus 6, lalu saldo kembali seperti semula |

**D. Lembur**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-21 | Eskalasi Direktur Medik | Novi klaim lembur darurat 5 jam, kompensasi Libur Pengganti → D memberi otorisasi. Klaim kedua ditolak D | Alasan kosong | N, D | Klaim pertama Menunggu Verifikasi, klaim kedua Ditolak |
| P-22 | Saldo Cuti Pengganti | Y menyelesaikan verifikasi 240 menit dengan nomor logbook → tiket terbit. H menjalankan Proses Kedaluwarsa | – | Y, H | Tiket 4 jam (**0,5 hari**) berlaku 90 hari, tampil untuk SDM dan Novi; 0 tiket hangus |
| P-23 | Rekonsiliasi Lembur | Tutup **November 2026** → buka kembali. Serahkan ke Payroll dicegat | Alasan buka terlalu pendek | H | Terkunci lalu terbuka kembali |

**E. Izin dan menu baca-saja**

| No | Menu | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| P-24 | Semua 19 menu | Buka setiap menu, termasuk Koreksi Presensi (hanya daftar), dan periksa tombol per jabatan | Y, H, F, E, N | Tidak ada 4xx/5xx. F hanya melihat tombol Keuangan, SDM tidak lagi melihatnya, N tidak melihat menu ini |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/BusinessTravelManagement/Seeders/TravelMasterDataSeeder.cs` | Master SPPD dan kategori biaya (5.2), tidak menimpa isian admin |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/LeaveManagement/Seeders/LeaveManagementDefaultsSeeder.cs` | Alur persetujuan penyesuaian saldo dan jenis cuti Cuti Pengganti Lembur |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/TravelMoneyRulesTests.cs` | Uji M1 s.d. M6 |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/LeaveSingleBalanceTests.cs` | Uji M7 s.d. M10 |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/OvertimeEscalationAndCtoTests.cs` | Uji M11 dan M12 |
| `QuilvianSystemFrontendDev/src/components/features/hr/leave/LeaveCarryForwardDialog.jsx` | Dialog pratinjau tutup tahun dan kedaluwarsa |
| `QuilvianSystemFrontendDev/src/utils/hr/leave/leave-carry-forward-utils.js` | Ringkasan pratinjau dan tanggal boleh dijalankan |
| `QuilvianSystemFrontendDev/tests/unit/hr-leave-carry-forward.test.mjs`, `tests/unit/business-travel-assignee.test.mjs` | Uji util dan isi kiriman SPPD |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/ptk-1215-*` | Skrip uji, cadangan izin, dan ID data yang terbentuk (di-gitignore) |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-048-uji-create-pengelolaan-tenaga-kerja.md` | Register M1–M13 dan temuan baru dari uji |

### 6.2 File yang diubah — backend

Path relatif terhadap `NewQuilvianSystemBackend/`; `HR/` = `Areas/Corporate/HumanResource/`.

| File | Perbaikan |
| --- | :---: |
| `HR/BusinessTravelManagement/Services/BusinessTravelRequestService.cs`, `DTOs/BusinessTravelDtos.cs`, `Controllers/BusinessTravelRequestsController.cs` | M1, M2 |
| `HR/BusinessTravelManagement/Services/MstTravelAllowanceRateService.cs` | M1 |
| `HR/BusinessTravelManagement/Services/DirectExpenseClaimService.cs`, `ExpenseVerificationAndPaymentService.cs` | M1, M4 |
| `HR/BusinessTravelManagement/Services/TravelSettlementService.cs`, `MissingReceiptDeclarationService.cs` | M3 |
| `HR/BusinessTravelManagement/Services/TravelAdvanceRequestService.cs`, `AdvanceApprovalAndVoucherService.cs` | M4 |
| `HR/BusinessTravelManagement/Services/TravelAttendanceAndRosterLockService.cs` | M5 |
| `HR/BusinessTravelManagement/Services/TravelBudgetAndConflictValidationService.cs` | M6 |
| `HR/LeaveManagement/Services/LeaveApprovalService.cs` | M7 |
| `HR/LeaveManagement/Services/LeaveRecallWorkflowService.cs` | M8 |
| `HR/LeaveManagement/Controllers/LeaveBalanceLedgerController.cs` | M9, M10 |
| `HR/OvertimeManagement/Services/MedicalDirectorOvertimeEscalationService.cs` | M11 |
| `HR/OvertimeManagement/Services/CompensatoryTimeOffService.cs`, `CompensatoryTimeOffExpirationService.cs`, `OvertimeBiometricVerificationService.cs`, `OvertimeDiscrepancyService.cs` | M12 |
| `Program.cs` | Dua baris pendaftaran seeder |

`Program.cs` dan berkas `MasterData/Workflow/*` sedang diubah sesi lain (fitur Kategori Alur Kerja). Perubahan di
`Program.cs` dibuat sekecil mungkin, dan berkas `MasterData/Workflow/*` tidak disentuh.

### 6.3 File yang diubah — frontend

Path relatif terhadap `QuilvianSystemFrontendDev/src/`.

| File | Perbaikan |
| --- | :---: |
| `components/view/hr/travel/unified-travel-create-view.jsx`, `lib/services/hr/business-travel-service.js` | M2 |
| `components/view/hr/travel/unified-travel-settlements-view.jsx`, `modal/SettlementSubmitModal.jsx` | M3, M13 |
| `components/view/hr/leave/leave-balances-admin-view.jsx`, `lib/services/hr/leave-service.js` | M9, M10 |
| `components/view/hr/leave/leave-admin-view.jsx`, `components/features/hr/leave/LeaveAdjustmentDraftModal.jsx` | M9 |
| `components/features/hr/leave/LeaveBalanceAdjustmentModal.jsx` | Dihapus, tidak dipakai lagi (M9) |
| `components/view/hr/attendance/attendance-corrections-view.jsx` | M13 |

Menu tidak berubah. Unit test SPPD yang ada (`business-travel-v28-gates`, `business-travel-v28-status`,
`TravelContractV25Tests`, `TravelSubmitTests`, `TravelWorkflowLifecycleTests`) dijalankan ulang; yang memeriksa perilaku
lama disesuaikan dan disebut di laporan.

### 6.4 Endpoint yang dipakai

#### Corporate - HRD Business Travel Requests

Base URL: `api/v1/hrd/travel/requests`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST, PUT | `/`, `/{id}` | Simpan dan ubah draf. Tambahan field opsional `workforceProfileId` pada POST (M2) | `BusinessTravelRequest:Create`, `:Update` |
| POST | `/{id}/submit` | Ajukan ke atasan pegawai yang bertugas | `BusinessTravelRequest:Create` |
| PUT | `/{id}/cancel` | Batalkan | `BusinessTravelRequest:Cancel` |
| GET | `/{id}/document-pdf` | Surat tugas | `BusinessTravelRequest:Read` |

#### Corporate - HRD Travel Rates & Policies

Base URL: `api/v1/hrd/travel`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET, POST | `/rates` | Lihat dan tambah tarif | `TravelRatePolicy:ViewRate`, `:ManageRate` |
| GET | `/zones`, `/overdue-reports` | Zona dan radar keterlambatan | `TravelRatePolicy:ViewRate`, `:MonitorOverdue` |

#### Corporate - HRD Business Travel Advances

Base URL: `api/v1/hrd/travel/advances`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Ajukan uang muka | `BusinessTravelAdvance:Request` |
| POST | `/{id}/approve`, `/{id}/finance-approve`, `/{id}/disburse` | Atasan, Keuangan, pencairan | `BusinessTravelAdvance:Approve`, `:ApproveFinance`, `:Disburse` |

#### Corporate - HRD Business Travel Settlements

Base URL: `api/v1/hrd/travel/settlements`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/`, `/attachments` | Ajukan settlement, unggah struk | `BusinessTravelSettlement:Submit` |
| POST | `/{id}/missing-receipts`, `/missing-receipts/{itemId}/approve` | Deklarasi tanpa nota dan persetujuannya | `BusinessTravelSettlement:DeclareMissingReceipt`, `:ApproveMissingReceipt` |
| POST | `/{id}/verify`, `/{id}/close` | Verifikasi dan penutupan | `BusinessTravelSettlement:Verify`, `:Close` |

#### Corporate - HRD Direct Non-Trip Expenses

Base URL: `api/v1/hrd/expenses/claims`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Ajukan klaim | `DirectExpenseClaim:Create` |
| POST | `/{id}/approve`, `/{id}/verify`, `/{id}/pay` | Atasan, Keuangan, pembayaran | `DirectExpenseClaim:Approve`, `:Verify`, `:Pay` |

#### Corporate / Human Resource / Leave Management / Leave Adjustment

Base URL: `api/v1/corporate/human-resource/leave/adjustments`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/`, `/{id}/submit`, `/{id}/cancel` | Draf, ajukan, batalkan | `LeaveAdjustment:Create`, `:Submit`, `:Cancel` |

#### Corporate / Human Resource / Leave Management / Leave Carry Forward

Base URL: `api/v1/corporate/human-resource/leave/carry-forward-runs`. Sudah ada, tetapi belum dipakai layar mana pun.

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/preview`, `/expiry/preview` | Pratinjau tanpa mengubah data | `LeaveCarryForwardRun:Read` |
| POST | `/`, `/{id}/execute`, `/{id}/reverse` | Buat, jalankan, balikkan | `LeaveCarryForwardRun:Create`, `:Execute`, `:Reverse` |
| POST | `/expiry/execute` | Hanguskan sisa cuti bawaan | `LeaveCarryForwardRun:Expire` |

#### Cuti dan lembur lainnya

| Tag | Method | Path | Hak akses |
| --- | --- | --- | --- |
| HR Leave - Approvals & Coverage | POST | `…/leave/approvals/{id}/approve`, `/revise`, `/reject` | `LeaveApproval:Approve` |
| HR Leave - Recall Management | POST | `…/leave/recalls`, `/{id}/approve` | `LeaveRecall:Create`, `:Approve` |
| HR Leave - Reconciliations & Close | POST | `…/leave/reconciliations/close-period` | `LeaveReconciliation:Close` |
| HR Overtime - Approvals & Escalations | POST | `…/overtime/approvals/{id}/medical-director-approve`, `/medical-director-reject` | `OvertimeApproval:MedicalDirectorApprove` |
| HR Overtime - Biometric Verification & Discrepancies | POST | `…/overtime/verifications/{realizationId}/verify-biometric`, `/discrepancies/{id}/resolve` | `OvertimeVerificationModern:Verify` |
| HR Overtime - Compensatory Time Off (CTO) | POST | `…/overtime/compensatory-time-off/run-expiry` | `CompensatoryTimeOffModern:Execute` |
| HR Overtime - Period & Retrospective Reconciliation | POST | `…/overtime/periods/{id}/close`, `/reopen` | `OvertimePeriodModern:Close`, `:Reopen` |
| HR Overtime - Settings | PUT | `…/overtime-settings` | `OvertimeSetting:Manage` |

---

## 7. Urutan pengerjaan

| Fase | Isi | Selesai bila |
| ---: | --- | --- |
| 0 | Cek server, cadangkan izin, catat jumlah baris awal, tulis PLAN-REPAIR-048 | Data pembanding tersimpan |
| 1 | Perbaikan SPPD: M1 s.d. M6 | Unit test lulus dan terbukti gagal pada kode lama |
| 2 | Perbaikan cuti: M7 s.d. M10. Didahulukan sebelum lembur karena batas 31 Desember | Sama |
| 3 | Perbaikan lembur dan teks: M11 s.d. M13 | Sama |
| 4 | Pasang izin (5.3), lalu uji A dan B | P-01 s.d. P-13 lulus |
| 5 | Uji C, D, dan E | P-14 s.d. P-24 lulus |
| 6 | Pemeriksaan kode, data sisa, dan hasil pada bagian 10 | Laporan selesai |

Uji memakai backend kedua di `:7185` tanpa proses latar belakang, sehingga server `:7184` tidak disentuh. Build itu ikut
memuat pekerjaan sesi lain yang belum di-commit. Bila tabel Kategori Alur Kerja belum ada di DB dev dan mengganggu, uji
berhenti dan ditanyakan dulu.

Setiap fase ditutup dengan ringkasan singkat di chat.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint dan pemeriksa CSS pada file yang berubah | Tanpa temuan baru |
| 2 | Unit test frontend dibanding baseline | Tidak ada yang baru gagal |
| 3 | Unit test backend SPPD, cuti, dan lembur | Lulus; uji baru terbukti gagal pada kode lama |
| 4 | `npm run build` | Berhasil |
| 5 | Uji browser P-01 s.d. P-24 | Semua lulus, atau sudah diperbaiki dan diuji ulang |
| 6 | Ponsel 390 px: form SPPD, dialog settlement, dialog tutup tahun | Tanpa scroll horizontal halaman |
| 7 | Regresi cuti | Ajukan, setujui dari kotak kepala unit, dan batalkan cuti tetap mengubah saldo dengan benar |
| 8 | Saldo pegawai lain | Dari 46 pegawai, hanya saldo Novi dan Yudha yang berubah |
| 9 | Data Desember | Periode cuti, lembur, dan presensi Desember tetap terbuka |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| SPPD diajukan sendiri oleh pegawai dari Layanan Saya | Butuh layar baru dan pembatasan data; dipilih lewat keputusan 5 |
| Enam parameter lembur yang belum dipakai server (T14) | Mengubah perhitungan lembur yang sudah berjalan; perlu planning sendiri |
| Tarif uang harian per golongan | Form sudah mendukung; nilainya perlu ditetapkan rumah sakit |
| Uang muka 100% untuk tugas darurat kurang dari 24 jam | Disebut `HRD-DEC-189` tetapi belum ada alurnya |
| Serah terima lembur ke Payroll dan potong gaji H+30 | Milik modul Penggajian |
| Jabatan Direktur Medik dan Kasir | Keputusan struktur organisasi rumah sakit |
| Unggah struk klaim non-trip | Server belum menyediakan unggahannya |
| Menjalankan tutup tahun untuk semua pegawai | Dilakukan Bagian SDM pada 31 Desember sesudah pratinjau diperiksa |
| Menghapus data uji | Didaftar di bagian 10 dan menunggu izin |

---

## 10. Hasil implementasi

Dikerjakan dan diuji 15 Desember 2026. Seluruh keputusan bagian 4 memakai rekomendasi. Perbaikannya tercatat di
[plan-repair-048](plan-repair/plan-repair-048-uji-create-pengelolaan-tenaga-kerja.md): 13 yang direncanakan, ditambah 7
yang ditemukan saat pengerjaan.

### 10.1 Hasil langkah uji

| No | Hasil | Angka yang tercatat |
| --- | :---: | --- |
| P-01 | Lulus | Jeda istirahat 11 → 12 → 11 jam; 7 jam ditolak |
| P-02 | Lulus | Batas mingguan 18 → 17 → 18 jam; di bawah batas harian ditolak |
| P-03 | Lulus | Tarif Rp250.000, Rp500.000, Rp1.500.000; kode ganda dan Rp0 ditolak; tarif salah isi bisa dihapus |
| P-04 | Lulus | SPPD Yudha total Rp3.200.000; tanggal bentrok dan terbalik ditolak |
| P-05 | Lulus | Disetujui Hartini; Surat Tugas berupa PDF; presensi Yudha 15 Desember "Perjalanan Dinas" |
| P-06 | Lulus | SPPD atas nama Novi masuk ke kotak Endang, bukan Hartini |
| P-07 | Lulus | Uang muka Rp2.560.000 cair; Rp2.600.000, pengajuan kedua, dan Keuangan mendahului atasan ditolak |
| P-08 | Lulus | Total Rp2.450.000, lebih bayar Rp110.000; nota dan foto tampil serta bisa diunduh |
| P-09 | Lulus | Total Rp2.500.000, lebih bayar Rp60.000; Yudha tidak bisa menyetujui sendiri |
| P-10 | Lulus | SPPD Selesai; uang muka Sudah Dipertanggungjawabkan; tutup tanpa nomor setor ditolak |
| P-11 | Lulus | SPPD Novi Dibatalkan; tanda dinas di presensi lepas |
| P-12 | Lulus | Klaim Rp175.000 dibayar Rp170.000; nota November ditolak |
| P-13 | Lulus | Terlambat 17 hari dan SPPD baru dibekukan; terbuka lagi sesudah settlement selesai |
| P-14 | Lulus | Tiga alasan penyesuaian dan aturan sisa cuti tersimpan |
| P-15 | Lulus | Saldo Novi 2026: 8 → 11 hari; tanggal di luar 2026 ditolak |
| P-16 | Lulus | Saldo Novi terpilih otomatis; −20 hari ditolak; draf −1 dibatalkan, saldo tetap 11 |
| P-17 | Lulus | Saldo Yudha 12 → 11; tugas di Kotak Persetujuan ikut tertutup |
| P-18 | Lulus | Saldo Novi 11 → 9 → 10; tanggal di luar cuti dan panggilan kedua ditolak; penolakan tiket juga diuji |
| P-19 | Lulus | November 2026 ditutup dengan 0 permohonan; Desember tidak berubah |
| P-20 | Lulus | Pratinjau 46 pegawai: 276 hari dibawa, **273 hari hangus**. Endang dijalankan lalu dibalik, saldo kembali 12 |
| P-21 | Lulus | Klaim pertama diotorisasi dr. Hendra; klaim kedua ditolak |
| P-22 | Lulus | Tiket 4 jam (0,5 hari) berlaku sampai 14 Maret 2027; Novi memakai 0,5 hari pada 21 Desember; 0 tiket hangus |
| P-23 | Lulus | November terkunci lalu dibuka kembali; alasan terlalu pendek ditolak |
| P-24 | Lulus | 19 menu × 5 akun tanpa 4xx atau 5xx pada menu yang haknya dimiliki |

### 10.2 Penyimpangan dari rencana

| Rencana | Kenyataan | Alasan |
| --- | --- | --- |
| SPPD Yudha 21–22 Desember | 15–16 Desember | Supaya hasilnya di presensi bisa langsung diperiksa |
| Status presensi "Bertugas" | "Perjalanan Dinas" | Status itu sudah tersedia dan lebih tepat; "Bertugas" untuk Dinas Luar |
| Tarif hanya bisa ditambah | Ada tombol Hapus | Tarif yang salah ketik sebelumnya tidak bisa diperbaiki |
| Tiket libur pengganti hanya terbit | Dipakai juga sampai cuti disetujui | Pemakaiannya ternyata gagal (M18), lalu diperbaiki |
| Serahkan ke Payroll dicegat | Tombolnya tidak tampil untuk Kepala Bagian SDM | Hak serah terimanya belum dipegang jabatan mana pun; milik modul Penggajian |
| Minta Revisi cuti | Tidak diuji live | Setujui, Tolak, dan Batal diuji live |

### 10.3 Pemeriksaan kode

| Pemeriksaan | Hasil |
| --- | --- |
| ESLint dan pemeriksa CSS pada file yang berubah | 0 temuan |
| Unit test frontend | 6.419 uji, 164 gagal; seluruhnya sudah gagal sebelum pekerjaan ini |
| Unit test backend SDM | 743 dari 754 lulus. 11 gagal dan bukan akibat perubahan ini: 8 kegagalan lama (tercatat di plan-repair 024 dan 044), 3 uji penanda persetujuan massal yang terdampak master Kategori Alur Kerja milik sesi lain |
| `npm run build` | Berhasil |
| Ponsel | 10 layar dan dialog tanpa scroll horizontal |
| Regresi cuti | Tolak mengembalikan saldo (11 → 10 → 11); batal sesudah disetujui mengembalikan saldo (11 → 12) |
| Saldo pegawai lain | 60 baris, tidak berubah |
| Periode Desember | Cuti, lembur, dan presensi tetap terbuka |

### 10.4 Data yang tertinggal di DB dev

| Data | Keadaan |
| --- | --- |
| Master SPPD, jenis Cuti Pengganti Lembur, alur Penyesuaian Saldo Cuti | Dipakai seterusnya. Terisi otomatis di setiap basis data saat server baru dinyalakan |
| Tiga tarif, tiga alasan penyesuaian, aturan sisa cuti | Usulan; nilainya perlu dikonfirmasi rumah sakit |
| SPPD 0001 s.d. 0004, satu uang muka, dua settlement, dua klaim | Data uji; semuanya Selesai, Dibayar, atau Dibatalkan |
| Lembur Novi: dua terverifikasi dan satu ditolak; dua tiket libur pengganti | Data uji |
| Cuti Novi 15–16 Desember (dipanggil kembali) dan 21 Desember (0,5 hari) | Data uji. Saldo tahunan Novi menjadi 10 |
| Presensi Yudha 15 Desember "Perjalanan Dinas" | Data uji |
| Periode cuti November 2026 | Ditutup, sesuai rencana |

### 10.5 Yang perlu dilakukan sebelum dipakai

1. **Pakai backend versi baru.** Di lingkungan dev sudah dinyalakan 15 Desember 2026; di server lain, layar baru gagal bila
   backend-nya masih versi lama.
2. **Putuskan aturan sisa cuti sebelum 31 Desember.** Dengan aturan usulan (paling banyak 6 hari, sampai 30 Juni), 274 hari
   cuti milik 46 pegawai akan hangus (273 saat P-20, sebelum cuti uji Yudha dibatalkan). Aturannya diubah di Data Master, menu Kebijakan Sisa Cuti. Waktu Eksekusi harus tetap
   **Manual**; pilihan lain membuat server menjalankannya sendiri.
3. **Konfirmasi tarif uang harian** dan batas SPPD (uang muka 80%, settlement 7 hari).
4. **Pasang izin bagian 5.3 di server go-live** lewat Akses Role. Penyimpanan Akses Role menimpa seluruh izin jabatan itu,
   jadi izin lamanya harus ikut tercentang.
5. **Tentukan jabatan Direktur Medik.** Sementara ini otorisasi lembur darurat dipegang Direktur Utama dan Kepala Bagian SDM.
