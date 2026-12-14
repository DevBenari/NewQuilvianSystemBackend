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
| Status | **Selesai pada kode** — unit 16/16, E2E 7/7 API tiruan, enam kontrol mutasi tertangkap, lint nol galat baru, build lulus. UAT layar devYoga belum |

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

Belum dijalankan. Butuh kejadian kritis nyata: hasil PK di luar batas kritis yang **disetujui dan berlaku** (Kalium
berlaku 15 Des 2026 07.00) lalu dirilis, sehingga `BE-LAB-118` membuka kejadian; setelan batas waktu PK juga berlaku
15 Des. Akun pelapor: pemegang `LabCriticalEvent : Report`.
