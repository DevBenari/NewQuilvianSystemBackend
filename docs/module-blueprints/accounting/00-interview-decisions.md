# Accounting — Interview Decisions

| Field | Value |
|---|---|
| Blueprint ID | `ACC-BP-001` |
| Revision | `27` — dinaikkan 3 Desember 2026; `ACC-DEC-236` sampai `ACC-DEC-254` merancang aturan bisnis ACC-FIN-003 pusat biaya/pusat laba dan alokasi biaya: lima kemampuan di sisi Accounting, bentuk `SINGLE`, klasifikasi unit Pusat Laba/Unit Penunjang di Accounting, peta akun pendapatan → pusat laba yang menang atas unit di baris, metode langsung, angka dasar per tujuan yang berlaku sampai diubah, kolam = seluruh beban Sah unit penunjang, dua akun alokasi khusus, jenis jurnal baru `JA` (Open + SoftClosed), satu `JA` Diajukan per periode, Alokasi Ulang lewat `JB`, peringatan belum dijalankan/usang di daftar periksa, Resource `CostAllocation`, laporan Laba Rugi per Unit, unit belum diklasifikasi, klasifikasi/peta terkini, dua menu baru, akun alokasi hanya untuk `JA`; turunan teknis `ACC-DEC-255` dan `ACC-DEC-256` (butir 17–30 dan `256` ditambahkan `design-business-module`; disahkan `GATE-DESAIN-1203B` 3 Desember 2026). Sebelumnya `26` — dinaikkan 2 Desember 2026 (keempat); `ACC-DEC-225` sampai `ACC-DEC-234` merancang aturan bisnis ACC-FIN-002 kunci/buka grup COA per periode: satu grup × satu periode, hanya akun grup, semua jenis jurnal ditolak kecuali `JT`, diperiksa saat Ajukan/Sahkan (jurnal berjalan tertahan, peringatan saat mengunci), kejadian modul lain menjadi `Gagal` tanpa geser tanggal, kunci bertumpuk berdiri sendiri, pohon terkini dengan larangan pindah keluar, hak `AccountingPeriod : Close/Reopen` beralasan, halaman `/periods/[slug]/account-group-locks`; turunan teknis `ACC-DEC-235` (disahkan `GATE-DESAIN-1203` 3 Desember 2026). Sebelumnya `25` — dinaikkan 2 Desember 2026 (ketiga); `design-business-module` 008-06 Cakupan A menambah turunan desain `ACC-DEC-224` (`draft`): tanda saldo mengikuti jenis akun, kelompok Jenis Pajak × jenis akun, akun bertanda tampil walau nol, akun bertanda tidak boleh menjadi induk, kelompok isian `Tax`, aturan periode Laba Rugi. Sebelumnya `24` — dinaikkan 2 Desember 2026 (kedua); `ACC-DEC-211` sampai `ACC-DEC-223` menutup `OQ-160-1` bagian Cakupan A dan mengunci kontrak sisi Accounting untuk Cakupan B laporan pajak 008-06: kolom Jenis Pajak di Bagan Akun (sembilan jenis, hanya akun Aset/Liabilitas penerima transaksi, tanpa pewarisan), Rekap Akun Pajak per masa dikelompokkan per jenis, hak `GeneralLedger : Read`, menu sesudah Target Pendapatan; Cakupan B lewat antarmuka baca milik modul sumber dengan isi 12 butir identitas tersamar, setoran milik Finance dan bukti potong milik modul pemotong, rekonsiliasi per jenis × masa tanpa toleransi, surat `evidence/20`, kartu `008-07` ⛔. Sebelumnya `23` — dinaikkan 2 Desember 2026; `ACC-DEC-200` sampai `ACC-DEC-210` menetapkan analisis target pendapatan 008-05: Pendapatan saja, kolom bulan + kumulatif + setahun, realisasi = aturan Laba Rugi, hierarki COA gabungan, target dari versi berlaku, capaian tanpa ambang, hak GeneralLedger + Budget, menu sesudah Anggaran, CSV/cetak/log, endpoint target berlaku tidak dibuat, dan turunan `210` (draft). Sebelumnya `22` — dinaikkan 26 November 2026 (kedua); `ACC-DEC-185` sampai `ACC-DEC-197` menetapkan fondasi anggaran Accounting ACC-FIN-013: scope, bentuk SINGLE, akun Pendapatan dan Beban, unit biaya wajib untuk beban, angka per bulan dengan sebar rata, alur Draft-Diajukan-Disetujui empat mata, revisi berversi dengan bulan tertutup terkunci, layar + impor CSV, Resource `Budget`, akun penerima transaksi aktif, menu Anggaran, aturan hapus, dan turunan `197` (draft). Sebelumnya `21` — dinaikkan 26 November 2026; `ACC-DEC-174` sampai `ACC-DEC-184` menutup detail rasio keuangan 008-04: batas scope, klasifikasi belum lengkap hanya menahan rasio likuiditas yang terdampak, kolom kini + akhir tahun buku lalu, saldo awal ROA/ROE, utang dan ekuitas = total neraca, format kali/persen, menu sendiri sesudah Neraca, rincian rumus, CSV + cetak + log, hak `GeneralLedger : Read`, dan turunan rumus/status (`184`, draft). Sebelumnya `20` — dinaikkan 25 November 2026; `ACC-DEC-158` sampai `ACC-DEC-171` membuka finishing lanjutan: koreksi akun laba ditahan ke 3-3001, arah anggaran finansial Accounting (C-02, internal), arah laporan pajak sebagai konsolidasi dan rekonsiliasi (U-07), delapan rasio keuangan (U-05), Amendment ACC-FIN-001 Master COA (induk `ParentAccountId`, kode otomatis berpola + titik, kode final saat simpan, grup = akun induk, jenis anak diwarisi, klasifikasi lancar dan komponen likuid di `AccChartOfAccount` dengan pewarisan, akun tanpa klasifikasi tidak ditebak, klasifikasi terkini untuk semua periode, kode historis dan impor `gl_coa` dipertahankan), serta urutan dan batasan pengerjaan. Sebelumnya `19` — dinaikkan 24 November 2026; `ACC-DEC-141` sampai `ACC-DEC-157` membuka slice finishing pertama (ACC-FIN-005 + ACC-FIN-008) dari MASTER PRD `ACC-FIN-PRD-001`: batas scope buku besar + laba rugi + neraca, pengecualian jurnal `JT` dari laba rugi, dua baris laba belum ditutup di neraca, pemilihan per periode dengan pembanding tetap, tanda angka per kelompok, hierarki dengan akun nol tersembunyi, saringan unit biaya, penelusuran asal jurnal, ekspor CSV backend + cetak, hak `GeneralLedger : Read`, log pembacaan laporan dan unduhan (`155` menggantikan `151`), letak menu, dan CSV neraca saldo. Sebelumnya `18` — dinaikkan 5 Oktober 2026; `ACC-DEC-132` sampai `ACC-DEC-140` menjawab surat Finance 22 dan permintaan kode sewa: kas kasir tetap per shift dan dipisah per metode bayar (posisi cadangan per kuitansi bersyarat), `PEMBUKAAN-SHIFT-KASIR` diratifikasi sebagai penanda ketiga, konvensi tanggal WIB diterima, daftar periksa cutover untuk saldo subledger periode pertama, serta kode, akun control, perlakuan penghapusan, pajak, dan rekening koran untuk piutang sewa. Sebelumnya `17` — dinaikkan 1 Oktober 2026; `ACC-DEC-125` sampai `ACC-DEC-131` menjawab surat Finance 15, 16, dan 21: dua kode jurnal baru diratifikasi, shift tertutup final pada `CLOSED` dan `REVIEWED`, dua kode penanda diterima untuk dikerjakan di G6, potongan piutang cukup dua jenis, refund `REFERRED_OUTPATIENT_ADMIN` ditahan sebagai syarat G6, `SETTLEMENT` masuk kode kelebihan bayar, dan soal kas per shift ditanyakan ke Finance. Sebelumnya `16` — dinaikkan 30 September 2026; `ACC-DEC-122` sampai `ACC-DEC-124` menetapkan pengguna khusus "Sistem Akuntansi" sebagai pelaku kedua penjadwal, menyalakan penjadwal jurnal berulang di server bersama dan produksi, serta memindahkan `FR-P2-038` dari DoD Phase 2 menjadi syarat gerbang cutover G6. Sebelumnya `15` — dinaikkan 29 September 2026; `ACC-DEC-116` sampai `ACC-DEC-121` menetapkan perlakuan draft jurnal hasil kejadian: hapus mengembalikan kejadian ke Gagal, catatan otomatis, jurnal Ditolak hasil kejadian boleh dihapus, jurnal hasil kejadian tidak dapat disunting, jurnal Ditolak hasil kejadian menahan tutup bulan, dan hak hapus yang sudah ada (OQ-034-1/2). Sebelumnya `14` — dinaikkan 28 September 2026 (ketiga); `ACC-DEC-107` sampai `ACC-DEC-115` menetapkan rekonsiliasi saldo subledger untuk `BE-ACC-P2-014`/`FE-ACC-P2-016`: titik mulai otomatis sejak saldo pertama (T6), akun wajib, arah tanda nilai, cut-off akhir periode, dua titik penegakan, hasil dihitung tanpa disimpan, tanpa jalan darurat, pemilih periode di layar Rekonsiliasi, dan pembacaan layar Rekonsiliasi tidak dicatat (`115`, diambil saat approval `GATE-DESAIN-0928`). Sebelumnya `13` — dinaikkan 28 September 2026 (kedua); `ACC-DEC-103` sampai `ACC-DEC-106` menjawab usulan kode Finance `evidence/06` dan `07`: `PPN-MASUKAN-PEMBELIAN` diratifikasi dengan akun debit ditetapkan di G2, potongan piutang diminta dipecah menjadi dua pasang kode, `RETUR-PEMBELIAN` bersyarat tanpa PPN, `PEMAKAIAN-DEPOSIT-RETUR` diratifikasi. Sebelumnya `12` — dinaikkan 28 September 2026; `ACC-DEC-094` sampai `ACC-DEC-102` mencatat empat keputusan terbuka pasca-Wave B (angka menu, kejadian Gagal di periode tertutup, aturan posting untuk jenis saldo, tampilan pesan asli) dan keputusan sisi Accounting atas jawaban Finance (`FIN-DEC-030`..`044`): ratifikasi empat kode, pemecahan `SELISIH-KAS-SHIFT`, ratifikasi bersyarat `PENGAKUAN-KELEBIHAN-BAYAR`, batas pengesahan selisih shift, dan refund kategori lain dalam G6. Sebelumnya `11` — dinaikkan 24 September 2026 (kedua); `ACC-DEC-092` dan `ACC-DEC-093` menutup dua butir desain yang tersisa saat `GATE-DESAIN-0924` dibuka. Sebelumnya `10` — dinaikkan 24 September 2026; `ACC-DEC-082` sampai `ACC-DEC-091` mencatat keputusan pasca-ratifikasi Finance (`FIN-DEC-001`..`023`, 20 September 2026): `ACC-XM-001` ditutup, katalog 17 kode diratifikasi, mode pemrosesan, isi tanda terima, `JASA_MEDIS`, bentuk saldo subledger, syarat akun layanan, gerbang cutover, dan penerimaan sebelum tagihan final sebagai uang muka pasien. Sebelumnya `9` — dinaikkan 14 September 2026; `ACC-DEC-074` sampai `ACC-DEC-081` mencatat delapan keputusan owner hasil review "rencana sampai 100%" (`OD-ACC-02`, `03`, `09`, `10`, `11`, `13`, `14`, `15`). Sebelumnya `8` — dinaikkan 11 September 2026; `ACC-DEC-072` dan `ACC-DEC-073` menutup dua keputusan terbuka `BE-ACC-P2-012` (koreksi jurnal dan template berulang yang menyentuh control account). Sebelumnya `7`, 10 September 2026; `ACC-DEC-071` menutup `DEC-ACC-P2-011` dengan memilih saldo subledger per periode dari Finance, dan membuka `ACC-GAP-013`. Sebelumnya `6` (`ACC-DEC-070`, enam peringatan, menutup `ACC-GAP-012`), `5` (`ACC-DEC-067`, `068`, `069`), dan `4`, 8 September 2026 oleh Amendment pass Phase 2 |
| Status | `approved` untuk scope MVP; `approved` untuk keputusan Phase 2. Ratifikasi lintas modul `ACC-XM-001` **tertutup 24 September 2026** (`ACC-DEC-082`); yang tersisa hanya butir lintas modul yang bukan wewenang Accounting, lihat bagian *Keputusan pasca-ratifikasi Finance* |
| Pass | `Scope pass` — **selesai** 1 September 2026 · `Amendment pass — Phase 2` — **selesai** 8 September 2026 · `Amendment pass — pasca-ratifikasi Finance` — **selesai** 24 September 2026 (`rizkiG` `b2b265af`, `RizkiV2` `c941012ac`) · `Amendment pass — pasca-Wave B dan jawaban Finance` — **selesai** 28 September 2026 (`rizkiG` `91cc2aba`, `RizkiV2` `95ea41cd9`) · `Amendment pass — usulan kode Finance evidence/06 dan 07` — **selesai** 28 September 2026 (`rizkiG` `3d469bc5`) · `Amendment pass — rekonsiliasi saldo subledger (Wave D tahap akhir)` — **selesai** 28 September 2026 (`rizkiG` `b476527d`, `RizkiV2` `a6d269077`) · `Amendment pass — draft jurnal hasil kejadian` — **selesai** 29 September 2026 · `Amendment pass — pelaku sistem, penjadwal jurnal berulang, dan shift kasir` — **selesai** 30 September 2026 (`rizkiG` `a3f2514a`, `RizkiV2` `2c2190858`) · `Amendment pass — jawaban atas surat Finance 15, 16, 21` — **selesai** 1 Oktober 2026 (`rizkiG` `5c6632d2`, `RizkiV2` `5ec2b3b8c`) · `Amendment pass — jawaban atas surat Finance 22 dan permintaan kode sewa` — **selesai** 5 Oktober 2026 (`rizkiG` `d006f603`, `RizkiV2` `57b1d360f`) · `Amendment pass — finishing buku besar, laba rugi, neraca (ACC-FIN-005 + 008)` — **selesai** 24 November 2026 (`rizkiG` `1f353c45`, `RizkiV2` `22894248`) |
| Backend SHA — Amendment pass | `02c3219` (branch `rizkiG`) |
| Frontend SHA — Amendment pass | `e732424eb` (branch `RizkiV2`) |
| Product/domain owner | Rizki |
| Backend SHA | `aa837d784ff51cb2b889cf975ada3a204018f1f5` (branch `rizkiG`) |
| Frontend SHA | `fc49cc7714baa9a2c37ed6519fbaba5dffcbda99` (branch `RizkiV2`) — baseline **saat dokumen ini disusun**. Baseline blueprint kini `31a82c8` (`QuilvianIntegrationFrontend`); kutipan di bawah tetap berlaku, lihat `evidence/02-frontend-rebaseline-impact-scan.md` |
| Masukan | `ACC-PRD-001` revisi `0.1` |
| Tanggal mulai | 1 September 2026 |

## Catatan cara kerja

Wawancara ini menjawab pertanyaan **"aturan bisnisnya bagaimana"**, bukan "apa yang sudah ada
di sistem".

Scope dikunci **tanpa audit kemampuan existing yang penuh**. Yang sudah dilakukan hanya
pemeriksaan terarah, hasilnya ada di [01-existing-capability-map.md](01-existing-capability-map.md).
Kesimpulannya modul Accounting dimulai dari nol, sehingga risiko membangun sesuatu yang sudah
ada tergolong rendah. Meski begitu, audit penuh lewat `/trace-existing-capabilities` tetap
disarankan sebelum arsitektur dikunci.

Rekomendasi pada setiap pertanyaan di bawah **bukan keputusan dan bukan persetujuan**. Owner
yang berwenang tetap harus memilih. Setiap pertanyaan selalu punya opsi tambahan
`Other — tuliskan pilihan atau batasan lain`, walaupun tidak ditulis ulang satu per satu.

---

## Scope dan Outcome

**Modul:** Accounting

**Satu kalimat batas scope:** Accounting mencatat, mengesahkan, dan melaporkan akibat
keuangan dari kejadian yang diterbitkan modul lain, tanpa pernah mengambil alih transaksi
operasional milik modul tersebut.

### Di dalam scope

| ID | Kemampuan | Keterangan |
|---|---|---|
| `ACC-SC-001` | Setup Accounting | Pengaturan dasar, jenis journal, pemetaan posting, dimensi akuntansi, konfigurasi saldo awal |
| `ACC-SC-002` | Chart of Accounts | Daftar akun, pengelompokan, hirarki, konfigurasi akun |
| `ACC-SC-003` | Journal Management | Journal manual, otomatis, impor, berulang, persetujuan, pengesahan, pembalikan |
| `ACC-SC-004` | Accounting Integration | Kotak masuk kejadian keuangan, pemrosesan, penanganan gagal, pengulangan, rekonsiliasi |
| `ACC-SC-005` | General Ledger | Buku besar, mutasi per akun, saldo awal dan akhir |
| `ACC-SC-006` | Accounting Period | Periode akuntansi, penguncian, penutupan, pembukaan kembali |
| `ACC-SC-007` | Financial Closing | Daftar periksa penutupan, tutup bulan, tutup tahun, pengecualian |
| `ACC-SC-008` | Financial Reporting | Neraca saldo, laporan buku besar, laba rugi, neraca |
| `ACC-SC-009` | Accounting Audit | Jejak audit atas seluruh tindakan akuntansi |

### Di luar scope — untuk modul lain

| ID | Kemampuan | Pemilik | Titik sentuh yang tetap dibahas |
|---|---|---|---|
| `ACC-OOS-001` | Faktur, item tagihan, tanggung jawab pasien, kasir | Billing dan Kasir | Hanya arah dan isi pesan kejadian keuangan |
| `ACC-OOS-002` | Siklus piutang, siklus utang, kas dan bank, penyelesaian pembayaran | Finance | Hanya kontrak kejadian keuangan |
| `ACC-OOS-003` | Kas kecil operasional | Finance/Umum | Hanya kejadian pengeluaran dan pengisian ulang |
| `ACC-OOS-004` | Pengajuan dan persetujuan anggaran | Budgeting | Anggaran boleh memakai COA sebagai rujukan |
| `ACC-OOS-005` | Stok, opname, batch, kedaluwarsa, mutasi gudang | Inventory | Hanya akibat penilaian persediaan |
| `ACC-OOS-006` | Pembelian dan penerimaan barang | Purchasing | Hanya akibat kewajiban ke pemasok |
| `ACC-OOS-007` | Pendaftaran, pemindahan, dan penguasaan aset tetap | Fixed Asset | Hanya akibat perolehan, penyusutan, revaluasi, pelepasan |
| `ACC-OOS-008` | Master Cost Center dan Profit Center | Belum ditentukan | Accounting hanya menyimpan rujukan identitasnya |

Batas ini berasal dari `ACC-PRD-001` §1, §8, dan §27. **Kedua daftar di atas menunggu
konfirmasi owner** sebelum wawancara masuk ke pertanyaan berikutnya.

---

## Aktor dan Tanggung Jawab

Peran di bawah masih **calon**, belum keputusan. Penetapan finalnya ada di `ACC-OQ-028`.

| Calon peran | Tugas utama | Contoh orangnya |
|---|---|---|
| Accounting Viewer | Melihat journal dan laporan, tidak boleh mengubah apa pun | Manajemen, unit terkait |
| Accounting Staff | Membuat journal manual, mengimpor journal, memperbaiki draft | Staf akuntansi |
| Accounting Approver | Menyetujui journal sebelum disahkan | Supervisor akuntansi |
| Accounting Manager | Menutup dan membuka kembali periode, mengubah pemetaan posting | Kepala bagian akuntansi |
| Auditor | Membaca seluruh riwayat dan jejak audit, tanpa hak mengubah | Auditor internal/eksternal |
| Accounting Administrator | Mengatur COA dan konfigurasi teknis akuntansi | Admin sistem akuntansi |

---

## Open Questions dan Blocker

**Seluruh 37 pertanyaan sudah tertutup pada 1 September 2026**, dan **sembilan yang ditunda ikut
tertutup pada 8 September 2026** lewat Amendment pass Phase 2. Dari jumlah itu, 29 berasal dari
`ACC-PRD-001` §35 dan 7 ditemukan dari audit dokumen serta repository.

| Hasil | Jumlah | Keterangan |
|---|---:|---|
| Dijawab owner 1 September 2026, menjadi `ACC-DEC-*` | 28 | Ditandai ~~TERJAWAB~~ pada judul pertanyaannya |
| ~~Ditunda ke Phase 2~~ **dijawab owner 8 September 2026** | 9 | Menjadi `ACC-DEC-045` sampai `ACC-DEC-053`. `ACC-DEC-036` berstatus `superseded` |
| Masih menghalangi MVP | **0** | — |
| Masih menghalangi Phase 2 | **0 keputusan bisnis**; ~~tersisa 1 ratifikasi lintas modul~~ **0 sejak 24 September 2026** | `ACC-XM-001` ditutup `ACC-DEC-082` (Accounting `ACC-DEC-044`, Billing `ACC-DEC-059`, Finance `FIN-DEC-001`). Butir lintas modul yang masih terbuka — mekanisme autentikasi, kode saldo subledger, kode deposit/refund/selisih shift — hanya menahan **pengaktifan pengiriman dan cutover**, bukan perancangan maupun pembangunan kotak masuk |

Sembilan yang ditunda seluruhnya menyangkut integrasi otomatis, jurnal berulang, dan tutup buku,
yang sudah berada di luar MVP menurut `ACC-DEC-009`. Menundanya **tidak** membuat MVP menggantung:
rilis pertama tidak memuat satu pun jalur jurnal otomatis, sehingga tidak ada perilaku yang
bergantung pada jawaban kesembilan pertanyaan itu.

Setiap pertanyaan selalu punya opsi tambahan `Other — tuliskan pilihan atau batasan lain`,
walaupun tidak ditulis ulang satu per satu. Tanda **(Direkomendasikan)** adalah usulan, bukan
keputusan.

### Kelompok A — Struktur Accounting

#### ~~`ACC-OQ-001`~~ TERJAWAB → `ACC-DEC-010` (pilihan C — berbeda menurut jenis jurnal) — Alur hidup journal
**Pemblokir:** YA · **Sumber:** PRD §35 · **Owner:** Rizki

Sebuah journal melewati tahap apa saja sejak dibuat sampai sah masuk buku besar?

- **A. Draft → Disetujui → Disahkan** — paling ringkas, tetapi tidak ada tahap "menunggu
  persetujuan" yang terlihat, sehingga antrean approval sulit dipantau.
- **B. Draft → Menunggu Persetujuan → Disetujui → Disahkan** — jelas dan seragam, tetapi
  journal otomatis dari modul lain ikut antre walau isinya sudah pasti benar.
- **C. Berbeda menurut jenis journal (Direkomendasikan)** — journal manual memakai alur penuh
  seperti opsi B, journal otomatis memakai alur pendek. Alasannya journal manual dibuat
  manusia dan rawan salah, sedangkan journal otomatis lahir dari kejadian yang sudah disahkan
  modul lain. Konsekuensinya perlu tabel jenis journal yang menyimpan aturan alurnya.

**Contoh dampaknya.** Bila dipilih B, 500 kejadian tagihan per hari dari Billing akan menumpuk
di antrean persetujuan dan harus diklik satu per satu oleh supervisor.

#### ~~`ACC-OQ-002`~~ TERJAWAB → `ACC-DEC-015` (pilihan A — empat peran terpisah) — Siapa yang berwenang
**Pemblokir:** YA · **Owner:** Rizki

Siapa yang boleh mengajukan, menyetujui, mengesahkan, dan membalik journal?

- **A. Empat peran terpisah (Direkomendasikan)** — Staff mengajukan, Approver menyetujui,
  Manager mengesahkan dan membalik. Pemisahan ini yang biasa diminta auditor. Konsekuensinya
  minimal tiga orang harus tersedia setiap hari kerja.
- **B. Dua peran saja** — Staff mengajukan, Manager menyetujui sekaligus mengesahkan. Lebih
  ringan, kendali internalnya lebih longgar.
- **C. Pembalikan hanya boleh Manager, sisanya bebas** — paling longgar, berisiko pada audit.

#### ~~`ACC-OQ-003`~~ TERJAWAB → `ACC-DEC-016` (pilihan A — tidak pernah boleh) — Boleh menyetujui journal buatan sendiri?
**Pemblokir:** YA · **Owner:** Rizki

- **A. Tidak pernah boleh (Direkomendasikan)** — prinsip "empat mata" yang standar di
  akuntansi. Konsekuensinya harus ada approver pengganti saat yang bersangkutan cuti.
- **B. Boleh untuk jenis journal tertentu** — perlu daftar jenis yang dikecualikan.
- **C. Boleh bila nilainya di bawah batas tertentu** — misalnya di bawah Rp 5.000.000. Perlu
  keputusan angka batasnya dan siapa yang boleh mengubah angka itu.

### Kelompok B — Posting otomatis

#### ~~`ACC-OQ-004`~~ TERJAWAB 8 September 2026 → `ACC-DEC-045` (pilihan D — berbeda menurut jenis kejadian) — Perlakuan kejadian keuangan dari modul lain
**Pemblokir:** YA · **Owner:** Rizki

- **A. Langsung disahkan otomatis** — paling cepat, tetapi kesalahan pemetaan langsung masuk
  buku besar dan hanya bisa diperbaiki lewat pembalikan.
- **B. Menjadi draft, menunggu orang** — paling aman, tetapi menumpuk pekerjaan manual harian.
- **C. Masuk ruang tunggu lalu ditinjau akuntansi** — mirip B dengan tampilan khusus.
- **D. Berbeda menurut jenis kejadian (Direkomendasikan)** — kejadian bervolume tinggi yang
  pemetaannya sudah pasti, seperti pengakuan piutang, langsung disahkan; kejadian jarang dan
  bernilai besar, seperti penghapusan piutang atau pelepasan aset, masuk draft. Konsekuensinya
  perlu tabel aturan per jenis kejadian.

#### ~~`ACC-OQ-005`~~ TERJAWAB → `ACC-DEC-011` (pilihan C — satu kejadian resmi, dua konsumen) — Sumber resmi pengakuan akuntansi atas tagihan
**Pemblokir:** YA, dan **lintas modul** · **Owner:** Owner Billing, owner Finance, Rizki

Ini pertanyaan paling berisiko di seluruh daftar. Salah pilih berarti satu tagihan tercatat
dua kali di buku besar.

Bukti yang sudah ada: kontrak `BIL-INTEGRATION-0.4` **sudah disetujui** pada 20 Agustus 2026
dan mengarahkan `BIL-INT-007` ke Piutang, `BIL-INT-008` ke Utang, `BIL-INT-009` ke penyesuaian
Piutang/Utang — semuanya wilayah Finance, bukan Accounting. PRD §36 aturan 13 melarang
mengubah kontrak Billing yang sudah disetujui.

- **A. Billing langsung ke Accounting** — **praktis tertutup**, bertentangan dengan kontrak
  yang sudah disetujui. Hanya mungkin lewat keputusan lintas modul yang mengubah kontrak
  Billing.
- **B. Finance meneruskan ke Accounting** — paling sesuai kontrak yang berlaku sekarang.
  Konsekuensinya Accounting bergantung pada Finance yang belum dibangun, sehingga pengakuan
  tagihan tertunda sampai Finance jadi.
- **C. Satu kejadian resmi diterbitkan sekali, dikonsumsi Finance dan Accounting
  (Direkomendasikan)** — kejadian keuangan diterbitkan satu kali dengan nomor unik, lalu
  Finance dan Accounting masing-masing membacanya untuk keperluan berbeda. Karena nomornya
  sama, pencatatan ganda bisa dicegah, dan Accounting tidak perlu menunggu Finance selesai.
  Konsekuensinya perlu kesepakatan siapa yang menerbitkan kejadian resmi itu — keputusan
  lintas modul yang harus melibatkan owner Billing.

**Contoh risikonya.** Bila Accounting berlangganan langsung ke Billing **dan** Finance juga
meneruskan kejadian yang sama, tagihan Budi Rp 10.000.000 menghasilkan dua journal. Buku besar
tetap seimbang, tetapi pendapatan rumah sakit tercatat Rp 20.000.000.

### Kelompok C — Chart of Accounts

#### ~~`ACC-OQ-006`~~ TERJAWAB → `ACC-DEC-022` (pilihan A — tidak pernah boleh) — Akun induk boleh menerima transaksi?
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Akun induk tidak pernah boleh menerima transaksi (Direkomendasikan)** — mencegah saldo
  tercatat di dua tingkat sekaligus. Contoh: `1-1000 Kas dan Setara Kas` hanya menjadi
  penjumlahan, transaksi masuk ke `1-1001 Kas Besar`.
- **B. Boleh dalam kondisi tertentu** — lebih luwes, laporan berisiko salah jumlah.

#### ~~`ACC-OQ-007`~~ TERJAWAB → `ACC-DEC-023` (pilihan A — tidak boleh diubah) — Kode akun boleh diubah setelah punya transaksi?
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Tidak boleh diubah sama sekali (Direkomendasikan)** — kode akun ikut tercetak di laporan
  lama; mengubahnya membuat laporan periode lalu tidak bisa direproduksi.
- **B. Boleh, kode lama disimpan sebagai riwayat** — lebih luwes, perlu tabel riwayat.
- **C. Boleh bebas** — paling sederhana, paling berisiko untuk audit.

#### ~~`ACC-OQ-008`~~ TERJAWAB → `ACC-DEC-019` (pilihan A — Cost Center saja) — Dimensi akuntansi yang diperlukan
**Pemblokir:** tidak · **Owner:** Rizki

Dimensi adalah label tambahan pada setiap baris journal supaya laporan bisa dipilah.

- **A. Cost Center saja, wajib untuk akun beban (Direkomendasikan)** — cukup untuk laporan laba
  rugi per unit, tidak membebani petugas. Contoh: beban obat wajib menyebut unit Rawat Inap
  Lantai 3.
- **B. Cost Center dan Profit Center, wajib untuk akun tertentu** — laporan lebih kaya,
  pengisian lebih berat.
- **C. Lengkap: Cost Center, Profit Center, Departemen, Unit, Service Line** — paling rinci,
  berisiko banyak baris journal tertahan karena dimensi belum diisi.

Perlu diputuskan juga: kewajiban dimensi ditentukan **per akun** atau **per jenis transaksi**.

### Kelompok D — Validasi journal

#### ~~`ACC-OQ-009`~~ TERJAWAB → `ACC-DEC-025` (pilihan A — boleh Draft, tidak boleh diajukan) — Journal yang belum seimbang
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Boleh disimpan sebagai draft, tidak boleh diajukan atau disahkan (Direkomendasikan)** —
  petugas bisa menyicil journal panjang tanpa kehilangan pekerjaan. Contoh: journal penggajian
  40 baris tidak harus selesai dalam satu duduk.
- **B. Tidak boleh disimpan sama sekali** — paling ketat, menyiksa untuk journal panjang.
- **C. Boleh diajukan dengan peringatan** — berbahaya, membuka jalan journal tidak seimbang
  lolos ke buku besar.

#### ~~`ACC-OQ-010`~~ TERJAWAB → `ACC-DEC-020` (pilihan A — rupiah saja) — Mata uang selain rupiah
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Hanya rupiah pada rilis pertama (Direkomendasikan)** — menghilangkan kebutuhan kurs,
  pembulatan, dan selisih kurs dari lingkup awal. Konsekuensinya penambahan valuta asing nanti
  bukan pekerjaan kecil.
- **B. Mendukung banyak mata uang sejak awal** — perlu keputusan tambahan: sumber kurs, tanggal
  kurs yang dipakai, aturan pembulatan, dan perlakuan selisih kurs.

### Kelompok E — Periode akuntansi

#### ~~`ACC-OQ-011`~~ TERJAWAB → `ACC-DEC-012` (pilihan B — Terbuka / Tutup Sementara / Tutup Permanen) — Alur hidup periode, dan arti `SOFT_CLOSED`
**Pemblokir:** YA · **Sumber:** PRD §35, diperluas dari audit · **Owner:** Rizki

PRD §18 menyebut status `SOFT_CLOSED` tetapi hanya menjelaskannya sebagai "belum approved".
Itu belum bisa diuji. Perlu ditegaskan apa yang boleh dan tidak boleh dilakukan pada status itu.

- **A. Hanya Terbuka dan Tertutup** — paling sederhana, tidak ada masa tenggang untuk
  penyesuaian tutup buku.
- **B. Terbuka → Tutup Sementara → Tutup Permanen (Direkomendasikan)** — pada Tutup Sementara,
  journal biasa ditolak tetapi journal penyesuaian dari akuntansi masih diterima. Ini
  mencerminkan praktik tutup buku yang sebenarnya. Konsekuensinya pemeriksaan hak akses menjadi
  dua lapis, bukan satu.
- **C. Periode terbuka berbeda per kelompok akun** — paling luwes, paling rumit dijelaskan ke
  pengguna dan paling rawan salah.

#### ~~`ACC-OQ-012`~~ TERJAWAB → `ACC-DEC-026` (pilihan A — Accounting Manager saja) — Siapa yang boleh menutup periode
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Accounting Manager saja (Direkomendasikan)** — penutupan periode mengunci pekerjaan
  seluruh rumah sakit, jadi wewenangnya sempit.
- **B. Manager atau Administrator** — ada cadangan saat manager berhalangan.

#### ~~`ACC-OQ-013`~~ TERJAWAB → `ACC-DEC-027` (pilihan A — boleh, wajib alasan tertulis) — Pembukaan kembali periode yang sudah ditutup
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Boleh, wajib alasan tertulis dan tercatat di jejak audit (Direkomendasikan)** — ada jalan
  keluar saat ditemukan kesalahan besar, tanpa menghilangkan pertanggungjawaban.
- **B. Boleh, wajib alasan dan persetujuan tingkat lebih tinggi** — lebih ketat, lebih lambat.
- **C. Tidak boleh sama sekali; koreksi masuk periode berjalan** — paling aman untuk audit,
  tetapi laporan periode lama tidak pernah bisa diperbaiki.

Perlu diputuskan juga apakah ada batas waktu, misalnya periode yang sudah lewat lebih dari
12 bulan tidak boleh dibuka lagi.

#### ~~`ACC-OQ-014`~~ TERJAWAB → `ACC-DEC-028` (pilihan B — hanya penyesuaian/pembalikan baru) — Setelah periode dibuka kembali
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Transaksi lama boleh diubah** — melanggar `ACC-DEC-006` tentang riwayat permanen.
  **Opsi ini tidak ditawarkan.**
- **B. Hanya boleh penyesuaian atau pembalikan baru (Direkomendasikan)** — sesuai
  `ACC-DEC-006`; riwayat lama utuh dan koreksi terlihat sebagai catatan tersendiri.
- **C. Gabungan, tergantung kasus** — memerlukan aturan tambahan yang belum ada.

### Kelompok F — Pembalikan dan koreksi

#### ~~`ACC-OQ-015`~~ TERJAWAB → `ACC-DEC-017` (pilihan C — keduanya sesuai kasus) — Cara mengoreksi journal yang sudah disahkan
**Pemblokir:** YA · **Owner:** Rizki

- **A. Selalu batalkan penuh lalu buat journal baru** — paling mudah dijelaskan, tetapi buku
  besar penuh pasangan catatan besar untuk kesalahan kecil.
- **B. Selalu journal penyesuaian atas selisihnya saja** — buku besar lebih ringkas, tetapi
  sulit menelusuri isi journal yang benar seharusnya seperti apa.
- **C. Keduanya, tergantung kasus (Direkomendasikan)** — salah akun atau salah pihak dibalik
  penuh, salah nominal cukup disesuaikan selisihnya. Konsekuensinya perlu aturan tertulis kapan
  memakai yang mana, supaya petugas tidak memilih sesuka hati.

**Contohnya.** Beban listrik Rp 12.000.000 salah dicatat ke akun beban air. Karena akunnya
salah, journal dibalik penuh lalu dibuat ulang. Bandingkan dengan beban listrik tercatat
Rp 12.000.000 padahal seharusnya Rp 12.500.000; di sini cukup penyesuaian Rp 500.000.

#### ~~`ACC-OQ-016`~~ TERJAWAB → `ACC-DEC-029` (pilihan A — ya, selalu perlu persetujuan) — Pembalikan perlu persetujuan baru?
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Ya, selalu perlu persetujuan (Direkomendasikan)** — pembalikan mengubah angka yang sudah
  dilaporkan, jadi setara dengan journal baru.
- **B. Tidak perlu, karena hanya membatalkan yang sudah disetujui** — lebih cepat, membuka celah
  pembatalan sepihak.

### Kelompok G — Journal berulang

#### ~~`ACC-OQ-017`~~ TERJAWAB 8 September 2026 → `ACC-DEC-050` (pilihan A — draft otomatis, pengesahan manual) — Journal berulang
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Membuat draft otomatis, pengesahan tetap manual (Direkomendasikan)** — aman, karena
  nominal penyusutan atau sewa dibayar di muka tetap diperiksa manusia setiap bulan.
- **B. Membuat dan mengesahkan otomatis** — paling hemat tenaga, tetapi kesalahan template
  langsung berulang tiap bulan tanpa ada yang melihat.
- **C. Bisa diatur per template** — paling luwes, perlu kolom pengaturan tambahan.

### Kelompok H — Penutupan buku

#### ~~`ACC-OQ-018`~~ TERJAWAB 8 September 2026 → `ACC-DEC-051` (pilihan A — dua penghalang, sisanya peringatan) — Apa yang menghalangi tutup bulan
**Pemblokir:** tidak · **Owner:** Rizki

Mana yang benar-benar **menghalangi** penutupan, dan mana yang hanya peringatan? Calon
penghalang: journal belum disahkan; journal belum seimbang; kejadian keuangan gagal diproses;
integrasi belum cocok; penyusutan belum dijalankan; saldo di akun sementara; selisih saldo awal
dan akhir.

- **A. Journal belum disahkan dan kejadian gagal menjadi penghalang; sisanya peringatan
  (Direkomendasikan)** — keduanya pasti mengubah angka laporan bila dibiarkan. Sisanya bisa
  ditindaklanjuti tanpa menahan penutupan.
- **B. Semua calon di atas menjadi penghalang** — paling ketat, berisiko tutup buku molor
  berhari-hari karena hal kecil.
- **C. Semua hanya peringatan** — penutupan lancar, tetapi angka laporan bisa tidak final.

#### ~~`ACC-OQ-019`~~ TERJAWAB 8 September 2026 → `ACC-DEC-052` (pilihan A — perlu persetujuan tertulis) — Penutupan perlu persetujuan?
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Perlu persetujuan tertulis di sistem (Direkomendasikan)** — ada bukti siapa menyatakan
  angka bulan itu final.
- **B. Cukup tindakan Accounting Manager tanpa persetujuan terpisah** — lebih cepat.

#### ~~`ACC-OQ-020`~~ TERJAWAB 8 September 2026 → `ACC-DEC-053` (pilihan A — jurnal penutup otomatis, disahkan manual) — Tutup tahun dan laba ditahan
**Pemblokir:** tidak · **Owner:** Rizki

Pada akhir tahun, saldo akun pendapatan dan beban dinolkan, lalu selisihnya dipindahkan ke akun
laba ditahan.

- **A. Sistem membuat journal penutup otomatis, disahkan manual (Direkomendasikan)** —
  perhitungan mesin lebih teliti, keputusan tetap di tangan manusia.
- **B. Seluruhnya journal manual** — paling sederhana dibangun, paling rawan salah hitung.

Perlu keputusan tambahan: akun laba ditahan yang dipakai, dan apakah ada pembagian ke akun lain
sebelum masuk laba ditahan.

### Kelompok I — Pelaporan

#### ~~`ACC-OQ-021`~~ TERJAWAB → `ACC-DEC-030` (pilihan B — Neraca Saldo dan Buku Besar) — Laporan pada rilis pertama
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Empat laporan inti: Neraca Saldo, Buku Besar, Laba Rugi, Neraca (Direkomendasikan)** —
  keempatnya cukup untuk membuktikan modul bekerja benar dari ujung ke ujung.
- **B. Neraca Saldo dan Buku Besar dulu** — rilis lebih cepat, belum bisa dipakai manajemen.
- **C. Empat laporan inti ditambah laporan audit akuntansi** — paling lengkap, menambah beban
  rilis pertama.

#### ~~`ACC-OQ-022`~~ TERJAWAB → `ACC-DEC-034` (pilihan A — di luar kepemilikan Accounting) — Laporan pajak
**Pemblokir:** tidak, tetapi **lintas modul** · **Owner:** Rizki dan owner Finance/Billing

- **A. Di luar kepemilikan Accounting (Direkomendasikan)** — Accounting hanya menyediakan data
  akuntansi; penyusunan dan pelaporan pajak dimiliki pihak lain. Sesuai PRD §7.8 yang menahan
  laporan pajak sampai kepemilikannya dipastikan.
- **B. Accounting yang memiliki laporan pajak** — memperluas lingkup cukup jauh dan menuntut
  aturan perpajakan yang belum dikumpulkan.

### Kelompok J — Integrasi

#### ~~`ACC-OQ-023`~~ TERJAWAB 8 September 2026 → `ACC-DEC-048` (pilihan A — sesuai calon PRD §22) — Isi minimum pesan kejadian keuangan
**Pemblokir:** tidak, tetapi mengunci integrasi paralel · **Owner:** Rizki, owner Finance

- **A. Sesuai calon di PRD §22 apa adanya (Direkomendasikan)** — sudah memuat nomor kejadian,
  jenis, modul asal, nomor transaksi asal, waktu kejadian, tanggal akuntansi, nilai, mata uang,
  penanda urutan, dan kunci anti-ganda. Cukup lengkap untuk mulai.
- **B. Disederhanakan dulu, ditambah saat dibutuhkan** — lebih cepat disepakati, tetapi
  perubahan kontrak di tengah jalan mahal bagi modul lain.

#### ~~`ACC-OQ-024`~~ TERJAWAB → `ACC-DEC-035` (pilihan C — keduanya dipakai bersama) — Dasar pencegahan pencatatan ganda
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Nomor kejadian saja** — sederhana, gagal bila pengirim membuat ulang nomor.
- **B. Gabungan modul asal, nomor transaksi asal, jenis kejadian, dan versi** — tahan terhadap
  pengiriman ulang, rumit bila satu transaksi menghasilkan beberapa kejadian sejenis.
- **C. Keduanya dipakai bersama (Direkomendasikan)** — nomor kejadian sebagai kunci utama,
  gabungan sebagai jaring pengaman kedua. Konsekuensinya perlu dua indeks unik.

#### ~~`ACC-OQ-025`~~ TERJAWAB 8 September 2026 → `ACC-DEC-049` (pilihan A — coba ulang 3 kali lalu daftar gagal) — Kejadian yang gagal diproses
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Coba ulang otomatis beberapa kali, lalu masuk daftar gagal untuk ditangani manusia
  (Direkomendasikan)** — gangguan sesaat sembuh sendiri, gangguan sungguhan tetap terlihat.
  Contoh: dicoba ulang 3 kali dengan jeda naik, setelah itu masuk daftar gagal.
- **B. Langsung masuk daftar gagal tanpa coba ulang** — paling mudah dipantau, tetapi gangguan
  jaringan sesaat pun menuntut tindakan manual.
- **C. Coba ulang terus tanpa batas** — berbahaya, kejadian rusak akan mengulang selamanya.

Perlu diputuskan juga siapa yang diberi tahu saat sebuah kejadian masuk daftar gagal.

### Kelompok K — Migrasi dan saldo awal

#### ~~`ACC-OQ-026`~~ TERJAWAB → `ACC-DEC-018` (pilihan A — saldo awal saja) — Titik mulai Accounting V2
**Pemblokir:** YA untuk rancangan go-live · **Owner:** Rizki

- **A. Saldo awal saja (Direkomendasikan)** — cukup memasukkan posisi saldo per tanggal mulai,
  misalnya per 1 Januari 2027. Paling cepat dan paling kecil risikonya. Konsekuensinya laporan
  pembanding tahun sebelumnya tidak tersedia di sistem baru.
- **B. Seluruh riwayat journal dipindahkan** — laporan pembanding lengkap, tetapi memindahkan
  data akuntansi lama menuntut pembersihan besar dan berisiko membawa kesalahan lama.
- **C. Riwayat periode terbatas** — misalnya 12 bulan terakhir. Jalan tengah, tetap menuntut
  pemetaan COA lama ke COA baru.

#### ~~`ACC-OQ-027`~~ TERJAWAB → `ACC-DEC-033` (pilihan A — Manager + pimpinan keuangan) — Siapa yang mengesahkan saldo awal
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Accounting Manager, dengan persetujuan pimpinan keuangan (Direkomendasikan)** — saldo
  awal menentukan seluruh angka setelahnya, jadi wewenangnya paling tinggi.
- **B. Accounting Manager saja** — lebih cepat.

### Kelompok L — Keamanan

#### ~~`ACC-OQ-028`~~ TERJAWAB → `ACC-DEC-031` (pilihan A — enam peran) — Peran dan hak akses final
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Enam peran seperti calon di PRD §33 (Direkomendasikan)** — sudah memisahkan pembuat,
  penyetuju, pengesah, dan pembaca. Perlu dicocokkan dengan sistem hak akses yang sudah ada
  (`[AccessController]`, `[AccessPermission]`, `AccessTypes`).
- **B. Disederhanakan menjadi tiga peran** — lebih mudah dikelola, tetapi pemisahan tugas
  melemah dan berpotensi menjadi temuan audit.

#### ~~`ACC-OQ-029`~~ TERJAWAB → `ACC-DEC-032` (pilihan A — hanya laporan dan pemetaan posting) — Pembacaan data sensitif perlu dicatat?
**Pemblokir:** tidak · **Owner:** Rizki

- **A. Hanya laporan keuangan dan riwayat pemetaan posting yang pembacaannya dicatat
  (Direkomendasikan)** — menangkap akses yang benar-benar sensitif tanpa membanjiri jejak audit.
  Contoh: satu pengguna membuka Buku Besar 200 kali sehari akan menghasilkan 200 baris yang
  tidak berguna bila semua dicatat.
- **B. Semua pembacaan dicatat** — paling lengkap, jejak audit membengkak cepat.
- **C. Tidak ada pembacaan yang dicatat** — paling ringan, berisiko pada audit.

### Kelompok M — Temuan audit, belum ada di PRD

Tujuh pertanyaan berikut tidak ada di `ACC-PRD-001` §35, tetapi tanpa jawabannya entity dan
alur tidak bisa dibentuk. Semuanya ditemukan saat menelaah dokumen dan repository.

#### ~~`ACC-OQ-030`~~ TERJAWAB → `ACC-DEC-009` (pilihan A — tulang punggung akuntansi) — Garis potong rilis pertama
**Pemblokir:** YA · **Owner:** Rizki

PRD §7 mendaftar sekitar 40 submenu, dan PRD §37 B menuntut setiap kemampuan digolongkan
menjadi MVP, Phase 2, Deferred, atau Excluded. Tidak ada satu pun pertanyaan di §35 yang
menetapkan garis potongnya. Ini pertanyaan dengan pengaruh terbesar, karena menentukan isi
seluruh dokumen setelahnya.

- **A. Rilis pertama = tulang punggung akuntansi (Direkomendasikan)** — COA, Journal manual,
  Pengesahan, Buku Besar, Periode, Neraca Saldo. Cukup untuk membuktikan pembukuan berjalan
  benar tanpa bergantung pada modul lain yang belum ada. Integrasi otomatis, journal berulang,
  impor, dan tutup tahun masuk tahap berikutnya.
- **B. Rilis pertama = tulang punggung + integrasi otomatis** — lebih bernilai bagi pengguna,
  tetapi bergantung pada `ACC-OQ-005` yang masih lintas modul dan pada Finance yang belum ada.
- **C. Seluruh isi PRD §7 sekaligus** — paling lengkap, waktu rilis paling panjang, risiko
  tertinggi.

#### ~~`ACC-OQ-031`~~ TERJAWAB → `ACC-DEC-013` (pilihan A — bulanan, tahun kalender) — Kalender periode akuntansi
**Pemblokir:** YA · **Owner:** Rizki

PRD §18 mengatur status periode tetapi tidak pernah mendefinisikan periodenya sendiri. Tanpa
ini, tabel periode tidak bisa dibentuk.

- **A. Bulanan, tahun buku mengikuti tahun kalender, 12 periode setahun (Direkomendasikan)** —
  praktik paling umum di rumah sakit Indonesia dan paling mudah dijelaskan. Contoh: periode
  `2026-09` berjalan 1–30 September 2026.
- **B. Bulanan, ditambah satu periode ke-13 khusus penyesuaian tutup tahun** — memisahkan
  penyesuaian audit dari angka Desember, tetapi menambah kerumitan pada semua laporan.
- **C. Tahun buku tidak mengikuti tahun kalender** — misalnya Juli sampai Juni. Perlu keputusan
  bulan awalnya.

#### ~~`ACC-OQ-032`~~ TERJAWAB → `ACC-DEC-014` (pilihan A — urut per jenis per bulan, boleh terlewat) — Penomoran journal
**Pemblokir:** YA · **Owner:** Rizki

PRD §10 menyebut `Journal Number` sebagai field, tetapi tidak ada aturan pembentukannya.

- **A. Bernomor urut per jenis journal per bulan, boleh ada nomor terlewat
  (Direkomendasikan)** — contoh `JU/2026/09/00001`. Aman dijalankan banyak pengguna sekaligus.
  Nomor bisa terlewat bila sebuah journal batal dibuat, dan itu wajar.
- **B. Bernomor urut tanpa boleh ada yang terlewat** — lebih rapi di mata sebagian auditor,
  tetapi menuntut penguncian antrean nomor. Bila dua petugas menyimpan journal bersamaan, satu
  harus menunggu, dan pada jam sibuk ini terasa lambat.
- **C. Nomor bebas diisi petugas** — paling luwes, paling rawan bentrok dan salah ketik.

#### ~~`ACC-OQ-033`~~ TERJAWAB 8 September 2026 → `ACC-DEC-046` (pilihan A — tolak, masuk daftar gagal) — Kejadian sah tetapi pemetaan akunnya belum ada
**Pemblokir:** YA · **Owner:** Rizki

PRD §20 dan §23 menyebut akun sementara dan akun perantara, tetapi tidak ada yang memutuskan
perlakuannya. `ACC-OQ-025` hanya membahas kejadian yang **gagal**, bukan kejadian sah yang
**belum punya pemetaan akun**.

- **A. Tolak, masuk daftar gagal, tidak ada journal yang dibuat (Direkomendasikan)** — buku
  besar tidak pernah berisi tebakan. Konsekuensinya angka laporan bisa kurang selama pemetaan
  belum dilengkapi, dan itu harus terlihat pada daftar periksa penutupan.
- **B. Tetap buat journal memakai akun sementara** — buku besar selalu lengkap dan seimbang,
  tetapi akun sementara bisa menumpuk dan harus dibersihkan sebelum tutup buku.

**Contohnya.** Fixed Asset mengirim kejadian penyusutan untuk kelompok aset baru "Alat
Laboratorium Molekuler" yang belum dipetakan ke akun beban penyusutan mana pun. Opsi A menahan
kejadian itu sampai akuntansi menambah pemetaan. Opsi B mencatat Rp 4.000.000 ke akun sementara
lalu memindahkannya nanti.

#### ~~`ACC-OQ-034`~~ TERJAWAB 8 September 2026 → `ACC-DEC-047` (pilihan A — masuk periode terbuka berikutnya) — Kejadian datang terlambat, periodenya sudah ditutup
**Pemblokir:** YA · **Owner:** Rizki

Tidak ada pertanyaan di §35 yang menangani persinggungan antara posting otomatis dan penguncian
periode.

- **A. Catat di periode terbuka berikutnya, tanggal dokumen asli tetap disimpan
  (Direkomendasikan)** — kejadian tidak pernah hilang, dan laporan periode yang sudah ditutup
  tidak berubah setelah dinyatakan final. Contoh: kejadian tertanggal 28 September masuk pada
  1 Oktober; journal-nya bertanggal akuntansi Oktober, tetapi menyimpan tanggal dokumen
  28 September untuk penelusuran.
- **B. Tolak, masuk daftar gagal, akuntansi memutuskan manual** — paling terkendali, tetapi
  menumpuk pekerjaan manual setiap awal bulan.
- **C. Buka kembali periode secara otomatis** — **tidak dianjurkan**; membuat angka laporan
  yang sudah final berubah diam-diam.

#### ~~`ACC-OQ-035`~~ TERJAWAB → `ACC-DEC-021` (pilihan A — diukur pada rupiah) — Keseimbangan diukur di mata uang mana
**Pemblokir:** tidak, tetapi mengunci invariant · **Owner:** Rizki

PRD §13 mewajibkan total debit sama dengan total kredit, sedangkan PRD §11 menyediakan dua
kolom nilai: nilai mata uang transaksi dan nilai mata uang dasar. Tidak dinyatakan yang mana
yang harus seimbang.

- **A. Keseimbangan diukur pada nilai rupiah (mata uang dasar) (Direkomendasikan)** — buku besar
  selalu seimbang apa pun mata uang transaksinya. Jawaban ini otomatis benar bila `ACC-OQ-010`
  memilih rupiah saja.
- **B. Harus seimbang di kedua mata uang sekaligus** — paling ketat, tetapi praktis mustahil
  saat kurs menghasilkan pembulatan.

#### ~~`ACC-OQ-036`~~ TERJAWAB → `ACC-DEC-024` (pilihan A — tidak boleh selama saldo belum nol) — Menonaktifkan akun yang saldonya belum nol
**Pemblokir:** tidak · **Owner:** Rizki

`ACC-OQ-007` hanya membahas perubahan kode akun, bukan penonaktifannya.

- **A. Tidak boleh dinonaktifkan selama saldo belum nol (Direkomendasikan)** — mencegah saldo
  tersembunyi yang tidak muncul di daftar akun aktif tetapi tetap ikut di neraca. Contoh: akun
  `1-1201 Piutang Asuransi X` bersaldo Rp 15.000.000 harus dipindahkan dulu lewat journal
  sebelum akun ditutup.
- **B. Boleh dinonaktifkan dengan peringatan** — lebih luwes, berisiko saldo terlupakan.

#### ~~`ACC-OQ-037`~~ TERJAWAB → `ACC-DEC-037` (pilihan A — per badan hukum) — Pemisahan pembukuan per badan hukum
**Pemblokir:** YA · **Sumber:** audit saat penyusunan blueprint, 1 September 2026 · **Owner:** Rizki

Tidak ada di `ACC-PRD-001` maupun di 36 pertanyaan sebelumnya. Ditemukan ketika memeriksa master
yang harus dirujuk `ACC-DEC-019`.

Bukti yang memicunya: kolom `LegalEntityId` dipakai pada **83 berkas** di `Areas/Corporate/`,
yaitu domain yang sama dengan Accounting, dan `MstCostCenter` yang wajib dirujuk Accounting
mensyaratkan kolom itu. Sebaliknya, modul Billing tidak memakainya sama sekali.

- **A. Ya, pembukuan dipisah per badan hukum (dipilih)** — konsisten dengan seluruh modul
  Corporate. Setiap badan hukum punya neraca sendiri, sebagaimana dituntut hukum perseroan.
- **B. Satu buku tunggal** — lebih sederhana, tetapi menyusul multi-badan-hukum nanti berarti
  membongkar COA, jurnal, dan periode sekaligus setelah ada data.
- **C. Disiapkan kolomnya, ditunda pemakaiannya** — jalan tengah, laporan MVP belum bisa dipilah.

**Akibat terpilihnya A:** `LegalEntityId` menjadi kolom wajib pada `AccChartOfAccount`,
`AccAccountingPeriod`, dan `AccJournal`. Unique index kode akun menjadi gabungan
`LegalEntityId` + `AccountCode`, bukan `AccountCode` saja. Neraca saldo dihitung per badan hukum.

---

## Catatan atas ketidakkonsistenan PRD

`ACC-CONF-002` — `ACC-PRD-001` §35 hanya menandai 8 pertanyaan sebagai pemblokir, sedangkan §38
Definition of Ready menuntut kepastian atas aturan COA, kebijakan penutupan, laporan MVP, dan
keamanan Accounting. Keempat hal itu berasal dari pertanyaan yang **tidak** ditandai pemblokir
(`ACC-OQ-006` sampai `008`, `018` sampai `021`, dan `028`).

Akibatnya gerbang §37 bisa dinyatakan lulus sementara §38 masih gagal. Wawancara ini
memperlakukan **seluruh 36 pertanyaan** sebagai wajib tertutup sebelum arsitektur dikunci, dan
mengabaikan pembedaan pemblokir/bukan-pemblokir milik §35 untuk keperluan itu. Bila owner ingin
memakai pembedaan §35 apa adanya, keputusan itu perlu dinyatakan tersendiri.

---

## Decision Log

| Decision ID | Type | Keputusan/pertanyaan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-001` | Decision | Accounting menjadi bounded context tersendiri | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-002` | Decision | Accounting pemilik tunggal Journal, Posting, GL, Period, Closing | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-003` | Decision | Finance adalah bounded context di luar Accounting | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-004` | Decision | Billing dan Kasir tetap di luar Accounting | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-005` | Decision | Transaksi sumber tetap milik modul penerbitnya | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-006` | Decision | Riwayat yang sudah disahkan permanen; koreksi lewat pembalikan atau journal koreksi | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-007` | Decision | Accounting boleh dikembangkan paralel dengan Finance | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4 |
| `ACC-DEC-008` | Decision | Migration Accounting boleh dibuat lebih dulu | Rizki | `approved` | Rizki, 1 September 2026 | `ACC-PRD-001@0.1` §4; **perlu ditinjau**, lihat `ACC-DEP-001` |
| `ACC-DEC-009` | Decision | **Garis potong rilis pertama = tulang punggung akuntansi.** Rilis pertama berisi COA, Jurnal manual, Pengesahan, Buku Besar, Periode, dan Neraca Saldo. Integrasi otomatis, jurnal berulang, impor CSV, tutup buku, serta Laba Rugi dan Neraca masuk tahap berikutnya | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-030` |
| `ACC-DEC-010` | Decision | **Alur hidup jurnal berbeda menurut jenis jurnal.** Jurnal manual memakai alur penuh Draft → Menunggu Persetujuan → Disetujui → Disahkan. Jurnal otomatis memakai alur pendek. Diperlukan tabel jenis jurnal yang menyimpan aturan alurnya | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-001` |
| `ACC-DEC-011` | Decision | **Satu kejadian keuangan resmi diterbitkan sekali, dikonsumsi Finance dan Accounting.** Kejadian membawa nomor unik yang sama bagi kedua konsumen, sehingga pencatatan ganda tercegah dan Accounting tidak menunggu Finance selesai | Rizki | `approved` **untuk sisi Accounting saja** | Rizki, 1 September 2026 | Jawaban `ACC-OQ-005`; lihat `CROSS_MODULE_DECISION_REQUIRED` di bawah |
| `ACC-DEC-012` | Decision | **Periode akuntansi memakai tiga status: Terbuka → Tutup Sementara → Tutup Permanen.** Pada Tutup Sementara, jurnal biasa ditolak tetapi jurnal penyesuaian dari akuntansi masih diterima. Pemeriksaan hak akses menjadi dua lapis | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-011` |
| `ACC-DEC-013` | Decision | **Periode akuntansi bulanan, tahun buku mengikuti tahun kalender, 12 periode setahun.** Contoh: periode `2026-09` berjalan 1 sampai 30 September 2026 | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-031` |
| `ACC-DEC-014` | Decision | **Nomor jurnal urut per jenis jurnal per bulan, dan nomor terlewat diperbolehkan.** Contoh `JU/2026/09/00001`. Tidak ada penguncian antrean nomor, sehingga beberapa petugas dapat menyimpan jurnal bersamaan tanpa saling menunggu | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-032` |
| `ACC-DEC-015` | Decision | **Empat peran terpisah.** Accounting Staff mengajukan, Accounting Approver menyetujui, Accounting Manager mengesahkan dan membalik. Wajib tersedia approver pengganti | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-002` |
| `ACC-DEC-016` | Decision | **Pembuat jurnal tidak pernah boleh menyetujui jurnalnya sendiri**, tanpa pengecualian nilai maupun jenis jurnal | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-003` |
| `ACC-DEC-017` | Decision | **Koreksi jurnal yang sudah disahkan memakai dua cara sesuai kasus.** Salah akun atau salah pihak dibalik penuh lalu dibuat ulang; salah nominal cukup jurnal penyesuaian atas selisihnya. Aturan tertulis kapan memakai yang mana wajib disusun agar petugas tidak memilih sesuka hati | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-015` |
| `ACC-DEC-018` | Decision | **Accounting V2 dimulai dari saldo awal saja**, tanpa memindahkan riwayat jurnal lama. Laporan pembanding tahun sebelumnya tidak tersedia di sistem baru | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-026` |
| `ACC-DEC-019` | Decision | **Dimensi akuntansi hanya Cost Center**, wajib diisi untuk akun beban dan tidak wajib untuk akun lain | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-008` |
| `ACC-DEC-020` | Decision | **Rilis pertama hanya mendukung rupiah.** Tidak ada kolom kurs, tidak ada perhitungan selisih kurs | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-010` |
| `ACC-DEC-021` | Decision | **Keseimbangan debit dan kredit diukur pada nilai rupiah.** Merupakan akibat langsung `ACC-DEC-020`; `ACC-OQ-035` tertutup tanpa pertanyaan terpisah | Rizki | `approved` | Rizki, 1 September 2026 | Turunan `ACC-DEC-020`, jawaban `ACC-OQ-035` |
| `ACC-DEC-022` | Decision | **Akun induk tidak pernah boleh menerima transaksi.** Hanya akun paling bawah yang dapat diisi jurnal | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-006` |
| `ACC-DEC-023` | Decision | **Kode akun tidak boleh diubah setelah akun mempunyai transaksi.** Bila diperlukan kode berbeda, buat akun baru lalu pindahkan saldonya lewat jurnal | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-007` |
| `ACC-DEC-024` | Decision | **Akun tidak boleh dinonaktifkan selama saldonya belum nol.** Saldo wajib dipindahkan lewat jurnal lebih dahulu | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-036` |
| `ACC-DEC-025` | Decision | **Jurnal yang belum seimbang boleh disimpan sebagai Draft, tetapi tidak boleh diajukan maupun disahkan.** Tombol Ajukan tetap mati sampai selisih menjadi nol | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-009` |
| `ACC-DEC-026` | Decision | **Hanya Accounting Manager yang boleh menutup periode**, karena penutupan mengunci pekerjaan seluruh rumah sakit | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-012` |
| `ACC-DEC-027` | Decision | **Periode yang sudah ditutup boleh dibuka kembali dengan alasan tertulis wajib**, dan alasan itu tercatat di jejak audit. Tidak diperlukan persetujuan tingkat lebih tinggi | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-013` |
| `ACC-DEC-028` | Decision | **Setelah periode dibuka kembali, hanya penyesuaian atau pembalikan baru yang diperbolehkan.** Transaksi lama tetap tidak dapat diubah, sesuai `ACC-DEC-006` | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-014` |
| `ACC-DEC-029` | Decision | **Pembalikan jurnal memerlukan persetujuan baru**, diperlakukan setara jurnal baru karena mengubah angka yang sudah dilaporkan | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-016` |
| `ACC-DEC-030` | Decision | **Laporan pada rilis pertama hanya Neraca Saldo dan Buku Besar.** Laba Rugi dan Neraca masuk tahap berikutnya karena menuntut klasifikasi COA yang matang | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-021`; sejalan `ACC-DEC-009` |
| `ACC-DEC-031` | Decision | **Enam peran Accounting dipakai:** Viewer, Staff, Approver, Manager, Auditor, dan Administrator. Pemetaan ke mekanisme hak akses yang sudah ada wajib diperiksa saat implementasi | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-028`; sejalan `ACC-DEC-015` |
| `ACC-DEC-032` | Decision | **Hanya pembacaan laporan keuangan dan riwayat pemetaan posting yang dicatat di jejak audit.** Pembacaan daftar dan rincian jurnal sehari-hari tidak dicatat | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-029` |
| `ACC-DEC-033` | Decision | **Saldo awal disahkan Accounting Manager dengan persetujuan pimpinan keuangan.** Wewenangnya di atas pengesahan jurnal biasa, karena saldo awal menentukan seluruh angka setelahnya | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-027` |
| `ACC-DEC-034` | Decision | **Laporan pajak berada di luar kepemilikan Accounting.** Accounting hanya menyediakan data akuntansi; penyusunan dan pelaporan pajak dimiliki pihak lain | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-022`; sejalan PRD §7.8 |
| `ACC-DEC-035` | Decision | **Pencegahan pencatatan ganda memakai dua kunci sekaligus:** nomor kejadian sebagai kunci utama, dan gabungan modul asal + nomor transaksi asal + jenis kejadian + versi sebagai jaring pengaman kedua. Diperlukan dua indeks unik | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-024` |
| `ACC-DEC-036` | Decision | ~~**Sembilan pertanyaan sisa ditandai `DEFERRED` ke Phase 2:**~~ **`superseded` 8 September 2026 oleh `ACC-DEC-045` sampai `ACC-DEC-053`.** Kesembilan pertanyaan sudah dijawab owner, sehingga penundaannya tidak lagi berlaku. Isi aslinya: `ACC-OQ-004`, `017`, `018`, `019`, `020`, `023`, `025`, `033`, `034`. Semuanya menyangkut integrasi otomatis, jurnal berulang, dan tutup buku, yang sudah berada di luar MVP menurut `ACC-DEC-009`. Rilis pertama boleh berjalan tanpa jawaban atas kesembilan pertanyaan itu | Rizki | `superseded` | Rizki, 1 September 2026; digantikan 8 September 2026 | Keputusan owner, 1 September 2026. Digantikan Amendment pass Phase 2 |
| `ACC-DEC-037` | Decision | **Pembukuan dipisah per badan hukum (`MstLegalEntity`).** COA, jurnal, periode, dan neraca saldo semuanya bercabang per `LegalEntityId`. Kode akun unik per badan hukum, keseimbangan debit-kredit diukur per badan hukum, dan satu jurnal tidak boleh mencampur dua badan hukum | Rizki | `approved` | Rizki, 1 September 2026 | Jawaban `ACC-OQ-037`; bukti: `LegalEntityId` dipakai 83 berkas di `Areas/Corporate/@aa837d7`, dan `MstCostCenter` mensyaratkannya |
| `ACC-DEC-038` | Decision | **Lifecycle registry `Acc` dinaikkan `PLANNED` → `ACTIVE`.** Baris canonical `| Corporate | AccountingManagement / Accounting | BUSINESS DOMAIN / MODULE | Acc | ACTIVE |`. Accounting memasuki tahap implementasi source model persisted. Wewenangnya **hanya** source model; `dotnet ef migrations add`, `dotnet ef database update`, perubahan shared database, deployment, production activation, dan bypass Migration Coordination Gate **tidak** termasuk. `BE-ACC-006` tetap punya gerbang tersendiri. Entri `Finance` / `Fin` tidak diubah | Rizki | `approved` | Rizki, 1 September 2026 | FINAL OWNER APPROVAL `ACC-BP-001` revisi 5, sesi 1 September 2026. Preseden: `Inp` (`RWI-DEC-068`, 24 Agustus 2026) dan `Mrc` (`RM-DEC-029`, 31 Agustus 2026), keduanya diaktifkan pemilik modulnya sendiri. Termaterialisasi di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` beserta catatan perubahan lifecycle |


| `ACC-DEC-039` | Decision | **Nama entity riwayat persetujuan jurnal adalah `AccJournalApproval`, bukan `AccJournalApprovalHistory`.** Artefak canonical — `erd/02-journal.md`, `erd/00-context-erd.md`, `erd/data-dictionary.md` bagian 6 beserta DDL-nya, dan `roadmap/backend-roadmap.md` — seluruhnya memakai `AccJournalApproval`. **Nama pada instruksi task bukan sumber kebenaran yang lebih tinggi daripada artefak canonical.** Entity tidak diubah menjadi `...History` | Rizki | `approved` | Rizki, 2 September 2026 | Pertentangan ditemukan saat `BE-ACC-005`, dilaporkan pada bagian 15.A laporan task dan tidak diputuskan sepihak. Implementasi `BE-ACC-005` sudah memakai nama canonical, jadi keputusan ini **tidak menuntut perubahan kode** |
| `ACC-DEC-040` | Decision | **Tanggal bisnis memakai `date`; waktu peristiwa memakai `timestamp with time zone`.** `AccountingDate` dan `DocumentDate` pada `AccJournal`, serta `StartDate` dan `EndDate` pada `AccAccountingPeriod`, bertipe `date`. `SubmittedAt`, `ApprovedAt`, `PostedAt`, `ActionAt`, `ClosedAt`, `ReopenedAt`, dan seluruh kolom waktu audit `IdentityModel` bertipe `timestamp with time zone`. Alasannya: **tanggal akuntansi menentukan periode pembukuan, bukan waktu kejadian** — menyimpan jam padanya membuka celah beda hari akibat zona waktu | Rizki | `approved` | Rizki, 2 September 2026 | Menyelesaikan pertentangan antara diagram ERD (`date`) dan DDL contoh pada `erd/data-dictionary.md` (`timestamp`). DDL contoh diperbaiki mengikuti keputusan ini. Implementasi `BE-ACC-004` dan `BE-ACC-005` sudah sesuai, jadi keputusan ini **tidak menuntut perubahan kode** |
| `ACC-DEC-041` | Decision | **MVP berjalan pada SATU badan hukum; penyaringan badan hukum per pengguna DITUNDA.** `LegalEntityId` tetap disimpan pada `AccChartOfAccount`, `AccAccountingPeriod`, dan `AccJournal`, dan tetap menegakkan **pemisahan data** (`ACC-DEC-037` tidak dibatalkan): kode akun tetap unik per badan hukum, satu jurnal tetap tidak boleh mencampur dua badan hukum. Yang ditunda hanya **penyaringan per pengguna** — pertanyaan "pengguna ini berhak atas badan hukum yang mana". Akibatnya `ACC-DEP-008` turun dari **blocker MVP** menjadi **prasyarat multi-badan-hukum**, dan acceptance `403` pada `BE-ACC-007`..`014` ditandai `DEFERRED`. Sebagai gantinya wajib ada **penjaga jumlah badan hukum**: bila badan hukum aktif lebih dari satu sementara penegakan belum ada, sistem menolak keras dan menyebutkan sebabnya | Rizki | `approved` | Rizki, 2 September 2026 | Keputusan owner, 2 September 2026. Dasar: `04-prd-to-mvp.md` baris 106 memang sudah menetapkan MVP selesai ketika **satu badan hukum** berjalan penuh; `UAT-15` menguji pemisahan data, bukan penolakan pengguna; dan mekanisme otorisasi badan hukum tidak ada di platform serta tidak ada yang akan membangunnya. Diverifikasi 2 September 2026: 17 controller menerima `LegalEntityId` dari `[FromQuery]`, **0** klaim badan hukum di JWT, **0** `HasQueryFilter` di seluruh repo |
| `ACC-DEC-042` | Decision | **Kode akun (`AccountCode`) dapat diubah selama akun belum dipakai baris jurnal yang disahkan.** Menyelesaikan pertentangan antara `ACC-API-0.1` — yang menulis `PUT` hanya mengubah "nama, induk, atau keterangan" — dengan `ACC-VALIDATION-0.2` bagian 1 dan acceptance `BE-ACC-007` (4), yang keduanya mengandaikan kode **dapat** diubah pada keadaan lain. Aturan validasi yang melarang sesuatu yang tidak pernah mungkin adalah aturan kosong. `ACC-API` naik `0.1` → `0.2`; deskripsi `PUT` diperbaiki; `UpdateChartOfAccountDto` memuat `AccountCode`. Jurnal `Draft` tidak mengunci kode | Rizki | `approved` | Rizki, 2 September 2026 | Pertentangan ditemukan saat `BE-ACC-007` dan dilaporkan pada laporan task bagian 6, tidak diputuskan sepihak. Implementasi sudah memakai bacaan ini, sehingga keputusan **tidak menuntut perubahan kode**. Dibuktikan `ChartOfAccountServiceTests.KodeAkunBertransaksi_GagalDiubah_Ditolak409` dan `JurnalDraft_TidakMenguncikanAkun` |
| `ACC-DEC-043` | Decision | **Accounting berjalan di atas badan hukum bertanda `IsDefault`, dan penjaga menuntut TEPAT SATU default — bukan tepat satu badan hukum aktif.** Menyempurnakan mekanisme `ACC-DEC-041` setelah pemeriksaan database sungguhan pada 2 September 2026 menemukan **tiga** badan hukum aktif: `LE-MMC-001` PT Metropolitan Medical Centre (bertanda `IsDefault`, memiliki 5 unit organisasi, 5 cost center, 3 lokasi kerja), serta `LE-MDC-001` dan `LE-MHS-001` yang keduanya kosong. Menolak berdasarkan **jumlah aktif** akan mematikan Accounting tanpa alasan sebenarnya, karena bahaya yang dijaga bukan "ada lebih dari satu badan hukum di master" melainkan **ketidakjelasan buku besar mana yang disentuh** — dan `IsDefault` sudah menjawabnya. Nol default maupun lebih dari satu default tetap **ditolak keras** `409`. Nol data modul lain disentuh | Rizki | `approved` | Rizki, 2 September 2026 | Ditemukan saat owner meminta pembuatan badan hukum pertama; pemeriksaan read-only dijalankan lebih dahulu justru untuk mencegah penambahan yang akan memperburuk keadaan. `IsDefault` adalah kolom platform yang sudah ada, bukan konsep baru yang dikarang Accounting. Dibuktikan `ChartOfAccountServiceTests.TigaBadanHukumAktifDenganSatuUtama_AccountingTetapBerjalan`, `LebihDariSatuBadanHukumUtama_SeluruhEndpointMenolak`, dan `TanpaBadanHukumUtama_SeluruhEndpointMenolak` |


### Keputusan Phase 2 — Amendment pass 8 September 2026

Sebelas baris berikut ditambahkan pada Amendment pass Phase 2. Sepuluh yang pertama menjawab
`ACC-XM-001` beserta sembilan pertanyaan yang dulu ditunda `ACC-DEC-036`; satu yang terakhir
adalah turunan yang muncul dari jawaban tutup tahun.

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-044` | Decision | **Finance yang menerbitkan kejadian keuangan resmi atas tagihan pasien.** Alurnya: Billing menyerahkan akibat keuangan tagihan ke Finance sesuai `BIL-INT-007`, `008`, dan `009`; Finance mencatatnya sebagai Piutang/Utang, lalu **menerbitkan satu kejadian keuangan resmi bernomor unik**; Accounting membaca kejadian itu lalu membuat jurnalnya. Accounting **tidak** berlangganan langsung ke Billing. Menjawab `ACC-XM-001` | Rizki (sisi Accounting); ratifikasi menuntut owner Billing dan owner Finance | `approved` **sisi Accounting**, `PENDING_RATIFICATION` sisi lintas modul | Rizki, 8 September 2026 | Dipilih karena **nol perubahan** pada `BIL-INTEGRATION-0.4` yang sudah `approved` 20 Agustus 2026, sehingga tidak melanggar PRD §36 aturan 13. **Dikonfirmasi owner Billing 9 September 2026** (`ACC-DEC-059`), lalu **DIPERLUAS `ACC-DEC-061`** menjadi seluruh kejadian keuangan, bukan hanya tagihan pasien. Ratifikasi bentuk pesan oleh owner Finance masih ditunggu |
| `ACC-DEC-045` | Decision | **Perlakuan kejadian keuangan masuk berbeda menurut jenis kejadiannya.** Jenis bervolume tinggi yang pemetaan akunnya sudah pasti — misalnya pengakuan piutang rawat jalan — langsung menjadi jurnal berstatus `Posted`. Jenis yang jarang dan bernilai besar — misalnya penghapusan piutang dan pelepasan aset tetap — menjadi jurnal `Draft` yang menunggu pemeriksaan manusia. Konsekuensinya perlu **satu master data baru: aturan perlakuan per jenis kejadian**. Menjawab `ACC-OQ-004` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan D pada `ACC-OQ-004` |
| `ACC-DEC-046` | Decision | **Kejadian sah yang jenisnya belum dipetakan ke akun mana pun DITOLAK dan masuk daftar gagal.** Tidak ada jurnal yang dibuat, dan tidak ada akun sementara yang dipakai. Buku besar tidak boleh berisi tebakan. Konsekuensi yang mengikat: **daftar kejadian tertahan wajib muncul pada daftar periksa penutupan bulan**, karena angka laporan bisa kurang selama pemetaannya belum dilengkapi. Menjawab `ACC-OQ-033` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-033`. Terkait `ACC-DEC-051` yang menjadikan kejadian gagal sebagai penghalang tutup bulan |
| `ACC-DEC-047` | Decision | **Kejadian yang datang setelah periodenya ditutup dicatat pada periode terbuka berikutnya, dengan tanggal dokumen asli tetap disimpan.** Tanggal akuntansi jurnal memakai periode terbuka; tanggal dokumen memakai tanggal kejadian sebenarnya. Periode yang sudah ditutup **tidak pernah dibuka kembali secara otomatis**. Menjawab `ACC-OQ-034` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-034`. Sejalan `ACC-DEC-040` yang sudah memisahkan `AccountingDate` dan `DocumentDate` pada `AccJournal`, sehingga **tidak menuntut kolom baru** |
| `ACC-DEC-048` | Decision | **Isi minimum pesan kejadian keuangan mengikuti calon `ACC-PRD-001` §22 apa adanya**, yaitu sepuluh bidang: nomor kejadian, jenis kejadian, modul asal, nomor transaksi asal, waktu kejadian, tanggal akuntansi, nilai, mata uang, penanda urutan, dan kunci anti-ganda. Pengirim wajib mengisi kesepuluhnya; pesan dengan bidang wajib kosong ditolak. Menjawab `ACC-OQ-023` | Rizki, owner Finance | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-023`. Cocok dengan `ACC-DEC-035` yang menuntut dua kunci anti-ganda, dan dengan `ACC-DEC-020` yang mengunci mata uang rupiah. **DIPERLUAS `ACC-DEC-060`** 9 September 2026 menjadi **dua belas** bidang, bertambah `CorrelationId` dan `CausationId`. Keputusan ini tidak dibatalkan — kesepuluh bidang aslinya tetap wajib |
| `ACC-DEC-049` | Decision | **Kejadian yang gagal diproses dicoba ulang 3 kali dengan jeda yang makin panjang, lalu masuk daftar gagal.** Sesudah percobaan ketiga gagal, kejadian berhenti dicoba dan **Accounting Manager diberi tahu**. Daftar gagal menyediakan tombol coba ulang manual. Tidak ada percobaan ulang tanpa batas. Menjawab `ACC-OQ-025` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-025`, termasuk penetapan penerima pemberitahuan yang sebelumnya belum diputuskan |
| `ACC-DEC-050` | Decision | **Jurnal berulang dibuat otomatis sebagai `Draft`; pengesahannya tetap manual.** Berlaku untuk penyusutan bulanan, sewa dibayar di muka, dan sejenisnya. Sistem tidak pernah mengesahkan jurnal berulang sendiri, sehingga kesalahan template ketahuan sebelum angkanya masuk buku besar. Menjawab `ACC-OQ-017` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-017` |
| `ACC-DEC-051` | Decision | **Hanya dua hal yang menghalangi penutupan bulan: jurnal yang belum disahkan, dan kejadian keuangan yang gagal diproses.** Lima calon lainnya — jurnal belum seimbang, integrasi belum cocok, penyusutan belum dijalankan, saldo di akun sementara, dan selisih saldo awal dengan saldo akhir — muncul sebagai **peringatan** yang boleh dilewati. Menjawab `ACC-OQ-018`. **DIPERLUAS `ACC-DEC-065`** 9 September 2026 menjadi **tiga** penghalang, bertambah shift kasir yang belum ditutup. **DIPERLUAS `ACC-DEC-070`** 10 September 2026 menjadi **enam** peringatan, bertambah kejadian keuangan tertahan. **DIKURANGI `ACC-DEC-077`** 14 September 2026 menjadi **lima** peringatan: saldo di akun sementara dicabut. **DIPERLUAS `ACC-DEC-076`** 14 September 2026 menjadi **empat** penghalang, bertambah rekonsiliasi control account | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-018`. Catatan: jurnal belum seimbang tidak perlu menjadi penghalang tersendiri karena `ACC-DEC-025` sudah melarangnya diajukan maupun disahkan |
| `ACC-DEC-052` | Decision | **Penutupan periode memerlukan persetujuan tertulis di dalam sistem.** Accounting Manager mengajukan penutupan, pimpinan keuangan menyetujuinya, dan keduanya tercatat beserta waktunya. Konsekuensinya penutupan menjadi dua langkah, dan wajib ada penyetuju pengganti saat pimpinan keuangan tidak bertugas. Menjawab `ACC-OQ-019` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-019`. Sejalan `ACC-DEC-016` (penyetuju bukan pembuat) dan `ACC-DEC-026` (hanya Accounting Manager yang menutup periode) |
| `ACC-DEC-053` | Decision | **Jurnal penutup tahun dihitung dan disusun sistem, pengesahannya manual.** Pada akhir tahun sistem menolkan saldo seluruh akun pendapatan dan beban, menghitung selisihnya, lalu menyusun jurnal penutup sebagai `Draft`. Accounting Manager yang mengesahkannya. Konsekuensinya perlu satu jenis jurnal baru khusus penutup tahun. Menjawab `ACC-OQ-020` | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Pilihan A pada `ACC-OQ-020` |
| `ACC-DEC-054` | Decision | **Seluruh selisih pendapatan dikurangi beban masuk ke SATU akun laba ditahan, tanpa pembagian ke akun lain lebih dahulu.** Akun laba ditahan berada di kelompok `3` Ekuitas. **Kode akun pastinya ditentukan pemilik proses akuntansi saat mengisi daftar akun**, dan itu keputusan pengisian data, bukan keputusan rancangan. Bila kelak ada aturan pembagian laba dari pemegang saham, pembagiannya dibuat sebagai jurnal manual terpisah sesudah jurnal penutup disahkan | Rizki | `approved` | Rizki, 8 September 2026 | Keputusan owner, 8 September 2026. Turunan `ACC-DEC-053`, menutup pertanyaan tambahan yang tertulis pada `ACC-OQ-020` — akun laba ditahan mana yang dipakai dan apakah ada pembagian sebelumnya |


### Keputusan turunan gerbang kelengkapan — 8 September 2026

Tiga baris berikut menutup gap yang ditemukan `requirement-completeness-gate` pada hari yang
sama. Buktinya ada di [evidence/08-phase2-requirement-completeness-gate.md](evidence/08-phase2-requirement-completeness-gate.md).

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-055` | Decision | **Peran Accounting bertambah menjadi TUJUH; peran ketujuh adalah `Accounting Director`.** Peran ini menyandang **satu** hak akses saja, yaitu `Period : Approve` — menyetujui penutupan periode. Hak `Period : Close` tetap milik Accounting Manager. Dengan begitu yang mengajukan penutupan bukan yang menyetujuinya, sejalan prinsip empat mata `ACC-DEC-016`. Peran ini juga menjadi padanan resmi istilah "pimpinan keuangan" pada `ACC-DEC-033` (pengesahan saldo awal) dan `ACC-DEC-052` (penutupan periode). `ACC-DEC-031` **diperluas**, bukan dibatalkan. Menutup `DEC-ACC-P2-001` | Rizki | `approved` | Rizki, 8 September 2026 | Gap ditemukan `requirement-completeness-gate` 8 September 2026: `ACC-DEC-052` memakai istilah "pimpinan keuangan" yang tidak ada padanannya di enam peran `ACC-DEC-031` maupun di `ACC-PERMISSION-0.3`, sehingga tombol Setujui Penutupan tidak punya pemilik yang dapat ditegakkan. `ACC-PERMISSION` naik `0.3` → `0.4` |
| `ACC-DEC-056` | Decision | **Kotak masuk kejadian keuangan Phase 2 TIDAK menyimpan pengenal pasien.** Yang disimpan hanya **modul asal** dan **nomor transaksi asal**; nama pasien, nomor rekam medis, dan nomor kunjungan **dilarang** disimpan di seluruh tabel Accounting. Penelusuran ke pasien dilakukan dengan membuka modul asalnya memakai nomor transaksi tersebut. Akibatnya Accounting tetap **nol kolom data pribadi** persis seperti MVP, dan layar Kejadian Gagal menampilkan nomor transaksi, bukan nama pasien. Menutup `DEC-ACC-P2-004` | Rizki | `approved` | Rizki, 8 September 2026 | Gap ditemukan `requirement-completeness-gate` 8 September 2026: Phase 2 adalah fase pertama yang menerima data berasal dari tagihan pasien, tetapi batas penyimpanan pengenal pasien belum pernah dinyatakan tegas. Meneruskan `02-backend-architecture.md` bagian 11 dan `ACC-DEC-004` ke Phase 2 |
| `ACC-DEC-057` | Decision | **Pemberitahuan kejadian gagal memakai penanda jumlah pada menu, ditambah catatan `LoggerService`.** Menu Kejadian Gagal membawa angka jumlah kejadian yang belum ditangani, dan setiap kegagalan dicatat lewat `LoggerService` yang sudah dipakai seluruh modul. **Tidak ada** pengiriman surel dan **tidak ada** SignalR Hub baru pada rilis pertama Phase 2. Menutup `DEC-ACC-P2-003`. **Catatan 28 September 2026:** penanda jumlah di menu **ditunda** oleh `ACC-DEC-094`; angkanya kini hanya di tab layar Kotak Masuk. Keputusan ini tetap berlaku dan belum terpenuhi penuh | Rizki | `approved` | Rizki, 8 September 2026 | Diperiksa langsung pada `02c3219`: nol layanan pemberitahuan umum di repository; satu-satunya Hub adalah `Hubs/QueueHub.cs` untuk antrian, dan nol berkas bernama `*Notif*`. Melengkapi `ACC-DEC-049` yang menetapkan penerimanya tetapi bukan salurannya |


### Keputusan koreksi rancangan — 8 September 2026

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-058` | Decision | **Aturan posting berbentuk DAFTAR BARIS, bukan sepasang akun.** `AccPostingRule` menjadi induk yang membawahi `AccPostingRuleLine`, meniru pola `AccJournal` dan `AccJournalLine` yang sudah terbukti. Satu aturan karena itu dapat menghasilkan tiga baris atau lebih. Konsekuensi yang mengikat: **pesan kejadian keuangan dapat membawa rincian nilai** (*komponen*) di samping nilai totalnya, dan setiap baris aturan menunjuk komponen mana yang dipakainya. Tanpa rincian itu, aturan berbaris banyak tidak tahu angka mana untuk baris mana. Kejadian yang membawa komponen tanpa baris aturan yang cocok diperlakukan sama seperti kejadian tanpa pemetaan: **Tertahan** (`ACC-DEC-046`) | Rizki | `approved` | Rizki, 8 September 2026 | Ditemukan saat peninjauan rancangan terhadap alur akuntansi rumah sakit, 8 September 2026. Bentuk sepasang akun tidak dapat mengungkapkan tiga hal yang lazim di rumah sakit: **jasa medis dokter** (1 debit 2 kredit), **potongan penjualan** (2 debit 1 kredit), dan **HPP farmasi bersamaan dengan pendapatannya**. Potongan penjualan bahkan tidak dapat dipecah menjadi dua kejadian seimbang tanpa akun perantara, sementara akun perantara dilarang `ACC-DEC-046`. Menaikkan `ACC-API` `0.6` → `0.7`, `ACC-VALIDATION` `0.4` → `0.5` |


### Ratifikasi lintas modul — 9 September 2026

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-059` | Decision | **`ACC-DEC-044` DIKONFIRMASI owner Billing.** Rantainya Billing → Finance → Accounting, dan **Finance menerbitkan kejadian keuangan tersendiri**, bukan meneruskan `BilArHandoff`. Tiga hal ikut dikunci: (1) `ACKNOWLEDGED` pada handoff Billing berarti **Finance sudah berhasil mencatat AR/AP** — bukan sekadar mengetahui, dan **bukan** sudah dijurnal, sehingga status itu **bukan urusan Accounting**; (2) utang jasa dokter baru layak diakui pada `READY` + `ReadyAt`, bukan `CREATED`; (3) `BIL-INTEGRATION-0.4` **tidak berubah arah maupun bentuk dasarnya**. Akibatnya **Accounting DILARANG mengonsumsi `BilArHandoff` langsung** — karena Finance menerbitkan kejadian terpisah, membaca keduanya akan menghasilkan dua jurnal atas satu tagihan | Owner Billing, Rizki | `approved` **sisi Billing**; bentuk pesan Finance → Accounting **belum** diratifikasi owner Finance | Owner Billing, 9 September 2026 | Jawaban tertulis owner Billing atas enam pertanyaan [`evidence/10`](evidence/10-billing-arap-handoff-scan.md) bagian 8, dicatat apa adanya pada bagian 19. Menutup pilihan B dan C pada bagian 5 dengan bukti, bukan pendapat. **Tabel `BilArHandoff` diperiksa owner: sudah dibuat, masih kosong** — sehingga kekhawatiran handoff menumpuk tanpa konsumen gugur |


### Keputusan penelusuran lintas modul — 9 September 2026

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-060` | Decision | **Pesan kejadian keuangan bertambah dua bidang wajib menjadi DUA BELAS: `CorrelationId` dan `CausationId`.** Keduanya disimpan pada kotak masuk kejadian dan **diteruskan ke jurnal** sebagai penelusuran. Dengan begitu pertanyaan *"jurnal ini berasal dari tagihan pasien yang mana"* terjawab dari satu tempat, tanpa membuka modul Finance. Menutup `DEC-ACC-P2-010`. Menaikkan `ACC-API` `0.7` → `0.8` dan `ACC-VALIDATION` `0.5` → `0.6` | Rizki | `approved` **sisi Accounting**; bentuk pesan tetap menunggu ratifikasi owner Finance | Rizki, 9 September 2026 | Dipicu jawaban owner Billing nomor 4, 9 September 2026: kejadian Finance *"tetap membawa correlation/causation ke source Billing"*. Tanpa kedua bidang itu, `SourceTransactionId` hanya berisi nomor pencatatan AR milik Finance, sehingga penelusuran ke faktur Billing **terputus di Finance** — padahal Finance sudah bersedia membawakan penghubungnya. Rinciannya di [`evidence/10`](evidence/10-billing-arap-handoff-scan.md) bagian 21.2 |


### Keputusan pola subledger — 9 September 2026

Tiga keputusan lahir dari jawaban owner Billing atas pertanyaan 7–12.

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-061` | Decision | **Finance adalah penerbit TUNGGAL seluruh kejadian keuangan ke Accounting**, memperluas `ACC-DEC-044` yang semula hanya menyebut tagihan pasien. Billing menerbitkan **fakta operasional** ke Finance, bukan jurnal, dan **tidak** menerbitkan langsung ke Accounting. Berlaku juga untuk penghapusan piutang: **Billing tetap pemilik alur persetujuannya**, sementara **Finance** yang mengurangi saldo AR dan menerbitkan kejadiannya. Ditegaskan pula bahwa **Accounting DILARANG membaca tabel modul lain** — penambahan handoff/event adalah satu-satunya jalur yang sah. **Tidak semua perubahan status menjadi jurnal**; Finance yang menentukan mana yang menjadi kejadian keuangan | Owner Billing, Rizki | `approved` sisi Billing | Owner Billing, 9 September 2026 | Jawaban 7, 8, dan 11 atas pertanyaan bagian 17, dicatat pada [`evidence/10`](evidence/10-billing-arap-handoff-scan.md) bagian 23. **Menyederhanakan** rancangan: kotak masuk kejadian hanya melayani satu sumber. Mengoreksi dugaan kami bahwa sepuluh dari sebelas peristiwa milik Billing/Kasir |
| `ACC-DEC-062` | Decision | **Accounting memakai pola SUBLEDGER dan CONTROL ACCOUNT.** Buku besar memegang **saldo ringkas**; rincian tiap transaksi, tender, dan voucher tetap tinggal di subledger modul asalnya untuk keperluan audit. Dua penerapannya: (1) **kas diringkas per shift kasir** — satu kejadian per shift, bukan per transaksi, sehingga `SourceTransactionId` berisi nomor shift; (2) **kas kecil punya control account sendiri**, terpisah dari Kas Kasir, dan dampak finansialnya tetap masuk buku besar. Akibatnya `Kas Kasir` dan `Kas Kecil` adalah **control account** yang saldonya wajib cocok dengan subledger masing-masing, dan ketidakcocokan itu yang dicari saat rekonsiliasi | Owner Billing, Rizki | `approved` sisi Billing | Owner Billing, 9 September 2026 | Jawaban 9 dan 12. Menurunkan volume jurnal dari puluhan ribu baris per bulan menjadi beberapa baris per hari, dengan penelusuran tetap terjaga lewat nomor shift. Menjawab pula kepedulian rekonsiliasi yang dicatat 8 September. Sejalan `PC-DEC-001` milik Billing yang menyatakan kas kecil dan kas fisik shift kasir adalah dua uang berbeda |
| `ACC-DEC-063` | Decision | **Selisih kas kasir dijurnal saat `REVIEWED`, bukan saat `CLOSED_WITH_VARIANCE`.** `CLOSED_WITH_VARIANCE` berarti selisihnya baru terdeteksi dan sebabnya belum diketahui; menjurnalnya saat itu berarti mengakui beban yang mungkin ternyata hanya salah hitung, lalu harus dibalik. `REVIEWED` berarti disposisinya sudah disahkan, sehingga yang masuk buku besar sudah berupa keputusan. Kejadian deteksi tetap boleh dikirim sebagai **pemberitahuan tanpa jurnal** | Rizki | `approved` | Rizki, 9 September 2026 | Jawaban 10 menawarkan dua bentuk — dua kejadian, atau satu jurnal saat `REVIEWED`. Dipilih yang kedua karena lebih sederhana dan tidak menaruh dugaan di buku besar. Sejalan `ACC-DEC-046` yang melarang buku besar berisi tebakan |


### Keputusan control account — 9 September 2026

Tiga keputusan owner sesudah membaca dampak jawaban owner Billing terhadap Phase 1 dan Phase 2.

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-064` | Decision | **Control account DIKUNCI dari jurnal manual umum.** Cakupannya empat kelompok akun: **Kas Kasir, Kas Kecil, Piutang, dan Hutang**. Pencatatan ke keempatnya hanya sah lewat kejadian akuntansi atau subledger, **bukan** lewat layar Jurnal Manual. Jurnal manual **tetap diperbolehkan** untuk akun non-control — penyesuaian, akrual, koreksi beban, dan jurnal penutup. Konsekuensi teknis: `AccChartOfAccount` bertambah satu kolom penanda, dan `AccJournalService` menolak baris jurnal manual yang menunjuk akun bertanda itu. **Ini perubahan pada artefak Phase 1**, dikerjakan sebagai bagian Phase 2 | Rizki | `approved` | Rizki, 9 September 2026 | Turunan `ACC-DEC-062`. Tanpa penguncian ini, satu jurnal manual ke `Kas Kasir` langsung membuat saldo buku besar tidak cocok dengan subledger kasir — **tanpa error apa pun**, hanya angkanya berselisih saat rekonsiliasi. Penanda disimpan sebagai kolom karena **tidak dapat diturunkan** dari data lain: `Kas Kasir` dan `Piutang` sama-sama berjenis `Asset`, tetapi tidak setiap akun `Asset` adalah control account — berbeda dari `ACC-DEC-019` yang menolak kolom `RequiresCostCenter` justru karena dapat diturunkan dari `AccountType` |
| `ACC-DEC-065` | Decision | **Shift kasir yang belum ditutup MENJADI PENGHALANG penutupan periode**, sehingga penghalang tutup bulan bertambah dari dua menjadi **tiga**. Karena Accounting **tidak boleh** membaca tabel Finance maupun Billing (`ACC-DEC-061`), penegakannya memakai kejadian: Finance/Kasir wajib menerbitkan kejadian **`CASH_SHIFT_CLOSED`**, dan Accounting hanya **memvalidasi keberadaan kejadian itu** sebelum penutupan diizinkan. Accounting tidak pernah menanyakan keadaan shift langsung ke modul asalnya. Memperluas `ACC-DEC-051` | Rizki | `approved` | Rizki, 9 September 2026 | Celah ditemukan 9 September 2026 saat menilai dampak `ACC-DEC-062`: karena kas datang **per shift**, shift yang melewati pergantian bulan dan belum ditutup membuat kasnya tidak pernah sampai ke buku besar — dan periode tetap dapat ditutup dengan angka kas yang belum lengkap. Bentuk penegakan lewat kejadian menjaga batas `ACC-DEC-061` tetap utuh |
| `ACC-DEC-066` | Decision | **Rekonsiliasi control account masuk Phase 2, bukan penghalang Phase 1.** Isinya tiga: **perbandingan saldo buku besar**, **perbandingan saldo subledger**, dan **laporan selisih**. Lingkup Phase 1 **tidak berubah** dan tetap: COA, Jurnal, Posting, Buku Besar, dan Neraca Saldo — menegaskan `ACC-DEC-030` tanpa mengubahnya | Rizki | `approved` | Rizki, 9 September 2026 | Turunan `ACC-DEC-062`: pola control account baru bermakna bila ada yang membandingkan saldo buku besar dengan total subledger. Sebelumnya kemampuan ini tidak ada di roadmap mana pun. **Satu pertanyaan turunan masih terbuka** — dari mana Accounting memperoleh saldo subledger, mengingat ia dilarang membaca tabel modul lain. Dicatat sebagai `DEC-ACC-P2-011` |
| `ACC-DEC-067` | Decision | **Jurnal penutup tahun `JT` DITERIMA periode `SoftClosed`.** Masa tenggang tutup buku kini menerima tiga jenis jurnal, bukan dua: penyesuaian `JP`, pembalikan `JB`, dan penutup tahun `JT`. Periode `Closed` tetap menolak semuanya. Menaikkan `ACC-STATE` `0.2` → `0.3` pada bagian 2.2 | Rizki | `approved` | Rizki, 10 September 2026 | Ditemukan saat mengerjakan `BE-ACC-P2-010`. Tanpa keputusan ini tutup tahun **mustahil dijalankan**, dan mustahilnya diam-diam: `ACC-VALIDATION-0.6` bagian 5 menuntut seluruh periode tahun itu sudah tertutup sebelum jurnal penutup boleh disusun, sementara tanggal akuntansi jurnal penutup wajib berada **di dalam** tahun yang ditutup — yaitu tepat pada periode yang barusan ditutup itu. Akibatnya jurnal penutup lahir sebagai draft yang **tidak pernah dapat diajukan maupun disahkan**, karena syarat ke-9 `ACC-STATE-0.1` bagian 1.3 memeriksa aturan yang sama saat pengajuan dan pengesahan. Menuntut `Closed` justru mengunci selamanya: periode tutup permanen tidak menerima jurnal apa pun, termasuk jurnal penutupnya sendiri. Bukti: [`be-acc-p2-010`](task/report/backend/be-acc-p2-010-pratinjau-dan-penyusunan-jurnal-penutup-tahun.md) |
| `ACC-DEC-068` | Decision | **Koreksi sesudah jurnal penutup tahun disahkan memakai jalur pembalikan yang sudah ada**, tanpa mekanisme "buka kembali tahun buku". Urutannya tiga langkah: (1) balik jurnal penutupnya lewat `POST /journals/{id}/reverse` — menuntut persetujuan baru (`ACC-DEC-029`); (2) buka kembali periode Desember beserta alasan tertulis (`ACC-DEC-027`), masukkan jurnal yang terlewat, lalu tutup lagi; (3) susun ulang jurnal penutupnya. **Menutup `DEC-ACC-P2-006`** | Rizki | `approved` | Rizki, 10 September 2026 | Menegaskan `ACC-DEC-006`: riwayat yang sudah disahkan permanen, koreksi berarti **menambah** jurnal, bukan mengubah yang lama. Tahun buku karena itu tidak butuh lifecycle sendiri — sejalan `02-backend-architecture.md` yang menolak aggregate `AccFiscalYear`. Sudah terbukti berjalan pada acceptance (6) `BE-ACC-P2-010`: sesudah pembalikan disahkan, saldo keempat akun kembali persis ke angka sebelum ditutup dan laba ditahan kembali nol |
| `ACC-DEC-069` | Decision | **Ratifikasi tiga delta implementasi yang selama ini menggantung.** (1) `AccPeriodClosingApproval` memakai `Restrict`, **bukan** `Cascade` seperti tulisan kamus data bagian 16 — riwayat persetujuan adalah bukti audit dan tidak boleh ikut terhapus bersama periodenya; kamus data yang disesuaikan, bukan kodenya. (2) Pengaturan akuntansi menolak `422` pada **dua** keadaan tambahan di luar tulisan kartu: akun laba ditahan milik badan hukum lain, dan akun laba ditahan yang sudah tidak aktif. (3) `GET /configuration/{legalEntityId}` menjawab `200` ber-`isConfigured: false` saat pengaturan belum ada, **bukan** `404` | Rizki | `approved` | Rizki, 10 September 2026 | Ketiganya menutup kesalahan yang **tidak menimbulkan error**. Akun badan hukum lain membuang laba ke buku besar orang lain (`ACC-DEC-037`) dengan jurnal yang tetap seimbang; akun nonaktif membuat tutup tahun gagal tepat di akhir tahun buku, saat paling mahal diperbaiki; `Cascade` menghapus jejak siapa menyetujui penutupan periode tanpa satu pun peringatan. Butir (3) membedakan "belum diisi" dari "gagal dibaca" — belum diisi adalah keadaan wajar bagi rumah sakit yang baru memakai modul ini. Bukti: [`be-acc-p2-001`](task/report/backend/be-acc-p2-001-entity-dan-enum-penutupan-periode.md), [`be-acc-p2-009`](task/report/backend/be-acc-p2-009-endpoint-pengaturan-akuntansi.md) |
| `ACC-DEC-070` | Decision | **Kejadian keuangan tertahan menjadi peringatan keenam pada daftar periksa penutupan.** `ACC-DEC-051` menyebut lima peringatan; `AccPeriodClosingService` sejak awal mengembalikan **enam**, yang keenam berkode `HELD_EVENTS`. **Yang benar adalah kode** — keputusan ini yang menyesuaikan, bukan kodenya yang dicabut. Kejadian tertahan tetap **peringatan**, bukan penghalang: ia tidak menahan penutupan. Memperluas `ACC-DEC-051` tanpa mengubah filosofinya | Rizki | `approved` | Rizki, 10 September 2026 | Kejadian tertahan adalah kejadian keuangan yang **tidak pernah menjadi jurnal**, jadi saat tutup bulan ia berarti transaksi yang belum sampai ke buku besar — persis kelas hal yang menjadi tugas daftar periksa penutupan untuk memunculkan. Mencabutnya dari kode akan membuang sinyal yang benar. Tetap peringatan dan bukan penghalang karena ia menunggu **pekerjaan pemetaan yang wajar dijadwalkan**, bukan gangguan yang menuntut tindakan segera — alasan yang sama dipakai `ACC-DEC-057` untuk tidak menghitungnya pada penanda angka di menu. Menutup `ACC-GAP-012`. Bukti: `AccPeriodClosingService.cs` daftar `peringatan`, enam butir |
| `ACC-DEC-071` | Decision | **Rekonsiliasi control account memakai saldo subledger yang diterbitkan Finance per periode akuntansi, bukan API pull.** Menutup `DEC-ACC-P2-011` dengan memilih kemungkinan (a). Enam ketetapannya: **(1)** rekonsiliasi dilakukan pada **cut-off periode akuntansi**, bukan langsung/live. **(2)** Finance adalah penerbit saldo subledger **final** untuk setiap control account pada periode itu. **(3)** Kejadian yang diterbitkan memuat sekurang-kurangnya `LegalEntity`, `AccountingPeriod`, `ControlAccount`, `SubledgerBalance`, dan `AsOfDate`. **(4)** Accounting **tidak** membaca tabel Finance maupun Billing, dan **tidak** melakukan API pull ke Finance — menegaskan `ACC-DEC-061`. **(5)** Accounting membandingkan saldo subledger yang diterima dengan saldo buku besar pada periode/cut-off yang sama, lalu mencatat selisihnya sebagai hasil rekonsiliasi. **(6)** Rekonsiliasi menjadi **bagian proses penutupan periode**: bila saldo subledger belum diterima, atau hasilnya belum cocok, penutupan **tidak boleh dianggap selesai**. Model live/API pull (kemungkinan b) **tidak dipakai pada Phase 2** | Rizki | `approved` | Rizki, 10 September 2026 | Dipilih karena menjaga arah aliran tetap satu — Finance ke Accounting — sehingga tidak ada pola integrasi baru yang perlu diamankan, dan menumpang kotak masuk kejadian yang memang sudah direncanakan gelombang `P2-1`. Kelemahan "potret basi" pada penerbitan berkala **tidak berlaku** di sini karena saldonya terikat pada periode, bukan pada waktu: rekonsiliasi periode yang sudah ditutup memberi jawaban yang sama selamanya, dan itulah yang dicari auditor. Konsekuensinya terhadap daftar periksa penutupan dicatat pada `ACC-GAP-013` |


### Keputusan penegakan control account — 11 September 2026

Dua keputusan owner yang dibutuhkan `BE-ACC-P2-012` sebelum kodenya boleh ditulis. Keduanya
menutup jalan memutar di sekitar `ACC-DEC-064`: jalur koreksi dan jalur template, yang keduanya
menyusun baris jurnal tanpa melewati layar Jurnal Manual.

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-072` | Decision | **Koreksi jurnal Disahkan yang menyentuh control account: pembalikan penuh `JB` DIBOLEHKAN, jurnal penyesuaian `JP` yang barisnya menunjuk control account DITOLAK.** **(1)** `POST /journals/{id}/reverse` dengan `CorrectionType = FullReversal` boleh membalik jurnal yang barisnya menyentuh control account. Barisnya disalin terbalik dari jurnal asal, sehingga pembalikan **tidak dapat memasukkan akun yang tidak ada di jurnal asal**, dan hasil bersihnya justru mengembalikan saldo control account ke keadaan sebelum jurnal asal. Tetap menuntut persetujuan baru (`ACC-DEC-029`). **(2)** `CorrectionType = Adjustment` ditolak `422` bila **satu saja baris penyesuaiannya** menunjuk akun ber-`IsControlAccount = true`, **terlepas dari isi jurnal asalnya**. Sebaliknya, penyesuaian atas jurnal asal yang menyentuh control account tetap boleh selama barisnya sendiri hanya menyentuh akun non-control — misalnya memindahkan pendapatan yang salah akun. **(3)** Pengecualian butir (1) dikenali dari **asal-usulnya** — jurnal lahir dari `ReverseAsync`, `ReversalOfJournalId` terisi, dan barisnya belum diubah manusia — **bukan dari kode jenis `JB`**. Jurnal pembalik yang barisnya diubah lewat Form Jurnal sesudah terbit diperiksa seperti jurnal manual. **(4)** Koreksi **nilai** control account yang sesungguhnya — bukan pembatalan — tetap hanya lewat kejadian dari Finance. Sebelum Finance berdiri, satu-satunya koreksi atas jurnal semacam itu adalah balik penuh. Menutup keputusan terbuka pertama `BE-ACC-P2-012` | Rizki | `approved` | Rizki, 11 September 2026 | Baris penyesuaian **diketik bebas** oleh petugas (`ReverseJournalRequest.AdjustmentLines`, `AccJournalService.ReverseAsync`) dan boleh dibuat atas jurnal Disahkan **mana pun**. Tanpa butir (2), jurnal Disahkan apa saja dapat "disesuaikan" dengan baris debit Kas Kasir, dan `ACC-DEC-064` menjadi percuma. Butir (3) wajib karena **Form Jurnal menerima jenis jurnal apa pun**: diperiksa di `QuilvianNewDevRizki` 11 September 2026, satu-satunya jurnal di sana, `JB/2026/09/00001`, berjenis Jurnal Pembalik tetapi `ReversalOfJournalId`-nya kosong — dibuat lewat Form Jurnal. Pengecualian menurut kode jenis dengan demikian dapat diakali siapa pun yang memilih jenis `JB` di layar. Pada tanggal yang sama nol jurnal menyentuh control account, sehingga keputusan ini tidak mengunci data yang sudah ada |
| `ACC-DEC-073` | Decision | **Template jurnal berulang yang barisnya menunjuk control account DITOLAK saat disimpan dan saat diaktifkan — bukan saat diterbitkan.** **(1)** `POST` dan `PUT /recurring-journals` menolak `422` bila ada baris template yang menunjuk akun ber-`IsControlAccount = true`, dan pesannya menyebut akun mana. **(2)** `PATCH /recurring-journals/{id}/activate` menjalankan pemeriksaan yang sama, sehingga template yang disimpan **sebelum** akunnya ditandai control tertangkap saat hendak dihidupkan. **(3)** Penerbitan — `POST /{id}/generate` maupun penjadwal — **tidak** memeriksa ulang. Draft hasil template diperlakukan sebagai jalur otomatis dan lolos pemeriksaan `BE-ACC-P2-012` saat diajukan. **(4)** Draft hasil template yang barisnya **diubah lewat Form Jurnal** diperiksa seperti jurnal manual. **(5)** Mengoreksi `ACC-VALIDATION-0.6` bagian 3b yang menyebut template berulang sebagai jalur sah menuju control account — itu bertentangan dengan `ACC-DEC-064`, yang hanya mengizinkan kejadian akuntansi atau subledger. **Sisa risiko yang diterima:** template yang **sudah aktif** lalu salah satu akunnya baru ditandai control tetap terbit sampai dinonaktifkan atau diubah. Menutup keputusan terbuka kedua `BE-ACC-P2-012` | Rizki | `approved` | Rizki, 11 September 2026 | `AccRecurringJournalService` tidak memeriksa `IsControlAccount` sama sekali — di seluruh `Areas/Corporate/AccountingManagement/` penanda itu hanya dibaca layanan rekonsiliasi dan daftar akun. Tanpa keputusan ini, siapa pun yang berhak membuat template dapat menjurnal "debit Kas Kasir" setiap bulan tanpa kejadian apa pun. Ditolak di hulu, bukan saat terbit, karena saat simpan dan aktifkan **ada manusia yang membaca pesan penolakannya**; penolakan saat terbit terjadi di penjadwal, tanpa penonton, dan hanya berujung draft yang tidak pernah muncul. Menyentuh kode `BE-ACC-P2-007`. Diperiksa 11 September 2026: nol template di `QuilvianNewDevRizki`, sehingga tidak ada template lama yang terkunci |

### Keputusan owner hasil review "rencana sampai 100%" — 14 September 2026

Delapan keputusan berikut diambil Rizki sesudah review kesiapan modul yang membandingkan PRD,
roadmap, dan source (`rizkiG` `b3ab542e`, `RizkiV2` `f6b1498fe`). Nomor `OD-ACC-##` adalah nomor
pertanyaan pada review itu; nomor resminya `ACC-DEC-###`.

**Yang sengaja TIDAK diputuskan dan tetap terbuka:** `OD-ACC-01` (boleh tidaknya kode kotak masuk
kejadian dibangun sebelum ratifikasi Finance), `OD-ACC-04` (bentuk final pesan kejadian),
`OD-ACC-05` (autentikasi penerbit), `OD-ACC-06` = `DEC-ACC-P2-002` (daftar jenis kejadian),
`OD-ACC-07` (deteksi shift kasir terbuka), `OD-ACC-08` (bentuk kejadian saldo subledger), definisi
peringatan `DEPRECIATION_NOT_RUN` dan `OPENING_CLOSING_MISMATCH`, serta ratifikasi lintas modul
`ACC-XM-001`. Seluruhnya menyangkut Finance, Kasir, atau definisi bisnis yang belum ada.

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-074` | Decision | **Jurnal hasil kejadian akuntansi memakai jenis jurnal yang ditetapkan pada aturan posting, dan pelaku otomatisnya diambil dari konfigurasi.** (1) `AccPostingRule` bertambah kolom `JournalTypeId` — setiap aturan menyebut jenis jurnal yang dihasilkannya, sama seperti `AccRecurringJournalTemplate.JournalTypeId`. (2) Jurnal yang dibuat mesin posting mencatat pelaku dari konfigurasi `SystemActorUserId`, mengikuti pola `AccRecurringJournalSchedulerOptions.SystemActorUserId`. **Contoh:** aturan untuk jenis kejadian pengakuan piutang menunjuk jenis jurnal `JU`, sehingga jurnal yang terbentuk bernomor `JU/2026/10/00001` dan pembuatnya tercatat sebagai akun sistem, bukan petugas mana pun. Menjawab `OD-ACC-02` | Rizki | `approved` | Rizki, 14 September 2026 | Review 14 September 2026 menemukan `AccJournal.JournalTypeId` wajib diisi, sementara rancangan `AccPostingRule` dan `AccAccountingEvent` tidak punya kolom jenis jurnal sama sekali — mesin posting tidak akan tahu jenis jurnal apa yang harus dibuat. Diwujudkan `BE-ACC-P2-015` |
| `ACC-DEC-075` | Decision | **Kejadian berjenis yang belum dikenal TIDAK dibuang.** (1) `AccAccountingEvent.EventTypeId` boleh kosong. (2) Kode jenis asli dari pesan disimpan pada kolom baru `EventTypeCode`. (3) Kejadian semacam itu berstatus **Tertahan**, sama seperti kejadian yang jenisnya dikenal tetapi belum punya aturan posting. (4) Kunci anti-ganda kedua **tidak boleh** bergantung hanya pada FK `EventTypeId` — ia memakai kode jenis yang tersimpan, sehingga kejadian yang sama tetap tertangkap sebagai kiriman ulang walaupun jenisnya baru didaftarkan belakangan. **Contoh:** Finance mengirim kejadian berkode `PENGHAPUSAN-PIUTANG` sebelum kode itu didaftarkan. Kejadian tersimpan Tertahan dengan `EventTypeId` kosong; begitu jenisnya ditambahkan dan kejadian diproses ulang, jurnalnya terbentuk. **Implementasi kotak masuk kejadian belum dilakukan** — keputusan ini hanya mengunci bentuknya. Menjawab `OD-ACC-03` | Rizki | `approved` | Rizki, 14 September 2026 | Review menemukan pertentangan: `ACC-VALIDATION` Phase 2 bagian 1 menyatakan jenis tak terdaftar ditahan (`422`), sedangkan kamus data bagian 9 mewajibkan FK `EventTypeId` — kejadian semacam itu mustahil disimpan |
| `ACC-DEC-076` | Decision | **Rekonsiliasi control account menjadi penghalang keempat penutupan periode, berbentuk butir baru ber-`State = Evaluated`, dengan toleransi selisih nol.** Penutupan ditahan bila saldo subledger belum lengkap **atau** tidak cocok dengan saldo buku besar. Karena butirnya `Evaluated`, mesin `CanSubmitClosing` yang sudah ada langsung menahannya tanpa perubahan mesin. Toleransi nol mengikuti `NFR-008`. **Contoh:** saldo Kas Kasir di buku besar Rp 25.000.000 dan saldo subledger yang diterbitkan Finance Rp 24.999.500. Selisih Rp 500 menahan penutupan — tidak ada batas "cukup dekat". **Implementasi menunggu Wave D.** Menutup `ACC-GAP-013`. Menjawab `OD-ACC-09` | Rizki | `approved` | Rizki, 14 September 2026 | `ACC-DEC-071` butir 6 menuntut penutupan tidak dianggap selesai bila saldo subledger belum diterima atau belum cocok, tetapi bentuk penegakannya belum diputuskan (`ACC-GAP-013`, `03-frontend-architecture.md` bagian 11.3) |
| `ACC-DEC-077` | Decision | **Peringatan `SUSPENSE_ACCOUNT_BALANCE` DICABUT dari requirement.** Peringatan "saldo tertinggal di akun sementara" bertentangan dengan `ACC-DEC-046`, yang melarang akun sementara sama sekali — tidak ada akun sementara yang dapat bersaldo. `ACC-DEC-051` karena itu tinggal **lima** peringatan, bukan enam. Dua peringatan lain — `DEPRECIATION_NOT_RUN` dan `OPENING_CLOSING_MISMATCH` — **tetap menunggu definisi owner** dan tidak boleh diberi definisi karangan. Menjawab `OD-ACC-10` sebagian | Rizki | `approved` | Rizki, 14 September 2026 | `AccPeriodClosingService.cs` baris 169–174 pada `b3ab542e` memuat butir itu sebagai `NotYetAvailable` beralasan "penandaan akun sementara belum diputuskan" — tidak pernah dapat diperiksa. Pencabutan butir di source dikerjakan task tersendiri, bukan oleh keputusan ini |
| `ACC-DEC-078` | Decision | **Tiga pertanyaan penyempurnaan Phase 2 ditetapkan.** `DEC-ACC-P2-005` **CLOSED**: isi template jurnal berulang tetap **nominal tetap**, sesuai yang sudah dibangun `BE-ACC-P2-007`. `DEC-ACC-P2-007` **CLOSED**: status `Diabaikan` dipakai untuk kejadian Gagal dengan alasan tertulis wajib, sesuai `ACC-STATE` Phase 2 bagian 1 yang sudah `approved`. `DEC-ACC-P2-008` (deteksi aturan posting yang salah) **tetap OPEN** dan **tidak** memblokir Wave A. Menjawab `OD-ACC-11` | Rizki | `approved` | Rizki, 14 September 2026 | Review menemukan `DEC-ACC-P2-007` masih tercatat `OPEN` padahal `ACC-STATE` Phase 2 yang disetujui 8 September 2026 sudah memuat perpindahan `Gagal` → `Diabaikan` |
| `ACC-DEC-079` | Decision | **Penjaga jurnal penutup tahun ganda memakai advisory transaction lock PostgreSQL, tanpa kolom maupun perubahan skema.** Penyusunan jurnal penutup mengambil kunci per badan hukum dan tahun buku di dalam transaction, lalu memeriksa ulang keberadaan jurnal penutup sesudah kunci didapat — pola yang sama dengan penomoran jurnal dan pembalikan. **Contoh:** dua manajer menekan Susun Jurnal Penutup tahun 2026 pada detik yang sama. Permintaan pertama mendapat kunci dan membuat jurnal; permintaan kedua menunggu, lalu menemukan jurnal itu dan ditolak `409`. Menjawab `OD-ACC-13` | Rizki | `approved` | Rizki, 14 September 2026 | Kartu `BE-ACC-P2-010` mencatat dua permintaan bersamaan dapat lolos keduanya. Unique constraint tidak dapat diungkapkan pada skema `AccJournal` tanpa kolom baru, sehingga kunci adalah jalan yang tidak menyentuh skema. Diwujudkan `BE-ACC-P2-032` |
| `ACC-DEC-080` | Decision | **`ACC-GAP-010` diselesaikan di frontend memakai hook `usePermission` yang sudah ada, tanpa `AvailableActions` di backend.** Tombol Bangkitkan, Tutup, dan Buka Kembali pada layar Periode Akuntansi dijaga `AccountingPeriod : Create`, `AccountingPeriod : Close`, dan `AccountingPeriod : Reopen`. Tombol yang bukan hak pengguna **dimatikan, bukan disembunyikan**, dan diberi keterangan. Backend tetap menolak `403` sebagai pengaman sesungguhnya (`NFR-005`). Menjawab `OD-ACC-14` | Rizki | `approved` | Rizki, 14 September 2026 | Hook `src/lib/hooks/auth/use-permission.jsx` sudah dipakai layar Phase 2 (Daftar Periksa Penutupan, Tutup Tahun, Pengaturan Akuntansi) pada `RizkiV2` `f6b1498fe`. Diwujudkan `FE-ACC-P2-014` |
| `ACC-DEC-081` | Decision | **Automated test bukan acceptance criterion untuk pekerjaan Accounting pada branch developer.** Lima task backend yang sebelumnya `🟡` **hanya** karena test integrasi PostgreSQL belum dijalankan — `BE-ACC-P2-005`, `006`, `010`, `012`, dan `013` — dinyatakan **selesai (`✅`)**. Keputusan ini mengikuti arahan lead yang menghapus seluruh project test backend dari branch integration (`cefd927d`, 11 September 2026). Status UAT tetap terpisah dan **tidak** ditulis lulus. Menjawab `OD-ACC-15` | Rizki | `approved` | Rizki, 14 September 2026 | Kelima kartu pada `roadmap/backend-roadmap-phase2.md` menyebut test PostgreSQL sebagai satu-satunya butir yang belum terpenuhi. Acceptance criteria-nya sudah terpetakan ke source dan terbukti lewat uji manual/SQLite yang tercatat pada laporan task masing-masing |

Keputusan `ACC-DEC-001` sampai `ACC-DEC-008` **tidak dibuka kembali** sesuai PRD §36 aturan 3.

### Keputusan pasca-ratifikasi Finance — 24 September 2026

Modul Finance berdiri dan meratifikasi kontrak `ACC-XMOD-0.2` lewat `FIN-DEC-001`, 20 September
2026. Jawabannya atas enam pertanyaan paket
[`evidence/12`](evidence/12-paket-kontrak-kejadian-untuk-finance.md) ada di
`docs/module-blueprints/finance-management/evidence/01-jawaban-untuk-owner-accounting.md`. Sepuluh
keputusan berikut diambil Rizki dalam sesi `grill-me` 24 September 2026; setiap butir memilih opsi
yang direkomendasikan setelah pilihan dan konsekuensinya disajikan.

**Keadaan yang diverifikasi ke source hari itu** (`rizkiG` `b2b265af`): kode Finance berdiri di
`Areas/Corporate/FinanceManagement/AccountingIntegration/`; `FinAccountingEventOutbox` memuat kedua
belas bidang, dua unique index anti-ganda, dan status `HELD_FOR_FINALIZATION`; ke-17 kode kejadian di
source sama persis dengan dokumen Finance; `AccountingReceiptNumber` dan `AccountingJournalNumber`
disimpan sebagai `string?` maks 50; **pengirim ke Accounting belum dibangun**. Kotak masuk Accounting
masih nol kode; `ACC-TD-022` (bagan akun sah) masih `OPEN`.

**Pertentangan sumber yang dicatat, bukan diputuskan.** Tiga jawaban Finance yang sampai ke Rizki
lewat percakapan berbeda dengan decision log Finance. Dokumen jawaban Finance sendiri menyatakan
*"bila berbeda, decision log Finance yang berlaku"*, sehingga keputusan di bawah **tidak** bersandar
pada versi percakapan:

| Butir | Versi percakapan | Decision log Finance | Perlakuan di sini |
|---|---|---|---|
| Autentikasi | Akun layanan khusus + JWT Bearer berumur pendek, hanya `AccountingEvent : Receive` | `FIN-DEC-007` **`draft`**: service account/API key lewat mekanisme auth existing | Mekanisme tetap terbuka (`ACC-DEC-088`) |
| Saldo subledger | Amplop yang sama + empat rincian | `FIN-DEC-023` **`draft`**: lima bidang berdiri sendiri | Diputuskan sisi Accounting (`ACC-DEC-087`), Finance menyesuaikan |
| Cutover | 1 Oktober 2026 00.00 WIB | `FIN-DEC-008` **`approved`**: sejak go-live, tanggal "saat MVP-5 siap" | 1 Oktober dinyatakan tidak layak (`ACC-DEC-089`) |

Yasmin diminta mengonfirmasi atau mengubah log-nya — lihat
[`evidence/13`](evidence/13-balasan-accounting-untuk-finance.md).

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-082` | Decision | **`ACC-XM-001` ditutup penuh.** Ketiga pihak sudah setuju: Accounting (`ACC-DEC-044`, 8 Sep), Billing (`ACC-DEC-059`, 9 Sep), Finance (`FIN-DEC-001`, 20 Sep). `ACC-XMOD` naik menjadi **`approved`** dengan `approved_by` Rizki dan Yasmin (lewat `FIN-DEC-001`). **`OD-ACC-01` gugur**: kotak masuk kejadian boleh dirancang dan dibangun sekarang, dan larangan menulis kode integrasi pada `integration-contract.md` bagian 5 dan 6 dicabut. Butir yang **belum** ikut diratifikasi — mekanisme autentikasi, bentuk saldo subledger, kode tambahan — tidak menahan penutupan ini; masing-masing hanya menahan bagiannya sendiri (lihat `ACC-DEC-087`..`090`). **Contoh akibat:** task pintu masuk `POST api/v1/corporate/accounting/accounting-events` boleh direncanakan dan dikerjakan pada Wave B tanpa menunggu keputusan Platform | Rizki | `approved` | Rizki, 24 September 2026 | `FIN-DEC-001`; `finance-management/evidence/01` bagian 2 pertanyaan 1–2; `finance-management/contracts/integration-contract.md` bagian 5 |
| `ACC-DEC-083` | Decision | **Ketujuh belas kode kejadian Finance diratifikasi** persis seperti `FIN-DEC-002`: `PENGAKUAN-PIUTANG`, `PENERIMAAN-PIUTANG`, `PENYESUAIAN-PIUTANG`, `PEMUTIHAN-PIUTANG`, `PENGAKUAN-HUTANG-SUPPLIER`, `PEMBAYARAN-HUTANG-SUPPLIER`, `PENGAKUAN-HUTANG-DOKTER`, `PEMBAYARAN-HUTANG-DOKTER`, `PENYESUAIAN-HUTANG`, `SETORAN-BANK`, `PETTY-CASH-TOP-UP`, `PETTY-CASH-DISBURSEMENT`, `PETTY-CASH-RETURN`, `PETTY-CASH-REVERSAL`, `PETTY-CASH-ADJUSTMENT`, `PENERIMAAN-KASIR`, `PEMBALIKAN-PENERIMAAN-KASIR`. `SourceModule` seluruhnya `Finance`. (1) Kode **tidak boleh** diubah atau ditambah sepihak; penambahan wajib lewat keputusan kedua pihak. (2) Ratifikasi kode **bukan** aturan posting: kejadian berkode sah tanpa aturan posting tetap **Tertahan** (`ACC-DEC-046`, `075`) sampai aturannya disusun di atas bagan akun yang sah (`ACC-TD-022`). (3) Data uji `PATIENT_PAYMENT` bersumber `CASHIER` di database pengembangan bertentangan dengan `ACC-DEC-044`; ia **dinonaktifkan** lewat layar master (`PATCH .../event-types/{id}/deactivate` setelah aturan posting ujinya dinonaktifkan), **bukan** dihapus lewat SQL, dan tidak boleh dipakai di lingkungan mana pun. Menutup `DEC-ACC-P2-002` / `OD-ACC-06` | Rizki | `approved` | Rizki, 24 September 2026 | `FIN-DEC-002`; `finance-management/contracts/integration-contract.md` bagian 5.4; konstanta `FinAccountingEventTypeCodes` di source Finance |
| `ACC-DEC-084` | Decision | **Kejadian dijurnal seketika di dalam request penerimaan, dengan penjadwal sebagai cadangan.** Urutannya: validasi pesan → simpan kejadian (`Diterima`) dan **commit** → cocokkan aturan posting → buat jurnal. Hasil yang mungkin: (a) jurnal terbentuk → `Terjurnal`, balasan `201` beserta nomor jurnal; (b) kode belum terdaftar, aturan belum ada, atau komponen tidak dikenal → `Tertahan`, balasan `422`; (c) gangguan teknis **setelah** kejadian tersimpan → kejadian tetap `Diterima`, balasan tetap `201` **tanpa** nomor jurnal, lalu `AccAccountingEventSchedulerHostedService` mencoba ulang sampai 3 kali sebelum `Gagal` (`ACC-DEC-049`). Kiriman ulang dijawab `200` dengan keadaan terkini, termasuk nomor jurnal bila sudah terbentuk. **Contoh:** `EVT-300` datang saat database jurnal sibuk; kejadian tersimpan, balasan `201` dengan `JournalNumber` kosong. Dua menit kemudian penjadwal berhasil membuat `JU/2026/11/00017`. Bila Finance mengirim ulang `EVT-300`, balasannya `200` dengan nomor jurnal itu. Menolak dua alternatif: **selalu antre** membuat `422` mustahil dijawab saat itu sehingga kewajiban Finance "Tertahan = `HELD`" tidak pernah terpicu; **semua atau batal** membuat kejadian yang gagal tidak pernah tersimpan di Accounting sehingga daftar gagal (`ACC-DEC-049/051/057`) kehilangan makna | Rizki | `approved` | Rizki, 24 September 2026 | `api-contract.md` grup Accounting Event (`201`/`200`/`422`); `02-backend-architecture.md` baris `AccAccountingEventSchedulerHostedService`; `finance-management/contracts/integration-contract.md` 5.3 |
| `ACC-DEC-085` | Decision | **Isi `AccountingEventReceiptDto`**, sama bentuknya pada balasan `201`, `200`, dan `422`: `AccountingEventId` (`Guid`) — rujukan tanda terima, disimpan Finance sebagai `AccountingReceiptNumber`; `EventNumber` — gema dari pesan; `EventStatus` — `Diterima`, `Terjurnal`, atau `Tertahan`; `JournalNumber?` (maks 30) — hanya bila `Terjurnal`, disimpan Finance sebagai `AccountingJournalNumber`; `AccountingPeriodCode?` (`YYYY-MM`) — periode tempat jurnal jatuh, penting bila periode asal sudah tertutup (`ACC-DEC-047`); `HoldReasonCode?` — `EVENT_TYPE_NOT_REGISTERED`, `POSTING_RULE_MISSING`, `COMPONENT_UNMAPPED` (kejadian membawa komponen yang tidak dipakai aturan), atau `COMPONENT_MISSING` (aturan menuntut komponen yang tidak dibawa kejadian), hanya bila `Tertahan`; `ReceivedAt` (`timestamptz`) — waktu pertama kali diterima. **Tidak ada kolom baru**: rujukan tanda terima adalah `AccAccountingEvent.Id`. **Contoh balasan `422`:** `{ "AccountingEventId": "…", "EventNumber": "EVT-210", "EventStatus": "Tertahan", "JournalNumber": null, "AccountingPeriodCode": null, "HoldReasonCode": "POSTING_RULE_MISSING", "ReceivedAt": "2026-11-03T09:12:44+07:00" }`. Balasan `400`, `403`, `409`, dan `422` karena badan hukum tidak ditemukan **tidak** membawa DTO ini karena kejadiannya tidak tersimpan | Rizki | `approved` | Rizki, 24 September 2026 | `FinAccountingEventOutbox.AccountingReceiptNumber`/`AccountingJournalNumber` (`string?`, maks 50); `erd/data-dictionary.md` bagian 9; `AccJournal.JournalNumber` `string(30)` |
| `ACC-DEC-086` | Decision | **`JASA_MEDIS` tidak pernah menjadi komponen `PENGAKUAN-PIUTANG`**, mengikuti `FIN-DEC-003` (fee dokter diakui terpisah lewat `PENGAKUAN-HUTANG-DOKTER` setelah `DoctorServiceFee` disetujui). (1) Contoh di `api-contract.md`, `cross-module-contract.md`, `evidence/12`, dan kamus data diganti: contoh `PENGAKUAN-PIUTANG` memakai `TOTAL` saja (dua baris), contoh jasa medis dipindah ke `PENGAKUAN-HUTANG-DOKTER` (debit Beban Jasa Medis, kredit Utang Jasa Medis Dokter). (2) Aturan tertulis: aturan posting `PENGAKUAN-PIUTANG` **tidak boleh** memuat baris berkomponen `JASA_MEDIS`. (3) Aturan itu **tidak** ditegakkan kode — mengikat kode Accounting pada nama kode Finance ditolak. (4) Laporan task lama (`BE-ACC-P2-015`, `018`, `FE-ACC-P2-010`) adalah catatan sejarah dan tidak diubah. **Contoh bahaya yang dicegah:** petugas menyalin contoh lama dan menyusun aturan `PENGAKUAN-PIUTANG` empat baris, dua di antaranya berkomponen `JASA_MEDIS`. Karena Finance tidak pernah mengirim komponen itu, aturan validasi "komponen baris aturan harus tersedia" (`ACC-VALIDATION` Phase 2 bagian 2) menahan **setiap** kejadian pengakuan piutang (`422`, Tertahan) — tidak satu pun piutang terjurnal sampai aturannya dibetulkan. Buku besar tidak salah, tetapi berhenti bergerak tanpa ada yang menyadari sebabnya | Rizki | `approved` | Rizki, 24 September 2026 | `FIN-DEC-003`; `finance-management/evidence/01` bagian 2 pertanyaan 3 |
| `ACC-DEC-087` | Decision | **Pesan saldo subledger per periode memakai amplop dua belas bidang yang sama, ditambah dua rincian.** Bentuknya: `EventTypeCode` = kode baru khusus saldo (**usulan `SALDO-SUBLEDGER`**, butuh persetujuan Finance); `Amount` = saldo subledger, **khusus jenis ini boleh nol atau negatif**; `AccountingDate` = tanggal cut-off (menggantikan `AsOfDate` usulan Finance); `SourceVersion` naik bila Finance menyatakan ulang saldo; rincian `AccountingPeriodCode` (`string`, **maks 7**, bentuk `YYYY-MM`, sama dengan `AccAccountingPeriod.PeriodCode`) dan `ControlAccountCode` (`string`, maks 50, wajib menunjuk akun yang ditandai control account). `SubledgerBalance` dan `AsOfDate` **tidak** diulang agar tidak mungkin bertentangan dengan `Amount` dan `AccountingDate`. Kejadian saldo **tidak pernah menghasilkan jurnal**; ia dipakai penghalang rekonsiliasi `ACC-DEC-076`. Rincian perlakuannya (status, tempat simpan) dirancang lewat `design-business-module`. **Contoh:** saldo piutang penjamin per 30 November 2026 Rp 425.000.000 → `Amount` `425000000.00`, `AccountingDate` `2026-11-30`, `AccountingPeriodCode` `2026-11`, `ControlAccountCode` `1-1201`. Menjawab `OD-ACC-08` dan `FIN-OQ-011`; Finance diminta menyesuaikan `FIN-DEC-023` | Rizki (sisi Accounting); Yasmin (kode jenis + penyesuaian `FIN-DEC-023`) | `approved` sisi Accounting | Rizki, 24 September 2026 | `ACC-DEC-071`, `076`; `FIN-DEC-023`; `erd/data-dictionary.md` bagian 1 (`PeriodCode` `string(7)`) dan bagian 9 (`Amount` wajib > 0) |
| `ACC-DEC-088` | Decision | **Syarat Accounting atas akun layanan pengirim kejadian; mekanismenya tetap terbuka.** (1) Satu akun khusus untuk Finance — bukan akun manusia, **bukan SuperAdmin**. (2) Akun itu wajib punya **penugasan Departemen + Jabatan khusus** (misalnya "Integrasi Sistem") yang di `SysAccessPolicy` **hanya** diberi `AccountingEvent : Receive`; tanpa penugasan organisasi, setiap kiriman pasti `403` karena hak Accounting diberikan per Departemen + Jabatan. (3) Akun itu berhak atas badan hukum yang dikirimi kejadian; bila tidak, `403`. (4) Token berumur pendek dicatat sebagai **preferensi** Accounting, bukan syarat. Mekanismenya — "mekanisme auth existing" (`FIN-DEC-007`, `draft`) atau JWT Bearer — **tetap terbuka**, pemilik Platform + Yasmin + Rizki. Keterbukaan itu menahan **pengaktifan pengiriman**, bukan pembangunan kotak masuk. Menjawab sisi Accounting dari `OD-ACC-05` | Rizki (syarat); Platform + Yasmin + Rizki (mekanisme) | `approved` untuk syarat (1)–(4) | Rizki, 24 September 2026 | `permission-audit-matrix.md` baris `AccountingEvent : Receive`; memori uji `BE-ACC-P2-017` (departemen kosong di `QuilvianNewDevRizki` → hanya SuperAdmin yang lolos) |
| `ACC-DEC-089` | Decision | **Cutover 1 Oktober 2026 dinyatakan tidak layak.** Cutover jatuh pada **tanggal 1 pukul 00.00 WIB di awal periode akuntansi pertama setelah seluruh gerbang lolos**: (G1) kotak masuk dibangun dan diuji ujung-ke-ujung; (G2) `ACC-TD-022` ditutup — bagan akun sah tersedia — beserta aturan posting untuk setiap kode yang akan aktif; (G3) akun layanan aktif sesuai `ACC-DEC-088` dan mekanismenya sudah diputuskan; (G4) pengirim Finance siap; (G5) saldo awal manual per tanggal cutover siap diinput; (G6) lihat `ACC-DEC-090`. Tanggal pastinya diputuskan Rizki bersama Yasmin saat gerbang terakhir lolos. Transaksi sebelum cutover tidak dikirim dan tidak direkonstruksi (`FIN-DEC-008`). **Kenapa 1 Oktober tidak layak** (diperiksa 24 September 2026): G1 nol kode, Wave B belum direncanakan, G2 `OPEN`, G3 menunggu Platform, G4 belum dibangun Finance | Rizki; tanggal bersama Yasmin | `approved` | Rizki, 24 September 2026 | `FIN-DEC-008`; `finance-management/contracts/integration-contract.md` 5.7; `UTANG-TEKNIS.md` `ACC-TD-022` |
| `ACC-DEC-090` | Decision | **Deposit pasien, kelebihan bayar beserta pengembaliannya, dan selisih kas shift kasir menjadi gerbang ke-6 (G6) cutover.** Ketiganya adalah peristiwa kas di Billing yang tidak tercakup 17 kode Finance. Siklus dan penerbitannya milik Finance/Billing; Accounting hanya memutuskan bahwa cutover **tidak boleh** dilakukan sebelum salah satu terpenuhi: (a) kode kejadian untuk ketiganya disepakati, atau (b) Finance menyatakan tertulis bagaimana ketiganya tercermin pada 17 kode yang ada — termasuk jaminan bahwa top-up deposit **tidak** dikirim sebagai `PENERIMAAN-KASIR`. **Contoh bahaya yang dicegah:** top-up deposit Rp 5.000.000 terkirim sebagai `PENERIMAAN-KASIR` lalu terbukukan sebagai pendapatan, padahal uang itu kewajiban kepada pasien — buku besar tetap seimbang dan tidak ada pesan galat. Terkait `OD-ACC-07` (deteksi shift kasir terbuka). **Catatan 28 September 2026:** Finance menjawab dengan kode baru; sisi Accounting diputuskan `ACC-DEC-098`..`101`, dan G6 **diperluas** `ACC-DEC-102` mencakup refund kategori `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` | Rizki (gerbang); Yasmin + owner Billing (kodenya) | `approved` | Rizki, 24 September 2026 | `evidence/11-pertanyaan-peristiwa-kas-untuk-billing.md`; katalog `FIN-DEC-002` |
| `ACC-DEC-091` | Decision | **Penerimaan kasir sebelum tagihan final harus masuk buku besar pada tanggal diterima, sebagai uang muka pasien.** Posisi Accounting atas tawaran Finance di bagian 4 jawabannya (`FIN-DEC-004`): (1) uang yang sudah diterima kasir **tidak boleh** ditahan dari buku besar sampai tagihan final; (2) lawan akunnya **Uang Muka Pasien** (kewajiban), bukan pendapatan dan bukan piutang; (3) saat tagihan final dan piutang diakui, uang muka dipakai melunasi piutang lewat **kejadian pemakaian uang muka** — kode baru yang wajib disepakati Finance, digabung dengan pertanyaan deposit pada gerbang G6 (`ACC-DEC-090`); (4) bagan akun sah wajib memuat akun Uang Muka Pasien (gerbang G2). **Contoh:** pasien rawat inap membayar Rp 20.000.000 pada 25 November, pulang 5 Desember dengan tagihan Rp 32.000.000. November: debit Kas Rp 20.000.000, kredit Uang Muka Pasien Rp 20.000.000. 5 Desember: pengakuan piutang Rp 32.000.000, lalu pemakaian uang muka — debit Uang Muka Pasien Rp 20.000.000, kredit Piutang Rp 20.000.000 — sehingga sisa piutang Rp 12.000.000. **Kenapa tidak tetap ditahan:** pada tutup November kas di buku besar kurang Rp 20.000.000 dari kas fisik, dan bila saldo subledger kas Finance menghitung uang itu, toleransi nol `ACC-DEC-076` menahan penutupan. **Butuh Finance mengubah `FIN-DEC-004`**; sampai itu terjadi, butir ini masuk gerbang G6 | Rizki (posisi Accounting); Yasmin (perubahan `FIN-DEC-004` dan kode pemakaian uang muka) | `approved` sisi Accounting | Rizki, 24 September 2026 | `FIN-DEC-004`; `finance-management/evidence/01` bagian 4; `finance-management/contracts/integration-contract.md` 5.5 |
| `ACC-DEC-092` | Decision | **Tombol Coba Ulang berlaku untuk kejadian `Gagal` dan `Tertahan`.** Setelah Akuntansi melengkapi aturan posting atau mendaftarkan jenis kejadian, petugas berhak `AccountingEvent : Retry` dapat memproses ulang kejadian tertahan langsung dari layar rincian. Mengabaikan tetap hanya untuk `Gagal` (`ACC-DEC-078`). **Contoh:** kejadian `EVT-210` tertahan `POSTING_RULE_MISSING`; Akuntansi menyusun aturan posting `PENGAKUAN-PIUTANG`, lalu menekan Coba Ulang — jurnal terbentuk, status `Terjurnal`. Menyelaraskan `03-frontend-architecture.md` bagian 11.2 dengan `ACC-STATE` (`Tertahan` → `Terjurnal` lewat `Retry`) dan memberi jalur bagi `UAT-P2-06` | Rizki | `approved` | Rizki, 24 September 2026 | Pertentangan yang ditemukan saat `plan-module-delivery` 24 September 2026 (`FE-ACC-P2-012`, `BE-ACC-P2-025`) |
| `ACC-DEC-093` | Decision | **Pesan saldo subledger untuk periode `Closed` tidak diberi peringatan khusus pada rilis pertama Wave D.** Pesan itu tetap disimpan berstatus `Tercatat` tanpa mengubah angka periode tertutup (`02-backend-architecture.md` bagian 22.6), dan terlihat di Kotak Masuk beserta periodenya. Peringatan khusus ditimbang ulang bila kasusnya benar-benar muncul setelah Wave D berjalan | Rizki | `approved` | Rizki, 24 September 2026 | Butir terbuka `02-backend-architecture.md` bagian 22.6 |

**Yang sengaja TIDAK diputuskan dan tetap terbuka:**

| Butir | Pemilik | Menahan |
|---|---|---|
| Mekanisme autentikasi akun layanan | Platform + Yasmin + Rizki | G3 — pengaktifan pengiriman |
| ~~Kode jenis kejadian saldo (usulan `SALDO-SUBLEDGER`) dan penyesuaian `FIN-DEC-023`~~ **Dijawab 25 September 2026** — `FIN-DEC-035`: bentuk dan kode diterima apa adanya, `FIN-DEC-023` ditarik; `GATE-FIN-087` dibuka 28 September 2026 | Yasmin | ~~Wave D~~ |
| ~~Daftar komponen yang dikirim Finance per jenis kejadian~~ **Dijawab 25 September 2026** — `FIN-DEC-038`: seluruhnya `TOTAL` untuk rilis ini | Yasmin | ~~Penyusunan aturan posting berbaris banyak~~ |
| Kode atau pernyataan tertulis deposit, refund, selisih shift, **dan kode pemakaian uang muka** (`ACC-DEC-091`) — **Finance menjawab dengan kode baru 25 September 2026** (`FIN-DEC-031`, `034`, `040`..`044`); menunggu ratifikasi Accounting, lihat bagian *Keputusan pasca-Wave B dan jawaban Finance — 28 September 2026* | Yasmin + owner Billing; ratifikasi Rizki | G6 — cutover |
| ~~Perubahan `FIN-DEC-004` agar penerimaan sebelum tagihan final terbit segera (`ACC-DEC-091`)~~ **Disetujui Finance 25 September 2026** — `FIN-DEC-030` menggantikan `FIN-DEC-004`; kodenya berjalan di sisi Finance sesudah Accounting meratifikasi `PENERIMAAN-UANG-MUKA` | Yasmin | G6 — cutover |
| ~~Konfirmasi atau perubahan decision log Finance atas tiga pertentangan sumber di atas~~ **Ditutup Finance 25 September 2026** — `FIN-DEC-036` (syarat akun layanan; mekanisme token tetap terbuka, `FIN-OQ-016`), `FIN-DEC-035` (bentuk saldo), `FIN-DEC-037` (tanggal 1 Oktober 2026 tidak berlaku) | Yasmin | ~~Tidak menahan~~ |
| Tanggal cutover pasti | Rizki + Yasmin | — |
| ~~Status kejadian saldo tanpa jurnal, tempat simpan saldo, aturan tanda `Amount` di validasi~~ **Dirancang dan di-approve 24 September 2026** (`02-backend-architecture.md` bagian 22, `GATE-DESAIN-0924`) | Rizki | — |

### Keputusan pasca-Wave B dan jawaban Finance — 28 September 2026

**Amendment pass `grill-me`.** Wave B (kotak masuk kejadian) tuntas 28 September 2026:
`BE-ACC-P2-019`..`026` dan `FE-ACC-P2-011`..`013` ✅. Finance menjawab lima permintaan
[`evidence/13`](evidence/13-balasan-accounting-untuk-finance.md) bagian 5 lewat
`finance-management/evidence/04-jawaban-atas-balasan-accounting.md`, lalu mengoreksinya pada hari
yang sama lewat `05-koreksi-jawaban-atas-balasan-accounting.md`. Kedua surat menyatakan decision log
Finance (`FIN-DEC-030`..`044`) yang berlaku bila berbeda. Snapshot: `rizkiG` `91cc2aba`, `RizkiV2`
`95ea41cd9`.

**Batas scope pass ini.** *Di dalam scope:* empat keputusan terbuka yang tertinggal dari Wave B, dan
keputusan **sisi Accounting** atas jawaban Finance butir 2–5. *Di luar scope — untuk modul lain:*
aturan internal Finance/Billing tentang kapan dan dari tabel mana kejadian diterbitkan (milik Yasmin
dan owner Billing), serta mekanisme token akun layanan (Platform). Yang disentuh hanya titik
sentuhnya: nama kode, lawan jurnal, dan bentuk pesan.

**Capability map.** `01-existing-capability-map.md` bertanggal 1 September 2026 dan sudah basi.
Pass ini tidak bersandar padanya; fakta source yang dipakai diperiksa langsung hari ini dan dicatat di
kolom Evidence.

**Fakta dari jawaban Finance — dicatat, bukan diputuskan di sini.** Pilahan ini dikonfirmasi Rizki
28 September 2026.

| Butir `evidence/13` bagian 5 | Hasil | Kutipan Finance | Dasar |
|---|---|---|---|
| 1 — kode `SALDO-SUBLEDGER` dan bentuk pesan saldo | **Disetujui tegas.** `GATE-FIN-087` dibuka | "**Diterima apa adanya.** `FIN-DEC-023` (draft lima field) kami tarik, digantikan bentuk Anda" | `FIN-DEC-035` |
| 2 — daftar komponen per jenis kejadian | **Disetujui** | "**Seluruhnya `TOTAL` untuk rilis ini.**" | `FIN-DEC-038` |
| 3 — deposit, kelebihan bayar, selisih kas shift | **Berubah** — dijawab dengan kode baru, dari 4 menjadi 7 kode, menunggu ratifikasi Accounting | "dari 4 kode yang diusulkan menjadi **7 kode**" | `FIN-DEC-031`, `034`, `040`..`044` |
| 4 — tiga catatan yang berbeda | **Disetujui** — ketiganya ditutup | "Referensi '1 Oktober 2026 00.00 WIB' … **kami nyatakan tidak berlaku**" | `FIN-DEC-035`, `036`, `037` |
| 5 — ubah `FIN-DEC-004` | **Disetujui**, lewat kode terpisah `PENERIMAAN-UANG-MUKA` | "**Diterima — inilah jawaban utama surat ini.**" | `FIN-DEC-030` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-094` | Decision | **Angka jumlah kejadian Gagal di butir menu sidebar DITUNDA; angka hanya tampil pada tab layar Kotak Masuk Kejadian.** (1) Layar Kotak Masuk (`FE-ACC-P2-011`) menampilkan jumlah per status pada tabnya — Semua, Tertahan, Gagal, Terjurnal. (2) Butir menu "Kotak Masuk Kejadian" di sidebar **tidak** diberi angka, dan komponen sidebar bersama tidak diubah. (3) Akibatnya **`ACC-DEC-057` belum terpenuhi penuh**: bagian "penanda jumlah pada menu" tertunda, bagian "catatan `LoggerService`" tetap berlaku. `ACC-DEC-057` tidak dibatalkan. (4) Mewujudkannya kelak menuntut kartu task frontend tersendiri **dan** persetujuan pemilik komponen sidebar bersama, karena komponen itu dipakai seluruh aplikasi. **Contoh:** tiga kejadian Gagal menunggu. Petugas melihat angka 3 pada tab Gagal begitu membuka layar Kotak Masuk, tetapi butir menunya di sidebar tidak berangka — petugas harus membuka layar dulu untuk tahu. **Kenapa risikonya dapat diterima:** kejadian Gagal tetap menahan pengajuan penutupan periodenya (`ACC-DEC-051`, `BE-ACC-P2-026`), sehingga tidak mungkin terlewat sampai tutup bulan. Memenuhi sebagian `FR-P2-015` | Rizki (penundaan); pemilik komponen sidebar bersama — **belum ditetapkan** (perluasan kelak) | `approved` | Rizki, 24 September 2026 — diputuskan saat uji `FE-ACC-P2-011`; dicatat 28 September 2026 | Laporan `FE-ACC-P2-011` bagian 3: `left-sidebar-items-virtualized.jsx` dipakai seluruh aplikasi dan hanya mengenal penanda teks "New"; perluasan akan membuat sidebar memanggil endpoint Accounting untuk **setiap** pengguna. Traceability `FR-P2-015` |
| `ACC-DEC-095` | Decision | **Kejadian `Gagal` yang tanggal akuntansinya jatuh di periode yang sudah ditutup MENAHAN periode terbuka paling awal milik badan hukum yang sama.** (1) "Periode terbuka paling awal" berarti periode yang akan menerima jurnalnya bila kejadian itu dicoba ulang saat itu juga — ditentukan aturan yang sama dengan penerimaan kejadian (`ACC-DEC-047`), bukan aturan baru. (2) Kejadian itu dihitung pada butir `FAILED_EVENTS` periode tersebut, sehingga pengajuan penutupannya ditolak seperti kejadian Gagal biasa (`ACC-DEC-051`). (3) Kejadian yang tanggalnya berada di dalam periode yang diperiksa tetap dihitung seperti sekarang. (4) Penahanan lepas begitu kejadiannya dicoba ulang sampai terjurnal, atau diabaikan dengan alasan (`ACC-DEC-078`). **Contoh:** `EVT-X` bertanggal 28 September 2026 menjadi Gagal sesudah September ditutup; Oktober masih terbuka. Daftar periksa **Oktober** menampilkan `FAILED_EVENTS` = 1 dan pengajuan penutupan Oktober ditolak `409`. Petugas menekan Coba Ulang, jurnal terbentuk di Oktober dengan tanggal dokumen 28 September, lalu Oktober dapat diajukan. **Yang dicegah:** tanpa keputusan ini, `EVT-X` tidak menahan periode mana pun, sehingga Oktober, November, dan seterusnya dapat ditutup sementara buku besar kurang satu kejadian tanpa ada yang dipaksa menanganinya. **Butuh satu kartu task backend baru** lewat `plan-module-delivery`: hanya mengubah hitungan di `AccPeriodClosingService`, nol migration, layar Daftar Periksa (`FE-ACC-P2-001`) tidak berubah. **Tidak diputuskan di sini:** kejadian `Tertahan` bertanggal di periode tertutup, yang juga tidak muncul sebagai peringatan di periode mana pun | Rizki | `approved` | Rizki, 28 September 2026 — pilihan yang direkomendasikan pada pertanyaan (b) | `AccPeriodClosingService.HitungKejadianAsync` (baris 545) hanya menghitung kejadian ber-`AccountingDate` di antara `StartDate` dan `EndDate` periode yang diperiksa. Celah ditemukan saat uji `BE-ACC-P2-026`, 24 September 2026 (laporan bagian *Terbuka untuk Rizki*) |
| `ACC-DEC-096` | Decision | **Aturan posting TIDAK BOLEH dibuat untuk jenis kejadian berperlakuan Saldo Subledger, dan penolakannya ditegakkan di backend maupun di layar.** (1) Backend menolak pembuatan dan perubahan aturan posting yang menunjuk jenis kejadian ber-`EventKind = SaldoSubledger`, dengan pesan yang menyebut alasannya: pesan saldo tidak pernah menjadi jurnal (`ACC-DEC-087`). (2) Form Aturan Posting tidak menawarkan jenis itu pada pilihan Jenis Kejadian. (3) Backend tetap pengaman sesungguhnya; saringan layar hanya kenyamanan. (4) Aturan yang terlanjur dibuat untuk jenis saldo diperiksa dan dinonaktifkan lewat layar master, **bukan** lewat SQL. **Contoh yang dicegah:** petugas membuat aturan "`SALDO-SUBLEDGER` → debit Piutang, kredit Pendapatan", lalu mengira saldo akhir bulan Finance ikut terjurnal. Kenyataannya jalur saldo (`BE-ACC-P2-028`) tidak pernah membaca aturan posting, jadi aturan itu mati dan menyesatkan. **Butuh satu kartu task backend dan satu kartu task frontend** lewat `plan-module-delivery`, nol migration. **Dirinci saat perencanaan, tidak diputuskan di sini:** kode status penolakan (mengikuti `validation-matrix.md`), dan perlakuan bila jenis yang sudah punya aturan aktif hendak diubah perlakuannya menjadi Saldo Subledger | Rizki | `approved` | Rizki, 28 September 2026 — pilihan yang direkomendasikan pada pertanyaan (c) | `AccPostingRuleService.cs` tidak memeriksa `EventKind` sama sekali (diperiksa 28 September 2026); form Aturan Posting di `src/app/corporate/accounting/posting-rules/` tidak menyaring `eventKind`. Temuan terbuka sejak `BE-ACC-P2-022`/`FE-ACC-P2-013`, 24 September 2026 |
| `ACC-DEC-097` | Decision | **Isi Pesan Asli pada layar Rincian Kejadian ditampilkan sebagai tabel berlabel, bukan teks mentah; dokumen desain disesuaikan ke layar yang sudah dibangun.** (1) Isi pesan tampil sebagai tabel dua kolom "Keterangan — Isi yang dikirim Finance" berlabel Bahasa Indonesia: tanggal dan waktu diformat, nilai dalam Rupiah, mata uang "Rupiah (IDR)", badan hukum sebagai **nama**, dan nomor teknis diberi keterangan "(untuk tim IT)". (2) Tabelnya tetap **tersembunyi secara bawaan** dengan tombol Lihat/Sembunyikan. (3) Pengaman: bila isi pesan yang tersimpan bukan JSON yang sah, teksnya tampil apa adanya, sehingga pesan asli tidak pernah hilang dari layar. (4) `FR-P2-006` ("pesan asli disimpan utuh dan dapat dilihat kembali") tetap terpenuhi, karena seluruh bidang pesan tetap tampil. (5) `03-frontend-architecture.md` bagian 11.2 baris "Isi pesan asli" — kini "Teks mentah, tersembunyi secara bawaan" — **diubah mengikuti butir (1)–(3)** lewat `design-business-module`, amandemen kecil. **Contoh (ilustrasi, bukan data uji):** pesan bertanggal akuntansi 30 November 2026 senilai 425.000.000 tampil sebagai baris "Tanggal Akuntansi — 30 November 2026" dan "Nilai — Rp 425.000.000", dengan badan hukum ditulis sebagai nama PT, bukan `{ "AccountingDate": "2026-11-30", "Amount": 425000000.00, … }`. Nol kode — layar sudah dibangun | Rizki | `approved` | Rizki, 28 September 2026 — pilihan yang direkomendasikan pada pertanyaan (d). Bentuk tabel sendiri diminta Rizki 24 September 2026 | Laporan `FE-ACC-P2-012` bagian 9 (pengerjaan ulang) dan catatan *Delta dokumen desain, untuk Rizki*; `03-frontend-architecture.md` baris 431 |
| `ACC-DEC-098` | Decision | **Empat kode kejadian usulan Finance diratifikasi beserta lawan jurnalnya, dengan satu syarat dan satu pertanyaan balik.** Kodenya, seluruhnya ber-`SourceModule` `Finance`: `PENERIMAAN-UANG-MUKA` — debit Kas, kredit Uang Muka Pasien (`FIN-DEC-031`); `PEMAKAIAN-UANG-MUKA-DEPOSIT` — debit Uang Muka Pasien, kredit Piutang (`FIN-DEC-040`); `PENGEMBALIAN-UANG-MUKA` — debit Uang Muka Pasien, kredit Kas (`FIN-DEC-041`); `PEMBALIKAN-PENERIMAAN-UANG-MUKA` — debit Uang Muka Pasien, kredit Kas (`FIN-DEC-044`). (1) Ratifikasi ini memenuhi syarat "keputusan kedua pihak" `ACC-DEC-083` butir 1. Finance boleh mulai mengubah kodenya untuk `FIN-DEC-030`. (2) Ratifikasi kode **bukan** aturan posting: kejadian berkode ini tetap **Tertahan** sampai aturannya disusun di atas bagan akun sah (G2, `ACC-DEC-083` butir 2). (3) **Syarat:** saldo Uang Muka Pasien hanya boleh **berkurang** lewat ketiga kode pengurang di atas — tidak ada kode lain yang mendebit Uang Muka Pasien. (4) **Pertanyaan balik ke Finance, wajib terjawab sebelum G6 lolos** — tidak menahan ratifikasi: kejadian apa yang dikirim bila tender uang muka dibatalkan **sesudah** uang mukanya dipakai melunasi piutang? **Contoh:** uang muka Rp 20.000.000 dipakai melunasi tagihan Rp 32.000.000, lalu tender Rp 20.000.000 itu dibatalkan. Bila Finance hanya mengirim `PEMBALIKAN-PENERIMAAN-UANG-MUKA`, jurnalnya debit Uang Muka Pasien, kredit Kas Rp 20.000.000. Akibatnya Uang Muka Pasien bersaldo minus Rp 20.000.000, sedangkan piutang tetap tercatat lunas — padahal `FIN-DEC-021` mengembalikan piutang itu ke `OUTSTANDING`. Hasil akhir yang benar adalah debit Piutang, kredit Kas. (5) `SALDO-SUBLEDGER` sudah disepakati kedua pihak lewat `ACC-DEC-087` dan `FIN-DEC-035`, sehingga katalog kini **22 kode**: 17 kode `ACC-DEC-083`, `SALDO-SUBLEDGER`, dan keempat kode ini. (6) Katalog `ACC-XMOD` bagian 3a diperbarui lewat `design-business-module` | Rizki (ratifikasi sisi Accounting); Yasmin (jawaban butir 4) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/04` bagian 4 dan `05` bagian 2–3.5; `FIN-DEC-021`, `030`, `031`, `040`, `041`, `044`; `FIN-OQ-017` |
| `ACC-DEC-099` | Decision | **`SELISIH-KAS-SHIFT` TIDAK diratifikasi dalam bentuk satu kode bernilai bertanda. Accounting meminta Finance memecahnya menjadi dua kode bernilai positif.** Usulan nama: **`SELISIH-KAS-KURANG`** — debit beban selisih kas, kredit Kas; dan **`SELISIH-KAS-LEBIH`** — debit Kas, kredit pendapatan selisih kas. Nama final disepakati bersama Finance. (1) Nilai (`Amount`) keduanya selalu **lebih besar dari nol**; arahnya ditentukan kode, bukan tanda nilai. (2) Lawan akunnya **bukan** akun sementara (*suspense*), karena `ACC-DEC-046` melarang akun sementara sama sekali; akun persisnya ditetapkan saat bagan akun sah tersedia (G2, pemilik proses akuntansi). (3) Pemicu dan tanggal akuntansi mengikuti `FIN-DEC-043` apa adanya — itu wewenang Finance. (4) **Nol perubahan kode Accounting**: validasi "nilai kejadian harus lebih besar dari nol" dan mesin posting tetap. **Contoh:** kas fisik shift 20 November 2026 kurang Rp 30.000 dari catatan sistem. Finance mengirim `SELISIH-KAS-KURANG` bernilai `30000.00`, dan jurnalnya debit beban selisih kas Rp 30.000, kredit Kas Rp 30.000. Bila Finance mengirim bentuk lamanya — `SELISIH-KAS-SHIFT` bernilai `-30000.00` — kejadian itu ditolak `400` "Nilai kejadian harus lebih besar dari nol." dan tidak tersimpan. **Kenapa tidak menerima nilai bertanda:** aturan posting punya sisi debit dan kredit yang tetap, jadi satu kode dengan dua arah adalah pola "satu kode, dua lawan jurnal" yang sudah diperingatkan kedua pihak — buku besar tetap seimbang, tetapi arahnya salah | Rizki (sisi Accounting); Yasmin (nama final dan perubahan `FIN-DEC-034`) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/04` bagian 4 contoh `SELISIH-KAS-SHIFT`; `FIN-DEC-034`, `043`; `validation-matrix.md` baris "Nilai tidak boleh nol atau negatif"; `AccAccountingEventService.cs` baris 1098 |
| `ACC-DEC-100` | Decision | **`PENGAKUAN-KELEBIHAN-BAYAR` diratifikasi BERSYARAT dengan satu lawan jurnal tetap: debit Piutang, kredit Uang Muka Pasien.** (1) Kode ini hanya terbit bila kelebihan lahir dari pembayaran yang **mengkredit Piutang** — kasus umumnya kelebihan sesudah pembayaran dialokasikan ke tagihan final (`BilRefundableCredit` `ALLOCATION_EXCESS`, `FIN-DEC-042`). (2) Kode ini **tidak boleh** terbit bila pembayaran asalnya `PENERIMAAN-UANG-MUKA`, karena kelebihannya sudah berada di Uang Muka Pasien; menerbitkannya menghitung kewajiban yang sama dua kali. (3) Kelebihan yang lahir dari pembayaran yang mengkredit akun lain — misalnya Pendapatan — **tidak** memakai kode ini; Finance mengusulkan kode tersendiri bila kasus itu memang terjadi. (4) Pengembalian tunainya kelak memakai `PENGEMBALIAN-UANG-MUKA` (`ACC-DEC-098`). (5) Katalog kini **23 kode**. **Contoh:** pasien membayar Rp 500.000 untuk tagihan final Rp 450.000 lewat `PENERIMAAN-PIUTANG` (debit Kas, kredit Piutang Rp 500.000), sehingga Piutang lebih kredit Rp 50.000. Sesudah Billing mengakui kelebihannya, Finance mengirim `PENGAKUAN-KELEBIHAN-BAYAR` Rp 50.000: debit Piutang, kredit Uang Muka Pasien. Piutang tagihan itu kembali nol, dan Rp 50.000 tercatat sebagai kewajiban kepada pasien. **Yang dicegah:** rumusan Finance "biasanya Piutang atau Pendapatan" tidak dapat dijalankan. Satu jenis kejadian hanya punya satu aturan posting aktif per badan hukum (`FR-P2-007`, `BE-ACC-P2-018`), dan karena seluruh pesan Finance bernilai `TOTAL` (`FIN-DEC-038`, `ACC-DEC-058`), aturan itu hanya dapat memuat satu akun debit | Rizki (sisi Accounting); Yasmin (konfirmasi syarat (1)–(3)) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/05` bagian 3.3; `FIN-DEC-042`; `cross-module-contract.md` bagian 3a (`PENERIMAAN-PIUTANG` melunasi piutang yang sudah diakui) |
| `ACC-DEC-101` | Decision | **Batas waktu pengesahan selisih kas shift: sebelum Accounting mengajukan penutupan periode tempat shift itu jatuh.** Jawaban Accounting atas pertanyaan Finance (`finance-management/evidence/05` bagian 3.4, `FIN-DEC-043`). (1) Shift yang selisihnya belum disahkan (`BilCashierShift` belum `REVIEWED`) diperlakukan sebagai **shift yang belum ditutup** menurut `ACC-DEC-065`, sehingga menahan penutupan periodenya. (2) Finance diminta menerbitkan kejadian penanda shift tertutup — `CASH_SHIFT_CLOSED` menurut `ACC-DEC-065` — **pada saat shift menjadi `REVIEWED`**, bukan saat kas fisik dihitung. (3) Penegakan sistemnya **belum ada** dan menunggu dua hal: kode penanda itu disepakati Finance (belum ada di katalog), dan cara Accounting mengetahui shift mana yang belum menerbitkannya (`OD-ACC-07`, masih terbuka). Bentuk dan perlakuan kejadian penanda itu dirancang kelak lewat `design-business-module`; **tidak diputuskan di sini**. (4) Sampai penegakan itu ada, selisih yang disahkan terlambat **tetap dijurnal**, ke periode terbuka berikutnya dengan tanggal dokumen asli (`ACC-DEC-047`). Ini meluruskan anggapan Finance bahwa kejadiannya "tidak bisa dijurnalkan". **Contoh:** shift 31 Oktober 2026 kurang Rp 30.000. Bila disahkan 2 November sebelum Oktober diajukan tutup, selisihnya jatuh di Oktober. Bila baru disahkan 10 November sesudah Oktober ditutup, jurnalnya jatuh di November dengan tanggal dokumen 31 Oktober — angka Oktober kurang Rp 30.000 selamanya. Butir (1) mencegah kasus kedua begitu penegakannya berjalan | Rizki (posisi Accounting); Yasmin (kode penanda dan saat terbitnya) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan pada pertanyaan T5a | `finance-management/evidence/05` bagian 3.4 dan 5 butir 2; `FIN-DEC-043`; `ACC-DEC-047`, `ACC-DEC-065`; `OD-ACC-07` |
| `ACC-DEC-102` | Decision | **Refund Billing kategori `SETTLEMENT` dan `REFERRED_OUTPATIENT_ADMIN` yang mengeluarkan kas WAJIB punya kejadian, dan menjadi bagian gerbang G6.** (1) Jawaban Accounting atas `FIN-OQ-018`: setiap refund yang mengeluarkan uang tunai harus sampai ke buku besar lewat kejadian. (2) Finance diminta menggali sifat akuntansi kedua kategori itu, lalu mengusulkan kode beserta lawan jurnalnya untuk disepakati kedua pihak (`ACC-DEC-083` butir 1). (3) **G6 (`ACC-DEC-090`) diperluas**: cutover tidak dilakukan sebelum butir ini beres. (4) Bila ternyata kedua kategori itu **tidak pernah** mengeluarkan kas — misalnya hanya koreksi tagihan tanpa uang berpindah — Finance cukup menyatakannya tertulis, dan butir ini selesai tanpa kode baru. **Contoh bahaya yang dicegah:** sesudah cutover, kasir mengembalikan Rp 750.000 kepada pasien rujukan lewat refund `REFERRED_OUTPATIENT_ADMIN`, tanpa kejadian apa pun. Kas di buku besar Rp 750.000 lebih besar dari kas di Finance. Begitu rekonsiliasi (`BE-ACC-P2-014`) berjalan dengan toleransi nol (`ACC-DEC-076`), penutupan bulan itu tertahan tanpa ada yang tahu sebabnya; sebelum itu, angkanya salah tanpa peringatan | Rizki (gerbang); Yasmin + owner Billing (sifat akuntansi dan kodenya) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan pada pertanyaan T5b | `finance-management/evidence/05` bagian 3.2 dan 5 butir 3; `FIN-DEC-041`; `FIN-OQ-018`; `ACC-DEC-076`, `ACC-DEC-090` |

**Pelurusan untuk Finance — fakta kontrak, bukan keputusan baru.** Dua hal berikut sudah diatur
kontrak yang berlaku. Finance cukup diberi tahu:

| Hal | Yang benar menurut kontrak | Akibat bila tidak diluruskan | Pemilik |
|---|---|---|---|
| Seluruh contoh pesan Finance mengirim `"Components": "TOTAL"` sebagai **teks** | `Components` adalah **daftar** `{ComponentCode, Amount}` dan boleh dikosongkan. "Pesan tanpa `Components` berarti seluruh nilai memakai komponen `TOTAL`" (`ACC-XMOD-0.3` bagian 3, `ACC-DEC-058`). Pesan saldo tidak boleh membawa `Components` sama sekali (`BE-ACC-P2-028` acceptance 5) | Setiap pesan yang meniru contoh itu ditolak `400` — `ReceiveAccountingEventRequest.Components` bertipe `List<…>` | Rizki → Yasmin, sebelum G4 |
| Finance meminta "kontrak `ACC-XMOD` Anda bagian 5.5" dihapus baris `HELD_FOR_FINALIZATION`-nya | Baris itu tidak ada di kontrak Accounting mana pun (nol kecocokan di `contracts/`, diperiksa 28 September 2026). Bagian 5.5 yang dimaksud adalah kontrak integrasi Finance sendiri, yang juga dirujuk `ACC-DEC-091` | Tidak ada; cukup dikabarkan | Rizki → Yasmin |

**Yang sengaja TIDAK diputuskan dan tetap terbuka sesudah pass ini:**

| Butir | Pemilik | Menahan |
|---|---|---|
| Nama final dua kode pengganti `SELISIH-KAS-SHIFT` (`ACC-DEC-099`) | Yasmin, disepakati bersama Rizki | G6 |
| Konfirmasi syarat `PENGAKUAN-KELEBIHAN-BAYAR` (`ACC-DEC-100` butir 1–3) | Yasmin | G6 |
| Kejadian yang dikirim bila tender uang muka dibatalkan sesudah uang mukanya dipakai (`ACC-DEC-098` butir 4) | Yasmin | G6 |
| Kode penanda shift tertutup dan cara mendeteksi shift yang belum menerbitkannya (`ACC-DEC-101`, `OD-ACC-07`) | Yasmin (kode); Rizki (perlakuan di Accounting) | Penegakan `ACC-DEC-065` |
| Sifat akuntansi dan kode refund `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` (`ACC-DEC-102`) | Yasmin + owner Billing | G6 |
| Kejadian `Tertahan` bertanggal di periode tertutup (lihat `ACC-DEC-095`) | Rizki | Tidak menahan |
| Mekanisme token akun layanan (`FIN-OQ-016`) | Platform + Yasmin + Rizki | G3 |
| Pemilik komponen sidebar bersama, untuk mewujudkan `ACC-DEC-057` penuh kelak (`ACC-DEC-094`) | Belum ditetapkan | Tidak menahan |

### Keputusan atas usulan kode Finance `evidence/06` dan `07` — 28 September 2026

**Amendment pass `grill-me` lanjutan, hari yang sama.** Yasmin mengirim dua usulan kode baru
sesudah `evidence/05`: `finance-management/evidence/06-usulan-kode-ppn-masukan-untuk-accounting.md`
(25 September 2026, satu kode) dan `07-usulan-empat-kode-potongan-retur-deposit-untuk-accounting.md`
(26 September 2026, empat kode). Snapshot: `rizkiG` `3d469bc5` (sesudah merge integration PR #206).

**Fakta yang diperiksa sebelum bertanya.**

| Hal | Fakta | Bukti |
|---|---|---|
| Apa yang ditahan ratifikasi kode `evidence/06` dan `07` | **Hanya** aktivasi worker pengiriman kode itu, bukan pembangunan fiturnya. Kalimat `evidence/06` bagian 4–5 ("syarat keras, seluruh EPIC tertahan") sudah dipersempit | `FIN-DEC-056`, `058`, `061`; `FIN-OQ-020`, `026` |
| Task Finance yang benar-benar ⛔ karena Accounting | `BE-FIN-023`..`026` dan `FE-FIN-007` — seluruhnya menunggu tujuh kode `evidence/05` (`FIN-OQ-017`), yang sisi Accounting-nya sudah diputuskan `ACC-DEC-098`..`102` tetapi balasannya belum dikirim | `finance-management/roadmap/00-delivery-roadmap.md` |
| Pemisahan nilai pokok dan PPN pada faktur pembelian | Kejadian pengakuan utang (`AP_CREATED`) bernilai `TotalAmount − PPNAmount`; PPN dikirim terpisah sebagai `PPN-MASUKAN-PEMBELIAN` | `FinanceSupplierPayableService.cs` baris 45–58; `FinPurchasingInvoice.cs` |
| Nama pendek di kotak keluar Finance | `AP_CREATED`, `AP_PAYMENT`, `AR_PAYMENT`, `AR_WRITEOFF` dipakai, bukan nama katalog `ACC-DEC-083` — diakui Finance sendiri (`evidence/07` bagian 5 butir 4) | `FinAccountingEventOutbox.cs` baris 94–98; `FinanceSupplierPayableService.cs` 127, `FinancePaymentService.cs` 555, `FinanceReceivableService.cs` 604, 698 |
| Status PPN atas tagihan RS | Tagihan ke penjamin diperlakukan **bebas PPN**; Finance mencatat sendiri bahwa ini jawaban operasional, bukan opini konsultan pajak | `FIN-DEC-054` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-103` | Decision | **`PPN-MASUKAN-PEMBELIAN` diratifikasi. Sisi kreditnya Utang Supplier; akun debitnya ditetapkan saat aturan posting disusun di atas bagan akun sah (G2), sesudah pemilik pajak RS memastikan apakah PPN Masukan itu dapat dikreditkan.** (1) `SourceModule` `Finance`; `Amount` = nilai PPN saja, selalu lebih besar dari nol. (2) Nilai pokok faktur dikirim terpisah lewat kode pengakuan utang supplier yang sudah ada, sebesar total dikurangi PPN — sehingga pokok + PPN = utang yang benar-benar harus dibayar. (3) **Akun debit ada dua kemungkinan, dan kodenya berguna di keduanya:** bila PPN Masukan dapat dikreditkan, debit akun aset PPN Masukan; bila tidak, debit akun beban PPN yang tidak dapat dikreditkan. Keputusannya milik pemilik proses akuntansi bersama pemilik pajak RS, **bukan** Finance dan bukan decision log ini. (4) Pertanyaan Finance "apakah langsung mengurangi PPN Keluaran bulan berjalan atau menunggu SPT Masa" **tidak** diputuskan di sini — itu rekonsiliasi pajak, di luar kotak masuk kejadian. **Contoh:** faktur obat berharga barang Rp 10.000.000 ditambah PPN 11% Rp 1.100.000, total Rp 11.100.000, menghasilkan dua kejadian. Pengakuan utang Rp 10.000.000: debit Persediaan, kredit Utang Supplier. `PPN-MASUKAN-PEMBELIAN` Rp 1.100.000: debit PPN Masukan **atau** beban PPN tak dapat dikreditkan, kredit Utang Supplier. Utang Supplier bertambah Rp 11.100.000. (Contoh `evidence/06` menulis total Rp 11.000.000 untuk angka yang sama — aritmetikanya tidak cocok.) **Kenapa akun debit tidak dikunci sekarang:** `FIN-DEC-054` memperlakukan tagihan RS ke penjamin bebas PPN. Bila RS hampir tidak punya PPN Keluaran, PPN Masukan umumnya tidak dapat dikreditkan. Mencatatnya sebagai aset akan membuat Rp 1.100.000 itu menggantung di neraca tanpa pernah terpakai. **Tidak diputuskan di sini:** pengkreditan sebagian, bila RS ternyata punya penyerahan kena PPN dan bebas PPN sekaligus — kasus itu butuh amandemen desain | Rizki (ratifikasi sisi Accounting); pemilik proses akuntansi + pemilik pajak RS (akun debit, G2) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/06`; `FIN-DEC-046`, `053`, `054`, `056`; `FinanceSupplierPayableService.cs` baris 45–58 |
| `ACC-DEC-104` | Decision | **`POTONGAN-PIUTANG-NON-TUNAI` dan pembaliknya TIDAK diratifikasi sebagai satu kode. Accounting meminta Finance memecahnya menjadi dua pasang kode, satu pasang per jenis potongan.** Usulan nama — nama final dari Finance: **`POTONGAN-PPH23-PIUTANG`** (debit PPh 23 dibayar di muka, kredit Piutang) dan pembaliknya **`PEMBALIKAN-POTONGAN-PPH23-PIUTANG`**; **`POTONGAN-BIAYA-BANK-PIUTANG`** (debit beban administrasi bank, kredit Piutang) dan pembaliknya **`PEMBALIKAN-POTONGAN-BIAYA-BANK-PIUTANG`**. (1) Keempatnya bernilai positif; pembalik membalik sisi debit dan kredit pasangannya, mengikuti preseden `PEMBALIKAN-PENERIMAAN-KASIR`. (2) Pemicu, termasuk pembalikan otomatis karena tender Billing dibatalkan, mengikuti `FIN-DEC-055` dan `062` apa adanya — itu wewenang Finance. (3) Uang yang benar-benar diterima tetap dikirim lewat kode pelunasan piutang yang sudah ada. (4) **Nol perubahan kode Accounting.** Finance sudah menyatakan dapat memecah kode sebelum aktivasi tanpa mengubah tabel (`evidence/07` bagian 5 butir 3). **Contoh:** piutang PT Asuransi Rp 10.000.000; yang masuk ke rekening Rp 9.745.000. Terbit tiga kejadian. Pelunasan piutang Rp 9.745.000: debit Kas, kredit Piutang. `POTONGAN-PPH23-PIUTANG` Rp 230.000: debit PPh 23 dibayar di muka, kredit Piutang. `POTONGAN-BIAYA-BANK-PIUTANG` Rp 25.000: debit beban administrasi bank, kredit Piutang. Piutang lunas Rp 10.000.000; kredit pajak Rp 230.000 tampak di neraca, dan beban bank Rp 25.000 di laba rugi. **Yang dicegah:** dengan satu kode, aturan posting hanya punya satu akun debit, sehingga PPh 23 dan biaya bank terpaksa ke akun yang sama — kredit pajak hilang ke beban, atau beban bank tercatat sebagai aset pajak. Alternatif rincian komponen ditolak: menuntut Finance mengubah `FIN-DEC-038`, dan aturan dua komponen menahan setiap potongan yang hanya membawa satu komponen (`COMPONENT_MISSING`) | Rizki (sisi Accounting); Yasmin (nama final dan pemecahan) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/07` bagian 2.1, 3.1, 5 butir 3; `FIN-DEC-049`, `055`, `058`, `062`; `ACC-DEC-058`, `085` (`COMPONENT_MISSING`) |
| `ACC-DEC-105` | Decision | **`RETUR-PEMBELIAN` diratifikasi BERSYARAT: debit Piutang Retur Supplier, kredit Persediaan, sebesar nilai pokok TANPA PPN.** (1) Kreditnya **satu** akun. Usulan Finance "Persediaan/Pembelian" menyebut dua akun, padahal aturan posting hanya punya satu; akun persisnya ditetapkan saat bagan akun sah tersedia (G2, pemilik proses akuntansi). (2) Bila barang yang diretur membawa PPN, **porsi PPN dikirim lewat kode terpisah** yang diusulkan Finance — cermin `PPN-MASUKAN-PEMBELIAN` (`ACC-DEC-103`): debit Piutang Retur Supplier, kredit akun yang sama dengan debit `PPN-MASUKAN-PEMBELIAN`. Dengan begitu nilai pokok + PPN = nilai kredit retur dari supplier. (3) **Pertanyaan balik ke Finance:** apakah kredit retur supplier memang memuat PPN, dan kode apa yang diusulkan untuk porsi PPN-nya. (4) Pemicu — retur `CONFIRMED` — mengikuti `FIN-DEC-061` apa adanya. **Contoh:** obat berharga Rp 1.000.000 + PPN Rp 110.000 diretur; supplier memberi kredit retur Rp 1.110.000. `RETUR-PEMBELIAN` Rp 1.000.000: debit Piutang Retur Supplier, kredit Persediaan. Kode PPN retur Rp 110.000: debit Piutang Retur Supplier, kredit PPN Masukan (atau beban PPN, sesuai `ACC-DEC-103`). Piutang Retur Supplier Rp 1.110.000 = kredit retur. **Yang dicegah:** bila `RETUR-PEMBELIAN` mengkredit Persediaan Rp 1.110.000, persediaan berkurang Rp 110.000 terlalu banyak, sementara PPN Masukan Rp 110.000 tetap tercatat — buku besar seimbang, dua akun salah | Rizki (sisi Accounting); Yasmin (jawaban butir 3 dan kode PPN retur) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/07` bagian 2, 2.2; `FIN-DEC-047`, `061`; `ACC-DEC-103` |
| `ACC-DEC-106` | Decision | **`PEMAKAIAN-DEPOSIT-RETUR` diratifikasi apa adanya: debit Utang Supplier, kredit Piutang Retur Supplier, sebesar porsi pembayaran yang dilunasi kredit retur.** (1) Pembayaran utang supplier yang memakai kredit retur **turun** sebesar porsi itu, sehingga Kas di buku besar hanya bergerak sebesar uang yang benar-benar ditransfer (`FIN-DEC-061`) — diterima Accounting. (2) **Saran nama, tidak mengikat:** kata "DEPOSIT" rawan tertukar dengan deposit pasien (`PEMAKAIAN-UANG-MUKA-DEPOSIT`); nama seperti `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` lebih jelas. Bila Finance tetap memakai nama semula, ratifikasi ini tetap berlaku. (3) **Pertanyaan balik ke Finance:** apakah supplier pernah mencairkan kredit retur secara tunai, bukan memotong tagihan. Bila ya, butuh kode tersendiri (debit Kas, kredit Piutang Retur Supplier). **Contoh:** pembayaran Rp 10.000.000 ke PT Contoh Farma, Rp 2.500.000 dari kredit retur. Pembayaran utang supplier Rp 7.500.000: debit Utang Supplier, kredit Kas. `PEMAKAIAN-DEPOSIT-RETUR` Rp 2.500.000: debit Utang Supplier, kredit Piutang Retur Supplier. Utang berkurang Rp 10.000.000; kas keluar hanya Rp 7.500.000 | Rizki (sisi Accounting); Yasmin (nama dan jawaban butir 3) | `approved` sisi Accounting | Rizki, 28 September 2026 — pilihan yang direkomendasikan | `finance-management/evidence/07` bagian 2.2, 3.2; `FIN-DEC-057`, `061` |

**Pelurusan untuk Finance atas `evidence/06` dan `07` — fakta kontrak atau keputusan yang sudah ada, bukan keputusan baru.**

| Hal | Yang benar | Dasar | Pemilik |
|---|---|---|---|
| `evidence/07` bagian 2.1: `SELISIH-KAS-SHIFT` dan `SALDO-SUBLEDGER` "satu-satunya kode yang boleh bernilai negatif, seperti yang sudah disepakati" | Tidak pernah disepakati. Hanya pesan saldo yang boleh nol atau negatif; `SELISIH-KAS-SHIFT` bernilai bertanda **ditolak** dan diminta dipecah | `ACC-DEC-087`, `ACC-DEC-099` | Rizki → Yasmin |
| Kedua surat kembali menulis `"Components": "TOTAL"` sebagai teks | Kosongkan `Components`; tanpa `Components` seluruh nilai memakai komponen `TOTAL`. Teks `"TOTAL"` ditolak `400` | `ACC-XMOD-0.3` bagian 3; `ACC-DEC-058` | Rizki → Yasmin |
| Nama pendek `AP_CREATED`, `AP_PAYMENT`, `AR_PAYMENT`, `AR_WRITEOFF` di kotak keluar Finance | Sebelum worker pengiriman hidup, setiap `EventTypeCode` wajib sama persis dengan katalog. Nama lain tersimpan **Tertahan** `EVENT_TYPE_NOT_REGISTERED` dan tidak menjadi jurnal. Pemetaannya ditetapkan Finance; dugaan Accounting: `PENGAKUAN-HUTANG-SUPPLIER`, `PEMBAYARAN-HUTANG-SUPPLIER`, `PENERIMAAN-PIUTANG`, `PEMUTIHAN-PIUTANG`. Menjadi syarat G4 | `ACC-DEC-075`, `083` butir 1 | Yasmin |
| Nomor urut katalog (Finance: 18–29) | **Kode adalah identitas; nomor urut tidak mengikat.** Nomor Finance sudah tidak cocok sejak `SELISIH-KAS-SHIFT` diminta dipecah (`ACC-DEC-099`). Urutan resmi dicatat di `ACC-XMOD` bagian 3a saat diperbarui | `ACC-DEC-083` | Rizki |

**Keadaan katalog sesudah pass ini.** Diratifikasi **26 kode**: 17 kode `ACC-DEC-083`, `SALDO-SUBLEDGER`,
empat kode uang muka (`ACC-DEC-098`), `PENGAKUAN-KELEBIHAN-BAYAR` (bersyarat, `ACC-DEC-100`),
`PPN-MASUKAN-PEMBELIAN` (`ACC-DEC-103`), `RETUR-PEMBELIAN` (bersyarat, `ACC-DEC-105`), dan
`PEMAKAIAN-DEPOSIT-RETUR` (`ACC-DEC-106`). **Menunggu nama final dari Finance:** dua kode selisih kas
(`ACC-DEC-099`) dan empat kode potongan piutang (`ACC-DEC-104`). **Menunggu usulan Finance:** kode PPN
retur (`ACC-DEC-105`), kode pencairan tunai kredit retur bila ada (`ACC-DEC-106`), dan kode refund
kategori lain (`ACC-DEC-102`).

### Keputusan rekonsiliasi saldo subledger (Wave D tahap akhir) — 28 September 2026

**Amendment pass `grill-me`.** Tujuannya membuka `BE-ACC-P2-014` dan `FE-ACC-P2-016`, yang ⛔ karena
dua hal: kontrak endpoint sisi subledger belum dirancang, dan temuan **T6** — `ACC-DEC-076` akan
menahan **setiap** tutup bulan begitu `014` aktif, karena Finance belum mengirim saldo apa pun
sebelum cutover (G4). Snapshot: `rizkiG` `b476527d` (working tree bersih), `RizkiV2` `a6d269077`.
Bentuk blueprint tetap `SINGLE`, tidak dinilai ulang.

**Batas scope pass ini** — dikonfirmasi Rizki 28 September 2026. *Di dalam scope:* penghalang
rekonsiliasi pada daftar periksa penutupan (`ACC-DEC-076`); pembandingan saldo subledger tersimpan
(`AccSubledgerBalance`) dengan saldo buku besar; laporan selisih di layar Rekonsiliasi
(`FE-ACC-P2-016`); aturan Accounting atas isi pesan `SALDO-SUBLEDGER` yang diterima. *Di luar scope —
untuk modul lain:* kapan dan untuk akun apa Finance mengirim saldo, serta aturan internal subledger
Finance (milik Yasmin). Kartu `ACC-DEC-095`/`096` dan pemulihan butir menu Rekonsiliasi adalah task,
bukan keputusan — ditangani `plan-module-delivery`.

**Capability map.** `01-existing-capability-map.md` masih ber-SHA `aa837d78`, basi. Fakta di bawah
diperiksa langsung di source hari ini.

| Hal | Fakta | Bukti |
|---|---|---|
| Titik pemeriksaan penghalang | Ajukan (`Open` → `PendingClosingApproval`) menghitung ulang penghalang. Setujui (→ `SoftClosed`) dan Tutup Permanen (`SoftClosed` → `Closed`) **tidak memeriksa apa pun** | `AccPeriodClosingService.SubmitClosingAsync`, `ApproveClosingAsync`; `AccAccountingPeriodService.CloseAsync`, `PeriksaPerpindahanTutup` |
| Pesan saldo untuk periode belum `Closed` | Baris saldo tetap diganti bila versinya lebih tinggi — termasuk selama `PendingClosingApproval` dan `SoftClosed`. Hanya `Closed` yang dibekukan | `AccAccountingEventService` cabang saldo, pemeriksaan `StatusPeriode != Closed` |
| Tanggal cut-off pesan saldo | **Tidak** dicocokkan dengan periode. Pesan periode `2026-09` bertanggal `2026-09-15` diterima dan disimpan sebagai `AsOfDate` | `AccAccountingEventService.PeriksaRincianSaldoAsync` |
| Arah tanda `Amount` pesan saldo | Tidak diatur kontrak mana pun — hanya "boleh nol atau negatif" | `cross-module-contract.md` bagian pesan saldo; `finance-management/contracts/integration-contract.md` bagian 5 |
| Saldo buku besar yang sudah berdiri | `GET /reconciliation/gl-balances` per **tanggal** (`asOfDate`, kosong = seluruh riwayat), hanya jurnal `Posted`, memberi `Balance` (debit − kredit) dan `BalanceInNormalBalance` | `AccControlAccountReconciliationService`; `ControlAccountReconciliationDtos.cs` |
| Layar Rekonsiliasi (`FE-ACC-P2-008`) | Isian **"Saldo per tanggal"**, bukan pemilih periode; sketsa `03-frontend-architecture.md` 11.6 menulis "Periode: 2026-09" | `use-control-account-reconciliation.jsx`; `control-account-reconciliation-constants.jsx` |
| Butir daftar periksa | Sudah membawa `Message` teks bebas — rincian "2 akun belum menerima saldo, 1 akun berselisih" tidak butuh bidang baru | `PeriodClosingBlockerResponse`; `AccPeriodClosingService.Butir` |
| Pengaturan Akuntansi | Satu baris per badan hukum, isinya hanya akun laba ditahan dan `IsActive` | `AccAccountingConfiguration.cs` |
| Opsi `appsettings` Accounting | Setiap kelas opsi baru butuh baris `Configure<...>` di `Program.cs` (baris 710, 716) — bertentangan dengan larangan menambah kode ke `Program.cs` | `Program.cs` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-107` | Decision | **Penghalang rekonsiliasi saldo subledger berlaku otomatis mulai periode pertama yang sudah menerima saldo subledger untuk badan hukum itu.** Memperluas `ACC-DEC-076` dengan titik mulai; isi `076` tidak berubah. **(1)** Titik mulai = periode paling awal yang punya baris `AccSubledgerBalance` (artinya pesan saldo sudah berstatus `Tercatat`) untuk badan hukum tersebut. Pesan saldo yang masih `Tertahan` atau `Gagal` **tidak** menyalakannya. **(2)** Periode **sebelum** titik mulai, atau badan hukum yang belum pernah menerima saldo: butir rekonsiliasi berkeadaan `NotYetAvailable` — tidak menahan, ikut dihitung `NotYetAvailableCount`, dengan alasan yang terbaca pengguna ("Finance belum pernah mengirim saldo subledger untuk badan hukum ini"). **(3)** Periode **sejak** titik mulai: butir `Evaluated` penuh — satu control account yang belum menerima saldo atau berselisih sudah menahan penutupan. **(4)** Berlaku **per badan hukum, bukan per akun**: bila menyala per akun, akun yang saldonya tidak pernah dikirim Finance tidak akan pernah ditagih. **(5)** Tidak ada isian, tombol, atau pengaturan untuk menyalakan maupun mematikannya; sekali menyala tetap menyala, karena baris saldo tidak punya jalan hapus. **Contoh:** Finance mengirim saldo pertama untuk periode `2026-11`. Oktober 2026 yang masih terbuka tetap "belum dapat diperiksa" dan boleh diajukan; November 2026 dan sesudahnya tertahan sampai setiap control account punya saldo yang cocok. **Akibat di `QuilvianNewDevRizki`:** baris saldo `2026-09` (akun 1-1002 dan 1-1003) sudah ada, jadi rekonsiliasi di dev menyala sejak September 2026 — uji tutup bulan September perlu saldo untuk seluruh control account lewat Swagger | Rizki | `approved` | Rizki, 28 September 2026 | Temuan T6 (`MODULE-STATUS.md`). Dipilih atas titik mulai manual di Pengaturan Akuntansi (butuh kolom, migration, dua task tambahan, dan aturan larangan memundurkan supaya tidak menjadi tuas penghindar penghalang) dan atas pemberlakuan langsung (menahan seluruh penutupan sebelum G4; satu-satunya jalan keluar adalah saldo karangan atas nama Finance, bertentangan `ACC-DEC-071`). Pola "belum dapat diperiksa sampai datanya mengalir" sama dengan `OPEN_CASH_SHIFTS` hari ini (`AccPeriodClosingService`). Varian `appsettings` dicoret karena menuntut baris baru di `Program.cs` |
| `ACC-DEC-108` | Decision | **Control account yang wajib punya saldo subledger supaya sebuah periode dianggap lengkap.** Wajib: setiap akun ber-`IsControlAccount = true` milik badan hukum itu yang **menerima jurnal** (`IsPostable = true`) **dan aktif**, ditambah akun control **nonaktif** yang saldo buku besarnya pada akhir periode **bukan nol**. **Saldo buku besar nol tidak membebaskan** — Finance tetap wajib mengirim saldo `Rp 0`, karena justru itulah yang memergoki keadaan "subledger ada, buku besar kosong". Akun **induk** (`IsPostable = false`) dan akun nonaktif bersaldo nol **tidak wajib**. Saldo yang dikirim untuk akun di luar daftar wajib tetap disimpan (`BE-ACC-P2-028`), dibandingkan, dan tampil di layar Rekonsiliasi; bila berselisih ia **ikut menahan**, tetapi ketiadaannya tidak. **Contoh periode `2026-11`:** 1-1101 Kas Kasir aktif → wajib; 1-1201 Piutang Penjamin aktif dengan saldo buku besar nol → wajib, Finance kirim `Rp 0`; 1-1100 Kas (induk) → tidak wajib; 1-1290 Piutang Lama nonaktif bersaldo nol → tidak wajib | Rizki | `approved` | Rizki, 28 September 2026 | Fakta source: penanda control account dapat dipasang pada akun induk karena `AccChartOfAccountService` tidak membatasinya; `gl-balances` dan penerimaan saldo sama-sama memuat akun nonaktif; akun hanya dapat dinonaktifkan saat saldonya nol (`ACC-DEC-024`). Ditolak: "semua control account tanpa kecuali" (Finance wajib mengirim `Rp 0` setiap bulan untuk akun induk dan akun mati, penutupan tertahan oleh akun tak bermakna) dan "hanya yang bersaldo atau bermutasi" (piutang yang tercatat di Finance tetapi kejadiannya tak pernah sampai ke buku besar membuat akun dibebaskan, sehingga selisihnya tak pernah menahan). **Butir terbuka Finance:** kesanggupan mengirim saldo untuk keempat kelompok control account, termasuk `Rp 0` (Yasmin) |
| `ACC-DEC-109` | Decision | **`Amount` pada pesan saldo subledger dinyatakan menurut saldo normal akunnya: positif saat akun berperilaku wajar, apa pun arah saldo normalnya.** Dibandingkan dengan **`BalanceInNormalBalance`** dari perhitungan buku besar yang sudah berdiri (`BE-ACC-P2-013`), bukan dengan `Balance` mentah. Nilai negatif hanya berarti akun **terbalik** — misalnya piutang bersaldo kredit karena kelebihan bayar. **Contoh:** Piutang Penjamin (saldo normal debit) Rp 425.000.000 → `425000000.00`; Utang Supplier (saldo normal kredit) Rp 300.000.000 → `300000000.00`, **bukan** `-300000000.00`; piutang yang terbalik menjadi kredit Rp 2.000.000 → `-2000000.00`. Melengkapi `ACC-DEC-087` yang hanya menyebut "boleh nol atau negatif" tanpa arah | Rizki (sisi Accounting); Yasmin (kesanggupan mengirim) | `approved` sisi Accounting | Rizki, 28 September 2026 | Kontrak `ACC-XMOD` dan `finance-management/contracts/integration-contract.md` bagian 5 tidak mengatur arah tanda. Contoh Finance sendiri (`FR-FIN-080`, piutang Rp 425 jt positif) sudah memakai cara ini. Ditolak "debit dikurangi kredit": Finance wajib mengetahui arah saldo normal setiap control account Accounting, dan satu akun Utang yang dikirim positif karena kebiasaan langsung berselisih dua kali lipat. **Butir terbuka Finance:** kesanggupan mengirim dengan arah ini (Yasmin) — dikabarkan lewat surat balasan sesudah pass ini |
| `ACC-DEC-110` | Decision | **Saldo buku besar pembanding selalu dihitung per tanggal akhir periode; saldo subledger yang tanggal cut-off-nya bukan akhir periode dianggap belum lengkap.** **(1)** Untuk periode yang direkonsiliasi, saldo buku besar tiap control account dihitung sampai `AccAccountingPeriod.EndDate` inklusif, hanya dari jurnal `Posted` — aturan yang sama dengan `gl-balances`. **(2)** Pesan saldo yang `AccountingDate`-nya bukan tanggal akhir periode **tetap diterima dan disimpan** apa adanya; `BE-ACC-P2-028` dan kontrak `ACC-XMOD` tidak berubah. **(3)** Pada rekonsiliasi, akun seperti itu berkeadaan **belum lengkap** — sama dengan tidak punya saldo — dan menahan penutupan, dengan keterangan yang menyebut tanggal cut-off-nya. **(4)** Finance memperbaikinya dengan menyatakan ulang saldo lewat versi lebih tinggi bertanggal akhir periode. **Contoh periode `2026-09`:** Piutang di buku besar per 30 September Rp 80.000.000; saldo subledger versi 1 bertanggal 15 September Rp 78.500.000 → "belum lengkap: tanggal cut-off 15 September 2026 bukan akhir periode", menahan; sesudah Finance mengirim versi 2 bertanggal 30 September Rp 80.000.000 → cocok | Rizki | `approved` | Rizki, 28 September 2026 | `ACC-DEC-071` butir 1 (rekonsiliasi pada cut-off periode akuntansi). Fakta source: `PeriksaRincianSaldoAsync` tidak mencocokkan `AccountingDate` dengan periode. Ditolak "tolak `400` saat diterima" (menambah aturan pada `ACC-XMOD` yang sudah approved Rizki dan Yasmin, dan membuka ulang `028` yang sudah ✅ — dapat ditimbang kelak bersama Finance) dan "buku besar per tanggal cut-off pesan" (saldo per 15 September yang cocok meloloskan penutupan padahal transaksi 16–30 September tak pernah dicocokkan) |
| `ACC-DEC-111` | Decision | **Penghalang rekonsiliasi ditegakkan di dua titik: saat Ajukan dan saat Tutup Permanen.** **(1) Ajukan** — `POST /periods/{id}/submit-closing` menghitung ulang rekonsiliasi di server, bukan mempercayai daftar periksa yang dilihat pengguna, lalu menolak `409` bila belum bersih; sama seperti `UNPOSTED_JOURNALS` dan `FAILED_EVENTS`. **(2) Tutup Permanen** — `POST /periods/{id}/close` dengan `Permanent = true` (`SoftClosed` → `Closed`) menghitung ulang **khusus rekonsiliasi** dan menolak `409` bila belum bersih. Penghalang lain tidak ikut diperiksa di titik ini. **(3) Setujui** (`approve-closing`) **tidak** memeriksa; selisih yang muncul selama menunggu persetujuan tertangkap saat Tutup Permanen. **(4)** Periode sebelum titik mulai `ACC-DEC-107` tidak tertahan di titik mana pun. **Contoh:** September 2026 diajukan 3 Oktober dalam keadaan cocok lalu disetujui. Tanggal 10 Oktober Finance mengirim saldo Piutang versi 2 yang berselisih Rp 1.500.000. Tanggal 12 Oktober Tutup Permanen ditolak `409` "Rekonsiliasi saldo subledger periode September 2026 belum bersih: 1 akun berselisih." Periode tetap Tutup Sementara sampai selisihnya dibereskan. **Akibat kontrak:** endpoint tutup periode kini dapat menjawab `409` karena rekonsiliasi — perubahan pada `ACC-API` grup periode | Rizki | `approved` | Rizki, 28 September 2026 | Fakta source: `SubmitClosingAsync` menghitung ulang penghalang; `ApproveClosingAsync` dan `CloseAsync` (`PeriksaPerpindahanTutup`) tidak memeriksa apa pun; saldo untuk periode belum `Closed` masih diganti versi yang lebih tinggi, sedangkan periode `Closed` dibekukan (`BE-ACC-P2-028`, `ACC-DEC-093`); pembalikan `JB` atas jurnal control account diterima periode Tutup Sementara (`ACC-DEC-067`, `072`). Tanpa titik kedua, selisih yang lahir sesudah pengajuan membeku permanen di periode `Closed`. Ditolak "hanya saat Ajukan" (celah membeku itu) dan "juga saat Setujui" (menghambat penyetuju padahal Tutup Sementara masih dapat dikoreksi, dan mengubah kontrak dua endpoint) |
| `ACC-DEC-112` | Decision | **Hasil rekonsiliasi dihitung setiap kali diminta dan tidak disimpan.** Nol tabel baru, nol migration untuk `BE-ACC-P2-014`. Kata "mencatat selisihnya" pada `ACC-DEC-071` butir 5 ditafsirkan **melaporkan** selisih — di layar Rekonsiliasi dan pada butir daftar periksa — bukan menyimpannya sebagai baris. **Kenapa potret saat ditutup tetap terjaga tanpa tabel:** sesuai `ACC-DEC-111`, periode hanya dapat menjadi `Closed` bila setiap akun wajib cocok dengan toleransi nol. Baris `AccSubledgerBalance` periode `Closed` dibekukan (`BE-ACC-P2-028`), lengkap dengan versi dan kejadian asalnya. Jadi angka buku besar saat ditutup **sama dengan** angka subledger yang membeku itu. Angka periode `Closed` hanya bergeser lewat pembukaan kembali beralasan tertulis (`ACC-DEC-027`), dan pada saat itu hitungan terbaru memang yang benar. **Contoh:** September 2026 ditutup permanen 12 Oktober dengan Kas Kasir Rp 25.000.000 cocok dengan saldo subledger versi 3. Membuka layar Rekonsiliasi September pada Maret 2027 tetap menampilkan Rp 25.000.000 di kedua sisi dan selisih nol, tanpa satu pun tabel potret | Rizki | `approved` | Rizki, 28 September 2026 | Prinsip yang sudah berdiri di `AccPeriodClosingService` (daftar periksa dihitung setiap kali diminta; menyimpannya membuat penutupan diputus atas keadaan yang sudah berubah) dan di `gl-balances` ("tanpa cache"). Ditolak "simpan potret saat Tutup Permanen": entity, migration, dan satu task backend tambahan, serta dua angka yang dapat berbeda sesudah periode dibuka kembali sehingga butuh aturan mana yang ditampilkan |
| `ACC-DEC-113` | Decision | **Tidak ada jalan darurat untuk melewati penghalang rekonsiliasi.** Bila saldo subledger terlambat atau berselisih, penutupan **menunggu**; tidak ada peran, hak akses, maupun tombol untuk mengecualikan butir ini. `ACC-DEC-076` (toleransi nol) tetap utuh. **Jalan pemberesan yang sah:** (1) Finance menyatakan ulang saldo lewat versi yang lebih tinggi, atau mengirim kejadian yang tertinggal; (2) Accounting membalik jurnal yang keliru dengan pembalikan penuh `JB` (`ACC-DEC-072`); jurnal manual ke control account tetap dilarang (`ACC-DEC-064`). **Tutup bulan yang tertunda tidak menghentikan pelaporan:** Neraca Saldo dan Buku Besar tetap dapat dibaca pada periode terbuka, dan transaksi bulan berikutnya tetap masuk periodenya sendiri. **Contoh:** pengiriman Finance terganggu 30 September sampai 5 Oktober 2026. Selama itu daftar periksa September menampilkan "4 akun belum menerima saldo" dan tombol Ajukan mati, sementara Neraca Saldo September tetap dapat dibaca. Tanggal 6 Oktober saldo tiba dan cocok, lalu Ajukan menyala | Rizki | `approved` | Rizki, 28 September 2026 | `ACC-DEC-071` butir 6 dan `ACC-DEC-076`. Ditolak "pengecualian oleh pimpinan keuangan dengan alasan tertulis": mengubah `076` menjadi toleransi berpengecualian, butuh hak akses baru, tempat simpan catatan pengecualian beserta migration, dan tombol baru di layar; selisih yang dikecualikan masuk periode `Closed` dan saldo subledgernya membeku permanen |
| `ACC-DEC-114` | Decision | **Layar Rekonsiliasi Control Account memakai pemilih periode akuntansi, menggantikan isian "Saldo per tanggal".** Saldo buku besar dihitung per akhir periode terpilih (`ACC-DEC-110`); kolom **Subledger** dan **Selisih** terisi dari saldo yang diterima Finance untuk periode itu. Keadaan per akun wajib terbaca bedanya: **cocok**, **berselisih** beserta nilainya, dan **belum diterima**. Kaidah "belum diperiksa ≠ nol" pada `03-frontend-architecture.md` 11.6 tetap berlaku: akun yang saldonya belum diterima **tidak pernah** ditulis `Rp 0` atau selisih nol. Melihat saldo buku besar control account per tanggal sembarang tidak lagi tersedia di layar ini, sedangkan endpoint `GET /reconciliation/gl-balances` tetap berdiri. **`DEV_DISCRETION`:** periode bawaan saat layar dibuka, bentuk pemilih, serta letak dan gaya penanda keadaan — mengikuti komponen dan konvensi yang sudah ada. **Contoh:** memilih `2026-09` menampilkan Kas Kasir Rp 25.000.000 / Rp 25.000.000 / 0 (cocok), Piutang Penjamin Rp 80.000.000 / Rp 78.500.000 / Rp 1.500.000 (berselisih), dan Utang Supplier Rp 30.000.000 / "belum diterima" / "belum dapat dihitung" | Rizki (pemilik produk/UI) | `approved` | Rizki, 28 September 2026 | Sketsa `03-frontend-architecture.md` 11.6 yang sudah approved menulis "Periode: 2026-09"; `ACC-DEC-071` (rekonsiliasi terikat periode, bukan waktu). Fakta source: layar `FE-ACC-P2-008` memakai `asOfDate` (`use-control-account-reconciliation.jsx`). Ditolak "dua mode periode dan tanggal" (lebih rumit; mode tanggal mudah terbaca sebagai rekonsiliasi padahal tak ada yang dibandingkan) dan "tetap tanggal, subledger hanya terisi di akhir periode" (aturan tersembunyi yang membingungkan petugas) |
| `ACC-DEC-115` | Decision | **Pembacaan layar Rekonsiliasi Control Account tidak dicatat ke jejak audit `LoggerService`** — baik `GET /reconciliation/gl-balances` yang sudah berdiri maupun `GET /reconciliation/subledger-comparison` yang baru. Layar ini alat penelusuran saat tutup bulan, sejenis Buku Besar, dan dapat dibuka puluhan kali ketika petugas mencari sumber selisih. Tindakan yang menentukan — Ajukan, Setujui, Tolak, Tutup Permanen — **sudah** dicatat. Menutup butir terbuka `ACC-PERMISSION` usulan `0.6` dan `ACC-P2-OQ-REC-2`. **Contoh:** petugas membuka rekonsiliasi September 2026 dua puluh kali sambil menelusuri selisih Utang Supplier Rp 500 — nol baris log; pengajuan penutupannya sesudah bersih tetap tercatat satu baris | Rizki | `approved` | Rizki, 28 September 2026 — diambil saat approval `GATE-DESAIN-0928`, pilihan yang direkomendasikan | `ACC-DEC-032` (hanya laporan keuangan dan riwayat pemetaan posting yang dicatat; Buku Besar sengaja tidak, karena dibuka berulang saat menelusuri selisih). Ditolak "dicatat seperti Neraca Saldo": menyentuh controller `gl-balances` yang sudah berdiri dan menghasilkan baris log tak berguna setiap kali petugas menelusuri selisih |

**Terbuka untuk Finance — tidak diputuskan di sini, dikumpulkan ke surat balasan sesudah pass ini.**

| Butir | Pemilik | Menahan |
|---|---|---|
| Apakah saldo dikirim untuk keempat kelompok control account (Kas Kasir, Kas Kecil, Piutang, Hutang) | Yasmin | Cutover G4 |
| Kesanggupan mengirim `Amount` dengan arah tanda yang ditetapkan Accounting | Yasmin | Cutover G4 |
| Kapan saldo terbit dibanding jadwal tutup bulan Accounting | Yasmin | Jadwal operasional |

**Acceptance criteria yang sudah dapat diuji dari pass ini.** Bahan kartu `BE-ACC-P2-014` dan
`FE-ACC-P2-016`. Bentuk endpoint dan kode butirnya ditetapkan `design-business-module`, bukan di sini.

| # | Kriteria | Berasal dari |
|---:|---|---|
| 1 | Badan hukum yang belum pernah menerima saldo subledger: butir rekonsiliasi pada daftar periksa berkeadaan "belum dapat diperiksa", tidak menahan Ajukan, dan ikut dihitung dalam jumlah pemeriksaan yang belum berjalan | `ACC-DEC-107` |
| 2 | Saldo pertama untuk `2026-11` membuat November 2026 dan sesudahnya dinilai penuh, sedangkan Oktober 2026 yang masih terbuka tetap "belum dapat diperiksa" | `ACC-DEC-107` |
| 3 | Control account aktif yang menerima jurnal, bersaldo buku besar nol, dan belum menerima saldo subledger → periode belum lengkap dan tertahan | `ACC-DEC-108` |
| 4 | Akun induk ber-penanda control dan akun control nonaktif bersaldo nol tidak menahan walaupun tanpa saldo subledger | `ACC-DEC-108` |
| 5 | Utang Supplier Rp 300.000.000 (saldo normal kredit) dengan pesan `Amount` `300000000.00` → cocok; pesan `-300000000.00` → berselisih Rp 600.000.000 | `ACC-DEC-109` |
| 6 | Saldo periode `2026-09` bertanggal 15 September → akun itu "belum lengkap" dengan keterangan tanggal cut-off; versi lebih tinggi bertanggal 30 September yang nilainya sama dengan buku besar → cocok | `ACC-DEC-110` |
| 7 | Selisih Rp 500 menahan; tidak ada batas "cukup dekat" | `ACC-DEC-076` |
| 8 | `submit-closing` menolak `409` saat rekonsiliasi belum bersih walaupun daftar periksa yang dimuat sebelumnya masih bersih | `ACC-DEC-111` |
| 9 | `close` dengan `Permanent = true` menolak `409` bila, sesudah disetujui, Finance mengirim versi saldo yang berselisih; `approve-closing` tetap berhasil pada keadaan yang sama | `ACC-DEC-111` |
| 10 | Membuka rekonsiliasi periode `Closed` berkali-kali memberi angka yang sama; tidak ada tabel hasil rekonsiliasi baru | `ACC-DEC-112` |
| 11 | Tidak ada endpoint, hak akses, maupun tombol untuk mengecualikan butir rekonsiliasi | `ACC-DEC-113` |
| 12 | Layar Rekonsiliasi memilih periode, bukan tanggal; akun tanpa saldo subledger tampil "belum diterima", tidak pernah `Rp 0` atau selisih nol | `ACC-DEC-114` |

### `ACC-DEC-041` — kenapa ditunda, bukan dibatalkan

Perbedaan ini menentukan dan mudah tertukar. Ada **dua** hal yang selama ini menyatu di bawah satu
nama:

| Hal | Yang dijamin | Keadaan sesudah `ACC-DEC-041` |
|---|---|---|
| **Pemisahan data** (`ACC-DEC-037`, `UAT-15`) | Pembukuan PT A dan PT B tidak tercampur | **Tetap berlaku penuh.** Unique index `(LegalEntityId, AccountCode)`, `(LegalEntityId, PeriodCode)`, `(LegalEntityId, JournalNumber)` sudah berdiri di database, dan validasi "seluruh baris menunjuk akun badan hukum yang sama" tetap wajib pada `BE-ACC-010` |
| **Otorisasi pengguna** (`ACC-DEP-008`) | Pengguna PT A tidak dapat membuka buku PT B | **Ditunda.** Mekanismenya tidak ada di platform |

`ACC-DEC-037` **tidak dibatalkan**, dan `LegalEntityId` **tidak dibuang**. Membuangnya akan
menuntut migration baru di atas schema yang sudah diterapkan, membatalkan keputusan yang sudah
`approved`, dan tetap tidak menghilangkan konsepnya — `MstCostCenter.LegalEntityId` berstatus
`[Required]`, sedangkan Accounting wajib merujuk cost center untuk akun beban (`ACC-DEC-019`).
Konsepnya hanya akan menjadi implisit dan tidak terlacak, yang lebih buruk daripada eksplisit.

#### Penjaga yang menjadi syarat keputusan ini

Tanpa penjaga, keputusan ini menyimpan cacat yang muncul diam-diam: begitu badan hukum kedua
didaftarkan, **setiap pengguna langsung memperoleh akses ke dua buku besar sekaligus**, tanpa ada
yang menyadarinya — dan jurnal yang sudah `Posted` tidak dapat dihapus (`ACC-DEC-015`).

Karena itu `BE-ACC-007` wajib memuat pemeriksaan berikut, dan ia **validasi biasa, bukan mekanisme
otorisasi tandingan**:

> Bila jumlah `MstLegalEntity` yang `IsActive` dan tidak terhapus **lebih dari satu**, endpoint
> Accounting menolak permintaan dengan pesan yang menyebutkan bahwa penyaringan badan hukum per
> pengguna belum tersedia dan `ACC-DEP-008` wajib diselesaikan lebih dahulu.

Menolak keras dipilih, bukan memperingatkan di log, karena pembukuan tidak punya jalan mundur yang
murah: mencampur dua buku besar baru ketahuan saat tutup buku, dan koreksinya lewat jurnal
pembalik satu per satu.

### Dua keputusan penyelesai pertentangan — 2 September 2026

`ACC-DEC-039` dan `ACC-DEC-040` berbeda sifatnya dari 38 keputusan sebelumnya. Keduanya **tidak
mengubah target**; keduanya memilih di antara dua bacaan yang sudah sama-sama ada di dalam
artefak canonical dan saling bertentangan.

Karena itu tidak ada satu pun berkas kode yang berubah akibat keduanya: implementasi `BE-ACC-004`
dan `BE-ACC-005` kebetulan sudah memilih bacaan yang sama dengan yang kini disahkan.

Nilai keputusan ini ada pada waktunya. Selama migration belum terbit, mengubah nama tabel atau
tipe kolom hanya berarti menyunting berkas. Setelah migration terbit dan tabelnya berisi data,
hal yang sama menjadi perubahan skema pada tabel produksi.

---

## `CROSS_MODULE_DECISION_REQUIRED` — turunan `ACC-DEC-011`

`ACC-DEC-011` menetapkan bahwa satu kejadian keuangan diterbitkan **sekali** lalu dibaca Finance
dan Accounting. Rizki berwenang menyetujui sisi Accounting, tetapi **tidak berwenang** menetapkan
siapa yang menerbitkan kejadian itu, karena penerbitnya berada di modul lain.

| Butir | Isi |
|---|---|
| ID | `ACC-XM-001` |
| Pertanyaan | Siapa yang menerbitkan kejadian keuangan resmi atas tagihan pasien: Billing, atau Finance setelah menerima serah terima dari Billing? |
| Pihak yang harus setuju | Owner Billing, owner Finance, dan Rizki |
| Bukti yang mengikat | `billing-kasir/contracts/integration-contract.md#BIL-INT-007..009@aa837d7`, status **approved** 20 Agustus 2026 |
| Batasan | PRD §36 aturan 13 melarang mengubah kontrak Billing yang sudah disetujui. `ACC-DEC-011` **tidak** mengubah `BIL-INT-007` sampai `BIL-INT-009`; keduanya bisa berjalan berdampingan bila kejadian resmi diterbitkan sekali dan nomornya dipakai bersama |
| Status | **`CLOSED`** — 24 September 2026 lewat `ACC-DEC-082`. Sebelumnya `DIKONFIRMASI SISI BILLING` (9 September 2026, `ACC-DEC-059`) |
| Jawaban yang dipilih | **Finance yang menerbitkan.** Billing → Finance (Piutang/Utang) → kejadian keuangan resmi → Accounting |
| Yang sudah setuju | Rizki, 8 September 2026, selaku owner modul Accounting |
| Yang sudah setuju | Rizki (8 Sep) · **Owner Billing (9 Sep)** — jawaban tertulis atas enam pertanyaan |
| Yang belum setuju | ~~Owner Finance (Yasmin)~~ — **sudah**, `FIN-DEC-001`, 20 September 2026: arah, penerbit, dan bentuk dua belas bidang diratifikasi apa adanya |
| **Bukti baru 8 Sep 2026** | [`evidence/10-billing-arap-handoff-scan.md`](evidence/10-billing-arap-handoff-scan.md) — **penerbitnya ternyata sudah ada dan berjalan di Billing** (`BilArHandoff`, `BilApHandoff`, `BilHandoffAdjustment`, ditulis `BillingArApHandoffService` di dalam transaksi finalisasi faktur), tetapi **konsumennya nol**: tidak ada satu pun kode yang mengubah status `CREATED` menjadi `ACKNOWLEDGED`. Temuan ini **tidak membatalkan** `ACC-DEC-044`, tetapi mengubah ongkosnya dan memunculkan pilihan ketiga yang belum pernah dibahas. Enam pertanyaan untuk owner Billing ada di bagian 8 dokumen itu |
| Memblokir | ~~Implementasi jalur jurnal otomatis~~ — **tidak lagi memblokir apa pun** sejak 24 September 2026. Yang masih menahan pengaktifan pengiriman adalah gerbang cutover `ACC-DEC-089`, bukan `ACC-XM-001` |
| **Tidak** memblokir | Rilis pertama, karena `ACC-DEC-009` menempatkan integrasi otomatis di tahap berikutnya |

### Kenapa Finance yang dipilih

Tiga pilihan ditimbang, dan yang menentukan adalah kontrak yang sudah terlanjur disetujui.

| Pilihan | Akibatnya pada kontrak Billing | Akibatnya pada Accounting |
|---|---|---|
| Billing yang menerbitkan | **Menuntut perubahan `BIL-INTEGRATION-0.4`** yang sudah `approved` 20 Agustus 2026. PRD §36 aturan 13 melarangnya | Accounting tidak perlu menunggu Finance |
| **Finance yang menerbitkan (dipilih)** | **Nol perubahan.** `BIL-INT-007`, `008`, dan `009` memang sudah mengarah ke Piutang/Utang, yaitu wilayah Finance | Implementasi menunggu modul Finance berdiri |
| Penerbit netral milik Platform | Nol perubahan, tetapi menambah satu komponen baru | Menunggu komponen itu dibangun, dan belum ada pemiliknya |

Pilihan kedua menang karena **tidak menyentuh satu baris pun kontrak yang sudah disetujui**.
Ongkosnya — menunggu Finance — memang nyata, tetapi ongkos itu sudah harus dibayar apa pun
pilihannya: `ACC-DEP-004` mencatat modul Finance belum ada, dan pemeriksaan 8 September 2026
membenarkannya, `Areas/Corporate/` hanya memuat `AccountingManagement` dan `HumanResource`.

### Alur bisnisnya, langkah demi langkah

Contoh nyata memakai angka. Pasien bernama Budi menjalani rawat jalan, tagihannya
Rp 10.000.000, dan penjaminnya BPJS.

1. **Kasir menutup tagihan Budi.** Modul Billing mencatat tagihan Rp 10.000.000 atas nama Budi.
2. **Billing menyerahkan akibat keuangannya ke Finance**, mengikuti `BIL-INT-007` yang sudah
   disetujui. Finance mencatat Piutang Penjamin sebesar Rp 10.000.000.
3. **Finance menerbitkan satu kejadian keuangan resmi**, misalnya bernomor `EVT-100`, berisi
   dua belas bidang yang dikunci `ACC-DEC-048` dan `ACC-DEC-060`.
4. **Accounting membaca `EVT-100`**, mencocokkan jenis kejadiannya dengan aturan perlakuan
   (`ACC-DEC-045`). Karena pengakuan piutang tergolong bervolume tinggi dan pemetaannya pasti,
   jurnalnya langsung disahkan: debit `1-1201 Piutang Penjamin` Rp 10.000.000, kredit
   `4-1001 Pendapatan Rawat Jalan` Rp 10.000.000.
5. **Bila `EVT-100` terkirim tiga kali** karena gangguan jaringan, penerimaan kedua dan ketiga
   menemukan nomor itu sudah tercatat, lalu mengembalikan nomor jurnal yang sama tanpa membuat
   jurnal baru (`ACC-DEC-035`). Buku besar tetap berisi satu catatan Rp 10.000.000.

**Inilah yang dicegah.** Bila Accounting juga berlangganan langsung ke Billing, langkah 1 akan
menghasilkan jurnal sendiri **dan** langkah 4 menghasilkan jurnal kedua. Buku besar tetap
seimbang, tetapi pendapatan rumah sakit tercatat Rp 20.000.000 dari satu tagihan Rp 10.000.000.
`ACC-DEC-044` menutup jalur itu dengan menyatakan Accounting **tidak** berlangganan ke Billing.

### Batas wewenang keputusan ini

Rizki berwenang penuh menetapkan **apa yang dilakukan Accounting**: dari mana ia membaca
kejadian, dan apa yang tidak boleh ia lakukan. Rizki **tidak** berwenang menetapkan kewajiban
baru bagi modul lain. Karena itu:

| Bagian `ACC-DEC-044` | Wewenang | Berlaku sekarang? |
|---|---|---|
| Accounting **tidak** berlangganan langsung ke Billing | Rizki, owner Accounting | **Ya**, berlaku penuh |
| Accounting membaca kejadian dari Finance | Rizki, owner Accounting | **Ya** untuk sisi pembacaan |
| Finance **wajib menerbitkan** kejadian keuangan resmi | Owner Finance (Yasmin) | **Ya** — `FIN-DEC-001`, 20 September 2026 |
| Bentuk pesan dua belas bidang (`ACC-DEC-048` + `ACC-DEC-060`) | Rizki + owner Finance | **Ya** — `FIN-DEC-001`, 20 September 2026 |

Yang harus dilakukan sebelum implementasi Phase 2 dimulai: bawa `ACC-DEC-044` dan `ACC-DEC-048`
ke owner Billing dan Yasmin untuk diratifikasi. Sampai itu terjadi, perancangan boleh berjalan
dan penulisan kode integrasi tetap **dilarang** oleh `contracts/integration-contract.md` bagian 5.

> **Pembaruan 24 September 2026.** Kedua ratifikasi di atas sudah ada (`ACC-DEC-059`, `FIN-DEC-001`).
> `ACC-DEC-082` menutup `ACC-XM-001`, dan larangan menulis kode integrasi dicabut.

---

## Keputusan draft jurnal hasil kejadian — Amendment pass 29 September 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — dua keputusan terbuka dari roadmap backend revisi 7: OQ-034-1 (menghapus draft hasil kejadian) dan OQ-034-2 (menyunting draft hasil kejadian) |
| Pemicu | Audit kesiapan 29 September 2026 dan kartu `BE-ACC-P2-034` — [`testing/readiness-report-2026-09-29.md`](testing/readiness-report-2026-09-29.md), roadmap backend revisi 7 bagian "Yang sengaja tidak dijadikan task" |
| Di dalam scope | Perlakuan draft jurnal hasil kejadian di Accounting — hapus, sunting, tolak — dan nasib kejadiannya |
| Di luar scope | Cara Finance mengoreksi transaksinya (modul Finance; kode pembalik seperti `PEMBALIKAN-PENERIMAAN-KASIR` sudah ada di `ACC-XMOD`), dan isi aturan posting |
| Bentuk blueprint | Tetap `SINGLE` — tidak ada kemampuan baru yang membentuk rumpun sendiri |
| Source | `rizkiG` `618b206e` + working tree `BE-ACC-P2-029`/`030`/`034`; `RizkiV2` `bf0a22537` |
| Capability map | `01-existing-capability-map.md` disusun pada baseline September awal dan **berpotensi basi**; fakta di bawah dibaca langsung dari source hari ini |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting — seluruh pilihan lewat pertanyaan interaktif, 29 September 2026 |

### Fakta source yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Hapus jurnal hanya untuk status `Draft`; sunting untuk `Draft` dan `Rejected` (menyunting `Rejected` mengembalikannya ke `Draft`) | `AccJournalService.PeriksaDapatDisunting`, `DeleteAsync`, `UpdateAsync` |
| `DeleteAsync` tidak memeriksa tautan kejadian — kejadian tetap `Terjurnal` menunjuk jurnal terhapus | `AccJournalService.DeleteAsync`; `AccAccountingEvent.JournalId` |
| Kejadian `Terjurnal` tidak dapat dicoba ulang maupun diabaikan | `AccAccountingEventService` — coba ulang hanya `Gagal`/`Tertahan`, abaikan hanya `Gagal` |
| Jurnal `Rejected` tidak menahan tutup bulan | `AccPeriodClosingService.StatusBelumDisahkan` = `Draft`, `PendingApproval`, `Approved` |
| Penyuntingan draft yang barisnya menyentuh control account sudah ditolak `422`; draft ke akun biasa masih dapat disunting | `AccJournalService.UpdateAsync` baris 363 |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-116` | Decision | **Menghapus draft jurnal hasil kejadian tetap diizinkan, dan kejadiannya otomatis kembali ke `Gagal`.** Menutup OQ-034-1. **(1)** `DELETE /journals/{id}` atas jurnal yang ditunjuk `AccAccountingEvent.JournalId` menghapus jurnal **dan** mengembalikan kejadian `Terjurnal` itu ke `Gagal` dalam satu transaksi; tautan `JournalId` dilepas. **(2)** Kejadian `Gagal` itu kemudian diselesaikan lewat jalan yang sudah ada: **Coba Ulang** — memakai aturan posting yang berlaku saat itu, sehingga aturan yang salah akun dapat dibetulkan lebih dulu — atau **Abaikan** beralasan (`ACC-DEC-092`). **(3)** Karena `Gagal`, kejadian itu menahan tutup bulan (`ACC-DEC-051`, perluasan `ACC-DEC-095`) sampai diselesaikan. **(4)** Jurnal manual tidak terpengaruh. **Contoh:** aturan `PATIENT_PAYMENT` ternyata mengkredit Piutang Pasien Umum padahal seharusnya Pendapatan Rawat Jalan. Petugas membetulkan aturannya, menghapus draft `JU/2031/01/00003`, lalu menekan Coba Ulang pada `EVT-UJI-034A` — draft baru terbit dengan akun yang benar | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif; fakta source di atas |
| `ACC-DEC-117` | Decision | **Penghapusan dicatat otomatis pada riwayat percobaan kejadian; tidak ada isian alasan saat menghapus.** Satu baris `AccAccountingEventAttempt` gagal dengan pesan "Jurnal draft {nomor} dihapus oleh {nama pengguna}." dan waktu penghapusannya. `DELETE /journals/{id}` tetap tanpa body — nol perubahan bentuk API. Alasan tertulis tetap terjamin di ujung jalurnya: bila tidak dicoba ulang, kejadian hanya dapat ditutup lewat Abaikan yang wajib beralasan | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif |
| `ACC-DEC-118` | Decision | **Jurnal hasil kejadian berstatus `Rejected` boleh dihapus dengan akibat yang sama seperti `ACC-DEC-116`.** Pengecualian dari aturan umum "hapus hanya untuk `Draft`", **khusus** jurnal hasil kejadian. Tanpa ini, jurnal hasil kejadian yang ditolak karena salah akun menjadi jalan buntu: tidak dapat disunting (`ACC-DEC-119`) dan tidak dapat dihapus. Jurnal manual `Rejected` tetap tidak dapat dihapus | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif |
| `ACC-DEC-119` | Decision | **Jurnal hasil kejadian tidak dapat disunting sama sekali — akun, nominal, maupun keterangan — baik berstatus `Draft` maupun `Rejected`.** Menutup OQ-034-2. Jurnal hasil kejadian mencerminkan catatan Finance apa adanya. Bila salah: hapus → kejadian `Gagal` → Coba Ulang sesudah aturan posting dibetulkan (`ACC-DEC-116`), atau Finance mengirim kejadian pembalik. Berlaku untuk **semua** akun, bukan hanya control account, sehingga perilakunya seragam dan pengecualian `BE-ACC-P2-034` (pengenalan asal-usul saat diajukan) tidak dapat dibelokkan lewat penyuntingan. Kode status dan bunyi pesan penolakannya ditetapkan pada amandemen `ACC-VALIDATION` | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif; `BE-ACC-P2-034` risiko |
| `ACC-DEC-120` | Decision | **Jurnal hasil kejadian berstatus `Rejected` ikut dihitung sebagai "jurnal belum disahkan" pada daftar periksa periodenya, sampai diselesaikan.** Diselesaikan berarti **diajukan ulang** (menjadi `PendingApproval`) atau **dihapus** (kejadian kembali `Gagal`, `ACC-DEC-118`). Tujuannya: transaksi yang ditolak penyetuju tidak boleh keluar dari buku diam-diam dan lolos tutup bulan. Jurnal **manual** `Rejected` tetap tidak menahan, seperti sekarang (`ACC-DEC-051`). Memperluas arti butir `UNPOSTED_JOURNALS` dan penolakan `409` pada `submit-closing`; bentuk respons tidak berubah | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif; fakta `StatusBelumDisahkan` |
| `ACC-DEC-121` | Decision | **Menghapus jurnal hasil kejadian memakai hak hapus jurnal yang sudah ada di layar Akses Role; tidak ada hak baru.** Akibatnya tetap terkendali karena kejadian kembali `Gagal`, terlihat di Kotak Masuk, dan menahan tutup bulan | Rizki | `approved` | Rizki, 29 September 2026 | Pertanyaan interaktif |

### Acceptance criteria yang sudah dapat diuji — pass ini

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| A1 | Hapus draft hasil kejadian `JU/…` | `200`; kejadian sumbernya kini `Gagal`, `JournalId` kosong, riwayat percobaan bertambah satu baris "Jurnal draft JU/… dihapus oleh …" | `116`, `117` |
| A2 | Coba Ulang kejadian dari A1 sesudah aturan posting dibetulkan | Draft baru terbit dengan akun aturan yang baru; kejadian kembali `Terjurnal` | `116` |
| A3 | Daftar periksa periode kejadian dari A1 sebelum Coba Ulang | `FAILED_EVENTS` bertambah satu dan menahan | `116` |
| A4 | Hapus jurnal hasil kejadian berstatus `Rejected` | Diterima; kejadian kembali `Gagal` | `118` |
| A5 | Hapus jurnal **manual** berstatus `Rejected` | Tetap ditolak seperti sekarang | `118` |
| A6 | Sunting jurnal hasil kejadian — ubah keterangan saja, atau ubah nominal baris non-control | Ditolak | `119` |
| A7 | Sunting jurnal manual `Draft` ke akun biasa | Tetap diterima seperti sekarang | `119` |
| A8 | Penyetuju menolak jurnal hasil kejadian, lalu daftar periksa periodenya dibuka | `UNPOSTED_JOURNALS` menghitung jurnal itu; `submit-closing` ditolak `409` | `120` |
| A9 | Jurnal manual ditolak, lalu daftar periksa dibuka | Tidak dihitung, seperti sekarang | `120` |
| A10 | Pengguna tanpa hak hapus jurnal mencoba menghapus draft hasil kejadian | `403`, seperti jurnal lain | `121` |

### Yang dibutuhkan sesudah pass ini

| Hal | Jalur |
|---|---|
| `ACC-STATE`: transisi baru kejadian `Terjurnal` → `Gagal` saat jurnalnya dihapus | `design-business-module` (amandemen kecil) |
| `ACC-VALIDATION`: penolakan sunting jurnal hasil kejadian (kode + pesan); pengecualian hapus `Rejected` untuk jurnal hasil kejadian; perluasan butir `UNPOSTED_JOURNALS` | `design-business-module` (amandemen kecil) |
| Layar Rincian Jurnal: tombol Ubah tidak ditawarkan untuk jurnal hasil kejadian; tombol Hapus tersedia untuk jurnal hasil kejadian `Rejected`; keterangan akibat penghapusan | `design-business-module` → `03-frontend-architecture.md`; rupa tombolnya `DEV_DISCRETION` |
| Kartu task backend + frontend berpasangan | `plan-module-delivery` |

## Keputusan pelaku sistem, penjadwal jurnal berulang, dan shift kasir — Amendment pass 30 September 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — langkah B1 dan B2 menuju "100% finish", sesudah audit kesiapan 29 September 2026 |
| Pemicu | [`testing/readiness-report-2026-09-29.md`](testing/readiness-report-2026-09-29.md): G-03 / T-4 (konfigurasi runtime `Accounting` tidak ada) dan G-13 / DoD Phase 2 butir 1 (`FR-P2-038` hanya punya tempat di daftar periksa) |
| Di dalam scope | **B1** — siapa pelaku sistem untuk dua penjadwal Accounting (`Accounting:AccountingEventScheduler`, `Accounting:RecurringJournalScheduler`), dan apakah penjadwal jurnal berulang dinyalakan. **B2** — nasib `FR-P2-038` / `ACC-DEC-065` di Phase 2 |
| Di luar scope | Cara membuat akun pengguna dan mencentang hak di Akses Role (admin sistem / Security); cara mengisi pengaturan per lingkungan deploy (Platform); kode penanda shift tertutup dan kapan shift dianggap tertutup (Finance / Yasmin — `evidence/14` pertanyaan 7.4); penjadwal modul HR dan Health Services yang juga belum berpelaku (pemilik modul masing-masing) |
| Batas scope dikonfirmasi | Rizki, 30 September 2026, pertanyaan interaktif |
| Bentuk blueprint | Tetap `SINGLE` — tidak ada kemampuan baru |
| Source | `rizkiG` `a3f2514a`; `RizkiV2` `2c2190858` |
| Capability map | `01-existing-capability-map.md` berpotensi basi; fakta di bawah dibaca langsung dari source hari ini |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |

### Fakta source yang menjadi dasar

| Fakta | Bukti |
|---|---|
| `appsettings.json` dan `appsettings.Development.json` tidak punya bagian `Accounting`, sehingga bawaan kode yang berlaku | `Program.cs` baris 726–732; `AccAccountingEventSchedulerOptions`, `AccRecurringJournalSchedulerOptions` |
| Penjadwal kejadian: `Enabled` bawaan `true`, jeda 120 detik, periksa tiap 30 detik; `SystemActorUserId` kosong → pelaku coba ulang otomatis dan pengesahan Langsung Disahkan tercatat `Guid.Empty` | `AccAccountingEventSchedulerOptions` |
| Penjadwal jurnal berulang: `Enabled` bawaan `false`, jalan harian 02.00 `Asia/Jakarta`; `SystemActorUserId` kosong → draft terbit atas nama `Guid.Empty` | `AccRecurringJournalSchedulerOptions` |
| Kedua penjadwal hanya berjalan pada proses yang menjalankan pekerjaan latar (`runBackgroundJobs`); pada produksi Blue-Green hanya kontainer Worker | `Program.cs` baris 905–918 |
| Penjadwal modul lain (HR Absensi, Cuti, Health Services) juga menyimpan `SystemActorUserId` kosong — belum ada preseden akun sistem di proyek ini | `appsettings.json` lima bagian `SystemActorUserId: null` |
| SuperAdmin dibuat seeder per database dengan Id acak; Id tidak tetap antar-lingkungan | `Seeders/SuperAdminSeeder.cs`; `SeedSuperAdmin` tanpa `Id` |
| Aturan empat mata menolak penyetujuan jurnal oleh pembuatnya (`403` "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri.") | Uji `BE-ACC-P2-034` S5, 29 September 2026 |
| Butir `OPEN_CASH_SHIFTS` selalu "Belum dapat diperiksa: kejadian CASH_SHIFT_CLOSED belum mengalir." dan tidak menahan pengajuan | `AccPeriodClosingService` baris 145–150 |
| `ACC-DEC-065` hanya memeriksa **keberadaan** kejadian shift tertutup; untuk tahu shift mana yang **belum** ditutup, Accounting perlu tahu shift mana yang dibuka — belum dirancang | `ACC-DEC-065`; `evidence/14` bagian 4.1 dan pertanyaan 7.4 |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-122` | Decision | **Pekerjaan yang dijalankan sistem sendiri dicatat atas nama satu pengguna khusus "Sistem Akuntansi", bukan SuperAdmin dan bukan kosong.** Menutup sisi keputusan G-03. **(1)** Di setiap lingkungan (dev, UAT, produksi) admin membuat satu pengguna khusus untuk Accounting; ia tidak dipakai login dan tidak diberi hak apa pun di Akses Role. **(2)** Id pengguna itu diisi pada `Accounting:AccountingEventScheduler:SystemActorUserId` **dan** `Accounting:RecurringJournalScheduler:SystemActorUserId`. Karena Id berbeda di tiap database, nilainya diisi per lingkungan. **(3)** Akibat yang dikehendaki: riwayat jurnal menulis "Sistem Akuntansi" sebagai pembuat draft jurnal berulang dan sebagai pengesah jurnal Langsung Disahkan hasil coba ulang otomatis; aturan empat mata tetap berlaku, sehingga setiap pengguna berhak dapat mengajukan dan menyetujui draft buatan sistem. **Alasan menolak SuperAdmin:** pekerjaan sistem akan tercatat seolah dikerjakan orang, dan SuperAdmin tidak dapat menyetujui draft buatan penjadwal. **Contoh:** draft jurnal berulang `JU/2026/11/00021` terbit 29 November 2026 pukul 02.00 dengan pembuat "Sistem Akuntansi"; Dewi mengajukan, Budi menyetujui | Rizki | `approved` | Rizki, 30 September 2026 | Pertanyaan interaktif; fakta source di atas |
| `ACC-DEC-123` | Decision | **Penjadwal jurnal berulang dinyalakan di server bersama (dev/staging tempat UAT) dan di produksi; mesin pengembang lokal boleh tetap mati.** Memenuhi `FR-P2-019` / `ACC-DEC-050` — template aktif menerbitkan draft pada tanggalnya tanpa menunggu tombol. **(1)** `Accounting:RecurringJournalScheduler:Enabled = true` pada lingkungan tersebut; jam jalan tetap bawaan 02.00 `Asia/Jakarta`. **(2)** **Syarat urutan:** pelaku sistem `ACC-DEC-122` sudah terisi sebelum penjadwal dinyalakan, supaya tidak ada draft yang terbit atas nama kosong. **(3)** Draft yang terbit ikut dihitung jurnal belum disahkan dan menahan tutup bulan sampai diajukan dan disetujui — perilaku yang dikehendaki, bukan efek samping. **(4)** Penjadwal kejadian (`AccountingEventScheduler`) tetap nyala seperti bawaannya. **Contoh:** template "Sewa Gedung" jatuh tempo tiap tanggal 1; pada 1 Desember 2026 pukul 02.00 draft `JU/2026/12/00001` terbit atas nama Sistem Akuntansi, dan daftar periksa Desember menghitungnya sampai disahkan | Rizki | `approved` | Rizki, 30 September 2026 | Pertanyaan interaktif; `AccRecurringJournalSchedulerOptions` |
| `ACC-DEC-124` | Decision | **`FR-P2-038` (shift kasir belum ditutup menahan tutup bulan) dikeluarkan dari Definition of Done Phase 2 dan dijadikan syarat gerbang cutover G6.** `ACC-DEC-065` tetap berlaku isinya; yang berubah hanya **kapan** ia wajib ditegakkan. **(1)** Phase 2 dinilai tanpa `FR-P2-038`: DoD butir 1 menjadi 43 FR. **(2)** Gerbang G6 (`ACC-XMOD` bagian 13, `ACC-DEC-090`) bertambah syarat: penegakan shift kasir sudah dirancang, dibangun, dan diuji **sebelum** Finance mulai mengirim kejadian sungguhan. **(3)** Sampai itu, butir `OPEN_CASH_SHIFTS` tetap tampil "belum dapat diperiksa" dan tidak menahan — aman karena sebelum cutover tidak ada kas yang masuk buku lewat kejadian. **(4)** Rancangan penegakannya menunggu jawaban Finance atas `evidence/14` pertanyaan 7.4 dan OQ-124-1. **Alasan:** penegakannya sepenuhnya bergantung pada kejadian dari Finance, sedangkan risikonya — bulan tertutup dengan kas yang belum lengkap — baru ada sesudah cutover. **Alasan menolak "tunda tanpa syarat":** cutover dapat berjalan tanpa penahan shift. **Contoh:** Accounting menutup Oktober 2026 sebelum cutover; butir shift tampil "belum dapat diperiksa" dan tidak menahan. Cutover tidak boleh dimulai selama G6 belum memuat penegakan ini | Rizki | `approved` | Rizki, 30 September 2026 | Pertanyaan interaktif; `AccPeriodClosingService` baris 145–150 dan `SubmitClosingAsync` |

### Open question baru

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| OQ-124-1 | Bagaimana Accounting mengetahui shift kasir mana yang **dibuka**, supaya dapat menyatakan shift yang belum ditutup? `ACC-DEC-065` hanya memeriksa keberadaan kejadian shift tertutup. Kemungkinannya: Finance juga mengirim kejadian shift dibuka, atau kejadian penanda shift tertutup membawa daftar shift per hari. Diputuskan bersama Finance | Rizki + Yasmin | `LATER SLICE` — rancangan penegakan shift sebelum cutover (G6); tidak memblokir Phase 2 |

### Acceptance criteria yang sudah dapat diuji — pass ini

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| B1 | Template jurnal berulang jatuh tempo di server bersama | Pukul 02.00 WIB draft terbit sendiri; pembuatnya "Sistem Akuntansi" | `122`, `123` |
| B2 | Kejadian `Diterima` dengan aturan Langsung Disahkan dicoba ulang otomatis oleh penjadwal | Jurnal `Posted`; pengesahnya "Sistem Akuntansi", bukan kosong | `122` |
| B3 | Petugas mengajukan lalu penyetuju menyetujui draft buatan sistem | Diterima; aturan empat mata tidak menolak karena pembuatnya bukan mereka | `122` |
| B4 | Pengguna "Sistem Akuntansi" diperiksa di Akses Role | Tidak punya hak apa pun | `122` |
| B5 | Mesin pengembang lokal tanpa pengaturan penjadwal jurnal berulang | Tidak ada draft yang terbit sendiri | `123` |
| B6 | Daftar periksa dibuka sebelum cutover | Butir shift kasir "belum dapat diperiksa" dan tidak menahan pengajuan | `124` |
| B7 | DoD Phase 2 dinilai ulang | Butir 1 dihitung 43 FR tanpa `FR-P2-038`; gerbang G6 memuat syarat penegakan shift | `124` |

### Yang dibutuhkan sesudah pass ini

| Hal | Jalur |
|---|---|
| Nilai konfigurasi di server bersama dan produksi: `Accounting:RecurringJournalScheduler:Enabled = true` dan kedua `SystemActorUserId` berisi Id pengguna "Sistem Akuntansi" | **Langkah operasional, tanpa perubahan kode** — kunci dan pengikatannya sudah ada (`Program.cs` baris 726–732). Diisi Platform per lingkungan, misalnya lewat variabel lingkungan `Accounting__RecurringJournalScheduler__Enabled`, `Accounting__RecurringJournalScheduler__SystemActorUserId`, `Accounting__AccountingEventScheduler__SystemActorUserId`. Urutannya: pengguna dibuat → Id diisi → penjadwal dinyalakan |
| Pengguna "Sistem Akuntansi" di setiap lingkungan, tanpa hak | Admin sistem — langkah operasional, dicatat pada serah terima |
| Amandemen `04-prd-to-mvp.md` bagian 27 butir 1; status `FR-P2-038` di PRD dan traceability; syarat G6 di `ACC-XMOD` bagian 13 | ~~`design-business-module` (amandemen kecil)~~ **Selesai, approved Rizki 30 September 2026 (`GATE-DESAIN-0930`)** |

## Jawaban atas surat Finance 15, 16, dan 21 — Amendment pass 1 Oktober 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — menjawab `finance-management/evidence/15` (28 September 2026, bagian 7), `16` (28 September 2026), dan `21` (30 September 2026) |
| Pemicu | Balasan Finance atas `evidence/14` dan `evidence/15` Accounting |
| Di dalam scope | Jawaban Accounting: ratifikasi empat kode baru, pemicu penanda shift, potongan piutang jenis "lain-lain", refund `REFERRED_OUTPATIENT_ADMIN`, perluasan `SETTLEMENT`, nilai nol untuk kode penanda, dan kas kasir per shift atau per kuitansi |
| Di luar scope | Cara Finance membangun pengirim, snapshot saldo, dan validasinya (modul Finance); kapan Billing membalik pendapatan administrasi dan gap pembalikan tender deposit (modul Billing); akun persis di bagan akun dan isi aturan posting (pemilik proses akuntansi, gerbang G2) |
| Batas scope dikonfirmasi | Rizki, 1 Oktober 2026, pertanyaan interaktif |
| Hasil yang dikehendaki | Dokumen saja — keputusan, surat balasan, katalog kode. **Tanpa kartu kode baru** (arahan Rizki 30 September 2026) |
| Bentuk blueprint | Tetap `SINGLE` |
| Source | `rizkiG` `5c6632d2`; `RizkiV2` `5ec2b3b8c` |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Finance menyanggupi keempat butir `evidence/15` Accounting: saldo tiap periode termasuk `0.00`, nilai menurut saldo normal, tanggal akhir periode dengan snapshot tanggal 1 pukul 00.05 WIB, dan `AccountingEventId` sebagai rujukan tetap | `finance-management/evidence/21` bagian 2; `FIN-DEC-090`..`093` |
| Finance menerima seluruh ratifikasi `evidence/14`, memakai nama usulan Accounting untuk enam kode pecahan, dan mengusulkan empat kode baru | `finance-management/evidence/15` bagian 2 dan 5; `FIN-DEC-063`..`076` |
| Shift kasir yang kasnya pas berhenti di `CLOSED` dan tidak pernah mencapai `REVIEWED` | `finance-management/evidence/15` bagian 6.1 |
| Kotak masuk menolak `400` kejadian bukan-saldo bernilai nol atau negatif. Jalur pesan saldo **sudah aktif** sejak `BE-ACC-P2-028`, tetapi menuntut rincian `SubledgerBalance` (periode dan akun control) — keterangan "ditolak `409`" pada surat Finance 16 sudah usang | `AccAccountingEventService`; laporan `BE-ACC-P2-028` |
| Kode Finance menyiapkan `PENERIMAAN-KASIR` **per kuitansi** (`SourceTransactionId` = nomor kuitansi), bukan per shift seperti `ACC-DEC-062` | `FinanceManagement/Collection/Services/FinanceReceiptService.cs` baris 129 |
| Pesan saldo menunjuk **kode akun** (`ControlAccountCode`), satu pesan per control account; Finance berencana empat baris per kelompok | `ACC-XMOD` bagian 8; `finance-management/evidence/21` bagian 3.2 |
| Pengirim Finance ke Accounting belum hidup | `finance-management/evidence/15` bagian 10 |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-125` | Decision | **Dua kode kejadian baru usulan Finance diratifikasi: `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` dan `PPN-MASUKAN-RETUR-PEMBELIAN`.** **(1)** `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` — debit Piutang, kredit Uang Muka Pasien; cermin `PEMAKAIAN-UANG-MUKA-DEPOSIT` (`ACC-DEC-098`). Menjawab pertanyaan 7.1 `evidence/14`: pembatalan tender uang muka yang sudah terpakai dikirim sebagai **dua** kejadian, sehingga Uang Muka Pasien kembali nol dan tidak ada lawan jurnal kode lama yang berubah. **(2)** `PPN-MASUKAN-RETUR-PEMBELIAN` — debit Piutang Retur Supplier, kredit akun yang sama dengan debit `PPN-MASUKAN-PEMBELIAN`; memenuhi syarat `ACC-DEC-105` butir 2. **(3)** Ratifikasi bukan aturan posting: akun persisnya ditetapkan di G2, dan kejadiannya tersimpan Tertahan sampai aturan posting ada. **(4)** Kredit retur tidak pernah dicairkan tunai (`FIN-DEC-069`), sehingga tidak ada kode debit Kas / kredit Piutang Retur Supplier. **Contoh:** uang muka Rp 20.000.000 terpakai melunasi tagihan, lalu tendernya dibatalkan: `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` Rp 20.000.000 (debit Piutang, kredit Uang Muka Pasien) dan `PEMBALIKAN-PENERIMAAN-UANG-MUKA` Rp 20.000.000 (debit Uang Muka Pasien, kredit Kas); bersihnya debit Piutang, kredit Kas. Retur obat pokok Rp 1.000.000 + PPN Rp 110.000: `RETUR-PEMBELIAN` Rp 1.000.000 dan `PPN-MASUKAN-RETUR-PEMBELIAN` Rp 110.000 | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/15` bagian 4.1, 4.3, dan 5; `FIN-DEC-068`, `069` |
| `ACC-DEC-126` | Decision | **Shift kasir dianggap tertutup final pada dua keadaan: `CLOSED` (kas fisik pas) dan `REVIEWED` (selisih sudah disahkan).** Mengoreksi `evidence/14` bagian 4.1 yang menulis "saat `REVIEWED`", dan memperjelas `ACC-DEC-065` serta `ACC-DEC-101` tanpa mengubah maksudnya. **(1)** Finance menerbitkan penanda shift tertutup pada kedua keadaan itu (`FIN-DEC-072`). **(2)** `CLOSED_WITH_VARIANCE` dan `PERLU_TINDAK_LANJUT` **tidak** tertutup final dan tetap menahan tutup bulan: selisihnya belum disahkan, sehingga kejadian selisih kasnya belum terbit. **(3)** Shift tertutup yang dibuka kembali dinyatakan lewat penanda pembalik, dan kembali menahan. **Alasan:** shift yang kasnya pas tidak pernah mencapai `REVIEWED`; dengan pemicu lama, justru shift yang tidak bermasalah yang menahan tutup bulan selamanya. **Contoh:** shift pagi 30 November ditutup dengan kas pas → `CLOSED` → penanda terbit. Shift malamnya kurang Rp 30.000 → `CLOSED_WITH_VARIANCE` → tidak ada penanda sampai selisihnya disahkan menjadi `REVIEWED` | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/15` bagian 6.1; `FIN-DEC-072` |
| `ACC-DEC-127` | Decision | **Dua kode penanda `PENUTUPAN-SHIFT-KASIR` dan `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` diterima nama dan pemicunya; bentuknya mengikuti pilihan A surat Finance 16, dan dikerjakan sebagai bagian gerbang G6 — bukan sekarang.** **(1)** Keduanya penanda status: tanpa lawan jurnal, tanpa aturan posting, `Amount` nol, `SourceTransactionId` nomor shift; pemicunya `ACC-DEC-126`. **(2)** Kotak masuk kelak menerima `Amount = 0` **hanya** untuk daftar tertutup kode penanda yang bernama; seluruh kode lain tetap ditolak `400` seperti sekarang. Pilihan B (jalur pesan saldo) ditolak: jalur itu menuntut periode dan kode akun control, yang tidak dimiliki penanda shift. **(3)** Perubahan kotak masuk itu **tidak dikerjakan sekarang** dan tidak membuka kartu; ia bagian penegakan shift kasir yang menjadi syarat cutover G6 (`ACC-DEC-124`). **(4)** Sampai itu, pengirim kedua kode di Finance tetap tidak diaktifkan; baris kotak keluarnya boleh terus ditulis dan dikirim berurutan saat G6 dibuka. **(5)** Penanda pembalik menjawab shift yang dibuka kembali, tetapi belum menjawab shift yang **belum pernah** ditutup — OQ-124-1 tetap terbuka. **Contoh:** hari ini `PENUTUPAN-SHIFT-KASIR` bernilai `0` yang terkirim ditolak `400` "Nilai kejadian harus lebih besar dari nol."; sesudah G6, pesan yang sama diterima tanpa jurnal, sedangkan `PENERIMAAN-KASIR` bernilai `0` tetap ditolak | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/16`; `FIN-DEC-075` |
| `ACC-DEC-128` | Decision | **Potongan piutang non-tunai cukup dua jenis — PPh 23 dan biaya administrasi bank; tidak ada kode untuk jenis "lain-lain".** Menjawab `finance-management/evidence/15` bagian 7 butir 3. Finance tetap menolak jenis "lain-lain" di validasinya, dan petugas diarahkan memakai salah satu dari dua jenis yang ada atau menghubungi bagian akuntansi. Bila kelak ada kasus nyata, Finance mengusulkan kode **bernama** dengan satu akun debit yang jelas, seperti dua kode yang sudah ada (`ACC-DEC-104`). **Alasan:** satu kode "lain-lain" berarti satu akun debit menampung potongan yang jenisnya berbeda-beda, dan sebabnya tidak dapat ditelusuri saat diperiksa. **Contoh:** penjamin membayar Rp 9.700.000 untuk piutang Rp 10.000.000 dengan PPh 23 Rp 230.000 dan biaya bank Rp 25.000; sisa Rp 45.000 yang tidak berjenis **tidak** dicatat sebagai potongan — piutangnya tetap terbuka Rp 45.000 sampai sebabnya diketahui | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/15` bagian 2 dan 7; `FIN-DEC-065` |
| `ACC-DEC-129` | Decision | **Akun debit refund `REFERRED_OUTPATIENT_ADMIN` belum ditetapkan; perlakuan sementara Finance diterima, dan keputusannya menjadi syarat gerbang G6.** Menjawab `finance-management/evidence/15` bagian 4.6 dan 7 butir 4; melanjutkan `ACC-DEC-102`. **(1)** Sampai diputuskan, Finance mencatat pengembalian tunai atas kredit jenis ini sebagai kegagalan sinkronisasi yang terlihat dan menerbitkan **nol** kejadian; Finance **tidak** memakai `PENGEMBALIAN-UANG-MUKA`, karena tidak pernah ada uang muka yang diakui untuk kredit itu. **(2)** Akun debitnya diputuskan bersama Rizki, owner Billing, dan pemilik proses akuntansi, karena bergantung pada apakah Billing membalik pendapatan administrasi rawat jalan saat kreditnya lahir. **(3)** Cutover tidak dimulai sebelum butir ini diputuskan: sesudah cutover, kas yang keluar tanpa kejadian menjadi selisih rekonsiliasi Kas Kasir dan menahan tutup bulan (`ACC-DEC-076`). **Alasan menolak menetapkan sekarang:** kedua tebakan — membalik pendapatan, atau mendebit kewajiban — dapat menghasilkan jurnal seimbang tetapi keliru. **Contoh:** kasir mengembalikan Rp 150.000 biaya administrasi; Finance menampilkan baris gagal beserta sebabnya, Accounting tidak menerima apa pun | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/15` bagian 4.6 |
| `ACC-DEC-130` | Decision | **Kredit bertipe `SETTLEMENT` masuk cakupan `PENGAKUAN-KELEBIHAN-BAYAR` dan `PENGEMBALIAN-UANG-MUKA`; tidak ada kode baru.** Menyetujui `FIN-DEC-074` dan menutup sisi `SETTLEMENT` dari `ACC-DEC-102`. `SETTLEMENT` lahir ketika uang yang benar-benar diterima melebihi tagihan yang dapat dilunasi — ekonominya sama dengan kelebihan bayar dari pembayaran yang mengkredit Piutang. Tiga syarat `ACC-DEC-100` tetap berlaku seluruhnya, termasuk larangan terbit bila pembayaran asalnya `PENERIMAAN-UANG-MUKA`. **Contoh:** pasien membayar Rp 500.000 untuk tagihan yang dapat dilunasi Rp 450.000: `PENGAKUAN-KELEBIHAN-BAYAR` Rp 50.000 (debit Piutang, kredit Uang Muka Pasien); bila dikembalikan tunai, `PENGEMBALIAN-UANG-MUKA` Rp 50.000 (debit Uang Muka Pasien, kredit Kas) | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `finance-management/evidence/15` bagian 4.2 dan 4.6; `FIN-DEC-067`, `074` |
| `ACC-DEC-131` | Decision | **Soal kas kasir per shift atau per kuitansi ditanyakan dulu kepada Finance; `ACC-DEC-062` belum diubah.** `ACC-DEC-062` menetapkan satu kejadian kas per shift, sedangkan kode Finance menyiapkan `PENERIMAAN-KASIR` per kuitansi. Karena `ACC-DEC-062` ikut disetujui owner Billing dan belum ada kejadian yang mengalir, keputusan itu tidak diubah sepihak: surat balasan menyampaikan temuannya dan menanyakan apakah bentuk per kuitansi disengaja. Diputuskan bersama sebelum pengirim Finance dinyalakan (gerbang G4) — lihat OQ-131-1. **Contoh:** 300 pembayaran dalam tiga shift berarti 3 jurnal menurut `ACC-DEC-062`, atau 300 jurnal menurut kode Finance; bila aturan postingnya Buat Draft, 300 draft sehari harus diajukan dan disetujui satu per satu | Rizki | `approved` | Rizki, 1 Oktober 2026 | Pertanyaan interaktif; `FinanceReceiptService.cs` baris 129 |

### Open question baru — seluruhnya untuk Finance, dibawa surat balasan

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| OQ-131-1 | Apakah `PENERIMAAN-KASIR` per kuitansi itu disengaja, atau akan diringkas per shift sesuai `ACC-DEC-062`? | Yasmin + Rizki + owner Billing | `LATER SLICE` — sebelum pengirim Finance dinyalakan (G4) |
| OQ-131-2 | Finance berencana empat baris saldo per kelompok. Pesan saldo menunjuk **kode akun**, dan `ACC-DEC-108` meminta saldo untuk **setiap** akun bertanda control account. Sanggupkah Finance mengirim per akun bila bagan akun sah menandai lebih dari empat akun — misalnya piutang pribadi, piutang penjamin, dan beberapa akun utang supplier? Bagaimana dengan utang honor dokter, yang tidak ada di daftar snapshot Finance? | Yasmin; daftar akunnya dari pemilik proses akuntansi (G2) | `LATER SLICE` — G2 dan G4 |
| OQ-131-3 | Finance kini menolak saldo negatif tanpa pengecualian, sedangkan kontrak mengizinkan negatif untuk akun yang saldonya sedang tidak wajar (`ACC-DEC-109`). Bila itu terjadi, bagaimana Finance melaporkannya? Tanpa saldo, periode tertahan | Yasmin | `LATER SLICE` — G4 |
| OQ-131-4 | Snapshot tanggal 1 pukul 00.05 hanya menghitung shift yang sudah tertutup. Sesudah shift yang masih terbuka ditutup, apakah Finance menyatakan ulang saldo Kas Kasir dengan `SourceVersion` lebih tinggi secara otomatis? | Yasmin | `LATER SLICE` — G4 |

OQ-124-1 (bagaimana Accounting mengetahui shift yang dibuka) **tetap terbuka** dan ikut dibawa surat
balasan: penanda pembalik hanya menjawab shift yang dibuka kembali.

### Acceptance criteria yang sudah dapat diuji — pass ini

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| C1 | Jenis kejadian `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` dan `PPN-MASUKAN-RETUR-PEMBELIAN` didaftarkan beserta aturan postingnya, lalu kejadiannya dikirim | Terjurnal dengan lawan jurnal `ACC-DEC-125` | `125` |
| C2 | Kedua kejadian itu dikirim sebelum aturan postingnya ada | Tertahan, tidak ditolak | `125` |
| C3 | `PENUTUPAN-SHIFT-KASIR` bernilai `0` dikirim hari ini | `400` "Nilai kejadian harus lebih besar dari nol." — perilaku sekarang, tidak diubah sampai G6 | `127` |
| C4 | Katalog `ACC-XMOD` bagian 3a dibaca | Memuat dua kode jurnal baru sebagai diratifikasi, dan dua kode penanda sebagai "nama disepakati, aktif di G6" | `125`, `127` |
| C5 | Gerbang G6 dibaca | Memuat keputusan akun debit refund `REFERRED_OUTPATIENT_ADMIN` sebagai syarat | `129` |

### Yang dibutuhkan sesudah pass ini

| Hal | Jalur |
|---|---|
| Surat balasan kepada Finance | `evidence/16-balasan-accounting-atas-surat-finance-15-16-21.md` — dokumen, dikirim Rizki |
| Katalog `ACC-XMOD` bagian 3a dan gerbang G6 bagian 13 | **Selesai 1 Oktober 2026** — `ACC-XMOD-0.6`, menuliskan keputusan di atas (preseden `ACC-DEC-074`) |
| Pendaftaran jenis kejadian dan aturan posting untuk kode yang diratifikasi | Langkah data di layar Jenis Kejadian dan Aturan Posting, sesudah bagan akun sah (G2). **Tanpa perubahan kode** |
| Penerimaan `Amount = 0` untuk kode penanda | Bagian penegakan shift kasir — syarat G6 (`ACC-DEC-124`, `127`). **Tidak dibuka sekarang** |

## Jawaban atas surat Finance 22 dan permintaan kode sewa — Amendment pass 5 Oktober 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — menjawab `finance-management/evidence/22-balasan-finance-atas-lima-pertanyaan-accounting.md` (1 Oktober 2026, bagian 10, butir 22.1 sampai 22.3) dan `evidence/17-permintaan-ratifikasi-kode-sewa-dari-finance.md` (1 Oktober 2026, `FIN-OQ-044(b)`) |
| Pemicu | Balasan Finance atas `evidence/16` Accounting, dan permintaan Finance atas kode kejadian piutang sewa. Keduanya masuk lewat commit `0e256765` |
| Di dalam scope | Kas kasir per shift atau per kuitansi, kode penanda pembukaan shift, konvensi tanggal WIB, daftar periksa cutover untuk saldo subledger periode pertama, serta kode, akun control, perlakuan penghapusan, pajak, dan rekening koran untuk piutang sewa |
| Di luar scope | Cara Finance membangun pengirim, snapshot, dan pemetaan akunnya (modul Finance); akun persis di bagan akun dan isi aturan posting (pemilik proses akuntansi, gerbang G2); ketetapan pajak (PIC Pajak RS); rancangan rinci penegakan shift kasir (gerbang G6) |
| Batas scope dikonfirmasi | Rizki, 5 Oktober 2026, keputusan tertulis sesudah review kedua surat. Tanpa wawancara ulang, atas arahan Rizki |
| Hasil yang dikehendaki | Dokumen saja — keputusan dan surat balasan. **Tanpa perubahan source dan tanpa kartu kode baru** (arahan Rizki 5 Oktober 2026) |
| Bentuk blueprint | Tetap `SINGLE` |
| Source | `rizkiG` `d006f603`; `RizkiV2` `57b1d360f` |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Finance menjawab kelima pertanyaan `evidence/16`: per kuitansi dengan lima ruas dimensi, saldo per akun control termasuk utang jasa medis, saldo negatif diterima, pernyataan ulang otomatis hanya untuk akun yang nilainya berubah, dan kode penanda pembukaan shift | `finance-management/evidence/22` bagian 2; `FIN-DEC-111`..`115`, `121`, `122` |
| Finance menyatakan G4 **bersyarat**: worker pengiriman, penjadwal snapshot, dan pemicu penanda shift baru dibangun dan dalam keadaan mati, padahal surat 15 dan 21 menyatakannya siap | `finance-management/evidence/22` bagian 4.2; `FIN-DEC-118` |
| Satu kejadian menghasilkan satu jurnal. Aturan posting dipilih menurut badan hukum dan jenis kejadian, dan setiap barisnya memetakan satu komponen ke **satu akun tetap**. Ruas di luar dua belas bidang hanya tersimpan di pesan asli dan tidak dibaca saat menyusun jurnal | `AccAccountingEventService.cs` baris 555–606; `AccPostingRuleLine.cs` baris 48–56 |
| Kelima ruas dimensi diterima kotak masuk lewat `AdditionalFields`; tidak satu pun tertangkap penyaring identitas pasien | `AccountingEventDtos.cs` baris 37–38; `AccAccountingEventService.cs` baris 66–70 dan 1314–1320 |
| Finance mencatat kas shift ke buku mutasinya dengan **tanggal pembukaan shift**, sedangkan kejadian per kuitansi bertanggal **kuitansi** | `FinanceBillingIntakeService.cs` baris 1141; `FinanceReceiptService.cs` baris 138 |
| Kunci anti-ganda kedua memuat `EventTypeCode` dan `SourceVersion`. Versi baru sebuah kejadian transaksi diproses sebagai kejadian tersendiri dan menghasilkan jurnalnya sendiri; hanya pesan saldo yang membandingkan versi | `AccAccountingEventConfiguration.cs` baris 126; `AccAccountingEventService.cs` baris 549–606 dan 1184–1190 |
| Rincian komponen bernilai nol diterima dan baris jurnal bernilai nol dilewati; kejadian bukan-saldo bernilai nol atau negatif ditolak `400` | `AccAccountingEventService.cs` baris 1340–1349, 1149, dan 1381 |
| `SourceTransactionId` pesan saldo Finance unik per akun (`SUBLEDGER-{periode}-{kode akun}`), sehingga pernyataan ulang per akun tidak tertelan deteksi kiriman ulang | `FinanceSubledgerSnapshotService.cs` baris 181 |
| Snapshot kelompok PIUTANG dihitung hanya dari buku mutasi piutang pasien; piutang sewa tersimpan di entitas terpisah | `FinanceSubledgerBalanceCalculator.cs` baris 103–107; `FIN-DEC-101` |
| Yang ditagih Finance adalah **sewa lahan** parkir (area basement, outdoor, karyawan) dan sewa unit tenant, dicatat manual per periode bulanan atau tahunan tanpa master kontrak. Penghapusannya tanpa jenjang persetujuan, dan pelunasannya tidak lewat kas harian | `finance-management/00-interview-decisions.md` bagian piutang sewa; `FIN-DEC-099`..`103`, `109` |
| Accounting tidak punya pencocokan rekening koran, baik di source maupun di PRD; Finance juga tidak memelihara saldo rekening bank | `Areas/Corporate/AccountingManagement/`; `04-prd-to-mvp.md`; `FIN-DEC-137` |
| `FIN-INTEGRATION-1.7`, tempat kelima ruas dan kode penanda baru ditulis, masih berstatus `draft` | `finance-management/contracts/integration-contract.md` bagian 5.12 |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-132` | Decision | **Kas kasir tetap diringkas per shift (`ACC-DEC-062`) dan dipisah per metode bayar; usulan per kuitansi (`FIN-DEC-111`) tidak disetujui apa adanya.** Menjawab `finance-management/evidence/22` butir 22.1 (`FIN-OQ-045`) dan menutup OQ-131-1. **(1) Posisi utama:** satu kejadian penerimaan per shift **untuk tiap metode bayar**, dengan `SourceTransactionId` = Id shift dan `AccountingDate` = tanggal pembukaan shift dalam WIB. Itu tanggal yang sama yang dipakai Finance untuk mutasi kas shift, sehingga buku besar dan subledger Kas Kasir selalu jatuh di periode yang sama. Kejadian tunai dan non-tunai dari shift yang sama tidak bertabrakan karena kunci anti-ganda memuat `EventTypeCode`. Butir ini memperjelas `ACC-DEC-062` butir 1, bukan mengubahnya. **(2) Pemisahan per metode bayar wajib pada bentuk mana pun**, karena mesin aturan posting tidak membaca isi pesan: satu kejadian menjadi satu jurnal, aturan dipilih menurut jenis kejadian, dan tiap baris aturan menunjuk satu akun tetap. `PaymentMethodCode` hanya tersimpan di pesan asli. Tanpa pemisahan, penerimaan transfer terdebit ke Kas Kasir, sedangkan subledger Kas Kasir Finance hanya menghitung kas fisik — rekonsiliasi berselisih dan tutup bulan tertahan (`ACC-DEC-076`, `113`). Prinsip ini berlaku untuk setiap kode yang membawa `PaymentMethodCode`: pembalik penerimaan kasir, `PENERIMAAN-PIUTANG`, dan `PEMBAYARAN-HUTANG-SUPPLIER`. Pola nama yang diusulkan berakhiran `-TUNAI` dan `-NONTUNAI`; daftar finalnya diusulkan Finance lalu diratifikasi (OQ-132-1). **(3) Posisi cadangan:** bila Finance dan Billing punya kebutuhan operasional mendesak untuk per kuitansi, Accounting menerimanya dengan dua syarat: (a) kode terpisah per metode bayar seperti butir 2; (b) `AccountingDate` setiap kuitansi = tanggal pembukaan shift tempat kuitansi itu tercatat, termasuk kuitansi pembalik yang memakai shift pembalikan (`FIN-DEC-120`). Bila posisi cadangan dipakai, `ACC-DEC-062` butir 1 diubah lewat keputusan baru bersama owner Billing, yang ikut menyetujuinya. **(4)** Shift yang dibuka kembali sesudah ringkasannya terkirim **tidak** dikoreksi dengan versi baru ringkasan yang sama: versi baru kejadian transaksi diproses sebagai kejadian tersendiri dan menghasilkan jurnal penuh lagi. Tambahannya dikirim sebagai kejadian tersendiri — misalnya ringkasan per siklus shift yang hanya memuat penerimaan siklus itu. Rancangannya milik Finance. **(5)** Kelima ruas dimensi boleh tetap dikirim sebagai keterangan penelusuran. **Tanpa perubahan kode Accounting.** **Alasan:** bentuk per shift sekaligus menghapus dua masalah bentuk per kuitansi — selisih tanggal shift lintas tengah malam dan lonjakan jurnal (`ACC-DEC-131`) — sedangkan pemisahan metode menutup masalah kas atau bank yang muncul pada kedua bentuk. **Contoh:** shift dibuka 31 Oktober pukul 22.00, menerima tunai Rp 3.000.000 (termasuk satu kuitansi Rp 1.000.000 pukul 02.00 tanggal 1 November) dan transfer Rp 1.000.000. Posisi utama: dua kejadian, tunai Rp 3.000.000 dan non-tunai Rp 1.000.000, keduanya bertanggal 31 Oktober; Kas Kasir Oktober di buku besar dan di subledger sama-sama bertambah Rp 3.000.000. Per kuitansi tanpa syarat (b): kuitansi pukul 02.00 jatuh di November di buku besar tetapi di Oktober di subledger, sehingga Oktober dan November sama-sama berselisih Rp 1.000.000 | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `finance-management/evidence/22` bagian 5 dan 10; `FIN-DEC-111`, `120`; `AccAccountingEventService.cs`; `FinanceBillingIntakeService.cs` baris 1141 |
| `ACC-DEC-133` | Decision | **`PEMBUKAAN-SHIFT-KASIR` diratifikasi sebagai kode penanda ketiga; OQ-124-1 tertutup.** Menjawab butir 22.2 (`FIN-OQ-047`). **(1)** Sifatnya sama dengan dua penanda `ACC-DEC-127`: penanda status tanpa lawan jurnal dan tanpa aturan posting, `Amount` nol, `SourceVersion` nomor siklus, `AccountingDate` tanggal shift dalam WIB. Pemicunya `FIN-DEC-121`: Finance pertama kali melihat shift belum final (`OPEN`, `HANDED_OVER`, `REOPENED`, `CLOSED_WITH_VARIANCE`, `PERLU_TINDAK_LANJUT`). **(2)** Daftar tertutup nilai nol (`ACC-DEC-127` butir 2) menjadi **tiga** kode. Tetap dikerjakan sebagai bagian G6, bukan sekarang; pengirim ketiganya tetap tidak diaktifkan sampai Accounting menyatakan G6 siap. **(3)** Dasar rancangan penegakan `ACC-DEC-065` di G6: periode tertahan selama ada `PEMBUKAAN-SHIFT-KASIR` tanpa `PENUTUPAN-SHIFT-KASIR` pada shift dan siklus yang sama, bertanggal di periode itu. Rinciannya dirancang bersama penegakan G6. **(4) Pelurusan:** `SourceTransactionId` ketiga penanda adalah **Id shift** (`BilCashierShift.Id`), bukan nomor shift yang terbaca manusia, mengikuti kontrak dan source Finance; `ACC-DEC-127` butir 1 dibaca demikian. **(5)** Penegakan hanya secepat Finance melihat shift terbuka. Estimasi pengaktifan worker, penjadwal, dan pemicu otomatis penanda shift, beserta frekuensi pemeriksaan status shift, ditanyakan kepada Finance (OQ-133-1). Rencana cutover Accounting **tidak** menghitung G4 selesai sampai Finance menyatakannya (`finance-management/evidence/22` bagian 4.2). Kunci anti-ganda memuat `EventTypeCode`, sehingga ketiga penanda dengan Id shift dan siklus yang sama tidak bertabrakan. **Contoh:** shift dibuka 30 November pukul 20.00; pemeriksaan Finance pukul 20.15 melihatnya `OPEN` → `PEMBUKAAN-SHIFT-KASIR` siklus 1. Shift ditutup kurang Rp 30.000 → `CLOSED_WITH_VARIANCE`, tidak ada penanda penutupan, November tertahan. Selisih disahkan 2 Desember → `REVIEWED` → `PENUTUPAN-SHIFT-KASIR` siklus 1 → penahan lepas | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `finance-management/evidence/22` bagian 8; `FIN-DEC-115`, `121`; `finance-management/contracts/integration-contract.md` bagian 5.12.3 |
| `ACC-DEC-134` | Decision | **Konvensi tanggal WIB untuk `AccountingDate` dan batas periode diterima.** Menjawab butir 22.3 (`FIN-OQ-048`, `FIN-DEC-116`). `AccountingDate` dan batas periode dihitung dalam kalender WIB; `EventOccurredAt` tetap waktu lengkap dengan zona. Kotak masuk sudah menyimpan `AccountingDate` sebagai tanggal tanpa jam dan menampilkan waktu kejadian dalam WIB, jadi **tanpa perubahan kode**. **Alasan:** tanggal akuntansi yang diturunkan dari UTC menggeser pembayaran pukul 00.00–06.59 WIB ke hari sebelumnya, dan pada pergantian bulan ke periode yang mungkin sudah ditutup. **Contoh:** pembayaran 31 Oktober 2026 pukul 18.30 UTC = 1 November pukul 01.30 WIB → `AccountingDate` `2026-11-01`, periode November | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `finance-management/evidence/22` bagian 9.1; `AccAccountingEventService.cs` baris 469 |
| `ACC-DEC-135` | Decision | **Cutover baru dinyatakan selesai sesudah sedikitnya satu snapshot `SALDO-SUBLEDGER` untuk periode pertama sesudah cutover berstatus Tercatat, per badan hukum.** **(1) Celahnya:** rekonsiliasi menahan tutup bulan sejak periode saldo pertama yang diterima (`ACC-DEC-107`), sedangkan Finance tidak menerbitkan apa pun bila pemetaan akunnya belum lengkap (`FIN-DEC-113`, gagal tertutup). Tanpa langkah ini, periode pertama sesudah cutover dapat ditutup tanpa rekonsiliasi sama sekali, dan tidak ada yang menahannya. **(2)** Satu snapshot cukup sebagai pemicu: begitu satu saldo periode itu Tercatat, sistem menegakkan sisanya sendiri — setiap control account wajib bersaldo (`ACC-DEC-108`). **(3)** Bentuknya **langkah operasional** dalam daftar periksa cutover, bukan penegakan sistem: sebelum mengajukan tutup periode pertama, petugas Accounting memeriksa tab Tercatat di Kotak Masuk Kejadian. `ACC-DEC-107` tidak berubah, tanpa kartu. **(4)** Snapshot itu baru ada sesudah periode pertama berakhir (terbit tanggal 1 berikutnya pukul 00.05 WIB, dan Finance menolak periode yang berakhir sebelum cutover). Karena itu pemeriksaannya terjadi sesudah pengiriman dimulai, bukan di antara G1–G6, dan ia **bukan** saldo awal manual G5. **Contoh:** cutover 1 Januari 2027. Snapshot Januari terbit 1 Februari pukul 00.05. Januari tidak diajukan tutup sebelum minimal satu saldo Januari Tercatat; bila Finance menahan snapshot karena pemetaan belum lengkap, Januari ikut menunggu | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `finance-management/evidence/22` bagian 6 dan 7; `ACC-XMOD` bagian 8a aturan 1 |
| `ACC-DEC-136` | Decision | **Piutang sewa: keenam peristiwanya menerbitkan kejadian akuntansi, kodenya dipisah antara sewa tenant dan sewa lahan parkir, dan koreksi memakai kode pembalik bernilai positif.** Menjawab `evidence/17` pertanyaan 1, 2, dan 4 (`FIN-OQ-044(b)`). **(1)** Piutang sewa diakui di buku besar saat tagihan dicatat, karena ia piutang yang dapat dilunasi, didenda, dan dihapus; tanpa pengakuan, penghapusannya tidak punya lawan. Akun kreditnya — pendapatan, atau pendapatan diterima di muka untuk tagihan tahunan yang lalu diakui bulanan lewat jurnal berulang — ditetapkan di G2 (OQ-136-1). **(2)** Kode dipisah antara tenant dan parkir karena akun pendapatan dan perlakuan pajaknya berbeda, sedangkan aturan posting tidak dapat memilih akun dari isi pesan (`ACC-DEC-132` butir 2). **(3)** Baris pelunasan bernilai minus **tidak** dikirim: kotak masuk menolak kejadian bernilai nol atau negatif (`400`). Pembetulan pelunasan dan pembatalan tagihan dikirim sebagai kode pembalik bernilai positif. **(4) Usulan dua belas kode** — nama final boleh diusulkan Finance (preseden `FIN-DEC-066`): tagihan dicatat `PENGAKUAN-PIUTANG-SEWA-TENANT` / `PENGAKUAN-PIUTANG-SEWA-PARKIR`; tagihan dibatalkan `PEMBALIKAN-PENGAKUAN-PIUTANG-SEWA-TENANT` / `-PARKIR`; denda `PENGAKUAN-DENDA-SEWA-TENANT` / `-PARKIR`; pelunasan `PENERIMAAN-PIUTANG-SEWA-TENANT` / `-PARKIR`; pelunasan dibetulkan `PEMBALIKAN-PENERIMAAN-PIUTANG-SEWA-TENANT` / `-PARKIR`; piutang dihapus `PEMUTIHAN-PIUTANG-SEWA-TENANT` / `-PARKIR`. Kode terpanjang 41 karakter, di bawah batas 50. **(5)** Pelunasan sewa tidak lewat kas harian (`FIN-DEC-109`), sehingga akun debitnya **bukan** Kas Kasir. Saluran pelunasannya ditanyakan kepada Finance (OQ-136-2); bila tunai dan transfer sama-sama mungkin, berlaku pemisahan `ACC-DEC-132` butir 2. **(6)** Ratifikasi bukan aturan posting: kejadiannya tersimpan Tertahan sampai aturan posting ada (G2). **Contoh:** tenant optik ditagih Oktober Rp 5.000.000 → `PENGAKUAN-PIUTANG-SEWA-TENANT` Rp 5.000.000. Terlambat, didenda Rp 100.000 → `PENGAKUAN-DENDA-SEWA-TENANT` Rp 100.000. Pelunasan tercatat Rp 5.200.000 padahal yang diterima Rp 5.100.000: Finance hari ini menulis baris −Rp 100.000; kepada Accounting dikirim `PEMBALIKAN-PENERIMAAN-PIUTANG-SEWA-TENANT` Rp 100.000 | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `evidence/17` bagian 2 dan 3; `FIN-DEC-099`..`103`, `109`; `AccAccountingEventService.cs` baris 1381 |
| `ACC-DEC-137` | Decision | **Akun Piutang Sewa tidak ditandai control account sampai saldonya ikut snapshot subledger Finance.** **(1)** Snapshot kelompok PIUTANG Finance hanya dihitung dari buku mutasi piutang pasien; piutang sewa tersimpan terpisah (`FIN-DEC-101`). Bila akun Piutang Sewa ditandai control account, `ACC-DEC-108` menuntut saldonya setiap periode, dan periode tertahan "belum menerima saldo". **(2)** Karena itu kejadian sewa **wajib** memakai akun Piutang Sewa tersendiri — bukan akun piutang pasien atau penjamin yang sudah control account — dan akun itu **tidak** ditandai control account. Bila kelak Finance menambahkan kelompok saldo untuk piutang sewa, penandaannya dinyalakan lewat keputusan baru. **(3) Akibat yang diterima sadar:** tanpa penanda, akun itu tidak terkunci dari jurnal manual (`ACC-DEC-064`) dan tidak direkonsiliasi otomatis; selisihnya hanya terlihat lewat pemeriksaan manual. Ini pengecualian bernama atas kelompok "Piutang" di `ACC-DEC-064`, bukan pelonggaran umum. **Contoh:** akhir Oktober buku besar Piutang Sewa Rp 12.000.000; tutup bulan tidak menunggu saldo apa pun untuk akun ini, sedangkan Piutang Pasien tetap menunggu saldo dari Finance | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `FinanceSubledgerBalanceCalculator.cs` baris 103–107; `FIN-DEC-101`; `ACC-DEC-064`, `108` |
| `ACC-DEC-138` | Decision | **Kode penghapusan piutang sewa memakai perlakuan Buat Draft.** **(1)** Finance menghapus piutang sewa tanpa jenjang persetujuan (`FIN-DEC-103`, `106`). Aturan posting kedua kode `PEMUTIHAN-PIUTANG-SEWA-*` memakai perlakuan **Buat Draft**, bukan Langsung Sahkan, sehingga jurnalnya baru masuk buku besar sesudah diajukan dan disetujui di Accounting dengan aturan empat mata. Itulah pemeriksa kedua yang tidak ada di sisi Finance. **(2)** Ditetapkan saat aturan posting disusun di G2, tanpa perubahan kode. **(3)** Akun debitnya (cadangan kerugian piutang atau beban piutang tak tertagih) ditetapkan di G2 (OQ-136-1). **(4)** Bila Accounting tidak menyetujui, kasusnya dibereskan bersama Finance. Jurnal Ditolak hasil kejadian tetap menahan tutup bulan (`ACC-DEC-120`), sehingga tidak terlupakan. **Contoh:** staf AR menghapus piutang sewa lahan parkir Rp 2.500.000 → `PEMUTIHAN-PIUTANG-SEWA-PARKIR` Rp 2.500.000 → jurnal Draft → diajukan petugas akuntansi → disetujui supervisor → Disahkan | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `evidence/17` bagian 2; `FIN-DEC-103`, `106` |
| `ACC-DEC-139` | Decision | **Pajak atas sewa: panduan awal dicatat, ketetapan akhir bersama PIC Pajak RS.** Menjawab `evidence/17` pertanyaan 5. **(1) Panduan awal arahan Rizki:** sewa unit tenant dikenai PPN dan PPh Pasal 4 ayat (2) final 10% atas sewa tanah/bangunan; parkir dikenai pajak daerah, bukan PPN. **(2) Catatan yang wajib dipastikan:** menurut catatan Finance, yang ditagih adalah **sewa lahan parkir** (area basement, outdoor, karyawan) kepada penyewa, bukan karcis parkir dari pemilik kendaraan. Pengecualian PPN untuk jasa parkir umumnya menyangkut penyediaan tempat parkir kepada pemilik kendaraan, sedangkan sewa lahan kepada pengelola parkir dapat diperlakukan seperti sewa tanah/bangunan (PPN dan PPh 4 ayat 2). Butir parkir karena itu **wajib** dipastikan PIC Pajak sebelum aturan posting disusun (OQ-139-1). **(3) Akibat bagi kode:** bila PPN berlaku, kejadian pengakuan membawa dua komponen — nilai sewa dan PPN — supaya aturan posting mengkredit pendapatan dan PPN Keluaran secara terpisah. Bila PPh 4 ayat 2 dipotong penyewa saat membayar, dibutuhkan kode potongan tersendiri seperti `POTONGAN-PPH23-PIUTANG`. Kode itu diusulkan sesudah konfirmasi, bukan sekarang, dan tidak membuka ulang `ACC-DEC-128`, yang hanya mencakup piutang pasien dan penjamin. **(4)** Pemisahan kode tenant dan parkir (`ACC-DEC-136`) tetap berlaku apa pun hasil konfirmasinya. Tarif yang disebut di atas tidak mengikat. **Contoh:** bila PPN tenant dikonfirmasi 11% efektif, tagihan Rp 5.000.000 dikirim sebagai `PENGAKUAN-PIUTANG-SEWA-TENANT` Rp 5.550.000 dengan komponen sewa Rp 5.000.000 dan PPN Rp 550.000 | Rizki | `approved` sebagai arah; ketetapan menunggu PIC Pajak | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `evidence/17` bagian 3; `finance-management/00-interview-decisions.md` bagian piutang sewa |
| `ACC-DEC-140` | Decision | **Pencocokan rekening koran di luar lingkup rilis ini.** Menjawab `evidence/17` pertanyaan 8. Pencocokan rekening koran belum ada di Accounting, baik di source maupun di PRD, dan Finance tidak memelihara saldo rekening bank (`FIN-DEC-137`). Pada rilis ini sistem tidak menyediakan pencocokan pelunasan sewa terhadap rekening koran, dan Finance tidak perlu menyiapkan apa pun untuknya. `FIN-DEC-109` (pelunasan sewa di luar kas harian dan setoran bank) tidak perlu diubah. Bila kelak dibutuhkan, kemampuan ini dibuka lewat penggalian kebutuhan tersendiri, bukan lewat amandemen kecil | Rizki | `approved` | Rizki, 5 Oktober 2026 | Keputusan tertulis Rizki 5 Oktober 2026; `evidence/17` bagian 3 dan 4; `FIN-DEC-109`, `137` |

### Open question baru

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| OQ-132-1 | Finance memilih posisi utama (per shift) atau cadangan (per kuitansi bersyarat) `ACC-DEC-132`, lalu mengusulkan daftar final kode per metode bayar untuk setiap kode yang membawa `PaymentMethodCode` | Yasmin + owner Billing | `LATER SLICE` — G4 |
| OQ-132-2 | Penerimaan non-tunai masuk satu akun atau per rekening? Satu kode non-tunai berarti satu akun debit; bila rumah sakit memakai lebih dari satu rekening penampung, cara pemisahannya diputuskan bersama bagan akun | Rizki + pemilik proses akuntansi | `LATER SLICE` — G2 |
| OQ-133-1 | Estimasi pengaktifan worker pengiriman, penjadwal snapshot, dan pemicu otomatis penanda shift, serta seberapa sering Finance memeriksa status shift | Yasmin | `LATER SLICE` — G4 dan G6 |
| OQ-136-1 | Akun untuk piutang sewa: kredit pengakuan (pendapatan, atau pendapatan diterima di muka untuk tagihan tahunan), akun denda keterlambatan (`evidence/17` pertanyaan 6), akun debit penghapusan (pertanyaan 7), dan akun debit pelunasan | Rizki + pemilik proses akuntansi | `LATER SLICE` — G2 |
| OQ-136-2 | Pelunasan sewa diterima lewat saluran apa: transfer saja, atau juga tunai? | Yasmin | Aturan posting sewa (G2) |
| OQ-139-1 | Konfirmasi PIC Pajak RS: PPN sewa tenant, PPh Pasal 4 ayat (2) beserta kebutuhan kode potongannya, dan perlakuan sewa lahan parkir | PIC Pajak RS + Rizki | Aturan posting sewa (G2) |

### Open question yang ditutup

| ID | Ditutup oleh |
|---|---|
| OQ-131-1 | `ACC-DEC-132` — sisa pilihan bentuk pindah ke OQ-132-1 |
| OQ-131-2 | Finance mengirim saldo per akun control, termasuk utang jasa medis (`FIN-DEC-113`, `122`) |
| OQ-131-3 | Finance mengirim saldo negatif apa adanya (`FIN-DEC-112`) |
| OQ-131-4 | Finance menyatakan ulang saldo otomatis, hanya untuk akun yang nilainya berubah (`FIN-DEC-114`, `125`) |
| OQ-124-1 | `ACC-DEC-133` |

### Acceptance criteria yang sudah dapat diuji — pass ini

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| D1 | Kejadian membawa `CashierShiftId`, `CashierShiftNumber`, `PaymentMethodCode`, `PaymentMethodAccountId`, dan `ReversalOfSourceTransactionId` | Diterima; kelima ruas tampil di Isi Pesan Asli dan tidak mengubah jurnal | `132` |
| D2 | `PEMBUKAAN-SHIFT-KASIR` bernilai `0` dikirim hari ini | `400` "Nilai kejadian harus lebih besar dari nol." — perilaku sekarang, tidak diubah sampai G6 | `133` |
| D3 | Kejadian sewa bernilai negatif dikirim | `400` "Nilai kejadian harus lebih besar dari nol." | `136` |
| D4 | Kejadian sewa berkode sah dikirim sebelum aturan postingnya ada | Tertahan, tidak ditolak | `136` |
| D5 | Aturan posting `PEMUTIHAN-PIUTANG-SEWA-*` disusun di G2, lalu kejadiannya dikirim | Jurnal berstatus Draft, menunggu diajukan dan disetujui | `138` |
| D6 | Bagan akun sah dibaca | Akun Piutang Sewa ada dan tidak bertanda control account | `137` |

### Yang dibutuhkan sesudah pass ini

| Hal | Jalur |
|---|---|
| Surat balasan kepada Finance | `evidence/18-balasan-accounting-atas-surat-finance-22-dan-permintaan-kode-sewa.md` — dokumen, dikirim Rizki |
| Katalog `ACC-XMOD` bagian 3a, sisa terbuka bagian 9, dan gerbang bagian 13 (G4 bersyarat, tiga penanda di G6, daftar periksa saldo periode pertama) | **Selesai 5 Oktober 2026** — `ACC-XMOD-0.7`, menuliskan keputusan di atas (preseden `ACC-DEC-074`): bagian 3a.2b sampai 3a.2d, 3a.3, 9, dan 13 |
| Akun piutang sewa, rekening non-tunai, dan aturan posting | Gerbang G2 bersama pemilik proses akuntansi. **Tanpa perubahan kode** |
| Konfirmasi pajak sewa | PIC Pajak RS (OQ-139-1) |
| Rancangan penegakan shift kasir dengan tiga penanda | Bagian G6 (`ACC-DEC-124`, `133`). **Tidak dibuka sekarang** |

## Finishing — buku besar, laba rugi, dan neraca (ACC-FIN-005 + ACC-FIN-008) — Amendment pass 24 November 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — slice pertama lingkup finishing dari MASTER PRD `ACC-FIN-PRD-001` (24 November 2026) |
| Pemicu | Rizki menempelkan PRD finishing Accounting (7 wave, 29 kebutuhan). Aturan repository mewajibkan rangkaian skill sebelum kode; peta kemampuan [finishing/01-capability-map-finishing.md](finishing/01-capability-map-finishing.md) disusun lebih dulu, lalu Rizki memilih slice 005 + 008 |
| Modul dan batas | Accounting — laporan yang **dibaca** dari jurnal yang sudah disahkan. Slice ini tidak menulis jurnal, tidak mengubah status apa pun, dan tidak menambah tabel |
| Bentuk blueprint | Tetap `SINGLE` |
| Source | `rizkiG` `1f353c45`; `RizkiV2` `22894248` — sama dengan SHA peta kemampuan, jadi peta belum basi |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me`, satu pertanyaan per giliran lewat pilihan interaktif |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Buku besar, neraca saldo, dan saldo per akun hanya menghitung jurnal `Posted`, lewat satu penyaring | `AccGeneralLedgerService.cs#BarisDisahkan` |
| Mutasi buku besar sudah menghitung saldo awal sebelum rentang tanggal, tetapi nilainya **tidak dikirim** di respons; barisnya juga tidak membawa `JournalId` | `AccGeneralLedgerService.cs` baris 117–190; `GeneralLedgerDtos.cs#LedgerMovementResponse` |
| Unit biaya wajib pada baris berakun `Expense` dan opsional pada akun lain | `AccJournalLine.cs#CostCenterId`; `AccJournalService.cs` baris 1262 |
| Kelompok laporan dapat diturunkan dari jenis akun: Aset, Liabilitas, Ekuitas ke neraca; Pendapatan dan Beban ke laba rugi. COA tidak menyimpan pembeda aset lancar dan tidak lancar | `AccountType.cs`; `AccChartOfAccount.cs` |
| Jurnal penutup tahun berjenis `JT` dicatat pada tanggal terakhir periode terakhir tahun buku dan mengosongkan seluruh akun Pendapatan dan Beban ke akun Laba Ditahan yang ditetapkan di pengaturan | `AccYearEndClosingService.cs` baris 83, 320–321, 506–509; `AccAccountingConfiguration.cs#RetainedEarningsAccountId` |
| Neraca saldo menampilkan `IsBalanced` apa adanya dan tidak pernah membulatkannya agar tampak seimbang | `AccGeneralLedgerService.cs#GetTrialBalanceAsync` |
| Ketiga endpoint buku besar memakai hak akses `GeneralLedger : Read` | `GeneralLedgerController.cs` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-141` | Decision | **Batas scope slice: buku besar + laba rugi + neraca.** **Di dalam scope:** (1) ACC-FIN-005 — rincian jurnal dapat dibuka dari baris mutasi, saldo awal tampil, saringan unit biaya, rujukan transaksi sumber, ekspor; (2) ACC-FIN-008 — laporan laba rugi dan neraca beserta pembanding periode. **Di luar scope, slice berikutnya:** rasio keuangan (butuh pembeda aset lancar, `U-05`), analisis target pendapatan (butuh anggaran, konflik `C-02`), laporan pajak (data pajak milik Finance dan Payroll). **Di luar scope, kebutuhan lain:** laporan per pusat laba (ACC-FIN-003). **Alasan:** ketiga kemampuan di dalam scope dapat dibangun tanpa tabel baru dan tanpa keputusan lintas modul. **Contoh:** sesudah slice ini, petugas dapat membuka neraca per 30 November 2026, menelusuri Kas Rp 250.000.000 ke buku besar akun Kas, lalu membuka jurnal JU/2026/11/00012 dari salah satu barisnya | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; peta kemampuan bagian 4 dan 6 |
| `ACC-DEC-142` | Decision | **Laba rugi tidak menghitung jurnal penutup tahun; neraca menghitung semua jurnal `Posted`.** **(1)** Laporan laba rugi mengecualikan jurnal berjenis `JT`, beserta jurnal yang membalik jurnal `JT` (`ReversalOfJournalId` menunjuk jurnal `JT`), supaya pembatalan penutupan tahun tidak muncul sebagai laba atau rugi. **(2)** Neraca, neraca saldo, dan buku besar tidak berubah: tetap menghitung seluruh jurnal `Posted`, termasuk `JT`. **Alasan:** jurnal `JT` adalah pemindahan saldo, bukan kinerja; tanpa pengecualian, laba rugi tahun yang sudah ditutup selalu Rp 0. **Contoh:** 2026 pendapatan Rp 900.000.000, beban Rp 700.000.000, `JT` 31 Desember memindahkan Rp 200.000.000 ke Laba Ditahan. Laba rugi Januari–Desember 2026 menampilkan laba Rp 200.000.000; neraca 31 Desember 2026 menampilkan Laba Ditahan bertambah Rp 200.000.000 | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `AccYearEndClosingService.cs` baris 83, 506–509 |
| `ACC-DEC-143` | Decision | **Neraca menampilkan laba yang belum dipindahkan ke Laba Ditahan sebagai dua baris di bawah Ekuitas.** **(1) Laba (Rugi) Tahun Berjalan** = saldo seluruh akun Pendapatan dan Beban dari jurnal `Posted` bertanggal sejak periode pertama tahun buku tanggal laporan sampai tanggal laporan, termasuk `JT` tahun itu bila sudah ada. Tahun buku diambil dari `FiscalYear` periode akuntansi, bukan diasumsikan Januari. **(2) Laba (Rugi) Tahun Lalu Belum Ditutup** = saldo seluruh akun Pendapatan dan Beban dari jurnal `Posted` bertanggal sebelum periode pertama tahun buku itu. Bila setiap tahun lalu sudah ditutup `JT`, nilainya nol dan barisnya tidak ditampilkan. Bila tidak nol, baris tampil dan neraca memberi peringatan yang menyebut tahun buku yang belum ditutup. **(3)** Kedua baris adalah baris hitungan, bukan akun; tidak ada jurnal yang dibuat. **(4)** Akibatnya Aset = Liabilitas + Ekuitas selalu terpenuhi selama setiap jurnal `Posted` seimbang. **Alasan:** kelalaian tutup tahun terlihat, bukan tercampur ke laba tahun ini. **Contoh:** neraca 31 Maret 2027, tahun 2026 belum ditutup dengan laba Rp 200.000.000, laba Januari–Maret 2027 Rp 45.000.000 → dua baris Rp 200.000.000 (dengan peringatan "Tahun buku 2026 belum ditutup") dan Rp 45.000.000. Sesudah `JT` 2026 disahkan, baris pertama hilang dan Laba Ditahan naik Rp 200.000.000 | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `AccAccountingPeriod.cs#FiscalYear` |
| `ACC-DEC-144` | Decision | **Kedua laporan dipilih per periode akuntansi, dengan pembanding tetap.** **(1) Laba rugi:** pengguna memilih satu periode; laporan menampilkan dua pasang kolom — *periode itu* lawan *periode yang sama tahun buku sebelumnya*, dan *sejak periode pertama tahun buku sampai periode itu (YTD)* lawan *rentang yang sama tahun buku sebelumnya*. **(2) Neraca:** saldo per tanggal akhir periode terpilih lawan saldo per tanggal akhir periode terakhir tahun buku sebelumnya. **(3) Selisih** = berjalan − pembanding, dalam rupiah. **(4)** Bila periode pembanding tidak ada (tahun buku pertama di sistem), kolom pembanding dan selisih tampil kosong (`—`), bukan Rp 0, dan laporan menyebut alasannya. **(5)** Periode berstatus apa pun boleh dipilih; yang dihitung tetap hanya jurnal `Posted`. **Alasan:** sama dengan cara Neraca Saldo memilih periode, sehingga angka laba rugi YTD dan neraca dapat dicocokkan langsung dengan neraca saldo periode yang sama. **Contoh:** periode November 2026 → laba rugi November 2026 lawan November 2025, Januari–November 2026 lawan Januari–November 2025; neraca 30 November 2026 lawan 31 Desember 2025 | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `TrialBalanceQuery#PeriodCode` |
| `ACC-DEC-145` | Decision | **Tanda angka mengikuti arah kelompok laporan, bukan saldo normal akun.** **(1)** Aset dan Beban: nilai = debit − kredit. Liabilitas, Ekuitas, dan Pendapatan: nilai = kredit − debit. **(2)** Akibatnya akun kontra — misalnya Akumulasi Penyusutan (Aset, saldo normal kredit) atau Retur Pendapatan (Pendapatan, saldo normal debit) — tampil negatif, dalam tanda kurung, dan mengurangi subtotal kelompoknya. `NormalBalance` tidak dipakai untuk menghitung angka laporan. **(3)** Laba bersih = total Pendapatan − total Beban. **Alasan:** penyajian laporan keuangan yang lazim; subtotal selalu sama dengan jumlah baris yang tampil. **Contoh:** Peralatan Medis Rp 500.000.000 dan Akumulasi Penyusutan saldo kredit Rp 120.000.000 → tampil Rp 500.000.000 dan (Rp 120.000.000), subtotal Rp 380.000.000 | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `AccChartOfAccount.cs#NormalBalance` |
| `ACC-DEC-146` | Decision | **Laporan disusun menurut hierarki bagan akun, dan akun yang nol di semua kolom disembunyikan.** **(1)** Kelompok teratas ditentukan jenis akun tiap akun (`ACC-DEC-145`). Di dalam kelompok, akun induk menjadi baris subtotal dan akun transaksi menjadi baris rinci, mengikuti `ParentAccountId`. **(2)** Akun disembunyikan bila nilainya nol pada **semua** kolom yang tampil — berjalan, pembanding, dan, pada laba rugi, YTD. Akun induk disembunyikan bila semua turunannya tersembunyi. **(3)** Ada pilihan **Tampilkan akun bersaldo nol** untuk memperlihatkan seluruh akun. **(4)** Akun nonaktif yang masih punya nilai tetap tampil, karena nilainya nyata. **(5)** Sampai `C-05` (jenis akun anak boleh berbeda dari induk) diputuskan, akun yang jenisnya berbeda dari induknya ditempatkan langsung di kelompok jenisnya sendiri, di bawah leluhur terdekat yang berjenis sama; laporan tidak menolak bagan akun seperti itu. **Contoh:** Kas Kecil bernilai Rp 0 pada November 2026 dan Rp 0 pada pembanding → disembunyikan; Kas Kecil Rp 0 November 2026 tetapi Rp 2.000.000 pada pembanding → tetap tampil | Rizki | `approved` | Rizki, 24 November 2026 (butir 5: turunan agent, `Assumption` sampai `C-05` diputuskan) | Jawaban `grill-me` 24 November 2026; `AccChartOfAccount.cs#ParentAccountId` |
| `ACC-DEC-147` | Decision | **Saringan unit biaya tersedia di buku besar dan laba rugi, tidak di neraca.** **(1) Buku besar:** bila unit biaya dipilih, hanya baris jurnal yang mencatat unit biaya itu yang tampil, dan saldo awal serta saldo berjalannya dihitung dari baris yang sama saja. Saldo itu adalah bagian akun milik unit tersebut, bukan saldo akun keseluruhan, dan layar menyebutnya demikian. **(2) Laba rugi:** bila unit biaya dipilih, hanya baris yang mencatat unit biaya itu yang dihitung; laporan selalu menampilkan catatan bahwa pendapatan dan beban tanpa unit biaya tidak ikut. Unit biaya kosong berarti seluruh baris. **(3) Neraca:** tanpa saringan unit biaya. **(4)** Unit biaya yang dipilih harus milik badan hukum laporan. **(5)** Ini **bukan** laporan pusat laba; pemetaan pendapatan ke unit tetap milik ACC-FIN-003. **Contoh:** laba rugi November 2026 unit Radiologi: pendapatan bertanda Radiologi Rp 40.000.000, beban Rp 55.000.000 → rugi Rp 15.000.000, dengan catatan bahwa pendapatan Radiologi yang dicatat tanpa unit biaya tidak terhitung | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `AccJournalService.cs` baris 1262; `MstCostCenter.cs#LegalEntityId` |
| `ACC-DEC-148` | Decision | **Penelusuran berhenti di Accounting: baris buku besar membuka rincian jurnal dan menampilkan asalnya.** **(1)** Setiap baris mutasi membawa pengenal jurnal, sehingga rincian jurnal dapat dibuka langsung. **(2)** Kolom **Asal** menyebut satu dari lima asal yang dapat dibuktikan dari data Accounting: *Manual* (beserta nomor dokumen bila ada); *Kejadian* (modul sumber + nomor transaksi sumber, bertaut ke rincian di Kotak Masuk Kejadian) — dikenali dari `AccAccountingEvent.JournalId`; *Jurnal Berulang* (nama template) — dari `AccRecurringJournalRun.JournalId`; *Tutup Tahun* — jurnal berjenis `JT`; *Koreksi* (nomor jurnal yang dikoreksi) — dari `ReversalOfJournalId`. **(3)** Tidak ada tautan ke layar modul lain. **(4) Turunan dari PRD, berlaku bersama:** setiap baris akun di laba rugi dan neraca membuka buku besar akun itu dengan rentang tanggal kolom yang diklik, dan unit biaya yang sedang dipilih ikut terbawa. **Alasan:** rute dan hak akses modul lain dapat berubah tanpa sepengetahuan Accounting; Kotak Masuk Kejadian sudah menampilkan isi pesan asli dari modul sumber. **Contoh:** baris 5 November Rp 1.200.000 di akun Kas Kasir → Asal "Finance · RCPT-2026-1102" → klik membuka kejadian itu; klik nomor jurnal JU/2026/11/00031 membuka rincian jurnalnya | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `AccAccountingEvent.cs#JournalId`; `AccRecurringJournalRun.cs#JournalId`; `AccJournal.cs#ReversalOfJournalId` |
| `ACC-DEC-149` | Decision | **Ekspor berbentuk CSV yang dihasilkan backend, ditambah tampilan cetak untuk PDF; nol dependency baru.** **(1)** Buku besar, laba rugi, dan neraca masing-masing dapat diunduh sebagai CSV yang berisi **seluruh** baris sesuai saringan aktif, bukan hanya halaman yang tampil. Karena itu berkasnya disusun backend. **(2)** Isi CSV sama persis dengan angka layar: buku besar memuat baris saldo awal, setiap mutasi, dan saldo akhir; laporan memuat seluruh baris termasuk subtotal dan total, serta mengikuti pilihan **Tampilkan akun bersaldo nol**. **(3)** Bentuk berkas yang terbaca rapi oleh Excel berbahasa Indonesia (pengodean, pemisah kolom, pemisah desimal) ditetapkan di desain dan dibuktikan saat uji. **(4)** PDF lewat tombol **Cetak**: tampilan cetak tanpa menu dan tombol, lalu pengguna memilih *Simpan sebagai PDF* di peramban. **(5)** Berkas `.xlsx` asli tidak dibangun pada slice ini; bila kelak dibutuhkan, dibuka bersama persetujuan dependency. **Contoh:** buku besar akun 1-1001 untuk 1–30 November 2026, 640 baris pada 26 halaman → CSV memuat 1 baris saldo awal, 640 mutasi, dan 1 baris saldo akhir | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `package.json` frontend tanpa pustaka Excel atau PDF |
| `ACC-DEC-150` | Decision | **Laba rugi, neraca, dan seluruh unduhan CSV memakai hak `GeneralLedger : Read` yang sudah ada.** Tidak ada Resource atau Action baru, dan tidak ada pemberian hak baru di Akses Role. Pengguna tanpa hak itu ditolak backend (`403`) pada keempat laporan dan keempat unduhan, walaupun membuka alamatnya langsung. **Alasan:** laporan adalah ringkasan buku besar yang sama, dan penelusurannya berakhir di buku besar; hak terpisah akan membuat penelusuran ditolak bagi pemegang hak laporan saja. **Akibat yang diterima sadar:** peran yang hanya boleh melihat ringkasan tanpa rincian buku besar tidak dapat dibentuk pada slice ini; bila dibutuhkan, dibuka lewat keputusan baru | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `GeneralLedgerController.cs` |
| `ACC-DEC-151` | Decision | **Setiap unduhan CSV dicatat di log aplikasi; membuka laporan di layar tidak dicatat.** **(1)** Yang dicatat per unduhan: pengguna, waktu, jenis laporan (buku besar, neraca saldo, laba rugi, neraca), badan hukum, saringan (periode atau rentang tanggal, akun, unit biaya), dan jumlah baris. **(2)** Nominal, keterangan baris, dan isi berkas **tidak pernah** masuk log, sesuai penandaan `SENSITIF` pada jurnal. **(3)** Pencatatan pembukaan neraca saldo yang sudah ada tidak diubah; laba rugi dan neraca yang dibuka di layar tidak dicatat, selaras dengan `ACC-DEC-115`. **Alasan:** data yang keluar dari sistem harus dapat ditelusuri, sedangkan pembacaan di layar tidak memindahkan data. **Contoh:** Andi mengunduh laba rugi November 2026 unit Radiologi → satu baris log: Andi, 24 November 2026 10.15 WIB, laba rugi, periode 2026-11, unit RAD, 84 baris — tanpa angka rupiah | Rizki | `superseded` oleh `ACC-DEC-155` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; `GeneralLedgerController.cs#GetTrialBalance`; `ACC-DEC-115`. **Digantikan:** butir 3 bertentangan dengan `ACC-DEC-032`, yang tidak dikutip saat pertanyaan diajukan |
| `ACC-DEC-155` | Decision | **Pembacaan laba rugi dan neraca dicatat setiap dibuka, mengikuti `ACC-DEC-032`; setiap unduhan CSV juga dicatat.** Menggantikan `ACC-DEC-151`. **(1) Dicatat saat dibuka:** neraca saldo (sudah), laba rugi, neraca — ketiganya laporan keuangan menurut `ACC-DEC-032`. **(2) Tidak dicatat saat dibuka:** buku besar, termasuk ringkasan mutasinya, dan rekonsiliasi (`ACC-DEC-115`), karena keduanya alat penelusuran yang dibuka berulang. **(3) Dicatat saat diunduh:** keempat CSV — buku besar, neraca saldo, laba rugi, neraca. **(4) Isi catatan:** pengguna, waktu, jenis laporan, badan hukum, saringan (periode atau rentang, akun, unit biaya), jumlah baris. Nominal, keterangan baris, dan isi berkas **tidak pernah** masuk log. **Contoh:** Andi membuka laba rugi November 2026 unit Radiologi lalu mengunduhnya → dua baris log tanpa angka rupiah; membuka buku besar akun Kas sepuluh kali → nol baris log | Rizki | `approved` | Rizki, 24 November 2026 — koreksi saat `design-business-module`, pilihan yang direkomendasikan | `ACC-DEC-032`, `115`; `GeneralLedgerController.cs#GetTrialBalance` |
| `ACC-DEC-152` | Decision | **Laba rugi dan neraca menjadi dua butir menu terpisah di grup Accounting, sesudah Neraca Saldo.** **(1)** Rute `/corporate/accounting/income-statement` (Laba Rugi) dan `/corporate/accounting/balance-sheet` (Neraca), masing-masing satu halaman. **(2)** Tata letak mengikuti skema PRD bagian 7.4 — judul, baris saringan (periode, badan hukum, unit biaya khusus laba rugi, pilihan akun nol, Unduh CSV, Cetak), ringkasan utama, lalu tabel bertingkat Akun · Berjalan · Pembanding · Selisih dengan subtotal dan total — serta pola halaman Neraca Saldo yang ada. **(3)** Ringkasan utama laba rugi: total pendapatan, total beban, laba bersih; neraca: total aset, total liabilitas, total ekuitas, status seimbang. **(4) `DEV_DISCRETION`:** warna, jarak, ikon, bentuk baris yang dapat dibuka-tutup, dan penempatan peringatan, sepanjang memakai komponen dan gaya Accounting yang sudah ada (konvensi frontend Quilvian). Tombol aksi tidak ditaruh di header halaman (PRD 7.1) | Rizki | `approved` (butir 1–3); butir 4 `DEV_DISCRETION` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026; PRD `ACC-FIN-PRD-001` bagian 7.1 dan 7.4; `src/app/corporate/accounting/trial-balance` |
| `ACC-DEC-153` | Decision | **Neraca Saldo ikut diberi Unduh CSV.** Memperluas `ACC-DEC-149` butir 1 dari tiga menjadi **empat** laporan: buku besar, neraca saldo, laba rugi, neraca. Bentuk berkas, isi, dan pencatatan unduhannya sama dengan ketiga laporan lain (`ACC-DEC-149`, `151`). Endpoint dan tampilan neraca saldo yang ada tidak berubah selain bertambahnya tombol unduh. **Contoh:** neraca saldo November 2026 berisi 112 akun → CSV 112 baris akun ditambah satu baris total debit dan kredit | Rizki | `approved` | Rizki, 24 November 2026 | Jawaban `grill-me` 24 November 2026 |
| `ACC-DEC-154` | Decision | **Laporan yang tidak seimbang tetap ditampilkan apa adanya beserta peringatan, tidak disembunyikan dan tidak dibulatkan.** Mengikuti preseden neraca saldo (`IsBalanced`). Bila total Aset ≠ total Liabilitas + Ekuitas, neraca tetap tampil dengan selisihnya disebut; ini hanya mungkin terjadi bila ada data rusak, karena setiap jurnal `Posted` wajib seimbang. **Contoh:** total aset Rp 1.545.000.100 lawan Rp 1.545.000.000 → peringatan "Neraca tidak seimbang, selisih Rp 100. Periksa Neraca Saldo periode ini." | Agent (preseden) | `approved` — disahkan Rizki saat `GATE-DESAIN-1124`; semula `draft` sebagai `Assumption` | Rizki, 24 November 2026 | `AccGeneralLedgerService.cs#GetTrialBalanceAsync` |
| `ACC-DEC-156` | Decision | **Bukti runtime AC-8 `BE-ACC-FIN-005-01` dikecualikan; verifikasi source tetap wajib.** Status: `RUNTIME_VERIFICATION_WAIVED — SOURCE_VERIFICATION_REQUIRED`. **(1)** Yang dikecualikan hanya **bukti runtime** skenario `F19` (unduhan buku besar lebih dari 50.000 baris ditolak `422`), karena data dev paling banyak 2 baris per akun. Requirement, aturan bisnis, dan implementasi batasnya **tidak** dikecualikan. **(2)** Dilarang membuat 50.000 jurnal disahkan atau mengubah data dev hanya untuk skenario ini. **(3)** Sebelum task dinaikkan ke ✅, source wajib membuktikan tujuh hal: 50.000 baris masih boleh; lebih dari 50.000 ditolak `422`; hitungan mengikuti seluruh saringan aktif; batas diterapkan sebelum CSV dibentuk; tidak ada pemuatan tanpa batas ke memori; pesan dapat dipahami; tidak ada jalur ekspor lain yang melewatinya. **(4)** Boundary atau unit test 49.999 / 50.000 / 50.001 disiapkan bila mungkin tanpa database dan tanpa melanggar aturan build; test yang belum dijalankan tidak boleh diklaim lulus. **(5)** `F19` tetap tercatat sebagai uji runtime yang **ditunda** di daftar UAT atau verifikasi kinerja mendatang. **(6)** Laporan memisahkan status `SOURCE VERIFIED`, `RUNTIME VERIFIED`, `WAIVED`, `NOT VERIFIED`, dan `UAT PASSED`. **Contoh:** buku besar akun Kas setahun berisi 64.120 baris → unduhan ditolak `422` "Mutasi terlalu banyak untuk diunduh sekaligus (64.120 baris). Persempit rentang tanggal."; terbukti dari source, belum dari runtime | Rizki | `approved` | Rizki, 24 November 2026 (dinyatakan tertulis 25 November 2026) | Pernyataan tertulis Rizki 25 November 2026; laporan `BE-ACC-FIN-005-01` bagian 5–6; `testing/acceptance-test-matrix.md` bagian 4 `F19` |
| `ACC-DEC-157` | Decision | **Batas 50.000 baris juga berlaku untuk unduhan CSV neraca saldo.** **(1)** `GET /general-ledger/trial-balance/export` menolak `422` bila jumlah baris akun lebih dari 50.000, memakai konstanta batas yang sama dengan buku besar. **(2)** Ini **delta kontrak** atas `ACC-API-0.17`, yang semula menetapkan batas hanya untuk buku besar; tercatat di kontrak dan `ACC-VALIDATION` sebagai tambahan `VAL-GL-10`. **(3)** Dalam praktik jumlah baris neraca saldo sama dengan jumlah akun yang bergerak, jauh di bawah batas; batas ini pagar memori yang seragam, bukan aturan bisnis baru. **Contoh:** neraca saldo November 2026 dengan 112 akun → diunduh normal | Rizki | `approved` | Rizki, 25 November 2026 | Instruksi tertulis Rizki 25 November 2026 bagian 3 ("Batas maksimal 50.000 baris diterapkan") |

### Approval desain — `GATE-DESAIN-1124`

Rizki menyetujui desain slice ini pada 24 November 2026 lewat pertanyaan approval eksplisit saat
`plan-module-delivery`: `02-backend-architecture.md` bagian 25, `03-frontend-architecture.md` bagian 15,
`04-prd-to-mvp.md` bagian 30, `ACC-API-0.17`, `ACC-VALIDATION-0.12`, `ACC-PERMISSION-0.8`,
`erd/data-dictionary.md` bagian 20, `flowcharts/06-laporan-keuangan.md`, dan
`testing/acceptance-test-matrix.md` bagian 4. `ACC-DEC-154` disahkan bersamaan.

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `U-07` | Sumber data pajak resmi untuk laporan pajak Accounting: potongan pembayaran dan penerimaan di Finance (`FinPaymentDeduction`, `FinReceiptDeduction`), PPh 21 di Payroll (`PayrollTaxCalculationService`), atau gabungan keduanya; serta jenis pajak yang dilaporkan | Rizki + Yasmin + owner Payroll + PIC Pajak RS | `LATER SLICE` — laporan pajak (`BE-ACC-FIN-008-06`) |
| `C-05` | Bolehkah jenis akun anak berbeda dari induknya? Sementara laporan memakai aturan cadangan `ACC-DEC-146` butir 5 | Rizki + pemilik proses akuntansi | `LATER SLICE` — ACC-FIN-001. **Tidak** memblokir slice ini |
| `U-05` | Pembeda aset lancar/tidak lancar dan daftar rasio yang diminta | Pemilik proses akuntansi | `LATER SLICE` — rasio keuangan |
| `U-01` | Isi deskripsi dan subtask ClickUp untuk task Transaksi `z8m132yv7x` dan Laporan Keuangan `z8m132yv84` belum dibaca | Rizki | Tidak memblokir desain; bila isinya berbeda dari PRD, slice ini diamandemen |

### Acceptance criteria yang sudah dapat diuji — pass ini

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| F1 | Jurnal Draft, Menunggu Persetujuan, Disetujui, atau Ditolak di akun beban | Tidak muncul di buku besar, laba rugi, maupun neraca | `141`; `BarisDisahkan` |
| F2 | Tahun 2026 ditutup `JT`; buka laba rugi Desember 2026 | Laba bersih = Pendapatan − Beban sebenarnya, bukan Rp 0 | `142` |
| F3 | Jurnal `JT` 2026 dibalik penuh; buka laba rugi Desember 2026 | Laba bersih tidak berubah oleh jurnal pembalik itu | `142` |
| F4 | Tahun 2026 belum ditutup; buka neraca Maret 2027 | Baris Laba Tahun Lalu Belum Ditutup + peringatan tahun 2026, baris Laba Tahun Berjalan; Aset = Liabilitas + Ekuitas | `143` |
| F5 | Seluruh tahun lalu sudah ditutup | Baris Laba Tahun Lalu Belum Ditutup tidak tampil | `143` |
| F6 | Laba rugi YTD periode terakhir tahun buku dibandingkan neraca saldo periode yang sama | Total pendapatan dan beban sama dengan saldo akun-akunnya di neraca saldo, di luar jurnal `JT` | `142`, `144` |
| F7 | Tahun buku pertama di sistem | Kolom pembanding dan selisih tampil `—` beserta alasannya | `144` |
| F8 | Akumulasi Penyusutan saldo kredit Rp 120.000.000 | Tampil (Rp 120.000.000) dan mengurangi subtotal aset tetap | `145` |
| F9 | Akun bernilai nol di semua kolom | Tersembunyi; tampil saat Tampilkan akun bersaldo nol dicentang | `146` |
| F10 | Buku besar disaring unit biaya | Saldo awal dan saldo berjalan hanya dari baris unit itu | `147` |
| F11 | Laba rugi disaring unit biaya | Hanya baris unit itu; catatan pendapatan tanpa unit biaya tampil | `147` |
| F12 | Unit biaya dari badan hukum lain dikirim | Ditolak | `147` |
| F13 | Baris buku besar dari kejadian Finance | Asal menyebut Finance + nomor transaksi sumber; klik membuka kejadiannya; nomor jurnal membuka rincian jurnal | `148` |
| F14 | Klik baris akun di neraca | Buku besar akun itu terbuka dengan rentang tanggal kolom yang diklik | `148` |
| F15 | Unduh CSV buku besar 26 halaman | Berkas memuat seluruh baris + saldo awal + saldo akhir, angka sama dengan layar | `149` |
| F16 | Pengguna tanpa `GeneralLedger : Read` memanggil endpoint laporan atau unduhan langsung | `403` | `150` |
| F17 | Buka laba rugi, lalu unduh CSV-nya; buka buku besar | Laba rugi: satu baris log saat dibuka dan satu saat diunduh, keduanya tanpa nominal; buku besar: nol baris log saat dibuka | `155` |
| F18 | Unduh CSV neraca saldo | Tersedia, isi sama dengan layar | `153` |

### Di luar scope — untuk slice atau modul lain

| Hal | Ke mana |
|---|---|
| Rasio keuangan | Slice berikutnya ACC-FIN-008, sesudah `U-05` |
| Analisis target pendapatan | Sesudah konflik `C-02` anggaran |
| Laporan pajak | Data pajak milik Finance (`FinPaymentDeduction`, `FinReceiptDeduction`) dan Payroll |
| Laporan per pusat laba | ACC-FIN-003 |
| Berkas `.xlsx` asli | Ditunda bersama persetujuan dependency (`ACC-DEC-149` butir 5) |

### Yang dibutuhkan sesudah pass ini

| Hal | Jalur |
|---|---|
| Endpoint, bentuk respons, bentuk CSV, dan layar | `design-business-module` (Amendment) — kontrak API, validasi, dan arsitektur frontend untuk keputusan `141`..`154` |
| Kartu BE dan FE berpasangan | `plan-module-delivery` |
| Tabel baru atau migration | **Tidak ada** pada slice ini |

## Finishing lanjutan — laba ditahan, Master COA, rasio, anggaran, dan pajak — Amendment pass 25 November 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah FIN-0 dan FIN-1 diterima Rizki (25 November 2026) |
| Pemicu | Keputusan tertulis Rizki 25 November 2026 atas `U-05`, `C-02`, `U-07`, koreksi konfigurasi laba ditahan, dan task tambahan COA dari analis; lalu `grill-me` khusus Master COA untuk butir yang belum terkunci |
| Modul dan batas | Accounting. **Di dalam scope pass ini:** konfigurasi laba ditahan; Amendment ACC-FIN-001 Master COA (kode otomatis, induk, tingkat, grup, jenis anak, klasifikasi laporan); arah rasio keuangan (008-04), anggaran dan target pendapatan (ACC-FIN-013, 008-05), dan laporan pajak (008-06). **Di luar scope:** rumus rinci dan layar ketiga laporan (dirancang di `design-business-module` masing-masing); aturan internal Procurement, Payroll, Finance, Billing, dan Medical Fee; integrasi Coretax |
| Bentuk blueprint | Tetap `SINGLE` |
| Source | `rizkiG` `0f67c5c2`; `RizkiV2` `a2ddb52d2`. Peta kemampuan finishing disusun pada `1f353c45` / `22894248` — **berpotensi basi** untuk area Master COA; fakta COA di bawah diambil ulang langsung dari source dan DB dev 25 November 2026 |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | Keputusan tertulis Rizki untuk `158`..`162` dan `171`; `grill-me` pilihan interaktif untuk `163`..`170` (seluruhnya memilih opsi yang direkomendasikan) |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Pengaturan akuntansi badan hukum PT Metropolitan Medical Centre menunjuk akun laba ditahan **3-1001 Modal Disetor** | SELECT read-only DB dev 25 November 2026 (`test-with-agy/accounting/laba-ditahan-20261125/hasil-verifikasi.json`) |
| Akun 3-3001 Laba Ditahan ada, satu-satunya, berjenis Ekuitas (3), saldo normal kredit, aktif, postable, bukan control account, badan hukum sama, induk 3-3000 Saldo Laba | sama |
| Dua jurnal `JT` Posted mengkredit 3-1001: `JT/2019/12/00001` (270.000; sudah dibalik penuh `JB/2019/12/00001`, bersih 0) dan `JT/2020/12/00001` (60.000; **belum dikoreksi**). Keduanya data uji `BE-ACC-FIN-008-02`/`008-03` | sama |
| Pratinjau tutup tahun sudah mengirim dan menampilkan kode + nama akun laba ditahan | `YearEndClosingDtos.cs` (`RetainedEarningsAccountCode`, `RetainedEarningsAccountName`); FE `year-end-closing-view.jsx` baris 273 |
| Koreksi jurnal Posted: `POST /journals/{id}/reverse`, `FullReversal` → `JB`, `Adjustment` → `JP` dengan baris yang dikirim; satu jurnal asal hanya boleh dikoreksi sekali; tanggal kosong = tanggal jurnal asal; periode tutup sementara menerima `JP`/`JB`/`JT` | `AccJournalService.cs#ReverseAsync`; `AccAccountingPeriodService.AlasanPenolakanJenisJurnal` |
| Tutup tahun tidak dapat disusun ulang bila tahun itu sudah punya jurnal `JT` berstatus apa pun, termasuk yang sudah dibalik | `AccYearEndClosingService.cs#CariJurnalPenutupAsync` |
| Bagan akun DB dev: 39 akun, satu badan hukum, tingkat 1–3 terpakai. 37 kode berpola `{jenis}-{4 digit}` (tingkat 1 `X-0000`, tingkat 2 `X-N000`, tingkat 3 `X-NNNN`); dua di luar pola: `1002` Kas Besar dan `4001` Pendapatan Rawat Jalan, keduanya sudah dipakai jurnal Posted | SELECT read-only `hasil-coa.json` |
| Nol akun yang jenisnya berbeda dari induknya | sama |
| `AccountCode` maksimal 20 karakter, unik per badan hukum; `ParentAccountId` sudah ada; tingkat 1–5 dan tingkat anak dipaksa = tingkat induk + 1 | `AccChartOfAccountConfiguration.cs`; `AccChartOfAccountService.cs#PeriksaTingkatTerhadapInduk` |
| Kode akun dapat diubah selama belum dipakai jurnal Posted; induk yang sudah bertransaksi tidak dapat diberi anak | `AccChartOfAccountService.cs#UpdateAsync`, `#CreateAsync` |
| COA tidak menyimpan pembeda lancar/tidak lancar maupun komponen kas, piutang, dan persediaan | `AccChartOfAccount.cs` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-158` | Decision | **Akun tujuan jurnal penutup tahun adalah 3-3001 Laba Ditahan, bukan 3-1001 Modal Disetor.** **(1)** Konfigurasi diubah Rizki lewat layar Pengaturan Akuntansi yang ada; agent tidak menulis ke database. **(2)** Jurnal `JT` Posted yang terlanjur mengkredit akun yang salah dikoreksi lewat mekanisme yang ada: `Adjustment` (`JP`) atas jurnal `JT` itu, tanggal mengikuti `JT`, baris debit akun salah dan kredit 3-3001 sebesar nilai yang sama. Untuk dev: `JT/2020/12/00001` → `JP` Debit 3-1001 Rp 60.000 / Kredit 3-3001 Rp 60.000. `JT/2019/12/00001` sudah dibalik penuh sehingga tidak perlu dikoreksi. **(3)** Pratinjau tutup tahun wajib menampilkan kode dan nama akun tujuan (sudah terpenuhi). **(4)** Skenario UAT `F21`..`F24` membuktikan Modal Disetor tidak bertambah oleh penutupan, Laba Ditahan bertambah/berkurang sesuai hasil tahun, total ekuitas konsisten, dan tidak ada hitungan ganda laba berjalan dengan laba ditahan. **Contoh:** laba 2020 Rp 60.000 → sesudah koreksi, 3-1001 kembali Rp 0 dan 3-3001 bertambah Rp 60.000; total ekuitas tetap | Rizki | `approved` | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 5; fakta di atas |
| `ACC-DEC-159` | Decision | **Arah C-02: Accounting memiliki anggaran finansial rumah sakit dan target pendapatan; Procurement tetap memiliki anggaran pengadaan lewat `PrcBudget`.** **(1)** `PrcBudget` tidak diganti, tidak dihapus, dan tidak dipakai langsung sebagai sumber target pendapatan. **(2)** Dimensi anggaran Accounting: badan hukum, tahun buku, periode akuntansi, akun COA, unit biaya atau pusat laba (sesuai keputusan bisnis), versi anggaran, nilai anggaran disetujui. **(3)** Target pendapatan resmi = anggaran Accounting yang disetujui; realisasi = laba rugi dan jurnal `Posted` yang ada. **(4)** Target pendapatan, anggaran biaya, komitmen pengadaan, dan realisasi aktual dipisah; tidak ada penghitungan ganda anggaran pengadaan dan anggaran finansial. **(5)** Tahap pertama laporan target per badan hukum dan COA; analisis per unit menunggu pemetaan pendapatan tanpa unit biaya. **(6)** 008-05 menunggu fondasi anggaran pendapatan ACC-FIN-013 dan kontrak pembacaan realisasi. **Status lintas modul:** pemetaan dengan Procurement **belum diratifikasi** owner Procurement; integrasi tidak boleh diaktifkan sebelumnya | Rizki (Accounting); owner Procurement untuk ratifikasi | `approved` (internal Accounting) | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 3; peta kemampuan ACC-FIN-013 (`Conflict`) |
| `ACC-DEC-160` | Decision | **Arah U-07: Accounting menjadi pusat konsolidasi dan rekonsiliasi laporan pajak, bukan mesin pajak kedua.** **(1)** 008-06 dibagi dua. **Cakupan A — Laporan Akun Pajak Internal:** rekap saldo akun pajak, mutasi debit/kredit, saldo awal dan akhir, telusur ke buku besar, saringan periode, unduh, hak akses, log audit; memakai buku besar yang ada sesudah pemetaan akun pajak dikonfirmasi; **tidak** disebut SPT atau laporan pajak resmi. **Cakupan B — Transaksi dan Rekonsiliasi Pajak:** detail transaksi dari modul sumber, DPP bila ada, tarif yang benar-benar dipakai transaksi, pajak terutang, dipotong/dipungut, penyetoran, bukti potong, status pelaporan, koreksi/pembatalan, rekonsiliasi dengan buku besar; **menunggu** kontrak sumber data lintas modul. **(2)** Sumber: Payroll (PPh tenaga kerja), Medical Fee atau Finance (pajak jasa dokter, sesuai kepemilikan pembayaran), Finance (potong/pungut/setor transaksinya), Billing (transaksi kena pajak), buku besar (saldo akun pajak). **(3)** Jenis yang dievaluasi: PPh 21, 22, 23, 4(2), 26, PPN Masukan, PPN Keluaran; yang berlaku dikonfirmasi PIC Pajak dan owner modul. **(4)** Dilarang data pajak dummy, menghitung ulang pajak dengan tarif tertulis di kode, atau menganggap pajak sudah disetor dari saldo GL. **(5)** Integrasi Coretax di luar scope awal | Rizki; PIC Pajak RS dan owner modul sumber untuk konfirmasi | `approved` (arah); Cakupan B `draft` sampai kontrak sumber disetujui | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 4 |
| `ACC-DEC-161` | Decision | **U-05: rasio keuangan tahap pertama dan aturannya.** **(1)** Delapan rasio: Current Ratio, Quick Ratio, Cash Ratio, Net Profit Margin, Return on Assets, Return on Equity, Debt to Asset Ratio, Debt to Equity Ratio. **(2)** Sumber hanya neraca dan laba rugi yang ada; tidak ada sumber saldo kedua; pengecualian `JT` dan pembaliknya tetap berlaku di sisi laba rugi. **(3)** ROA dan ROE memakai laba YTD dibagi rata-rata saldo awal tahun buku dan akhir periode; **tanpa** disetahunkan. **(4)** Saldo pembanding tidak tersedia → rasio berstatus tidak dapat dihitung beserta alasannya. **(5)** Pembagi nol → `N/A`, bukan 0%. **(6)** Ekuitas negatif → rasio tetap ditampilkan dengan catatan keterbatasan interpretasi. **(7)** Klasifikasi belum lengkap → peringatan atau status unavailable (`ACC-DEC-168`). **(8)** Neraca tidak seimbang → rasio yang bergantung padanya tidak ditampilkan sebagai hasil sah. **(9)** Tidak ada ambang sehat/tidak sehat tertulis di kode. **(10)** Kebutuhan klasifikasi digabung ke Amendment ACC-FIN-001 supaya Master COA hanya diubah sekali | Rizki | `approved` | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 1 |
| `ACC-DEC-162` | Decision | **Task tambahan COA dari analis masuk Amendment ACC-FIN-001.** **(1)** "ParentCoa menyimpan COA ID" dipenuhi `ParentAccountId` yang ada — **tidak** ada kolom induk kedua. **(2)** Layar Tambah Akun memilih induk dari daftar. **(3)** Kode COA dibuat backend otomatis (`ACC-DEC-163`, `164`). **(4)** Tingkat akun dipilih manual 1–5; induk yang boleh dipilih harus bertingkat satu di atasnya — aturan backend `PeriksaTingkatTerhadapInduk` dipertahankan. **(5)** Validasi hierarki backend (lingkaran, induk bertransaksi, batas tingkat) tetap berlaku | Rizki | `approved` | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 2 |
| `ACC-DEC-163` | Decision | **Format kode COA otomatis melanjutkan pola yang ada, ditambah titik untuk tingkat 4–5.** Tingkat 1 `{jenis}-0000`; tingkat 2 `{jenis}-N000` (N = 1..9); tingkat 3 kode induk dengan tiga digit terakhir berurutan (`1-1001`..`1-1999`); tingkat 4 `{kode induk}.NN` (`1-1001.01`..`.99`); tingkat 5 `{kode induk}.NN` (`1-1001.01.01`). Panjang maksimal 13 karakter (batas kolom 20). Kapasitas: satu akar per jenis, 9 grup tingkat 2 per jenis, 999 akun tingkat 3 per grup, 99 per induk di tingkat 4 dan 5; bila penuh, backend menolak dengan pesan yang menyebut induknya. **Contoh:** akun baru di bawah 1-1000 → `1-1005`; anak pertama 1-1005 → `1-1005.01` | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | 37/39 kode DB dev berpola; `AccChartOfAccountConfiguration.cs` (`HasMaxLength(20)`) |
| `ACC-DEC-164` | Decision | **Kode otomatis bersifat final dan ditetapkan backend saat simpan.** **(1)** Layar menampilkan pratinjau, tetapi kode final dihitung di dalam transaksi dengan kunci per induk sehingga dua penyimpanan bersamaan tidak bentrok. **(2)** Kode tetap boleh diubah lewat Ubah Akun selama akun belum dipakai jurnal `Posted` (aturan yang ada). **(3)** Indeks unik `(LegalEntityId, AccountCode)` tetap menjadi pengaman terakhir | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | `AccChartOfAccountService.cs#UpdateAsync`; indeks unik |
| `ACC-DEC-165` | Decision | **C-03: grup COA = akun induk dalam hierarki.** Setiap akun yang punya anak (tidak menerima transaksi) adalah grup; mengunci grup (ACC-FIN-002) berarti mengunci seluruh turunannya. Tidak ada tabel grup terpisah; memakai `ParentAccountId` yang ada dan pohon yang sama dengan laporan keuangan. **Contoh:** kunci grup 1-1000 Kas dan Setara Kas → 1-1003, 1-1004, 1002, dan turunannya terkunci | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | Peta kemampuan `C-03`; `ACC-DEC-146` |
| `ACC-DEC-166` | Decision | **C-05: jenis akun anak wajib sama dengan induknya dan diwarisi otomatis.** **(1)** Saat akun dibuat di bawah induk, jenisnya mengikuti induk; jenis hanya dipilih untuk akun tingkat 1. **(2)** Backend menolak induk berjenis lain, termasuk saat memindah induk lewat Ubah Akun. **(3)** Aturan cadangan laporan `ACC-DEC-146` butir 5 tetap dipertahankan di kode laporan sebagai pengaman data lama/impor. **Akibat:** awalan kode otomatis (`ACC-DEC-163`) selalu cocok dengan jenisnya | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | 0 dari 39 akun beda jenis |
| `ACC-DEC-167` | Decision | **Klasifikasi laporan disimpan sebagai kolom di `AccChartOfAccount`, diwariskan dari leluhur terdekat.** **(1)** Klasifikasi utama hanya untuk Aset dan Liabilitas: Lancar / Tidak Lancar. Ekuitas, Pendapatan, dan Beban tetap dari `AccountType`. **(2)** Sub-klasifikasi khusus Aset Lancar: Kas dan Setara Kas, Investasi Jangka Pendek, Piutang, Persediaan, Aset Lancar Lainnya. **(3)** Keduanya boleh diisi di akun mana pun; akun tanpa isian memakai nilai leluhur terdekat; anak boleh menimpa. **(4)** Cash Ratio memakai Kas dan Setara Kas; Quick Ratio memakai Kas dan Setara Kas + Investasi Jangka Pendek + Piutang. **(5)** Tidak ada master COA kedua; butuh migration (kolom baru) yang **menunggu persetujuan Rizki**. **Contoh:** 1-1000 Kas dan Setara Kas diisi Lancar + Kas dan Setara Kas → 1-1003, 1-1004, 1002 ikut terklasifikasi | Rizki | `approved` (desain); migration menunggu persetujuan | Rizki, 25 November 2026 — `grill-me` | Keputusan tertulis Rizki bagian 1 ("evaluasi perluasan entity existing") |
| `ACC-DEC-168` | Decision | **Akun tanpa klasifikasi tetap boleh dipakai jurnal; laporan memberi peringatan dan rasio terkait berstatus tidak dapat dihitung.** Klasifikasi tidak ditebak dari nama akun maupun awalan kode, dan tidak diisi otomatis saat rilis. Neraca tetap tampil dengan peringatan "klasifikasi belum lengkap: N akun"; pengisian lewat layar Bagan Akun | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | Keputusan tertulis Rizki bagian 1 ("jangan menentukan klasifikasi berdasarkan nama akun atau hardcode awalan kode") |
| `ACC-DEC-169` | Decision | **Perubahan klasifikasi berlaku untuk semua periode; selalu memakai klasifikasi terkini.** Kolom kini dan pembanding dihitung dengan klasifikasi yang sama sehingga sebanding. Perubahan dicatat di log audit (siapa, kapan, nilai lama → baru) dan memakai hak Ubah Akun yang ada | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | — |
| `ACC-DEC-170` | Decision | **Kode historis tidak diubah.** **(1)** Kode di luar pola (`1002`, `4001`) dibiarkan; generator hanya membaca kode berpola saat mencari nomor berikutnya, tetapi tetap menolak bentrok dengan kode mana pun. **(2)** Impor bagan akun resmi rumah sakit (ekspor `gl_coa`) mempertahankan kode dari berkas, hanya divalidasi unik dan panjang ≤ 20; generator dipakai untuk akun yang dibuat lewat layar sesudahnya | Rizki | `approved` | Rizki, 25 November 2026 — `grill-me` | Keputusan tertulis Rizki bagian 2 ("jangan mengubah kode akun historis") |
| `ACC-DEC-171` | Decision | **Urutan pengerjaan dan batasan finishing lanjutan.** Urutan: (1) laba ditahan; (2) Amendment ACC-FIN-001; (3) 008-04 rasio; (4) ACC-FIN-013 anggaran dan fondasi target pendapatan; (5) 008-05 analisis target; (6) 008-06 pajak, bagian independen boleh paralel. Batasan: tanpa migration, `dotnet ef`, perubahan database, atau build tanpa persetujuan; FIN-0/FIN-1 tidak diubah di luar regresi atau dependency yang disetujui; tanpa commit, push, merge tanpa persetujuan; dependency lintas modul tidak ditandai selesai tanpa ratifikasi pihak terkait | Rizki | `approved` | Rizki, 25 November 2026 | Keputusan tertulis Rizki bagian 6–7 |
| `ACC-DEC-172` | Assumption | **Turunan desain kode otomatis (`design-business-module`, 25 November 2026).** **(1)** Nomor berikutnya = nomor terbesar yang sudah terpakai pada pola yang sama ditambah satu; celah tidak diisi ulang. **(2)** Induk yang kodenya di luar pola `X-0000`/`X-N000` — termasuk kode historis `1002` dan kode impor `gl_coa` enam digit — memberi anaknya bentuk `{kode induk}.NN`, di tingkat mana pun; kode hasil yang melewati 20 karakter ditolak. **(3)** Tingkat 1 hanya satu akar `{jenis}-0000` per jenis per badan hukum; akar kedua berjenis sama ditolak. **(4)** `POST` tetap menerima `AccountCode` yang diisi, sebagai jalur impor `ACC-DEC-170` butir 2; kosong berarti otomatis. Layar Tambah Akun tidak pernah mengirimnya. **(5)** Memindah induk lewat Ubah Akun tidak mengubah kode; kode tetap dapat diubah manual selama akun belum dipakai jurnal `Posted`. **(6)** Kunci penomoran: per induk untuk tingkat 3 ke bawah, per jenis untuk akar dan tingkat 2, karena kode tingkat 2 unik per jenis, bukan per induk. **Contoh:** di DB dev, 3-0000 punya 3-1000 dan 3-3000 → grup baru = `3-4000`, bukan `3-2000`; anak 1002 Kas Besar → `1002.01` | Agent (turunan `ACC-DEC-163`, `164`, `170`) | `approved` | Rizki, 25 November 2026 — `GATE-DESAIN-1125` | DB dev 25 November 2026 (`hasil-coa.json`); `02-backend-architecture.md` bagian 26.6 |
| `ACC-DEC-173` | Assumption | **Turunan desain klasifikasi laporan (`design-business-module`, 25 November 2026).** **(1)** Klasifikasi Lancar/Tidak Lancar hanya boleh diisi pada akun Aset dan Liabilitas; sub-klasifikasi hanya pada akun Aset yang klasifikasi efektifnya Lancar. Isian lain ditolak `400`. **(2)** Sub-klasifikasi diwariskan hanya selama klasifikasi efektif akun itu Lancar. **(3)** Perubahan klasifikasi atau pemindahan induk yang membuat turunan bersub-klasifikasi sendiri kehilangan klasifikasi Lancar ditolak `409` dengan menyebut kode turunannya. **(4)** Klasifikasi diisi di form Tambah Akun dan Perbarui Akun (bukan tombol tambahan di Rincian Akun, karena `AGENTS.md` frontend membatasi aksi rincian master data ke Kembali, Perbarui, Hapus). Di Perbarui, bagian klasifikasi dikirim utuh sebagai satu kelompok: kosong berarti "ikut leluhur"; permintaan lama yang tidak mengirim kelompok itu tidak mengubah klasifikasi. Perubahan nilai lama → baru dicatat log tersendiri. **(5)** "Klasifikasi belum lengkap" dihitung pada akun penerima transaksi berjenis Aset atau Liabilitas yang klasifikasi efektifnya kosong, atau yang Aset Lancar tanpa sub-klasifikasi efektif. Neraca hanya menghitung akun yang nilainya tidak nol pada salah satu kolom; saringan Bagan Akun tidak melihat saldo. **(6)** Susunan neraca tidak berubah: tidak dikelompokkan menjadi Lancar/Tidak Lancar pada amendment ini (`OQ-173-1`). **Contoh:** 1-1000 diisi Lancar + Kas dan Setara Kas. 1-1003 Kas Kecil diubah menjadi Tidak Lancar → diterima; sub-klasifikasi warisan Kas tidak lagi berlaku untuknya. Sebaliknya, bila 1-1004 Bank Operasional menyimpan sub-klasifikasi Kas sendiri, mengubah 1-1000 menjadi Tidak Lancar ditolak `409` "… turunan 1-1004 memakai sub-klasifikasi aset lancar …" | Agent (turunan `ACC-DEC-167`..`169`) | `approved` | Rizki, 25 November 2026 — `GATE-DESAIN-1125` | `02-backend-architecture.md` bagian 26.8 |

### Prosedur koreksi laba ditahan (untuk Rizki, lewat layar)

1. **Pengaturan Akuntansi** (`/corporate/accounting/configuration`, menu Akuntansi → Master Data → Pengaturan Akuntansi): pilih badan hukum PT Metropolitan Medical Centre, ganti akun laba ditahan dari 3-1001 Modal Disetor ke **3-3001 Laba Ditahan**, simpan. Periksa ringkasan menampilkan "3-3001 Laba Ditahan" berjenis Ekuitas.
2. **Koreksi `JT/2020/12/00001`**: buka Jurnal → rincian `JT/2020/12/00001` → Koreksi → pilih **Jurnal Penyesuaian**. Baris: Debit 3-1001 Modal Disetor Rp 60.000; Kredit 3-3001 Laba Ditahan Rp 60.000. Alasan: "Koreksi akun tujuan penutupan tahun 2020 dari Modal Disetor ke Laba Ditahan (ACC-DEC-158)". Tanggal mengikuti jurnal asal (31 Desember 2020; periode tutup sementara menerima `JP`).
3. Jurnal `JP` lahir **Menunggu Persetujuan** → disetujui pengguna lain (bukan pembuat) → disahkan.
4. Periksa neraca 2026-09: 3-1001 Rp 0, 3-3001 Rp 960.000, total ekuitas tetap Rp 3.230.000, seimbang. Laba rugi 2020 tidak berubah.
5. `JT/2019/12/00001` tidak perlu dikoreksi (sudah dibalik penuh). Tahun 2019 tetap belum ditutup dan **tidak dapat ditutup ulang** karena `CariJurnalPenutupAsync` (temuan `BE-ACC-FIN-008-03`).

### Skenario UAT tambahan

| # | Skenario | Hasil yang diharapkan | Keputusan |
|---:|---|---|---|
| F21 | Tutup tahun dengan laba; bandingkan saldo Modal Disetor sebelum dan sesudah `JT` disahkan | Modal Disetor tidak berubah | `158` |
| F22 | Tutup tahun dengan laba Rp X lalu tahun dengan rugi Rp Y | Laba Ditahan bertambah Rp X, lalu berkurang Rp Y | `158` |
| F23 | Neraca per akhir tahun sebelum dan sesudah `JT` disahkan | Total ekuitas sama; baris Laba Tahun Berjalan turun sebesar nilai yang naik di Laba Ditahan | `143`, `158` |
| F24 | Neraca tahun berikutnya | Laba tahun yang sudah ditutup hanya muncul di Laba Ditahan, tidak lagi di baris Laba Tahun Lalu Belum Ditutup maupun Laba Tahun Berjalan | `143`, `158` |

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `OQ-159-1` | Pemetaan anggaran Accounting dengan `PrcBudget` (dimensi, siapa sumber komitmen) | Rizki + owner Procurement | `IMPLEMENTATION` integrasi anggaran; **tidak** memblokir fondasi anggaran Accounting |
| `OQ-159-2` | Perlakuan pendapatan tanpa unit biaya pada target per unit; unit biaya atau pusat laba sebagai dimensi | Rizki + pemilik proses akuntansi | `LATER SLICE` — analisis per unit |
| `OQ-160-1` | Jenis pajak yang benar-benar berlaku dan akun pajaknya | PIC Pajak RS + owner Payroll, Finance, Billing, Medical Fee | ~~Cakupan A menunggu pemetaan akun; Cakupan B menunggu kontrak sumber~~ — **Cakupan A tertutup 2 Desember 2026** (`ACC-DEC-212`..`217`); Cakupan B diteruskan ke `OQ-218-1` |
| `OQ-167-1` | Persetujuan migration kolom klasifikasi di `AccChartOfAccount` | Rizki | **Tertutup 25 November 2026** — diizinkan Rizki lewat pertanyaan pilihan saat `plan-module-delivery`; migration dibuat dan diterapkan Rizki sendiri |
| `OQ-158-1` | Perbaikan `CariJurnalPenutupAsync` supaya `JT` yang sudah dibalik penuh tidak menahan penyusunan ulang | Rizki | Tidak memblokir pass ini; dicatat sebagai temuan |
| `OQ-173-1` | Perlukah neraca disusun terkelompok Aset Lancar / Aset Tidak Lancar / Liabilitas Jangka Pendek / Jangka Panjang memakai klasifikasi baru, atau tetap mengikuti hierarki bagan akun (`ACC-DEC-146`)? | Rizki + pemilik proses akuntansi | `LATER SLICE` — tidak memblokir Amendment ACC-FIN-001 maupun rasio 008-04 |

### Approval desain — `GATE-DESAIN-1125`

Rizki menyetujui desain Amendment ACC-FIN-001 pada 25 November 2026 ("saya setujui"), sesudah
`design-business-module`: `02-backend-architecture.md` bagian 26, `03-frontend-architecture.md` bagian 16,
`04-prd-to-mvp.md` bagian 31, `ACC-API-0.18`, `ACC-VALIDATION-0.13`, `ACC-PERMISSION-0.9`,
`erd/data-dictionary.md` bagian 21, `flowcharts/07-master-coa.md`, dan `testing/acceptance-test-matrix.md`
bagian 5. `ACC-DEC-172` dan `173` disahkan bersamaan. Izin migration (`OQ-167-1`) diberikan terpisah
pada hari yang sama.

### Tertutup oleh pass ini

`C-03` → `ACC-DEC-165`; `C-05` → `ACC-DEC-166` (aturan cadangan `ACC-DEC-146` butir 5 tetap sebagai pengaman); `U-05` → `ACC-DEC-161`, `167`; `C-02` → `ACC-DEC-159` (internal; ratifikasi lintas modul terbuka); `U-07` → `ACC-DEC-160` (arah; konfirmasi PIC Pajak terbuka).

## Finishing — rasio keuangan (ACC-FIN-008-04) — Amendment pass 26 November 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah FIN-2..FIN-4 (Amendment ACC-FIN-001) selesai 26 November 2026 |
| Pemicu | Rizki meminta lanjut ke task berikutnya; seluruh kartu siap di roadmap finishing revisi 2 sudah selesai, sisa `⛔ BE/FE-ACC-FIN-008-04` menunggu desain |
| Modul dan batas | Accounting. **Di dalam scope:** rumus dan status delapan rasio `ACC-DEC-161` per badan hukum dan periode, kolom pembanding, rincian perhitungan, layar, hak akses, unduhan, dan log. **Di luar scope:** target pendapatan (`008-05`, menunggu ACC-FIN-013); laporan pajak (`008-06`, `OQ-160-1`); ambang sehat/tidak sehat (ditolak `ACC-DEC-161` butir 9); neraca terkelompok (`OQ-173-1`). Batas dikonfirmasi Rizki |
| Bentuk blueprint | Tetap `SINGLE` |
| Source | `rizkiG` `26229ec7` + `BE-ACC-FIN-001-03` belum di-commit; `RizkiV2` `64ba2c07e` + `FE-ACC-FIN-001-03` belum di-commit. Capability map finishing (`1f353c45`) tidak dipakai untuk fakta di bawah; fakta diambil langsung dari source dan uji 26 November 2026 |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me` pilihan interaktif, delapan pertanyaan + konfirmasi scope; seluruhnya memilih opsi yang direkomendasikan |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Komponen Cash Ratio dan Quick Ratio sudah diputuskan: Cash = Kas dan Setara Kas; Quick = Kas dan Setara Kas + Investasi Jangka Pendek + Piutang | `ACC-DEC-167` butir 4 |
| Klasifikasi efektif dan jenis celah dihitung satu fungsi bersama | `AccChartOfAccountClassification.Hitung`; `ClassificationGapKind` (1 klasifikasi kosong, 2 sub-klasifikasi aset lancar kosong) |
| Neraca sudah menghitung total aset, liabilitas, ekuitas (termasuk dua baris laba hitungan), status seimbang, dan kolom pembanding akhir tahun buku lalu; pembanding tidak tersedia bila tahun buku lalu tidak ada | `AccGeneralLedgerService.FinancialStatement.cs#GetBalanceSheetAsync` |
| Laba rugi sudah menghitung pendapatan dan laba bersih periode dan YTD, tanpa jurnal `JT` dan pembaliknya | `#GetIncomeStatementAsync`, `#BarisTanpaTutupTahunAsync` |
| Neraca DB dev 2026-09: total aset Rp 3.230.000, liabilitas Rp 0, ekuitas Rp 3.230.000, seimbang; tahun buku 2025 tidak ada sehingga pembanding tidak tersedia; 1-3002 Persediaan Alat Kesehatan bersaldo Rp 900.000 tanpa klasifikasi | Uji `fin-001-03-20261126` (26 November 2026) |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-174` | Decision | **Batas scope rasio keuangan 008-04** sesuai tabel di atas. Target pendapatan, pajak, ambang, dan neraca terkelompok tidak dibahas di slice ini | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-175` | Decision | **Klasifikasi belum lengkap hanya menahan rasio yang terdampak.** **(1)** Ada akun Aset atau Liabilitas bersaldo (≠ 0 di kolom itu) dengan klasifikasi efektif kosong → Current, Quick, dan Cash Ratio kolom itu **tidak dapat dihitung**. **(2)** Hanya sub-klasifikasi aset lancar yang kosong → Current Ratio tetap dihitung; Quick dan Cash **tidak dapat dihitung**. **(3)** Debt to Asset, Debt to Equity, ROA, ROE, dan Net Profit Margin tidak terpengaruh klasifikasi. **(4)** Layar menyebut akun penyebabnya. **Contoh:** DB dev 2026-09 sesudah 1-1000 diklasifikasi Lancar · Kas → 1-3002 masih tanpa klasifikasi → Current/Quick/Cash tidak dapat dihitung, alasannya menyebut 1-3002; Debt to Asset tetap 0,00% | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-161` butir 7, `168` |
| `ACC-DEC-176` | Decision | **Dua kolom: kini dan akhir tahun buku lalu, sama dengan neraca.** Kolom kini = posisi akhir periode terpilih + laba YTD sampai akhir periode itu. Kolom pembanding = posisi akhir tahun buku lalu + laba setahun penuh tahun buku lalu. Tahun buku lalu tidak ada → seluruh kolom pembanding **tidak dapat dihitung** dengan alasan "Tahun buku {t} belum ada di sistem." **Contoh:** September 2026 → kini per 30 September 2026 dengan laba Januari–September 2026; pembanding per 31 Desember 2025 dengan laba Januari–Desember 2025 | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-144`, `161` butir 4 |
| `ACC-DEC-177` | Decision | **Saldo awal tahun ROA/ROE = posisi akhir tahun buku sebelumnya; bila tahun buku itu tidak ada di sistem, ROA/ROE tidak dapat dihitung.** Rasio lain tetap tampil. Berlaku sama untuk kolom pembanding: ROA/ROE pembanding membutuhkan posisi akhir dua tahun buku sebelumnya. **Contoh:** DB dev 2026-09, tahun 2025 tidak ada → ROA dan ROE kini berstatus tidak dapat dihitung, "Saldo awal tahun buku 2026 tidak tersedia: tahun buku 2025 belum ada di sistem." | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-161` butir 3–4 |
| `ACC-DEC-178` | Decision | **Utang = Total Liabilitas neraca; Ekuitas = Total Ekuitas neraca termasuk baris Laba Tahun Berjalan dan Laba Tahun Lalu Belum Ditutup.** Angka pembilang dan penyebut cocok dengan layar Neraca periode yang sama. Tidak ada pembeda utang berbunga | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-143` |
| `ACC-DEC-179` | Decision | **Format hasil.** Current, Quick, Cash, dan Debt to Equity dalam "kali" (contoh `1,25x`); Net Profit Margin, ROA, ROE, dan Debt to Asset dalam persen (contoh `12,50%`). Dua angka desimal, koma desimal, di layar maupun CSV | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-180` | Decision | **Menu sendiri "Rasio Keuangan" tepat sesudah Neraca**, rute `/corporate/accounting/financial-ratios`, pemilih periode seperti Neraca | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-152` |
| `ACC-DEC-181` | Decision | **Setiap rasio menampilkan rumus dalam kata-kata, nilai pembilang dan penyebut (Rp), hasil, serta status dan alasannya** bila N/A, tidak dapat dihitung, atau tidak sah. Tanpa tautan ke laporan lain pada slice ini | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-182` | Decision | **CSV dari backend + Cetak + log**, mengikuti laporan keuangan lain: CSV ber-BOM, pemisah `;`, koma desimal, anti CSV-injection; log `FinancialStatement.Ratio` saat dibuka dan `GeneralLedger.Export` saat diunduh; tanpa nominal di log | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-149`, `155` |
| `ACC-DEC-183` | Decision | **Hak `GeneralLedger : Read`**, sama dengan laporan keuangan lain; nol hak baru | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-150` |
| `ACC-DEC-184` | Assumption | **Turunan agent atas `ACC-DEC-161` dan keputusan di atas — disahkan bersama desain.** **(1) Rumus:** Current = Aset Lancar ÷ Liabilitas Lancar; Quick = (Kas dan Setara Kas + Investasi Jangka Pendek + Piutang) ÷ Liabilitas Lancar; Cash = Kas dan Setara Kas ÷ Liabilitas Lancar; Net Profit Margin = Laba Bersih YTD ÷ Total Pendapatan YTD (bagian Pendapatan laba rugi, sudah bersih dari akun kontra); ROA = Laba Bersih YTD ÷ rata-rata Total Aset awal tahun dan akhir periode; ROE = Laba Bersih YTD ÷ rata-rata Total Ekuitas awal tahun dan akhir periode; Debt to Asset = Total Liabilitas ÷ Total Aset; Debt to Equity = Total Liabilitas ÷ Total Ekuitas. Aset/Liabilitas Lancar dan komponennya dijumlah dari nilai milik setiap akun menurut klasifikasi efektifnya (`ACC-DEC-169`: klasifikasi terkini untuk kedua kolom). **(2) Status per rasio per kolom:** `Dihitung`; `N/A` (penyebut nol, `161` butir 5); `Tidak dapat dihitung` (klasifikasi `175`, saldo awal `177`, pembanding tidak ada `176`); `Tidak sah` (neraca kolom itu — atau posisi awal tahunnya untuk ROA/ROE — tidak seimbang, `161` butir 8; berlaku untuk tujuh rasio yang memakai angka neraca; Net Profit Margin tetap dihitung). Urutan bila beberapa berlaku: tidak dapat dihitung → tidak sah → N/A. **(3)** Ekuitas (atau rata-ratanya) negatif → ROE dan Debt to Equity tetap dihitung, dengan catatan "Ekuitas negatif; tafsirkan dengan hati-hati" (`161` butir 6). **(4)** Pembilang negatif (rugi) tetap dihitung, hasil negatif. **(5)** Tanpa saringan unit biaya, karena neraca tidak per unit (`ACC-DEC-147`) | Agent (turunan `161`, `167`, `175`..`178`) | `approved` | Rizki, 26 November 2026 — `GATE-DESAIN-1126` | `ACC-DEC-161`, `167`; source neraca/laba rugi |

### Acceptance criteria yang sudah dapat diuji (rasio)

| # | Kriteria | Keputusan |
|---|---|---|
| R1 | Klasifikasi lengkap dan liabilitas lancar nol → Current, Quick, dan Cash berstatus `N/A` (penyebut nol), bukan 0; Debt to Equity tetap dihitung `0,00x` karena penyebutnya ekuitas | `161` butir 5 |
| R2 | DB dev 2026-09 dengan 1-3002 tanpa klasifikasi → Current, Quick, Cash `Tidak dapat dihitung` dan alasannya menyebut 1-3002; Debt to Asset `0,00%` | `175`, `179` |
| R3 | Akun Aset Lancar bersaldo yang hanya kosong sub-klasifikasinya → Current dihitung; Quick dan Cash tidak dapat dihitung | `175` butir 2 |
| R4 | Tahun buku lalu tidak ada → kolom pembanding seluruhnya tidak dapat dihitung, dan ROA/ROE kolom kini tidak dapat dihitung | `176`, `177` |
| R5 | Pembilang dan penyebut Debt to Asset sama persis dengan Total Liabilitas dan Total Aset layar Neraca periode yang sama | `178`, `181` |
| R6 | Neraca tidak seimbang (simulasi) → tujuh rasio berstatus `Tidak sah`; Net Profit Margin tetap dihitung | `184` butir 2 |
| R7 | CSV memuat delapan baris rasio dengan format kali/persen dua desimal; log pembukaan dan unduhan tanpa nominal | `179`, `182` |

### Open question

Tidak ada butir terbuka yang memblokir desain 008-04. `OQ-173-1` (neraca terkelompok) tetap `LATER SLICE`.

### Langkah berikutnya

~~`design-business-module` (Amendment 008-04)~~ — selesai 26 November 2026; **approved** Rizki ("SAYA SETUJU") sebagai `GATE-DESAIN-1126`, termasuk `ACC-DEC-184`. `plan-module-delivery` selesai 26 November 2026: roadmap finishing revisi 3, kartu `BE-ACC-FIN-008-04` dan `FE-ACC-FIN-008-04` siap dikerjakan (`FIN-5`).

## Finishing — fondasi anggaran Accounting (ACC-FIN-013) — Amendment pass 26 November 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah `FIN-5` (rasio keuangan) selesai 26 November 2026 |
| Pemicu | Urutan `ACC-DEC-171` butir 4: fondasi anggaran sebelum analisis target pendapatan 008-05 |
| Modul dan batas | Accounting. **Di dalam scope:** anggaran per badan hukum × tahun buku × versi; baris per akun COA × unit biaya × bulan; alur pengajuan dan persetujuan; revisi berversi; layar isi dan lihat; impor CSV; target pendapatan = baris akun Pendapatan pada versi Disetujui yang berlaku. **Di luar scope:** laporan realisasi lawan target (008-05, slice berikutnya); CAPEX (ACC-FIN-014); OPEX rinci (015); konsolidasi anggaran (016); peringatan/blokir jurnal lewat anggaran (017); integrasi `PrcBudget` milik Procurement (`OQ-159-1`); target per unit (`OQ-159-2`). Batas dikonfirmasi Rizki |
| Bentuk blueprint | Tetap `SINGLE` (`ACC-DEC-186`) |
| Source | `rizkiG` `26229ec7` + pekerjaan 26 November belum di-commit; `RizkiV2` `64ba2c07e` + pekerjaan 26 November belum di-commit. Capability map finishing (`1f353c45`) dipakai untuk kepemilikan `PrcBudget`; fakta lain dicek ulang di source |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me` pilihan interaktif, dua belas pertanyaan termasuk scope dan bentuk; seluruhnya memilih opsi yang direkomendasikan |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Procurement punya `PrcBudget` (tahun × departemen × kategori barang × sumber dana, berversi, `WorkflowInstanceId`) dan `PrcBudgetCommitment`; dimensinya berbeda dari COA × unit biaya × bulan | `ProcurementManagement/Planning/Models/PrcBudget.cs`; peta kemampuan ACC-FIN-013, 017 |
| Unit biaya = `MstCostCenter` milik HR Master Data, berbadan hukum | `HumanResource/MasterData/Organization/Models/MstCostCenter.cs` |
| Jurnal ke akun Beban wajib unit biaya; Pendapatan boleh tanpa unit | `AccJournalService` (temuan uji `BE-ACC-FIN-008-02`) |
| Status periode: `Open` (Terbuka), `SoftClosed` (Tutup Sementara), `PendingClosingApproval`, `Closed` (Tutup Permanen) | `AccountingPeriod/Enums/AccountingPeriodStatus.cs` |
| Aturan empat mata sudah dipakai jurnal: penyetuju bukan pembuat | `AccJournalService#ApproveAsync` (`ACC-DEC-016`) |
| Belum ada entity anggaran di Accounting | Peta kemampuan ACC-FIN-013 (`Conflict`, arah ditutup `ACC-DEC-159`) |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-185` | Decision | **Batas scope fondasi anggaran ACC-FIN-013** sesuai tabel di atas. Laporan realisasi lawan target dirancang terpisah sebagai 008-05 sesudah fondasi ini | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-159`, `171` |
| `ACC-DEC-186` | Decision | **`blueprint_shape: SINGLE`, `shape_decided_by: USER_CONFIRMED`.** Rumpun anggaran lolos 4 dari 5 syarat pemecahan (status, hak akses, gelombang rilis, approval sendiri; bounded context masih Accounting), tetapi dirancang sebagai amendment di dokumen Accounting yang ada supaya puluhan berkas dan rujukan tidak dipindah | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-187` | Decision | **Yang dianggarkan hanya akun Pendapatan dan Beban.** Aset dan liabilitas (CAPEX) menunggu ACC-FIN-014 | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-188` | Decision | **Unit biaya wajib pada baris akun Beban, opsional pada baris akun Pendapatan** — sama dengan aturan jurnal, supaya anggaran beban selalu dapat dipasangkan dengan realisasinya per unit | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | Fakta jurnal beban |
| `ACC-DEC-189` | Decision | **Angka disimpan per bulan; layar menyediakan "isi tahunan, sebar rata 12 bulan"** yang masih dapat diubah per bulan. **Contoh:** Rp 1.000.000 setahun → Januari–November Rp 83.333, Desember Rp 83.337 | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-190` | Decision | **Alur Draft → Diajukan → Disetujui / Ditolak.** Penyetuju harus orang lain dari pengaju (empat mata) dan memegang hak setuju anggaran yang diatur admin di Akses Role. Penolakan wajib beralasan dan mengembalikan versi ke keadaan dapat diubah. Hanya satu versi Disetujui yang berlaku per badan hukum × tahun buku | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | `ACC-DEC-016` |
| `ACC-DEC-191` | Decision | **Revisi = versi baru; bulan tertutup terkunci.** Revisi menyalin versi berlaku menjadi Draft versi N+1 dan melewati persetujuan lagi. Sesudah disetujui, versi lama menjadi **Digantikan** dan tetap dapat dilihat. Angka bulan yang periodenya sudah ditutup tidak boleh berbeda dari versi berlaku, supaya target bulan lalu tidak berubah sesudah realisasinya diketahui | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-192` | Decision | **Pengisian lewat layar dan impor CSV templat.** Templat diunduh dari bagan akun badan hukum; unggahan divalidasi (akun, jenis, unit biaya, angka) dan **mengganti seluruh baris** versi Draft | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-193` | Decision | **Hak akses lewat Resource baru `Budget`** — modul akses baru di Akses Role dengan aksi Read, Create, Update, Approve, Delete; penyusun dan penyetuju dipisah lewat pencentangan admin, tanpa hardcode peran | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-194` | Decision | **Baris anggaran hanya untuk akun penerima transaksi yang aktif** saat baris dibuat; akun induk/grup tidak dianggarkan, totalnya dihitung di laporan | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-195` | Decision | **Butir menu "Anggaran" tingkat 1 di Akuntansi, tepat sesudah Rasio Keuangan**; pola daftar versi → rincian versi | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-196` | Decision | **Hapus hanya versi Draft atau Ditolak** (hapus lunak, tercatat log). Diajukan harus ditarik atau ditolak dulu; Disetujui dan Digantikan tidak pernah dihapus | Rizki | `approved` | Rizki, 26 November 2026 — `grill-me` | — |
| `ACC-DEC-197` | Assumption | **Turunan agent — disahkan bersama gerbang desain.** **(1)** Nilai baris ≥ 0, dibaca dalam arah saldo normal akun; akun kontra (mis. potongan pendapatan) dianggarkan positif dan mengurangi total kelompoknya. **(2)** Satu baris unik per versi × akun × unit biaya (unit kosong hanya untuk Pendapatan), berisi dua belas nilai bulan. **(3)** Versi Diajukan dapat **ditarik** kembali ke Draft oleh pengajunya. **(4)** Anggaran baru dapat dibuat hanya bila tahun buku itu sudah dibangkitkan (dua belas periode). **(5)** "Bulan tertutup" = periode berstatus selain Terbuka (Tutup Sementara, Menunggu Persetujuan Penutupan, Tutup Permanen). **(6)** Target pendapatan = jumlah baris akun Pendapatan pada versi Disetujui yang berlaku, per bulan. **(7)** Log mencatat buat, ubah, impor, ajukan, tarik, setujui, tolak, hapus, dengan nomor versi dan jumlah baris di teks pesan, **tanpa nominal** (`ACC-DEC-155`). **(8)** Sebar rata dibulatkan ke rupiah utuh, sisa pembulatan di Desember | Agent (turunan `185`..`196`) | `approved` — disahkan `GATE-DESAIN-1201` (Rizki, 1 Desember 2026) | — | — |

| `ACC-DEC-198` | Decision | **Service anggaran didaftarkan dengan tepat satu baris `AddScoped<AccBudgetService>()` di blok CORPORATE - ACCOUNTING `Program.cs`**, sama dengan tiga belas service Accounting lain (`02-backend-architecture.md` bagian 6). Tanpa seeder atau logika startup; seluruh kode lain tinggal di folder modul. Pengecualian sadar atas aturan 28 Agustus 2026 (aturan itu untuk perbaikan modul yang rusak, bukan service baru) | Rizki | `approved` | Rizki, 26 November 2026 — pertanyaan pilihan saat `design-business-module` | `Program.cs` baris 1422–1441 |
| `ACC-DEC-199` | Assumption | **Turunan desain anggaran — disahkan bersama gerbang desain.** **(1)** Paling banyak **satu versi dalam proses** (Draft, Diajukan, atau Ditolak) per badan hukum × tahun buku; versi pertama dibuat dengan "Buat Anggaran", versi berikutnya hanya lewat "Revisi" dari versi Disetujui. **(2)** Baris menyimpan dua belas kolom nilai bulan (bukan tabel nilai per bulan). **(3)** Menyimpan baris di layar atau impor CSV **mengganti seluruh baris** versi itu dalam satu transaksi (baris lama dihapus fisik, pola baris jurnal draft); versi yang pernah diajukan tidak pernah kehilangan baris karena hanya Draft/Ditolak yang boleh diubah. **(4)** Aturan bulan terkunci (`191`) diperiksa saat simpan **dan** saat ajukan, terhadap versi Disetujui yang berlaku; baris yang tidak ada di salah satu versi dihitung Rp 0. **(5)** Versi Ditolak dapat diubah dan diajukan ulang tanpa membuat versi baru. **(6)** Persetujuan versi N+1 dan perubahan versi N menjadi Digantikan terjadi dalam satu transaksi berkunci per badan hukum × tahun, dijaga index unik "satu Disetujui". **(7)** Unit biaya baris harus milik badan hukum yang sama, belum dihapus, dan aktif. **(8)** Impor CSV paling banyak 10.000 baris dan 2 MB; satu baris tidak sah menggagalkan seluruh impor dengan daftar galat per nomor baris (paling banyak 50 disebut). **(9)** Endpoint "target pendapatan berlaku" untuk 008-05 tidak dibuat di slice ini; dirancang bersama 008-05 | Agent (turunan `185`..`198`) | `approved` — disahkan `GATE-DESAIN-1201` (Rizki, 1 Desember 2026) | — | — |

### Acceptance criteria yang sudah dapat diuji (anggaran)

| # | Kriteria | Keputusan |
|---|---|---|
| A1 | Baris akun Aset/Liabilitas/Ekuitas ditolak; baris akun Beban tanpa unit biaya ditolak; baris akun Pendapatan tanpa unit diterima | `187`, `188` |
| A2 | Baris akun induk atau akun nonaktif ditolak | `194` |
| A3 | Pengaju tidak dapat menyetujui versinya sendiri; penolakan tanpa alasan ditolak | `190` |
| A4 | Menyetujui versi N+1 mengubah versi N menjadi Digantikan; hanya satu Disetujui per badan hukum × tahun | `190`, `191` |
| A5 | Versi revisi yang mengubah angka bulan berperiode bukan Terbuka ditolak saat diajukan | `191`, `197` butir 5 |
| A6 | Sebar rata Rp 1.000.000 → 11 × Rp 83.333 + Rp 83.337 | `189`, `197` butir 8 |
| A7 | Impor CSV mengganti seluruh baris Draft; baris tidak sah dilaporkan per nomor baris tanpa menyimpan apa pun | `192` |
| A8 | Versi Disetujui tidak dapat dihapus; Draft dapat dihapus | `196` |
| A9 | Tanpa hak `Budget : Approve` → `403` pada persetujuan | `193` |

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `OQ-159-1` | Pemetaan anggaran Accounting dengan `PrcBudget` | Rizki + owner Procurement | Tidak — integrasi di luar slice ini |
| `OQ-159-2` | Target pendapatan per unit | Rizki + pemilik proses akuntansi | Tidak — `LATER SLICE` |

### Langkah berikutnya

~~`design-business-module` (Amendment ACC-FIN-013)~~ — ditulis 26 November 2026 (manifest revisi 21); **approved** Rizki 1 Desember 2026 ("saya setujui desain anggaran") sebagai `GATE-DESAIN-1201`, termasuk `ACC-DEC-197`, `199`. Izin migration `AddAccountingBudget` diberikan saat `plan-module-delivery` 1 Desember 2026 (dibuat dan diterapkan Rizki sendiri). `plan-module-delivery` selesai 1 Desember 2026: roadmap finishing revisi 4, `BE-ACC-FIN-013-01`..`04` dan `FE-ACC-FIN-013-01`..`04` (`FIN-6`, `FIN-7`). Catatan lama: entity baru di Accounting (prefix `Acc`, butuh **migration** — izin Rizki
terpisah), arsitektur backend bagian 28, frontend bagian 18, PRD, kontrak, uji; lalu gerbang desain Rizki; lalu
`plan-module-delivery`.


## Finishing — analisis target pendapatan (008-05) — Amendment pass 2 Desember 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah fondasi anggaran ACC-FIN-013 (`013-01`..`04`) selesai dan di-push 1 Desember 2026 |
| Pemicu | Urutan `ACC-DEC-171` butir 4 dan `ACC-DEC-159` butir 6: 008-05 menunggu fondasi anggaran pendapatan; fondasinya kini ada |
| Modul dan batas | Accounting. **Di dalam scope:** laporan target lawan realisasi untuk akun **Pendapatan**, per badan hukum × akun COA × periode; target = baris akun Pendapatan pada versi anggaran Disetujui yang berlaku; realisasi = jurnal `Posted` dengan aturan Laba Rugi; selisih dan persentase capaian; layar, CSV, cetak, log. **Di luar scope:** anggaran Beban lawan realisasi (ACC-FIN-015); analisis per unit biaya (`OQ-159-2`); integrasi `PrcBudget` Procurement (`OQ-159-1`); perkiraan/forecast; pembanding tahun lalu; ambang warna capaian; endpoint target berlaku terpisah (`ACC-DEC-209`) |
| Bentuk blueprint | Tetap `SINGLE` (`ACC-DEC-186`) — tidak ditanyakan ulang |
| Source | `rizkiG` `9bf16814`, `RizkiV2` `48ca312a4`. Capability map finishing tercatat pada `1f353c45` (berpotensi basi); fakta di bawah dicek ulang langsung di source 2 Desember 2026 |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me` pilihan interaktif, delapan pertanyaan; seluruhnya memilih opsi yang direkomendasikan |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Versi anggaran Disetujui paling banyak satu per badan hukum × tahun buku (index unik); revisi tidak mengubah bulan berperiode bukan Terbuka | `AccBudgetConfiguration` (index "satu Disetujui"); `AccBudgetService.Revision.cs` (`VAL-BGT-10`) |
| Baris anggaran Pendapatan boleh tanpa unit biaya atau dengan unit; nilai bertanda lewat `NilaiBertanda` (akun kontra mengurangi) | `AccBudgetService.cs`, `AccBudgetService.Lines.cs` |
| Laba Rugi menghitung realisasi per periode dan kumulatif (YTD) dari jurnal `Posted`, tanpa jurnal penutup `JT`, dengan hierarki COA dan akun nol disembunyikan | `AccGeneralLedgerService.FinancialStatement.cs`; `ACC-DEC-143`, `149` |
| `[AccessPermission]` hanya dapat dipasang satu per action (`AttributeUsage` tanpa `AllowMultiple`); hak kedua diperiksa lewat `AccessPermissionService`, pola yang sudah dipakai `BudgetController#AmbilIzinAsync` | `Attributes/AccessPermissionAttribute.cs`; `BudgetController.cs` |
| Laporan keuangan lain: CSV backend format `AccLedgerCsv`, cetak dari layar, log baca/unduh tanpa nominal | `ACC-DEC-155`, `182` |
| Menu Akuntansi sekarang: … Laba Rugi, Neraca, Rasio Keuangan, Anggaran | Sidebar `RizkiV2` `48ca312a4` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-200` | Decision | **Batas scope 008-05: target lawan realisasi akun Pendapatan saja**, per badan hukum × akun COA × periode, sesuai tabel di atas. Anggaran Beban lawan realisasi menunggu ACC-FIN-015; analisis per unit tetap `OQ-159-2` | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-159` butir 3, 5 |
| `ACC-DEC-201` | Decision | **Kolom waktu.** Pengguna memilih tahun buku dan bulan. Per akun tampil: target, realisasi, selisih, capaian % untuk **bulan terpilih**; target, realisasi, selisih, capaian % **kumulatif Januari s.d. bulan terpilih**; **target setahun** dan **sisa target** (target setahun − realisasi kumulatif). Contoh: Juli 2027, akun 4001 target Rp 100 juta per bulan, realisasi Juli Rp 92 juta dan Januari–Juli Rp 690 juta → bulan 92,00 %, kumulatif 98,57 %, sisa target Rp 510 juta | Rizki | `approved` | Rizki, 2 Desember 2026 | Pola periode + YTD Laba Rugi (`ACC-DEC-146`) |
| `ACC-DEC-202` | Decision | **Realisasi = aturan Laba Rugi persis:** jurnal `Posted` saja, tanpa jurnal penutup `JT`, nilai bertanda (akun kontra pendapatan mengurangi). Realisasi bulan dan kumulatif per akun wajib sama dengan Laba Rugi periode yang sama | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-143`; `ACC-DEC-159` butir 3 |
| `ACC-DEC-203` | Decision | **Susunan baris: hierarki COA gabungan.** Akun Pendapatan yang punya target **atau** realisasi tampil dalam hierarki induk dengan subtotal, seperti Laba Rugi; akun bernilai nol di semua kolom disembunyikan. Realisasi pada akun tanpa target tampil dengan target Rp 0 dan capaian "—". Target beberapa unit biaya pada akun yang sama dijumlah ke akun itu. Total Pendapatan laporan sama dengan Total Pendapatan Laba Rugi | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-149`; `ACC-DEC-159` butir 5 |
| `ACC-DEC-204` | Decision | **Target dari versi berlaku saja.** Target selalu versi yang saat ini Disetujui; nomor versinya disebut di kepala laporan ("Target: Anggaran 2027 versi 2"). Versi Digantikan tidak dapat dipilih. Bila tahun itu belum punya versi Disetujui: laporan tetap terbuka, realisasi tampil, kolom target kosong, dengan catatan "Belum ada anggaran disetujui untuk 2027." | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-159` butir 3; `ACC-DEC-191` |
| `ACC-DEC-205` | Decision | **Capaian tanpa ambang.** Capaian = realisasi ÷ target × 100, dua desimal; target ≤ 0 → capaian "—". Selisih = realisasi − target (positif = melampaui target). Tidak ada warna atau status ambang sampai ada kebijakan rumah sakit tertulis | Rizki | `approved` | Rizki, 2 Desember 2026 | — |
| `ACC-DEC-206` | Decision | **Hak akses: wajib `GeneralLedger : Read` dan `Budget : Read`.** Atribut `[AccessPermission("GeneralLedger", "Read")]` di action; `Budget : Read` diperiksa di dalam lewat `AccessPermissionService`. Tanpa salah satunya → `403`. Tidak ada Resource baru di Akses Role | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-152`, `193`; fakta `AccessPermissionAttribute` |
| `ACC-DEC-207` | Decision | **Menu "Target Pendapatan" sesudah Anggaran** di menu Akuntansi, rute sendiri `/corporate/accounting/revenue-targets` | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-195` |
| `ACC-DEC-208` | Decision | **Ekspor, cetak, log sama dengan laporan keuangan lain:** CSV dari backend (format `AccLedgerCsv`), cetak dari layar, log baca dan unduh berisi badan hukum, tahun, bulan, dan versi target — tanpa nominal | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-155`, `182` |
| `ACC-DEC-209` | Decision | **`ACC-DEC-199` butir 9 ditutup tanpa endpoint terpisah.** Target berlaku cukup dibaca lewat endpoint laporan 008-05. Endpoint baca target berlaku untuk modul lain baru dibuat bila ada konsumen nyata (mis. ratifikasi `OQ-159-1` atau beranda) | Rizki | `approved` | Rizki, 2 Desember 2026 | `ACC-DEC-199` butir 9 |
| `ACC-DEC-210` | Assumption | **Turunan desain 008-05 — disahkan bersama gerbang desain.** **(1)** Periode mengikuti Laba Rugi: bentuk kode salah ditolak `400`, periode yang belum dibangkitkan `404` *(dikoreksi saat desain 2 Desember 2026; semula tertulis `422`, tidak sesuai source `SiapkanPeriodeLaporanAsync`)*; bulan yang belum berjalan boleh dipilih (realisasi Rp 0). **(2)** Target dan realisasi memakai nilai bertanda yang sama (`NilaiBertanda`) sehingga akun kontra pendapatan konsisten di kedua sisi. **(3)** Subtotal induk dan Total Pendapatan menjumlah target dan realisasi anak; capaian induk dihitung dari jumlah itu, bukan rata-rata capaian anak. **(4)** Badan hukum mengikuti penjaga badan hukum utama Accounting yang sama dengan laporan lain. **(5)** Laporan hanya membaca; tidak menyimpan hasil hitungan | Agent (turunan `200`..`209`) | `approved` — disahkan `GATE-DESAIN-1202` (Rizki, 2 Desember 2026) | — | — |

### Acceptance criteria yang sudah dapat diuji (target pendapatan)

| # | Kriteria | Keputusan |
|---|---|---|
| T1 | Realisasi bulan dan kumulatif setiap akun, serta Total Pendapatan, sama persis dengan Laba Rugi periode yang sama | `202`, `203` |
| T2 | Kepala laporan menyebut versi target berlaku; versi Digantikan tidak pernah dipakai | `204` |
| T3 | Tahun tanpa versi Disetujui: laporan terbuka, target kosong, catatan "Belum ada anggaran disetujui untuk {tahun}." | `204` |
| T4 | Akun dengan realisasi tanpa target tampil dengan target Rp 0 dan capaian "—"; akun nol di semua kolom tidak tampil | `203`, `205` |
| T5 | Contoh `ACC-DEC-201`: bulan 92,00 %, kumulatif 98,57 %, sisa target Rp 510.000.000 | `201`, `205` |
| T6 | Tanpa `GeneralLedger : Read` atau tanpa `Budget : Read` → `403` | `206` |
| T7 | Akun Beban tidak pernah tampil | `200` |
| T8 | CSV berformat `AccLedgerCsv`; log baca/unduh tanpa nominal | `208` |

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `OQ-159-1` | Pemetaan anggaran Accounting dengan `PrcBudget` | Rizki + owner Procurement | Tidak — di luar 008-05 |
| `OQ-159-2` | Target pendapatan per unit | Rizki + pemilik proses akuntansi | Tidak — `LATER SLICE` |

Tidak ada butir terbuka yang memblokir desain 008-05.

### Langkah berikutnya

~~`design-business-module` (Amendment 008-05)~~ — ditulis 2 Desember 2026 (manifest revisi 22; backend bagian 29, frontend bagian 19, PRD bagian 34, `ACC-API-0.21`, `ACC-VALIDATION-0.16`, `ACC-PERMISSION-0.12`, `F69`..`F79`), **approved** Rizki 2 Desember 2026 ("saya setujui desain 008-05") sebagai `GATE-DESAIN-1202`, termasuk `ACC-DEC-210`. `plan-module-delivery` selesai 2 Desember 2026: roadmap finishing revisi 5, kartu
`BE-ACC-FIN-008-05` dan `FE-ACC-FIN-008-05` siap dikerjakan (`FIN-8`).

## Finishing — laporan pajak (008-06), penutupan `OQ-160-1` — Amendment pass 2 Desember 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah 008-05 selesai BE + FE dan di-push 2 Desember 2026 (`rizkiG` `1d99e57e`, `RizkiV2` `f9d02ae54`) |
| Pemicu | Sisa terakhir ACC-FIN-008 adalah ⛔ `BE/FE-ACC-FIN-008-06`, terblokir `OQ-160-1`: akun pajak yang berlaku (Cakupan A) dan kontrak sumber data transaksi (Cakupan B) — `ACC-DEC-160` |
| Modul dan batas | Accounting. **Di dalam scope:** Cakupan A — Laporan Akun Pajak Internal dari buku besar, dikunci sampai siap desain; Cakupan B — **kontrak sumber data saja** (modul mana mengirim data apa, lewat jalur apa). **Di luar scope:** desain layar dan endpoint Cakupan B (tetap ⛔ sampai owner modul sumber meratifikasi kontrak); Coretax, e-Bupot, dan SPT resmi; menghitung ulang pajak; aturan internal Finance, Payroll, Billing, dan Medical Fee |
| Bentuk blueprint | Tetap `SINGLE` (`ACC-DEC-186`) — tidak ditanyakan ulang |
| Source | `rizkiG` `1d99e57e`, `RizkiV2` `f9d02ae54`. Capability map finishing tercatat pada `1f353c45` (berpotensi basi); fakta di bawah dicek ulang langsung di source dan lewat API baca-saja 2 Desember 2026 |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting. PIC Pajak RS dan owner modul sumber untuk ratifikasi kontrak Cakupan B |
| Cara wawancara | `grill-me` pilihan interaktif, satu pertanyaan per giliran |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Bagan akun DB dev: 48 akun, **nol akun pajak** (tidak ada akun bernama pajak, PPh, PPN, atau tax). Liabilitas hanya 2-1000 Utang Usaha (2-1001 Utang Pemasok, 2-1002 Utang Jasa Medis Dokter) | `GET /chart-of-accounts` baca-saja, `test-with-agy/accounting/fin-008-06-20261202/01-hasil-akun-pajak.json` |
| Jenis kejadian DB dev 8, aturan posting 4; tidak satu pun untuk pajak | sama (`/event-types`, `/posting-rules`) |
| Kode Accounting tidak menyimpan atau menandai pajak sama sekali | `Areas/Corporate/AccountingManagement` — nol referensi pajak |
| Finance: `FinReceiptDeduction` (jenis `PPH23`, `BANK_ADMIN_FEE`, `OTHER`; menyimpan `ChartOfAccountId`, nomor referensi, baris pembalik) dan `FinPaymentDeduction` (jenis `PPH21`, `KASBON`, `PATIENT_DEBT`, `SITTING_FEE`, `KSO`, `IURAN`, `OTHER`) | `FinanceManagement/Collection/Models/FinReceiptDeduction.cs`; `Payable/Models/FinPaymentDeduction.cs` |
| Kode kejadian pajak Finance ke Accounting: `PPN-MASUKAN-PEMBELIAN`, `PPN-MASUKAN-RETUR-PEMBELIAN`, `POTONGAN-PPH23-PIUTANG`, `PEMBALIKAN-POTONGAN-PPH23-PIUTANG`. Akun debit PPN Masukan diratifikasi "ditetapkan di G2 bersama pemilik pajak RS" | `FinAccountingEventOutbox.cs`; `contracts/cross-module-contract.md` (`ACC-DEC-103`) |
| Payroll punya mesin PPh 21/26 sendiri (profil pajak pegawai `PrlTax`, kebijakan `PrlTaxPolicy`, rujukan resmi PP 58/2023 + PMK 168/2023) | `PayrollManagement/Services/PayrollTaxCalculationService.cs`, `PayrollTaxOfficialReferenceProvider.cs` |
| Billing punya master `MstTaxRule` (kode, tarif, pembulatan, masa berlaku) dan komponen `TAX` di perhitungan tagihan | `BillingManagement/MasterData/Models/MstTaxRule.cs`; `BillingCalculationService.cs` |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-211` | Decision | **Batas scope pass 008-06: Cakupan A dikunci sampai siap desain; Cakupan B hanya kontraknya.** Cakupan B tetap ⛔ sampai owner Finance, Payroll, dan Billing meratifikasi kontrak sumber yang diputuskan di pass ini. Di luar scope sesuai tabel di atas | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-160` |
| `ACC-DEC-212` | Decision | **Akun pajak ditandai lewat kolom opsional "Jenis Pajak" di Bagan Akun (`AccChartOfAccount`).** **(1)** Diisi lewat form Tambah Akun dan Perbarui Akun, pola yang sama dengan klasifikasi laporan (`ACC-DEC-167`, `173`). **(2)** Akun tanpa isian bukan akun pajak; jenis pajak tidak pernah ditebak dari nama atau kode akun (`ACC-DEC-168`). **(3)** Laporan Cakupan A memuat semua akun bertanda. **(4)** Butuh migration satu kolom di `AccChartOfAccount`, dibuat dan diterapkan Rizki sendiri; izinnya diminta terpisah saat `plan-module-delivery`. **Contoh:** 2-2001 Utang PPh 21 diberi Jenis Pajak = PPh 21 → masuk rekap kelompok PPh 21 | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | Fakta nol akun pajak dan nol penanda pajak di atas |
| `ACC-DEC-213` | Decision | **Pilihan Jenis Pajak berupa daftar tetap sembilan butir:** PPh 21, PPh 22, PPh 23, PPh 4(2), PPh 26, PPh 25/29 (Badan), PPN Masukan, PPN Keluaran, Pajak Lainnya. **(1)** Tujuh jenis `ACC-DEC-160` butir 3 ditambah PPh badan beserta angsurannya dan "Pajak Lainnya" untuk PBB atau pajak daerah. **(2)** Jenis yang tidak punya akun bertanda tidak tampil di laporan; jenis yang benar-benar berlaku ditentukan PIC Pajak RS lewat penandaan akun, bukan lewat kode. **(3)** Menambah jenis baru = ubah kode | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-160` butir 3 |
| `ACC-DEC-214` | Decision | **Jenis Pajak hanya boleh diisi pada akun Aset atau Liabilitas yang menerima transaksi, per akun, tanpa pewarisan.** **(1)** Isian pada akun Ekuitas, Pendapatan, Beban, atau akun grup (punya anak / tidak menerima transaksi) ditolak `400`. **(2)** Tidak ada pewarisan dari induk; satu grup Utang Pajak lazimnya berisi beberapa jenis. **(3)** Beban pajak (PPN tak dapat dikreditkan, Beban PPh Badan) tidak masuk rekap; tetap terbaca di Laba Rugi. **Contoh:** 2-2001 Utang PPh 21 (Liabilitas, menerima transaksi) → boleh; 5-2004 Beban PPh Badan → ditolak `400`; grup 2-2000 Utang Pajak → ditolak `400` | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | — |
| `ACC-DEC-215` | Decision | **Bentuk rekap Cakupan A: per masa pajak (satu bulan), dikelompokkan per Jenis Pajak.** **(1)** Pengguna memilih tahun buku dan bulan. **(2)** Baris dikelompokkan per Jenis Pajak dengan subtotal per jenis; di dalamnya per akun: Saldo Awal, Debit, Kredit, Saldo Akhir. **(3)** Angka dari jurnal `Posted` saja, sama dengan Buku Besar dan Neraca untuk akun dan bulan yang sama. **(4)** Kode akun menaut ke Buku Besar akun itu untuk bulan yang sama. **(5)** Judul laporan tidak memakai kata SPT atau laporan pajak resmi (`ACC-DEC-160` butir 1). **Contoh:** Juli 2027, kelompok PPh 21 → 2-2001 Utang PPh 21: saldo awal Rp 12.000.000, debit (setor) Rp 12.000.000, kredit (potong) Rp 13.000.000, saldo akhir Rp 13.000.000 | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | Pola Buku Besar `ACC-DEC-141`..`157` |
| `ACC-DEC-216` | Decision | **Hak akses Cakupan A tanpa Resource baru.** **(1)** Rekap dibuka dengan `GeneralLedger : Read`, sama dengan Buku Besar, Laba Rugi, Neraca, dan Rasio; tanpa hak itu → `403`. **(2)** Mengisi atau mengubah Jenis Pajak memakai hak Tambah/Ubah Akun Bagan Akun yang ada. **(3)** Perubahan Jenis Pajak dicatat di log audit dengan nilai lama → baru di teks pesan (pola `ACC-DEC-169`; ingat LoggerService mengabaikan muatan objek) | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-152`, `183`; fakta saldo akun pajak sudah terbaca di Buku Besar |
| `ACC-DEC-217` | Decision | **Menu "Rekap Akun Pajak" sesudah Target Pendapatan, rute `/corporate/accounting/tax-account-summary`.** CSV dari backend (format `AccLedgerCsv`), cetak dari layar, log baca dan unduh berisi badan hukum, tahun, dan bulan — tanpa nominal (pola `ACC-DEC-208`). Nama tidak memakai kata SPT atau laporan pajak resmi | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-160` butir 1, `207`, `208` |
| `ACC-DEC-218` | Decision | **Kontrak Cakupan B — jalur: antarmuka baca yang disediakan dan dimiliki tiap modul sumber.** **(1)** Finance, Payroll, dan Billing (serta pemilik pembayaran jasa dokter sesuai `C-01`) masing-masing menyediakan satu antarmuka baca "transaksi pajak per badan hukum × masa" dengan bentuk data yang sama. **(2)** Accounting hanya membaca saat laporan dibuka; tidak menyimpan salinan data pajak. **(3)** Kejadian akuntansi yang sudah berjalan tetap hanya membawa nilai jurnal dan tidak diperluas untuk detail pajak. **(4)** Accounting tidak meng-query tabel internal modul lain. **(5)** Bila antarmuka satu modul tidak tersedia, laporan menyebut sumber itu tidak tersedia, bukan menampilkan nol. **Konsekuensi:** tiap modul sumber butuh satu task antarmuka di roadmap modulnya sendiri; ratifikasi owner wajib sebelum Cakupan B dirancang | Rizki (sisi Accounting); owner Finance, Payroll, Billing untuk ratifikasi | `approved` (sisi Accounting); lintas modul `draft` sampai diratifikasi | Rizki, 2 Desember 2026 — `grill-me` | Fakta kejadian pajak hanya membawa nilai jurnal; `ACC-DEC-160` butir 4 |
| `ACC-DEC-219` | Decision | **Kontrak Cakupan B — isi wajib per transaksi pajak (set lengkap, identitas tersamar).** **(1)** Tanggal transaksi dan masa pajak. **(2)** Nomor dan jenis dokumen sumber. **(3)** Jenis pajak memakai sembilan kode `ACC-DEC-213`. **(4)** Arah: dipotong/dipungut RS · dipotong pihak lain atas RS · dibayar sendiri. **(5)** DPP (kosong bila transaksi memang tidak punya DPP). **(6)** Tarif yang benar-benar dipakai transaksi — Accounting tidak menghitung ulang (`ACC-DEC-160` butir 4). **(7)** Nilai pajak. **(8)** Status: aktif / dibatalkan / koreksi, dengan rujukan ke transaksi asal. **(9)** Status setor, tanggal setor, dan NTPN. **(10)** Nomor bukti potong/pungut. **(11)** Nomor jurnal Accounting terkait. **(12)** Nama pihak dan NPWP/NIK **disamarkan** (hanya 4 digit akhir tampil); nilai utuh tidak keluar dari modul sumber. Butir yang belum dimiliki modul sumber dikirim kosong dengan alasan, bukan diisi dummy | Rizki (sisi Accounting); owner modul sumber untuk ratifikasi | `approved` (sisi Accounting); lintas modul `draft` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-160` butir 1, 4 |
| `ACC-DEC-220` | Decision | **Pemilik data penyetoran dan bukti potong.** **(1)** Penyetoran pajak ke negara adalah pembayaran kas keluar dan dicatat **Finance** beserta tanggal setor, NTPN, jenis, dan masa yang disetor; satu setoran boleh menutup beberapa sumber. **(2)** Bukti potong/pungut dimiliki **modul yang memotong/memungut**: Payroll untuk PPh pegawai, Finance untuk potongan saat pembayaran atau penerimaan, pemilik pembayaran jasa dokter sesuai `C-01`, Billing untuk PPN Keluaran. **(3)** Accounting hanya membaca keduanya lewat antarmuka `ACC-DEC-218`; tidak menyimpan register setoran sendiri. **(4)** Selama modul sumber belum mencatatnya, kolom setor dan bukti potong kosong dengan alasan "belum dicatat modul sumber"; status setor tidak pernah diturunkan dari saldo buku besar | Rizki (sisi Accounting); Yasmin (Finance), owner Payroll, owner Billing untuk ratifikasi | `approved` (sisi Accounting); lintas modul `draft` | Rizki, 2 Desember 2026 — `grill-me` | Fakta nol NTPN/bukti potong di source; `ACC-DEC-160` butir 4 |
| `ACC-DEC-221` | Decision | **Aturan rekonsiliasi Cakupan B: total per jenis pajak × masa, dengan telusur transaksi.** **(1)** Per jenis × masa: total nilai pajak dari seluruh modul sumber dibandingkan mutasi akun bertanda jenis itu (`ACC-DEC-212`) di buku besar bulan yang sama — sisi kredit untuk arah "dipotong/dipungut RS", sisi debit untuk "dipotong pihak lain atas RS" dan PPN Masukan. **(2)** Cocok hanya bila selisih Rp 0; tidak ada toleransi. **(3)** Bila tidak cocok, tampil dua daftar: transaksi sumber yang tidak punya jurnal terkait, dan baris jurnal akun pajak yang tidak dirujuk transaksi sumber mana pun (mis. jurnal manual). **(4)** Tidak ada jurnal koreksi otomatis; koreksi lewat mekanisme jurnal yang ada. **(5)** Transaksi berstatus dibatalkan tidak dihitung; koreksi dihitung dengan nilai bertanda. **Contoh:** PPh 21 Juli 2027: Payroll Rp 13.000.000 + jasa dokter Rp 2.000.000 = Rp 15.000.000; kredit 2-2001 Juli Rp 14.500.000 → tidak cocok, selisih Rp 500.000; daftar pertama memuat satu slip jasa dokter Rp 500.000 tanpa jurnal terkait | Rizki (sisi Accounting) | `approved` (sisi Accounting); bergantung ratifikasi `218`..`220` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-160` butir 1 |
| `ACC-DEC-222` | Decision | **Kontrak Cakupan B disampaikan dalam satu surat `evidence/20`, dikirim Rizki.** Penerima: Yasmin (Finance), owner Payroll, owner Billing, pemilik pembayaran jasa dokter (`C-01`); tembusan PIC Pajak RS. Isi: bentuk antarmuka bersama (`218`), isi wajib 12 butir (`219`), pemilik setoran dan bukti potong (`220`), aturan rekonsiliasi (`221`), tabel **usulan** pemilik per jenis pajak, dan pertanyaan per owner. Nomor 19 sudah dipakai (`19-finishing-005-008-requirement-completeness-gate.md`) | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | Pola `evidence/14`, `16`, `18` |
| `ACC-DEC-223` | Decision | **Kartu 008-06 = Cakupan A; Cakupan B menjadi kartu `008-07` ⛔.** **(1)** Saat `plan-module-delivery`: `BE/FE-ACC-FIN-008-06` berisi Jenis Pajak di Bagan Akun + Rekap Akun Pajak dan siap dikerjakan sesudah desain di-approve; `BE/FE-ACC-FIN-008-07` berisi Cakupan B, ⛔ menunggu ratifikasi `evidence/20`. **(2)** Ini bukan task baru: Cakupan B sudah bagian 008-06 sejak `ACC-DEC-160`. **(3)** Status ACC-FIN-008 sesudah 008-06 selesai: "selesai kecuali 008-07 (menunggu lintas modul)" — tidak ditandai selesai penuh | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `roadmap/backend-roadmap-finishing.md` (ACC-FIN-008 tidak boleh ditandai selesai sebelum 008-06) |
| `ACC-DEC-224` | Assumption | **Turunan desain 008-06 Cakupan A (`design-business-module`, 2 Desember 2026) — menunggu pengesahan bersama gerbang desain.** **(1) Tanda saldo:** Saldo Awal dan Saldo Akhir mengikuti jenis akun, sama dengan Neraca — Aset = debit − kredit, Liabilitas = kredit − debit; kolom Debit dan Kredit mentah, sama persis dengan Buku Besar. Buku Besar menulis saldo sebagai debit − kredit, sehingga saldo akun Liabilitas di Buku Besar bernilai sama dengan tanda terbalik. **(2) Pengelompokan dan subtotal:** kelompok = Jenis Pajak × jenis akun, urut daftar `ACC-DEC-213` lalu Aset sebelum Liabilitas; subtotal per kelompok. Jenis pajak yang punya akun Aset **dan** Liabilitas (mis. PPh 23 dibayar dimuka dan Utang PPh 23) tampil sebagai dua kelompok, karena menjumlah saldo aset dan utang tidak bermakna. Ini merinci "subtotal per jenis" `ACC-DEC-215` butir 2. Tidak ada total keseluruhan. **(3) Akun yang tampil:** seluruh akun bertanda, walau keempat nilainya nol — supaya "nol" tidak tertukar dengan "belum ditandai"; kecuali akun **nonaktif** yang keempat nilainya nol. **(4) Akun bertanda tidak boleh menjadi induk:** memberi akun turunan pada akun bertanda Jenis Pajak (tambah anak atau pindah induk ke bawahnya) ditolak `409` sampai Jenis Pajaknya dikosongkan, karena sistem otomatis mematikan "menerima transaksi" pada induk; Ubah Akun yang mematikan "menerima transaksi" sambil mempertahankan Jenis Pajak ditolak `400`. **(5) Bentuk isian:** kelompok opsional `Tax` di `POST`/`PUT` Bagan Akun, pola kelompok `Classification` (`ACC-DEC-173` butir 4): tidak dikirim = tidak berubah; dikirim dengan `taxType: null` = dikosongkan. **(6) Periode:** mengikuti Laba Rugi — bentuk salah `400`, tidak ada `404`, status periode tidak diperiksa. **(7)** Rekap hanya membaca dan tidak disimpan. **(8)** Badan hukum tanpa satu pun akun bertanda: `200`, kelompok kosong, catatan yang mengarahkan ke Bagan Akun | Agent (turunan `212`..`217`) | `approved` | Rizki, 2 Desember 2026 — `GATE-DESAIN-1202B` | `02-backend-architecture.md` bagian 30; fakta `JadikanIndukTanpaTransaksi`, `NilaiMenurutJenis`, `GetMovementSummaryAsync` |

### Acceptance criteria yang sudah dapat diuji (Cakupan A)

| # | Kriteria | Keputusan |
|---|---|---|
| P1 | Akun Liabilitas/Aset penerima transaksi dapat diberi, diubah, dan dikosongkan Jenis Pajaknya lewat Tambah/Perbarui Akun; perubahan tercatat di log dengan nilai lama → baru di teks pesan | `212`, `216` |
| P2 | Jenis Pajak pada akun Ekuitas, Pendapatan, Beban, atau akun grup ditolak `400` | `214` |
| P3 | Pilihan Jenis Pajak tepat sembilan butir `ACC-DEC-213` | `213` |
| P4 | Rekap per tahun + bulan hanya memuat akun bertanda, dikelompokkan per jenis dengan subtotal; akun tanpa tanda tidak pernah tampil walau namanya mengandung "pajak" | `212`, `215` |
| P5 | Saldo Awal, Debit, Kredit, Saldo Akhir tiap akun sama persis dengan Buku Besar akun itu untuk bulan yang sama | `215` |
| P6 | Tanpa `GeneralLedger : Read` → `403` | `216` |
| P7 | CSV berformat `AccLedgerCsv`; log baca/unduh tanpa nominal; judul tidak memuat kata SPT | `217` |

Cakupan B belum punya kriteria uji yang berlaku; kriteria rekonsiliasi `ACC-DEC-221` (contoh selisih Rp 500.000) baru diuji sesudah ratifikasi dan desain 008-07.

### Catatan untuk uji

DB dev tidak punya akun pajak. Saat uji `BE-ACC-FIN-008-06`, agent meminta izin Rizki untuk membuat akun pajak uji (mis. 2-2001 Utang PPh 21) dan jurnal uji yang menyentuhnya; tanpa izin, kriteria yang butuh data (P4, P5) berstatus `SOURCE VERIFIED`.

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `OQ-160-1` | Jenis pajak yang berlaku dan akun pajaknya | — | **Bagian Cakupan A tertutup 2 Desember 2026** lewat `ACC-DEC-212`..`217`: jenis yang berlaku ditentukan PIC Pajak RS dengan menandai akun, bukan lewat kode. Bagian Cakupan B diteruskan ke `OQ-218-1` |
| `OQ-218-1` | Ratifikasi kontrak sumber Cakupan B (`ACC-DEC-218`..`221`) dan tabel usulan pemilik per jenis pajak | Yasmin (Finance), owner Payroll, owner Billing, pemilik jasa dokter (`C-01`); tembusan PIC Pajak RS | `DESIGN` dan `IMPLEMENTATION` kartu 008-07; **tidak** memblokir 008-06 |
| `C-01` | Jasa dokter dibayar lewat Payroll atau utang Finance — menentukan siapa pemilik PPh 21 jasa dokter | Owner Medical Fee, Yasmin, owner Payroll, Rizki | Baris PPh 21 jasa dokter di `evidence/20`; tidak memblokir 008-06 |

Tidak ada butir terbuka yang memblokir desain Cakupan A (008-06).

### Langkah berikutnya

1. ~~`design-business-module` (Amendment 008-06 Cakupan A)~~ — ditulis 2 Desember 2026 sebagai **`draft`** (manifest revisi 23; backend bagian 30, frontend bagian 20, PRD bagian 35, `ACC-API-0.22`, `ACC-VALIDATION-0.17`, `ACC-PERMISSION-0.13`, kamus data bagian 25, `flowcharts/11-rekap-akun-pajak.md`, uji `F80`..`F93`), menambah turunan `ACC-DEC-224`. **Approved** Rizki 2 Desember 2026 ("saya setujui desain 008-06") sebagai `GATE-DESAIN-1202B`, termasuk `ACC-DEC-224`.
2. ~~Tulis `evidence/20` (`ACC-DEC-222`)~~ — ditulis 2 Desember 2026: `evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md` (pertanyaan 20.1..20.15). Rizki yang mengirim; belum dikirim.
3. ~~`plan-module-delivery`~~ — selesai 2 Desember 2026: roadmap finishing revisi 6, kartu `BE-ACC-FIN-008-06` dan `FE-ACC-FIN-008-06` siap dikerjakan (`FIN-9`), `BE`/`FE-ACC-FIN-008-07` ⛔ (`OQ-218-1`). Izin migration `AddChartOfAccountTaxType` **diberikan** Rizki 2 Desember 2026 lewat pertanyaan pilihan; Rizki membuat dan menerapkannya sendiri.

## Finishing — kunci/buka grup COA per periode (ACC-FIN-002) — Amendment pass 2 Desember 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah 008-06 Cakupan A selesai BE + FE (`rizkiG` `aa4222fc`, `RizkiV2` `de1874450`) dan `evidence/20` ditulis (`2f68ce14`) |
| Pemicu | ACC-FIN-002 tercatat "belum dirancang" di roadmap finishing (bagian *Batas cakupan ACC-FIN-008 dan ACC-FIN-001*); definisi grup sudah dikunci `ACC-DEC-165` |
| Modul dan batas | Accounting. Lihat `ACC-DEC-225` |
| Bentuk blueprint | Tetap `SINGLE` (`ACC-DEC-186`) — tidak ditanyakan ulang |
| Source | `rizkiG` `2f68ce14`, `RizkiV2` `de1874450`. Baris ACC-FIN-002 di peta kemampuan finishing (diaudit 24 November 2026 pada `1f353c45`) dicek ulang langsung di source 2 Desember 2026 dan **masih berlaku**; nomor baris yang dikutip peta tidak bergeser |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me` pilihan interaktif, satu pertanyaan per giliran |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Belum ada kunci grup dalam bentuk apa pun: nol entity, endpoint, atau layar. Satu-satunya kunci adalah status periode | Pencarian `IsLocked`, `AccountLock`, `GroupLock`, "kunci grup" di `Areas/Corporate/AccountingManagement` dan `src/app/corporate/accounting` — nol hasil |
| Penjaga jurnal `PeriksaSembilanSyaratAsync` (akun aktif, menerima transaksi, badan hukum, unit biaya, seimbang, syarat 9 = periode menerima jenis jurnal) dipanggil di **tiga** tempat: `SubmitAsync` (Ajukan), `PostAsync` (Sahkan, diperiksa ulang karena periode dapat ditutup sesudah persetujuan), dan `SahkanDariKejadianAsync` (sah otomatis dari kejadian). `ApproveAsync` tidak memanggilnya | `JournalManagement/Services/AccJournalService.cs` baris 616, 780, 813; method baris 1182 |
| Jurnal berulang (`AccRecurringJournalService` baris 673) dan jurnal penutup tahun `JT` (`AccYearEndClosingService` baris 244) dibuat lewat `CreateAsync` sebagai draft, lalu tetap melewati Ajukan dan Sahkan. Pembalikan/penyesuaian (`ReverseAsync`) lahir `PendingApproval`, lalu disahkan lewat `PostAsync` | Source yang sama |
| Kejadian dari modul lain: `CreateAsync` lalu `SahkanDariKejadianAsync` bila aturan posting `LangsungSahkan`. Bila salah satunya ditolak, seluruh transaksi dibatalkan dan kejadian menjadi `Gagal` (dicoba ulang manual lewat `retry`) | `AccountingEvent/Services/AccAccountingEventService.cs` baris 604–643 |
| Kejadian yang tanggalnya jatuh di periode yang tidak menerima jenis jurnalnya **digeser** ke periode terbuka paling awal sesudahnya (`ACC-DEC-047`, `095`) | `AccAccountingEventService#TentukanTanggalAkuntansiAsync` baris 1084–1129 |
| Status periode: `Open`, `SoftClosed` (hanya menerima `JP`, `JB`, `JT`), `Closed` (menolak semua), `PendingClosingApproval`. Buka kembali dari `Closed` menjadi `SoftClosed` dengan alasan wajib | `AccountingPeriod/Enums/AccountingPeriodStatus.cs`; `AccAccountingPeriodService#AlasanPenolakanJenisJurnal` baris 357; `ReopenPeriodRequest.Reason` |
| Hak periode di Resource `AccountingPeriod` (modul akses `ACCOUNTING_PERIOD`): `Read`, `Create`, `Close`, `Reopen`, `Approve`. Penutupan diajukan Accounting Manager dan disetujui Accounting Director (`ACC-DEC-026`, `052`, `055`) | `AccountingPeriod/Controllers/AccountingPeriodController.cs` |
| Layar periode: daftar `/corporate/accounting/periods` dan rincian penutupan per periode `/corporate/accounting/periods/[slug]/closing` | `src/app/corporate/accounting/periods` |
| Penelusuran turunan akun sudah tersedia (`AmbilTurunanAsync`); grup = akun yang punya anak (`ACC-DEC-165`) | `02-backend-architecture.md` bagian 26.7 |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-225` | Decision | **Batas scope ACC-FIN-002.** **Di dalam scope:** (1) mengunci dan membuka grup COA (akun induk, `ACC-DEC-165`) untuk satu periode akuntansi per badan hukum; (2) penjaga di semua jalur pengesahan jurnal — manual, berulang, tutup tahun, kejadian, pembalikan/penyesuaian; (3) riwayat kunci/buka (siapa, kapan, alasan) yang dapat ditampilkan di layar; (4) hak akses mengunci/membuka; (5) layar lihat/kunci/buka, backend dan frontend berpasangan; (6) titik sentuh: kejadian modul lain yang menyentuh grup terkunci. **Di luar scope:** kunci periode yang ada (tidak diubah); penutupan subledger Finance/Aset/Farmasi (milik modulnya); approval bertingkat (ACC-FIN-004); tabel grup terpisah (dilarang `ACC-DEC-165`); bulan terkunci anggaran (ACC-FIN-013); kunci otomatis terjadwal. **Konsekuensi:** butuh tabel baru (kunci + riwayat) → migration dibuat dan diterapkan Rizki sendiri; izinnya diminta terpisah saat `plan-module-delivery` | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | Peta kemampuan finishing baris ACC-FIN-002 |
| `ACC-DEC-226` | Decision | **Satuan kunci = satu grup × satu periode akuntansi.** **(1)** Satu kunci berlaku untuk jurnal bertanggal akuntansi di dalam satu periode (satu bulan) milik badan hukum grup itu, sesuai bunyi PRD "per periode". **(2)** Kunci antarbulan saling lepas: membuka November tidak membuka Oktober atau Desember. **(3)** Bulan berikutnya dikunci dengan kunci baru; layar boleh menyediakan kunci beberapa bulan sekaligus, tetapi tiap bulan tetap tercatat sebagai kunci sendiri. **(4)** Bukan "tanggal kunci sampai dengan" dan bukan rentang tanggal bebas. **Contoh:** kunci 1-1000 Kas untuk 2026-11 → jurnal bertanggal 1–30 November yang menyentuh 1-1003, 1-1004, 1002 ditolak; jurnal bertanggal 3 Desember tidak terpengaruh. Membuka 1-1000 untuk 2026-11 tidak mengubah kunci 2026-12 | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | Bunyi PRD ACC-FIN-002; `AccAccountingPeriod` |
| `ACC-DEC-227` | Decision | **Yang dapat dikunci hanya akun grup (akun induk yang punya anak, `ACC-DEC-165`), di tingkat mana pun.** **(1)** Mengunci akun penerima transaksi ditolak `400` "Hanya akun grup yang dapat dikunci". **(2)** Grup tingkat 1 sampai tingkat terdalam boleh dikunci. **(3)** Kunci grup berlaku untuk seluruh turunannya. **Konsekuensi:** satu rekening bank tidak dapat dikunci sendiri; bila perlu, rekening itu diberi grup sendiri di Bagan Akun, atau kunci menunggu seluruh isi grup selesai. **Contoh:** BCA (1-1003) selesai direkonsiliasi, Mandiri (1-1004) belum → 1-1000 baru dikunci sesudah Mandiri selesai; mengunci 1-1003 langsung ditolak `400` | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-165` |
| `ACC-DEC-228` | Decision | **Kunci grup menolak semua jenis jurnal, kecuali `JT` penutup tahun.** **(1)** Jurnal yang punya sekurang-kurangnya satu baris pada akun turunan grup terkunci, dengan tanggal akuntansi di periode kunci itu, ditolak — apa pun jenisnya: `JU`, `JP` penyesuaian, `JB` pembalikan, jurnal dari template berulang (jenis jurnal mengikuti templatenya), dan jurnal kejadian modul lain. **(2)** `JT` lolos karena dihitung sistem dari saldo yang sudah sah dan wajib ada untuk tutup tahun; tanpa pengecualian ini tutup tahun macet bila grup Pendapatan, Beban, atau Laba Ditahan di bulan terakhir tahun buku terkunci. **(3)** Koreksi atas grup terkunci = buka kunci (tercatat beralasan) → koreksi → kunci lagi. **(4)** Kunci grup berdiri di samping syarat periode (syarat 9), tidak menggantikannya: periode `SoftClosed` tetap hanya menerima `JP`/`JB`/`JT`, lalu kunci grup menyaring lagi. **Contoh:** 1-1000 Kas terkunci 2026-11. `JP` bertanggal 30 November yang mendebit 1-1003 ditolak; `JP` yang sama bertanggal 1 Desember lolos; `JT` 31 Desember 2026 lolos walau grup 4-0000 Pendapatan terkunci untuk 2026-12 | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `AccAccountingPeriodService#AlasanPenolakanJenisJurnal` (pengecualian `JT` di `SoftClosed`); kode jenis jurnal di source: `JU`, `JP`, `JB`, `JT` |
| `ACC-DEC-229` | Decision | **Kunci grup diperiksa saat Ajukan dan Sahkan (termasuk sah otomatis dari kejadian), tidak saat Simpan Draft — sama dengan syarat periode.** **(1)** Draft yang menyentuh grup terkunci tetap dapat dibuat, disunting, dan disimpan. **(2)** Ajukan dan Sahkan menolaknya dengan pesan yang menyebut akun, grup, dan periode yang terkunci. **(3)** Jurnal yang sudah Diajukan atau Disetujui sebelum grup dikunci **tertahan** di Sahkan sampai kuncinya dibuka; statusnya tidak berubah. **(4)** Mengunci tidak dihalangi jurnal yang sedang berjalan; sebelum mengunci, petugas melihat jumlah jurnal dalam proses (Draft, Diajukan, Disetujui) yang menyentuh grup pada periode itu sebagai **peringatan**, bukan penghalang. **(5)** Penyetujuan (`ApproveAsync`) tidak memeriksa kunci, sama dengan hari ini untuk syarat periode. **Contoh:** JU/2026/11/00007 (tanggal 28 November, akun 1-1003) Disetujui 10 Desember; 11 Desember 1-1000 dikunci untuk 2026-11 dengan peringatan "1 jurnal dalam proses akan tertahan"; 12 Desember Sahkan ditolak "Akun 1-1003 berada di grup 1-1000 Kas dan Setara Kas yang terkunci untuk periode November 2026" | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `AccJournalService` baris 616, 780, 813 |
| `ACC-DEC-230` | Decision | **Kejadian modul lain yang jurnalnya menyentuh grup terkunci menjadi `Gagal`; tanggalnya tidak digeser.** **(1)** Penolakan kunci grup memakai jalur gagal yang ada: transaksi dibatalkan, kejadian `Gagal` dengan alasan yang menyebut akun, grup, dan periode, tampil di layar Kejadian Akuntansi. **(2)** Tidak ada pergeseran tanggal karena kunci grup; `ACC-DEC-047` tetap berlaku **hanya** untuk status periode. Urutannya: tanggal akuntansi ditentukan dulu menurut aturan periode yang ada (boleh bergeser bila periodenya tidak menerima jenis jurnal itu), lalu kunci grup diperiksa pada periode hasilnya. **(3)** Penyelesaian: buka kunci (beralasan) → Coba Ulang → kunci lagi; atau Abaikan dengan alasan (`ACC-DEC-078`). **(4)** Kejadian `Gagal` ini menahan penutupan periode menurut aturan yang ada (`ACC-DEC-051`, `095`); tidak ada aturan penahanan baru. **(5)** Modul sumber tidak berubah apa pun; ini titik sentuh di sisi Accounting saja. **Alasan:** kunci grup dapat bersifat sementara, sehingga menggeser tanggal secara permanen karena kunci sementara berisiko mencatat transaksi di bulan yang salah. **Contoh:** kejadian Finance bertanggal 28 November tiba 12 Desember dan mendebit 1-1003; 1-1000 terkunci untuk 2026-11 → `Gagal`. Petugas membuka kunci November, Coba Ulang → `Terjurnal` bertanggal 28 November, lalu mengunci lagi | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `AccAccountingEventService` baris 604–643, 1084–1129; `ACC-DEC-047`, `078`, `095` |
| `ACC-DEC-231` | Decision | **Kunci bertumpuk berdiri sendiri-sendiri.** **(1)** Sebuah akun terkunci untuk suatu periode bila **salah satu** leluhurnya (grup di atasnya, tingkat mana pun) punya kunci aktif untuk periode itu. **(2)** Mengunci grup anak yang leluhurnya sudah terkunci diperbolehkan dan tercatat sebagai kunci sendiri. **(3)** Membuka grup induk hanya mencabut kunci induk; grup anak yang punya kunci sendiri tetap terkunci. **(4)** Membuka grup anak saat leluhurnya masih terkunci diperbolehkan dan tercatat; layar memberi tahu bahwa turunannya masih terkunci oleh grup leluhur. **Contoh:** November 2026 terkunci 1-0000 Aset dan 1-1000 Kas. 1-0000 dibuka untuk koreksi akun persediaan → akun persediaan terbuka, 1-1003 BCA tetap terkunci oleh 1-1000 | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `ACC-DEC-165` (mengunci grup = mengunci seluruh turunannya) |
| `ACC-DEC-232` | Decision | **Kunci dibaca dari pohon akun terkini; memindahkan akun keluar dari grup terkunci ditolak.** **(1)** Saat jurnal diperiksa, sistem menelusuri leluhur akun menurut `ParentAccountId` saat itu; tidak ada daftar anggota yang dibekukan. **(2)** Mengubah induk sebuah akun atau grup ditolak `409` bila akun itu sedang terkunci oleh kunci leluhur mana pun pada periode yang belum `Closed` (Tutup Permanen); pesannya menyebut grup dan periode yang mengunci dan meminta kunci dibuka dulu. **(3)** Memindahkan akun **masuk** ke bawah grup terkunci diperbolehkan; akun itu ikut terkunci. **(4)** Akun baru yang ditambahkan di bawah grup terkunci otomatis ikut terkunci. **(5)** Kunci pada periode `Closed` tidak menghalangi pindah induk, karena periode itu memang tidak menerima jurnal apa pun. **Alasan:** pindah induk masih diizinkan untuk akun yang sudah punya transaksi, sehingga tanpa larangan ini akun dapat dipindah sebentar untuk lolos dari kunci. **Contoh:** 1-1000 Kas terkunci 2026-11 (periode `Open`). Memindahkan 1-1003 BCA ke grup lain ditolak "Akun 1-1003 masih terkunci oleh grup 1-1000 Kas dan Setara Kas untuk November 2026. Buka kuncinya lebih dahulu."; menambah 1-1005 di bawah 1-1000 boleh, dan 1-1005 ikut terkunci untuk November | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `AccChartOfAccountService#UpdateAsync` baris 549–560 (pindah induk diizinkan untuk akun bertransaksi) |
| `ACC-DEC-233` | Decision | **Hak kunci grup memakai hak periode yang ada; tanpa Resource atau aksi baru.** **(1)** Melihat daftar kunci dan riwayatnya: `AccountingPeriod : Read`. **(2)** Mengunci grup: `AccountingPeriod : Close`, dengan catatan opsional. **(3)** Membuka kunci: `AccountingPeriod : Reopen`, dengan **alasan wajib** (pola buka kembali periode). **(4)** Tanpa persetujuan orang kedua. **(5)** Tanpa hak → `403`. **(6)** Riwayat menyimpan siapa, kapan, tindakan (kunci/buka), dan catatan/alasan; barisnya tidak pernah diubah maupun dihapus (pola `AccPeriodClosingApproval`). **Alasan:** kunci grup adalah penutupan sebagian, jadi pemegang haknya sama dengan tutup/buka periode (`ACC-DEC-026`); tidak ada pemberian hak baru di Akses Role. **Contoh:** Accounting Manager (punya `Close` dan `Reopen`) mengunci 1-1000 untuk 2026-11 dengan catatan "Rekonsiliasi bank November selesai"; Staff Akuntansi yang hanya punya `Read` melihat daftar kunci, tetapi tombol Kunci/Buka tidak tersedia dan panggilan langsung ke API ditolak `403`; membuka tanpa alasan ditolak `400` | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `AccountingPeriodController` (`Close`, `Reopen`, `Read`); `ReopenPeriodRequest.Reason`; `ACC-DEC-026` |
| `ACC-DEC-234` | Decision | **Layar kunci grup = halaman per periode, tanpa menu baru.** **(1)** Baris periode pada layar Periode Akuntansi (`/corporate/accounting/periods`) mendapat tombol "Kunci Grup Akun", sejajar dengan tombol rincian penutupan. **(2)** Tombol itu membuka `/corporate/accounting/periods/[slug]/account-group-locks`, dengan pola rute dan token yang sama dengan `/periods/[slug]/closing`. **(3)** Isi halaman: pohon grup badan hukum periode itu beserta status kuncinya (siapa, kapan, catatan); tombol Kunci dan Buka menurut hak `ACC-DEC-233`; peringatan jumlah jurnal dalam proses (`ACC-DEC-229` butir 4); keterangan "masih terkunci oleh grup leluhur" (`ACC-DEC-231` butir 4); dan riwayat kunci/buka periode itu. **(4)** Kunci beberapa bulan sekaligus **tidak** disediakan: tiap bulan dikunci dari halaman periodenya (`ACC-DEC-226` butir 3 membolehkan, tidak mewajibkan). **(5)** Tata letak rinci, komponen, dan bentuk dialog alasan = `DEV_DISCRETION` dalam konvensi frontend Quilvian (pakai ulang komponen yang ada) | Rizki | `approved` | Rizki, 2 Desember 2026 — `grill-me` | `src/app/corporate/accounting/periods/[slug]/closing/page.jsx`; `accounting-period-view.jsx` baris 218 |
| `ACC-DEC-235` | Assumption | **Turunan teknis pass ACC-FIN-002 — belum ditanyakan satu per satu; disahkan bersama gerbang desain.** **(1) Pembalikan/penyesuaian:** `ReverseAsync` langsung melahirkan jurnal `PendingApproval` (setara Ajukan) dan sudah memeriksa syarat periode saat dibuat (baris 943), sehingga kunci grup juga diperiksa di sana, selain di Sahkan. **(2) Kode status:** penolakan jurnal karena kunci grup = `422`, sama dengan syarat 9 periode. Pesan menyebut nomor baris, kode akun, kode dan nama grup pengunci, serta nama periode; bila beberapa grup mengunci, cukup grup terdekat. **(3) Status periode:** mengunci dan membuka boleh pada periode `Open`, `SoftClosed`, dan `PendingClosingApproval`. Pada periode `Closed` keduanya ditolak `409`, karena periode itu memang tidak menerima jurnal apa pun. Membuka kembali periode dari `Closed` ke `SoftClosed` **tidak** menghapus kunci grup yang tercatat. **(4) Periode mendatang:** periode yang sudah dibangkitkan tetapi belum berjalan boleh dikunci. **(5) Badan hukum:** grup dan periode wajib milik badan hukum yang sama (`409` bila tidak). **(6) Ganda:** mengunci grup yang sudah terkunci untuk periode yang sama → `409`; membuka grup yang tidak terkunci → `409`. **(7) Bersamaan:** bila Kunci dan Sahkan terjadi hampir bersamaan, hasilnya harus salah satu: jurnal sah sebelum kunci tersimpan, atau ditolak. Tidak boleh ada jurnal yang sah sesudah kunci tersimpan (pola kunci baris/advisory lock per badan hukum × periode, seperti nomor jurnal). **(8) Log audit:** kunci dan buka dicatat di log dengan kode grup, periode, dan catatan/alasan **di teks pesan**, karena LoggerService mengabaikan muatan objek (pola `ACC-DEC-216` butir 3). **(9) Tabel:** satu tabel kunci aktif per grup × periode, ditambah satu tabel riwayat yang hanya ditambah barisnya; bentuk persisnya ditetapkan `design-business-module` (bagian 31: `AccAccountGroupLock` + `AccAccountGroupLockHistory`, migration `AddAccountGroupLock`). Butuh migration, dibuat dan diterapkan Rizki. **Ditambahkan `design-business-module` 2 Desember 2026:** **(10) Peringatan jurnal dalam proses** menghitung juga jurnal **Ditolak**, karena jurnal itu pun akan tertolak saat diajukan ulang (merinci `ACC-DEC-229` butir 4 yang menyebut Draft, Diajukan, Disetujui). **(11) Grup nonaktif** boleh dikunci; status aktif grup tidak diperiksa. **(12) Pesan penolakan** menyebut leluhur **terdekat** yang terkunci; pada pindah induk juga periode **paling awal** bila lebih dari satu. **(13) Hak di layar** dibaca lewat `usePermission` seperti layar Periode Akuntansi; backend tidak mengirim `AvailableActions` per grup, hanya `CanChangeLocks` berbasis status periode, dan tetap menolak `403` | Agent (turunan `225`..`234`) | `approved` | Rizki, 3 Desember 2026 — `GATE-DESAIN-1203` | Source di bagian *Fakta yang menjadi dasar*; `02-backend-architecture.md` bagian 31 |

### Acceptance criteria yang sudah dapat diuji (kunci grup)

| # | Kriteria | Keputusan |
|---|---|---|
| K1 | Pemegang `AccountingPeriod : Close` dapat mengunci akun grup untuk satu periode, dengan catatan opsional; mengunci akun penerima transaksi ditolak `400` | `226`, `227`, `233` |
| K2 | Jurnal `JU`, `JP`, `JB`, dan jurnal dari template berulang yang menyentuh turunan grup terkunci, bertanggal di periode itu, ditolak saat Ajukan dan saat Sahkan; Simpan Draft tetap berhasil | `228`, `229` |
| K3 | Jurnal yang Disetujui sebelum grup dikunci tertahan di Sahkan, lalu lolos sesudah kunci dibuka | `229` |
| K4 | `JT` penutup tahun tetap dapat diajukan dan disahkan walau menyentuh grup terkunci | `228` |
| K5 | Jurnal bertanggal di bulan lain (tidak terkunci) yang menyentuh akun yang sama tetap lolos | `226` |
| K6 | Kejadian `LangsungSahkan` yang menyentuh grup terkunci menjadi `Gagal` dengan alasan kunci grup, tanpa pergeseran tanggal; sesudah kunci dibuka, Coba Ulang menghasilkan `Terjurnal` pada tanggal aslinya | `230` |
| K7 | Kunci induk dan anak berdiri sendiri: membuka induk tidak membuka anak yang punya kunci sendiri | `231` |
| K8 | Memindahkan akun keluar dari grup terkunci (periode belum `Closed`) ditolak `409`; akun baru di bawah grup terkunci ikut terkunci | `232` |
| K9 | Membuka kunci butuh `AccountingPeriod : Reopen` dan alasan; tanpa alasan `400`, tanpa hak `403`; tiap kunci/buka muncul di riwayat dengan siapa, kapan, catatan/alasan | `233` |
| K10 | Halaman `/periods/[slug]/account-group-locks` dibuka dari baris periode dan memuat pohon grup + status, peringatan jumlah jurnal dalam proses, serta riwayat | `229`, `234` |

### Di luar scope — untuk slice atau modul lain

| Butir | Alasan |
|---|---|
| Kunci otomatis terjadwal | Ditolak saat batas scope (`ACC-DEC-225`) |
| Kunci per akun penerima transaksi | `ACC-DEC-227`; bila kelak dibutuhkan, Amendment terpisah |
| Kunci beberapa bulan sekaligus / matriks setahun | `ACC-DEC-234` butir 4 |
| Lencana kunci di Bagan Akun atau peringatan di form jurnal sebelum Ajukan | Tidak diminta; jurnal sudah ditolak dengan pesan jelas saat Ajukan |
| Penutupan subledger di Finance, Aset, Farmasi | Milik modul masing-masing |

### Open question

Tidak ada butir terbuka yang memblokir ACC-FIN-002. `ACC-DEC-235` (turunan teknis) disahkan `GATE-DESAIN-1203` 3 Desember 2026; izin migration `AddAccountGroupLock` diberikan hari yang sama.

### Langkah berikutnya

1. ~~`design-business-module` (Amendment ACC-FIN-002)~~ — ditulis 2 Desember 2026 sebagai **`draft`** (manifest revisi 24; backend bagian 31, frontend bagian 21, PRD bagian 36, `ACC-API-0.23`, `ACC-VALIDATION-0.18`, `ACC-PERMISSION-0.14`, `ACC-STATE-0.8`, kamus data bagian 26, `flowcharts/12-kunci-grup-coa.md`, uji `F94`..`F110`); `ACC-DEC-235` bertambah butir 10–13. **Approved** Rizki 3 Desember 2026 ("saya setujui desain ACC-FIN-002, lanjut plan-module-delivery") sebagai `GATE-DESAIN-1203`, termasuk `ACC-DEC-235`.
2. ~~`plan-module-delivery`~~ — selesai 3 Desember 2026: roadmap finishing revisi 7, kartu `BE-ACC-FIN-002-01` (tabel, kunci/buka/baca; titik berhenti migration), `BE-ACC-FIN-002-02` (syarat 10 jurnal, kunci bersamaan, pindah induk), dan `FE-ACC-FIN-002-01` (halaman Kunci Grup Akun), gelombang `FIN-10`. Izin migration `AddAccountGroupLock` **diberikan** Rizki 3 Desember 2026 lewat pertanyaan pilihan; Rizki membuat dan menerapkannya sendiri, agent berhenti sebelum `dotnet ef migrations add`.

## Finishing — pusat biaya/pusat laba dan alokasi biaya (ACC-FIN-003) — Amendment pass 3 Desember 2026

| Field | Nilai |
|---|---|
| Pass | `Amendment pass` — sesudah ACC-FIN-002 selesai development (`rizkiG` `b6f76063` + `cf0882ac`, `RizkiV2` `40272c45c`; belum push) |
| Pemicu | Baris ACC-FIN-003 di peta kemampuan finishing berstatus `Missing`; roadmap finishing revisi 7 belum memuat kartu ACC-FIN-003 |
| Modul dan batas | Accounting. Lihat `ACC-DEC-236` |
| Bentuk blueprint | Lihat `ACC-DEC-237` |
| Source | `rizkiG` `cf0882ac`, `RizkiV2` `40272c45c`. Baris ACC-FIN-003 di peta kemampuan finishing (diaudit 24 November 2026 pada `1f353c45`) dicek ulang langsung di source 3 Desember 2026: isinya **masih berlaku**, tetapi rujukan baris `AccJournalService` 1204–1280 sudah bergeser (lihat tabel fakta), dan ada satu fakta yang belum dicatat peta: unit biaya pada jurnal hasil kejadian diambil dari baris aturan posting, bukan dari kejadiannya |
| Data DB dev | Tidak dibaca di sesi ini (Docker lokal mati); seluruh fakta di bawah berasal dari source |
| Pengambil keputusan | Rizki, Product/Domain Owner Accounting |
| Cara wawancara | `grill-me` pilihan interaktif, satu pertanyaan per giliran |

### Fakta yang menjadi dasar

| Fakta | Bukti |
|---|---|
| Baris jurnal sudah punya unit biaya (`AccJournalLine.CostCenterId`, boleh kosong). Syarat 7: akun **Beban** wajib menyebut unit biaya. Syarat 8: unit biaya aktif dan milik badan hukum jurnal. Akun Pendapatan, Aset, Liabilitas, Ekuitas boleh tanpa unit | `JournalManagement/Services/AccJournalService.cs` baris 1292 (syarat 7) dan 1300 (syarat 8) pada pemeriksaan pengesahan; baris 1700 dan 1707 pada `SusunBarisAsync` (simpan draft) |
| `MstCostCenter` milik HR Master Data (prefix `Mst`): `LegalEntityId`, `HospitalSiteId`, `OrganizationUnitId`, `DepartmentId`, `CostCenterCode`, `CostCenterName`, `AccountingCode`, `EffectiveStartDate`/`EffectiveEndDate`, `Description`, `IsActive`. **Tidak ada** jenis unit, penanda pusat laba, maupun induk antarunit | `Areas/Corporate/HumanResource/MasterData/Organization/Models/MstCostCenter.cs` |
| Kejadian dari modul lain (`AccAccountingEvent`) **tidak membawa unit** dalam bentuk apa pun. Jurnalnya disusun dari baris aturan posting, dan unit biaya tiap baris jurnal disalin dari `AccPostingRuleLine.CostCenterId` yang tetap. Satu jenis kejadian hanya punya satu aturan aktif per badan hukum, sehingga seluruh kejadian sejenis jatuh ke unit yang sama | `AccountingEvent/Services/AccAccountingEventService.cs` baris 1132–1173 (`SusunPermintaanJurnal`); `AccPostingRuleLine.cs` baris 61; `FR-P2-007` |
| Saringan unit biaya sudah ada di buku besar dan laba rugi (`ACC-DEC-147`). Pendapatan dan beban **tanpa** unit tidak ikut terhitung, dan laporan sudah menyatakan bahwa ini **bukan** laporan pusat laba | `ACC-DEC-147`; `GeneralLedger/Services/AccGeneralLedgerService.FinancialStatement.cs` |
| Anggaran Accounting sudah berdimensi unit biaya (`AccBudgetLine.CostCenterId`, wajib untuk akun beban) | `Budget/Models/AccBudgetLine.cs`; `ACC-DEC-185`..`197` |
| Jenis jurnal adalah data induk (`JournalType`), tetapi aturan periode menulis daftar kode secara tetap: periode `Open` menerima `JU`, `JP`, `JB`, `SA`, `JT`; `SoftClosed` hanya `JP`, `JB`, `JT`. Jenis jurnal baru berarti aturan periode ikut disentuh | `AccountingPeriod/Services/AccAccountingPeriodService.cs` baris 378 dan 406–407 |
| Kunci grup COA (ACC-FIN-002) menolak semua jenis jurnal kecuali `JT` pada grup terkunci (`ACC-DEC-228`) — berlaku juga untuk jurnal alokasi kelak | `AccAccountingPeriodService.AccountGroupLock.cs` baris 458 |
| Nol kode pusat laba atau alokasi biaya di backend: pencarian `ProfitCenter` di luar `Migrations/` nol hasil | Pencarian 3 Desember 2026 |
| **Temuan sampingan, bukan scope ini:** penyusutan Aset mengirim satu kejadian per pusat biaya (`SourceTransactionId = DEP:{badan hukum}:{periode}:{kode}:{pusat biaya}`), tetapi unit pada jurnalnya tetap diambil dari baris aturan posting, sehingga seluruh penyusutan jatuh ke satu unit. Dicatat untuk ACC-FIN-023 | Peta kemampuan finishing bagian 5; fakta baris ketiga di atas |

| ID | Type | Isi keputusan | Owner | Status | Approved by | Evidence |
|---|---|---|---|---|---|---|
| `ACC-DEC-236` | Decision | **Batas scope ACC-FIN-003: lima kemampuan, seluruhnya di sisi Accounting.** **Di dalam scope:** (1) penanda pusat laba atas unit biaya; (2) aturan alokasi — unit sumber, unit tujuan, dan dasar alokasinya; (3) simulasi alokasi sebelum dijurnal; (4) jurnal alokasi yang melewati alur jurnal yang ada (Ajukan, Setujui, Sahkan, syarat periode, kunci grup); (5) laporan laba rugi per unit, sebelum dan sesudah alokasi. **Di luar scope, titik sentuh saja:** (a) tambah/ubah/nonaktif unit biaya — milik HR Master Data; Accounting hanya membaca `MstCostCenter`; (b) unit per kejadian dari Billing, Finance, Farmasi, dan modul sumber lain — kontrak kejadian **tidak** diubah; (c) anggaran dan target pendapatan per unit — ACC-FIN-013 dan `OQ-159-2`; (d) penyusutan per unit — ACC-FIN-023; (e) data statistik milik modul lain (luas ruangan, jumlah pegawai, hari rawat) tidak ditarik otomatis. **Alasan:** lengkap sesuai bunyi PRD tanpa menunggu ratifikasi modul lain. **Konsekuensi:** pendapatan dari kejadian modul lain tetap jatuh ke unit tetap pada aturan posting, sehingga cara mengaitkan pendapatan ke unit harus diputuskan di pass ini; bila butuh tabel baru, migration dibuat dan diterapkan Rizki sendiri | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | Peta kemampuan finishing baris ACC-FIN-003; tabel fakta di atas |
| `ACC-DEC-237` | Decision | **`blueprint_shape: SINGLE`, `shape_decided_by: USER_CONFIRMED`.** ACC-FIN-003 ditulis sebagai bagian baru di dokumen Accounting yang ada (arsitektur backend/frontend, PRD, kontrak, roadmap finishing), sama dengan ACC-FIN-002 dan ACC-FIN-013; tidak ada folder sub-modul. **Hasil uji rumpun "alokasi biaya":** lolos 3 dari 5 — status sendiri (simulasi, dijurnal, dibatalkan), Resource hak akses kemungkinan sendiri, dapat dirilis sebagai gelombang sendiri; tidak lolos — bounded context tetap Accounting, pemilik approval sama. **Kemampuan tanpa rumpun:** tidak ada | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-186` (preseden anggaran, 4/5 tetap SINGLE) |
| `ACC-DEC-238` | Decision | **Pusat laba = klasifikasi unit biaya yang disimpan di Accounting.** **(1)** Tabel milik Accounting memberi tiap unit biaya (`MstCostCenter`) tepat satu peran: **Pusat Laba** (unit pelayanan penghasil pendapatan) atau **Unit Penunjang** (unit yang hanya menimbulkan biaya). **(2)** `MstCostCenter` tidak diubah; Accounting hanya merujuk `Id`-nya. **(3)** Tidak ada entitas pusat laba terpisah dan tidak ada kelompok unit di atas unit biaya. **(4)** Arah alokasi mengikuti peran: biaya Unit Penunjang dialokasikan ke Pusat Laba (aturan rincinya diputuskan pertanyaan berikutnya). **Konsekuensi:** butuh tabel baru → migration dibuat dan diterapkan Rizki sendiri. **Contoh:** RJ-01 Rawat Jalan, RAD-01 Radiologi, LAB-01 Laboratorium = Pusat Laba; LDR-01 Laundry, GZ-01 Gizi, IT-01 IT = Unit Penunjang | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `MstCostCenter.cs` (tanpa jenis unit); `ACC-DEC-236` butir (a) |
| `ACC-DEC-239` | Decision | **Pendapatan dikaitkan ke pusat laba lewat peta akun pendapatan → pusat laba di Accounting, dibaca saat laporan disusun.** **(1)** Tiap akun Pendapatan dapat dipetakan ke tepat satu Pusat Laba (`ACC-DEC-238`). **(2)** Atribusi dilakukan saat laporan dibaca; jurnal yang sudah sah **tidak** diubah dan tidak ada jurnal tambahan untuk pendapatan. **(3)** Pendapatan yang tidak dapat dikaitkan ke pusat laba mana pun tampil sebagai baris **"Belum teratribusi"**, tidak dihilangkan dan tidak ditebak. **(4)** Kontrak kejadian modul sumber tidak berubah (`ACC-DEC-236` butir b). **Syarat agar berguna:** bagan akun memisah pendapatan per layanan; bila satu akun menampung pendapatan beberapa unit, akun itu tidak dapat dipetakan dan pendapatannya tetap "Belum teratribusi". **Konsekuensi:** butuh tabel peta baru → migration Rizki. **Contoh:** 4-1200 Pendapatan Radiologi → RAD-01; baris 4-1200 tanpa unit Rp 40.000.000 tampil di Radiologi; 4-9000 Pendapatan Lain-lain tidak dipetakan → "Belum teratribusi" | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccAccountingEventService.cs` baris 1132–1173; `ACC-DEC-147` butir 5 |
| `ACC-DEC-240` | Decision | **Untuk akun Pendapatan yang dipetakan, peta akun selalu menang atas unit di baris jurnal.** Urutan penentuan pusat laba sebuah baris pendapatan di laporan: **(1)** akun dipetakan → pusat laba dari peta, apa pun unit yang tertulis di baris dan apa pun asal jurnalnya (kejadian atau manual); **(2)** akun tidak dipetakan dan unit di baris adalah Pusat Laba → unit di baris; **(3)** selain itu (unit kosong, atau unit di baris adalah Unit Penunjang) → "Belum teratribusi". **Alasan:** unit pada jurnal kejadian disalin tetap dari aturan posting, sehingga tanpa aturan ini pendapatan seluruh layanan dapat terkunci ke satu unit. **Konsekuensi:** akuntan yang ingin mencatat pendapatan sebuah akun terpeta ke unit lain harus memakai akun lain atau mengubah petanya; mengubah peta mengubah laporan seluruh periode (lihat turunan teknis). **Contoh:** aturan posting kejadian Billing menaruh semua pendapatan di RJ-01; baris 4-1200 Pendapatan Radiologi (dipeta RAD-01) Rp 40.000.000 berunit RJ-01 → tampil di RAD-01. Baris 4-9000 berunit LDR-01 Laundry (Unit Penunjang), akun tidak dipeta → "Belum teratribusi" | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccAccountingEventService.cs` baris 1155 (`CostCenterId = aturanBaris.CostCenterId`) |
| `ACC-DEC-241` | Decision | **Metode alokasi = langsung: biaya Unit Penunjang dibagi langsung ke Pusat Laba saja.** **(1)** Unit tujuan alokasi hanya Pusat Laba; Unit Penunjang tidak pernah menerima alokasi, termasuk dari penunjang lain. **(2)** Satu putaran; urutan aturan tidak memengaruhi hasil. **(3)** Bertingkat (step-down) dan distribusi ganda tidak disediakan; bila kelak dibutuhkan, Amendment terpisah. **Konsekuensi:** layanan antarpenunjang diabaikan — biaya IT yang dipakai Laundry tidak mengalir lewat Laundry, melainkan langsung ke pusat laba menurut dasar alokasi IT. **Contoh:** biaya IT November Rp 30.000.000 dibagi ke Rawat Inap, IGD, Rawat Jalan; biaya Laundry Rp 20.000.000 dibagi ke Rawat Inap dan IGD; Gizi tidak menerima apa pun walau dilayani Laundry | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-238` butir 4 |
| `ACC-DEC-242` | Decision | **Dasar alokasi = angka per pusat laba tujuan yang disimpan pada aturan dan berlaku sampai diubah.** **(1)** Tiap aturan menyimpan nama satuan dasar (teks bebas, mis. "kg cucian", "m²", "orang", "persen") dan satu angka per pusat laba tujuan. **(2)** Porsi tiap tujuan = angkanya ÷ jumlah angka seluruh tujuan; sistem yang menghitung, pengguna tidak mengisi persen terpisah. **(3)** Angka berlaku sampai diubah; perubahan bulanan cukup disunting sebelum alokasi dijalankan. **(4)** Angka dan porsi yang dipakai **disimpan bersama** setiap jurnal alokasi, sehingga perubahan angka sesudahnya tidak mengubah jejak audit alokasi yang sudah terjadi. **(5)** Angka diisi manual di Accounting; tidak ditarik dari modul lain (`ACC-DEC-236` butir e). **Contoh:** aturan Laundry, satuan "kg cucian": Rawat Inap 1.200, IGD 500, Kamar Operasi 300 → porsi 60%, 25%, 15%. Desember angka Rawat Inap disunting menjadi 1.400 → porsi baru hanya berlaku untuk alokasi yang dijalankan sesudahnya; jurnal alokasi November tetap menyimpan 1.200 | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | Peta kemampuan finishing baris ACC-FIN-003 ("dasar alokasi wajib diputuskan pemilik proses") |
| `ACC-DEC-243` | Decision | **Kolam biaya = seluruh beban unit penunjang; satu unit penunjang = satu aturan = satu dasar.** **(1)** Yang dialokasikan = jumlah seluruh baris akun **Beban** pada jurnal berstatus **Sah (Posted)**, bertanggal akuntansi di periode itu, dengan unit biaya = unit penunjang tersebut. **(2)** Satu Unit Penunjang hanya boleh punya satu aturan alokasi aktif per badan hukum; tidak ada aturan per akun atau per grup akun. **(3)** Sesudah alokasi, beban unit penunjang pada laporan per unit sesudah alokasi = nol; tidak ada sisa. **(4)** Jurnal Draft, Diajukan, Disetujui, dan Ditolak tidak dihitung. **(5)** Nominal tetap atau anggaran tidak dipakai sebagai kolam biaya. **Konsekuensi:** satu dasar berlaku untuk seluruh jenis biaya unit itu — gaji dan listrik Laundry dibagi dengan angka yang sama. **Contoh:** Laundry November (Posted): Gaji Rp 12.000.000, Listrik Rp 5.000.000, Bahan Kimia Rp 3.000.000 → kolam Rp 20.000.000; dengan porsi 60/25/15 → Rawat Inap Rp 12.000.000, IGD Rp 5.000.000, Kamar Operasi Rp 3.000.000; Laundry sesudah alokasi Rp 0 | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-241`, `242` |
| `ACC-DEC-244` | Decision | **Jurnal alokasi memakai dua akun alokasi khusus per badan hukum.** **(1)** Per aturan: satu baris **kredit "Alokasi Biaya Keluar"** berunit unit penunjang sebesar total kolam, dan satu baris **debit "Beban Alokasi Masuk"** berunit tiap pusat laba tujuan sebesar porsinya. Baris jurnal = 1 + jumlah tujuan. **(2)** Kedua akun berjenis Beban (syarat 7 terpenuhi karena setiap baris berunit) dan ditetapkan sekali per badan hukum di pengaturan Accounting; akun asli (Gaji, Listrik, dst.) tidak disentuh, sehingga rincian sifat biaya tetap utuh di unit penunjang. **(3)** Laba rugi badan hukum tidak berubah karena alokasi (netto nol). **(4)** Laporan per unit **sebelum** alokasi = tanpa kedua akun ini; **sesudah** alokasi = dengan kedua akun ini. **(5)** Akun alokasi per unit penunjang dan reklasifikasi per akun asli tidak dipakai. **Konsekuensi:** pusat laba melihat biaya alokasi sebagai satu baris, bukan per sifat biaya; asal alokasi (Laundry, IT) terbaca dari keterangan baris dan rincian alokasi. **Contoh:** kolam Laundry November Rp 20.000.000 → kredit Alokasi Biaya Keluar @LDR-01 Rp 20.000.000; debit Beban Alokasi Masuk @RI Rp 12.000.000, @IGD Rp 5.000.000, @OK Rp 3.000.000 | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccJournalService.cs` baris 1292 (syarat 7) |
| `ACC-DEC-245` | Decision | **Jurnal alokasi berjenis baru `JA` — Jurnal Alokasi; diterima periode `Open` dan `SoftClosed`, ditolak `Closed`.** **(1)** `JA` ditambahkan ke data induk jenis jurnal tiap badan hukum. **(2)** Aturan periode diubah: `Open` menerima `JU`, `JP`, `JB`, `SA`, `JT`, `JA`; `SoftClosed` menerima `JP`, `JB`, `JT`, `JA`. **(3)** Kunci grup COA (`ACC-DEC-228`) berlaku penuh untuk `JA`: jurnal alokasi yang menyentuh grup terkunci ditolak; hanya `JT` yang dikecualikan. **(4)** Laporan dan buku besar dapat menyaring jurnal alokasi dari kode jenisnya. **Alasan:** alokasi dijalankan sesudah beban bulan itu final, lazimnya saat periode sudah `SoftClosed`. **Konsekuensi:** `AccAccountingPeriodService` baris 378 dan 406–407 ikut diubah; kode `JA` wajib belum dipakai jenis jurnal lain (dicek saat desain). **Contoh:** November 2026 sudah `SoftClosed` 5 Desember; alokasi `JA` bertanggal 30 November dibuat 6 Desember → diterima. Sesudah November `Closed`, alokasi November ditolak | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccAccountingPeriodService.cs` baris 378, 406–407; `ACC-DEC-228` |
| `ACC-DEC-246` | Decision | **Satu jurnal `JA` per badan hukum × periode, lahir berstatus Diajukan dan tidak dapat disunting.** **(1)** Simulasi dihitung di layar dari angka terkini dan **tidak disimpan**. **(2)** Tombol "Buat Jurnal Alokasi" membentuk satu jurnal `JA` berisi seluruh aturan aktif badan hukum itu, bertanggal akuntansi hari terakhir periode, langsung berstatus **Diajukan** (`PendingApproval`). **(3)** Jurnal `JA` tidak dapat disunting (pola `ACC-DEC-119`), lalu Setujui → Sahkan lewat alur jurnal yang ada, termasuk syarat periode dan kunci grup. **(4)** Satu periode hanya boleh punya satu jurnal alokasi yang **hidup** (Diajukan, Disetujui, atau Sah); membuat yang kedua ditolak. **(5)** Angka dasar dan porsi yang dipakai disimpan bersama jurnal itu (`ACC-DEC-242` butir 4). **Contoh:** 6 Desember petugas menjalankan simulasi November (Laundry, IT, Gizi → 5 pusat laba), lalu "Buat Jurnal Alokasi" → JA/2026/11/00001 Diajukan, 4 aturan, 19 baris; Accounting Manager menyetujui, lalu disahkan | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-119`; `AccJournalService#ReverseAsync` (lahir `PendingApproval`); `AccYearEndClosingService` baris 244 |
| `ACC-DEC-247` | Decision | **Koreksi alokasi = balik `JA` yang Sah, lalu buat `JA` baru dari angka terkini.** **(1)** Tindakan "Alokasi Ulang" membalik `JA` yang Sah memakai pembalikan `JB` yang ada (`ReverseAsync`), lalu membentuk `JA` baru dari kolam biaya dan angka dasar terkini, berstatus Diajukan. **(2)** `JA` lama ditandai **digantikan** dan tetap terbaca beserta angka dasarnya; tidak dihapus. **(3)** Setiap saat tepat satu alokasi berlaku per badan hukum × periode (`ACC-DEC-246` butir 4). **(4)** `JA` yang Ditolak boleh dihapus, lalu dibuat ulang tanpa pembalikan. **(5)** JA tambahan sebesar selisih tidak dipakai, dan alokasi yang sudah Sah tetap dapat dikoreksi selama periodenya menerima `JB` dan `JA` (`Open` atau `SoftClosed`). **Contoh:** JA/2026/11/00001 Sah dengan kolam Laundry Rp 20.000.000. 8 Desember masuk `JP` +Rp 2.000.000 beban Laundry November. Alokasi Ulang → `JB` membalik JA-00001, lalu JA/2026/11/00002 Diajukan dengan kolam Rp 22.000.000; JA-00001 berstatus digantikan | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccJournalService#ReverseAsync` baris 931 (`JB` untuk pembalikan penuh) |
| `ACC-DEC-248` | Decision | **Alokasi yang belum dijalankan atau usang = peringatan di daftar periksa penutupan, bukan penghalang.** **(1)** Butir peringatan "Alokasi belum dijalankan": badan hukum punya sekurang-kurangnya satu aturan alokasi aktif, tetapi periode itu tidak punya `JA` yang Sah. **(2)** Butir peringatan "Alokasi usang": ada `JA` Sah, tetapi kolam biaya terkini salah satu unit penunjang berbeda dari kolam yang tersimpan di `JA` itu; pesan menyebut unit, kolam tersimpan, dan kolam terkini. **(3)** Kedua butir tidak menahan tutup sementara maupun tutup permanen, sama perlakuannya dengan `DEPRECIATION_NOT_RUN`. **(4)** `JA` yang masih Diajukan atau Disetujui sudah menahan penutupan lewat penghalang `UNPOSTED_JOURNALS` yang ada; tidak ada penghalang baru. **Contoh:** November: JA-00001 Sah dengan kolam Laundry Rp 20.000.000; sesudah `JP` +Rp 2.000.000, daftar periksa menampilkan "Alokasi usang — Laundry: tersimpan Rp 20.000.000, terkini Rp 22.000.000", dan Accounting Manager tetap dapat mengajukan tutup permanen | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `AccPeriodClosingService.cs` baris 75–84 (kode penghalang dan peringatan) |
| `ACC-DEC-249` | Decision | **Hak ACC-FIN-003 = Resource baru `CostAllocation` (modul akses `ACCOUNTING_COST_ALLOCATION`).** **(1)** `CostAllocation : Read` — melihat klasifikasi unit, peta akun pendapatan, aturan alokasi, angka dasar, simulasi, dan riwayat `JA`. **(2)** `CostAllocation : Update` — mengubah klasifikasi unit, peta akun pendapatan, aturan alokasi, angka dasar, dan dua akun alokasi. **(3)** `CostAllocation : Generate` — Buat Jurnal Alokasi dan Alokasi Ulang (pola `RecurringJournal : Generate`, `YearEndClosing : Generate`). **(4)** Persetujuan dan pengesahan `JA` = `Journal : Approve` dan `Journal : Post` yang ada, dengan aturan empat mata jurnal yang berlaku; pembalikan pada Alokasi Ulang tidak menuntut `Journal : Reverse` tambahan karena sudah tercakup `Generate`. **(5)** Laporan laba rugi per unit = `GeneralLedger : Read` (pola laporan finishing). **(6)** Aturan dan angka dasar tidak butuh persetujuan orang kedua; kendali empat mata ada di persetujuan `JA`. **(7)** Tanpa hak → `403`. **Konsekuensi:** pemberian hak baru di Akses Role sebelum uji. **Contoh:** Staff Akuntansi dengan `CostAllocation : Read` + `Update` menyunting angka kg cucian Laundry; Accounting Supervisor dengan `Generate` membuat JA November; Accounting Manager dengan `Journal : Approve` dan `Post` menyetujui dan mengesahkannya; Direksi dengan `GeneralLedger : Read` hanya membaca laporan per unit | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `BudgetController.cs` baris 19–26; `AccessPermission` Accounting (`Generate` di `RecurringJournal`, `YearEndClosing`) |
| `ACC-DEC-250` | Decision | **Laporan Laba Rugi per Unit = tabel ringkasan per unit dengan rincian per akun.** **(1)** Baris: setiap Pusat Laba, setiap Unit Penunjang, dan baris "Belum teratribusi". **(2)** Kolom: Pendapatan, Beban Langsung, Laba Sebelum Alokasi, Alokasi (masuk bertanda tambah beban pada pusat laba, keluar bertanda kurang beban pada unit penunjang), Laba Sesudah Alokasi. **(3)** Baris total = laba rugi badan hukum untuk periode yang sama (aturan Laba Rugi yang ada, termasuk pengecualian `JT`, `ACC-DEC-142`); kolom Alokasi berjumlah nol. **(4)** Memilih satu unit membuka laba rugi per akun unit itu dalam hierarki COA, dengan kolom sebelum dan sesudah alokasi. **(5)** Pendapatan per unit memakai `ACC-DEC-240`; beban langsung memakai unit di baris jurnal, di luar dua akun alokasi; alokasi memakai dua akun alokasi (`ACC-DEC-244`). **Contoh:** November 2026 — Rawat Inap: Pendapatan Rp 300 jt, Beban Langsung Rp 180 jt, Sebelum Rp 120 jt, Alokasi −Rp 27 jt, Sesudah Rp 93 jt; Laundry: 0 / Rp 20 jt / −Rp 20 jt / +Rp 20 jt / 0; total sesudah alokasi = laba November badan hukum | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-142`, `147`; `AccGeneralLedgerService.FinancialStatement.cs` |
| `ACC-DEC-251` | Decision | **Unit biaya yang belum diklasifikasi tampil sebagai baris "Belum diklasifikasi", tidak ikut alokasi, dan memicu peringatan.** **(1)** Laporan per unit menampilkan tiap unit tanpa klasifikasi sebagai baris sendiri berlabel "Belum diklasifikasi"; angkanya tidak hilang dan total tetap sama dengan laba rugi badan hukum. **(2)** Unit tanpa klasifikasi tidak dapat menjadi sumber maupun tujuan aturan alokasi. **(3)** Simulasi dan Buat Jurnal Alokasi menampilkan **peringatan** berisi daftar unit tanpa klasifikasi yang bertransaksi di periode itu beserta bebannya; Buat Jurnal Alokasi **tidak** ditolak karenanya. **(4)** Sistem tidak menebak peran. **Contoh:** HR membuat HD-01 Hemodialisa 10 Desember dan beban Desember Rp 8.000.000 memakai HD-01 sebelum Accounting mengklasifikasinya → simulasi Desember menampilkan "1 unit belum diklasifikasi: HD-01 Hemodialisa, beban Rp 8.000.000 (tidak ikut alokasi)"; laporan menampilkan HD-01 sebagai baris "Belum diklasifikasi" | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-238`; pola `ACC-DEC-168` (akun tanpa klasifikasi tidak ditebak) |
| `ACC-DEC-252` | Decision | **Klasifikasi unit dan peta akun pendapatan selalu memakai nilai terkini untuk semua periode.** **(1)** Laporan per unit periode mana pun dikelompokkan dan diatribusikan menurut klasifikasi dan peta saat laporan dibaca; tidak ada "berlaku mulai periode". **(2)** Jurnal `JA` yang sudah Sah tidak berubah karena perubahan klasifikasi atau peta; baris alokasinya tetap tampil apa adanya. **(3)** Setiap perubahan klasifikasi dan peta dicatat di log audit dengan nilai lama → baru **di teks pesan** (siapa, kapan, unit/akun, nilai lama, nilai baru), karena LoggerService mengabaikan muatan objek. **Alasan:** sama dengan `ACC-DEC-169` dan sederhana. **Konsekuensi:** laporan periode lama dapat bergeser pengelompokannya sesudah klasifikasi atau peta diubah. **Contoh:** Maret 2027 Gizi diubah dari Unit Penunjang menjadi Pusat Laba; laporan Januari 2027 yang dibaca April menampilkan Gizi di kelompok Pusat Laba, sedangkan baris "alokasi keluar" Gizi dari JA Januari tetap tampil sesuai jurnalnya; log: "Klasifikasi GZ-01 Gizi: Unit Penunjang → Pusat Laba" | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-169`; catatan LoggerService (`ACC-DEC-216` butir 3) |
| `ACC-DEC-253` | Decision | **Dua butir menu baru: "Laba Rugi per Unit" tepat sesudah Laba Rugi, dan "Alokasi Biaya" sesudah Rekap Akun Pajak.** **(1)** Laba Rugi per Unit: rute `/corporate/accounting/unit-income-statement`, hak `GeneralLedger : Read` (`ACC-DEC-249` butir 5). **(2)** Alokasi Biaya: rute `/corporate/accounting/cost-allocation`, hak `CostAllocation`, memuat pengaturan (klasifikasi unit, peta akun pendapatan, aturan alokasi + angka dasar, dua akun alokasi) dan proses (simulasi, Buat Jurnal Alokasi, Alokasi Ulang, riwayat `JA`). **(3)** Pembaca laporan tidak perlu hak `CostAllocation`. **(4)** Tata letak di dalam halaman, pembagian tab, komponen, dan bentuk dialog = `DEV_DISCRETION` dalam konvensi frontend Quilvian (pakai ulang komponen yang ada). **Urutan menu sesudahnya:** … Neraca Saldo → Laba Rugi → **Laba Rugi per Unit** → Neraca → Rasio Keuangan → Anggaran → Target Pendapatan → Rekap Akun Pajak → **Alokasi Biaya** | Rizki | `approved` | Rizki, 3 Desember 2026 — `grill-me` | `ACC-DEC-152`, `180`, `195`, `207`, `217` |
| `ACC-DEC-254` | Decision | **Dua akun alokasi hanya boleh dipakai jurnal `JA` dan jurnal yang membalik `JA`.** **(1)** Jurnal lain yang punya sekurang-kurangnya satu baris pada "Alokasi Biaya Keluar" atau "Beban Alokasi Masuk" badan hukumnya ditolak `422` saat Ajukan dan Sahkan (termasuk sah otomatis dari kejadian), pada titik periksa yang sama dengan syarat periode dan kunci grup; Simpan Draft tetap berhasil. **(2)** Pesan menyebut nomor baris, kode akun, dan bahwa akun itu hanya untuk Jurnal Alokasi. **(3)** Aturan posting kejadian tidak boleh memakai kedua akun itu (ditolak saat aturan disimpan). **(4) Turunan wajib — dikonfirmasi di gerbang desain:** `JT` penutup tahun dan pembaliknya **juga lolos**, karena tutup tahun menutup saldo seluruh akun Pendapatan dan Beban per unit biaya, termasuk kedua akun alokasi; tanpa pengecualian ini tutup tahun macet (pola `ACC-DEC-228` butir 2). **Alasan:** laporan per unit membedakan sebelum/sesudah alokasi dari kedua akun ini (`ACC-DEC-244` butir 4), sehingga kolom Alokasi harus selalu sama persis dengan `JA` Sah. **Contoh:** JU manual mendebit 6-9100 Beban Alokasi Masuk → Ajukan ditolak "Baris ke-2: akun 6-9100 Beban Alokasi Masuk hanya untuk Jurnal Alokasi (JA)"; JB yang membalik JA/2026/11/00001 lolos; JT 31 Desember 2026 lolos | Rizki (butir 1–3); butir 4 turunan agent | `approved` | Rizki, 3 Desember 2026 — `grill-me` (butir 1–3); butir 4 disahkan `GATE-DESAIN-1203B` | `AccYearEndClosingService.cs` baris 320–337 (JT mengelompokkan saldo Pendapatan/Beban per unit biaya); `ACC-DEC-228` |
| `ACC-DEC-255` | Assumption | **Turunan teknis pass ACC-FIN-003 — belum ditanyakan satu per satu; disahkan bersama gerbang desain.** **(1) Badan hukum:** klasifikasi, peta, aturan, akun alokasi, dan `JA` selalu per badan hukum; unit, akun, dan periode yang dirujuk wajib milik badan hukum yang sama (`409`). **(2) Validasi aturan:** sumber = Unit Penunjang aktif; tujuan = Pusat Laba aktif, minimal satu, tidak boleh ganda; angka dasar ≥ 0 dengan jumlah > 0; nama satuan wajib; aturan berstatus Aktif/Nonaktif dan hanya aturan Aktif yang ikut proses. **(3) Perubahan klasifikasi:** mengubah Unit Penunjang yang menjadi sumber aturan aktif menjadi Pusat Laba, atau Pusat Laba yang menjadi tujuan aturan aktif atau tujuan peta menjadi Unit Penunjang, ditolak `409` — aturan/peta diubah dulu. **(4) Peta akun:** hanya akun berjenis Pendapatan; boleh pada akun grup dan diwarisi turunannya, peta pada leluhur terdekat yang menang (pola pewarisan `ACC-DEC-167`); tujuan peta wajib Pusat Laba aktif. **(5) Kolam biaya:** baris akun Beban pada jurnal Sah, tanggal akuntansi di periode itu, unit = sumber; **di luar** dua akun alokasi serta jurnal `JT` dan pembaliknya (`ACC-DEC-142`). Kolam ≤ 0 → aturan dilewati dan disebut di simulasi; bila semua aturan dilewati, Buat Jurnal Alokasi ditolak `422`. **(6) Pembulatan:** porsi dihitung presisi penuh; nominal tiap tujuan dibulatkan 2 desimal; selisih pembulatan ditambahkan ke tujuan dengan porsi terbesar (seri: kode unit terkecil), sehingga debit = kredit = kolam. **(7) Isi `JA`:** tanggal akuntansi = hari terakhir periode; tanggal dokumen = hari dibuat; nomor dari seri nomor jurnal yang ada; keterangan baris debit menyebut unit sumber, satuan, dan angka (mis. "Alokasi dari LDR-01 Laundry — 1.200/2.000 kg cucian"). **(8) Status periode:** Buat Jurnal Alokasi dan Alokasi Ulang hanya pada periode `Open` atau `SoftClosed` (`409` selain itu); kunci grup diperiksa saat `JA` lahir (setara Ajukan, pola `ACC-DEC-235` butir 1) dan saat Sahkan. **(9) Urutan Alokasi Ulang — merinci `ACC-DEC-247`, dikonfirmasi di gerbang desain:** langkah 1 membentuk `JB` pembalik `JA` lama (Diajukan); selama `JB` belum Sah, `JA` lama masih dihitung hidup dan Buat Jurnal Alokasi ditolak `409`; sesudah `JB` Sah, `JA` lama berstatus digantikan dan Buat Jurnal Alokasi tersedia lagi (langkah 2). Bila `JB` ditolak, `JA` lama tetap berlaku. Dengan urutan ini tidak pernah ada dua alokasi berlaku sekaligus. **(10) Bersamaan:** dua permintaan Buat Jurnal Alokasi bersamaan untuk badan hukum × periode yang sama → hanya satu yang berhasil (kunci per badan hukum × periode, pola nomor jurnal dan kunci grup). **(11) Jejak alokasi:** per `JA` disimpan per aturan: unit sumber, satuan, kolam, dan per tujuan: angka, porsi, nominal. Bentuk tabel ditetapkan `design-business-module`; butuh migration oleh Rizki. **(12) Akun alokasi:** keduanya akun Beban penerima transaksi aktif milik badan hukum, berbeda satu sama lain; tidak dapat diganti sesudah dipakai `JA` mana pun (`409`), supaya laporan periode lama tidak bergeser. **(13) Laporan per unit:** satu periode (bulan) per badan hukum, **tanpa** pembanding tahun lalu pada rilis ini; dikelompokkan Pusat Laba / Unit Penunjang / Belum diklasifikasi / Belum teratribusi dengan subtotal; unit yang nol di semua kolom disembunyikan (pola `ACC-DEC-146`); tanda angka pola `ACC-DEC-145`; unduh CSV dari backend + cetak + log baca/unduh tanpa nominal (pola `ACC-DEC-155`, `208`, `217`). **(14) Simulasi:** menampilkan per aturan kolam, tujuan, angka, porsi, nominal, aturan yang dilewati, unit belum diklasifikasi, dan status alokasi periode (belum ada / hidup / usang); pembacaan simulasi tidak dicatat di log (pola `ACC-DEC-115`). **(15) Log audit:** perubahan klasifikasi, peta, aturan, angka dasar, akun alokasi, Buat Jurnal Alokasi, dan Alokasi Ulang dicatat dengan isi di teks pesan. **(16) Peringatan "Alokasi usang" (`ACC-DEC-248`):** muncul bila kolam terkini unit sumber berbeda dari yang tersimpan, atau ada Unit Penunjang beraturan aktif dengan kolam > 0 yang tidak ada di `JA` Sah **Ditambahkan `design-business-module` 3 Desember 2026:** **(17) Akun alokasi wajib akun khusus:** akun Beban penerima transaksi aktif, bukan control account, yang belum pernah dipakai baris jurnal, baris aturan posting, maupun baris template berulang (`VAL-ALC-14`); supaya kolom Alokasi di laporan tidak pernah tercampur transaksi lain. **(18) Tempat akun alokasi:** tabel pengaturan alokasi sendiri per badan hukum (`AccCostAllocationSetting`), bukan kolom `AccAccountingConfiguration` — baris pengaturan Accounting baru ada bila akun laba ditahan sudah dipilih dan dijaga `AccountingConfiguration : Update`, sedangkan `249` butir 2 menempatkan akun alokasi di bawah `CostAllocation : Update`. Merinci `244` butir 2. **(19) Koreksi bunyi `245` butir 1:** master jenis jurnal tidak per badan hukum (`AccJournalType` tanpa `LegalEntityId`); `JA` cukup **satu baris global** lewat seeder jenis jurnal yang ada, bertanda `IsSystemType` sehingga kode dan awalan nomornya terkunci. **(20) `JA` Ditolak** tidak dapat diajukan ulang (`409`); ia boleh dihapus (`247` butir 4), dan alokasi baru boleh dibuat tanpa menghapusnya karena `JA` Ditolak tidak lagi hidup. **(21) Jenis `JA` hanya dari layar Alokasi Biaya:** jurnal manual dan template berulang berjenis `JA` ditolak `422` (melengkapi `254`); jenis jurnal dikenali dari kodenya, pola `JT` dan `SA`. **(22) Balik `JA` dari layar Jurnal:** pembalikan penuh tetap diizinkan bagi pemegang `Journal : Reverse` dan berakibat sama dengan langkah 1 Alokasi Ulang; jurnal penyesuaian atas `JA` tertolak syarat 11. **(23) Status alokasi diturunkan dari jurnal**, tujuh status: Diajukan, Disetujui, Berlaku, Pembalikan Diproses (hidup), Digantikan, Ditolak, Dihapus (tidak hidup); tidak ada kolom status. **(24) Aturan tidak sah** (sumber tidak lagi Unit Penunjang aktif atau tujuan tidak lagi Pusat Laba aktif, mis. unit dinonaktifkan HR) membuat Buat Jurnal Alokasi ditolak `422` — fail-closed, bukan dilewati diam-diam; simulasi menyebut alasannya. **(25) Satu aturan per Unit Penunjang termasuk yang nonaktif** (unique di antara aturan belum dihapus) — lebih ketat dari bunyi `243` butir 2 ("aktif") supaya mengaktifkan kembali tidak pernah menabrak aturan lain; ganti isi aturan lewat ubah. **(26) Membuat dan menghapus aturan memakai `CostAllocation : Update`**, karena `249` hanya menetapkan tiga aksi. **(27) Buku besar** menandai baris jurnal `JA` dengan asal baru "Alokasi Biaya" (`LedgerSourceKind = 6`); pembalik `JA` tetap "Koreksi". **(28) Kolom Alokasi laporan bertanda dampak pada laba** (pusat laba negatif, unit penunjang positif), sesuai contoh `250`. **(29) Pendapatan pada unit belum diklasifikasi** dengan akun tak terpeta masuk "Belum teratribusi", persis `240` butir 3; baris "Belum diklasifikasi" (`251`) memuat bebannya. **(30) Rincian per unit** tidak diunduh CSV; dicetak dari layar. | Agent (turunan `236`..`254`) | `approved` | Rizki, 3 Desember 2026 — `GATE-DESAIN-1203B` | Tabel fakta di atas; `ACC-DEC-142`, `145`, `146`, `155`, `167`, `208`, `217`, `235` |
| `ACC-DEC-256` | Assumption | **Satu baris `Program.cs` untuk layanan baru `AccCostAllocationService`.** **(1)** `builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services.AccCostAllocationService>();` di blok `CORPORATE - ACCOUNTING`, sesudah baris `AccBudgetService`. **(2)** Nama lengkap, tanpa `using` baru, tanpa seeder atau logika startup. **(3)** Pemeriksaan yang dipakai layanan lain (`IdAkunAlokasiAsync`, `HitungKolamAsync`, `KeadaanAlokasiPeriodeAsync`) dibuat `public static` dengan `ApplicationDbContext` sebagai parameter, sehingga layanan lain tidak perlu menyuntikkan layanan baru. **Alasan:** pengaturan, proses, dan jejak alokasi adalah aggregate sendiri dengan Resource hak sendiri; menempelkannya sebagai `partial` layanan lain membuat kelas yang sudah besar menanggung tanggung jawab yang tidak berhubungan. Preseden `ACC-DEC-198` (`AccBudgetService`). | Agent (turunan desain) | `approved` | Rizki, 3 Desember 2026 — `GATE-DESAIN-1203B` | `Program.cs` baris 1489; `ACC-DEC-198`; `02-backend-architecture.md` bagian 32.5 |

### Acceptance criteria yang sudah dapat diuji (alokasi biaya)

| # | Kriteria | Keputusan |
|---|---|---|
| L1 | Pemegang `CostAllocation : Update` dapat mengklasifikasi unit biaya sebagai Pusat Laba atau Unit Penunjang tanpa mengubah `MstCostCenter`; tanpa hak → `403` | `238`, `249` |
| L2 | Akun Pendapatan dapat dipetakan ke satu Pusat Laba; baris pendapatan akun terpeta tampil di pusat laba dari peta walau baris jurnalnya berunit lain; baris tanpa unit dan tanpa peta tampil "Belum teratribusi" | `239`, `240` |
| L3 | Satu Unit Penunjang hanya dapat punya satu aturan aktif; tujuan aturan hanya Pusat Laba; porsi dihitung dari angka dasar | `241`, `242`, `243` |
| L4 | Simulasi menampilkan kolam (seluruh beban Sah unit penunjang di periode itu), porsi, dan nominal per tujuan tanpa menyimpan apa pun | `243`, `246` |
| L5 | Buat Jurnal Alokasi membentuk satu `JA` Diajukan per badan hukum × periode: kredit Alokasi Biaya Keluar @penunjang, debit Beban Alokasi Masuk @pusat laba; debit = kredit = jumlah kolam; `JA` tidak dapat disunting; `JA` kedua yang hidup ditolak | `244`, `246` |
| L6 | `JA` diterima periode `Open` dan `SoftClosed`, ditolak `Closed`; `JA` yang menyentuh grup terkunci ditolak | `245` |
| L7 | `JA` disetujui dan disahkan dengan `Journal : Approve` dan `Post`; angka dasar dan porsi yang dipakai tetap terbaca walau angka di aturan diubah sesudahnya | `242`, `246`, `249` |
| L8 | Alokasi Ulang membalik `JA` Sah lewat `JB`, `JA` lama berstatus digantikan, lalu `JA` baru dapat dibuat dari kolam terkini; `JA` Ditolak dapat dihapus dan dibuat ulang | `247` |
| L9 | Daftar periksa penutupan menampilkan peringatan "Alokasi belum dijalankan" dan "Alokasi usang" tanpa menahan penutupan | `248` |
| L10 | Laporan Laba Rugi per Unit menampilkan per unit Pendapatan, Beban Langsung, Sebelum Alokasi, Alokasi, Sesudah Alokasi; total = laba rugi badan hukum; kolom Alokasi berjumlah nol; satu unit dapat dibuka per akun | `250` |
| L11 | Unit tanpa klasifikasi tampil "Belum diklasifikasi", tidak dapat menjadi sumber/tujuan, dan disebut sebagai peringatan di simulasi | `251` |
| L12 | Mengubah klasifikasi atau peta mengubah laporan semua periode, tidak mengubah `JA` Sah, dan tercatat di log dengan nilai lama → baru | `252` |
| L13 | Menu "Laba Rugi per Unit" sesudah Laba Rugi (`GeneralLedger : Read`) dan "Alokasi Biaya" sesudah Rekap Akun Pajak (`CostAllocation`) | `253` |
| L14 | JU manual yang menyentuh akun alokasi ditolak `422` saat Ajukan; `JB` pembalik `JA` dan `JT` lolos | `254` |

### Di luar scope — untuk slice atau modul lain

| Butir | Alasan |
|---|---|
| Tambah/ubah/nonaktif unit biaya | Milik HR Master Data (`ACC-DEC-236` butir a) |
| Unit per kejadian dari Billing, Finance, Farmasi | Kontrak kejadian tidak diubah (`ACC-DEC-236` butir b); celahnya ditutup peta akun pendapatan (`239`, `240`) |
| Anggaran dan target pendapatan per unit | ACC-FIN-013 dan `OQ-159-2` |
| Penyusutan per unit | ACC-FIN-023; lihat temuan sampingan di tabel fakta |
| Data statistik otomatis dari modul lain | `ACC-DEC-236` butir e; angka dasar diisi manual (`242`) |
| Metode bertingkat dan distribusi ganda | `ACC-DEC-241`; Amendment terpisah bila dibutuhkan |
| Aturan per akun/grup beban, nominal tetap | `ACC-DEC-243` |
| Riwayat klasifikasi/peta berlaku-mulai-periode | `ACC-DEC-252` |
| Persetujuan orang kedua atas aturan dan angka dasar | `ACC-DEC-249` butir 6 |
| Pembanding tahun lalu di laporan per unit | `ACC-DEC-255` butir 13 (usulan; dapat dibuka di gerbang desain) |

### Open question

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `OQ-255-1` | Gerbang desain mengesahkan `ACC-DEC-255` seluruhnya dan `ACC-DEC-256`, khususnya butir yang menyimpang tipis dari bunyi jawaban: pengecualian `JT` pada `ACC-DEC-254` butir 4, urutan dua langkah Alokasi Ulang (butir 9), akun alokasi wajib akun khusus yang belum pernah dipakai (butir 17), tabel pengaturan sendiri (butir 18), koreksi jenis `JA` global (butir 19), satu aturan per unit termasuk nonaktif (butir 25), dan satu baris `Program.cs` (`256`) | Rizki | **Tertutup** — `GATE-DESAIN-1203B`, 3 Desember 2026 |
| `OQ-239-1` | Apakah bagan akun dev dan produksi sudah memisah pendapatan per layanan, sehingga peta akun pendapatan berguna? DB dev tidak dibaca di sesi ini | Rizki | `LATER SLICE` — kesiapan uji dan cutover, bukan desain |
| `OQ-236-1` | Temuan sampingan: unit pada jurnal penyusutan diambil dari aturan posting yang tetap, padahal Aset mengirim satu kejadian per pusat biaya | Rizki + pemilik Aset | Tidak memblokir ACC-FIN-003; dibawa ke ACC-FIN-023 |

### Langkah berikutnya

1. ~~`design-business-module` (Amendment ACC-FIN-003)~~ — ditulis 3 Desember 2026 sebagai **`draft`** (manifest revisi 25; backend bagian 32, frontend bagian 22, PRD bagian 37, `ACC-API-0.24`, `ACC-VALIDATION-0.19`, `ACC-PERMISSION-0.15`, `ACC-STATE-0.9`, kamus data bagian 27, `flowcharts/13-alokasi-biaya.md`, uji `F111`..`F135`); `ACC-DEC-255` bertambah butir 17–30, `ACC-DEC-256` baru (`draft`). Tujuh tabel baru lewat migration `AddCostAllocation`. **Approved** Rizki 3 Desember 2026 ("saya setujui desain ACC-FIN-003, lanjut plan-module-delivery") sebagai `GATE-DESAIN-1203B`, termasuk `ACC-DEC-254` butir 4, `255`, dan `256`.
2. ~~Gerbang desain Rizki~~ — `GATE-DESAIN-1203B`, 3 Desember 2026; `OQ-255-1` tertutup.
3. ~~`plan-module-delivery`~~ — selesai 3 Desember 2026: roadmap finishing revisi 8, kartu `BE-ACC-FIN-003-01`..`04` dan `FE-ACC-FIN-003-01`..`03`, gelombang `FIN-11`. Izin migration `AddCostAllocation` **diberikan** Rizki 3 Desember 2026 lewat pertanyaan pilihan; Rizki membuat dan menerapkannya sendiri, agent berhenti sebelum `dotnet ef migrations add` dan membandingkan model dengan snapshot lebih dulu.
4. `build-module-backend` → `build-module-frontend`.


## Acceptance Criteria yang sudah dapat diuji
## Acceptance Criteria yang sudah dapat diuji
## Acceptance Criteria yang sudah dapat diuji
## Acceptance Criteria yang sudah dapat diuji

Tiga hal berikut sudah pasti apa pun jawaban atas pertanyaan terbuka, karena berasal dari
keputusan yang sudah disetujui.

| ID | Kriteria | Berasal dari |
|---|---|---|
| `ACC-AC-001` | Journal yang total debit dan total kreditnya tidak sama persis harus ditolak saat pengesahan. Contoh: debit Rp 10.000.000 lawan kredit Rp 9.999.999 ditolak | PRD §13 rule 1 |
| `ACC-AC-002` | Journal yang sudah disahkan tidak dapat diubah maupun dihapus lewat jalur mana pun, termasuk jalur administrator | `ACC-DEC-006` |
| `ACC-AC-003` | Satu kejadian keuangan yang sama, dikirim tiga kali, hanya menghasilkan satu journal. Pengiriman kedua dan ketiga mengembalikan hasil yang sama tanpa membuat catatan baru | PRD §24 |

---

## Langkah berikutnya

### Sudah selesai — Scope pass, 1 September 2026

1. ~~Owner menjawab 36 pertanyaan di atas~~ — **selesai**, menjadi `ACC-DEC-009` sampai `ACC-DEC-043`.
2. ~~Jalankan `/trace-existing-capabilities`~~ — **selesai**, hasilnya `01-existing-capability-map.md`.
3. ~~Selesaikan `ACC-DEP-001` sampai `ACC-DEP-003`~~ — `ACC-DEP-001` `RESOLVED`; `ACC-DEP-002`
   dan `ACC-DEP-003` tercatat sebagai utang, tidak lagi memblokir MVP.

### Sudah selesai — Amendment pass Phase 2, 8 September 2026

4. ~~Tutup `ACC-XM-001`~~ — **selesai sisi Accounting** lewat `ACC-DEC-044`. Ratifikasi owner
   Billing dan owner Finance masih tertunda.
5. ~~Jawab sembilan pertanyaan `DEFERRED`~~ — **selesai**, menjadi `ACC-DEC-045` sampai
   `ACC-DEC-053`, ditambah `ACC-DEC-054` sebagai turunan.

### Belum — gerbang wajib sebelum Phase 2 dirancang

6. Jalankan `/requirement-completeness-gate` untuk menilai kelengkapan requirement lintas modul.
7. Jalankan `/hospital-domain-architect` untuk menetapkan bounded context, ownership, dan dampak
   billing. Phase 2 menerima kejadian yang berasal dari tagihan pasien, sehingga kelonggaran
   "kemampuan non-rumah-sakit" pada `02-backend-architecture.md` bagian 1 **tidak berlaku**.
8. Baru sesudah keduanya lewat, jalankan `/design-business-module` untuk arsitektur Phase 2.

### Belum — sebelum implementasi Phase 2

9. ~~Bawa `ACC-DEC-044` dan `ACC-DEC-048` ke owner Billing dan Yasmin untuk diratifikasi.~~
   **Selesai** — `ACC-DEC-059` (9 Sep) dan `FIN-DEC-001` (20 Sep); ditutup `ACC-DEC-082`.
10. ~~Tunggu modul Finance berdiri (`ACC-DEP-004`, pemilik: Yasmin).~~ **Selesai** — diperiksa
    24 September 2026, `Areas/Corporate/FinanceManagement/` berdiri beserta kotak keluar kejadiannya.

### Sudah selesai — Amendment pass pasca-ratifikasi Finance, 24 September 2026

11. Sepuluh keputusan `ACC-DEC-082` sampai `ACC-DEC-091`; kontrak dan dokumen turunannya
    diselaraskan pada hari yang sama. Balasan untuk Finance:
    [`evidence/13`](evidence/13-balasan-accounting-untuk-finance.md).

### Belum — sesudah 24 September 2026

12. `design-business-module` (amendment): jalur kejadian saldo tanpa jurnal dan
    `AccountingEventReceiptDto` pada arsitektur backend.
13. `plan-module-delivery`: task Wave B — kotak masuk kejadian.
14. Gerbang cutover G1–G6 (`ACC-DEC-089`, `090`) dipantau sampai lolos; `ACC-TD-022` ada di jalur
    kritisnya dan bukan pekerjaan rekayasa.

Butir 12 dan 13 **selesai**: bagian 22 arsitektur di-approve lewat `GATE-DESAIN-0924`, dan Wave B
direncanakan lalu tuntas 28 September 2026.

### Sudah selesai — Amendment pass pasca-Wave B dan jawaban Finance, 28 September 2026

15. Sembilan keputusan `ACC-DEC-094` sampai `ACC-DEC-102`. `GATE-FIN-087` dibuka atas `FIN-DEC-035`
    (lihat `blueprint-manifest.md` bagian *Pembaruan 28 September 2026*).

### Belum — sesudah 28 September 2026

16. ~~Balasan untuk Finance: ratifikasi `ACC-DEC-098`, permintaan `ACC-DEC-099`..`102`, dan dua
    pelurusan (`Components`, bagian 5.5).~~ **Ditulis 28 September 2026** sebagai satu surat yang
    menjawab `evidence/05`, `06`, dan `07` sekaligus, memuat juga `ACC-DEC-103`..`106`:
    [`evidence/14`](evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md). Pemilik
    pengiriman: Rizki → Yasmin.
17. `design-business-module` (amandemen kecil): katalog `ACC-XMOD` bagian 3a menjadi 26 kode
    (sesudah `ACC-DEC-103`..`106`; sebelumnya ditulis 23),
    `03-frontend-architecture.md` bagian 11.2 (`ACC-DEC-097`), dan FR saldo subledger di PRD.
18. `plan-module-delivery`: kartu task baru untuk `ACC-DEC-095` (backend) dan `ACC-DEC-096`
    (backend + frontend).
19. Wave D `BE-ACC-P2-027` → `028` → `014`, hanya atas perintah Rizki. **`027` dan `028` ✅
    28 September 2026**; `014` ⛔ menunggu butir 21–22.

### Sudah selesai — Amendment pass rekonsiliasi saldo subledger, 28 September 2026

20. Delapan keputusan `ACC-DEC-107` sampai `ACC-DEC-114`. Temuan **T6 diputuskan** oleh `ACC-DEC-107`.
    Seluruhnya memilih opsi yang direkomendasikan. `ACC-DEC-115` menyusul saat approval `GATE-DESAIN-0928`.

### Belum — sesudah pass rekonsiliasi saldo subledger

21. ~~`design-business-module` (amendment)~~ **Selesai dan approved Rizki 28 September 2026 (`GATE-DESAIN-0928`).** Kontrak endpoint sisi subledger dan butir penghalang
    rekonsiliasi pada daftar periksa (`ACC-DEC-076`, `107`..`113`); `409` rekonsiliasi pada
    `submit-closing` dan `close` (`111`); `03-frontend-architecture.md` 11.3 dan 11.6 (`114`).
    Sekaligus amandemen tertunda butir 17 dan diagram class 22.3 (`AsOfDate` `DateTime` + kolom `date`).
    Draf ditunjukkan ke Rizki sebelum lanjut.
22. ~~`plan-module-delivery`~~ **Selesai dan approved Rizki 28 September 2026** (roadmap backend revisi 6, frontend revisi 7): lepaskan ⛔ `BE-ACC-P2-014` dan `FE-ACC-P2-016`, lalu selaraskan
    dependency dan grafiknya; tawarkan juga kartu butir 18 dan pemulihan butir menu Rekonsiliasi
    di `menu-items.jsx`.
23. Surat balasan ke Yasmin berisi tiga butir terbuka Finance dari pass ini (bagian *Keputusan
    rekonsiliasi saldo subledger*), digabung dengan `evidence/14` bila surat itu belum terkirim.
    Pemilik: Rizki → Yasmin.

### Sudah selesai — Amendment pass draft jurnal hasil kejadian, 29 September 2026

24. Enam keputusan `ACC-DEC-116` sampai `ACC-DEC-121`, seluruhnya memilih opsi yang direkomendasikan.
    OQ-034-1 dan OQ-034-2 roadmap backend revisi 7 **tertutup**. Satu celah setara ikut ditutup:
    jurnal hasil kejadian yang ditolak penyetuju kini menahan tutup bulan (`ACC-DEC-120`).

### Belum — sesudah pass draft jurnal hasil kejadian

25. ~~`design-business-module` (amandemen kecil)~~ **Selesai dan approved Rizki 29 September 2026 (`GATE-DESAIN-0929`):** `ACC-STATE` transisi kejadian `Terjurnal` → `Gagal`;
    `ACC-VALIDATION` penolakan sunting, pengecualian hapus `Rejected`, perluasan `UNPOSTED_JOURNALS`;
    `03-frontend-architecture.md` tombol Ubah dan Hapus pada Rincian Jurnal. Draf ditunjukkan ke Rizki.
26. ~~`plan-module-delivery`~~ **Selesai dan approved Rizki 29 September 2026**: `BE-ACC-P2-035` (roadmap backend revisi 8) dan `FE-ACC-P2-019` (roadmap frontend revisi 8), berpasangan.

### Sudah selesai — Amendment pass pelaku sistem, penjadwal, dan shift kasir, 30 September 2026

27. Tiga keputusan `ACC-DEC-122` sampai `ACC-DEC-124`, seluruhnya memilih opsi yang direkomendasikan. Sisi keputusan G-03 dan G-13 audit kesiapan
    29 September 2026 **tertutup**. Satu pertanyaan baru terbuka: OQ-124-1 (Rizki + Yasmin), tidak memblokir Phase 2.

### Belum — sesudah pass pelaku sistem, penjadwal, dan shift kasir

28. ~~`design-business-module` (amandemen kecil)~~ **Selesai dan approved Rizki 30 September 2026 (`GATE-DESAIN-0930`):** DoD Phase 2 butir 1 dan status `FR-P2-038` di `04-prd-to-mvp.md`, traceability, dan
    syarat G6 di `ACC-XMOD` bagian 13 (`ACC-DEC-124`).
29. **Tanpa kartu dan tanpa perubahan kode** (arahan Rizki 30 September 2026: task yang sudah selesai dinyatakan selesai,
    tidak membuat pekerjaan baru). `ACC-DEC-122` dan `123` dijalankan sebagai langkah operasional: admin sistem membuat
    pengguna "Sistem Akuntansi" per lingkungan, lalu Platform mengisi tiga nilai konfigurasi di server bersama dan produksi.

### Sudah selesai — Amendment pass jawaban atas surat Finance 15, 16, 21, 1 Oktober 2026

30. Tujuh keputusan `ACC-DEC-125` sampai `ACC-DEC-131`, seluruhnya memilih opsi yang direkomendasikan. Empat pertanyaan baru
    untuk Finance (OQ-131-1..4); OQ-124-1 tetap terbuka. Nol kartu kode baru.

### Belum — sesudah pass jawaban atas surat Finance

31. ~~Surat balasan `evidence/16` dikirim Rizki kepada Yasmin~~ **Terkirim** — dijawab Finance lewat `finance-management/evidence/22`, 1 Oktober 2026.
32. ~~Katalog `ACC-XMOD` bagian 3a dan syarat G6 bagian 13~~ **Selesai 1 Oktober 2026** — `ACC-XMOD-0.6`.

### Sudah selesai — Amendment pass jawaban atas surat Finance 22 dan permintaan kode sewa, 5 Oktober 2026

33. Sembilan keputusan `ACC-DEC-132` sampai `ACC-DEC-140`, ditulis dari keputusan tertulis Rizki tanpa wawancara ulang. Enam
    pertanyaan baru (OQ-132-1, OQ-132-2, OQ-133-1, OQ-136-1, OQ-136-2, OQ-139-1); OQ-131-1..4 dan OQ-124-1 tertutup. Nol kartu kode baru.

### Belum — sesudah pass jawaban atas surat Finance 22

34. ~~`ACC-XMOD-0.7`: katalog bagian 3a, sisa terbuka bagian 9, dan gerbang bagian 13~~ **Selesai 5 Oktober 2026** — `ACC-XMOD-0.7`.
35. Surat balasan `evidence/18` dikirim Rizki kepada Yasmin, dengan tembusan owner Billing untuk butir 22.1.
