# Laporan Perubahan Frontend — `FE-LAB-74`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-74` |
| Judul | Halaman data induk *Aturan Kritis Mikrobiologi* dan *Kondisi Kritis PA* |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-74` |
| Trace | `F23-7`; `AC-410`, `AC-414` (sisi layar) |
| Contract version | `LAB-API-v1` **`r53`** 48.4 dan 48.5; `VAL-106`, `VAL-199`, `VAL-200`, `VAL-33`, `VAL-35`, `VAL-190` |
| Dependency | `BE-LAB-116` (kedua kelompok endpoint) — *Selesai — batas verifikasi* di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9d5a242a5` + working tree (belum di-commit) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** — unit 13/13, E2E 11/11 API tiruan (22/22 dengan dua ulangan), tujuh kontrol mutasi tertangkap, lint nol galat, build lulus; UAT layar devYoga 2026-12-14 dengan akun asli lulus (bagian 5) dan menemukan dua cacat yang sudah diperbaiki (bagian 3) |

---

## 1. Perubahan

Kedua layar memakai satu kerangka bersama (`lab-safety-proposal-*`): alurnya sama persis (`POST` tambah, `PUT /{id}`
ganti, `DELETE /{id}` berbadan untuk pensiun, `/{id}/approve|reject|withdraw`), hanya isian dan kolom isinya yang beda.

| Berkas | Perubahan |
| --- | --- |
| **Baru** `lab-safety-proposal-constants.jsx` | Konfigurasi per layar (endpoint, rute, judul, awalan `data-testid`, izin `Read`/`Create`/`Update`/`Delete` + `LabCriticalBound : Approve`), batas isian (alasan/catatan 500, kode 30, nama 200, keterangan 500), label keadaan dan jenis perubahan, penyaring keadaan, pilihan interpretasi R/I/S, salinan layar dan dialog |
| **Baru** `lab-safety-proposal-utils.jsx` | Label keadaan (*Approved* dipilah menjadi *Berlaku*/*Terjadwal*/*Berakhir*; pengajuan pensiun yang disetujui *Disetujui* + *Pensiun sejak …*), interpretasi R/I/S sebagai **angka** enum (`toSusceptibilityValue`), teks keberlakuan, alasan Setujui/Tolak nonaktif (`VAL-33`), boleh-Tarik (`VAL-35`), penanda baris berpengajuan terbuka (`VAL-199`), parameter daftar (`inForceOnly`/`requestStatus`/`search`), rekap PA; formulir + validasi + badan permintaan aturan (`VAL-106` sisi layar, ruas kosong = `null` = *apa saja*), kondisi (kode dikapitalkan), dan pensiun (`VAL-190` dari utilitas `FE-LAB-72`) |
| **Baru** `master-data-lab-safety-proposal-slice.jsx` + `store.jsx` (CRLF dipertahankan) | Status per layar; thunk daftar, rekap, ajukan (tambah/ganti/pensiun), putuskan, tarik; galat `{message, statusCode}` |
| **Baru** `use-lab-safety-proposal.jsx` | Izin, penyaring dan halaman, formulir per mode; `409` (`VAL-199`/`VAL-200`) → pesan backend di formulir + toast + muat ulang, **formulir tetap terbuka** agar kode kembar dapat diperbaiki; toast persetujuan terjadwal *Pengajuan terjadwal berlaku mulai …* |
| **Baru** `lab-safety-proposal-view.jsx`, `lab-safety-proposal-form.jsx`, `lab-safety-proposal-parts.jsx` | Kerangka: Hero dengan tombol ajukan, rekap (PA), formulir (`noValidate`, kotak *Baris yang berlaku sekarang* untuk ganti/pensiun), tabel berpenyaring dengan kolom Jenis/Keadaan/Keberlakuan/Diajukan/Keputusan/Aksi; aksi Setujui/Tolak nonaktif beralasan + Tarik bagi pengajuan, Ganti/Pensiunkan nonaktif beralasan bagi baris berlaku yang sedang diajukan; dialog keputusan dengan catatan opsional; gerbang akses |
| **Baru** `master-data-lab-microbiology-critical-rule-view.jsx` | Kolom Kuman/Antibiotik/Interpretasi/Bunyi Aturan + badge *Isolat*; isian kuman dan antibiotik dari pilihan berizin `labOrganisms`/`labAntibiotics` (tombol *Kosongkan* = apa saja, nama terisi dari baris saat ganti), interpretasi, catatan; pemberitahuan isolat saat hanya kuman yang diisi |
| **Baru** `master-data-lab-pathology-critical-condition-view.jsx` | Kolom Kode/Nama/Keterangan; isian kode, nama, keterangan; rekap *Berlaku/Terjadwal/Pengajuan Terbuka* dari `GET /summary` dan peringatan bila belum ada kondisi berlaku; cari dikirim ke server |
| **Baru** `lab-safety-proposal.module.css` | Hanya token desain |
| **Baru** `app/…/master-data/lab-microbiology-critical-rules/`, `app/…/master-data/lab-pathology-critical-conditions/` | Rute dua halaman (`page.jsx` + klien) |
| `menu-items.jsx` (CRLF) | Submenu *Aturan Kritis Mikrobiologi* (`LabMicrobiologyCriticalRule : Read`) dan *Kondisi Kritis PA* (`LabPathologyCriticalCondition : Read`) sesudah *Setelan Batas Waktu Kritis* |
| **Baru** `tests/unit/lab-safety-proposal-utils.test.mjs` | 13 uji |
| **Baru** `tests/e2e/lab-safety-proposal.spec.mjs` | 11 uji (8 MB, 3 PA) terhadap API tiruan berbentuk DTO `BE-LAB-116` |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-safety-proposal-utils` | **13/13** (2 susulan temuan UAT: enum angka, label pensiun) |
| E2E `lab-safety-proposal.spec.mjs` (dev 3711, API tiruan) | **11/11**; diulang `--repeat-each=2` **22/22**. **MB**: daftar — *Berlaku*, *Terjadwal mulai 21 Des 2026* berlabel, badge *Isolat* hanya pada aturan kuman saja, baris yang sedang diganti Ganti/Pensiunkan nonaktif *Masih ada pengajuan…*, penyaring *Berlaku Sekarang* → `inForceOnly=true`; **ajukan** — ketiga ruas kosong ditolak layar (`VAL-106`, nol `POST`), kuman saja → pemberitahuan isolat, berlaku mulai lampau ditolak, badan `POST` persis (`null` = apa saja); **ganda `409`** — pesan backend di formulir, formulir tetap terbuka, daftar dimuat ulang; **pensiun menjadi pengajuan** — alasan wajib, `DELETE /{id}` berbadan `{proposalReason, effectiveFrom}`, baris tetap *Berlaku*; **ganti** — formulir terisi dari baris berlaku, *Kosongkan*, `PUT /{id}`; **pengusul tidak dapat menyetujui** — Setujui/Tolak nonaktif *Pengusul tidak boleh…*, Tarik terkirim; penyetuju lain Setujui dengan catatan → toast terjadwal; **izin** — tanpa Approve nonaktif beralasan, tanpa Create/Update/Delete tanpa tombol, tanpa Read *Akses Ditolak*. **PA**: rekap, kode dikapitalkan, kode ganda `409` (`VAL-200`) diperbaiki lalu dikirim ulang sukses; cari → `search`; pensiun `DELETE`; pengusul tidak dapat menyetujui, penyetuju lain Tolak dengan catatan |
| Kontrol mutasi (HMR, satu per satu) | M1 alasan pengusul dihapus → E2E `VAL-33` MB dan PA gagal; M2 `409` menutup formulir → E2E ganda MB dan PA gagal; M3 badge *Isolat* dimatikan → E2E daftar MB gagal; M4 kode tidak dikapitalkan → E2E PA gagal; M5 `DELETE` tanpa badan → E2E pensiun MB dan PA gagal. Susulan temuan UAT: M6 pilihan interpretasi kembali bernilai nama enum → E2E daftar MB dan ganda gagal; M7 label pensiun dicabut → E2E daftar MB gagal. Dipulihkan dari salinan (`writeFileSync`), tanpa sisa berkas cadangan; E2E lulus ulang 11/11 (22/22 dengan dua ulangan) |
| Tangkapan layar (1440 px, API tiruan) | Daftar MB, formulir MB dengan pemberitahuan isolat, daftar PA dengan rekap diperiksa visual. Temuan diperbaiki: kode kondisi terpotong di tanda hubung (`PA-` / `KRIT-02`) → kode tidak dipatah baris |
| Regresi unit seluruh frontend | 6.403 uji, **162 gagal — sama dengan baseline** 162 dari 6.390, seluruhnya modul lain; +13 uji baru lulus (diulang sesudah perbaikan temuan UAT) |
| Lint berkas baru/berubah | Nol galat, nol peringatan |
| Build `next build` | Lulus (exit 0, *Compiled successfully*, 1.060 halaman statis); rute `/health-services/laboratory-management/master-data/lab-microbiology-critical-rules` dan `/health-services/laboratory-management/master-data/lab-pathology-critical-conditions` statis terdaftar; diulang sesudah perbaikan temuan UAT — lulus |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| Satu kerangka untuk dua layar | Alur pengajuan, keputusan, dan aksi baris identik di `r53` 48.4/48.5; dipisah hanya isian dan kolom isi, sehingga perilaku empat mata dan `409` dijaga sekali dan diuji di kedua halaman |
| `409` tidak menutup formulir | Berbeda dari `FE-LAB-73` (yang menutup formulir karena pengajuan kedua tidak dapat diperbaiki): di sini `409` juga berarti isi kembar (`VAL-200` — kode kondisi atau kombinasi aturan), jadi pengusul memperbaikinya di formulir yang sama |
| Petunjuk `VAL-199` hanya dari halaman yang dimuat | Ganti/Pensiunkan dinonaktifkan bila pengajuan terbuka untuk baris itu tampil di halaman daftar; pengajuan di halaman lain tetap ditolak backend `409` dan pesannya tampil di formulir |
| Pilihan kuman/antibiotik | Memakai pilihan berizin `/lab-organisms/options` dan `/lab-antibiotics/options` yang sudah terdaftar (`LabOrganism`/`LabAntibiotic : Read`); tanpa izin itu `ResourceFilterSelect` menampilkan pesan akses di pemilih, bukan galat halaman (perilaku komponen bersama; tidak diuji E2E di sini) |
| `noValidate` | Formulir `noValidate` agar pesan `VAL-190` layar tampil, bukan gelembung peramban (pola `FE-LAB-72`) |
| **Temuan UAT — interpretasi R/I/S bernilai nama** | Backend tidak memasang konverter enum string, jadi `LabSusceptibilityResult` diterima dan dikirim sebagai **angka** (1 R, 2 I, 3 S — sama dengan layar hasil MB). Layar memakai nama enum, dan API tiruan E2E ikut memakai nama, sehingga E2E lulus padahal kolom Interpretasi di devYoga tampil `1` dan formulir mengirim `"Resistant"`. Diperbaiki: pilihan bernilai angka, `toSusceptibilityValue` menormalkan angka/teks angka/nama untuk tampilan, formulir ganti, dan badan permintaan; API tiruan E2E kini berbentuk angka dan memeriksa badan `susceptibilityResult: 1` (kontrol M6) |
| **Temuan UAT — label pengajuan pensiun** | Pengajuan pensiun yang disetujui tidak pernah *berlaku*, sehingga berlabel *Berakhir* — terbaca seolah pengajuannya batal. Kini *Disetujui* dengan keberlakuan *Pensiun sejak …* (atau *Terjadwal* / *Pensiun terjadwal mulai …*); baris yang dipensiunkan tetap *Berakhir* dengan rentangnya (kontrol M7) |

## 4. Di luar cakupan

- Isi klinis aturan MB (`LAB-OPEN-041`, `DR-LAB-002`) dan daftar kondisi PA (`LAB-OPEN-046`, `DR-LAB-003`) — langkah rilis `MVP-20g` no. 3 (`backend-roadmap.md` 6az.9).
- Pemakaian kondisi PA pada laporan dan penanda kritis hasil — `FE-LAB-68`.
- Tidak ada perubahan backend, migration, atau eksekusi database.

## 5. UAT layar devYoga 2026-12-14

FE dev 3000 dan backend lokal `Runtime__Role=Web` (`Seeders__ContinueOnFailure=true` karena seeder Pengadaan gagal
`42P01` — bukan Lab). **Tanpa perubahan Role Access**: dr. Nabila (DPJP Lab) sudah memegang `LabMicrobiologyCriticalRule`
Read/Create/Update/Delete; dr. Bima (Kepala Instalasi) memegang `LabMicrobiologyCriticalRule : Read`,
`LabPathologyCriticalCondition` Read/Create/Update/Delete, dan `LabCriticalBound : Approve`. Tidak ada akun lain yang
memegang `Approve`, sehingga penyetuju kedua kondisi PA diperankan superadmin. Akun asli; sandi tidak disimpan.

| Langkah | Hasil |
| --- | --- |
| Nabila membuka *Aturan Kritis Mikrobiologi* | Pengajuan lama *Aturan sebelum S5* (pengusul superadmin): Setujui/Tolak nonaktif *Anda tidak memiliki izin menyetujui…*, Tarik tidak tampil. **Interpretasi tampil `1` — temuan pertama** (bagian 3) |
| Ajukan Branhamella catarrhalis + Ampicillin + Resistant; *Berlaku mulai* kemarin | Pesan `VAL-190`, nol `POST` |
| Kirim tanpa *Berlaku mulai* (sesudah perbaikan enum) | `POST` `201`, toast *Pengajuan Terkirim*; baris *Diajukan · Saat disetujui*, Interpretasi *Resistant (R)*; Tarik tampil |
| Ajukan kombinasi yang sama lagi | `POST` `409` *Aturan atau kondisi yang sama sudah ada.* — pesan di formulir dan toast, formulir tetap terbuka, daftar dimuat ulang; DB tidak bertambah baris |
| Bima membuka halaman | Setujui aktif, Tarik tidak tampil; Setujui dengan catatan → `POST …/approve` `200`, baris *Berlaku sejak 14 Des 2026, 13.51* |
| Nabila *Pensiunkan* aturan itu | Formulir *Ajukan Pensiun Aturan* dengan kotak baris berlaku, tanpa isian aturan; `DELETE /{id}` `200` → pengajuan *Pensiun · Diajukan*; baris asal tetap *Berlaku*, Ganti/Pensiunkan nonaktif *Masih ada pengajuan yang belum diputuskan untuk baris ini.* |
| Bima menyetujui pensiun | `POST …/approve` `200`; aturan uji *Berakhir 14 Des 2026, 13.51 s.d. 13.52*. Pengajuan pensiun berlabel *Berakhir* — **temuan kedua**; sesudah perbaikan tampil *Disetujui · Pensiun sejak 14 Des 2026, 13.52* |
| Bima membuka *Kondisi Kritis PA* | Rekap 0/0/0 dan *Laporan PA belum punya kondisi kritis yang dapat dipilih.* |
| Bima mengajukan `uji-uat-74a` | `POST` `201`, kode tersimpan `UJI-UAT-74A`; Setujui dan Tolak nonaktif *Pengusul tidak boleh menyetujui atau menolak pengajuannya sendiri.* (`VAL-33`), Tarik tampil |
| Bima mengajukan `UJI-UAT-74A` lagi | `POST` `409` (`VAL-200`), formulir tetap terbuka; kode diubah `uji-uat-74b` lalu kirim → `201` |
| Bima menarik `UJI-UAT-74B` | `POST …/withdraw` `200`, toast *Pengajuan Ditarik*, rekap *Pengajuan Terbuka 1* |
| Superadmin menolak `UJI-UAT-74A` dengan catatan | `POST …/reject` `200`, toast *Pengajuan Ditolak*; rekap 0/0/0 |
| DB (baca saja) | Aturan uji: `Approved`, pengusul Nabila ≠ penyetuju Bima, `SusceptibilityResult` = 1, `EffectiveUntil` terisi oleh pensiun; pengajuan pensiun `Approved` dengan `SupersedesRuleId`; kondisi PA A `Rejected` (penyetuju superadmin, catatan tersimpan), B `Withdrawn` |

**Data yang tertinggal di devYoga:** aturan MB uji yang sudah *Berakhir* beserta pengajuan pensiunnya, dan dua kondisi PA uji
(`UJI-UAT-74A` ditolak, `UJI-UAT-74B` ditarik). Tidak ada aturan atau kondisi uji yang berlaku. Pengajuan lama
*Aturan sebelum S5* dibiarkan apa adanya.
