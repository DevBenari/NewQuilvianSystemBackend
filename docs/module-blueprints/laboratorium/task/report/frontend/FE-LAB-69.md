# Laporan Perubahan Frontend — `FE-LAB-69`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-69` |
| Judul | Panel *Kejadian Kritis* dan dialog *Lapor Kritis* di halaman hasil |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-69` |
| Trace | `F23-3`, `F23-4`; `AC-405`, `AC-407`..`AC-409`, `AC-415` (sisi layar) |
| Contract version | `LAB-API-v1` **`r53`** 48.2; `VAL-191`..`VAL-197`, `VAL-203`, `VAL-204` |
| Dependency | `BE-LAB-119` (kejadian, laporan baca ulang, catatan tambahan, WhatsApp manual), `BE-LAB-121` (`recipient-options`) — *Selesai — batas verifikasi* di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9d5a242a5` + working tree (belum di-commit) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** — unit 16/16, E2E 7/7 API tiruan, enam kontrol mutasi tertangkap, lint nol galat baru, build lulus. UAT layar devYoga **lulus** 2026-12-15 untuk panel, *Lapor Kritis*, *Tambah Catatan*, WhatsApp manual, dan keadaan *Lewat Batas Waktu*; penolakan backend (`409`/`422`) hanya lewat E2E API tiruan |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| **Baru** `lab-critical-event.service.js` | `by-order`, `recipient-options`, `read-back-report`, `read-back-report/addenda`, `whatsapp-preparation?doctorId=`, `whatsapp-attempts` (`r53` 48.2); `laboratory-constants.jsx` (CRLF dipertahankan) + `labCriticalEvents` |
| **Baru** `lab-critical-event-rules.js` | Aturan murni: label keadaan (*Terbuka*, *Lewat batas waktu*, *Tereskalasi n*, *Tuntas*), urutan kejadian, tombol *Lapor Kritis* dari `canReport` backend, pilihan penerima (pemesan/DPJP/dokter jaga/dokter cadangan, tanpa duplikat, kunci `doctor:`/`user:`), tombol WhatsApp hanya untuk dokter, validasi dialog dengan kalimat `VAL-192`..`VAL-195` persis backend, badan `POST` tanpa ruas pelapor, catatan tambahan, pemetaan galat (`409`/`404` → tutup + muat ulang; `422` → di dekat isian; `403` → kalimat akses) |
| **Baru** `use-lab-critical-events.jsx` | Muat `by-order` hanya bila memegang `LabCriticalEvent : Read`; dialog (sesi, opsi penerima, kejadian sepesanan tercentang bawaan, pelapor = akun login baca-saja); kirim, WhatsApp (tab dibuka dulu lalu diarahkan ke `wa.me`, `opener = null`, tautan cadangan bila tab diblokir), hasil Terkirim/Gagal; catatan tambahan; penjaga kirim-ganda `useRef` |
| **Baru** `lab-critical-event-panel.jsx` + `lab-critical-event.module.css` | Panel (`id="lab-critical-events"` — jangkar `FE-LAB-70`): per kejadian ringkasan, keadaan berhuruf, *Dibuka*, *Batas waktu berikutnya* / *Batas waktu belum disetel* / *Tuntas*, *Pemberitahuan gagal*, pemberitahuan (penerima, peran, saluran, hasil, dibaca), eskalasi, laporan baca ulang, catatan tambahan; tombol *Laporkan* / *Tambah Catatan*; bingkai kiri merah selama belum tuntas, hijau sesudah tuntas. Gaya token saja |
| **Baru** `lab-critical-read-back-dialog.jsx` | Dialog *Lapor Hasil Kritis* (`ConfirmModal` lebar `region-confirm-modal-wide`, `noValidate`): penerima dari daftar atau *Penerima di luar daftar* + peran; WhatsApp di dalam dialog dengan catatan *WhatsApp hanya pengantar; laporan tetap wajib dicatat.*; waktu pelaporan (bawaan sekarang); sarana Telepon/Langsung/Lainnya (+ keterangan); centang + teks baca ulang; *Laporkan sekaligus* |
| `lab-result-v1-layout.jsx` | Tombol nonaktif *Konfirmasi DPJP / Dokter Lantai* **dihapus**; *Lapor Kritis* (danger) tampil bila ada kejadian belum tuntas yang `canReport` |
| `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-workspace-view.jsx`, `lab-pathology-report-view.jsx` | Hook + panel di atas *Dokumen Hasil untuk Pasien*; *Muat Ulang* ikut memuat ulang panel; `criticalEvents` ke bilah tombol |
| `tests/unit/lab-critical-event-fe69-rules.test.mjs` | **Baru** — 16 uji |
| `tests/e2e/lab-critical-event.spec.mjs` | **Baru** — 7 uji terhadap API tiruan berbentuk DTO `BE-LAB-119`/`121` |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-critical-event-fe69-rules` | **16/16**. Keadaan dan *Tereskalasi n*; urutan; tombol dari `canReport === true` saja; pilihan penerima tanpa duplikat; WhatsApp nonaktif dengan `VAL-203` bila nomor kosong; peran terisi dari pilihan tanpa menimpa ketikan; `VAL-192`..`VAL-195` (termasuk waktu sebelum rilis, toleransi +1 menit); badan `POST` persis (`reportedAt` WIB → UTC, tanpa ruas pelapor, `additionalEventIds` tanpa duplikat); catatan tambahan; pemetaan galat |
| E2E `lab-critical-event.spec.mjs` (dev 3711, API tiruan) | **7/7**. (1) Panel dua kejadian: *Lewat batas waktu*, *Terbuka*, *Batas waktu belum disetel*, pemberitahuan dibaca; *Konfirmasi DPJP* hilang; dialog berpelapor akun login, Natrium tercentang bawaan; simpan kosong → `VAL-192` sekali + `VAL-194`, nol `POST`; laporan lewat pilihan → badan persis (`additionalEventIds: [Natrium]`, tanpa ruas pelapor), pemberitahuan *2 kejadian*, kartu *Tuntas* berisi laporan. (2) Lewat *Laporkan* per kartu, centang dilepas, penerima ketikan + *Lainnya* (keterangan wajib di layar); `422` `VAL-195` tampil di dialog dan isian bertahan; `409` `VAL-191` menutup dialog, kalimat di panel, panel dimuat ulang. (3) Klik ganda → satu `POST`; `403` → *Anda tidak memiliki akses…* tanpa teks server, isian bertahan, kirim ulang berhasil. (4) WhatsApp: dokter tanpa nomor → nonaktif + `VAL-203`; dokter bernomor → tab `wa.me`, `whatsapp-preparation?doctorId=`, *Terkirim* → `{doctorId, outcome: "Sent", note: null}`; dialog tetap terbuka dan nol laporan. (5) *Tambah Catatan*: kosong ditolak di layar, lalu `{content, reason}`. (6) Tanpa `Report` nol tombol; tanpa `Read` panel tidak tampil dan **nol** permintaan `by-order`. (7) Laporan PA: panel + *Lapor Kritis* |
| Kontrol mutasi (HMR, satu per satu) | M1 kejadian tambahan dibuang dari badan → E2E (1) gagal; M2 `canReport` diabaikan → E2E (6) gagal; M3 `409` diperlakukan galat biasa → E2E (2) gagal; M4 WhatsApp aktif tanpa nomor → E2E (4) gagal; M5 dimuat tanpa izin `Read` → E2E (6) gagal; M6 penjaga kirim-ganda (hook + tombol nonaktif) dibuang → E2E (3) gagal. Dipulihkan, tanpa sisa berkas cadangan |
| Tangkapan layar (1280 px, API tiruan) | Panel belum tuntas, dialog (550 px, waktu dan sarana bersisian), blok WhatsApp, kartu tuntas berlaporan + catatan — diperiksa visual |
| Regresi unit seluruh frontend | 6.437 uji, **162 gagal — sama dengan baseline**, seluruhnya modul lain (RWI, Payroll); +16 uji baru lulus |
| Lint berkas baru/berubah | Nol galat; satu peringatan `react-hooks/purity` (`baruSaja`) di `lab-pathology-report-view.jsx` sudah ada sebelum task ini |
| Build `next build` | Lulus (exit 0) |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| `ConfirmModal size="lg"` tidak melebar | Aturan lebar memakai `.region-confirm-modal.modal-lg`, padahal Bootstrap memasang `modal-lg` pada `.modal-dialog`; dialog tetap 430 px. Dialog ini memakai kelas yang sudah ada `region-confirm-modal-wide` (550 px). Komponen bersama tidak diubah — dicatat saja, tanpa task baru |
| `VAL-192` tampil dua kali | Kalimat backend mencakup penerima dan peran. Bila keduanya kosong, kalimatnya tampil sekali di penerima dan peran diberi *Isi peran penerima.*; peran kosong dengan penerima terisi tetap memakai kalimat `VAL-192`. Memilih penerima yang mengisi peran menghapus pesan peran |
| Kirim ganda | `submitting` di state tidak cukup bila dua klik terjadi sebelum render ulang — ditambah penjaga `useRef` (dialog dan catatan tambahan), di samping tombol nonaktif |
| WhatsApp tidak menuntaskan | Sesuai 37.10 butir 9: hasil WhatsApp dicatat sebagai percobaan, dialog tetap terbuka, laporan baca ulang tetap wajib |
| `403` | Kalimat akses tetap tanpa teks server; dialog tidak ditutup agar isian tidak hilang |
| `404` | Diperlakukan seperti `409` (kejadian berubah): dialog ditutup, panel dimuat ulang |

## 4. Di luar cakupan

- Daftar Pantau Kritis — `FE-LAB-70` (jangkar `#lab-critical-events` sudah ada).
- Butir *Kritis belum dilaporkan* pada penyelesaian order — `FE-LAB-71`.

## 5. UAT layar devYoga

Dijalankan 2026-12-15 di devYoga lewat FE dev 3000 dan backend lokal 7184 (build 14 Des 12.00 yang memuat S5; `Runtime__Role=Web` supaya worker SDM tidak menulis ke database, `Seeders__ContinueOnFailure=true` karena migration Pengadaan `20261204…ProcurementContract` belum diterapkan di devYoga), dengan akun asli: Gilang Mahendra (Analis Laboratorium) dan dr. Bima Prasetya, Sp.PK (Kepala Instalasi, satu-satunya pemegang `LAB-VAL-PK`/`LAB-REL-PK`). Data: pesanan **LAB-RSMMC-000002** (PK, pasien RM 00-00-00-13, satu pemeriksaan Kalium), batas kritis Kalium 2,5/6,5 mmol/L disetujui dan berlaku 15 Des 07.00, setelan batas waktu PK v1 (tingkat 1 30 menit ke Kepala Instalasi, tingkat 2 30 menit ke dr. Bima). Hasil akhir dicocokkan dengan kueri baca-saja.

| Langkah | Hasil |
| --- | --- |
| dr. Bima merilis Kalium 7,2 | `BE-LAB-118` membuka kejadian `d86bd64a…` (ber-SLA, dua tingkat); panel tampil di halaman hasil: *1 kejadian belum dilaporkan ke dokter*, ringkasan *Kalium 7,2 mmol/L — di atas batas kritis 6,5*, **Terbuka**, *Dibuka 10.33*, *Batas waktu berikutnya 11.03*, pemberitahuan aplikasi ke dr. Rendy Pangalila (dokter pemesan) *Menunggu*, tombol *Laporkan* |
| Gilang: *Lapor Kritis* | Pelapor *Gilang Mahendra* baca-saja; `recipient-options` `200` dengan keterangan *Jadwal jaga belum tersedia untuk jam ini…*; pilih *dr. Rendy Pangalila — Dokter pemesan* → peran terisi; waktu pelaporan bawaan sekarang, sarana bawaan *Telepon*; centang baca ulang + *Kalium 7,2 mmol/L* |
| *Simpan Laporan* | `POST …/read-back-report` `200`; dialog tertutup, pesan *Laporan baca ulang kejadian kritis tercatat.*; kartu **Tuntas 10.40** berbingkai hijau berisi pelapor, penerima, waktu, sarana, dan teks dibacakan ulang; *Laporkan* hilang, tinggal *Tambah Catatan*; judul panel *Seluruh kejadian sudah dilaporkan* |
| *Tambah Catatan* | Simpan kosong → *Isi dan alasan catatan tambahan wajib diisi.* tanpa `POST`; terisi → `POST …/addenda` `201`, catatan bertanggal tampil di kartu |

Batas: dengan `Runtime__Role=Web` worker pengirim dan eskalasi tidak berjalan, sehingga pemberitahuan aplikasi ke dokter pemesan tetap *Menunggu* dan kolom eskalasi tidak terisi; keduanya tidak teruji di UAT ini. Penolakan `409`/`422` dari backend hanya diuji lewat E2E API tiruan (tidak dipaksakan pada data asli).

**Susulan 2026-12-15 (pekerja hidup).** Eskalasi diuji ulang dengan `Runtime__Role=All` pada LAB-RSMMC-000038/000039:
kartu *Tereskalasi*, keadaan *Tereskalasi 1/2*, kolom *Eskalasi Terakhir*, baris eskalasi di panel, dan status
pemberitahuan *Menunggu* → *Terkirim* tampil sesuai data; laporan baca ulang menghentikan tingkat berikutnya. Rincian:
laporan `BE-LAB-120` 5.1.

**WhatsApp manual dan *Lewat Batas Waktu*.** Pesanan kedua **LAB-RSMMC-000034** (dibuat lewat API superadmin di kunjungan asuransi ENC-RSMMC-00168, pasien Indra Gunawan RM 00-00-00-16; wadah *Blood* diambil/diterima superadmin, dinyatakan layak + dikonfirmasi (pemeriksa dr. Aditya) + mulai diproses oleh Gilang): Kalium 7,4 diisi Gilang lewat layar, divalidasi + dirilis dr. Bima (*Shift tunggal*) → kejadian `a480857a…` terbuka 11.03, batas waktu 11.33, tanpa dokter pemesan.

| Langkah | Hasil |
| --- | --- |
| Gilang: *Lapor Kritis* → pilih dr. Rina Kusuma, Sp.PA (tanpa nomor) | Pilihan penerima 19 dokter aktif (jadwal jaga belum ada); *Kirim WhatsApp* **nonaktif** dengan `VAL-203` *Nomor WhatsApp dokter ini belum tercatat. Laporkan lewat telepon.* |
| Pilih dr. Rendy Pangalila (bernomor) → *Kirim WhatsApp* | `GET …/whatsapp-preparation?doctorId=` `200`; tab baru ke `wa.me/<nomor dr. Rendy>` dengan `opener` terputus; teks *Ada hasil laboratorium kritis untuk pasien Anda (No. order LAB-RSMMC-000034). Mohon segera hubungi Laboratorium.* — tanpa nama pasien dan nilai. Navigasi ke `wa.me` dicegat di peramban uji (satu permintaan, tidak keluar dari mesin) |
| *Terkirim* | `POST …/whatsapp-attempts` `201` badan `{doctorId, outcome: "Sent", note: null}`; *Hasil WhatsApp tercatat: Terkirim.*; dialog tetap terbuka, nol `read-back-report`; sesudah *Batal* kejadian tetap **Terbuka** dan panel memuat pemberitahuan *WhatsApp manual — Terkirim* |
| Menunggu sampai 11.34 | Panel: **Lewat Batas Waktu**, *Batas waktu berikutnya 11.33*, *Laporkan* tetap ada |
| *Lapor Kritis* (dr. Rendy, peran diketik *Dokter jaga*, Telepon, *Kalium 7,4 mmol/L*) | `200` → **Tuntas 11.34**; *Selesaikan* pesanan `200` → *Selesai* |

Temuan tampilan (tidak dijadikan task): baris pemberitahuan percobaan manual tertulis *dr. Rendy Pangalila · WhatsApp
manual · WhatsApp manual Terkirim* — backend mencatat peran `WhatsAppManual` dan saluran `ManualWhatsApp`, dan
`lab-critical-event-rules.js` memberi keduanya label yang sama, sehingga label tampil dua kali. Catatan di luar cakupan: untuk dr. Bima `GET
lab-specimens/by-order` dijawab `403` (jabatan Kepala Instalasi tidak memegang izin spesimen); halaman tetap tampil.

Temuan UAT `FE-LAB-68` PA (2026-12-15, LAB-RSMMC-000036; dicatat, tidak dijadikan task):

- **Gejala.** *Lapor Kritis* yang dibuka di menit yang sama dengan rilis (12.08) ditolak `422` `VAL-195` *Waktu
  pelaporan harus di antara saat hasil dirilis dan saat ini.*
- **Sebab.** `datetime-local` tidak berdetik, sehingga nilai bawaan dikirim sebagai 12.08.00. Pemeriksaan layar
  sengaja membandingkan pada menit yang sama (`Math.floor(opened / 60000)`). Backend (`LabCriticalEventService`)
  menolak `reportedAt < OpenedAt` dengan presisi detik.
- **Akibat.** Pesan server tampil dan dialog tetap terbuka. Diulang pada 12.09 → `200`.
- **Diperbaiki di layar** 2026-12-15 (keputusan Yoga: bulatkan ke atas):
  - Fungsi baru `resolveReportedAtForPayload` di `lab-critical-event-rules.js`, dipakai `buildReadBackPayload`.
  - Waktu yang dikirim dibulatkan ke akhir menit yang dipilih, tidak melewati saat kirim, dan tidak lebih awal dari
    awal menit yang dipilih.
  - Contoh: pada menit rilis yang sedang berjalan, yang terkirim adalah saat kirim, sehingga selalu ≥ saat kejadian
    dibuka.
  - Backend tidak diubah.
- **Verifikasi.**
  - Unit `lab-critical-event-fe69-rules` 17/17, termasuk satu uji baru. Harapan payload lama berubah dari
    `02:45:00.000Z` menjadi `02:45:59.999Z`.
  - Kontrol mutasi: pembulatan dicabut → 2 uji gagal, lalu dipulihkan.
  - Unit Lab-kritis 64/64; E2E `lab-critical-event` + `lab-order-complete-critical` 10/10 (API tiruan, dev 3711).
  - Lint bersih.
  - Diulang di devYoga 2026-12-15 dengan pesanan baru **LAB-RSMMC-000037** (Kalium 7,3; ENC-RSMMC-00168):
    - Gilang mengisi dan menyelesaikan lewat layar; dr. Bima memvalidasi dan merilis (alasan SHIFT-TUNGGAL).
    - Kejadian `73f60b63…` dibuka 14.04.02 WIB; Gilang melapor lewat daftar pantau pukul 14.04.07, menit yang sama.
    - Isian waktu pelaporan bawaan 14.04; yang terkirim `07:04:07.860Z` (saat kirim, ≥ saat dibuka); dulu terkirim
      `07:04:00Z` dan ditolak 422 VAL-195.
    - `POST read-back-report` 200, kejadian *Tuntas*, pesanan diselesaikan (`PUT complete` 200).
