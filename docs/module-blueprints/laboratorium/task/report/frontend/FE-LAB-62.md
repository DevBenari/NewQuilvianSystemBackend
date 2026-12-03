# Laporan Perubahan Frontend — `FE-LAB-62`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-62` |
| Judul | Hasil dan Riwayat: angka *Terkirim ke Pasien*, *Perlu kirim ulang*, dan dialog Kirim Hasil ke Pasien |
| Slice | `S17` penyerahan hasil kepada pasien — gelombang `MVP-17d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-17`* — `FE-LAB-62` |
| Trace | `FR-22.6`..`FR-22.8`, `FR-22.13`, `FR-22.14`; `LAB-DEC-279`, `281`..`283`, `285`; 34.10 no. 4, 9 |
| Contract version | `LAB-API-v1` **`r51`** 46.2 (`whatsapp-preparation`, `whatsapp-file`, `deliveries`) dan 46.4 — **`approved` 2026-11-27**; `LAB-PERM-v1` rev 19 (`LabPatientResult : Send`); `VAL-167`..`VAL-172` |
| Wewenang UI | `DEV_DISCRETION`: bentuk dialog (satu dialog tiga langkah), label tombol, warna lencana *Perlu kirim ulang*. **Bukan** `DEV_DISCRETION` (dipatuhi): nomor dari backend tanpa isian/normalisasi, sandi tidak ditampilkan, *Terkirim*/*Gagal* + tiga alasan, keterangan wajib untuk *Lainnya*, `clientRequestId` sekali per dialog, angka dibaca ulang dari daftar |
| Dependency | `FE-LAB-61` ✅ (service bersama). Backend `BE-LAB-41` ✅ selesai pada kode (batas verifikasi); migration belum diterapkan ke devYoga (`MVP-17e` no. 1) |
| Klasifikasi | `MEDIUM` — repository 0, berkas diperiksa ±15, berkas diubah 2 + 5 baru, logika 1 (aturan murni), kontrak API 1 (tiga panggilan + empat ruas daftar), database 0, keamanan 1 (izin `Send`, gerbang, privasi nomor/sandi), UI 1 (kolom, aksi, dialog) |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` — aturan, hook, dialog, kolom/aksi Hasil dan Riwayat, gaya, uji; laporan, roadmap, dan traceability modul. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`) + working tree `FE-LAB-60`, `FE-LAB-61` |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`) + working tree `BE-LAB-104`..`107`, `BE-LAB-41` |
| Tanggal | 2026-12-01 |
| Status | ✅ **Selesai pada kode** — lint bersih, uji unit baru 8/8, **e2e 10/10** terhadap API tiruan `r51` (lulus pada run pertama dan run gabungan 28/28 bersama `FE-LAB-60`/`61`; kontrol mutasi `clientRequestId` tertangkap). Verifikasi peramban dengan data asli **belum** — menunggu langkah rilis `MVP-17e` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti |
| --- | --- |
| Kolom *Terkirim ke Pasien* statis *Belum Terkirim*; aksi *Kirim Hasil ke Pasien* nonaktif *"Belum tersedia: V2 belum memiliki layanan pengiriman WhatsApp."* | `lab-monitoring-table-columns.jsx#buildLabResultHistoryColumns` (`CAP-P34-16`) |
| Daftar Hasil dan Riwayat = `LabMonitoringView` mode `results` untuk tiga disiplin; daftar dimuat ulang lewat `refreshData` | `lab-monitoring-view.jsx`, `use-lab-monitoring.jsx` |
| Backend `BE-LAB-41` menambah lima ruas pada `LabMonitoringItemResponse` dan tiga endpoint 46.2 | `LabMonitoringDtos.cs`, `LabPatientResultController.cs`, `LabPatientResultDocumentService.cs` |
| `buildWhatsAppUrl` (`CAP-P34-13`) memanggil `normalizeWhatsAppPhone` yang menambah `62` dan **membuang** nomor yang tidak berawalan `628` | `priority-reservation.utils.js` |
| Service `lab-patient-result.service.js` (`FE-LAB-61`) sudah memuat ketiga panggilan kirim | `FE-LAB-61.md` |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** Analis Laboratorium (pemegang `LabPatientResult : Send`, diberikan seeder kepada pemegang `LabOrder : Hold`).

1. Analis membuka **Hasil dan Riwayat** Patologi Klinik atau Mikrobiologi. Kolom **Terkirim ke Pasien** kini berisi
   jumlah pengiriman yang tercatat *Terkirim*; bila hasil berubah sesudah dikirim, muncul lencana **Perlu kirim ulang**.
2. Pada menu aksi baris, **Kirim Hasil ke Pasien** aktif bila hasil boleh diserahkan. Bila belum, butirnya nonaktif
   dan keterangannya alasan dari server (mis. *Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Klinik.*).
3. Dialog **Kirim Hasil ke Pasien** menyiapkan pengiriman, lalu menampilkan tiga langkah:
   1. **Unduh Salinan** — PDF bersandi bernama nomor dokumen (`PK-26-000123-V1.pdf`), dikunci dengan tanggal lahir
      pasien; layar tidak menampilkan sandinya.
   2. **Buka WhatsApp** — obrolan WhatsApp resmi terbuka ke nomor pasien dari backend dengan teks pesan yang sudah
      disiapkan. Bila peramban memblokir tab baru, tautan **Buka WhatsApp** cadangan muncul.
   3. **Catat hasil pengiriman** — *Terkirim*, atau *Gagal* dengan alasan *Nomor tidak terdaftar di WhatsApp*,
      *Pasien menolak dikirim*, atau *Lainnya* + keterangan.
4. **Simpan Catatan** menutup dialog, memberi notifikasi, dan memuat ulang daftar — angka naik bila *Terkirim*,
   tetap bila *Gagal*. Kirim ulang memakai aksi yang sama, tanpa batas.

**Jalur tidak normal.**

| Keadaan | Yang terjadi |
| --- | --- |
| Nomor WhatsApp kosong/tidak valid, atau tanggal lahir kosong (`409` `VAL-168`/`169`) | Pesan server tampil di dialog (*Nomor WhatsApp pasien belum tercatat — perbarui di data pasien.*); langkah tidak ditampilkan, Simpan nonaktif — alur berhenti |
| Koneksi putus sebelum jawaban server | Dialog tetap terbuka: *Koneksi terputus sebelum jawaban server diterima. Tekan Simpan Catatan lagi — catatan yang sama tidak akan tercatat dua kali.* Kiriman ulang memakai `clientRequestId` yang sama; jawaban `200` *sudah tercatat* diperlakukan berhasil |
| `409` saat mencatat (mis. versi sudah digantikan) | Pesan server apa adanya di dialog; daftar dimuat ulang |
| `422` | Pesan di bawah isian terkait |
| Tanpa izin `Send` | Butir aksi tidak tampil; kolom angka tetap terbaca |
| Patologi Anatomi | Kolom tetap *Belum Terkirim*; butir nonaktif dengan alasan server (*Penyerahan hasil Patologi Anatomi belum tersedia.*) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Roadmap `FE-LAB-62`; kontrak `r51` 46.1, 46.2, 46.4; `03-frontend-architecture.md` amandemen 2026-11-27;
`LabMonitoringDtos.cs`, `LabPatientResultController.cs`, `LabPatientResultDocumentService.cs` (`RecordDeliveryAsync`,
persiapan WhatsApp); `lab-monitoring-table-columns.jsx`, `lab-monitoring-view.jsx`, `use-lab-monitoring.jsx`;
`priority-reservation.utils.js`; `lab-reschedule-dialog.jsx`; `base-form-control.jsx`, `base-button.jsx`; spec
`lab-reschedule-worklist`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/hooks/health-services/laboratory-management/lab-patient-delivery-rules.js` | **Baru** — sel angka (PA = *Belum Terkirim*), aksi bergerbang dari ruas 46.4, normalisasi persiapan (tanpa sandi), tautan `wa.me` dari nomor **apa adanya**, pembuat `clientRequestId` (GUID v4), validasi dan payload catat kirim, klasifikasi galat (`network`/`422`/`409`) |
| `src/lib/hooks/health-services/laboratory-management/use-lab-patient-delivery.jsx` | **Baru** — pengendali dialog: izin `Send`, persiapan, unduh salinan, buka WhatsApp (deteksi tab diblokir), isian, simpan dengan `clientRequestId` dari pembukaan dialog, muat ulang daftar lewat `onRecorded` |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-patient-delivery-dialog.jsx` | **Baru** — dialog tiga langkah (`ConfirmModal` + `BaseSelectField`/`BaseTextAreaField`), toast |
| `src/style/health-services/laboratory-management/lab-monitoring/lab-patient-delivery.module.css` | **Baru** |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-table-columns.jsx` | `buildLabResultHistoryColumns` menerima `disciplineKey`, `canSendResult`, `onSendResult`; kolom angka + lencana; butir aksi bergerbang |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-view.jsx` | Memanggil `useLabPatientDelivery({ onRecorded: refreshData })`, meneruskan ke kolom, memasang dialog pada mode `results` |
| `tests/unit/lab-patient-delivery-rules.test.mjs` | **Baru** — 8 uji |
| `tests/e2e/lab-patient-delivery.spec.mjs` | **Baru** — 10 skenario terhadap API tiruan berkeadaan |

### 3.3 Kepatuhan arsitektur frontend dan jebakan

| Jebakan roadmap | Penanganan |
| --- | --- |
| (a) menormalkan nomor di layar | `buildWhatsAppUrl` **tidak** dipakai karena `normalizeWhatsAppPhone` mengubah/membuang nomor; tautan dibentuk dari `destination` apa adanya (hanya di-*encode*). Uji unit: `081…` dan `659…` tetap persis; E2E: URL `wa.me` = nomor backend |
| (b) `clientRequestId` baru setiap klik | Dibuat sekali di `openDialog`. E2E: dua kiriman sesudah galat jaringan ber-id sama, tercatat sekali; dialog baru → id baru. Kontrol mutasi (id baru per klik) membuat uji **gagal** |
| (c) menampilkan atau menebak sandi | Backend tidak mengirim sandi; layar hanya menyebut *dikunci dengan tanggal lahir pasien*. Uji unit: tidak ada ruas sandi; E2E: dialog tanpa teks *sandi:* |
| (d) menaikkan angka di layar | Angka hanya dari ruas daftar; sesudah tercatat `refreshData()` memuat ulang. E2E: API tiruan menaikkan angkanya sendiri, layar menampilkannya sesudah muat ulang; *Gagal* tetap `0` |

Hook dialog sengaja terpisah dari `use-lab-monitoring.jsx` (±1.180 baris) — view hanya meneruskan `refreshData`.
Nol slice/thunk Redux baru; berkas bersandi tidak disimpan di state.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | *Menyiapkan pengiriman...*; tombol unduh berputar saat mengunduh; Simpan menampilkan proses dan tidak dapat ditekan lagi |
| Kosong | Angka `0`; PA *Belum Terkirim* |
| Gagal | Persiapan `409` menghentikan alur; galat unduh di langkah unduh; galat simpan di dialog; galat jaringan meminta Simpan ulang dengan id sama |
| Tanpa hak akses | Tanpa `Send`: butir tersembunyi; gerbang tertutup: butir nonaktif beralasan |

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Laboratory Management / Lab Monitoring

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/laboratory-management/lab-monitoring/{clinical-pathology\|microbiology\|anatomic-pathology}` | Kini membaca `patientResultSentCount`, `patientResultNeedsResend`, `patientDeliveryAvailable`, `patientDeliveryBlockReason` | `LabMonitoring : Read` (tidak berubah) |

#### Health Services / Laboratory Management / Lab Patient Result

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `…/lab-patient-results/by-order/{labOrderId}/whatsapp-preparation` | Nomor, teks pesan, versi, nama berkas | `LabPatientResult : Send` |
| `GET` | `…/by-order/{labOrderId}/versions/{n}/whatsapp-file` | Salinan PDF bersandi | `LabPatientResult : Send` |
| `POST` | `…/by-order/{labOrderId}/deliveries` | Catat *Terkirim*/*Gagal* `{ versionNumber, outcome, failureReason, failureNote, clientRequestId }` | `LabPatientResult : Send` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 7 berkas task | 0 error, 0 peringatan | `PASS` | Keluaran eslint |
| Uji unit `lab-patient-delivery-rules` | **8/8** — sel angka/penanda/PA; aksi tersembunyi tanpa `Send`, nonaktif beralasan, ruas tak ada = tertutup walau order *Selesai*; `wa.me` nomor apa adanya; persiapan tanpa ruas sandi; GUID v4 unik; validasi hasil/alasan/keterangan ≤ 500; payload *Terkirim*/*Gagal*/*Lainnya*; klasifikasi galat | `PASS` | Keluaran uji |
| Uji unit seluruh frontend | 5.707 lulus, **158 gagal dari 5.865** — nama gagal **identik** dengan baseline 2026-12-01; +8 = uji baru | `PASS` / `EXISTING` | `unit-all62.log`, `fail62.txt` |
| E2E `lab-patient-delivery.spec.mjs` | **10/10**: angka + *Perlu kirim ulang*; PA *Belum Terkirim* + butir nonaktif beralasan; butir aktif/nonaktif beralasan/tersembunyi tanpa `Send`; `409` nomor kosong menghentikan alur, Simpan nonaktif, nol `POST`; unduhan bernama `PK-26-000621-V1.pdf`, `wa.me/6281234567890?text=…` persis, tanpa sandi; tab diblokir → tautan cadangan ber-`href` sama; *Terkirim* — payload, Simpan nonaktif selama `POST` (ditunda 1,5 dtk), dialog tertutup, daftar dimuat ulang, angka `1`; *Gagal* + *Lainnya* — alasan dan keterangan wajib, keterangan di-*trim*, angka tetap `0`; galat jaringan → Simpan ulang, `clientRequestId` sama, `200` diperlakukan berhasil, angka `1`, dialog baru → id baru; `409` saat mencatat apa adanya + daftar dimuat ulang | `PASS` | `e2e62.log`, `e2e62b.log` |
| Run gabungan `MVP-17d` | **28/28** (`FE-LAB-60` 8, `FE-LAB-61` 10, `FE-LAB-62` 10) | `PASS` | `e2e62b.log` |
| Kontrol mutasi | `clientRequestId` dibuat ulang per klik Simpan → uji jebakan (b) **gagal** (id berbeda). Berkas dipulihkan (`cmp` sama) sebelum run gabungan | `PASS` | `e2e62m.log` |
| Pemeriksaan visual (bingkai trace) | Kolom angka; dialog tiga langkah (unduh, WhatsApp, catat); *Gagal* membuka *Alasan Gagal* | `PASS` | `vis62/*/f*.jpeg` |
| `npm run build` | Tidak dijalankan — server dev 3710 dipakai sesi lain dan backend 7184 hidup (aturan matikan server sebelum build). Seluruh berkas dikompilasi Turbopack dev tanpa galat | `NOT RUN` | — |

**Catatan uji tab.** `window.open` diganti tab tiruan lewat `addInitScript` (mencatat URL, atau mengembalikan `null`
untuk mensimulasikan pemblokiran), karena WhatsApp tidak boleh terbuka sungguhan dalam uji.

**Uji peramban dengan data asli: `BLOCKED`** — migration belum diterapkan ke devYoga (`MVP-17e` no. 1), data uji order
*Selesai* dengan pasien bernomor `+62…`/`08…` dan tanpa nomor belum ada (no. 5), dan penyerahan PK belum diaktifkan di
devYoga. Butuh instruksi pemilik; tidak dijalankan. Termasuk di sana: salinan WhatsApp terbuka dengan tanggal lahir.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-359` sisi layar — pasien tanpa nomor: kirim berhenti dengan pesan *Nomor WhatsApp pasien belum tercatat — perbarui di data pasien*; tidak ada isian nomor lain | Terpenuhi (API tiruan). Catatan: gerbang daftar 46.4 sengaja **tanpa** penjaga nomor, sehingga penolakan muncul di dialog (persiapan `409`), bukan sebagai butir nonaktif — sesuai kontrak dan amandemen arsitektur | E2E `409` nomor kosong; dialog tanpa isian nomor |
| `AC-360` sisi layar — *Terkirim* menaikkan angka; *Gagal* + alasan tidak; *Lainnya* tanpa keterangan ditolak | Terpenuhi (API tiruan) | E2E *Terkirim* (`0`→`1`) dan *Gagal*+*Lainnya* (tetap `0`, Simpan nonaktif tanpa keterangan) |
| `AC-361` sisi layar — kiriman berulang diterima; angka = jumlah log *Terkirim* | Terpenuhi (API tiruan) — aksi tanpa batas, angka hanya dari backend | E2E dua pengiriman berturut; angka dibaca dari daftar |
| `AC-362` sisi layar — log lama menampilkan nomor snapshot | Di luar layar ini: riwayat kirim tampil di ringkasan `FE-LAB-61` dari `destinationMasked` snapshot backend | `FE-LAB-61.md` |
| `AC-364` sisi layar — tanpa izin kirim aksi tidak tampil | Terpenuhi (API tiruan) | E2E butir tersembunyi tanpa `Send` |
| `VAL-172` — kiriman ulang dengan `clientRequestId` sama tidak ganda | Terpenuhi (API tiruan) | E2E galat jaringan; kontrol mutasi |
| `T-S17-14` — `FR-22.14` Hasil dan Riwayat | Terpenuhi pada kode — ketiga layar `MVP-17d` selesai | — |
| Jebakan (a)–(d) | Terhindar | Bagian 3.3 |
| Peramban data asli dengan akun Gilang | **Belum** | Menunggu `MVP-17e` |
| DoD — layar berjalan, uji unit dan e2e hijau, laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Terhadap API dev bersama yang belum memuat `BE-LAB-41`, ruas 46.4 tidak ada → kolom `0` dan butir kirim nonaktif (*Hasil belum dapat diserahkan kepada pasien.*) — fail-closed, tidak pernah aktif karena ruas hilang |
| Masalah yang diketahui | `NONE` dalam scope |
| Penyimpangan dari roadmap | *Reuse* `buildWhatsAppUrl` (`CAP-P34-13`) **tidak** diikuti persis: fungsinya menormalkan nomor, yang dilarang jebakan (a) dan amandemen arsitektur (*FE tidak menormalkan ulang*). Polanya (`wa.me/<nomor>?text=`) dipertahankan |
| Dependency backend | `BE-LAB-41` selesai pada kode; langkah rilis `MVP-17e` sebelum verifikasi data asli |
| Perubahan sampingan | `NONE`. Perubahan SDM/self-service di working tree milik sesi lain — tidak disentuh |
| Status Git | ` M` `lab-monitoring-table-columns.jsx`, `lab-monitoring-view.jsx`; `??` aturan, hook, dialog, CSS; uji di `tests/`. Berkas `FE-LAB-60`/`61` tetap di working tree. Tanpa stage/commit |
| Langkah berikutnya | Gelombang `MVP-17d` selesai pada kode. Langkah rilis `MVP-17e` (`backend-roadmap.md` 6aw.6) — butuh instruksi pemilik untuk migration, Role Access, dan data uji — lalu UAT 34.4 dengan akun Gilang dan dr. Bima |
