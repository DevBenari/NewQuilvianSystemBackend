# Laporan Perubahan Frontend — `FE-LAB-68`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-68` |
| Judul | Penanda KRITIS pada hasil PK/MB, kondisi kritis pada laporan PA, dan Antrean Validasi |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-68` |
| Trace | `F23-1`, `F23-2`; `AC-403`, `AC-412`..`AC-414` (sisi layar) |
| Contract version | `LAB-API-v1` **`r53`** 48.5 (`/options`) dan 48.7; `VAL-201` |
| Dependency | `BE-LAB-117` (penilai penanda, kondisi PA pada laporan, urutan antrean) — *Selesai — batas verifikasi* di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9d5a242a5` + working tree (belum di-commit) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** 2026-12-15 — unit 18/18 baru (+ satu uji lama diperbarui), E2E 7/7 API tiruan, tujuh kontrol mutasi tertangkap, lint nol galat baru, build lulus. UAT layar devYoga 2026-12-15 lulus untuk **PK, MB, dan PA** (halaman hasil PK, Set Bakteri MB, laporan PA, Antrean Validasi) |

---

## 1. Perubahan

**Layar tidak pernah menghitung sendiri apakah hasil kritis.** Seluruh penanda dibaca dari ruas respons backend
(`isCritical`, dan untuk PA tingkat temuan tersimpan). Backend menilainya saat simpan terhadap batas dan aturan yang
*disetujui dan berlaku saat itu*. Menghitung ulang di layar berarti memakai batas yang mungkin belum disetujui
(`AC-412`) atau yang berlaku sekarang, bukan yang berlaku saat simpan (`AC-413`).

| Berkas | Perubahan |
| --- | --- |
| **Baru** `lab-critical-flag-rules.js` | Aturan murni: `readIsCritical` (hanya `true`), penanda MB `readMicrobiologyCriticalFlags` + `isCriticalIsolate`/`isCriticalSusceptibility`, saring antrean `filterCriticalQueueItems`, aturan kondisi PA (`readCriticalConditionOptions`, `buildCriticalConditionChoices`, `shouldShowCriticalConditions`, `resolveCriticalConditionIdsForPayload`, `toggleCriticalConditionId`) |
| **Baru** `lab-critical-badge.jsx` | Lencana berhuruf **KRITIS** (`StatusBadge` *danger*, `title` penjelas, `data-testid`) — huruf, bukan warna saja |
| `lab-clinical-pathology-result-columns.jsx` + CSS | Kolom nilai tersimpan PK membawa lencana KRITIS bila `isCritical`; penanda rujukan H/L tetap terpisah |
| `use-lab-microbiology-result-editor.jsx` → panel → `lab-microbiology-result-form.jsx` (CRLF dipertahankan) + CSS | Lencana di judul *Input Hasil*, di atas pemilih kuman per isolat, dan di kolom *Kritis* baris kepekaan. Penanda dibaca dari **hasil tersimpan**, bukan dari salinan formulir (bagian 3) |
| `lab-pathology-report-rules.js`, `use-lab-pathology-report.jsx`, `lab-pathology-report-view.jsx`, konstanta + layanan PA, `laboratory-constants.jsx`, CSS | `GET …/lab-pathology-critical-conditions/options`; daftar centang *Kondisi kritis* di bawah *Tingkat temuan* bila tingkatnya Kritis dan ada pilihan; kondisi tersimpan yang tidak berlaku lagi tetap tampil (*tidak berlaku lagi — lepaskan sebelum menyimpan*) supaya dapat dilepas; `criticalConditionIds` dibaca dari laporan dan dikirim pada `PUT` (tingkat lain selalu `[]`); lencana KRITIS di judul *Status Temuan* dari laporan **tersimpan**; daftar kosong → keterangan; gagal muat → peringatan tanpa pesan teknis |
| `use-lab-validation-queue.jsx`, `lab-worklist-constants.jsx`, `lab-worklist-rules.js` (komentar), `lab-worklist-table-columns.jsx`, `lab-validation-queue-view.jsx` | Lencana KRITIS di kolom *Penanda* (di atas penanda rujukan); penyaring **Semua Hasil / Hanya Kritis** di sisi layar (backend tidak punya parameternya — `03-frontend-architecture.md` S5) dengan catatan *halaman ini saja* dan keadaan kosong tersendiri; kunci permintaan dibentuk dari parameter yang dikirim, jadi penyaring tidak memuat ulang; deskripsi tahap menyebut urutan *kritis → cito → paling lama menunggu* |
| `tests/unit/lab-critical-flag-fe68-rules.test.mjs` | **Baru** — 18 uji |
| `tests/unit/lab-pathology-report-fe28-rules.test.mjs` | Daftar kunci badan `PUT` (`AC-150`) ditambah `criticalConditionIds` — ruas kontrak `r53`, bukan ruas turunan |
| `tests/e2e/lab-critical-flag.spec.mjs` | **Baru** — 7 uji (PK 1, MB 1, PA 3, Antrean 2) terhadap API tiruan berbentuk DTO `BE-LAB-117`, enum sebagai **angka** |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-critical-flag-fe68-rules` + `lab-pathology-report-fe28-rules` | **33/33** (18 baru). Lencana dari ruas respons (hanya `true`); MB dikunci isi — id isolat formulir lama tetap cocok, kuman lain dengan antibiotik/hasil sama tidak ikut, interpretasi diubah belum disimpan tidak berlencana; *Hanya Kritis* menyaring tanpa mengurutkan ulang dan tidak masuk parameter backend; pilihan `/options`, kondisi lama tak berlaku ditambahkan, tingkat selain Kritis mengirim `[]` |
| E2E `lab-critical-flag.spec.mjs` (dev 3711, API tiruan) | **7/7**. **PK**: KRITIS hanya pada Kalium kritis, tidak pada Hemoglobin *L* non-kritis. **MB**: sebelum simpan nol lencana; sesudah *Simpan Draft* (respons dengan id isolat **baru**) lencana pemeriksaan, isolat, dan baris Meropenem tampil. **PA**: Kritis → daftar kondisi berketerangan, lencana belum menyala sebelum simpan; simpan tanpa kondisi → `PUT` `criticalConditionIds: []`, pesan `VAL-201` server tampil, pilihan tetap; centang → `[id]`, lencana menyala, kotak tercentang; tingkat diturunkan ke *Perlu Perhatian* → daftar hilang, `PUT` `[]`; kondisi lama tampil untuk dilepas; `/options` gagal → peringatan tanpa *Npgsql timeout*. **Antrean**: dua KRITIS, penanda H/L tetap ada; *Hanya Kritis* menyembunyikan dua butir, urutan dipertahankan, **nol permintaan baru** dan `onlyCritical` tidak pernah terkirim; kembali ke *Semua Hasil*; keadaan kosong *Tidak ada hasil kritis* |
| Kontrol mutasi (HMR, satu per satu) | M1 baris MB dibaca dari salinan formulir (`row.isCritical`) → E2E MB gagal; M2 lencana PK dimatikan → E2E PK gagal; M3 kondisi selalu terkirim walau tingkat bukan Kritis → E2E penurunan tingkat gagal; M4 kunci antrean kembali `filters` → E2E antrean gagal (permintaan baru); M5 kondisi lama tak berlaku dibuang → E2E penurunan tingkat gagal; M6 lencana PA dari formulir, bukan laporan tersimpan → E2E `VAL-201` gagal; M7 penyaring *Hanya Kritis* tidak menyaring → kedua E2E antrean gagal. Dipulihkan dari salinan, tanpa sisa berkas cadangan |
| Tangkapan layar (1280 px, API tiruan) | Set Bakteri MB (KRITIS di kolom *Kritis*), laporan PA (lencana di judul, daftar centang kondisi berbingkai), Antrean (KRITIS di atas H/L) diperiksa visual — rapi |
| Regresi unit seluruh frontend | 6.421 uji, **162 gagal — sama dengan baseline** 162 dari 6.403, seluruhnya modul lain; +18 uji baru lulus |
| Lint berkas baru/berubah | Nol galat; satu peringatan `react-hooks/purity` (`Date.now` di `baruSaja`) di `lab-pathology-report-view.jsx` sudah ada sebelum task ini |
| Build `next build` | Lulus (exit 0) |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| **Penanda MB dikunci isi, bukan id** | Formulir MB hanya diisi ulang bila cap berubah (pemeriksaan, final, buka ulang, **jumlah** isolat), dan backend **mengganti seluruh isolat pada setiap simpan** (`ReplaceIsolatesAsync` → id baru). Membaca `isCritical` dari salinan formulir tertinggal satu simpan; mencocokkan id tidak pernah cocok sesudah simpan. Penanda kini dikunci persis menurut masukan penilai backend: isolat menurut kuman (`IsIsolateCritical`), baris menurut kuman + antibiotik + interpretasi (`IsCritical`). Isian yang diubah belum disimpan tidak cocok, sehingga tidak menyandang penanda yang belum dinilai (M1) |
| *Hanya Kritis* hanya pada halaman yang dimuat | Backend tidak menyediakan parameter penyaring kritis (`r53` 48.7). Karena butir kritis diurutkan paling atas (`LAB-DEC-331`), butir kritis selalu di halaman awal; catatan layar menyatakannya. Jumlah total pada pagination tetap angka backend |
| `VAL-201` tidak ditahan di layar | Kewajiban memilih kondisi ditegakkan backend (simpan dan selesaikan); layar menampilkan kalimat penolakannya di bagian *Tindakan* dan mempertahankan pilihan. Menahan di layar akan menduplikasi aturan *daftar berlaku kosong → boleh tanpa kondisi* yang bisa berubah di antara muat dan simpan |
| Lencana PA dari laporan tersimpan | Memilih *Kritis* tanpa menyimpan tidak menyalakan lencana — sama dengan PK/MB, lencana berarti *backend sudah menilai* (M6) |
| Kondisi tersimpan yang tak berlaku | `PUT` mengganti laporan utuh dan backend menolak kondisi yang tidak berlaku (`VAL-201`). Kondisi itu ditampilkan bertanda supaya dapat dilepas — tanpa itu laporan lama tidak dapat disimpan ulang |
| Uji `AC-150` lama | Uji `FE-LAB-28` mengunci kunci badan `PUT` pada tiga ruas; `r53` 48.7 menambah `criticalConditionIds`. Daftarnya diperbarui dengan catatan; larangan ruas turunan (`issuedAt`, `effectiveAt`, `finalizedAt`) tetap diuji |

## 4. Di luar cakupan

- Panel kejadian kritis dan dialog *Lapor Kritis* — `FE-LAB-69`.
- Daftar Pantau Kritis — `FE-LAB-70`.
- `criticalEvent` pada respons sudah dibaca DTO, tetapi belum ditampilkan; panelnya milik `FE-LAB-69`.

## 5. UAT layar devYoga

Dijalankan 2026-12-15 di devYoga lewat FE dev 3000 dan backend lokal 7184 (build 14 Des 12.00 yang memuat S5; `Runtime__Role=Web` supaya worker SDM tidak menulis ke database, `Seeders__ContinueOnFailure=true` karena migration Pengadaan `20261204…ProcurementContract` belum diterapkan di devYoga), dengan akun asli: Gilang Mahendra (Analis Laboratorium) dan dr. Bima Prasetya, Sp.PK (Kepala Instalasi, satu-satunya pemegang `LAB-VAL-PK`/`LAB-REL-PK`). Data: pesanan **LAB-RSMMC-000002** (PK, pasien RM 00-00-00-13, satu pemeriksaan Kalium), batas kritis Kalium 2,5/6,5 mmol/L disetujui dan berlaku 15 Des 07.00, setelan batas waktu PK v1 (tingkat 1 30 menit ke Kepala Instalasi, tingkat 2 30 menit ke dr. Bima). Hasil akhir dicocokkan dengan kueri baca-saja.

| Langkah | Hasil |
| --- | --- |
| Gilang: Daftar Kerja → *Buka hasil Kalium* → isi `7,2` → *Simpan* | `PUT …/result` `200`, `isCritical: true`; baris menampilkan **H 7,2 KRITIS** (satu lencana) |
| Gilang: *Pemeriksaan Selesai* | `200`; *Menunggu Validasi*, lencana tetap; panel kejadian belum tampil (belum dirilis) |
| dr. Bima: Antrean Validasi | Kalium di urutan pertama (kritis lebih dulu dari Histopatologi 000032) dengan **KRITIS** di atas *H di atas nilai rujukan*; *Hanya Kritis* menyisakan baris Kalium saja tanpa permintaan baru |
| dr. Bima: Validasi → Rilis (*Shift tunggal*) | `200`/`200`; lencana KRITIS bertahan sampai *Dirilis* |

### 5.1 MB dan PA

Lanjutan 2026-12-15, lingkungan sama. Bahan uji disiapkan lewat API dengan akun asli:

- **Aturan kritis MB uji**: *Branhamella catarrhalis* + Ampicillin + **R**. Diajukan dr. Nabila Rahmawati, Sp.MK (DPJP
  Laboratorium), disetujui dr. Bima.
- **Kondisi kritis PA** `UJI-UAT-68` *Keganasan tak terduga (uji UAT 68)*. Diajukan dr. Bima, disetujui superadmin
  sebagai penyetuju kedua.
- Keduanya berlaku sejak 15 Des.

Pesanan uji, keduanya kunjungan asuransi ENC-RSMMC-00168 (RM 00-00-00-16):

- **LAB-RSMMC-000035** (MB, *GO KUL PUS KULTUR GO & RES*, wadah Pus, pemeriksa dr. Nabila).
- **LAB-RSMMC-000036** (PA, *Histopatologi Biopsi Besar*, wadah Biopsi, pemeriksa dr. Citra Maharani, Sp.PA).

**MB**

| Langkah | Hasil |
| --- | --- |
| Gilang: Daftar Kerja → *Buka hasil* → *Input Hasil* (Positif, Definitif, Bakteri, Difusi Cakram) → *Set Bakteri*: *Tambah Isolat* *Branhamella catarrhalis*, baris Ampicillin *Resistant (R)* | Sebelum disimpan nol lencana |
| *Simpan Draft* | `PUT …/result/microbiology` `200`; kolom *Kritis* baris Ampicillin **KRITIS** (R-S terisi `13-17` dari snapshot); judul *Input Hasil* **KRITIS**. Isolat tanpa lencana — benar, aturan berantibiotik menandai baris, bukan isolat |
| *Pemeriksaan Selesai* | `finalize` `200`; *Menunggu Validasi*, lencana tetap |
| dr. Nabila: Antrean Validasi | MB di urutan pertama dengan **KRITIS**, di atas Histopatologi 000032 tanpa lencana; *Hanya Kritis* menyisakan baris MB saja |
| dr. Nabila: Validasi → Rilis (*Shift tunggal*; satu-satunya pemegang `LAB-VAL-MB`/`LAB-REL-MB`) | `200`/`200`; panel kejadian *GO KUL PUS KULTUR GO & RES — hasil uji kepekaan kritis* **Terbuka**, *Batas waktu belum disetel* (setelan batas waktu MB belum ada) |
| Gilang: Daftar Pantau → *Buka hasil kritis* → *Lapor Kritis* | `read-back-report` `200` → **Tuntas**; `PUT …/complete` `200` |

**PA**

| Langkah | Hasil |
| --- | --- |
| dr. Rina Kusuma, Sp.PA: Daftar Kerja → *Buka hasil* (000036) → *Input Hasil*, isi tiga ruas templat | Sebelum *Kritis* dipilih: daftar kondisi tidak tampil, nol lencana |
| *Tingkat temuan* → *Kritis* | Pilihan *Normal / Perlu Perhatian / Kritis*; daftar *Kondisi kritis* tampil berketerangan dengan satu kondisi berlaku `UJI-UAT-68 — Keganasan tak terduga (uji UAT 68)`; lencana belum menyala |
| *Simpan* tanpa centang | `PUT …/pathology-report` `422` dengan `criticalConditionIds: []`; pesan `VAL-201` *Pilih kondisi kritis yang sesuai untuk temuan Kritis.* tampil; pilihan Kritis dan daftar tetap |
| Centang `UJI-UAT-68` → *Simpan* | `200`, `criticalConditionIds: [79988e05…]`; lencana **KRITIS** di *Status Temuan*, kotak tercentang |
| *Selesaikan* | `finalize` `200` |
| dr. Rina: *Validasi*; dr. Citra: *Rilis* (empat mata, tanpa alasan) | `200`/`200`; panel kejadian *Laporan Patologi Anatomi — temuan Kritis: Keganasan tak terduga (uji UAT 68)* **Terbuka** |
| Gilang: Daftar Pantau (kartu *Belum Tuntas* PA 1) → *Lapor Kritis*; `PUT …/complete` | Sebelum laporan `409` `CriticalEventUnreported`; sesudah laporan `200` |

Hasil akhir dicocokkan dengan kueri baca-saja: empat kejadian kritis (PK 000002 dan 000034, MB 000035, PA 000036),
masing-masing satu laporan baca ulang; 000035 dan 000036 *Completed*.

Catatan:

- **Antrean Validasi untuk PA.** Laporan yang sudah divalidasi keluar dari antrean, dan antrean dr. Citra hanya memuat
  000032 tanpa lencana (kasus negatif). Lencana KRITIS butir PA di antrean teruji lewat E2E API tiruan saja. Jalur
  layarnya sama dengan PK/MB (`readIsCritical`).
- **Temuan tampilan, tidak dijadikan task.** Baris antibiotik MB yang baru ditambah dan belum disimpan menampilkan R-S
  `undefined-undefined`, karena pemeriksaan `!== null` meloloskan `undefined`. Sesudah disimpan, kolom itu terisi
  `13-17`.
- **Data uji dipensiunkan** 2026-12-15 12.19 WIB:
  - Aturan MB uji: pensiun diajukan dr. Nabila, disetujui dr. Bima.
  - Kondisi `UJI-UAT-68`: pensiun diajukan dr. Bima, disetujui superadmin.
  - Keduanya kini `isInForce: false`, dan `/options` PA kosong.
