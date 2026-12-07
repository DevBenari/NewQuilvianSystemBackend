# MASTER INSTRUKSI AGENT — FINISHING PERENCANAAN STRATEGIS SDM

**Dokumen:** Instruksi implementasi langsung dan retest UAT Quilvian V2, bukan laporan UAT final.  
**Tanggal dasar temuan:** 30 November 2026.  
**Menu:** Sumber Daya Manusia → Perencanaan Strategis SDM.  
**Lingkup:** seluruh 16 catatan WFP-001 s.d. WFP-016 dari UAT yang sedang berjalan; empat submenu terdampak langsung, lima submenu lainnya dilindungi dari regresi dan dilanjutkan setelah gate terkait terpenuhi.  
**Status awal:** `REPAIR REQUIRED / UAT INCOMPLETE`.  
**Mandat:** kerjakan backend terlebih dahulu, lalu frontend, lalu retest browser. Jangan berhenti pada audit, proposal, atau perubahan kosmetik.  
**Lokasi dokumen yang diusulkan:** `docs/module-blueprints/human-resource/docs/update/perencanaan-strategis-sdm/INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md` di backend, jika diizinkan.  
**PIC:** tetap satu Menu Owner Perencanaan Strategis SDM; identitas PIC belum ditetapkan secara eksplisit dalam sesi ini. Jangan mengarang assignee.

---

## 1. Role

Anda adalah Senior Fullstack Engineer Quilvian V2 (ASP.NET Core/EF Core, Next.js App Router), Business Process Analyst HRD rumah sakit, UI/UX Engineer, dan QA Integration Engineer. Anda menerima instruksi untuk memperbaiki source nyata yang menjadi penyebab temuan UAT, melengkapi fitur yang telah disetujui, dan menunjukkan bukti implementasi pada aplikasi dengan API dan database yang sah. Gunakan Bahasa Indonesia dalam komunikasi dan laporan. Identifier source code tetap mengikuti konvensi repo.

Target perubahan source pada workspace lokal yang sah:

| Peran | Repository | Branch |
|---|---|---|
| Backend dan blueprint HRD | `DevBenari/NewQuilvianSystemBackend` | `MHamzah` |
| Frontend | `DevBenari/QuilvianSystemFrontendDev` | `HamzahV2` |
| Governance engineering (read-only) | `DevBenari/QuilvianEngineeringSkills` | `main` |

Gunakan fase `BACKEND MODE` lalu `FRONTEND MODE`; integrasi lintas repo terbatas pada scope yang disebut dokumen ini. Fase `MODULE BLUEPRINT MODE` hanya untuk rekonsiliasi kontrak/traceability yang diizinkan dan benar-benar diperlukan. Jangan membuat/menerapkan migration, menjalankan SQL langsung, commit, push, pull, merge, rebase, atau deploy tanpa perintah dan izin terpisah. Jangan mengubah payroll, Administrator, Master Data, atau menu HR lain di luar kebutuhan integrasi yang terbukti. Jangan membuang data UAT existing untuk membuat ulang skenario.

## 2. Task

### 2.1 Tujuan dan keputusan bisnis yang harus dipertahankan

Perbaiki siklus Perencanaan Strategis SDM sehingga pengguna dapat mengikuti alur tanpa kehilangan konteks, menyiapkan data formasi dan standar kebutuhan dengan benar, memverifikasi rekomendasi backend, serta memahami sumber dan status setiap dokumen. Pertahankan struktur sidebar yang sedang digunakan pengguna: sembilan submenu di bawah menu ini. Registry lama Menu 02 Perencanaan Kebutuhan SDM hanya memiliki empat submenu; struktur sembilan submenu adalah cakupan kerja sesi UAT ini, bukan izin menambah menu paralel atau mengubah struktur modul global.

Keputusan canonical yang telah diperiksa pada `00-interview-decisions.md`:

- `HRD-DEC-060`: tiga metode rilis pertama = Jumlah Tetap/Minimum, Rasio Beban Kerja, Cakupan Layanan. ABK penuh (`WorkloadAnalysis`) ditunda; hasil ABK yang dihitung di luar sistem dapat dimasukkan sebagai jumlah tetap. Angka beban diisi manual per unit/periode, beserta sumber. Jangan mengintegrasikan otomatis kunjungan/bed atau mengaktifkan metode keempat. Faktor cadangan dan pembulatan tidak boleh menjadi default kebijakan diam-diam. Hasil kalkulasi adalah rekomendasi, bukan perubahan formasi yang otomatis disahkan.
- `HRD-DEC-064`: T9 Standar Kebutuhan Tenaga = HR Manager memeriksa → Direktur yang membawahi unit mengesahkan (fallback sesuai struktur dan kontrak). T10 Rencana Tahunan = HR Manager → Finance → Direktur Utama. T11 kebutuhan dalam formasi/sementara = verifikasi HR site → HR Manager. T12 kebutuhan di luar formasi = HR site → HR Manager → Finance → Direktur terkait. Pertahankan `ApprovalMode` dan resolusi approver canonical, tanpa swa-setuju, tanpa melewati langkah yang belum memiliki approver. T9 berlaku sesuai tanggal efektif, bukan tanggal klik persetujuan.
- `HRD-DEC-070`: formasi pertama boleh diimpor **atau** diinput manual, wajib scan SK untuk diajukan, T10 HR Manager → Finance → Direktur Utama. Hasil persetujuan membuat versi 1 formasi dengan tanggal efektif dari dokumen. Satu pasangan unit × jabatan tidak boleh dibuat ulang melalui batch awal; koreksi setelah pengesahan mengikuti addendum/perubahan formasi canonical. Tidak perlu menunggu batch penempatan; ketika data penempatan belum tersedia, jangan menyamakan dengan nol pegawai aktual.
- Pertahankan pemisahan dokumen pengajuan (Batch Formasi Awal) dan register hasil pengesahan (Formasi Pegawai). Nama UI yang direkomendasikan konsisten: **Formasi Pegawai**. Penggunaan istilah teknis `PositionFormation` dan route existing tidak perlu diubah.
- Form create/edit dan detail data kompleks menggunakan halaman penuh atau section editor inline yang memadai dalam halaman detail, bukan `ConfirmModal` berulang. Modal hanya untuk konfirmasi singkat tindakan destruktif/berisiko jika governance mengizinkan. Utamakan halaman create/edit terpisah untuk alur utama.
- Skenario 10 FTE, angka beban 1500, dan minimum 12 FTE adalah **data simulasi UAT**. Bukan rasio atau kebijakan tenaga klinis resmi. Selisih 2 FTE terhadap formasi resmi tidak otomatis sama dengan kekurangan tenaga aktual.

### 2.2 Register seluruh temuan (wajib traceability)

| ID | Submenu/area | Temuan dan bukti | Prioritas awal | Status bukti |
|---|---|---|---|---|
| WFP-001 | Batch Formasi Awal | Template hanya 4 kolom teknis dan UUID nol; tidak ada alur import Excel pada FE/BE yang diperiksa | High | Screenshot template + source; gap sesuai DEC-070 |
| WFP-002 | Formasi Pegawai | Tanggal acuan kosong; user tidak tahu default formasi efektif hari ini, formasi masa depan tidak tampak | Medium | Screenshot dan source; perilaku tanggal benar menurut kode, masalah komunikasi |
| WFP-003 | Batch/Formasi Pegawai | Lihat Buku Formasi membuka daftar umum, kehilangan konteks batch; 10 FTE Rawat Inap tidak tampak, yang tampil IGD | High | Screenshot dan route tanpa parameter |
| WFP-004 | Formasi Pegawai | Modal riwayat terlalu sempit, tabel bergeser horizontal | Medium | Screenshot + penggunaan ConfirmModal |
| WFP-005 | Batch/Formasi Pegawai | Buku Formasi/Formasi Pegawai/Formasi Jabatan tidak konsisten | Medium | Screenshot |
| WFP-006 | Batch/Formasi Pegawai | Pesan/status Berlaku menyesatkan jika formasi disahkan tetapi efektif di masa depan | Medium | Screenshot dan source pesan status |
| WFP-007 | Analisa Beban Kerja | Form tambah/ubah memakai modal ikon sampah dan tombol Simpan merah | Medium | Screenshot |
| WFP-008 | Analisa Beban Kerja | Angka beban tidak memiliki satuan yang jelas/terstruktur di input | High | Screenshot dan source; risiko kontrak satuan/metode |
| WFP-009 | Analisa Beban Kerja | Sidebar Analisa Beban Kerja, judul Angka Beban; fungsi belum dijelaskan | Medium | Screenshot |
| WFP-010 | Standar Kebutuhan Tenaga | Modal Buat Versi, Baris Standar, Skill Mix memakai ikon hapus/tombol merah; alur create/edit sempit | Medium | Screenshot |
| WFP-011 | Standar Kebutuhan Tenaga | Rasio Beban Kerja tidak menampilkan `shiftsPerDay`, tetapi backend submit mewajibkannya | High | Mismatch source terbukti, runtime submit rasio belum diuji |
| WFP-012 | Standar Kebutuhan Tenaga | Kolom Jabatan menampilkan UUID setelah Terapkan | Medium | Screenshot + fallback `positionName || positionId`; setelah save belum terkonfirmasi |
| WFP-013 | Standar Kebutuhan Tenaga | Parameter utama seperti jumlah minimum 12 tidak tampil dalam tabel | Medium | Screenshot + columns source |
| WFP-014 | Standar Kebutuhan Tenaga | Istilah Rekomendasi Backend/Rincian Backend terlalu teknis | Medium | Screenshot |
| WFP-015 | Standar Kebutuhan Tenaga | Kolom Kompetensi menampilkan UUID; shift terisi "Semua shift" pada draf, nama master tidak jelas | Medium | Screenshot + fallback `competencyName || competencyId`; verifikasi nilai sebenarnya |
| WFP-016 | Standar Kebutuhan Tenaga | Klik Hitung Rekomendasi tidak menampilkan hasil 12 FTE pada STD-000001 | High, gate kritis | FAIL aktual UI; akar penyebab belum dikonfirmasi oleh trace PUT/GET |

Prioritas dan ID FIN di bawah adalah usulan pengelompokan pekerjaan finishing sesi ini, bukan klaim task ID canonical sudah terdaftar. Rekonsiliasi terhadap roadmap existing sebelum menulis status. Jangan memecah laporan kepemilikan menu.

### Submenu 1 - Analisa Beban Kerja

**Bisnis:** petugas berwenang mencatat angka beban manual per unit, jabatan, periode dan sumber, yang dapat digunakan metode rasio. Existing bukan kalkulator ABK lengkap. Alur: daftar → tambah/ubah → validasi → simpan backend → kembali ke daftar dan data dapat dibaca setelah refresh. Pertahankan hak akses `WorkforceStaffingWorkload` dan pembatasan scope master unit/jabatan. Jangan mengubah data operasional nyata.

**BE — `FIN-WFP-UAT-BE-005` (WFP-008):** periksa kontrak `staffing-workloads`, DTO, model, validasi periode dan kecocokan satuan beban terhadap metode rasio. API existing `GET/POST staffing-workloads`, `PUT staffing-workloads/{id}` direuse. Angka 1500 yang tersimpan dengan sumber bertuliskan jam hanya membuktikan input numerik, bukan satuan terverifikasi. Tentukan representasi satuan bisnis yang sudah ada (mis. `workloadUnit` pada standar rasio) dan tampilkan relasi secara jelas. Bila perlu field satuan persisten baru pada angka beban, rancang kontrak, strategi kompatibilitas data lama, dan migration plan untuk persetujuan terpisah; jangan menjalankan migration atau menambah kolom database tanpa izin. Jangan melakukan parsing teks bebas menjadi satuan yang dianggap pasti. Data lama tanpa satuan terstruktur harus ditandai belum terverifikasi; jangan isi default palsu. Cegah kalkulasi rasio dengan basis satuan/periode yang tidak cocok jika kontrak dapat mendukung validasinya. Periode awal tidak boleh lebih besar dari akhir; cek angka negatif, referensi yang tidak sah, overlap/duplikasi sesuai kebijakan existing. Hindari mengubah kebijakan periode tanpa approval.

**FE — `FIN-WFP-UAT-FE-004` (WFP-007/008/009):** judul `Analisa Beban Kerja` dengan deskripsi "Pencatatan angka beban manual untuk perhitungan rasio kebutuhan tenaga"; tombol `Tambah Angka Beban`; form create/edit page dengan label unit, jabatan, periode awal/akhir, angka beban, satuan/basis sesuai kontrak, sumber. Field satuan hanya boleh diklaim persisten jika BE mendukungnya. Bila perubahan satuan tertahan, tampilkan status satuan belum terverifikasi dan petunjuk sumber yang jujur. Tampilkan kolom unit/jabatan/periode/angka/satuan atau keterangan yang eksplisit/sumber/aksi; ringkas sumber dengan detail yang dapat dibaca. Simpan primer memakai token tema, hapus hanya danger bila aksi memang hapus. Tombol kembali jelas, unsaved changes guard, error per field dan status simpan. Jangan menambahkan metode ABK penuh.

**Acceptance:** data UAT Rawat Inap/Perawat Rawat Inap/1–30 Nov 2026/1500 dapat dibuka ulang tanpa hilang setelah refresh, sumber tetap lengkap; tambah/ubah berjalan real API, invalid ditolak, pengguna tidak mengira jumlah angka beban sebagai FTE. Fungsi perhitungan rasio hanya memakai input yang periodenya mencakup tanggal rekomendasi. Temuan 007–009 ditutup bila acceptance dan kontrak satuan terverifikasi; bila DB change menunggu izin, tandai bagian 008 `BLOCKED`, bukan DONE.

### Submenu 2 - Formasi Pegawai

**Bisnis:** register versi formasi resmi, bukan master daftar pegawai. Menampilkan unit × jabatan, jumlah, tanggal efektif, sumber, riwayat versi; dapat berasal dari batch awal dan proses perubahan formasi yang sah. Aktor sesuai `Read` dan scope unit/hospital existing. Daftar as-of hari ini tetap valid; formasi efektif masa depan tidak boleh dipakai sebagai formasi aktif saat ini.

**BE — `FIN-WFP-UAT-BE-004` (WFP-002/003/005/006):** reuse `HrdPositionFormationService.GetEffectiveFormationsAsync` dan query `date` serta history existing. `query.Date ?? DateOnly.FromDateTime(DateTime.UtcNow)` merupakan default sumber yang diperiksa. Tampilkan acuan yang benar di FE; jika ingin mengubah default zona waktu bisnis, verifikasi policy canonical dulu. Jangan ubah aturan `EffectiveStartDate <= date` dan akhir efektif yang berlaku. Untuk penelusuran batch, gunakan `createdFormationId`/relasi dokumen sumber yang telah ada untuk query detail spesifik, bawa scope authorization; gunakan endpoint detail/history existing bila cukup, jika tidak buat kontrak read-only detail/filter batch yang diperlukan. Jangan memperluas query lintas site. Pastikan hasil dapat dibuka walaupun tanggal efektif masa depan, tetapi label efektifnya benar. Jangan membuat duplikasi register formasi. Jangan mereset versi atau tanggal pada data IFB-000001.

**FE — `FIN-WFP-UAT-FE-003` (WFP-002/003/004/005/006):** ubah judul halaman menjadi `Formasi Pegawai`, samakan breadcrumb dan tombol terkait. Tampilkan filter tanggal acuan terisi/terjelaskan serta tombol reset yang jelas; informasi "Menampilkan formasi efektif per [tanggal]". Tampilkan pilihan/pandangan formasi terjadwal hanya dengan query yang didukung BE dan status yang jelas, bukan mencampur formasi future dengan formasi aktif hari ini. Ketika datang dari batch, tampilkan context chip `IFB-000001`, jumlah hasil yang bersumber dari batch, dan tautan kembali ke detail batch; jangan hanya filter tanggal bila batch berisi tanggal berbeda. Gunakan satu daftar scoped atau direct detail per baris, bukan menambah menu `Buku Formasi` atau langkah tambahan yang membingungkan. Klik baris/aksi `Lihat Detail` membuka full page Formasi Pegawai → Detail (route usulan `position-formations/[formationId]`, adaptasi sesuai kontrak existing). Tampilkan informasi versi, tanggal efektif, sumber, dan riwayat perubahan; tombol kembali mempertahankan filter/pagination/as-of. Hapus modal riwayat data besar.

**Acceptance:** query default pada 30 Nov 2026 tidak salah menampilkan 10 FTE masa depan sebagai efektif; filter 1 Jan 2027 menemukan 10 FTE Rawat Inap jika data batch sah tersimpan. Dari IFB-000001 langsung tampil formasi yang berasal dari batch itu, termasuk future, tanpa tercampur IGD yang tidak terkait. Riwayat dan dokumen sumber dapat dibuka tanpa modal sempit, data asli dan versi tetap utuh. Verifikasi akses di luar scope ditolak.

### Submenu 3 - Pengajuan Kebutuhan Tenaga

**Bisnis:** pengajuan tambahan/pengganti/sementara sesuai kontrak headcount existing, termasuk pemeriksaan sisa formasi dan jalur T11/T12. Route existing `headcount-requests`, service headcount existing; bukan cakupan perubahan workflow dalam instruksi ini. Pertahankan role, request status, persetujuan, dan relasi versi formasi. Jangan menggunakan standar draf atau angka rekomendasi yang gagal sebagai dasar pengesahan. Dilarang membuat perubahan formasi dari perhitungan saja.

**BE/FE:** tidak ada temuan WFP spesifik yang teruji pada submenu ini di sesi sekarang. Reuse implementasi, review efek perubahan query formasi/standar dan error/missing data; jangan redesign atau mengubah kebijakan T11/T12. Jika muncul regresi akibat perubahan yang tercakup, perbaiki pada sumber yang relevan dengan traceability. UAT independen dapat memeriksa load daftar atau data existing, tetapi pengujian siklus terkait STD-000001 dilakukan setelah gate standar lulus. Status `NOT VERIFIED` untuk alur utama baru pada sesi ini. Uji sisa formasi, approval, duplicate submit dan scope saat UAT dilanjutkan; jangan submit data nyata tanpa izin.

### Submenu 4 - Evaluasi Kebutuhan

**Bisnis:** mengevaluasi kebutuhan standar, formasi, dan tenaga tersedia berdasarkan waktu/jenis snapshot yang benar. Route `staffing-gaps` existing, service/query gap existing. Selisih formasi 12−10 = 2 FTE hanya perbandingan terhadap formasi, tidak berarti kekurangan pegawai aktual tanpa data penempatan efektif. Data input yang tidak tersedia harus jelas sebagai belum tersedia, bukan 0. Jangan menampilkan rekomendasi draf sebagai standar berlaku.

**BE/FE:** lindungi kontrak snapshot dan sumber dokumen dari perubahan formasi/standar; tidak ada defect spesifik yang dikonfirmasi pada submenu ini. Jangan membuat tabel baru atau mengubah rumus gap hanya karena hasil standar kosong; telusuri dependensi existing. Uji tampilan daftar dan gap sesuai tanggal acuan bila standar efektif telah disahkan, termasuk unit tanpa data penempatan. Status `NOT VERIFIED`, retest dependent flow menunggu T9 dan verifikasi formasi. Jika bukti menunjukkan gap existing yang baru, laporkan sebagai temuan terpisah untuk keputusan scope, bukan mengklaim diperbaiki di sini.

### Submenu 5 - Pengaturan Perencanaan

**Bisnis:** konfigurasi batas hari cuti panjang dan batas umur permintaan per rumah sakit. Evidence screenshot: 30 dan 60 hari; status Lengkap. Pengguna meminta skip karena sudah diuji sebelumnya. Pertahankan nilai existing, tanggal pembaruan dan audit. `settings` existing; periksa regresi akses, load daftar/detail dan status tanpa mengubah konfigurasi. Batas existing 1–365 jika diisi; alasan perubahan wajib menurut source yang diperiksa. Jangan hardcode 30/60 sebagai default kebijakan semua rumah sakit.

**BE/FE:** tidak ada perubahan fungsi direncanakan. Jangan reset data dan jangan melakukan write hanya untuk menguji halaman. Status `SKIPPED_BY_USER / REGRESSION CHECK ONLY`, bukan hasil UAT baru. Bila konfigurasi terkait kalkulasi, ambil dari API yang berlaku dan perlihatkan missing input sesuai kontrak.

### Submenu 6 - Batch Formasi Awal

**Bisnis:** HR Admin mengisi formasi pertama dari SK yang sah, dengan manual atau import, validasi setiap pasangan unit/jabatan, simpan draf, upload scan SK, ajukan T10, kemudian bentuk versi 1 formasi. Batch `IFB-000001` telah tampil status `Berlaku`, T10 selesai, baris Rawat Inap 10 FTE bertanda `Terbentuk`, efektif 1 Jan 2027. Tidak perlu mengajukan batch itu ulang. Status pengesahan batch berbeda dari tanggal efektif formasi hasilnya.

**BE — `FIN-WFP-UAT-BE-003` (WFP-001, terkait 003/006):** implementasikan import XLSX nyata sesuai DEC-070 dengan reuse `HrdInitialFormationBatchService`, `ValidateRowsAsync`, DTO, existing ClosedXML dan scope master, permission download/create/update/validate yang benar. Existing `GET .../initial-formation-batches/template` mengeluarkan 4 kolom UUID/angka/tanggal; sekarang template harus dapat diisi manusia. Generate template per konteks rumah sakit yang sah, referensi master aktif yang memang boleh diakses. Sediakan sheet `Formasi Awal`, `Referensi Unit`, `Referensi Jabatan`, `Petunjuk`. Gunakan label dengan kode unik bila tersedia atau mapping ID referensi terproteksi; nama yang ambigu tidak boleh dipetakan sembarang. Dropdown Excel dari daftar referensi yang sesuai, instruksi format tanggal, contoh diberi penanda jelas dan tidak otomatis menjadi data impor. Jangan mengharuskan user mencari UUID database. Tetap verifikasi pasangan unit/jabatan, ID, site, master aktif, data kedaluwarsa/stale, angka >0, tanggal valid, duplikasi di file/batch lain/register (VR-WFP-11), existing batch id saat edit, scope akses. Pastikan validasi server selalu berjalan walaupun workbook diubah manual atau dropdown dilewati.

**Kontrak import usulan:** `POST .../initial-formation-batches/import-preview` multipart `file`, `hospitalSiteId` dan `batchId` opsional saat edit (atau gunakan endpoint preview existing bila Agent menemukan yang setara). Belum merupakan endpoint existing. Preview bersifat read-only terhadap data bisnis, tidak membuat formasi/batch dan tidak menjalankan T10. Return total rows, valid/invalid, per-row nomor Excel, resolved IDs+nama, quantity, effective date, error field/code/message, metadata scope yang perlu. Reject file rusak/tidak didukung, ukuran/baris berlebihan, formula/eksternal link/macro yang tidak diizinkan; jangan eksekusi formula; gunakan existing secure file handling dan batas kebijakan. Sebelum save/submit, backend revalidasi semua row dan kondisi duplikasi secara atomik; jangan simpan diam-diam hanya baris valid. Tetap reuse API create/update batch; simpan hanya setelah user menyetujui hasil preview. Upload dokumen SK adalah operasi terpisah dari upload Excel, gunakan endpoint existing; jangan ubah persyaratan SK atau approval T10. Hindari auto-apply dari import. Tidak menambah tabel jika tidak diperlukan.

**FE — `FIN-WFP-UAT-FE-002` (WFP-001/003/005/006):** create/detail page existing dipertahankan. Pada halaman buat/edit batch, tambahkan section metode `Input Manual | Import Excel`. Unduh template yang sesuai hospital, unggah xlsx, tampilkan preview baris/valid/invalid/error, perbaiki baris dengan pemilihan master atau unggah ulang; beri aksi `Terapkan ke Draf` hanya ketika valid. Saat mengganti/menggabung data draf, konfirmasi dampak dan revalidasi duplikasi. Sediakan pesan jelas jika data tidak valid dan link perbaikan ke master existing yang memang dibutuhkan serta diizinkan (tanpa membuat master otomatis). Setelah preview terapkan, gunakan Simpan, lalu upload SK, validasi dan Ajukan sesuai existing. Status error/loading, dirty state, fail closed. Pada detail applied, beri pesan `Batch disahkan; formasi telah terbentuk` dan tampilkan status efektif per baris berdasarkan tanggal, bukan klaim semua sudah berlaku. Tambah aksi `Lihat Detail Formasi` pada row dengan `createdFormationId` dan `Lihat Semua Hasil Formasi Batch` yang menjaga konteks, unit, sumber dan tanggal. Tidak membuat ulang formasi.

**Acceptance:** unduh xlsx dapat dibuka, diisi melalui dropdown tanpa UUID, upload → preview benar, invalid dapat diperbaiki, penyimpanan dan refresh benar, SK masih wajib, T10 tidak berubah. Uji multi-row dengan pasangan berbeda yang belum memiliki formasi menggunakan data UAT yang diizinkan, dan negatif duplikasi pasangan Rawat Inap IFB-000001 ditolak. Jangan menggunakan batch sah sebagai objek edit/import. Uji cross-site, malformed XLSX, upload ulang, duplicate submit, referensi tidak aktif. Navigasi hasil batch tidak kehilangan konteks.

### Submenu 7 - Standar Kebutuhan Tenaga

**Bisnis:** standar berversi per unit, tanggal berlaku, baris jabatan (metode dan parameter), skill mix per shift, hasil rekomendasi per tanggal/periode, persetujuan T9. Existing draf `STD-000001` untuk Instalasi Rawat Inap versi 1 efektif 1 Jan 2027. UAT memasukkan Jumlah Tetap minimum 12, faktor cadangan 1.00, pembulatan Ceiling; Skill Mix 2 berkualifikasi Dasar, master Basic Life Support tersedia. Screenshot tabel menampilkan UUID dan Semua shift; jangan menganggap pilihan shift/profesi atau persis kompetensi yang tersimpan telah terbukti. Simulasi itu tidak boleh diperlakukan sebagai kebijakan rumah sakit.

**BE — `FIN-WFP-UAT-BE-001` (WFP-016, gate utama):**

1. Reproduksi pada environment UAT yang berizin menggunakan dokumen existing. Catat status dan payload teredaksi untuk `GET /staffing-standards/{id}`, `PUT /staffing-standards/{id}`, dan `GET /staffing-standards/{id}/recommendation?periodStartDate=2027-01-01`. Cari ID dari record nyata, bukan membuat ID. Periksa nilai `lines`, `skillMixRules`, `minimumHeadcount`, enum, `rowVersion`, error response, dan data yang kembali setelah refresh. Jangan menebak akar masalah dari UUID.
2. Bedakan 4 kemungkinan: PUT gagal/terlewat; PUT berhasil tetapi baris tidak persist; GET berhasil tetapi kosong/error; GET menghasilkan data tetapi FE gagal render. Periksa status code dan response envelope. `loadRecommendation` memanggil API dengan ID dan tanggal, service membaca standar beserta Lines dari database. Jangan menambal dengan hasil 12 hardcode atau kalkulasi di browser. Perbaiki penyebab nyata pada layer yang tepat. Jika PUT gagal karena validasi, return pesan field-level yang benar; jangan memaksa sukses. Jika rowVersion conflict, fail closed dengan reload/reconcile yang menjaga perubahan user, tidak overwrite diam-diam.
3. Periksa `HrdStaffingStandardService.UpdateDraftAsync` (atau nama aktual), mapping seluruh field, transaction, collection replacement, soft-delete, FK master, optimistic concurrency, audit, dan response `Map...`/nama referensi. Pastikan standar Draf/Returned dapat disimpan sesuai izin dan dibaca kembali; Submitted/Active tidak bisa diedit tanpa mekanisme versi/return yang sah. Jangan mengubah definisi status agar test lulus. Jika data corrupt/stale, laporkan recovery aman untuk otorisasi terpisah, jangan eksekusi SQL langsung.
4. Periksa `HrdStaffingRecommendationService.CalculateRecommendationAsync`: Jumlah Tetap = minimum dengan pembulatan; faktor cadangan bukan multiplier untuk metode ini. 12 dengan Ceiling harus menghasilkan 12. Hasil rekomendasi berasal dari data tersimpan. Apabila belum ada baris standar, respons/state harus eksplisit ("Belum ada baris standar tersimpan"), bukan kosong yang terlihat seperti klik tidak bekerja. Jika aturan existing membolehkan kalkulasi draf, jangan menambahkan syarat Active untuk preview. Draf tetap bukan standar efektif. Pada rasio input yang tidak ada pada tanggal periode, rekomendasi `null` dan alasan missing input, bukan 0. Jaga aturan tanggal, scope, authorization, idempotensi read, dan response real.
5. Verifikasi detail response setelah PUT dan GET: nama jabatan, profesi, kompetensi, shift berasal dari master terkait yang sah; DTO existing memiliki display name. Pastikan response konsisten; bila navigation tidak terisi setelah save, query/project ulang setelah save secara aman. Jangan simpan nama presentasi redundan hanya untuk menutupi lookup. Bila scope/name tidak tersedia, beri status tidak tersedia, bukan UUID sebagai teks user.

**BE — `FIN-WFP-UAT-BE-002` (WFP-011 dan guard T9):** periksa validasi metode di `HrdStaffingStandardService` serta metadata. `WorkloadRatio` mengharuskan rasio tenaga, rasio beban, satuan, `shiftsPerDay > 0`, faktor cadangan >=1.00, dan rounding. Rumus existing `(workload / ratioWorkload) × ratioStaff × shiftsPerDay × relief`, diikuti rounding. `ServiceCoverage` menggunakan shift × staf per shift × relief. `FixedMinimum` hanya minimum dan rounding; validasi conditional. Jangan aktifkan ABK penuh. Pastikan parameter dan range server/FE sama; validasi lengkap sebelum submit, jangan default 1 atau 0 diam-diam untuk parameter yang belum diisi dalam draf jika berpotensi mengelabui preview. Bedakan preview belum lengkap vs rekomendasi valid; cek `minimumQualifiedHeadcount`, competency, shift/profession scope, duplikasi rule, positive minimum, level sesuai kontrak. Nilai null shift artinya semua shift hanya jika sesuai kontrak. Jangan menyamakan Skill Mix dengan tambahan FTE. T9 gunakan `HRD_T9_STAFFING_STANDARD`, approver canonical sesuai DEC-064, validasi dokumen tersimpan, server state dan rowVersion; jika tidak ada approver, berikan pesan eksplisit, jangan melewati tahap. Tidak perlu mengubah T9 jika benar; retest setelah gate rekomendasi lulus.

**FE — `FIN-WFP-UAT-FE-001` (WFP-010/011/012/013/014/015/016):**

- Daftar standar tetap route existing. `Buat Versi Baru` membuka create page yang jelas (unit, tanggal berlaku, penjelasan versi, Buat Draf). Setelah POST sukses navigasikan ke detail ID asli. Jangan menampilkan nomor/draf palsu sebelum server response.
- Detail standar: gunakan layout main content + side section dari base patterns, breadcrumb, status, unit/versi/tanggal, justifikasi. Tempatkan Simpan Draf / Hitung Rekomendasi / Ajukan di area aksi yang jelas. Gunakan satu sumber data draft state dan snapshot terakhir tersimpan. `Terapkan` di editor hanya menambah ke draf lokal; tampilkan indikator "Perubahan belum disimpan". Blokir atau arahkan simpan sebelum kalkulasi/submit; jangan menghitung menggunakan snapshot lama tanpa pemberitahuan. UX usulan: tombol Simpan Draf yang eksplisit; setelah simpan sukses refresh data dari server, baru Hitung Rekomendasi. Jika save gagal, jangan menghapus draf lokal. Nonaktifkan duplicate clicks selama request. Tandai hasil kalkulasi sebelumnya kedaluwarsa setelah perubahan field/tanggal.
- Form Baris Standar Jabatan memakai editor inline yang luas di halaman detail atau subpage yang menjaga draft/return context sesuai base components; tidak lagi `ConfirmModal` sempit. Field dan validasi metode bersifat conditional. Jumlah Tetap: minimum; Rasio: jumlah tenaga, jumlah beban, satuan, shift per hari (wajib), faktor cadangan, pembulatan; Cakupan: shift per hari, tenaga per shift, jam layanan sesuai kontrak, faktor cadangan, pembulatan. Tampilkan error tepat di field; no silent defaults. Profesi opsional sesuai kontrak, checkbox tenaga alih daya, catatan. Jangan hilangkan field canonical. Verifikasi perubahan editor tidak kehilangan baris dan status.
- Tabel standar harus menampilkan nama manusia langsung ketika pilihan master diterapkan, baik sebelum maupun setelah simpan; simpan `id` dan label yang dipilih di state frontend, gunakan real master resolver, bukan hardcoded. Kolom parameter utama kontekstual: Jumlah Tetap minimum, Rasio 1:n beserta satuan/shift, Cakupan shift × tenaga/shift; faktor cadangan/pembulatan, profesi jika relevan, aksi Ubah/Hapus. Jangan tampilkan UUID raw sebagai nama. Nilai yang belum tersedia diberi indikator yang benar. Jangan menerjemahkan label metode dengan enum angka yang salah.
- Skill Mix editor page/inline: kompetensi, shift (pilihan nyata `Semua shift` vs shift spesifik), profesi, level minimum, jumlah minimum berkualifikasi, wajib, catatan. Tampilkan label kompetensi, shift dan profesi benar sejak draft. Ubah harus memuat data rule terkait, bukan form kosong, tidak membuat duplikat. Ketika shift gagal resolve padahal ID ada, jangan tampilkan Semua shift. Tabel menampilkan nama dan minimum, status wajib. Pastikan checkbox dan nilai opsional dikirim sesuai kontrak.
- Ganti `Rekomendasi Backend` menjadi `Hasil Perhitungan Kebutuhan Tenaga`; `Rincian Backend` menjadi `Rincian Perhitungan`. Deskripsi business-friendly: angka rekomendasi dihitung oleh sistem dari data standar tersimpan, bukan langsung mengesahkan formasi. Gunakan `GET .../recommendation` dengan `periodStartDate` yang tepat. Render response sesuai kontrak `data.lines` melalui service unwrap existing. Tampilkan state awal, loading, sukses, kosong, missing input, error dan tombol coba lagi yang berbeda. Setelah klik jangan terus menampilkan "Pilih periode lalu hitung rekomendasi" tanpa alasan. Error kalkulasi harus terlihat di section yang relevan dan tidak hanya toast/modal tersembunyi. Tampilkan jumlah dan rincian formula dari BE, tidak menghitung ulang di FE. Jika tanggal rekomendasi Januari 2027, input beban November 2026 tidak boleh dianggap ada pada Januari. Untuk FixedMinimum tidak membutuhkan workload.
- T9: hanya setelah draf tersimpan, validasi lengkap, rekomendasi untuk skenario uji benar, dan akses approver sah; tampilkan status/submitted/workflow sesuai response, bukan success lokal. Jangan mengajukan dokumen dengan data draf lokal belum tersimpan. Gate verifikasi rekomendasi ini adalah syarat UAT/operasional instruksi, bukan otomatis mengubah state machine canonical atau menambah kebijakan server baru tanpa persetujuan. Tampilkan kapan standar efektif; pertahankan workflow existing dan audit.

**Acceptance gate:** STD-000001 dapat dibuka, data baris minimum 12 serta skill rule yang dipilih tersimpan setelah refresh; nama jabatan/kompetensi terlihat, nilai tampil jelas; GET rekomendasi menghasilkan satu baris yang benar dengan jumlah 12 (bukan 14), rincian formula jumlah tetap, tanggal sesuai. Jika data tidak lengkap/error, tampilkan penyebab nyata. Uji rasio dan cakupan pada data UAT terpisah yang sah, missing input/null, invalid shift, rounding, stale response, double submit, unauthorized. Setelah WFP-016 dan dependensi terkait dinyatakan lulus, baru uji T9 dengan approver sah dan status berlaku sesuai tanggal. Jangan mengesahkan standar simulasi pada lingkungan produksi.

### Submenu 8 - Antrean Rekrutmen

**Bisnis:** tempat kebutuhan rekrutmen eksternal yang memenuhi status pengesahan dan rencana pemenuhan yang sah diteruskan ke Siklus Kepegawaian → Rekrutmen. Route existing `recruitment-queue`; bukan setiap gap atau draf standar otomatis menjadi lowongan. Pertahankan relasi permintaan, kursi/seat, sumber pemenuhan, role dan batas integrasi rekrutmen.

**BE/FE:** tidak ada defect spesifik dari sesi ini. Jangan membuat antrean/lowongan dummy atau menambah workflow baru. Review regresi read-only daftar dan hubungan dengan headcount request sesuai kontrak yang sebenarnya. UAT alur end-to-end menunggu permintaan yang sah dan standar/formasi yang sudah terverifikasi bila digunakan oleh skenario. Status `NOT VERIFIED`; tidak mempromosikan hasil rekomendasi mentah ke antrean. Lanjutkan pada sesi retest dengan satu skenario independen bila tersedia dan berizin.

### Submenu 9 - Rencana Tahunan

**Bisnis:** menyusun rencana kebutuhan dan perubahan formasi per rumah sakit/tahun, berbasis data acuan dan justifikasi. Rencana dapat mengusulkan nilai berbeda dari rekomendasi dengan alasan sesuai DEC-060; persetujuan T10 mengatur hasil resmi. Existing `manpower-plans` mendukung daftar, pembuatan draf dan addendum; backend mencegah rencana tahunan kedua untuk site/tahun jika sudah ada. Jangan menganggap standar draf STD-000001 telah aktif, dan jangan membuat formasi dari rencana draf.

**BE/FE:** tidak ada temuan runtime spesifik pada Rencana Tahunan dari sesi ini. Pemeriksaan source sebelumnya menunjukkan create form memilih hospital/tahun/awal/akhir/tanggal acuan gap/justifikasi. Jangan redesign area yang belum diuji. Lindungi kalkulasi gap dan sumber standar efektif; periksa daftar/load/create draft jika ada skenario berizin dan tidak bergantung hasil standar yang gagal. Pengujian integrasi lengkap menunggu T9 lulus; jika rencana 2027 sudah ada, buka record existing, jangan membuat duplikat. Status `NOT VERIFIED`. Jangan menyatakan T10 lulus karena batch formasi awal sudah pernah lulus; workflow rencana adalah dokumen lain.

### 2.3 Skema UI wajib (rancangan implementasi, bukan screenshot existing)

Pertahankan sidebar, theme teal, hero dan komposisi Quilvian existing; gunakan token dan base components resmi, bukan warna/spacing baru yang hardcode. Desain di bawah menjelaskan hierarchy, bukan meminta membuat komponen custom yang melanggar katalog. Terapkan halaman responsive, label wajib, keyboard navigation, focus, contrast, aria/error association, dan layout tabel yang tetap terbaca. Tampilkan nama menu yang sama pada sidebar, breadcrumb, judul dan link.

#### A. Batch Formasi Awal — buat/edit dan hasil

```text
Perencanaan Strategis SDM / Batch Formasi Awal / Buat
[Hero Buat Batch Formasi Awal]                        [Kembali]
[Total baris] [Valid] [Perlu perbaikan] [Total FTE]
+-----------------------------------------+----------------------+
| Informasi Dokumen Sumber                 | Status & Aksi Batch  |
| Rumah sakit / Nomor SK / Catatan         | Draf / status simpan |
| Metode Input: [Manual] [Import Excel]    | [Simpan Draf]        |
| [Unduh Template] [Pilih Excel]           | [Periksa Baris]      |
| Preview: valid / invalid / error per row | [Ajukan T10]*        |
| Tabel Unit, Jabatan, FTE, Tanggal, Aksi  | Syarat yang kurang   |
| Dokumen SK: [Unggah Scan SK]            | Riwayat singkat      |
+-----------------------------------------+----------------------+
* Ajukan sesuai validasi dan izin existing; SK bukan file Excel.
```

Pada batch disahkan, section baris existing memperlihatkan `Disahkan/Terjadwal/Efektif` yang benar dan aksi per-row `Lihat Detail Formasi`, side action `Lihat Semua Hasil Formasi Batch`. Gunakan satu daftar Formasi Pegawai yang scoped dari batch (bukan submenu baru).

#### B. Formasi Pegawai — daftar dan detail (tanpa modal riwayat)

```text
Perencanaan Strategis SDM / Formasi Pegawai
[Hero Formasi Pegawai]
[Tanggal acuan: 01 Jan 2027] [Unit] [Jabatan] [Rumah sakit]
[Menampilkan formasi efektif per tanggal acuan]
Jika dari batch: [Sumber: IFB-000001] [Kembali ke Batch] [Lepas filter]
Unit | Jabatan | FTE | Efektif Mulai/Sampai | Sumber | Status | Detail

Perencanaan Strategis SDM / Formasi Pegawai / Detail
[Hero Detail Formasi Pegawai: nama unit — nama jabatan] [Kembali]
[10 FTE] [Versi 1] [Disahkan; terjadwal/efektif sesuai tanggal]
+------------------------------------+---------------------------+
| Informasi Formasi                  | Dokumen Sumber             |
| Unit, Jabatan, Site, Mulai, Akhir   | Batch/SK, link detail      |
+------------------------------------+---------------------------+
Riwayat Versi: Versi | FTE | Mulai | Sampai | Dokumen | Status
```

Untuk daftar scoped batch, tanggal pada row adalah tanggal nyata; jangan menghapus hasil dengan default filter hari ini. Gunakan query/endpoint yang sesuai dan indikator konteks, bukan client filter dari halaman pertama saja. Detail harus dapat diakses melalui deep link dan reload, dengan permission check server. Back harus kembali ke konteks asal yang aman (route internal; hindari open redirect).

#### C. Analisa Beban Kerja — daftar & form

```text
[Hero Analisa Beban Kerja]                           [+ Tambah Angka Beban]
Pencatatan manual angka beban untuk metode rasio; ABK penuh belum tersedia.
[Unit] [Jabatan] [Cari] [Periode]
Unit | Jabatan | Periode | Angka | Satuan/basis | Sumber | Aksi

[Hero Tambah / Ubah Angka Beban]                    [Kembali]
+--------------------------------------+--------------------------+
| Unit*              Jabatan*          | Petunjuk Pengisian       |
| Mulai Periode*     Akhir Periode*    | Angka, basis, sumber     |
| Angka Beban*       Satuan/basis**    | Status penyimpanan      |
| Sumber Angka*                       | [Simpan] [Batal]        |
+--------------------------------------+--------------------------+
** Dukungan persistence sesuai kontrak; jangan pura-pura tersimpan.
```

#### D. Standar Kebutuhan Tenaga — create, detail, dan editor baris

```text
[Hero Buat Versi Standar Baru] [Kembali]
Unit* | Berlaku Mulai* | Penjelasan versi standar | [Buat Draf]

Perencanaan Strategis SDM / Standar Kebutuhan Tenaga / STD-000001
[Hero STD-000001 — Instalasi Rawat Inap] [Kembali]
[Versi 1] [Draf] [Berlaku mulai 01 Jan 2027] [Status simpan]
+------------------------------------------------+----------------------+
| Kepala Dokumen: tanggal, justifikasi           | Aksi Dokumen         |
| Baris Standar Jabatan [Tambah Baris]            | [Simpan Draf]        |
| Jabatan | Metode | Parameter | Cadangan | Aksi  | [Ajukan T9]          |
| Perawat Rawat Inap | Jumlah Tetap | Min 12 ...   | Validasi kelengkapan |
| Skill Mix per Shift [Tambah Aturan]              | Status workflow      |
| Kompetensi | Shift | Profesi | Min | Wajib      |                      |
| Hasil Perhitungan Kebutuhan Tenaga              |                      |
| [Periode: 01 Jan 2027] [Hitung Rekomendasi]     |                      |
| Perawat Rawat Inap | Jumlah Tetap | 12 FTE      |                      |
| Rincian hitung server + status hasil           |                      |
+------------------------------------------------+----------------------+
```

Editor Baris Standar dan Skill Mix tidak menggunakan confirmation dialog untuk mengisi banyak field. Pilih page editor internal yang menjaga draf atau inline panel yang luas (sesuai pattern canonical), dengan aksi `Terapkan ke Draf`/`Batal`; untuk page terpisah, gunakan mekanisme state/persistence yang existing dan jangan kehilangan perubahan saat pindah. Tombol simpan/tambah primary teal theme, bukan merah. Hapus memakai danger dengan konfirmasi yang sesuai. Sebelum submit perlihatkan bahwa draf telah tersimpan, kalkulasi valid untuk data yang sedang diuji, dan approver mengikuti sistem. Desain responsive: side section turun pada layar kecil, action tidak tertutup sticky footer, tabel dapat dibaca tanpa modal mikro.

### 2.4 Task register dan dependency

| Urutan | ID task finishing usulan | Scope | Temuan | Prasyarat |
|---|---|---|---|---|
| 1 | FIN-WFP-UAT-BE-001 | Investigasi dan perbaiki persistence / recommendation / display DTO standar | 016, 012, 015 | Governance + reproduksi |
| 2 | FIN-WFP-UAT-BE-002 | Validasi metode rasio, parameter/skill mix, guard T9 existing | 011, 016 | BE-001 kontrak stabil |
| 3 | FIN-WFP-UAT-BE-003 | Template dan import-preview formasi awal | 001 | DEC-070 + scope master |
| 4 | FIN-WFP-UAT-BE-004 | Read contract formasi by sumber/detil/efektif | 002–006 | Reuse createdFormationId dan history |
| 5 | FIN-WFP-UAT-BE-005 | Audit dan perbaiki kontrak satuan workload | 008 | DEC-060; migration gate bila perlu |
| 6 | FIN-WFP-UAT-FE-001 | Standar: simpan/hitung, input kondisional, page editor, nama dan parameter | 010–016 | BE-001/002 |
| 7 | FIN-WFP-UAT-FE-002 | Batch: import + hasil batch dan pesan status | 001, 003, 005, 006 | BE-003/004 |
| 8 | FIN-WFP-UAT-FE-003 | Formasi Pegawai: konteks/tanggal/detail no modal | 002–006 | BE-004 |
| 9 | FIN-WFP-UAT-FE-004 | Analisa Beban Kerja: form no modal, label, satuan | 007–009 | BE-005 |
| 10 | FIN-WFP-UAT-QA-001 | API + browser retest fungsi kritis, regresi dan handoff | 001–016 | Perubahan terkait selesai |

Gunakan ID di atas sebagai traceability master; jika naming convention/ID canonical mengharuskan bentuk berbeda atau ditemukan task existing overlap, gunakan task ID resmi setelah rekonsiliasi dan lampirkan mapping. Jangan buat roadmap paralel yang menimpa task existing. Jalankan semua pekerjaan BE yang diperlukan terlebih dahulu; FE-001 mendapat prioritas integrasi tertinggi setelah kontraknya stabil. Pekerjaan independen tetap dapat berjalan jika WFP-008 menunggu migration gate atau satu dependency terblokir. Retest T9 tetap tertahan sampai WFP-016 lulus.

## 3. Context

### 3.1 Snapshot source dan dasar evidence

HEAD branch berhasil dibaca 30 November 2026:

| Repo | Branch | HEAD |
|---|---|---|
| Frontend | HamzahV2 | `f04d7c2c264d106db5a505a926804991054be0cd` |
| Backend | MHamzah | `dc6bf6ebf40b32649f082f253c3bedb94a455126` |
| Engineering Skills | main | `62b7ead4595161ec8f9bb7fc2dd96b3a7b29f2a5` |

HEAD merupakan hasil pembacaan branch, bukan bukti build/deploy atau bahwa runtime UAT menggunakan commit tersebut. Pemeriksaan file implementasi dalam percakapan dilakukan branch-aware; Agent wajib cocokkan ulang file pada HEAD workspace aktual dan jangan menimpa perubahan developer yang lebih baru. Arsip backend `master.zip` tidak dipakai untuk menyimpulkan MHamzah.

Source FE yang telah dibaca pada sesi ini/sebelumnya:

| Path (relatif FE) | Bukti/reuse |
|---|---|
| `src/components/view/hr/workforce-planning/initial-formation-batches-view.jsx` | download template dan route detail batch |
| `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` | `createdFormationId`, pesan status Applied, tombol `router.push(WORKFORCE_PLANNING_ROUTES.positionFormations)` tanpa konteks; manual row, upload SK |
| `src/components/view/hr/workforce-planning/position-formations-view.jsx` | `INITIAL_FILTERS.date` kosong, `openHistory`, `ConfirmModal`, history service |
| `src/components/view/hr/workforce-planning/staffing-workloads-view.jsx` | tambah/ubah via ConfirmModal, angka/sumber/period, form belum punya satuan |
| `src/components/view/hr/workforce-planning/staffing-standards-view.jsx` | Buat Versi Baru modal, create lalu route detail |
| `src/components/view/hr/workforce-planning/staffing-standard-detail-view.jsx` | `commitItem` lokal, `save`, `loadRecommendation`, `linePayload`, `skillPayload`, `lineColumns`, `skillColumns`, `recommendationColumns`, conditional fields; rasio tidak tampil shiftsPerDay; label fallback UUID |
| `src/lib/services/hr/workforce-planning-service.js` | API dan unwrap; getStaffingRecommendation query `periodStartDate` |
| `src/lib/constants/hr/workforce-planning/workforce-planning-constants.js` | route dan endpoint existing |
| `src/components/view/hr/workforce-planning/workforce-planning-settings-view.jsx` | list/detail configuration status dan akses |
| `src/components/view/hr/workforce-planning/manpower-plans-view.jsx` | create draft Rencana Tahunan; belum diuji |

Source BE yang dibaca (root `Areas/Corporate/HumanResource/WorkforcePlanning/`):

| Path | Bukti/reuse |
|---|---|
| `Controllers/HrdInitialFormationBatchController.cs` | template, validate, GET/POST/PUT, scan SK, submit/cancel/recover; tidak terlihat endpoint import Excel |
| `Services/HrdInitialFormationBatchService.cs` | `GenerateTemplate` 4 kolom, `ValidateRowsAsync`, pasangan unit/jabatan, duplikasi/formasi existing |
| `Services/HrdPositionFormationService.cs` | query efektif berdasarkan tanggal, versi, source document |
| `Services/HrdWorkforcePlanningSettingService.cs` | site scope, konfigurasi, concurrency, validasi |
| `DTOs/StaffingStandardDtos.cs` | parameter line/skill mix, version/rowVersion, display names |
| `Controllers/HrdStaffingStandardController.cs` | `GET {id}/recommendation`, permission `WorkforceStaffingStandard.Read` |
| `Services/HrdStaffingStandardService.cs` | validasi submit (rasio wajib shiftsPerDay), GetRecommendationAsync membaca Lines dari DB, T9 |
| `Services/HrdStaffingRecommendationService.cs` | 3 rumus existing, lookup beban pada tanggal, rounding, missing input null |
| `Enums/StaffingCalculationMethod.cs`, `Enums/StaffingRoundingMethod.cs` | enum metode dan pembulatan |
| `Services/HrdManpowerPlanService.cs` | duplicate site/year, draf, standar Active pada kalkulasi terkait |

Tautan repo: [FE](https://github.com/DevBenari/QuilvianSystemFrontendDev/tree/HamzahV2), [BE](https://github.com/DevBenari/NewQuilvianSystemBackend/tree/MHamzah), [Engineering Skills](https://github.com/DevBenari/QuilvianEngineeringSkills/tree/main). Canonical: `docs/module-blueprints/human-resource/00-interview-decisions.md` (DEC-060, DEC-064, DEC-070), `roadmap/backend-roadmap.md`, `roadmap/frontend-roadmap.md`, kontrak dan test terkait. `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, FE/BE `AGENTS.md`, `CLAUDE.md` dan global rules dibaca untuk penetapan guard. `memory.md` tidak ditemukan (404) di MHamzah pada pemeriksaan ini; jangan mengklaim sudah disinkronkan.

### 3.2 API existing dan perubahan kontrak yang diusulkan

Prefix BE: `/api/v1/corporate/human-resource/workforce-planning` (cek konfigurasi base URL FE agar tidak menggandakan `/api`). Di FE service memakai prefix `/v1/corporate/human-resource/workforce-planning`. Tabel berikut hanya memuat endpoint yang relevan; verifikasi kembali nama route, permission, DTO, HTTP response di controller aktual sebelum perubahan.

[Tags(WorkforcePlanning — Batch Formasi Awal)]

| Method | Path setelah prefix | Status/scope |
|---|---|---|
| GET | `/initial-formation-batches/template` | Existing; kembangkan template dengan referensi master sah |
| POST | `/initial-formation-batches/validate` | Existing; reuse validasi server |
| GET/POST | `/initial-formation-batches` | Existing; daftar/buat |
| GET/PUT | `/initial-formation-batches/{id}` | Existing; detail/edit sesuai state |
| POST | `/initial-formation-batches/{id}/upload-source-document` | Existing; scan SK, bukan Excel |
| GET | `/initial-formation-batches/{id}/source-document` | Existing; unduh scan |
| POST | `/initial-formation-batches/{id}/submit` | Existing; T10 |
| POST | `/initial-formation-batches/import-preview` | **USULAN**, belum existing; preview dan validasi tanpa mutasi bisnis |

[Tags(WorkforcePlanning — Formasi Pegawai)]

| Method | Path setelah prefix | Status/scope |
|---|---|---|
| GET | `/position-formations` | Existing; query date/hospital/unit/position sesuai kontrak |
| GET | History pasangan unit × jabatan via `getPositionFormationHistory` | Existing service; konfirmasi path literal controller |
| GET | Detail berdasarkan formation ID / hasil berdasarkan batch ID | Usulan perluasan bila belum tersedia; reuse existing relasi, bukan register baru |

[Tags(WorkforcePlanning — Angka Beban dan Standar)]

| Method | Path setelah prefix | Status/scope |
|---|---|---|
| GET/POST | `/staffing-workloads` | Existing daftar/input |
| PUT | `/staffing-workloads/{id}` | Existing update |
| GET/POST | `/staffing-standards` | Existing daftar/buat draf |
| GET/PUT | `/staffing-standards/{id}` | Existing detail/update, rowVersion |
| GET | `/staffing-standards/{id}/recommendation?periodStartDate=2027-01-01` | Existing; verifikasi response lines |
| POST | `/staffing-standards/{id}/submit` | Existing T9 |
| GET | Metadata metode/pembulatan via service existing | Existing; jangan hardcode enum FE |

Untuk endpoint baru/diubah, documented access resource/action, authorization server, DTO, input validasi, status 400/403/404/409/422 sesuai kontrak, error envelope, pagination bila perlu, transaction dan audit. Jangan memperluas privilege hanya untuk UAT. Data test saja, tanpa token/cookie/PII dalam report.

### 3.3 Data UAT yang harus dijaga dan status aktual

| Data | Kondisi dari screenshot/user |
|---|---|
| Pengaturan | 30 hari cuti panjang, 60 hari umur permintaan, Lengkap; user minta skip |
| IFB-000001 | T10 Selesai, baris 10 FTE Rawat Inap Terbentuk; efektif 01 Jan 2027 |
| Formasi Pegawai | Default memperlihatkan 2 FTE Perawat IGD efektif 25 Nov 2026; verifikasi filter 01 Jan 2027 untuk Rawat Inap masih tertunda |
| Workload | Rawat Inap, Perawat Rawat Inap, 01–30 Nov 2026, 1500, sumber simulasi jam; save/list/form Ubah berhasil; refresh belum dikonfirmasi |
| STD-000001 | Draf v1 untuk Rawat Inap, 01 Jan 2027; baris dan skill rule terlihat di FE; status penyimpanan backend belum terbukti |
| Skill Mix | Pilihan Basic Life Support tersedia, tabel draft menampilkan UUID, Semua shift, Dasar, 2; verifikasi data master/shift/profesi yang sebenarnya tersimpan |
| Hitung Rekomendasi | User klik dan tabel tidak menampilkan hasil; WFP-016 FAIL sementara, tidak ada trace Network PUT/GET dalam bukti saat ini |
| T9 | Belum diajukan/diuji pada STD-000001; jangan anggap gagal workflow atau lulus |
| Rencana Tahunan, Pengajuan Kebutuhan, Evaluasi, Antrean Rekrutmen | Belum diuji dalam sesi ini |

Environment: aplikasi DEV yang sah (`https://dev.quilvian-mmchospital.com/` sebagai default UAT) atau local workspace yang memang disediakan (`http://localhost:3000` dalam arahan sesi). Pastikan instance BE/FE, versi source, akun test dan dataset benar; jangan menganggap lingkungan local sama dengan DEV. Gunakan data UAT, jangan gunakan identitas/akun nyata tanpa izin. Jangan menggandakan IFB atau STD existing untuk "memperbaiki" screenshot.

## 4. Reasoning / Execution Workflow

### 4.1 Preflight governance dan mode kerja

1. Baca working tree, branch, HEAD dan upstream secara read-only. Catat commit, dirty files milik developer, dan scope; jangan checkout/pull/reset otomatis. Verifikasi repo benar dan permission workspace. Jika berbeda dari snapshot, lakukan impact review, jangan downgrade source. Baca `AGENTS.md` dan `CLAUDE.md` masing-masing repo serta `rules/GLOBAL_RULES.md` dari Engineering Skills yang terpasang. `CLAUDE.md` terbaru menyebut skill invocation opsional secara umum; **instruksi pekerjaan ini secara eksplisit memilih** skill implementasi backend dan frontend berikut.
2. Fase BE panggil `quilvian-engineering-skills:build-module-backend`, fase FE panggil `quilvian-engineering-skills:build-module-frontend`. Ikuti konvensi registry runtime IDE. Jika skill yang diminta tidak tersedia, laporkan `BLOCKED — Quilvian runtime skill unavailable` untuk fase terkait, jangan mengklaim invocation atau mengganti diam-diam. Bila aturan canonical tidak dapat dibaca, `BLOCKED — canonical governance unavailable`. Jangan menggunakan folder rules lama di repo target.
3. BE: baca `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, `rules/backend/TASK_RULES.md`, `TASK_CLASSIFICATION.md`, `API_RULES.md`, `DATABASE_RULES.md`, `CROSS_REPO_RULES.md`, `REVIEW_RULES.md`, `TEST_POLICY.md`, `REPORT_TEMPLATE.md` dan role rules yang relevan. Klasifikasikan touched legacy/new code, QBE ID, domain owner/prefix sah; tidak ada arsitektur baru atau mass refactor.
4. FE: baca `rules/frontend/frontend-architecture.md`, `base-component-catalog.md`, `base-component-decision-gate.md`, `page-composition-patterns.md`, `design-tokens.md`, `ui-consistency-checklist.md`, `test-policy.md`, `REPORT_TEMPLATE.md`. Gunakan BaseButton, DataTable, DataFilter, ResourceFilterSelect, field/date picker, Hero, HrPanel, alert dan shared component existing yang sesuai. Cek katalog sebelum komponen baru, gunakan CSS Modules/tokens dan pattern route/view/service yang ada. Jangan pakai ConfirmModal untuk form multi-field atau tabel detail. Jangan mengubah base global sehingga menu lain rusak.
5. Baca `rules/testing/` dan `rules/rule-output/` yang berlaku. Periksa canonical blueprint, contracts, roadmap, traceability, reports dan keputusan WFP. Jika kontrak perlu perubahan, sinkronkan dokumen hanya pada scope berizin. Bila ada keputusan bisnis material baru (mis. skema satuan persisten atau policy klinis), laporkan untuk owner; jangan mengubah kebijakan dengan asumsi. Selesaikan bagian independen.

### 4.2 Eksekusi backend dahulu

- Reproduksi WFP-016 dan identifikasi root cause dari bukti HTTP + persistence. Selesaikan BE-001 dan BE-002 sebelum FE kalkulasi/approval. Bila penyebab terbukti frontend saja, jangan mengubah backend tanpa alasan; dokumentasikan hasil audit BE dan implementasikan perbaikan FE yang nyata.
- Implementasikan BE-003 import dan BE-004 query formasi, dengan desain endpoint sesuai existing dan no duplicate data. Kerjakan BE-005 sejauh kompatibel dengan schema/contract; jangan menambahkan migration tanpa izin.
- Cek error mapping, auth scope, audit, concurrency, transaksi, pengujian negatif. Hindari perubahan schema jika tidak diperlukan. Jika schema diperlukan, buat rencana perubahan dan blokir bagian yang membutuhkan persetujuan migration, tanpa mengorbankan perbaikan lain.

### 4.3 Eksekusi frontend dan integrasi

- Setelah kontrak BE relevan stabil, implementasikan FE-001 s.d. FE-004 dengan skema section 2.3. Route existing tetap; route detail/create/edit baru hanya untuk halaman nyata yang diperlukan, bukan menu sidebar baru. Pastikan semua tombol berfungsi dengan real API, tidak mock/fallback. Pemetaan nama master bukan menutupi ID yang tidak valid. Tampilkan loading, empty, error, success, unsaved/stale, denied.
- Lakukan verifikasi end-to-end. Jangan gunakan data hardcode 12 sebagai hasil API; 12 hanya expected test fixture. Jangan menjalankan T9 terhadap data yang tidak terverifikasi. Jika WFP-016 belum teratasi, catat blocker, jalankan tes independen pada bagian lain, dan jangan melaporkan seluruh menu selesai.
- Jalankan targeted lint/unit/integration checks dan browser UAT yang diizinkan sesuai `TEST_POLICY`; full build hanya jika governance dan izin pengguna memang memperbolehkan. Jangan menggunakan build pass sebagai pengganti UAT. Jangan menjalankan migration atau operasi database langsung; gunakan API aplikasi dalam environment test yang sah untuk retest mutasi. Jangan menghapus data existing atau menyentuh produksi.

### 4.4 Retest UAT — risk-first, satu menu satu laporan

Urutan: Critical/Fatal → Business Compliance → Functional & Validation → Visual/UI → UI/UX. Jalankan Chrome headed/live browser jika akses dan aturan runtime mengizinkan, dengan interaksi nyata, bukan snapshot mock. Apabila hanya bisa melakukan source check, status `NOT RUN`. Perubahan UAT dibuat hanya di lingkungan dan akun test yang memang diizinkan. Draf existing jangan diduplikasi. Gunakan bukti HTTP dan screenshot tanpa secret.

| TC retest | Prioritas | Skenario | Expected result |
|---|---|---|---|
| RT-WFP-001 | P0/P1 | Buka STD-000001, periksa baris minimum 12 dan skill mix; Simpan Draf, GET detail, refresh | PUT sukses atau error jelas; data yang sah persisten, nama dan parameter tampil; no silent loss |
| RT-WFP-002 | P0/P1 | Hitung rekomendasi 01 Jan 2027 pada FixedMinimum 12 yang sudah tersimpan | HTTP 200, `lines` berisi hasil 12, rincian kalkulasi, UI sesuai response; tidak bergantung beban November |
| RT-WFP-003 | P1 | Ubah draf tanpa simpan; klik Hitung/Ajukan; simulasi save error/409 | UI mencegah stale result/submit, draft tidak hilang, error dan jalur reload/reconcile jelas |
| RT-WFP-004 | P1 | Rasio dengan input valid (contoh canonical: 7 pasien terisi pada tanggal yang cocok, rasio 1:1, 3 shift, relief 1.5, Ceiling), gunakan data UAT terpisah yang diizinkan | field shift tersedia; perhitungan 32; period/satuan sesuai; tidak menggunakan angka November untuk Januari |
| RT-WFP-005 | P1 | Rasio tanpa shift atau tanpa input beban pada tanggal; uji masing-masing kondisi terpisah | validasi field/submit; missing workload menghasilkan null dan pesan, bukan 0/palsu |
| RT-WFP-006 | P1 | Cakupan Layanan 3 shift × 2 tenaga × 1.5, Ceiling pada fixture sah; ABK penuh tidak tersedia | 9 sesuai formula; metode ABK penuh tetap ditolak; tidak ada default kebijakan diam-diam |
| RT-WFP-007 | P1 | Skill Mix pilih Basic Life Support, shift valid atau Semua shift disengaja, Dasar, 2; ubah dan simpan | rule tidak duplikat, label manusia, shift/profesi sesuai nilai, hasil minimum tetap 12 |
| RT-WFP-008 | P0/P1 | Setelah RT-001/002 dan validasi terkait lulus, ajukan STD-000001 lewat T9 menggunakan akun approver sah di DEV UAT | workflow T9 sesuai DEC-064, tidak swa-setuju, status dan audit nyata, efektif sesuai tanggal; approver tidak tersedia menolak dengan pesan |
| RT-WFP-009 | P1 | Buka IFB-000001, klik detail hasil dan semua hasil batch | hanya formasi terkait batch, 10 FTE, tanggal efektif 01 Jan 2027, kembali ke sumber; tidak mengubah batch |
| RT-WFP-010 | P1 | Formasi Pegawai default as-of 30 Nov 2026 (atau tanggal acuan eksplisit) vs 01 Jan 2027 | future tidak aktif pada tanggal sebelumnya; pada 01 Jan tampil formasi 10 FTE yang sah; detail riwayat readable |
| RT-WFP-011 | P1 | Unduh template, isi beberapa pasangan baru yang sah, upload preview, perbaiki invalid, simpan draf dan refresh | dropdown/nama manusia, mapping real, preview no mutation, validasi ulang server, persistence benar |
| RT-WFP-012 | P1 | Import duplikasi IFB-000001, stale master, wrong-site, file salah/rusak, oversize; masing-masing terpisah | ditolak dengan alasan per row/file, tidak ada formasi/batch tambahan yang tidak sah |
| RT-WFP-013 | P1 | Batch valid tanpa scan SK; lalu SK valid pada skenario test baru berizin | submit tanpa SK ditolak; T10 tetap existing dan tidak auto-apply; uji approval bila berizin |
| RT-WFP-014 | P1 | Workload 1500 existing, refresh dan buka Ubah; test periode/angka invalid secara terpisah | data tidak hilang; error tepat; satuan tidak dipalsukan; kompatibel metode rasio |
| RT-WFP-015 | P1 | Role tanpa izin read/update/submit dan scope site/unit lain pada FE/BE | akses ditolak server, tidak bocor data, action tersembunyi/disabled sesuai rule |
| RT-WFP-016 | P2 | Double-click Simpan/Terapkan/Submit, perubahan concurrency, response error/empty/slow | tidak ada duplikasi/false success, error terlihat, state stabil |
| RT-WFP-017 | P2/P3 | Navigasi kembali, reload deep link, pagination/date/filter, history page, editor create/edit, responsive | konteks tetap, tidak ada modal sempit/tombol merah salah, table dan fokus dapat digunakan |
| RT-WFP-018 | P2 | Cek regresi Pengaturan Perencanaan tanpa write (30/60 existing) | data/akses tidak berubah |
| RT-WFP-019 | P1 | Setelah T9 dan formasi terverifikasi, lanjutkan Rencana Tahunan, Headcount, Evaluasi, Antrean Rekrutmen sesuai skenario sah | data referensi efektif benar, tidak membuat formasi/queue dari draf; tandai NOT RUN bila UAT belum diperintahkan atau dependency tertahan |

Prioritas di atas adalah urutan risiko untuk retest, bukan bukti semua test sudah dijalankan. Jangan mencampur beberapa invalid input dalam satu test isolasi. Skenario rasio/coverage adalah fixture ilustratif canonical, bukan penetapan klinis. Apabila tanggal efektif 01 Jan 2027 sudah berlalu saat retest T9, jangan mengubah tanggal existing diam-diam atau mem-bypass validasi tanggal; catat dan gunakan fixture baru yang sah hanya dengan persetujuan tester/owner.

### 4.5 Definition of Done

- Seluruh WFP-001 sampai WFP-016 memiliki mapping task, perubahan source atau alasan teknis yang dibuktikan, dan hasil retest aktual. Tidak boleh menutup 016 hanya karena klik atau label berubah.
- WFP-016: persistensi baris dan GET recommendation STD-000001 menghasilkan 12 sesuai metode Jumlah Tetap; UI menampilkan hasil, bukan fallback. Jika root cause masih belum terkonfirmasi, tetap FAIL/REPAIR.
- WFP-011: field shift rasio lengkap dan lolos test valid, invalid ditolak dengan pesan. WFP-008: satuan/basis jelas dan kontrak terverifikasi; jika memerlukan migration belum diizinkan, status BLOCKED untuk bagian tersebut.
- Navigasi Batch → Formasi Pegawai tepat konteks, tanggal efektif benar; IFB-000001 tidak berubah atau terduplikasi. Excel benar-benar dapat diimpor sesuai DEC-070, bukan template-only. Detail/CRUD tidak lagi memakai modal sempit; status/action konsisten.
- Tidak ada pelanggaran akses, data palsu, duplikasi, reset atau perubahan policy klinis tanpa approval. Base components dan backend engineering checks lulus atau keterbatasannya terdokumentasi.
- Setiap hasil test disertai tanggal, environment, versi source, expected vs actual, HTTP code atau screenshot teredaksi. PASS hanya untuk langkah yang benar-benar dieksekusi. Jangan mengklaim seluruh submenu telah UAT atau siap produksi bila alur T9/dependent flow belum teruji.

## 5. Stop conditions

Jangan berhenti setelah audit, daftar TODO, dokumen, atau perbaikan kosmetik. Lakukan perubahan source yang disahkan oleh scope instruksi dan perbaiki test gagal yang masih berada dalam kewenangan. Berhenti pada area terdampak jika branch/workspace salah, governance/skill yang diminta tidak tersedia, akses tidak sah, kontrak/policy owner belum dikunci, ada risiko data, atau dibutuhkan aksi Git/migration/database/deploy tanpa izin. Jangan memaksa root cause WFP-016 bila evidence belum ada; lakukan reproduksi dan trace. Jika environment tidak dapat diakses, tetap perbaiki mismatch source yang terbukti (mis. WFP-011, label dan UI, import gap canonical) dengan validasi yang diizinkan, laporkan runtime `NOT RUN/BLOCKED`. T9 dan alur dependent tertahan sampai gate terkait terpenuhi; fitur independen dapat diuji. Jangan otomatis commit/push/merge/rebase/pull/deploy/migration/SQL; jangan ubah data produksi. Jangan mengubah workflow canonical, master klinis atau hak akses hanya agar UAT berhasil.

## 6. Output

Hasil yang wajib diserahkan Agent, bukan hasil yang diklaim dokumen ini:

1. Ringkasan root cause WFP-016 berdasarkan HTTP/persistence/UI yang nyata; perubahan BE dan FE (path, symbol, alasan, mapping ID WFP dan FIN), beserta keputusan kontrak. Jelaskan apakah penyebab di BE, FE atau integrasi, jangan asumsi.
2. Matriks semua 16 temuan `FIXED_VERIFIED`, `PARTIAL`, `BLOCKED`, `NOT VERIFIED` atau status sesuai governance. Sertakan evidence retest per defect dan daftar gap yang masih ada. Submenu di luar temuan diberi status regressions/NOT RUN sesuai bukti, bukan dianggap diimplementasikan baru.
3. Hasil lint/unit/integration/build jika diizinkan, live browser UAT (PASS/FAIL/NOT RUN/BLOCKED), API sanitized dan screenshot. Tampilkan bukti STD-000001 rekomendasi 12, label nama, persistence, serta navigasi IFB-000001. T9 dilaporkan terpisah dari hasil kalkulasi.
4. Laporan task tracked pada path resmi `task/report/backend/` dan `task/report/frontend/` sesuai governance, mapping ke roadmap/traceability; update status hanya dengan evidence dan izin. Gabungkan seluruh temuan dan retest dalam satu laporan UAT untuk Menu Owner yang sama setelah siklus menu benar-benar selesai. Selama masih tertahan, keluarkan checkpoint sementara, bukan laporan UAT final atau klaim 100% siap produksi.
5. Catat branch/HEAD awal-akhir, diff, dirty state dan blocker; tidak ada auto Git action/deploy. Jika `memory.md` belum tersedia dan tidak memiliki izin sinkronisasi, catat `MEMORY_PENDING_SYNC`/`MEMORY_NOT_INITIALIZED`, jangan mengklaim telah tersimpan.

**PERINTAH AKHIR:** mulai langsung dari preflight, reproduksi WFP-016, perbaiki backend dan kontrak yang relevan dahulu, kemudian implementasikan frontend sesuai skema dan seluruh temuan. Jalankan retest yang diizinkan. Jangan hanya membuat rencana. Tahan pengajuan T9 sampai standar tersimpan dan hasil perhitungan 12 FTE terbukti melalui API serta UI. Pertahankan semua data UAT existing dan laporkan setiap blocker dengan tindakan lanjut yang konkret.
