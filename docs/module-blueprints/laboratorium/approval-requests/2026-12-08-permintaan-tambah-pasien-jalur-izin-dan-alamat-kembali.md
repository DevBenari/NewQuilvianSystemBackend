# `LAB-REQ-026` — Permintaan persetujuan: halaman Tambah Pasien menyimpan lewat jalur ber-izin dan kembali membawa ID pasien baru

| Field | Nilai |
| --- | --- |
| Request ID | `LAB-REQ-026` |
| Koordinasi | `LAB-COORD-024` butir 1 dan butir 2 |
| Tanggal | 2026-12-08 |
| Diajukan oleh | Yoga Aji Pratama, pemilik modul Laboratorium |
| Ditujukan kepada | Pemegang modul **Manajemen Pasien** (`patient-management`). Registry modul belum mencatat pemegangnya, jadi permintaan ini diteruskan lewat **Rivenjxv** untuk diarahkan ke orang yang tepat |
| Sifat | **Permintaan persetujuan** atas perubahan kecil di halaman milik Manajemen Pasien. Laboratorium **tidak** mengubah berkas Manajemen Pasien tanpa persetujuan ini |
| Status | `menunggu persetujuan` |
| Yang diminta | Dua butir, masing-masing boleh disetujui atau ditolak terpisah (bagian 6) |
| Rujukan Laboratorium | `LAB-DEC-299`..`LAB-DEC-309`, `BR-158` (decision log revision 149); kontrak `LAB-INT-v1` `r7` bagian 11 (`INT-11`) dan `LAB-PERM-v1` revision 20 — `approved` 2026-12-08; task `FE-EXT-01`, `FE-EXT-02` (`roadmap/frontend-roadmap.md` *Gelombang `MVP-18`*) |
| Source yang diperiksa | Backend `1a112875` (branch `yoga`), frontend `583d7e3a1` (branch `YogaV2`) |

---

## 1. Ringkasnya

Laboratorium menambah tombol **Daftarkan Pasien Baru** di layar Penerimaan Sampling/Specimen. Tombol itu muncul bila
petugas mencari pasien dan tidak menemukannya. Tombol membuka halaman **Tambah Pasien milik Manajemen Pasien** dengan
nama, NIK, dan tanggal lahir yang sudah diketik petugas. Laboratorium tidak membuat formulir pasien sendiri dan tidak
menyimpan pasien sendiri.

Supaya alur itu berjalan, Laboratorium meminta dua perubahan kecil di halaman Tambah Pasien:

| Butir | Permintaan singkat | Ukuran perubahan |
| --- | --- | --- |
| **1** | Saat dipakai staf, Simpan memanggil jalur `…/patients/admin` yang memeriksa izin `Patient : Create`, bukan jalur kiosk | Satu baris alamat endpoint di `createPatient` |
| **2** | Sesudah Simpan, bila halaman dibuka dari modul lain (ada `returnTo`), alamat kembali ditambah `patientId` dan `medicalRecordNumber` pasien baru | Beberapa baris di `handleSubmit` editor pasien |

Nol perubahan backend, nol perubahan formulir, nol perubahan tampilan.

---

## 2. Butir 1 — Simpan lewat jalur yang memeriksa `Patient : Create`

### Keadaan hari ini

Halaman Tambah Pasien menyimpan lewat jalur kiosk:

#### Health Services / Patient Management / Master Data / Patient

| Method | Path | Dipakai | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/health-services/patient-management/master-data/patients` | Tambah Pasien hari ini (`master-data-patient-slice.jsx#createPatient`) | Kebijakan `KioskRead` — hanya SuperAdmin, Administrator, Kiosk, atau pemegang klaim kiosk |
| `POST` | `/api/v1/health-services/patient-management/master-data/patients/admin` | Pendaftaran IGD (`emergency-registration.service.js`) dan Rawat Inap (`inpatient-admission-patient.service.js`) | `[AccessPermission("Patient", "Create")]` |

Kedua jalur memakai penangan yang sama: `CreatePatientForAdmin` hanya meneruskan ke `CreatePatient`. Isi permintaan
(`CreatePatientRequest`) dan jawabannya (`PatientCreateResponse`) **persis sama**.

**Akibatnya hari ini:** petugas staf yang sudah diberi `Patient : Create` lewat Role Access tetap ditolak `403` saat
menekan Simpan di Tambah Pasien. Izin yang ia pegang tidak pernah diperiksa di jalur kiosk.

Contoh: Gilang (Analis Laboratorium) diberi `Patient : Create`. Ia membuka Tambah Pasien, mengisi data Rina Kartika,
menekan Simpan → `403`, karena Gilang bukan Administrator maupun Kiosk.

### Yang diminta

`createPatient` di `src/lib/state/slice/health-services/patient-management/master-data/master-data-patient-slice.jsx`
mengirim ke `${PATIENT_ENDPOINT}/admin`, sama seperti IGD dan Rawat Inap. Formulir, validasi, dan jawaban tidak berubah.

### Dampak yang perlu diketahui pemegang Manajemen Pasien

| Siapa | Sebelum | Sesudah |
| --- | --- | --- |
| Staf pemegang `Patient : Create` (mis. petugas pendaftaran, analis Lab yang diberi izin) | Ditolak `403` | **Bisa menyimpan** |
| Staf tanpa `Patient : Create` | Ditolak `403` | Tetap ditolak `403` |
| SuperAdmin | Bisa | Tetap bisa (pemeriksa izin meloloskan SuperAdmin) |
| **Administrator** | Bisa, lewat pengecualian kebijakan kiosk | **Butuh `Patient : Create` pada jabatannya.** Pemeriksa izin tidak memberi pengecualian peran Administrator (`AccessPermissionService.cs#HasAccessAsync`). Sebelum perubahan dipasang, jabatan Administrator yang memang menambah pasien perlu diberi izin ini lewat Role Access |
| Check-in dan walk-in MCU (`use-mcu-check-in.jsx`, `use-mcu-walk-in.jsx` — halaman Tambah Pasien yang sama) | Petugas MCU non-admin ditolak `403` | Petugas MCU pemegang `Patient : Create` bisa menyimpan. Alamat kembali MCU tidak berubah |
| Pendaftaran pasien lewat kiosk | Memakai `POST …/patients/kiosk` | **Tidak berubah** — jalur kiosk tidak disentuh |

### Kenapa Laboratorium menahan rilis sampai butir ini terpasang

Tanpa butir 1, tombol Laboratorium hanya mengantar petugas ke `403`, sementara isian pemeriksaan di layar Penerimaan
sudah ditinggalkan. Karena itu jalan pintas Laboratorium **tidak dirilis** sebelum butir 1 terpasang (`LAB-DEC-307`).

---

## 3. Butir 2 — Alamat kembali membawa ID dan No. RM pasien baru

### Keadaan hari ini

Bila Tambah Pasien dibuka dengan isian awal dari modul lain, halaman itu menyimpan alamat kembali (`returnTo`). Sesudah
Simpan, halaman membuka `returnTo` **apa adanya**, tanpa keterangan pasien mana yang baru dibuat
(`use-master-data-patient-editor.jsx`, `handleSubmit`).

### Yang diminta

Hanya bila halaman dalam mode tambah **dan** ada `returnTo`: sesudah Simpan berhasil, tambahkan dua parameter ke alamat
kembali, diambil dari **jawaban simpan** (bukan dari isian formulir):

| Parameter | Sumber | Contoh |
| --- | --- | --- |
| `patientId` | `PatientCreateResponse.Id` | `6f1e2a3b-…` |
| `medicalRecordNumber` | `PatientCreateResponse.MedicalRecordNumber` | `00123456` |

Penggabungnya menyesuaikan: `?` bila `returnTo` belum punya query, `&` bila sudah. Nilai di-*encode*.

**Contoh.** `returnTo` dari Laboratorium adalah
`/health-services/laboratory-management/lab-specimen-receptions?newPatient=1`. Sesudah Simpan, halaman membuka
`/health-services/laboratory-management/lab-specimen-receptions?newPatient=1&patientId=6f1e2a3b-…&medicalRecordNumber=00123456`.

### Yang tidak berubah

- **Batal** tetap kembali ke `returnTo` apa adanya.
- Halaman yang dibuka **tanpa** `returnTo` tetap berpindah ke detail pasien seperti hari ini.
- **Nama, NIK, tanggal lahir, dan nomor HP tidak pernah ditaruh di alamat.** Hanya ID dan No. RM (`LAB-DEC-303`, `LAB-DEC-308`).
- Check-in dan walk-in MCU kembali ke halaman Pasien MCU, yang hanya membaca parameter `date`, `booked`, dan `tab`
  (`mcu-patients/page.jsx`, `mcu-patients/[orderId]/page.jsx`). Dua parameter tambahan diabaikan; perilaku MCU tidak
  berubah. Pemegang MCU boleh memakainya kelak.

### Apa yang dilakukan Laboratorium dengan kedua parameter itu

Penerimaan mencari No. RM itu sekali, lalu memilih **hanya** pasien yang ID-nya sama persis. Bila ID tidak ada, tidak
cocok, atau pencarian gagal, layar menampilkan *Pasien belum dipilih — cari kembali* dan petugas mencari sendiri.
Sesudah diproses, kedua parameter dibuang dari bilah alamat.

### Bila butir 2 ditolak atau ditunda

Jalan pintas tetap bisa dirilis (asal butir 1 terpasang). Petugas hanya perlu mencari ulang pasien yang baru disimpan;
layar menampilkan *Pasien belum dipilih — cari kembali* (`LAB-DEC-305`).

---

## 4. Yang sudah dikerjakan Laboratorium sendiri

Pekerjaan di sisi Laboratorium sudah selesai pada kode dan sengaja **belum digabung** ke cabang rilis:

| Task | Isi | Bukti |
| --- | --- | --- |
| `FE-LAB-63` | Tombol *Daftarkan Pasien Baru* (aktif hanya bagi pemegang `Patient : Create`, nonaktif beralasan bagi yang lain), konfirmasi bila ada isian, isian awal nama/NIK/tanggal lahir lewat `sessionStorage` (pola check-in MCU) | `task/report/frontend/FE-LAB-63.md` — e2e 13/13, build lulus |
| `FE-LAB-64` | Pemilihan pasien sesudah kembali, berdasarkan ID saja | `task/report/frontend/FE-LAB-64.md` — e2e 22/22, build lulus |

Laboratorium **tidak** memanggil endpoint pasien mana pun dan **tidak** mengubah berkas Manajemen Pasien. Isian awal
memakai `storePatientPrefill` yang sudah ada, tanpa perubahan.

---

## 5. Usulan cara memverifikasi

| Butir | Uji yang diusulkan |
| --- | --- |
| 1 | E2E API tiruan: Simpan memanggil `POST …/patients/admin`; jawaban `403` menampilkan pesan server dan tetap di halaman. Akun nyata: staf pemegang `Patient : Create` berhasil; Analis tanpa izin ditolak `403`; SuperAdmin berhasil; check-in MCU tetap kembali ke asalnya |
| 2 | Uji unit penggabung alamat (`returnTo` tanpa query, dengan query, nilai berkarakter khusus). E2E: Simpan membuka alamat kembali berisi kedua parameter dan **tidak** berisi nama/NIK; Batal tanpa parameter; tanpa `returnTo` tidak berubah |

Bila disetujui, Laboratorium dapat menyiapkan perubahannya sebagai task `FE-EXT-01` dan `FE-EXT-02` untuk ditinjau
pemegang Manajemen Pasien. Bila pemegang Manajemen Pasien lebih suka mengerjakannya sendiri, rincian di atas cukup sebagai
spesifikasinya.

---

## 6. Cara menanggapi

Mohon jawab **per butir**:

| Butir | Pilihan |
| --- | --- |
| 1 — Simpan lewat `…/patients/admin` | **Setuju** / **Setuju dengan catatan** (tuliskan) / **Tolak** (tuliskan alasannya) |
| 2 — Alamat kembali membawa `patientId` + `medicalRecordNumber` | **Setuju** / **Setuju, tetapi lewat cara lain** (mis. `sessionStorage`, tuliskan) / **Tunda** / **Tolak** |
| Pengerjaan | Dikerjakan **Laboratorium** lalu ditinjau Manajemen Pasien / dikerjakan **Manajemen Pasien** sendiri |
| Jabatan Administrator | Siapa yang memastikan jabatan Administrator yang menambah pasien sudah memegang `Patient : Create` sebelum butir 1 dipasang |

Sebutkan juga nama pemegang modul Manajemen Pasien supaya registry modul dapat dilengkapi.

**Bila butir 1 ditolak**, jalan pintas Laboratorium tidak dirilis dan layar Penerimaan tetap seperti hari ini (peringatan
tanpa tombol). Tidak ada perubahan lain yang ditahan.

---

## 7. Riwayat

| Tanggal | Peristiwa |
| --- | --- |
| 2026-12-08 | Disusun dan diajukan Laboratorium. Status `menunggu persetujuan` |
