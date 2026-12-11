# PLAN-REPAIR-020 — Perbaikan Penempatan Ikon dan Warna Tombol Fungsi Menu SDM

| Field | Nilai |
| --- | --- |
| Tanggal | 3 Desember 2026 |
| Modul | Sumber Daya Manusia (SDM / Corporate HR & ESS) — seluruh sub-modul aktif & sidebar SDM non-Master Data |
| Ditemukan saat | Laporan pengguna melalui screenshot modal `Baris Rencana` dan audit menyeluruh 211 rute SDM |
| Planning asal | — |
| Repository terdampak | `QuilvianSystemFrontendDev` |
| Status | Selesai, lulus uji ulang 3 Desember 2026 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Modal `Baris Rencana` sempit (`430px`) dan bersama `Ajukan Rencana`, `Buat Addendum`, serta `Koreksi Estimasi Biaya Finance` memakai ikon tong sampah + tombol merah | P1 | Tambahkan `variant="info"` / `variant="warning"` dan `modalClassName={hrStyles.formModalWide}` di `manpower-plan-detail-view.jsx` | ✅ |
| M2 | Modal `Buat Rencana Tahunan` tampil dengan ikon tong sampah dan tombol `Buat Draf` merah serta lebar `430px` | P1 | Tambahkan `variant="info"` dan `modalClassName={hrStyles.formModal}` di `manpower-plans-view.jsx` | ✅ |
| M3 | Modal informasi `Riwayat Persetujuan` izin pulang awal menampilkan ikon tong sampah dan tombol `Tutup` merah | P2 | Tambahkan `variant="info"` di `early-leave-permissions-view.jsx` | ✅ |
| M4 | Modal `Konfirmasi Aktivasi Uraian Tugas` menampilkan ikon tong sampah merah dan tombol Tutup/Batal tidak merespons (`onClose` salah nama prop) | P1 | Tambahkan `variant="success"` dan ganti `onClose` menjadi `onHide` + `onCancel` di `master-data-job-description-view.jsx` | ✅ |
| M5 | Tombol dan modal tindakan medis `Berikan PPP` tertusuk jarum berwarna merah dengan ikon tong sampah | P1 | Ubah `BaseButton` menjadi `variant="primary"` dan `ConfirmModal` menjadi `variant="info"` di `ohs-needlestick-view.jsx` | ✅ |
| M6 | Modal `Konfirmasi Lapor CITO Tertusuk Jarum` memakai `variant="danger"` tanpa ikon peringatan sehingga muncul ikon tong sampah | P2 | Tambahkan `icon={<RiAlertLine />}` di `NeedleStickPanicButton.jsx` | ✅ |
| M7 | Tombol `Tugaskan FPPE` dan modal `Rincian Pemicu FPPE` saat `FATAL` memakai `variant="danger"` (tombol merah + ikon tong sampah) | P1 | Ubah `BaseButton` menjadi `variant="primary"` dan `ConfirmModal` menjadi `variant="warning"` di `fppe-triggers-dashboard-view.jsx` | ✅ |
| M8 | Modal `Nonaktifkan Mesin Absen?` memakai `variant="danger"` sehingga tampil dengan ikon tong sampah seperti penghapusan permanen | P2 | Ubah varian nonaktif menjadi `"warning"` (pertahankan `"danger"` hanya untuk `"delete"`) di `attendance-devices-view.jsx` | ✅ |
| M9 | Tombol `Lihat Rincian` perubahan profil karyawan memakai `variant="outline-primary"` (tidak dikenal `BaseButton`) dan fallback ke biru solid `primary` | P2 | Ubah ke `variant="secondary"` di `employee-profile-changes-view.jsx` | ✅ |
| M10 | Tombol `Ulangi` permintaan akses onboarding berwarna merah (`danger`), bertentangan dengan modalnya yang kuning (`warning`) | P2 | Samakan `BaseButton` menjadi `variant="warning"` di `onboarding-access-requests-view.jsx` | ✅ |
| M11 | Tombol persetujuan positif `Setujui C&B` memakai warna peringatan kuning (`warning`) | P2 | Ubah `BaseButton` menjadi `variant="success"` di `employee-documents-view.jsx` | ✅ |
| M12 | Tombol `Ajukan Batch` dan modal `Ajukan batch penempatan awal?` memakai warna peringatan kuning (`warning`) | P2 | Ubah `BaseButton` menjadi `variant="primary"` dan `ConfirmModal` menjadi `variant="info"` di `initial-placement-batch-view.jsx` | ✅ |
| M13 | Ikon tombol tertukar di profil tenaga kerja: tombol `Hapus data workforce` memakai silang (`RiCloseLine`) sedangkan `Cabut hak klinis` memakai tong sampah (`RiDeleteBin6Line`) | P1 | Kembalikan `<RiDeleteBin6Line />` untuk hapus data dan gunakan `<RiCloseCircleLine />` untuk cabut hak klinis di `workforce-profile-dashboard.jsx` | ✅ |
| M14 | Tab switcher di halaman cadangan `Pelatihan Wajib / Sertifikasi Kompetensi` memakai `<button className="btn ...">` Bootstrap mentah | P3 | Migrasikan ke `<BaseButton variant={active ? "primary" : "secondary"}>` di `training-certification-view.jsx` | ✅ |
| M15 | 6 item menu sidebar SDM non-Master Data memakai ikon bertanda dolar/kalkulator/dashboard yang tidak sesuai fungsi bisnis | P2 | Ganti 6 ikon di `menu-items.jsx` dengan ikon Remix yang sesuai (`RiArrowLeftRightLine`, `RiUserSharedLine`, `RiTimeLine`, `RiSettingsLine`, `RiInboxLine`) | ✅ |
| M16 | 46 modal konfirmasi non-hapus dengan `variant="danger"` (penolakan, pembatalan, penutupan periode/lowongan, skors/veto/cabut) belum mengisi prop `icon` sehingga menampilkan ikon tong sampah | P2 | Tambahkan prop `icon` kontekstual (`RiCloseCircleLine`, `RiLockLine`, `RiErrorWarningLine`) secara tepat pada masing-masing modal non-hapus | ✅ |

**Ringkasan: 16 dari 16 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Modal `Baris Rencana` dan aksi rencana tenaga kerja memakai ikon tong sampah, tombol merah, serta modal sempit
- **Gejala:** Ketika membuka modal `Baris Rencana`, `Ajukan Rencana`, `Buat Addendum`, atau `Koreksi Estimasi Biaya Finance` pada detail rencana tenaga kerja, muncul ikon kotak merah berisi tong sampah di puncak modal dan tombol simpan utama berwarna merah (`Terapkan`, `Ajukan`, `Buat Draf Addendum`, `Simpan Koreksi`). Selain itu form 2 kolom `Baris Rencana` terjepit sempit sehingga kolom menumpuk vertikal.
- **Bukti:** Screenshot pengguna pada modal `Baris Rencana`; inspeksi langsung `src/components/view/hr/workforce-planning/manpower-plan-detail-view.jsx:72-75`, `confirm-modal.jsx:48`, dan `modal-confirm.css:118-128`.
- **Penyebab:** `confirm-modal.jsx:48` memberi nilai default `variant = "danger"` (ikon `<RiDeleteBin6Line />` + kelas `.region-btn-danger`). Keempat `ConfirmModal` tidak mengirim prop `variant`, dan modal `Baris Rencana` mengirim `size="xl"` yang tidak memiliki aturan CSS di `modal-confirm.css`. Bug sudah ada di `HEAD`.
- **Contoh di rumah sakit:** Staf perencanaan SDM yang mengisi formasi perawat IGD ragu menekan tombol merah `Terapkan` karena visualnya identik dengan konfirmasi hapus data.
- **Perbaikan:** Tambahkan `variant="info"` pada modal `Baris Rencana`, `Ajukan Rencana`, dan `Buat Addendum`, `variant="warning"` pada `Koreksi Estimasi Biaya Finance`, serta `modalClassName={hrStyles.formModalWide}` pada `Baris Rencana`. Alternatif tidak dipilih: mengubah default `confirm-modal.jsx` karena berisiko memengaruhi dialog hapus di seluruh modul non-SDM.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/workforce-planning/manpower-plan-detail-view.jsx` — tambahkan prop `variant` dan `modalClassName`.

### M2 — Modal `Buat Rencana Tahunan` memakai ikon tong sampah, tombol merah, dan ukuran `430px`
- **Gejala:** Modal pembuatan draf rencana tenaga kerja tahunan menampilkan ikon tong sampah merah, tombol `Buat Draf` merah, serta form 2 kolom yang terjepit.
- **Bukti:** Pembacaan langsung `src/components/view/hr/workforce-planning/manpower-plans-view.jsx:51`.
- **Penyebab:** `ConfirmModal` tidak diberi prop `variant` (jatuh ke `"danger"`) dan memakai `size="lg"` tanpa `modalClassName={hrStyles.formModal}`. Bug sudah ada di `HEAD`.
- **Contoh di rumah sakit:** Kepala SDM yang membuat rencana kebutuhan pegawai tahun anggaran baru melihat peringatan bahaya merah saat membuat draf baru.
- **Perbaikan:** Tambahkan `variant="info"` dan `modalClassName={hrStyles.formModal}`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/workforce-planning/manpower-plans-view.jsx` — tambahkan `variant="info"` dan `modalClassName={hrStyles.formModal}`.

### M3 — Modal `Riwayat Persetujuan` izin pulang awal menampilkan ikon tong sampah
- **Gejala:** Dialog baca-saja `Riwayat Persetujuan` tampil dengan ikon tong sampah merah dan tombol tunggal `Tutup` berwarna merah.
- **Bukti:** Pembacaan langsung `src/components/view/hr/attendance/early-leave-permissions-view.jsx:159-166`.
- **Penyebab:** `ConfirmModal` tidak diberi prop `variant` sehingga fallback ke `"danger"`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Tambahkan `variant="info"` pada `ConfirmModal`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/attendance/early-leave-permissions-view.jsx` — tambahkan `variant="info"`.

### M4 — Modal `Konfirmasi Aktivasi Uraian Tugas` bertampilan hapus dan tombol tutup/batal rusak
- **Gejala:** Dialog konfirmasi aktivasi versi uraian tugas menampilkan ikon tong sampah + tombol `Ya, Aktifkan` merah, sekaligus klik ikon `×` maupun tombol `Batal` tidak menutup modal karena prop yang dikirim bernama `onClose`, bukan `onHide`/`onCancel`.
- **Bukti:** Pembacaan langsung `src/components/view/hr/master-data/job-description/master-data-job-description-view.jsx:928-937` vs kontrak `confirm-modal.jsx`.
- **Penyebab:** Pemanggil tidak mengisi `variant` dan menulis nama prop `onClose` yang diabaikan `ConfirmModal`. Bug sudah ada di `HEAD`.
- **Contoh di rumah sakit:** Admin HR yang membatalkan aktivasi uraian tugas perawat tidak dapat menutup dialog lewat tombol `Batal`.
- **Perbaikan:** Tambahkan `variant="success"` serta ubah `onClose` menjadi `onHide` dan `onCancel`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/master-data/job-description/master-data-job-description-view.jsx` — tambahkan `variant="success"`, `onHide`, dan `onCancel`.

### M5 — Tombol dan modal tindakan medis `Berikan PPP` berwarna merah dengan ikon tong sampah
- **Gejala:** Tombol `Berikan PPP` pada daftar kasus pajanan tertusuk jarum berwarna merah (`variant="danger"`) dan modal pengisiannya berjudul `Berikan Profilaksis Pasca Pajanan` bertampilan merah berikon tong sampah.
- **Bukti:** Pembacaan langsung `src/components/view/hr/occupational-health/ohs-needlestick-view.jsx:207-210,294-306`.
- **Penyebab:** Penggunaan `variant="danger"` untuk membedakan urgensi klinis tertusuk jarum, padahal pada UI tombol merah berarti tindakan destruktif/penghapusan. Bug sudah ada di `HEAD`.
- **Contoh di rumah sakit:** Petugas K3RS/IGD yang hendak mencatat pemberian Profilaksis Pasca Pajanan mengira tombol `Berikan PPP` akan menghapus catatan kasus.
- **Perbaikan:** Ubah tombol `Berikan PPP` ke `variant="primary"` dan modalnya ke `variant="info"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/occupational-health/ohs-needlestick-view.jsx` — ubah `variant` tombol dan modal.

### M6 — Modal darurat `NeedleStickPanicButton` menampilkan ikon tong sampah
- **Gejala:** Modal `Konfirmasi Lapor CITO Tertusuk Jarum` memiliki tema bahaya (`variant="danger"`) yang memicu ikon default tong sampah.
- **Bukti:** Pembacaan langsung `src/components/view/hr/occupational-health/widget/NeedleStickPanicButton.jsx:115-127`.
- **Penyebab:** Tidak ada override `icon` pada `ConfirmModal`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Pertahankan `variant="danger"` untuk tombol merah CITO tetapi tambahkan `icon={<RiAlertLine />}` dari `react-icons/ri`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/occupational-health/widget/NeedleStickPanicButton.jsx` — import `RiAlertLine` dan pasang `icon={<RiAlertLine />}`.

### M7 — Tombol `Tugaskan FPPE` dan modal `Rincian Pemicu FPPE` berstatus `FATAL` berubah menjadi `danger`
- **Gejala:** Ketika baris pemicu FPPE berderajat `FATAL`, tombol penugasan `Tugaskan FPPE` menjadi merah dan modal konfirmasi penugasan memunculkan ikon tong sampah merah.
- **Bukti:** Pembacaan langsung `src/components/view/hr/oppe/fppe-triggers-dashboard-view.jsx:115-124,211-221`.
- **Penyebab:** Varian `BaseButton` dan `ConfirmModal` diikat langsung ke `severity === "FATAL" ? "danger" : ...`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Gunakan `variant="primary"` untuk tombol utama dan `variant={detail?.severity === "FATAL" ? "warning" : "info"}` untuk modal.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/oppe/fppe-triggers-dashboard-view.jsx` — ubah varian tombol dan modal.

### M8 — Modal `Nonaktifkan Mesin Absen?` menampilkan ikon tong sampah
- **Gejala:** Menonaktifkan mesin absensi memakai `variant="danger"`, identik dengan menghapus mesin absen permanen (`Hapus Mesin Absen?`).
- **Bukti:** Pembacaan langsung `src/components/view/hr/attendance/attendance-devices-view.jsx:419-426`.
- **Penyebab:** Kondisi `confirm?.kind === "delete" || confirm?.isActive === false ? "danger" : "info"` menggabungkan nonaktif ke cabang `danger`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Pisahkan menjadi `confirm?.kind === "delete" ? "danger" : confirm?.isActive ? "info" : "warning"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-devices-view.jsx` — pisahkan cabang nonaktif ke `"warning"`.

### M9 — Tombol `Lihat Rincian` memakai varian tidak terdaftar `outline-primary`
- **Gejala:** Tombol detail baris tabel pengajuan perubahan profil tampil biru solid menyala (`primary`) alih-alih sekunder netral.
- **Bukti:** Pembacaan langsung `src/components/view/hr/workforce-core/employee-profile-changes-view.jsx:302-308` dan `base-button.jsx:4-37`.
- **Penyebab:** `BaseButton` hanya mendukung `primary | secondary | danger | ghost | subtle | warning | success`; nilai `outline-primary` jatuh ke default `primary`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ganti menjadi `variant="secondary"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/employee-profile-changes-view.jsx` — ubah `variant="outline-primary"` menjadi `"secondary"`.

### M10 — Tombol `Ulangi` akses onboarding merah sedangkan modalnya kuning
- **Gejala:** Di antrean permintaan akses IT onboarding, tombol `Ulangi` berwarna merah (`danger`) tetapi setelah diklik membuka modal kuning (`warning`).
- **Bukti:** Pembacaan langsung `src/components/view/hr/lifecycle/onboarding-access-requests-view.jsx:10-11`.
- **Penyebab:** Varian tombol pemicu dan modal tidak disamakan. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ubah `BaseButton variant="danger"` menjadi `variant="warning"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/lifecycle/onboarding-access-requests-view.jsx` — samakan tombol ke `variant="warning"`.

### M11 — Tombol `Setujui C&B` berwarna kuning peringatan (`warning`)
- **Gejala:** Tombol persetujuan positif kompensasi & tunjangan (`Setujui C&B`) berwarna kuning `warning` padahal labelnya persetujuan resmi.
- **Bukti:** Pembacaan langsung `src/components/view/hr/workforce-core/employee-documents-view.jsx:437-443`.
- **Penyebab:** Pemilihan varian `warning` alih-alih `success`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ubah `variant="warning"` menjadi `variant="success"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/employee-documents-view.jsx` — ubah ke `variant="success"`.

### M12 — Tombol dan modal `Ajukan Batch` penempatan awal berwarna kuning `warning`
- **Gejala:** Aksi pengajuan resmi batch penempatan awal ke HR Manager (`Ajukan Batch` dan `ConfirmModal Ajukan batch penempatan awal?`) memakai warna peringatan kuning.
- **Bukti:** Pembacaan langsung `src/components/view/hr/workforce-core/initial-placement-batch-view.jsx:922-928,1333-1338`.
- **Penyebab:** Penetapan varian `warning` pada alur pengajuan standar. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ubah tombol menjadi `variant="primary"` dan modal menjadi `variant="info"`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/initial-placement-batch-view.jsx` — ubah ke `primary` & `info`.

### M13 — Ikon hapus dan cabut tertukar pada Profil Tenaga Kerja
- **Gejala:** Tombol merah `Hapus data workforce` memakai ikon silang `<RiCloseLine />`, sedangkan aksi `Cabut hak klinis` justru memakai ikon tong sampah `<RiDeleteBin6Line />`.
- **Bukti:** Pembacaan langsung `src/components/features/workforce/workforce-profile-dashboard.jsx:4-12,1894-1908,5765-5778`.
- **Penyebab:** Pemakaian ikon terbalik pada dua aksi berbeda tersebut. Bug sudah ada di `HEAD`.
- **Perbaikan:** Pakai `<RiDeleteBin6Line />` untuk tombol `Hapus data workforce` dan `<RiCloseCircleLine />` untuk `Cabut hak klinis`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/features/workforce/workforce-profile-dashboard.jsx` — perbaiki ikon kedua aksi.

### M14 — Tab switcher pada layar cadangan `training-certification-view.jsx` memakai tombol Bootstrap mentah
- **Gejala:** Tombol tab `Pelatihan Wajib` dan `Sertifikasi Kompetensi` masih memakai `<button type="button" className="btn ...">` bukan `BaseButton`.
- **Bukti:** Pembacaan langsung `src/components/view/hr/learning/training-certification-view.jsx:193-212`.
- **Penyebab:** Implementasi awal belum dimigrasikan ke base component. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ganti kedua tombol tab ke `<BaseButton>` (`primary` vs `secondary`). Catatan: kelas/label tetap mempertahankan kompatibilitas unit test `workforce-core-cross-employee.test.mjs`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/view/hr/learning/training-certification-view.jsx` — import & gunakan `BaseButton`.

### M15 — Enam ikon menu sidebar SDM non-Master Data tidak sesuai fungsi
- **Gejala:** Di sidebar modul SDM (di luar bagian Master Data yang terkunci), ditemukan 6 menu dengan ikon yang salah arti: `Penempatan, Mutasi & Promosi` (`$`), `Pemberhentian` (kalkulator), `Masa Berlaku Kewenangan` (dashboard), `Konsol Sinkronisasi SIMRS EMR` (`$`), `Pengaturan Perencanaan` (daftar dokumen), dan `Meja Bantuan & Antrean Tiket` (dashboard).
- **Bukti:** Pembacaan langsung `src/utils/menu-sidebar/menu-items.jsx:989-991,1142-1144,1892-1894,1912-1914,2236-2238,2351-2353`.
- **Penyebab:** Pemakaian ulang ikon placeholder saat penambahan struktur menu. Item di dalam `Master Data` SDM (`baris 237-699`) sengaja tidak diubah sesuai batas rencana struktur menu & unit test. Bug sudah ada di `HEAD`.
- **Perbaikan:** Ubah masing-masing menjadi `RiArrowLeftRightLine`, `RiUserSharedLine`, `RiTimeLine`, `RiArrowLeftRightLine`, `RiSettingsLine`, dan `RiInboxLine` (semuanya sudah tersedia di import `menu-items.jsx`) sambil menjaga pengkodean baris CRLF.
- **Berkas:** `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx` — perbarui 6 properti `icon`.

### M16 — 46 panggilan `ConfirmModal` non-hapus dengan `variant="danger"` masih menampilkan ikon tong sampah
- **Gejala:** Setiap `ConfirmModal` bertema `variant="danger"` untuk penolakan pengajuan, pembatalan kontrak/rencana/dinas/cuti, penutupan periode/lowongan/rekonsiliasi, skors, cabut kewenangan, veto panel, dan buka kembali periode darurat tetap memunculkan ikon tong sampah merah karena tidak mengirim prop `icon`.
- **Bukti:** Pembacaan langsung 46 lokasi modal pada sub-modul SDM & perbandingan dengan pola standar di `personnel-action-order-detail-view.jsx:438-439`.
- **Penyebab:** `ConfirmModal` memetakan semua `variant="danger"` tanpa `icon` ke `<RiDeleteBin6Line />`. Bug sudah ada di `HEAD`.
- **Perbaikan:** Berikan prop `icon={<RiCloseCircleLine />}` untuk tolak/batal/cabut/veto, `icon={<RiLockLine />}` untuk tutup periode/lowongan/blokir/skors, dan `icon={<RiErrorWarningLine />}` untuk pembukaan periode darurat (secara kondisional pada modal multi-aksi sehingga dialog `delete` tetap mempertahankan ikon tong sampah).
- **Berkas:** 38 berkas modal/view SDM terdaftar pada sub-modul workforce-core, lifecycle, leave, overtime, attendance, recruitment, learning, credentialing, oppe, industrial-relations, reimbursement, dan employee-self-service.

---

## 3. Sebelum → sesudah (tampilan `Baris Rencana` sebagai contoh utama)

```text
Sebelum (430px sempit)               Sesudah (880px 2-kolom rapi)
+----------------------------+       +------------------------------------------------------+
|        [Tong Sampah]       |       |                  [Ikon Info Biru]                    |
|        Baris Rencana       |       |                    Baris Rencana                     |
| Unit *                     |       | Unit *                    | Jabatan *                |
| [Instalasi Gawat Darurat v]|       | [Instalasi Gawat Darurat v]| [Perawat IGD         v] |
| Jabatan *                  |       | Grade Gaji *              | Usulan Formasi *         |
| [Perawat IGD            v] |       | [Tenaga Klinis Prof.   v] | [4                     ] |
| ...                        |       | Berlaku Mulai *           |                          |
|                            |       | [01 Jan 2027           x] |                          |
|  [Batal]  [MERAH: Terapkan]|       | Alasan Penyimpangan       | [textarea melebar penuh] |
+----------------------------+       |            [Batal]   [BIRU: Terapkan]                |
                                     +------------------------------------------------------+
```

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Uji browser CDP layar `Baris Rencana` (`manpower-plans/[id]`), modal/tombol M1–M14, sampel M16 (`periods` & `exit-clearance`), dan verifikasi 6 menu SDM M15 dengan intersepsi write API | Semua ikon, warna tombol, lebar modal, & tombol tutup/batal benar | **PASS — 15 dari 15 skenario PASS (`S01`–`S15`)** (`test-with-agy/scripts/sdm-1203-01-ui-icons-buttons.mjs`, port `9347`, `blockedWrites: 0`, `http5xx: []`, `pageErrors: []`, `axiosLeak: false`). Bukti visual: `test-with-agy/screenshots/sdm-1203/01-ui-icons-buttons/S01.png` s.d. `S15.png` & `S02-baris-rencana.png` (`Baris Rencana` lebar `880px`, ikon `RiInformationLine`, `Terapkan` `region-btn-primary`). Catatan: per `left-sidebar-items-virtualized.jsx:452`, ikon sidebar DOM hanya dirender di `level === 0`, sehingga `S01` memverifikasi keberadaan DOM keenam menu + ketepatan ikon target di `menu-items.jsx`. `M13` (`workforce-profile-dashboard.jsx`) diverifikasi via inspeksi source & build. |
| 2 | Pemeriksaan lebar ponsel `390px` pada 5 layar berubah (`sdm-1203-diag-mobile.mjs`) | `offenders === []` | **PASS — 5/5 rute LULUS** (`/hr/workforce-planning/manpower-plans`, `/hr/attendance/early-leave`, `/hr/master-data/job-description`, `/corporate/hrd/occupational-health/needlestick`, `/hr/learning/training-records`): semua `vw: 375`, `rootScroll: 330 === rootClient: 330`, `offenders: []` (`diag.png`). |
| 3 | `npx eslint` + `check-css-usage.mjs` pada 62 berkas berubah dibanding `HEAD` | 0 error baru, 0 temuan CSS baru | **PASS**: ESLint `exit 0` (`0 errors, 13 warnings` sama persis dengan baseline `HEAD` pada 8 berkas warning); `check-css-usage.mjs` menghasilkan `50 temuan` seluruhnya pada baris lama pra-ubah di `workforce-profile-dashboard.jsx` (sama persis dengan baseline `HEAD`), `0 temuan` di baris yang ditambahkan/diubah. |
| 4 | `npm run test:unit` dibanding baseline `HEAD` (`baseline-unit-test.ps1`) | Tidak ada regresi dibanding `HEAD` | **PASS (0 regresi)**: Working tree `5.819` test (`5.657 pass, 162 fail`) vs `HEAD` `5.452 pass, 199 fail`. Dua item selisih (`Backend: finalisasi otomatis...` dan `kontrak Backend: ...BPJS`) berstatus `# SKIP` di salinan `HEAD` terisolasi karena memeriksa berkas repo backend saudara di luar cakupan perbaikan ini. |
| 5 | `npm run build` di samping dev server | Build produksi sukses (exit 0) | **PASS**: `✓ Compiled successfully in 94s`, `Generating static pages ... (978/978) in 8.3s`, `[prepare-standalone] Standalone runtime siap dijalankan.` (exit `0`). |

---

## 5. Putaran 2 (hanya bila perlu)

Belum diperlukan.
