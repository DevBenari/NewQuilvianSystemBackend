# Rekam Medis — Frontend Delivery Roadmap

```yaml
module_id: RM-BP-001
roadmap_revision: 2
status: DRAFT
owners:
  frontend_authority: Yoga Aji Pratama
  security_privacy: Yoga Aji Pratama
  product_domain: Yoga Aji Pratama
approved_by: [Yoga Aji Pratama]
approved_at: 2026-08-27
input_revisions:
  interview_decisions: 4
  capability_map: 1
  frontend_architecture: 2
artifact_hashes:
  interview_decisions: sha256:2d4c37bc456a39f70d7f10e40852f5e23ba2f7f5b47b71ec0a0ed24ba248aa3c
  frontend_architecture: sha256:6c5f875a2e2e005919d34816fee3e3ed7341d97a110e92a961afbe3686f42931
  api_contract: sha256:f057ab9531458383f067b3b79308adb0414593a52a82dc84d607cc5fc3c5a2a2
contract_versions:
  api: 0.1.1 (approved 2026-08-27; penyegaran status, bentuk kontrak tidak berubah dari 0.1.0)
source_commits:
  backend: ab37e3a2e80f0e34efe22ec0f6a8c9b90a3ae45e
  frontend: c4e2ef2a6080f3ce328d2faad79be1893ac13e22
```

Roadmap ini hanya merujuk module ID, revision, task ID, dan contract version dari roadmap
backend. Ia bukan sumber kebenaran kedua — bila terjadi perbedaan, yang berlaku adalah
`backend-roadmap.md` dan `contracts/api-contract.md`.

---

## 1. Gerbang paralel: TERBUKA sejak 27 Agustus 2026

Ini kesimpulan terpenting dokumen ini dan harus dibaca lebih dulu.

Aturan perencanaan berbunyi: **backend dan frontend boleh berjalan paralel hanya setelah
contract version terkait berstatus `APPROVED` dan hash-nya dikunci.**

| Yang disyaratkan | Keadaan sekarang |
|---|---|
| `contracts/api-contract.md` berstatus `APPROVED` | **Terpenuhi** — `approved` sejak 27 Agustus 2026 |
| Hash kontrak terkunci | **Terpenuhi** — dikunci bersama pengesahan |
| Owner API menyetujui | **Terpenuhi** — Yoga Aji Pratama (`RM-DEC-028`) |

**Akibatnya: sepuluh task frontend di bawah tidak lagi `TERTAHAN KONTRAK`.** Yang menahan
sekarang tinggal dependency antar-task dan ketersediaan endpoint backend-nya.

Alasan aturan ini nyata, bukan formalitas. Bila frontend dibangun di atas bentuk payload yang
belum disetujui, dan kontraknya kemudian berubah — misalnya `AccessScope` berganti bentuk, atau
respons riwayat berubah susunannya — seluruh service, hook, dan komponen yang sudah ditulis
harus dibongkar.

### Dua delta yang ikut disahkan, dan wajib diperhatikan frontend

Keduanya diterapkan `BE-14` dan dirinci pada `contracts/api-contract.md` bagian 2:

| Delta | Dampak pada frontend |
|---|---|
| Balasan `/timeline` dibungkus `MedicalRecordTimelineResponse` | Isi halaman dibaca dari **`data.page.items`**, bukan `data.items` |
| Field `access` pada seluruh balasan endpoint berkas | Tersedia keterangan jenis akses dan apakah pembukaannya akan ditelaah — dipakai `FE-02` |

Selubung riwayat juga membawa `failedSources`, `isTruncated`, dan `isComplete`. **Ketiganya
bukan hiasan**: acceptance criteria `FE-01` nomor 5 menuntut sumber yang gagal dimuat ditandai
jelas, dan inilah datanya.

### Keadaan backend saat gerbang dibuka

Dikoreksi 27 Agustus 2026 terhadap source backend. Kalimat revisi 1 — "seluruh pekerjaan kode
backend selesai" — **tidak seluruhnya benar**. Keadaan sebenarnya, dihitung dari atribut rute
pada `Areas/HealthServices/MedicalRecordManagement/Controllers/`:

| Grup endpoint | Keadaan |
|---|---|
| Medical Record | **Tersedia** — 5 endpoint (`MedicalRecordController.cs`) |
| Clinical Document Integrity | **Tersedia** — 4 endpoint |
| Clinical Note Addendum | **Tersedia** — 4 endpoint, termasuk `/authority` |
| Clinical Note Author Delegation | **Tersedia** — 3 endpoint |
| Medical Record Access Log | **Tersedia** — 4 endpoint |
| **Medical Record Access Purpose** | **BELUM ADA** — 0 dari 6 endpoint. Hanya model dan konfigurasi EF yang ada; tidak ada controller-nya |
| *Di luar kontrak* | `MedicalRecordBackfillController` — 2 endpoint, alat `BE-08` |

**20 endpoint hidup, 6 belum ada.** Kolom status api-contract sudah disegarkan lewat kontrak
`0.1.1` pada 27 Agustus 2026: sebelas baris pada bagian 3, 5, dan 6 dikoreksi dari `Rencana`
menjadi `Tersedia`. Bagian 7 tetap `Rencana` karena memang belum ada. **Bentuk kontrak tidak
berubah** — tidak ada penyesuaian yang perlu dilakukan frontend.

Yang perlu diketahui frontend:

| Hal | Keadaan |
|---|---|
| Endpoint berkas rekam medis | **Tersedia** — lima endpoint, lihat api-contract bagian 2 |
| Daftar keperluan akses | Dibaca dari `GET /medical-records/filters/metadata` → `accessPurposes` (`MedicalRecordController.cs:100`). **Bukan** dari `/medical-record-access-purposes/options`, yang belum ada |
| Isi master keperluan akses | **Masih kosong** — menunggu SOP. Selama kosong, pembukaan pasien di luar rawatan **selalu** ditolak |
| Cara mengisinya | **Belum ada layarnya** (`FE-06` tertahan) dan belum ada endpointnya. Sementara ini hanya lewat seeder atau SQL langsung |
| Penanda master kosong | `/filters/metadata` mengembalikan `isAccessPurposeMasterEmpty` beserta peringatannya |

Tiga baris tengah itu bersambung menjadi satu masalah yang perlu dilihat utuh: `FE-01` dan
`FE-02` dapat dibangun dan berjalan, tetapi **berkas pasien di luar rawatan tetap tidak dapat
dibuka siapa pun** sampai master keperluan terisi — dan tidak ada jalan mengisinya lewat
antarmuka sampai endpoint master dibuat. `FE-02` wajib menyatakan keadaan itu di layar, bukan
menampilkan daftar kosong tanpa penjelasan yang membuat pengguna mengira sistemnya rusak.

---

## 2. Ringkasan status seluruh task

Status per **31 Agustus 2026**, setelah seluruh task frontend dikerjakan dan dua task backend
susulan (`BE-19`, `BE-20`) selesai.

| Milestone | Task | Status | Keterangan |
|---|---|---|---|
| F0 | `FE-00` | **`SELESAI`** 27 Agustus 2026 | Lapisan service dan hook; 15 uji lulus. Endpoint kontrak bagian 7 sengaja belum dibuat servicenya karena backend-nya belum ada saat itu |
| F1 | `FE-01` | **`SELESAI`** 31 Agustus 2026 | Kedua keadaan lengkap. Keadaan A sempat ditahan menunggu `BE-19`, dan dibuka setelahnya |
| F1 | `FE-02` | **`SELESAI`** 28 Agustus 2026 | Kotak keperluan akses. Sempat gagal-tertutup — selalu muncul — selama penanda kunjungan aktif belum ada; **dinormalkan 31 Agustus 2026** setelah `BE-19` |
| F2 | `FE-03`, `FE-04` | **`SELESAI`** 28 Agustus 2026 | Catatan belum ditandatangani, dan addendum di dalam kartu dokumen induknya |
| F3 | `FE-05` | **`SELESAI`** 28 Agustus 2026 | Tinjauan akses; alasan akses hanya terbaca di panel tinjauan |
| F3 | `FE-06` | **`SELESAI`** 31 Agustus 2026 | Dibuka `BE-20`. **Penyimpangan tercatat:** layar tidak memakai scaffolding 11-berkas + Redux seperti 24 layar master lain — lihat catatan di bawah |
| F4 | `FE-07` | **`SELESAI`** 31 Agustus 2026 | Keempat entri menu terpasang dan seluruhnya dapat dibuka. Acceptance criteria nomor 2 semula **tidak dapat dibuktikan**; `RM-FE-013` **ditegakkan 7 Desember 2026** — lihat catatan di bawah |
| F4 | `FE-08` | **`SELESAI`** 31 Agustus 2026 | Lima acceptance criteria terpenuhi untuk keempat layar |
| F5 | `FE-09` | **`SELESAI`** 31 Agustus 2026 | Empat uji antarmuka `AT-RM-39` sampai `AT-RM-42` ada dan **lulus** terhadap aplikasi yang benar-benar berjalan |

**Denominator: 10 task. Sepuluh `SELESAI`, nol `SIAP`, nol tertahan. Seluruh pekerjaan frontend
modul Rekam Medis selesai.**

### `FE-09` menutup satu butir DoD `FE-02` yang sebelumnya menggantung

`AT-RM-41` tidak hanya memeriksa bahwa kotak keperluan tampil. Ia mengumpulkan setiap URL yang
benar-benar diminta halaman, lalu membuktikan bahwa **tidak satu pun** permintaan `/summary`,
`/timeline`, maupun `/documents/` terkirim sebelum kotak dijawab — dan bahwa `/filters/metadata`
yang memang tidak menghasilkan jejak akses boleh terkirim.

Itu persis pemeriksaan lalu lintas jaringan yang dituntut DoD `FE-02` dan sebelumnya dilaporkan
belum terbukti. **Sekarang terbukti otomatis**, dan akan tetap terbukti setiap kali uji ini
dijalankan.

Uji ini memalsukan balasan API lewat `page.route`, mengikuti pola `route-smoke.spec.mjs`. Ia
karena itu tidak menyentuh database mana pun dan tidak menghasilkan jejak akses sungguhan —
yang justru penting di modul ini.

### Dua catatan yang mengikat pembacaan tabel di atas

**`FE-06` menyimpang dari pola layar master data.** Arsitektur 11.5 menuntut "daftar, tambah,
detail, dan pengaktifan, persis seperti 24 layar master lainnya"; keempat kemampuan itu ada,
tetapi dibangun memakai base component langsung seperti `FE-03` dan `FE-05`, bukan scaffolding
constants + tiga hook + Redux slice yang dipakai layar master lain. Alasannya: templat itu
disalin utuh per layar tanpa factory bersama, sehingga mengikutinya berarti ~2.000 baris
duplikasi, dan slice-nya akan menjadi satu-satunya pemakaian Redux di seluruh modul rekam
medis. **Ini utang yang tercatat, bukan butir selesai** — bila konsistensi dengan 24 layar lain
diinginkan, konversinya pekerjaan mekanis tersendiri.

**`FE-07` acceptance criteria nomor 2 tetap tidak dapat dibuktikan**, persis seperti dinyatakan
arsitektur bagian 10.5. Penyaringan menu per izin belum ada di frontend, dan memperbaikinya
menuntut endpoint daftar izin pengguna yang belum ada di backend. `RM-FE-013` tetap utang
terbuka; isinya tetap ditahan `403`.

**Penyegaran 7 Desember 2026 — `RM-FE-013` ditegakkan.** Penghalangnya sudah hilang: frontend kini
punya penyaring menu per izin (`filterMenuItemsByPermission`, `FE-BD-006`) yang membaca izin efektif
dari backend, bukan nama peran. Entri `Tinjauan Akses` di `menu-items.jsx` diberi
`requiredPermission: { resource: "MedicalRecordAccessLog", action: "Read" }`, sama dengan penjaga
`[AccessPermission("MedicalRecordAccessLog", "Read")]` pada `MedicalRecordAccessLogController`.
Tiga entri lain tidak berubah. `tests/unit/medical-record-menu.test.mjs` memuat tiga uji baru:
tanpa pencocokan nama peran, entri dijaga izin yang benar, dan perilaku penyaring (tanpa izin →
tersembunyi; `Update` saja → tersembunyi; `Read` → tampil; keadaan tidak diketahui →
tersembunyi). 7/7 lulus; kontrol negatif (izin dicabut dari menu) tertangkap; lint bersih. Uji
lama yang melarang kata `permission` di blok menu diganti, karena larangan itu ditulis untuk
mencegah tambalan nama peran sebelum mekanisme izin ada. **Uji peramban 7 Desember 2026** (FE dev
3000 → backend lokal 7184, devYoga, layar 1920×1080, pencarian sidebar): SuperAdmin —
`/v1/auth/permissions` memuat `MedicalRecordAccessLog : Read`, tautan `Tinjauan Akses` tampil (1);
`gilang.mahendra` (non-superadmin) — izin itu tidak ada, `Tinjauan Akses` tidak tampil (0, "Menu
tidak ditemukan"). Kontrol: `Daftar Rekam Medis` tampil pada kedua akun (1/1).
Arsitektur frontend bagian 10.5 masih menyebut "belum ditegakkan" — artefak terkunci hash, jadi
penyegarannya menunggu pass blueprint.

---

## 3. Milestone F0 — Fondasi

### `FE-00` — Lapisan service dan hook

| Field | Isi |
|---|---|
| **Task ID** | `FE-00` |
| **Status** | **`SELESAI`** 27 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Frontend punya cara memanggil API rekam medis, dengan penanganan galat yang seragam |
| **Trace** | API contract `0.1.1`; arsitektur frontend bagian 5 |
| **Reuse** | Pola `src/lib/services/health-services/clinical-management/`; `InstanceAxios`; pembungkus `unwrapApiResponse` |
| **Scope** | `src/lib/services/health-services/medical-record-management/` empat berkas service; `src/lib/hooks/health-services/medical-record-management/` tiga hook |
| **Dependency** | Kontrak API `APPROVED`; `BE-14` tersedia |
| **Acceptance criteria** | 1) Seluruh endpoint pada kontrak punya fungsi service. 2) Galat `503` ditangani sebagai pesan "berkas tidak dapat dibuka saat ini", bukan pesan teknis. 3) Galat `409` ditangani sebagai pesan nomor rekam medis digabungkan |
| **Verification** | Uji unit service dengan jawaban tiruan |
| **Risk/blocker** | Bila kontrak berubah setelah task ini dikerjakan, seluruh berkasnya perlu disesuaikan |
| **DoD** | Service dan hook lengkap; penanganan `503` dan `409` terbukti |

---

## 4. Milestone F1 — Slice minimum: berkas rekam medis dapat dibaca

### `FE-01` — Layar berkas rekam medis pasien

| Field | Isi |
|---|---|
| **Task ID** | `FE-01` |
| **Status** | **`SELESAI`** 31 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Petugas dapat melihat seluruh riwayat klinis seorang pasien lintas kunjungan dalam satu tempat, tanpa membuka kunjungan satu per satu |
| **Trace** | `RM-DEC-002`, `RM-DEC-013`, `RM-DEC-018`; `RM-FE-001`, `RM-FE-006`, `RM-FE-008`, `RM-FE-009` |
| **Reuse** | Pola pemuatan bertahap per bulan pada `use-doctor-cppt.js:372`; komponen tabel yang sudah ada |
| **Scope** | `src/app/health-services/medical-record-management/medical-records/page.jsx`; komponen tampilannya |
| **Dependency** | `FE-00`; `BE-14` |
| **Acceptance criteria** | 1) Dokumen dari beberapa kunjungan tampil urut waktu dalam satu daftar. 2) Status keutuhan dan status alur kerja **dapat dibedakan pembaca**. 3) Keterangan bahwa baru CPPT yang tunduk aturan keutuhan terlihat. 4) Keterangan bahwa label kerahasiaan belum membatasi akses terlihat. 5) Bila satu sumber gagal dimuat, bagian lain tetap tampil dan yang gagal **ditandai jelas**. 6) `409` menampilkan pesan nomor pengganti, **bukan** riwayat sebagian |
| **Verification** | `AT-RM-09`, `AT-RM-32`, `AT-RM-39`, `AT-RM-42` |
| **Risk/blocker** | **Risiko tertinggi di frontend:** riwayat yang tampil tidak lengkap tanpa peringatan akan dibaca sebagai riwayat lengkap, dan keputusan klinis dapat diambil di atasnya. Ditutup acceptance criteria nomor 5 |
| **DoD** | Enam acceptance criteria terbukti; `RM-FE-001`, `006`, `008`, `009` terpenuhi |

### `FE-02` — Kotak isian keperluan akses

| Field | Isi |
|---|---|
| **Task ID** | `FE-02` |
| **Status** | **`SELESAI`** 28 Agustus 2026 (dinormalkan 31 Agustus 2026 sesudah `BE-19`) — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Petugas yang membuka rekam medis pasien di luar rawatannya diminta keperluan lebih dulu, dan tahu bahwa aksesnya dicatat |
| **Trace** | `RM-DEC-005`, `RM-DEC-016`; `RM-FE-003` |
| **Reuse** | Komponen modal atau drawer yang sudah ada — bentuknya `DEV_DISCRETION` |
| **Scope** | Komponen penghalang; dipakai `FE-01` dan `FE-04` |
| **Dependency** | `FE-00`; `BE-11`, `BE-09` |
| **Acceptance criteria** | 1) Pilihan keperluan diambil dari master, **tidak** ditulis tetap di kode. 2) Kotak alasan bebas muncul bila keperluan yang dipilih menuntutnya. 3) **Isi rekam medis tidak terlihat sedikit pun sebelum keperluan diisi** — termasuk tidak boleh dimuat di belakang layar lalu ditutupi lapisan buram. 4) Pengguna diberi tahu bahwa akses ini dicatat dan akan ditinjau |
| **Verification** | `AT-RM-41` |
| **Risk/blocker** | **Aturan nomor 3 mudah dilanggar tanpa disadari.** Memuat data lalu menutupinya secara visual berarti isi sudah berpindah ke perangkat pengguna dan dapat dilihat lewat alat pengembang peramban. Penghalangnya harus terjadi sebelum permintaan dikirim |
| **DoD** | Empat acceptance criteria terbukti; pemeriksaan lalu lintas jaringan membuktikan tidak ada permintaan isi sebelum keperluan diisi |

---

## 5. Milestone F2 — Menandatangani dan mengoreksi

### `FE-03` — Layar catatan saya yang belum ditandatangani

| Field | Isi |
|---|---|
| **Task ID** | `FE-03` |
| **Status** | **`SELESAI`** 28 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Dokter dan perawat dapat menemukan catatannya sendiri yang belum ditandatangani, lalu menandatanganinya |
| **Trace** | `RM-DEC-003`, `RM-DEC-021` |
| **Reuse** | Pola daftar dan tabel yang sudah ada |
| **Scope** | `src/app/health-services/medical-record-management/my-unsigned-notes/page.jsx` |
| **Dependency** | `FE-00`; `BE-04` |
| **Acceptance criteria** | 1) Daftar hanya memuat catatan milik pengguna. 2) Menandatangani tidak meminta kata sandi maupun sidik jari. 3) Tombol terkunci setelah ditekan agar tidak terkirim ganda. 4) Setelah ditandatangani, catatan hilang dari daftar |
| **Verification** | `AT-RM-18` |
| **Risk/blocker** | Bila layar ini tidak ada, catatan yang lupa ditandatangani tidak dapat ditemukan, dan seluruhnya berakhir `LockedUnsigned`. Layar ini yang membuat `RM-DEC-003` bekerja sebagaimana dimaksud |
| **DoD** | Empat acceptance criteria terbukti |

### `FE-04` — Tampilan dan pembuatan addendum

| Field | Isi |
|---|---|
| **Task ID** | `FE-04` |
| **Status** | **`SELESAI`** 28 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Koreksi atas catatan yang sudah terkunci tampil menempel pada catatan aslinya, sehingga pembaca melihat keduanya beserta urutannya |
| **Trace** | `RM-DEC-004`, `RM-DEC-020`; `RM-FE-002`, `RM-FE-010` |
| **Reuse** | `FE-01` |
| **Scope** | Komponen addendum di dalam layar berkas rekam medis |
| **Dependency** | `FE-01`; `BE-06` |
| **Acceptance criteria** | 1) Addendum tampil **menempel** pada dokumen induknya, bukan sebagai entri terpisah. 2) Isi asli tetap terbaca utuh. 3) Tombol addendum hanya muncul bila endpoint pemeriksa kewenangan menyatakan berhak. 4) Bila tidak berhak, alasannya dijelaskan. 5) **Tombol terkunci setelah ditekan** |
| **Verification** | `AT-RM-40` |
| **Risk/blocker** | **Addendum tidak dapat diubah maupun dihapus.** Tekan ganda menghasilkan dua koreksi kembar yang menempel selamanya pada rekam medis. Pencegahannya hanya ada di sini |
| **DoD** | Lima acceptance criteria terbukti; percobaan tekan ganda tidak menghasilkan addendum kembar |

---

## 6. Milestone F3 — Tinjauan dan master

### `FE-05` — Layar tinjauan akses

| Field | Isi |
|---|---|
| **Task ID** | `FE-05` |
| **Status** | **`SELESAI`** 28 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Unit rekam medis dapat memeriksa akses yang perlu ditinjau, sehingga jejak akses berguna alih-alih hanya menumpuk |
| **Trace** | `RM-DEC-005` |
| **Reuse** | Pola daftar dengan penyaring yang sudah ada |
| **Scope** | `src/app/health-services/medical-record-management/access-review/page.jsx` |
| **Dependency** | `FE-00`; `BE-12` |
| **Acceptance criteria** | 1) Hanya baris bertanda perlu ditinjau yang muncul pada antrean. 2) Nama pengakses, pasien, waktu, keperluan, dan alasan terlihat. 3) Menandai sudah ditinjau memerlukan catatan tinjauan |
| **Verification** | `AT-RM-29` |
| **Risk/blocker** | **Perhatian privasi:** layar ini memuat `AccessReason` yang bertanda sensitif. Hak aksesnya harus lebih sempit daripada hak baca rekam medis |
| **DoD** | Tiga acceptance criteria terbukti; batasan hak akses terpasang |

### `FE-06` — Master keperluan akses

| Field | Isi |
|---|---|
| **Task ID** | `FE-06` |
| **Status** | **`SELESAI`** 31 Agustus 2026 — dibuka `BE-20` (controller dan keenam endpoint); lihat tabel ringkasan milestone di atas. Dirapikan 3 Desember 2026; catatan semula (27 Agustus 2026): **`TERTAHAN BACKEND`** — Bukan `SIAP`. Keenam endpoint master keperluan akses **belum ada**: `BE-09` menyelesaikan tabel `MstMedicalRecordAccessPurpose.cs` dan konfigurasi EF-nya, **bukan** controller-nya. Tidak ada `MedicalRecordAccessPurposeController` di seluruh source backend |
| **Outcome** | Unit rekam medis dapat mengubah daftar keperluan akses sendiri, tanpa meminta perubahan kode |
| **Trace** | Arsitektur backend bagian 9; arsitektur frontend bagian 11.5; `RM-FE-016` |
| **Reuse** | Pola layar master data pada `src/components/view/health-services/master-data/`. **Tidak perlu pola baru** |
| **Scope** | Layar master pada rute `/health-services/master-data/medical-record-access-purposes`, mengikuti pola yang sudah ada. Kolom yang ditampilkan pada arsitektur frontend bagian 11.5 |
| **Dependency** | `FE-00`; **task backend baru** yang membuat `MedicalRecordAccessPurposeController` dengan enam endpoint pada api-contract bagian 7. Task itu belum ada di backend-roadmap |
| **Acceptance criteria** | 1) Tambah, ubah, dan aktifkan atau nonaktifkan berjalan. 2) Penanda `IsFreeTextRequired` dan `RequiresReview` dapat diatur, dan keterangan bahwa keduanya menentukan perilaku layar lain terlihat |
| **Verification** | Uji rute dapat dicapai; pemeriksaan manual |
| **Risk/blocker** | **Bukan risiko rendah seperti tertulis pada revisi 1.** Selama layar ini tidak ada, master keperluan akses hanya dapat diisi lewat seeder atau SQL langsung — dan selama master itu kosong, **pembukaan berkas pasien di luar rawatan selalu ditolak**. Layar ini bukan pelengkap; ia pintu yang membuat `FE-01` dan `FE-02` berguna |
| **DoD** | Layar berjalan mengikuti pola master data yang ada; unit rekam medis dapat mengisi master tanpa bantuan developer |

---

## 7. Milestone F4 — Navigasi dan kelengkapan

### `FE-07` — Menu dan rute

| Field | Isi |
|---|---|
| **Task ID** | `FE-07` |
| **Status** | **`SELESAI`** 31 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Petugas dapat mencapai layar rekam medis dari menu |
| **Trace** | `RM-CAP-008`; `RM-FE-004`, `RM-FE-013`, `RM-FE-016`; arsitektur frontend bagian 10 |
| **Reuse** | `src/utils/menu-sidebar/menu-items.jsx`. Kedalaman tiga tingkat sudah didukung — `subItems` sudah terdaftar pada `NESTED_MENU_KEYS`. **Tidak ada perubahan komponen sidebar yang diperlukan** |
| **Scope** | Penambahan entri menu sesuai arsitektur frontend bagian 10.2: satu menu induk `Rekam Medis` berisi tiga entri, ditambah satu entri pada `healthServicesMasterData` yang sudah ada |
| **Dependency** | `FE-01` |
| **Acceptance criteria** | 1) Empat entri menu pada arsitektur frontend bagian 10.3 dapat dicapai. 2) **Dihapus pada revisi 2** — "menu hanya muncul bagi peran yang berhak" tidak dapat dibuktikan pada rilis pertama; penyaringan menu per izin belum ada di frontend dan penegakannya ditunda (arsitektur frontend bagian 10.5). Isi tetap ditahan `403`. **Menambal dengan pencocokan nama peran dilarang.** 3) Seluruh berkas `page.jsx` baru lulus uji asap rute |
| **Verification** | `tests/e2e/route-smoke.spec.mjs` |
| **Risk/blocker** | Dua catatan. Pertama: kunci `menuLaboratorium` dan sejenisnya pada `left-sidebar-menu-handle.jsx:3-34` **bukan** definisi menu, melainkan daftar nama kelompok menu bersarang. Menu sesungguhnya ada di `menu-items.jsx`. Kedua: **tidak ada langkah pendaftaran rute** — `route-smoke.spec.mjs:11-54` menelusuri `src/app` sendiri. Membuat berkas halamannya sudah cukup |
| **DoD** | Menu dan rute berjalan; uji asap rute lulus. `RM-FE-013` tercatat sebagai utang terbuka, bukan butir selesai — **ditegakkan 7 Desember 2026** (catatan pada ringkasan status di atas) |

### `FE-08` — Penanganan keadaan tidak biasa

| Field | Isi |
|---|---|
| **Task ID** | `FE-08` |
| **Status** | **`SELESAI`** 31 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Pengguna mendapat penjelasan yang dapat dipahami ketika terjadi gangguan, bukan pesan galat teknis |
| **Trace** | Arsitektur frontend bagian 4; `RM-FE-012` |
| **Reuse** | Pola penanganan galat yang sudah ada |
| **Scope** | Seluruh layar rekam medis |
| **Dependency** | `FE-01` sampai `FE-06` |
| **Acceptance criteria** | 1) Keadaan memuat ditampilkan per bagian, bukan menutup seluruh layar. 2) "Belum ada riwayat" dibedakan dari "penyaringan tidak menemukan apa pun". 3) Gagal sebagian **ditandai jelas**, tidak disembunyikan. 4) `503` ditampilkan sebagai pesan yang dapat dipahami. 5) `PrivateNote` **tidak** disimpan sementara di sisi klien |
| **Verification** | Pemeriksaan manual tiap keadaan; pemeriksaan penyimpanan peramban untuk nomor 5 |
| **Risk/blocker** | Aturan nomor 3 adalah yang paling penting di seluruh roadmap frontend. Riwayat tidak lengkap yang tampil tanpa peringatan dapat menjadi dasar keputusan klinis yang keliru |
| **DoD** | Lima acceptance criteria terbukti |

---

## 8. Milestone F5 — Kesiapan

### `FE-09` — Uji antarmuka dan kesiapan

| Field | Isi |
|---|---|
| **Task ID** | `FE-09` |
| **Status** | **`SELESAI`** 31 Agustus 2026 — lihat tabel ringkasan milestone di atas; baris ini dirapikan 3 Desember 2026 (semula `SIAP`, ditulis saat gerbang kontrak dibuka 27 Agustus 2026) |
| **Outcome** | Empat aturan antarmuka yang berasal dari keputusan keamanan dan klinis terbukti berjalan, bukan hanya dinyatakan |
| **Trace** | `AT-RM-39` sampai `AT-RM-42` |
| **Reuse** | `tests/e2e/` yang sudah ada |
| **Scope** | Berkas uji antarmuka baru |
| **Dependency** | `FE-01` sampai `FE-08` |
| **Acceptance criteria** | Empat uji `AT-RM-39` sampai `AT-RM-42` ada dan lulus |
| **Verification** | Keluaran perintah uji |
| **Risk/blocker** | Repository hanya punya 4 berkas uji, tidak satu pun menyentuh alur klinis. Belum ada padanan yang bisa dicontoh untuk pengujian alur seperti ini |
| **DoD** | Empat uji ada dan lulus |

---

## 9. Ruang `DEV_DISCRETION` dan invariant yang tetap mengikat

**Berubah pada revisi 2.** Brief UI sudah ada — arsitektur frontend bagian 10 dan 11, disahkan
pemilik frontend 27 Agustus 2026. Ruang bebas menyusut dari empat butir menjadi tiga:

| Butir | Ruang bebas yang tersisa |
|---|---|
| `RM-FE-005` | Warna, jarak, tipografi, ikon, dan pemilihan komponen tabel. **Penempatan wilayah layar sudah ditetapkan** pada arsitektur frontend bagian 11 |
| `RM-FE-011` | Cara memuat bertahap: gulir tanpa batas, tombol muat lagi, atau halaman |
| `RM-FE-012` | Bentuk penanda dokumen gagal dimuat sebagian |

Tiga belas butir berikut **tidak** boleh diputuskan developer:

| Butir | Yang mengikat | Asal |
|---|---|---|
| `RM-FE-001` | Penanda status keutuhan wajib terlihat | Keputusan klinis |
| `RM-FE-002` | Addendum wajib menempel pada dokumen induknya | Keputusan klinis |
| `RM-FE-003` | Isian keperluan wajib mendahului tampilnya isi, termasuk mendahului permintaan ke server | Keputusan privasi |
| `RM-FE-006` | Keterangan bahwa label kerahasiaan belum membatasi akses | Keputusan privasi |
| `RM-FE-007` | `PrivateNote` tidak tampil pada tampilan rutin | Keputusan privasi |
| `RM-FE-008` | Dua status harus dapat dibedakan pembaca | Keputusan klinis |
| `RM-FE-009` | Keterangan bahwa baru CPPT yang tunduk aturan keutuhan | Invariant cakupan |
| `RM-FE-010` | Tombol yang tidak berhak ditekan tidak ditampilkan | Invariant |
| `RM-FE-004` | Susunan menu dan rute sesuai arsitektur frontend bagian 10.2 dan 10.3 | Brief UI, revisi 2 |
| `RM-FE-013` | Menu `Tinjauan Akses` hanya bagi pemegang `MedicalRecordAccessLog : Read`. **Ditegakkan 7 Desember 2026** lewat `requiredPermission` (semula ditunda); menambal dengan pencocokan nama peran dilarang | Brief UI, revisi 2 |
| `RM-FE-014` | Berkas dicapai lewat pencarian pasien, bukan daftar seluruh pasien | Brief UI, revisi 2 |
| `RM-FE-015` | Isi dokumen, addendum, dan `PrivateNote` dibuka dari panel detail | Brief UI, revisi 2 |
| `RM-FE-016` | Master keperluan akses di bawah menu `Master Data` yang sudah ada | Brief UI, revisi 2 |

Invariant yang berlaku pada seluruh ruang `DEV_DISCRETION`: apa pun bentuk visual yang dipilih,
**tidak boleh** menyembunyikan keberadaan penanda status, penanda gagal sebagian, maupun
keterangan cakupan. Kebebasan berlaku pada bentuknya, bukan pada ada atau tidaknya.

---

## 10. Yang sengaja tidak masuk roadmap ini

| Yang tidak dikerjakan | Alasan |
|---|---|
| Layar kelengkapan berkas, koding, resume medis, peminjaman | Cakupan 4 sampai 8, rilis berikutnya |
| Layar penetapan penulis berhalangan | **Ditunda 27 Agustus 2026** oleh pemilik frontend. Ketiga endpointnya masih `Rencana`, sehingga tidak ada yang tertahan. Akibatnya `UnitHeadGrant` hanya dapat dibuat lewat API langsung; `InactiveAccount` tidak terpengaruh. Arsitektur frontend bagian 10.6 |
| Penyaringan menu per izin | **Ditunda 27 Agustus 2026.** Mekanismenya belum ada di frontend dan perbaikannya menyentuh seluruh aplikasi, sehingga menjadi task tersendiri di luar roadmap modul ini. Arsitektur frontend bagian 10.5 |
| Portal pasien untuk melihat rekam medisnya sendiri | Di luar scope. `SelfServices` tidak memuat kemampuan klinis apa pun |
| Penyuntingan catatan klinis dari layar rekam medis | Melanggar `RM-DEC-001` |
| Pengunduhan seluruh riwayat sebagai satu berkas | Menciptakan salinan rekam medis di luar sistem tanpa jejak. Perlu keputusan pelepasan informasi lebih dulu |


---

# Roadmap revision 2 — Amandemen frontend

```yaml
module_id: RM-BP-001
blueprint_revision: 4
roadmap_revision: 2
approved_by: [Yoga Aji Pratama]
approved_at: 2026-10-28          # RM-DEC-062
frontend_architecture: 03-frontend-architecture.md bagian "Amandemen revision 4"
contract_versions:
  api: 0.2.0 (approved, hash di blueprint-manifest.md "Revision 4 — approved")
source_commits:
  backend: 363de34f
  frontend: f0a3b07b8
```

**Gerbang paralel terbuka.** Kontrak API `0.2.0` sudah disahkan dan hash-nya tercatat, sehingga
task frontend boleh dikerjakan paralel dengan backend memakai API tiruan. Penyelesaian akhir
setiap task tetap menunggu endpoint backend yang dipakainya, dan diuji ulang terhadap backend nyata.
Mengubah bentuk kontrak membuat versi baru dan membatalkan gerbang ini.

| Task | Gelombang | Epic | Ringkas | Endpoint backend | Status |
|---|---|---|---|---|---|
| `FE-10` | `MVP-0`–`MVP-2` | `RM-01`, `RM-02`, `RM-06` | Linimasa: jenis baru, penanda, `unavailableKinds`, pemberitahuan cakupan | `BE-21`, `BE-26` | **`SELESAI`** 2 November 2026 — diuji terhadap backend nyata; Laporan `task/report/frontend/FE-10.md` |
| `FE-11` | `MVP-0` | `RM-04` | Baris ringkasan berkala dan rinciannya | `BE-22` | **`SELESAI`** 2 November 2026 — diuji terhadap backend nyata; laporan `task/report/frontend/FE-11.md` |
| `FE-12` | `MVP-5` | `RM-09` | Aksi "Sahkan isi catatan" | `BE-38` | **`SELESAI`** 2 November 2026 — layar berkas; diuji terhadap backend nyata tanpa menulis; laporan `task/report/frontend/FE-12.md`. Layar "Catatan Saya" tidak termasuk (`RM-DEC-077`) |
| `FE-13` | `MVP-5` | `RM-07` | Layar Profil Dokumen Wajib + menu | `BE-37` | **`SELESAI`** 2 November 2026 — diuji terhadap backend nyata tanpa menyimpan (`VAL-RM-A04`–`A07` dan UAT-14 terbukti); laporan `task/report/frontend/FE-13.md`. UAT-13 penuh menunggu `FE-14` |
| `FE-14` | `MVP-6` | `RM-08` | Daftar kerja Kelengkapan Berkas + menu | `BE-39` | **`SELESAI`** 2 November 2026 — kriteria 1–5 terbukti; diuji terhadap backend nyata tanpa menyimpan penilaian (UAT-16 terbukti); laporan `task/report/frontend/FE-14.md`. UAT-15 dan UAT-17 menunggu kunjungan tutup klinis sesudah rilis di devYoga |
| `FE-15` | `MVP-6` | — | Uji antarmuka amandemen dan kesiapan | Seluruh di atas | **`SELESAI`** 2 November 2026 — 7 dari 19 UAT lulus terhadap backend nyata; 12 dicatat terbuka beserta sebab dan bukti pengganti (keputusan pemilik modul: data uji dibuat di sesi UAT terpisah); laporan kesiapan `testing/uat-amandemen-0.2.0.md`, laporan task `task/report/frontend/FE-15.md` |

**Keadaan backend 2 November 2026: seluruh endpoint yang dipakai `FE-10`–`FE-14` sudah tersedia** —
`BE-21`–`BE-41` `SELESAI`, termasuk pembaca seluruh modul sumber (`BE-23`, `BE-24`, `BE-29`–`BE-36`).
Penyelesaian akhir task frontend kini dapat diuji ulang terhadap backend nyata. Dua hal yang perlu
diketahui layar: (1) `unavailableKinds` baru ikut terkirim pada selubung `/timeline` sejak `BE-41`;
(2) keterbatasan yang wajib tampil di layar dirinci `catatan-rilis.md` bagian A7 (label "Dapat
berubah" untuk Gizi, golongan darah tanpa kunjungan, keterangan keberlakuan golongan darah). Status
keenam task frontend tidak diubah di sini.

## `FE-10` — Linimasa lintas modul

| Field | Isi |
|---|---|
| **Task ID** | `FE-10` |
| **Outcome** | Dokter membaca berkas lintas modul dan dapat membedakan susulan, pernah diralat, dapat berubah, belum tersedia, dan gangguan |
| **Trace** | `RM-DEC-042`–`044`, `058`, `059`; `RM-FE-017`, `020`–`022`, `025`; `RM-CAP-041` |
| **Kontrak** | API `0.2.0` A1 |
| **Reuse** | `medical-record-timeline-list.jsx`, `medical-record-completeness-alert.jsx`, `medical-record-scope-notices.jsx`, `use-medical-record-timeline.js` |
| **Scope** | Label jenis dari `documentKindName` backend; penanda tiga jenis; keterangan per `unavailableKinds`; teks pemberitahuan cakupan mengikuti jenis yang ditegakkan |
| **Dependency** | Kontrak `0.2.0`; selesai akhir: `BE-21`, `BE-26` |
| **Acceptance criteria** | 1) "Belum tersedia" dapat dibedakan dari "tidak ada dokumen". 2) Tiga penanda dapat dibedakan satu sama lain dan dari status keutuhan (`RM-FE-008`). 3) Pemberitahuan tidak lagi berbunyi "hanya CPPT" |
| **Verification** | `node --import ./tests/helpers/register.mjs --test tests/unit/` untuk util penanda; E2E dengan API tiruan |
| **DEV_DISCRETION** | Bentuk visual penanda (`RM-FE-025`) |
| **DoD** | Kriteria terbukti; diuji ulang terhadap backend nyata |

## `FE-11` — Ringkasan berkala

| Field | Isi |
|---|---|
| **Task ID** | `FE-11` |
| **Outcome** | Satu baris per jenis per hari yang dapat dibuka rinciannya |
| **Trace** | `RM-DEC-052`; `RM-FE-026` |
| **Kontrak** | A1 `periodicSummary`, `GET /{patientId}/periodic-observations` |
| **Scope** | Baris ringkasan pada linimasa; rincian per hari; keadaan memuat/galat untuk rincian |
| **Dependency** | Selesai akhir: `BE-22` |
| **Acceptance criteria** | 1) Jumlah pada baris sama dengan jumlah rincian. 2) Galat rincian tidak menutup linimasa |
| **Verification** | Uji unit util; E2E API tiruan |
| **DEV_DISCRETION** | Baris dapat dibuka, modal, atau panel (`RM-FE-026`) |
| **DoD** | Kriteria terbukti |

## `FE-12` — Aksi pengesahan catatan

| Field | Isi |
|---|---|
| **Task ID** | `FE-12` |
| **Outcome** | Penulis mengesahkan catatan `LockedUnsigned` dari layar berkas atau "Catatan Saya Belum Ditandatangani" |
| **Trace** | `RM-DEC-049`; `VAL-RM-A01`–`A03` |
| **Kontrak** | A4 (`purpose = Attestation`) |
| **Reuse** | `medical-record-addendum-actions.jsx`, `clinical-note-addendum.service.js`, endpoint `/authority` |
| **Scope** | Tombol hanya untuk `LockedUnsigned` yang belum disahkan; kunci kirim ganda; pesan `409` apa adanya |
| **Dependency** | Selesai akhir: `BE-38` |
| **Acceptance criteria** | 1) Tombol tidak digambar untuk catatan `Signed`. 2) Klik ganda menghasilkan satu permintaan. 3) Sesudah berhasil, status catatan tetap tampil "terkunci tanpa tanda tangan" dengan keterangan sudah disahkan |
| **Verification** | E2E API tiruan; UAT-18, UAT-19 |
| **DoD** | Kriteria terbukti |

## `FE-13` — Profil Dokumen Wajib

| Field | Isi |
|---|---|
| **Task ID** | `FE-13` |
| **Outcome** | Pengelola master mengubah daftar dokumen wajib tanpa rilis program |
| **Trace** | `RM-DEC-045`, `047`, `060`; `RM-FE-029` |
| **Kontrak** | A3 |
| **Reuse** | Pola layar Keperluan Akses Rekam Medis (`FE-06`) |
| **Scope** | `src/app/health-services/master-data/medical-record-completeness-profiles/` dan komponennya; menu di Master Data → Pasien & Rekam Medis |
| **Dependency** | Selesai akhir: `BE-37` |
| **Acceptance criteria** | 1) Profil tanpa butir dapat disimpan (unit Laboratorium/Radiologi). 2) Pesan `VAL-RM-A04`–`A07` tampil apa adanya. 3) Tidak ada tombol hapus — hanya nonaktif |
| **Verification** | E2E API tiruan; UAT-13, UAT-14 |
| **DEV_DISCRETION** | Bentuk form (`RM-FE-029`) |
| **DoD** | Kriteria terbukti |

## `FE-14` — Daftar kerja Kelengkapan Berkas

| Field | Isi |
|---|---|
| **Task ID** | `FE-14` |
| **Outcome** | Petugas rekam medis melihat kunjungan belum lengkap, seluruh kekurangannya, dan penulis yang perlu dihubungi |
| **Trace** | `RM-DEC-046`, `048`; `RM-FE-023`, `024`, `027`, `028`; `VAL-RM-A08`, `A09` |
| **Kontrak** | A2 |
| **Scope** | `src/app/health-services/medical-record-management/completeness/` dan komponennya; menu di grup Rekam Medis; saringan; rincian; tombol nilai ulang; `Undetermined` tampil sebagai keadaan sendiri; `evaluatedAt` selalu terlihat |
| **Dependency** | Selesai akhir: `BE-39` |
| **Acceptance criteria** | 1) Kolom minimum `RM-FE-027` ada. 2) Seluruh kekurangan terlihat. 3) Membuka rincian memanggil `evaluate` lebih dulu. 4) Daftar kerja tidak menampilkan isi dokumen. 5) Tombol nilai ulang tidak digambar tanpa `Evaluate` |
| **Verification** | E2E API tiruan; UAT-15, UAT-16, UAT-17 |
| **DEV_DISCRETION** | Urutan kolom, bentuk rincian (`RM-FE-027`, `028`) |
| **DoD** | Kriteria terbukti |

## `FE-15` — Uji antarmuka dan kesiapan amandemen

| Field | Isi |
|---|---|
| **Task ID** | `FE-15` |
| **Outcome** | Bukti UAT-01 sampai UAT-19 pada backend nyata |
| **Dependency** | `FE-10`–`FE-14` dan task backend pasangannya |
| **Acceptance criteria** | Setiap UAT bertanda lulus atau dicatat terbuka beserta sebabnya (mis. sumber tertahan persetujuan modul) |
| **Verification** | E2E standalone; laporan UAT |
| **DoD** | Laporan kesiapan masuk `testing/` |


---

# Roadmap revision 3 — Amandemen frontend: Optik dan Rehab Medik

```yaml
module_id: RM-BP-001
blueprint_revision: 5
roadmap_revision: 3
status: APPROVED_INPUTS
owners:
  frontend_authority: Yoga Aji Pratama
  security_privacy: Yoga Aji Pratama
  product_domain: Yoga Aji Pratama
approved_by: [Yoga Aji Pratama]
approved_at: 2026-11-10        # RM-DEC-088
input_revisions:
  interview_decisions: 16
  frontend_architecture: 5 (bagian "Amandemen revision 5", F5.1–F5.4)
contract_versions:
  api: 0.3.0 (approved, hash terkunci di blueprint-manifest.md)
source_commits:
  backend: c7686f07
  frontend: 3397211dd (branch YogaV2)
```

Kontrak `0.3.0` sudah disahkan dan hash-nya terkunci, sehingga `FE-16` dan `FE-17` **boleh
dikerjakan paralel** dengan backend memakai API tiruan; penyelesaian akhirnya menunggu task
backend pasangannya. Tidak ada menu atau route baru. Linimasa tidak diubah (`RM-CAP-077`).

| Task | Gelombang | Ringkas | Pasangan backend | Status |
|---|---|---|---|---|
| `FE-16` | `MVP-7` | Aksi addendum mengikuti `isCorrectionAllowed` | `BE-43` | **`SELESAI`** 10 November 2026 — unit dan E2E API tiruan lulus; laporan `task/report/frontend/FE-16.md` |
| `FE-17` | `MVP-7` | Jenis poli di layar Profil Dokumen Wajib | `BE-42` | **`SELESAI`** 10 November 2026 — unit dan E2E API tiruan lulus; laporan `task/report/frontend/FE-17.md` |
| `FE-18` | `MVP-7`/`8` | Uji antarmuka amandemen `0.3.0` | `BE-42`–`BE-45` | **`SELESAI`** 10 November 2026 (`RM-DEC-096`, pola `FE-15`) — `UAT-22` lulus nyata; `UAT-20`, `21`, `23` terbuka dan terlacak (master Optik/Rehab belum siap); laporan `task/report/frontend/FE-18.md`, `testing/uat-amandemen-0.3.0.md` |

## `FE-16` — Aksi addendum untuk dokumen Optik

| Field | Isi |
|---|---|
| **Task ID** | `FE-16` |
| **Outcome** | Pengguna tidak ditawari koreksi yang pasti ditolak; dokumen Optik `LockedUnsigned` tetap dapat disahkan |
| **Trace** | `RM-DEC-084`; `RM-FE-030`, `RM-FE-031`; `FR-RM-085` |
| **Kontrak** | API `0.3.0` B3 (`isCorrectionAllowed`, `VAL-RM-B01`) |
| **Reuse** | `medical-record-addendum-actions.jsx`, `readAddendumAuthority`, `isAttestationApplicable` |
| **Scope** | `src/components/view/health-services/medical-record-management/medical-records/medical-record-addendum-actions.jsx`; `src/utils/health-services/medical-record-management/medical-record-addendum-utils.js` |
| **Dependency** | Selesai akhir: `BE-43` |
| **Acceptance criteria** | 1) `isCorrectionAllowed === false` → tombol koreksi tidak digambar, `explanation` tampil. 2) Field tidak ada → diperlakukan `true`. 3) Dokumen Optik `LockedUnsigned` → hanya "Sahkan isi catatan". 4) `400` dari server tampil apa adanya, isian form tidak hilang |
| **Verification** | Uji unit util (`node --import ./tests/helpers/register.mjs --test tests/unit/`); E2E API tiruan; `UAT-21` |
| **DEV_DISCRETION** | Letak dan gaya keterangan arahan |
| **DoD** | Kriteria terbukti; laporan `task/report/frontend/FE-16.md` |

## `FE-17` — Jenis poli pada Profil Dokumen Wajib

| Field | Isi |
|---|---|
| **Task ID** | `FE-17` |
| **Outcome** | Pengelola master dapat membuat profil khusus poli, misalnya poli Rehabilitasi Medik |
| **Trace** | `RM-DEC-085`; `RM-FE-032`; `FR-RM-090` |
| **Kontrak** | API `0.3.0` B2; `VAL-RM-B02`–`B04` |
| **Reuse** | Layar `FE-13` |
| **Scope** | `src/components/view/health-services/master-data/medical-record-completeness-profiles/medical-record-completeness-profile-view.jsx`; `src/lib/services/health-services/master-data/medical-record-completeness-profile.service.js`; `src/utils/health-services/medical-record-management/medical-record-completeness-profile-utils.js` |
| **Dependency** | Selesai akhir: `BE-42` |
| **Acceptance criteria** | 1) Pilihan jenis poli dari `clinicTypeOptions`, kosong = "Semua poli". 2) Kondisi selain "Tanpa kondisi" → jenis poli dikunci dan dikosongkan. 3) Kolom dan saringan jenis poli pada daftar. 4) `400`/`409` tampil apa adanya. 5) Kriteria 17 tampil dari `/criteria/options` tanpa kode tambahan |
| **Verification** | Uji unit util; E2E API tiruan; `UAT-22` |
| **DEV_DISCRETION** | Letak field, lebar kolom, bentuk saringan |
| **DoD** | Kriteria terbukti; laporan `task/report/frontend/FE-17.md` |

## `FE-18` — Uji antarmuka amandemen `0.3.0`

| Field | Isi |
|---|---|
| **Task ID** | `FE-18` |
| **Outcome** | Bukti layar nyata untuk dokumen Optik/Rehab di berkas, aksi addendum, profil berpoli, dan daftar kerja |
| **Trace** | `RM-DEC-078`–`088`; `RM-UN-R4-02` |
| **Kontrak** | API `0.3.0` |
| **Scope** | `UAT-20`–`23` terhadap backend nyata (devYoga). Laporan kesiapan `testing/uat-amandemen-0.3.0.md` |
| **Dependency** | `BE-42`, `BE-43`, `FE-16`, `FE-17`; `UAT-23` juga `BE-45` dan poli rehab di master (`RM-UN-R4-01`); data uji Optik dan Rehab final |
| **Acceptance criteria** | Setiap UAT lulus, atau dicatat terbuka beserta sebab dan bukti pengganti |
| **Verification** | Uji visual lewat dev 3000; Playwright `--output` ke scratchpad |
| **DoD** | Laporan kesiapan ditulis |

---

# Roadmap revision 4 — Amandemen frontend: rencana kontrol di berkas

```yaml
module_id: RM-BP-001
blueprint_revision: 6
roadmap_revision: 4
status: APPROVED_INPUTS
owners:
  frontend_authority: Yoga Aji Pratama
  security_privacy: Yoga Aji Pratama
  product_domain: Yoga Aji Pratama
approved_by: [Yoga Aji Pratama]
approved_at: 2026-11-11        # RM-DEC-108
input_revisions:
  interview_decisions: 21
  frontend_architecture: 6 (bagian "Amandemen revision 6", F6.1–F6.4)
contract_versions:
  api: 0.4.0 (approved, hash terkunci di blueprint-manifest.md)
source_commits:
  backend: 46a57def
  frontend: 75b97ecad (branch YogaV2)
```

Revision 6 **tidak** menambah layar, menu, route, service, maupun state Redux di modul rekam medis
(F6.1). Indikator dipakai HR lewat API; layar pemakainya milik modul HR. Satu-satunya pekerjaan
frontend adalah memastikan bagian "Rencana kontrol" tampil lewat panel yang sudah ada.

| Task | Gelombang | Ringkas | Pasangan backend | Status |
|---|---|---|---|---|
| `FE-19` | `MVP-9` | Penjaga dan uji tampilan "Rencana kontrol" | `BE-47` | **`SELESAI`** 11 November 2026 — 3 uji unit + 2 E2E API tiruan lulus; `UAT-24` data nyata terbuka dan terlacak (devYoga tanpa ringkasan pulang); laporan `task/report/frontend/FE-19.md` |

## `FE-19` — Rencana kontrol tampil di berkas

| Field | Isi |
|---|---|
| **Task ID** | `FE-19` |
| **Outcome** | Bagian baru dari backend tampil di detail ringkasan pulang tanpa perubahan layar, dan tidak hilang bila kelak panel diubah |
| **Trace** | `RM-DEC-104`; `RM-FE-033`; `FR-RM-097` |
| **Kontrak** | API `0.4.0` C2 |
| **Reuse** | `medical-record-document-panel.jsx` (`:113`, `:194-199`), `getMedicalRecordField` |
| **Scope** | **Tanpa perubahan kode layar** bila panel memang menggambar seluruh `sections` apa adanya. Uji unit baru yang memastikan label yang tidak dikenal (misalnya "Rencana kontrol") tetap tergambar; bila logika itu berada di komponen, bukan util, uji ditulis pada lapisan yang dapat diuji project. `UAT-24` di devYoga |
| **Dependency** | Uji unit: — . `UAT-24`: `BE-47` dan data uji ringkasan pulang berencana kontrol |
| **Acceptance criteria** | 1) Panel menggambar seluruh `sections` dari server tanpa daftar label tetap. 2) `UAT-24`: bagian "Rencana kontrol" tampil berisi teks dari server. 3) Ringkasan tanpa rencana kontrol tidak menampilkan bagian kosong |
| **Verification** | `node --import ./tests/helpers/register.mjs --test tests/unit/`; `UAT-24` lewat dev 3000 (data asli; CORS) dengan Playwright `--output` ke scratchpad |
| **DEV_DISCRETION** | Tidak ada — tampilan mengikuti panel yang ada |
| **DoD** | Kriteria terbukti; laporan `task/report/frontend/FE-19.md` |
