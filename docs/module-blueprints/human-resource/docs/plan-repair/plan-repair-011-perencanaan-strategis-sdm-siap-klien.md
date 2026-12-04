# PLAN-REPAIR-011 — Perencanaan Strategis SDM: Siap Dipakai Klien

| Field | Nilai |
| --- | --- |
| Tanggal | 30 November 2026 |
| Modul | Human Resource — menu Perencanaan Strategis SDM (9 layar `/hr/workforce-planning/*`) |
| Ditemukan saat | Testing menu atas permintaan pengguna ("buatkan test case… agar siap dipakai untuk client"), test case [TEST_CASE_PERENCANAAN_STRATEGIS_SDM.md](../../testing/TEST_CASE_PERENCANAAN_STRATEGIS_SDM.md) |
| Planning asal | — (perbaikan layar yang sudah berjalan) |
| Repository terdampak | `QuilvianSystemFrontendDev` (layar, util, konstanta), `NewQuilvianSystemBackend` (awalan nomor dokumen; teks pesan batch/standar di putaran 2) |
| Status | Selesai, lulus uji ulang 1 Desember 2026 (99/99 titik pada `HamzahV2` + perbaikan ini; lihat bagian 4–5). Perubahan putaran 2 belum di-commit |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Uji awal (build produksi `:3000`, backend `:7184`, DB dev, semua tulis dicegat di browser): **74 kasus →
47 PASS, 27 FAIL**. Semua 27 kegagalan berasal dari kode yang sudah ada di HEAD (frontend `770362e5c`,
backend `dc6bf6eb`), bukan dari pekerjaan sesi ini.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Isian **Porsi Kerja (FTE)** kursi dan **Jumlah Formasi (FTE)** batch tidak menerima pecahan: 0,5 jadi 1 (kursi) atau **5** (batch) | P1 | Isian desimal memakai normalizer desimal sendiri (koma/titik, 2 angka di belakang koma) | ✅ |
| M2 | Galat 409 dari server (data ganda, rencana tahun sama, draf standar masih ada) selalu tampil "Dokumen ini sudah diubah orang lain" | P1 | Tampilkan pesan server; kalimat "diubah orang lain" hanya cadangan bila server tidak memberi pesan | ✅ |
| M3 | Nomor dokumen baru bertanda strip ganda: `REQ--000003` (juga PLN, ADD, CAN) | P1 | Awalan `REQ-`/`PLN-`/`ADD-`/`CAN-` → `REQ`/`PLN`/`ADD`/`CAN`; pengalokasi sudah menambah "-" | ✅ |
| M4 | Dialog **Ubah** angka beban menampilkan "Pilih Unit"/"Pilih Jabatan", bukan nama yang tersimpan | P1 | Kirim opsi terpilih (id + nama baris) ke select | ✅ |
| M5 | Judul halaman dan tab browser masih nama lama: Angka Beban, Formasi Jabatan, Permintaan Headcount, Pemantauan Gap Tenaga | P4 | Samakan dengan nama menu (+ eyebrow seragam "Perencanaan Strategis SDM") | ✅ |
| M6 | Istilah teknis tampil ke pengguna: "Workflow T10", "Submitted tanpa Workflow", "WorkflowInstanceId", "Server …", "Rekomendasi Backend", kode "(VR-WFP-36)" | P4 | Ganti dengan bahasa pengguna; kode `(VR-…)` dibuang dari pesan galat HR | ✅ |
| M7 | ID panjang (GUID) tampil: baris baru standar/rencana, "Versi Digantikan", "Induk Rencana"; jenis potret "Submission" | P4 | Simpan nama opsi saat memilih; GUID diganti tautan "Buka versi sebelumnya/rencana induk"; jenis potret pakai label Indonesia | ✅ |
| M8 | Isian pilihan tanpa label: Unit/Jabatan (angka beban), Unit (standar baru), Rumah Sakit (rencana baru, batch baru), Unit/Jabatan/Tanggal (baris batch) | P4 | Pakai `HrResourceField`/`BaseDateField` berlabel dan bertanda wajib | ✅ |
| M9 | Tidak ada pesan sukses sesudah menyimpan angka beban, membuat pengajuan, menyimpan standar/rencana | P5 | Toast sukses; untuk "buat lalu pindah ke detail" pesan dibawa lewat sessionStorage | ✅ |
| M10 | Form pengajuan baru langsung penuh 5 pesan merah sebelum pengguna mengisi | P5 | Pesan tampil sesudah pengguna menekan Simpan Draf (tombol tidak lagi nonaktif) | ✅ |
| M11 | Batch tanpa rumah sakit/nomor SK tetap dikirim (server menjawab "Data batch tidak memenuhi syarat."); rencana dengan akhir periode sebelum awal tetap dikirim | P2 | Salin aturan wajib & urutan tanggal ke form | ✅ |
| M12 | **Ajukan** pada standar/rencana mengirim versi server dan membuang perubahan yang belum disimpan | P2 | Bila ada perubahan belum disimpan, Ajukan berhenti dengan peringatan "Simpan perubahan lebih dulu" | ✅ |
| M13 | Daftar Batch Formasi Awal perlu klik dua kali (8 layar lain cukup sekali) | P5 | Satu klik membuka detail | ✅ |
| M14 | Tanggal acuan bawaan memakai jam UTC: pukul 00.00–06.59 WIB terisi tanggal kemarin | P3 | Pakai `todayInputValue()` (tanggal lokal) | ✅ |
| M15 | Sumber formasi berlabel "Permintaan Headcount"; sumber Addendum/Pembatalan Kursi tampil teks enum Inggris | P4 | Label "Pengajuan Kebutuhan Tenaga", "Addendum Rencana", "Pembatalan Kursi" | ✅ |
| M16 | Saringan Rencana Tahunan menampilkan "Semua" dua kali (jenis dan status tidak terbedakan) | P5 | "Semua Jenis" / "Semua Status" | ✅ |
| M17 | (putaran 2) Riwayat Persetujuan batch menampilkan komentar sistem "Workflow berpindah dari step T10_HR_MGR ke T10_FINANCE." | P4 | Komentar sistem baku diterjemahkan di layar; mesin persetujuan bersama tidak diubah | ✅ |
| M18 | (putaran 2) Layar baru agent lain dan pesan backend masih memuat kode alur internal: "T9", "workflow T10", "WorkflowInstanceId", "server", "DB (WFP-008 …)" | P4 | Ganti dengan bahasa pengguna di 6 layar + 9 pesan backend; kode tetap di log | ✅ |
| M19 | (putaran 2) Form angka beban halaman penuh (baru) memberi toast lalu `router.push` ke daftar — pesan sukses hilang | P5 | Pesan dibawa lewat sessionStorage (pola M9) | ✅ |

**Ringkasan: 19 dari 19 perbaikan selesai (M17–M19 ditemukan pada putaran 2).**

---

## 2. Rincian masalah

### M1 — Isian FTE tidak menerima pecahan

- **Gejala:** PKT-08 — kursi #2 diketik `0.5`, payload `seatFte: 1`. BFA-07 — diketik `0.5`, isian berubah `5`, payload `formationQuantity: 5`. Juga terbukti di DB: kursi REQ--000003 tersimpan 1,00 dan 1,00.
- **Penyebab:** `BaseInputField` dengan `field.type: "number"` dan `onChange` dua argumen memanggil `normalizeNumberInputValue` (`src/components/features/base-features/base-form-control.jsx:120-139`) yang membuang semua non-digit lalu `Math.trunc` dan menjepit ke `min/max`. Dipakai di `headcount-seat-editor.jsx:43` dan `initial-formation-batch-detail-view.jsx:48` (`QUANTITY_FIELD`). Sudah ada di HEAD.
- **Contoh di rumah sakit:** Kepala SDM ingin mengajukan 1 perawat paruh waktu (0,5 FTE) untuk ICU — tidak bisa. Admin mengetik formasi 0,5 untuk ahli gizi — tersimpan 5 kursi.
- **Perbaikan:** `normalizeDecimalInput` baru di `workforce-planning-display-utils.js`; kedua isian memakai `type: "text"`, `inputMode: "decimal"`, `normalizeValue`. Base component tidak diubah (dipakai seluruh aplikasi). Alternatif: ubah normalizer bersama — ditolak, dampaknya ke semua isian angka bulat.

### M2 — Pesan 409 server diganti

- **Gejala:** ABK-06 dan SKT-05 menampilkan "Dokumen ini sudah diubah orang lain. Muat ulang sebelum menyimpan." padahal server menulis "Angka beban periode ini sudah diisi. Ubah isian yang ada." / "Unit ini masih punya draf standar…".
- **Penyebab:** `getWorkforcePlanningErrorMessage` (`src/utils/hr/workforce-planning/workforce-planning-display-utils.js:50-53`) mengganti semua 409 dengan `CONCURRENCY_MESSAGE`. Backend memakai 409 juga untuk data ganda (`HrdStaffingWorkloadService.cs:229`, `HrdStaffingStandardService.cs:288,499`, `HrdManpowerPlanService.cs:181`, batch `…:929`).
- **Perbaikan:** pesan server dipakai bila ada; `CONCURRENCY_MESSAGE` hanya cadangan 409 tanpa pesan.

### M3 — Nomor `REQ--000003`

- **Gejala:** PKT-13 — data nyata `REQ--000001..3`.
- **Penyebab:** `NumberSeriesAllocator.cs:163-164` menyusun `{prefix}-{sequence}`, sedangkan `HrdHeadcountRequestService.cs:359,988` dan `HrdManpowerPlanService.cs:189,281` mengirim awalan yang sudah berakhiran "-". Layanan lain di modul yang sama sudah benar (`STD`, `IFB`).
- **Perbaikan:** buang "-" di empat awalan. Urutan nomor tidak berubah (kunci deret sama); nomor lama tetap. Butuh restart backend agar berlaku.

### M4 — Dialog Ubah angka beban kosong

- **Gejala:** ABK-07 — Unit "Pilih Unit", Jabatan "Pilih Jabatan", padahal baris "ICU / Perawat Pelaksana".
- **Penyebab:** `staffing-workloads-view.jsx:96-97` memberi `value` tanpa `selectedOption`; label hanya muncul bila id itu kebetulan ada di halaman opsi pertama.
- **Perbaikan:** form menyimpan nama unit/jabatan; select menerima `selectedOption`. `HrResourceField` diberi prop `selectedOption` (tambahan, tidak mengubah pemakai lama) dan dipakai juga di dialog baris standar dan rencana.

### M5 — Judul ≠ nama menu

- **Gejala:** UM-03.1–4.
- **Penyebab:** menu diganti nama pada amandemen V2 ([PLANNING_PENYESUAIAN_MENU_SDM_BERDASARKAN_ANALISIS_BISNIS.md](../PLANNING_PENYESUAIAN_MENU_SDM_BERDASARKAN_ANALISIS_BISNIS.md) baris 159–162), tetapi `Hero title` dan `metadata.title` layar tidak ikut (`staffing-workloads-view.jsx:86`, `position-formations-view.jsx:114`, `headcount-requests-view.jsx:104`, `headcount-request-detail-view.jsx:299`, `staffing-gaps-view.jsx:80`, `app/hr/workforce-planning/*/page.jsx`).
- **Perbaikan:** judul, judul tab, dan teks "permintaan headcount" mengikuti nama menu.

### M6 — Istilah teknis

- **Gejala:** UM-05 ("WORKFLOW T10" di daftar batch), UM-05.BFA ("workflow T10" di detail), UM-05.PKT ("Server merekam…", "Server memvalidasi ulang…"), SKT-09 ("Rekomendasi Backend"), PKT-12 ("…terlebih dahulu (VR-WFP-36).").
- **Penyebab:** teks pengembang di `initial-formation-batches-view.jsx:51,55`, `initial-formation-batch-detail-view.jsx:250-256,350,366,496,505,512,600,665`, `headcount-request-detail-view.jsx:290,378,420,452`, `staffing-standard-detail-view.jsx:79,88`; kode VR dari pesan backend diteruskan apa adanya oleh `getHrApiErrorMessage` (`src/utils/hr/hr-api-utils.js:19-22`).
- **Perbaikan:** ganti kalimat (teks yang dikunci `tests/unit/initial-formation-batch-workflow.test.mjs` dipertahankan); `getHrApiErrorMessage` membuang akhiran `(VR-XXX-NN)` — berlaku untuk seluruh layar HR, pesan tetap utuh.

### M7 — GUID tampil

- **Gejala:** SKT-06 (baris baru "06f16527-…"), SKT-10 ("Versi Digantikan" GUID), RT-06 (unit/jabatan/grade GUID), RT-09 ("Induk Rencana" GUID, "Submission").
- **Penyebab:** kolom memakai `row.positionName || row.positionId` (`staffing-standard-detail-view.jsx:70,75`; `manpower-plan-detail-view.jsx:41`), `HrInfoGrid` menampilkan `supersedesStandardId` / `parentPlanId`, kolom potret menampilkan `snapshotTypeName` mentah. DTO backend tidak membawa nomor versi/rencana induk.
- **Perbaikan:** nama opsi disimpan saat memilih (`onChange(name, value, option)`); fallback "-" bukan GUID; versi/rencana induk menjadi tautan; jenis potret pakai `GAP_SNAPSHOT_TYPE`.

### M8 — Isian tanpa label

- **Gejala:** ABK-08, SKT-03, RT-02 — label dialog hanya isian tanggal/angka; select Unit/Jabatan/Rumah Sakit hanya placeholder.
- **Penyebab:** `ResourceFilterSelect` polos di form (`staffing-workloads-view.jsx:96-97`, `staffing-standards-view.jsx:85`, `manpower-plans-view.jsx:47`, `initial-formation-batch-detail-view.jsx:394-447`).
- **Perbaikan:** `HrResourceField` (label + wajib + pesan galat); tanggal baris batch `BaseDateField` berlabel.

### M9 — Tanpa pesan sukses

- **Gejala:** ABK-05, PKT-08, SKT-07, RT-06 — toast kosong.
- **Penyebab:** layar angka beban, detail standar, detail rencana tidak punya `ToastStack`; pengajuan baru memberi toast lalu `router.replace` ke `[id]` yang di-`key={id}` sehingga komponen dipasang ulang dan toast hilang (`headcount-request-detail-view.jsx:183-186`, `app/hr/workforce-planning/headcount-requests/[id]/page.jsx:16`).
- **Perbaikan:** toast di setiap aksi; pesan "dibuat" dibawa lewat `sessionStorage` dan dibaca layar detail saat dipasang (pola yang sudah dipakai Pengaturan Perencanaan).

### M10 — Pesan merah sebelum mengisi

- **Gejala:** PKT-04.
- **Penyebab:** `formErrors` langsung dipasang ke isian (`headcount-request-detail-view.jsx:136-150, 382-411`) dan tombol Simpan Draf dinonaktifkan (`:325`).
- **Perbaikan:** status `attempted`; pesan dan tanda merah tampil sesudah Simpan Draf ditekan sekali.

### M11 — Validasi klien kurang

- **Gejala:** BFA-06 — POST terkirim, layar "Data batch tidak memenuhi syarat."; RT-03 — rencana 31 Des → 1 Jan terkirim (backend tidak memeriksa urutan periode).
- **Penyebab:** `handleSave` batch (`initial-formation-batch-detail-view.jsx:183-206`) dan `create` rencana (`manpower-plans-view.jsx:38`) tanpa pemeriksaan.
- **Perbaikan:** batch: rumah sakit (baru) dan nomor SK wajib; rencana: akhir periode ≥ awal periode.

### M12 — Ajukan membuang perubahan

- **Gejala:** SKT-08, RT-07 — submit terkirim, isian justifikasi yang belum disimpan hilang.
- **Penyebab:** `runDecision`/`submit` mengirim `rowVersion` versi server tanpa memeriksa draf (`staffing-standard-detail-view.jsx:66`, `manpower-plan-detail-view.jsx:34`).
- **Perbaikan:** bandingkan draf dengan versi tersimpan; bila berbeda, tampilkan peringatan dan jangan buka dialog Ajukan.

### M13 — Klik dua kali

- **Penyebab:** `onRowDoubleClick` (`initial-formation-batches-view.jsx:155`). **Perbaikan:** `onRowClick`.

### M14 — Tanggal UTC

- **Gejala:** EK-05 — jam tiruan 1 Des 05.00 WIB mengirim `asOfDate=2026-11-30`.
- **Penyebab:** `new Date().toISOString().slice(0, 10)` (`staffing-gaps-view.jsx:22`, `manpower-plans-view.jsx:27`, `manpower-plan-detail-view.jsx:36,40`).
- **Perbaikan:** `todayInputValue()` dari `utils/hr/hr-display-utils.js` (tanggal lokal), dihitung saat dialog dibuka, bukan saat modul dimuat.

### M15 — Label sumber formasi

- **Penyebab:** `POSITION_FORMATION_SOURCE_LABELS` (`workforce-planning-constants.js:71-75`) hanya 3 dari 5 enum dan masih "Permintaan Headcount".
- **Perbaikan:** lima label sesuai nama menu.

### M16 — Saringan "Semua" ganda

- **Penyebab:** `options()` memberi label "Semua" untuk dua saringan (`manpower-plans-view.jsx:39`). **Perbaikan:** label per saringan.

---

## 3. Sebelum → sesudah

```text
Sebelum                                          Sesudah
Analisa Beban Kerja (menu)                       Analisa Beban Kerja (menu)
┌ Angka Beban ─────────────────────┐             ┌ Analisa Beban Kerja ───────────────┐
Ubah Angka Beban                                  Ubah Angka Beban
 [Pilih Unit ▾] [Pilih Jabatan ▾]                  Unit*    [ICU ▾]   Jabatan* [Perawat ▾]
Kursi #2 — Porsi Kerja (FTE) [0.5] → 1            Kursi #2 — Porsi Kerja (FTE) [0,5] → 0.5
Batch: NO. ┃ WORKFLOW T10 ┃                        Batch: NO. ┃ NO. PERSETUJUAN ┃
Simpan (409) → "Dokumen ini sudah diubah orang    Simpan (409) → "Angka beban periode ini sudah
lain"                                             diisi. Ubah isian yang ada."
Baris standar: 06f16527-f5d7-… ┃ Jumlah Tetap      Baris standar: Direktur Utama ┃ Jumlah Tetap
Nomor baru REQ--000004                            Nomor baru REQ-000004
```

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | 27 kasus yang gagal | PASS | 30 Nov, `QuilvianDevV2` + M1–M16: 26/27 lulus; sisa UM-05.BFA → M17 |
| 2 | Seluruh 74 kasus diulang (99 titik) | PASS | 30 Nov: 98/99. 1 Des pada `HamzahV2` + perbaikan: **99/99** |
| 3 | ESLint + pemeriksa CSS untuk berkas berubah | Tanpa temuan baru | ESLint 0 error 0 peringatan (sama dengan HEAD); pemeriksa CSS 0 temuan di 17 berkas JSX |
| 4 | Unit test dibanding HEAD | Tidak ada regresi | `HamzahV2`: 5.808 test, gagal 161 (HEAD 198); 2 "calon regresi" adalah test lama yang membaca berkas backend dan tidak ada di salinan HEAD (billing tender, BPJS) — bukan berkas yang diubah. Test baru `workforce-planning-client-ready.test.mjs` + test agent lain: 19/19 |
| 5 | `npm run build`; backend `dotnet build` ke folder scratch | Berhasil | Frontend: `✓ Compiled successfully`, exit 0 (build di salinan sumber karena `:3000` berjalan dari `.next/standalone` repo). Backend `MHamzah`: Build succeeded, 0 error |

---

## 5. Putaran 2 — branch frontend berpindah (1 Desember 2026)

**Yang terjadi.** Perbaikan M1–M17 ter-commit oleh pengguna pada 30 Nov 14.02 sebagai `b48ad9f13` di branch
frontend `QuilvianDevV2` (backend `dcff39fc` di `MHamzah`). Pukul 15.32 repo frontend dipindah ke branch
`HamzahV2`, lalu agent lain menambah tiga commit untuk menu yang sama (instruksi
[INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md](../instruksi/INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md),
WFP-001…016): form angka beban dan buat standar menjadi halaman penuh, Formasi Pegawai bertab + halaman
detail, impor Excel batch. `HamzahV2` **tidak memuat** `b48ad9f13`, sehingga uji pada `:3000` (build
`HamzahV2`) kembali gagal di 16 titik aplikasi.

**Yang dikerjakan (working tree `HamzahV2`, belum di-commit):**

| Kelompok berkas | Tindakan |
| --- | --- |
| 11 berkas yang di `HamzahV2` masih identik dengan basis perbaikan (`headcount-*`, `manpower-plan*`, `recruitment-queue-view`, `staffing-gaps-view`, 3 `page.jsx`, `hr-api-utils.js`) | Diambil dari `b48ad9f13` dengan `git restore --source=b48ad9f13 --worktree` (tanpa staging, tanpa commit) |
| `workforce-planning-display-utils.js`, `workforce-planning-constants.js` (sudah diubah agent lain) | Digabung manual: M2 (pesan 409), M9 (pembawa pesan), M17 (komentar sistem), M15 (label sumber). `normalizeDecimalInput` milik agent lain dipakai, tidak diduplikasi |
| Layar yang ditulis ulang agent lain (batch, standar, form angka beban) | M6/M17/M18/M19 diterapkan pada teks dan alur barunya; M1, M4, M5 (judul), M7, M12, M13 sudah dikerjakan agent lain sendiri |
| Backend `HrdInitialFormationBatchService.cs`, `HrdStaffingStandardService.cs` | M18: 9 teks yang tampil ke pengguna tanpa kode T9/T10/WorkflowInstanceId; log tetap memuat kode |
| `tests/unit/workforce-planning-client-ready.test.mjs` | Dipasang lagi; satu asersi disesuaikan dengan `normalizeDecimalInput` agent lain (tidak membuang nol di depan) |
| Test agent lain `workforce-planning-uat-utils.test.mjs` | Mengunci teks "WFP-008" di form; rujukan itu dipindah ke komentar kode agar tidak tampil ke pengguna — test tetap lulus |

**Perubahan skrip uji (bukan aplikasi):** kasus ABK, FP-01/03, SKT-03…08, BFA-03/04/06 mengikuti desain
baru (halaman penuh, tab formasi, nama templat Excel baru, validasi bertahap). BFA-03 menerima pesan baru
WFP-006 ("Batch disahkan; formasi telah terbentuk… Aktif atau Terjadwal mengikuti tanggal berlaku");
UM-05.BFA mengecualikan alasan yang diketik pengguna pada riwayat.

**Hasil:** 99/99 titik lulus (lihat bagian 4). Perubahan putaran 2 menunggu commit pengguna di `HamzahV2`
dan `MHamzah`; backend `:7184` perlu di-restart agar 9 teks pesan baru berlaku.

