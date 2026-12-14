# PLAN-REPAIR-039 — Empat temuan lanjutan: kontrak fast-track, MCU Laik dengan Catatan, kode aturan di pesan, dan pesan dialog yang hilang

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Rekrutmen & Seleksi (M1, M2); pesan server seluruh modul SDM (M3); komponen dialog bersama seluruh aplikasi (M4) |
| Ditemukan saat | Uji ulang live [PLAN-REPAIR-038](plan-repair-038-uji-ulang-live-perbaikan-033-037.md) §5.3 (T1–T4) |
| Planning asal | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) |
| Repository terdampak | NewQuilvianSystemBackend (M1–M3), QuilvianSystemFrontendDev (M1, M2, M4). Tanpa migration |
| Persetujuan | Pengguna, 14 Desember 2026: keempat temuan diperbaiki |
| Status | Selesai, lulus uji ulang live 14 Desember 2026, sudah di-commit. Temuan T5 diselesaikan di [PLAN-REPAIR-040](plan-repair-040-penutupan-otomatis-akun-mantan-pegawai.md) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 (T1) | Penawaran hasil fast-track Talent Pool tidak punya jenis dan lama kontrak, sehingga draf kontrak onboarding kosong. Catatan promosi yang diisi juga tidak tersimpan | P1 | Form promosi meminta Jenis Kontrak, Lama Kontrak, dan Rencana Tanggal Masuk; server memeriksa aturan yang sama dengan penawaran biasa | ✅ |
| M2 (T2) | Hasil MCU "Laik dengan Catatan" buntu: kandidat tidak bisa dilanjutkan, hasil tidak bisa diperbaiki di layar | P0 | Tombol *Konfirmasi Penyesuaian Kerja* untuk SDM dan *Perbaiki Hasil MCU* untuk pemeriksa | ✅ |
| M3 (T3) | Pesan galat memuat kode aturan, misalnya "(VR-REC-02)" | P2 | Kode dibuang di satu titik sebelum pesan dikirim | ✅ |
| M4 (T4) | 96 dialog di seluruh aplikasi mengirim pesan penjelas yang tidak pernah tampil | P1 | `ConfirmModal` menampilkan pesan di atas isi dialog; 7 pemakai yang menulis pesannya dua kali dirapikan | ✅ |

---

## 2. Rincian masalah

### M1 — Penawaran fast-track tanpa syarat kontrak

- **Akar penyebab:** `FastTrackPromoteRequest` (`DTOs/TalentPoolDtos.cs`) tidak punya field kontrak, dan `TalentPoolService.FastTrackPromoteAsync` membuat `HrdJobOffer` tanpa `ContractTypeId`. Pemeriksaan VR-ONB-50/51 hanya ada di `JobOfferService` (disalin di dua tempat). `request.Notes` diterima tetapi tidak pernah dipakai.
- **Perbaikan:**
  - `RecruitmentJourneyPolicy.EvaluateContractTermsAsync` menjadi satu-satunya pemeriksaan jenis dan lama kontrak, dipakai oleh buat penawaran, ubah penawaran, dan fast-track.
  - Request fast-track bertambah `contractTypeId` (wajib), `contractDurationMonths`, `proposedJoinDate` (bawaan 14 hari lagi, tidak boleh sebelum hari ini). Catatan promosi disimpan di catatan lamaran, maksimal 400 karakter.
  - Opsi jenis kontrak (`contract-types/options`) mengirim `requiresEndDate`, supaya Lama Kontrak aktif dan wajib hanya untuk kontrak berbatas waktu.
  - Sesudah promosi, layar membuka rincian penawaran yang baru (sebelumnya membaca field `offerId` yang tidak ada).

### M2 — MCU "Laik dengan Catatan" buntu

- **Akar penyebab:** `RecruitmentJourneyPolicy.EvaluateHandoffPrerequisites` selalu menolak hasil ini dan tidak ada tindakan untuk menyelesaikannya. Server sebenarnya mengizinkan hasil dicatat ulang, tetapi `mcu-detail-view.jsx` hanya menampilkan form saat hasil masih *Menunggu*.
- **Alur sesudah perbaikan:**

```text
Dokter mencatat "Laik dengan Catatan"   → penawaran tetap bersyarat, serah terima ditahan
SDM menulis penyesuaian kerja           → penawaran final, kandidat siap serah terima
Dokter memperbaiki hasil                → konfirmasi lama gugur; SDM diminta mengonfirmasi lagi bila masih dengan catatan
Serah terima sudah dijalankan           → hasil MCU terkunci
```

- **Keamanan data medis:** SDM tetap tidak melihat catatan dokter. Yang disimpan dari SDM hanya penyesuaian tugas, dan layar mengingatkan agar tidak menulis diagnosis.
- **Tanpa migration:** penanda konfirmasi adalah status penawaran (`FinalAccepted`); isi penyesuaian disimpan di catatan lamaran.

### M3 — Kode aturan di pesan

- **Akar penyebab:** service menulis kode aturan di kalimat pesan supaya mudah dilacak, lalu pesan diteruskan apa adanya ke pengguna.
- **Perbaikan:** `Responses/UserMessageSanitizer.cs` dipanggil oleh `ApiResponse.Fail/Ok`. Service, test, dan log tetap memuat kodenya.
- **Dua jalur yang tidak melewati `ApiResponse`** ikut ditangani: 89 balasan `new { message = ex.Message }` di 12 controller SDM, dan 29 pesan validasi atribut DTO (kodenya dihapus di sumber).
- **Cakupan diperiksa** terhadap 419 pesan berkode yang ada di source: 0 pesan masih memuat kode, angka dan nilai lain tidak berubah.

### M4 — Pesan dialog tidak tampil

- **Akar penyebab:** `confirm-modal.jsx` memakai `children ?? message`, sehingga `message` dibuang setiap kali dialog punya isi.
- **Perbaikan:** `src/utils/ui/confirm-modal-utils.js` menentukan teksnya. Pesan yang dikirim selalu tampil; teks bawaan "Data yang sudah dihapus…" hanya muncul bila dialog tidak punya pesan maupun isi.
- **Contoh yang dulu hilang:** peringatan "parameter keselamatan klinis kritis" saat mengubah kebijakan Hemodialisa, dan akibat dari *Blokir Lisensi Kedaluwarsa* di Kredensial.

---

## 3. Endpoint

### `POST /api/v1/corporate/human-resource/recruitment/offers/{id}/confirm-mcu-restrictions` (baru)

Izin: `JobOffer : Update` (izin yang sudah ada; tidak ada izin baru).

| Field | Tipe | Wajib | Keterangan |
| --- | --- | :---: | --- |
| `adjustmentNotes` | string | Ya | 10–400 karakter, penyesuaian tugas, bukan diagnosis |

| Kode | Arti |
| ---: | --- |
| 200 | Penawaran menjadi final |
| 400 | Catatan kosong atau kurang dari 10 karakter |
| 409 | Sudah dikonfirmasi |
| 422 | Hasil MCU bukan Laik dengan Catatan, atau penawaran tidak aktif |

### Perubahan kompatibel

| Endpoint | Perubahan |
| --- | --- |
| `POST …/talent-pool/{id}/fast-track-promote` | Request: `contractTypeId` (wajib), `contractDurationMonths`, `proposedJoinDate` |
| `GET …/mcu-clearance/{id}` | Response: `offerStatus`, `isRestrictionConfirmationPending`, `restrictionAdjustmentNotes`, `canCorrectResult` |
| `GET …/master-data/contract-types/options` | Response: `requiresEndDate` |

---

## 4. Uji ulang

### 4.1 Pemeriksaan otomatis

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend (folder scratch) | 0 error |
| Test backend | 67/67 lulus, termasuk 2 test alur rekrutmen baru dan 22 kasus `UserMessageSanitizerTests`; ditambah 1 pemeriksaan sementara terhadap 419 pesan nyata |
| Test registri izin (`A52PermissionRegistryTests`) | 109/109 lulus |
| ESLint frontend | 0 error; 3 peringatan lama di `emergency-assessment-transfer-tab.jsx` |
| Pemeriksa CSS | 0 temuan baru (2 temuan lama: nama kelas dinamis di `confirm-modal.jsx`) |
| Unit test frontend | 164 gagal sekarang, 244 gagal di HEAD, 0 regresi. Dua calon regresi yang terdeteksi adalah test Billing/BPJS yang membaca berkas backend dan di-*skip* di salinan HEAD |
| `npm run build` | Berhasil |

### 4.2 Uji browser

Data nyata: kandidat **Sari Uji Siklus** (CAN-20261214-0001), lowongan VAC-000004, penawaran OFR-20261214-0002, MCU-20261214-0002.

| Kasus | Hasil |
| --- | --- |
| T1a Server menolak promosi tanpa kontrak, PKWT tanpa lama, PKWTT dengan lama, tanggal lampau | PASS — 404/422/422/422, tidak ada penawaran terbentuk |
| T1b Isian kontrak mengikuti jenisnya; tombol aktif hanya bila lengkap | PASS |
| T1c Promosi menghasilkan penawaran PKWT 12 bulan, masuk 4 Jan 2027, catatan tersimpan | PASS |
| T2a Dokter mencatat Laik dengan Catatan; penawaran tetap bersyarat | PASS |
| T2b SDM tidak melihat catatan medis; catatan 9 karakter ditolak layar dan server | PASS |
| T2c Halaman perjalanan lamaran menunjuk tindakan konfirmasi | PASS |
| T2d Konfirmasi SDM membuat penawaran final; konfirmasi kedua ditolak 409 | PASS |
| T2e Perbaikan hasil menggugurkan konfirmasi; tanggal pemeriksaan lama tetap | PASS |
| T2f Sesudah dikonfirmasi ulang, kandidat bisa dipilih di Serah Terima | PASS (tidak dijalankan supaya tidak membuat pegawai uji baru) |
| T2g Lebar ponsel rincian MCU dan form promosi | PASS — halaman tidak melebar |
| T3 Pesan dari 5 jalur (rekrutmen ×2, layanan SDM, pengaturan siklus, pengaturan jadwal) | PASS — tanpa kode |
| T4 Dialog Kredensial, Lembur, Onboarding, Kesejahteraan, Hemodialisa | PASS — pesan tampil satu kali, isi dialog utuh, tidak ada data tersimpan |

**Tidak diuji live:** 4 dialog non-SDM yang dirapikan (usulan status vendor, batch saldo awal, transfer IGD, selesaikan kunjungan IGD) karena butuh data transaksi yang tidak ada di DB dev. Perubahannya hanya membuang kalimat ganda.

---

## 5. Temuan baru (belum diperbaiki)

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| **T5** | Tidak ada proses yang menonaktifkan pegawai dan akun loginnya saat tanggal keluar tiba. `EffectiveSeparationDate` hanya dibaca untuk pengingat dan perhitungan; penonaktifan akun hanya ada untuk skorsing (`EmployeeRelationWorkers.cs:450`) dan pembatalan onboarding | Mantan pegawai masih bisa login dan tetap terhitung aktif sampai HR menonaktifkannya manual di Data Pegawai | Worker harian: pemisahan yang final dan tanggalnya sudah lewat → status pegawai nonaktif, akun dikunci, tercatat di log. ✅ Selesai di [PLAN-REPAIR-040](plan-repair-040-penutupan-otomatis-akun-mantan-pegawai.md) |
| T6 | 34 teks statis di frontend masih menampilkan kode aturan, misalnya "Tata Kelola Data Sensitif (HRD-DEC-052)" di Data Induk Pegawai dan Pengaturan Payroll | Kosmetik | Dihapus sekali jalan; 1 unit test ikut disesuaikan |
| T7 | Layar Wawancara menampilkan status tahap mentah, misalnya `ScreeningPassed` | Kosmetik | Pakai peta label tahap yang sudah ada |
