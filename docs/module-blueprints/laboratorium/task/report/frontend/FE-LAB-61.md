# Laporan Perubahan Frontend — `FE-LAB-61`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-61` |
| Judul | Halaman hasil: *Preview*, *Print Hasil*, unduh, ringkasan penyerahan, dan persetujuan kedua |
| Slice | `S17` penyerahan hasil kepada pasien — gelombang `MVP-17d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-17`* — `FE-LAB-61` |
| Trace | `FR-22.2`..`FR-22.5`, `FR-22.9`, `FR-22.14`; `LAB-DEC-139`, `287`, `297`; F-2 (a) |
| Contract version | `LAB-API-v1` **`r51`** 46.2 — **`approved` 2026-11-27**; `LAB-PERM-v1` rev 19 (`LabPatientResult : Print/Approve`); `VAL-167`, `VAL-170`, `VAL-173`..`VAL-177`, `VAL-180` |
| Wewenang UI | `DEV_DISCRETION`: letak ringkasan (kartu di bawah tabel hasil), tombol *Unduh Hasil* terpisah, bentuk riwayat kirim/persetujuan, warna lencana. **Bukan** `DEV_DISCRETION` (dipatuhi): gerbang dari backend, nomor tersamar, *Preview* tanpa gerbang, persetujuan hanya bila `Approve` **dan** sensitif, alasan wajib saat menolak, pesan `409` apa adanya |
| Dependency | Kontrak `r51` (approved). Backend `BE-LAB-105`, `106`, `107` ✅ selesai pada kode (batas verifikasi); migration belum diterapkan ke devYoga (`MVP-17e` no. 1) |
| Klasifikasi | `MEDIUM` — repository 0, berkas diperiksa ±25, berkas diubah 4 + 5 baru, logika 1 (aturan murni), kontrak API 1 (tujuh panggilan; empat dipakai layar ini), database 0, keamanan 1 (gerbang/izin), UI 1 (dua halaman hasil + bilah tombol bersama) |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` — service, aturan, hook, panel ringkasan, bilah tombol, halaman hasil PK/Mikro, uji; laporan, roadmap, dan traceability modul. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`) + working tree `FE-LAB-60` |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`) + working tree `BE-LAB-104`..`107`, `BE-LAB-41` |
| Tanggal | 2026-12-01 |
| Status | ✅ **Selesai pada kode** — lint bersih, uji unit baru 9/9, **e2e 10/10** terhadap API tiruan `r51` 46.2 (tiga run lulus; kontrol mutasi gerbang tertangkap). Verifikasi peramban dengan data asli **belum** — menunggu langkah rilis `MVP-17e` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti |
| --- | --- |
| Bilah tombol halaman hasil memuat *Preview Hasil* dan *Print Hasil* yang **selalu nonaktif** (*"cetakan hasil per disiplin (LAB-DEC-110) belum dibangun"*) | `lab-result-v1-layout.jsx#LabResultV1ActionBar` (`CAP-P34-17`) |
| Bilah itu dipakai tiga layar: Hasil Patologi Klinik, ruang kerja Mikrobiologi, laporan Patologi Anatomi | `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-workspace-view.jsx`, `lab-pathology-report-view.jsx` |
| Kedua layar PK/Mikro menerima token rute; GUID order asli ada di `detail.id` | `useResolvedOrderId` (`allowUuidFallback`) |
| Backend `BE-LAB-105`..`107` menyediakan 46.2; galat `409` membawa `errors.code`; PDF dengan `Content-Disposition` yang tidak terbaca lintas origin | `LabPatientResultController.cs`, `ApiResponse.Fail`; memori CORS |
| Gerbang punya **enam** kode di backend (`DisciplineNotSupported`, `OrderNotCompleted`, `DocumentNotReady`, `DeliveryNotActivated`, `SensitiveApprovalPending`, `SensitiveApprovalRejected`) | `LabPatientDeliveryGate.cs` |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** Analis (`Print`), Kepala Instalasi atau penyetuju yang ditunjuk (`Approve`), pemegang `LabExamination : Read`.

1. Petugas membuka halaman hasil order Patologi Klinik atau Mikrobiologi. Di bawah tabel hasil kini ada kartu
   **Dokumen Hasil untuk Pasien**: versi berlaku dan nomor dokumen (mis. *V1 — PK-26-000123-V1*), waktu terbit,
   **Status Penyerahan** (*Dapat diserahkan* / *Belum dapat diserahkan* + alasan dari server), **Terkirim ke Pasien**
   (angka + *Perlu kirim ulang*), **Nomor Tujuan** tersamar, **Riwayat Kirim**, dan — bila order memuat pemeriksaan
   sensitif — **Riwayat Persetujuan**.
2. **Preview Hasil** membuka PDF bertanda air *BELUM FINAL* di tab baru, tanpa melihat gerbang.
3. **Print Hasil** membuka PDF versi berlaku di tab baru untuk dicetak; **Unduh Hasil** menyimpannya dengan nama
   nomor dokumen (`PK-26-000123-V1.pdf`). Keduanya hanya tampil bagi `LabPatientResult : Print` dan aktif hanya
   bila server menyatakan gerbang terbuka.
4. **Persetujuan kedua:** penyetuju melihat *Pemeriksaan sensitif — butuh persetujuan kedua* dengan tombol
   **Setujui** dan **Tolak**. Menolak meminta alasan; tombol konfirmasi nonaktif sampai alasan diisi. Sesudah
   keputusan, ringkasan dimuat ulang — disetujui: gerbang terbuka dan tombol persetujuan hilang; ditolak: alasan
   tampil sebagai alasan gerbang dan keputusan dapat diulang.

**Jalur tidak normal.**

| Keadaan | Yang terjadi |
| --- | --- |
| Gerbang tertutup (keenam kode) | *Print Hasil* dan *Unduh Hasil* nonaktif; keterangan tombol dan kartu = `gate.blockReason` apa adanya. Order berstatus *Selesai* di layar **tidak** membuka tombol |
| *Preview* sebelum ada hasil dirilis | Server `409` *Belum ada hasil yang dirilis pada order ini.* → tab ditutup, toast pesan apa adanya, ringkasan dimuat ulang |
| Penyetuju adalah perilis | `409` *Penyetuju tidak boleh perilis hasil pada order ini.* tampil di dialog apa adanya |
| Peramban memblokir tab baru | Dokumen disimpan sebagai unduhan dan toast memberi tahu |
| Ringkasan `403` | Kartu tidak tampil; bilah kembali ke tombol nonaktif |
| Patologi Anatomi | Tombol *Preview*/*Print* tetap nonaktif: *Penyerahan hasil Patologi Anatomi kepada pasien belum tersedia.* (`LAB-DEC-288`) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Roadmap `FE-LAB-61`; kontrak `r51` 46.1–46.5; `03-frontend-architecture.md` amandemen 2026-11-27;
`LabPatientResultController.cs`, `LabPatientResultDtos.cs`, `LabPatientDeliveryGate.cs`,
`LabPatientResultDocumentService.cs`, `ApiResponse.cs`; `lab-result-v1-layout.jsx` dan ketiga layar hasil;
`use-lab-clinical-pathology-result-sheet.jsx`; `use-asset-pdf-tab.jsx`, `use-ar-payment-report.jsx`,
`opening-item-batch-service.jsx` (pola blob); `confirm-modal.jsx`, `base-button.jsx`, `status-badge.jsx`, `toast-stack.jsx`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/laboratory-management/laboratory-constants.jsx` | `LABORATORY_API.labPatientResults` |
| `src/lib/services/health-services/laboratory-management/lab-patient-result.service.js` | **Baru** — tujuh panggilan 46.2 (ringkasan, *preview*, berkas versi, persiapan WhatsApp, berkas WhatsApp, catat kirim, persetujuan). Tiga terakhir disiapkan untuk `FE-LAB-62` |
| `src/lib/hooks/health-services/laboratory-management/lab-patient-result-rules.js` | **Baru** — normalisasi ringkasan (gerbang tanpa ruas = tertutup), tombol cetak/unduh dari `gate`, tampil persetujuan, validasi/payload keputusan, nama berkas = nomor dokumen, pembaca galat (badan `Blob` → JSON, `errors.code`, `409` muat ulang) |
| `src/lib/hooks/health-services/laboratory-management/use-lab-patient-result.jsx` | **Baru** — pengendali: izin `Print`/`Approve`, muat ringkasan (dimuat ulang saat keadaan order berubah), *Preview*/*Print* ke tab yang dibuka sinkron, unduh, dialog persetujuan, toast |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-patient-result-panel.jsx` | **Baru** — kartu *Dokumen Hasil untuk Pasien* + dialog persetujuan |
| `src/style/health-services/laboratory-management/lab-monitoring/lab-patient-result.module.css` | **Baru** |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-result-v1-layout.jsx` | `LabResultV1ActionBar` menerima `patientResult`: *Preview Hasil*, *Unduh Hasil*, *Print Hasil* hidup; tanpanya tombol nonaktif dengan `patientResultUnavailableReason` |
| `…/clinical-pathology/lab-clinical-pathology-result-view.jsx`, `…/microbiology/lab-microbiology-workspace-view.jsx` | Memanggil `useLabPatientResult` dengan GUID dari detail, memasang panel, meneruskan ke bilah; *Muat Ulang* ikut memuat ulang ringkasan |
| `…/anatomic-pathology/lab-pathology-report-view.jsx` | Alasan tombol nonaktif khusus PA |
| `tests/unit/lab-patient-result-rules.test.mjs` | **Baru** — 9 uji |
| `tests/e2e/lab-patient-result.spec.mjs` | **Baru** — 10 skenario terhadap API tiruan berkeadaan |

### 3.3 Kepatuhan arsitektur frontend dan jebakan

| Jebakan roadmap | Penanganan |
| --- | --- |
| (a) gerbang dihitung dari status order | Tombol hanya membaca `gate.canDeliver` ringkasan; gerbang tanpa ruas = tertutup. E2E memakai detail berstatus `Completed` dengan gerbang tertutup → tombol tetap nonaktif; kontrol mutasi (abaikan `canDeliver`) membuat uji gagal |
| (b) `deliveryBlockedReason` per pemeriksaan sebagai gerbang | Tidak dibaca di mana pun |
| (c) PDF di state Redux | PDF hanya di variabel lokal dan URL objek sementara (dicabut 60 detik); nol slice/thunk baru |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat / PDF dibangkitkan | *Memuat ringkasan dokumen hasil...*; tombol yang sedang memproses berputar, tombol lain nonaktif |
| Kosong | *Belum terbit*; *Belum pernah dikirim.*; *Belum ada keputusan.* |
| Gagal | Galat muat di kartu; galat berkas sebagai toast; galat keputusan di dialog — semua pesan server apa adanya. `409` memuat ulang ringkasan |
| Tanpa hak akses | Tanpa `Print`: *Print*/*Unduh* tersembunyi. Tanpa `Approve`: tombol persetujuan tersembunyi (status persetujuan tetap terbaca). Ringkasan `403`: kartu tersembunyi |

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Laboratory Management / Lab Patient Result

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/laboratory-management/lab-patient-results/by-order/{labOrderId}` | Ringkasan dan gerbang | `LabExamination : Read` |
| `GET` | `…/by-order/{labOrderId}/preview` | *Preview Hasil* (PDF) | `LabExamination : Read` |
| `GET` | `…/by-order/{labOrderId}/versions/{n}/file?purpose=print\|download` | *Print Hasil*, *Unduh Hasil* (PDF) | `LabPatientResult : Print` |
| `POST` | `…/by-order/{labOrderId}/versions/{n}/approvals` | Setujui/Tolak `{ decision, reason }` | `LabPatientResult : Approve` |

`whatsapp-preparation`, `whatsapp-file`, dan `deliveries` sudah ada di service untuk `FE-LAB-62`, belum dipakai layar ini.

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas berkas task | 0 error, 0 peringatan pada berkas baru dan berkas yang diubah. Satu peringatan `react-hooks/purity` (`Date.now`) di `lab-pathology-report-view.jsx:172` sudah ada sebelum task ini | `PASS` | Keluaran eslint |
| Uji unit `lab-patient-result-rules` | **9/9** — normalisasi; gerbang tanpa ruas/`"true"` string = tertutup; tombol tersembunyi tanpa `Print`; nonaktif dengan alasan backend untuk **keenam** kode; nonaktif tanpa versi; persetujuan butuh `Approve` dan sensitif, sembunyi bila sudah disetujui, keputusan versi lama diabaikan; tolak wajib alasan, maks 1000, setuju alasan kosong → `null`; nama berkas; galat `Blob` → `code`/pesan, `409` muat ulang | `PASS` | Keluaran uji |
| Uji unit seluruh frontend | 5.699 lulus, **158 gagal dari 5.857** — nama gagal **identik** dengan baseline 2026-12-01 (nol baru); +9 = uji baru | `PASS` / `EXISTING` | `unit-all61.log`, `fail61.txt` |
| E2E `lab-patient-result.spec.mjs` | **10/10** (tiga run): ringkasan (versi, angka, nomor tersamar, tanpa blok persetujuan); *Preview* membuka PDF di tab baru walau gerbang tertutup; *Preview* `409` `NothingReleased` apa adanya + tab ditutup + muat ulang; tanpa `Print` tombol tersembunyi; gerbang tertutup × **enam kode** → *Print*/*Unduh* nonaktif ber-`title` alasan backend, detail `Completed`; gerbang terbuka → `purpose=print` versi 1, unduhan bernama `PK-26-000061-V1.pdf`, `purpose=download`; persetujuan tersembunyi tanpa `Approve` / tanpa sensitif; tolak tanpa alasan → tombol nonaktif, payload di-*trim*, gerbang *ditolak* sesudah muat ulang; `409` `ApproverIsReleaser` apa adanya di dialog; setujui → `{ decision: "Approved", reason: null }`, gerbang terbuka, *Print* aktif, tombol persetujuan hilang | `PASS` | `e2e61b.log`, `e2e61c.log` |
| Kontrol mutasi | `resolveFileAction` dibuat mengabaikan `gate.canDeliver` → uji gerbang **gagal** (*Print Hasil* tidak nonaktif). Berkas dipulihkan (`cmp` sama) dan suite dijalankan ulang 10/10 | `PASS` | `e2e61m.log` |
| Regresi `FE-LAB-60` | 8/8 dalam run yang sama | `PASS` | `e2e61c.log` |
| Pemeriksaan visual (bingkai trace) | Kartu ringkasan di bawah tabel hasil; lencana status; alasan gerbang; blok persetujuan dengan Tolak/Setujui; dialog tolak beralasan; sesudah setuju *Dapat Diserahkan* + toast | `PASS` | `vis61/*/f*.jpeg` |
| `npm run build` | Tidak dijalankan — server dev 3710 dipakai sesi lain, backend 7184 hidup (aturan matikan server sebelum build). Seluruh berkas dikompilasi Turbopack dev tanpa galat | `NOT RUN` | — |

**Catatan uji tab PDF.** Chromium *headless* tidak punya penampil PDF dan membatalkan navigasi tab ke PDF `blob:`
tanpa jejak. E2E mengganti `window.open` dengan tab tiruan lewat `addInitScript`: terbukti tab dibuka, diberi URL
`blob:` berisi PDF (`application/pdf`, diawali `%PDF-`), dan ditutup saat gagal. Tampilan PDF di peramban sungguhan
termasuk verifikasi data asli.

**Uji peramban dengan data asli: `BLOCKED`** — migration `AddLabPatientResultDelivery` belum diterapkan ke devYoga
(`MVP-17e` no. 1), Role Access Kepala Instalasi belum diberikan (no. 3), dan data uji order *Selesai*/sensitif belum ada
(no. 5). Butuh instruksi pemilik; tidak dijalankan. Termasuk di sana: PDF cetak terbuka tanpa sandi dan tidak dapat diedit.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-357` sisi layar — cetak/unduh mengikuti gerbang satu rumus | Terpenuhi (API tiruan) | E2E enam kode + gerbang terbuka; kontrol mutasi |
| `AC-358` sisi layar — *Preview* bertanda air tanpa gerbang; nol rilis ditolak | Terpenuhi (API tiruan) | E2E *Preview* gerbang tertutup; `409` `NothingReleased` |
| `AC-373` sisi layar — persetujuan hanya bila sensitif dan `Approve` | Terpenuhi (API tiruan) | E2E persetujuan tersembunyi; tampil bagi penyetuju |
| `AC-374` sisi layar — tolak beralasan; penyetuju bukan perilis | Terpenuhi (API tiruan) | E2E tolak, `409` `ApproverIsReleaser` |
| `T-S17-14` — `FR-22.14` halaman hasil | Terpenuhi pada kode; `FE-LAB-62` (Hasil dan Riwayat) belum | — |
| Jebakan (a), (b), (c) | Terhindar | Bagian 3.3 |
| Peramban data asli | **Belum** | Menunggu `MVP-17e` no. 1, 3, 5 |
| DoD — layar berjalan, e2e hijau, laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Selama migration belum diterapkan, ringkasan di devYoga/dev bersama menjawab galat; kartu menampilkan pesan galat dan *Print*/*Unduh* nonaktif (*Status penyerahan belum dapat dimuat.*) — tidak pernah terbuka karena galat |
| Masalah yang diketahui | `NONE` dalam scope |
| Dependency backend | `BE-LAB-105`..`107` selesai pada kode; langkah rilis `MVP-17e` sebelum verifikasi data asli |
| Perubahan sampingan | `NONE`. Perubahan SDM/self-service di working tree milik sesi lain — tidak disentuh |
| Temuan saat uji | (1) Dialog keputusan sempat berganti judul/tombol menjadi *Setujui* selama animasi menutup (keputusan dikosongkan saat ditutup) — diperbaiki dengan `approvalOpen` terpisah. (2) Dialog *Tolak* memakai varian `warning` (varian `danger` menampilkan ikon tempat sampah). (3) Penampil PDF headless — lihat catatan di bagian 6 |
| Status Git | ` M` `laboratory-constants.jsx`, `lab-result-v1-layout.jsx`, `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-workspace-view.jsx`, `lab-pathology-report-view.jsx`; `??` service, aturan, hook, panel, CSS; uji di `tests/`. Tanpa stage/commit |
| Langkah berikutnya | `FE-LAB-62` (Hasil dan Riwayat, dialog Kirim Hasil ke Pasien) — service bersama sudah tersedia |
