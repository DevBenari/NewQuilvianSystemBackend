# Laporan Perubahan Frontend — `FE-PBJ-PS-003`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-003` |
| Judul | Persiapan dan persetujuannya |
| Slice | Gelombang 3 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Layar `FE-PBJ-PS-03` (tab Persiapan, Lampiran, Persetujuan) dan `FE-PBJ-PS-11`; `PBJ-DEC-058`, `068`, `072`, `073`, `074`, `079`; `PBJ-ASM-007`; `PBJ-AC-002`, `023`; `AT-PS-11`, `12`, `13`, `15`, `16`; `UAT-PS-03`, `04` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Procurement Package: `PUT /{id}`, `method-suggestion`, `items/{itemId}/criteria`, `evaluators`, `preparation/submit`, `withdraw`, `reopen`, `workflow/synchronize`, `approval`; `-STATE` 1.1 bagian 1; `-VAL` `PBJ-VAL-090`, `124`..`128`, `148`, `149`) |
| Wewenang UI | `PBJ-FE-001` (label "Persetujuan Paket" usulan), `PBJ-FE-003` invariant harga, `PBJ-FE-004`; pembagian tab dan tata letak `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-PS-002` ✅, `BE-PBJ-PS-008` ✅ |
| Klasifikasi | `MEDIUM` — 1 tab baru bergaya form, 2 hook (1 baru), 2 komponen bersama di-EXTEND lewat prop opsional, 1 route dan 1 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 2 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `d8e6d370e` (branch `sukmagpV2`; perubahan `FE-PBJ-PS-001`..`003` belum di-commit) |
| Commit backend yang dijadikan rujukan | `66be13b6` (branch `sukmagp`) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai, 2 Desember 2026 — acceptance criteria (1)–(6) terbukti di layar; pemilih evaluator (delta F-1) teruji 6/6 `PASS` sesudah build pengguna; `dotnet build` dan `npm run build` pengguna berhasil 2 Desember 2026 |

---

## 1. Keadaan yang ditemukan di awal

Detail Paket (`FE-PBJ-PS-002`) baru bisa dibaca: tab Persiapan menampilkan barang dan asal PR, tanpa form. Backend persiapan dan persetujuannya sudah lengkap sejak `BE-PBJ-PS-007`/`008` ✅. Tim Pengadaan belum bisa melakukan langkah-langkah berikut dari layar:

- memilih metode;
- mengisi HPS dan spesifikasi;
- melampirkan dokumen wajib;
- mengajukan persiapan.

Penyetuju juga belum punya layar khusus paket.

---

## 2. Proses bisnis dari sisi pengguna

1. **Menyusun persiapan.** Andi (Tim Pengadaan) membuka paket Draf. Tab Persiapan menampilkan saran metode dari HPS tersimpan, misalnya "Saran dari HPS tersimpan Rp 28.000.000: Penunjukan Langsung (contoh) (sampai Rp 50.000.000)." Andi lalu:
   - mengisi judul, spesifikasi, dan HPS satuan per barang;
   - memilih metode;
   - mengisi kriteria teknis per barang.

   Bila HPS di luar rentang metode yang dipilih, misalnya Rp 28.000.000 dengan Pembandingan Penawaran (di atas Rp 50.000.000), kolom alasan muncul dan wajib diisi. Tanpa alasan, isian itu menampilkan "Nilai HPS di luar rentang metode ini. Tuliskan alasannya." dan tidak ada data yang dikirim.
2. **Checklist dokumen.** Setelah metode disimpan, checklist dokumen wajib terbentuk dari dokumen wajib metode dan jenis pengadaan paket (`PBJ-ASM-007`). Andi mengunggah dokumen di tab Lampiran dengan memilih jenis dokumennya dari daftar. Checklist langsung berubah dari "✗ Belum ada" menjadi "✓ Terlampir".
3. **Mengajukan.** Bila dokumen wajib belum lengkap, server menolak dengan pesan berisi daftar dokumen yang kurang, misalnya "Dokumen wajib belum lengkap: Dasar Harga Perkiraan Sendiri, Kerangka Acuan Kerja / TOR." Pesan itu tetap tampil di bawah kepala paket. Bila lengkap, paket menjadi "Menunggu Persetujuan Persiapan", nomor `PKT-…` terbit, dan tab Persetujuan menampilkan langkahnya.
4. **Memutuskan.** Penyetuju membuka *Persetujuan & Laporan Pengadaan → Persetujuan Paket*, lalu memilih Setujui atau Minta revisi. Penolakan tetap lewat Kotak Masuk Terpadu karena memerlukan alasan baku. Pengaju tidak mendapat tugas atas paketnya sendiri.
5. **Hasil keputusan di layar:**
   - **Disetujui:** paket menjadi "Siap RFQ", HPS disetujui tercatat, dan tombol "Buka ulang persiapan" tersedia.
   - **Dikembalikan:** paket menjadi "Persiapan Dikembalikan" dan form dapat diubah lagi.
   - **Ditolak:** paket menjadi "Ditolak" dan baris PR dilepas.

   Pengaju juga dapat menarik pengajuan yang masih menunggu, dan menyinkronkan ulang status persetujuan.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`package-detail-view.jsx`, `use-package-detail.jsx` (`FE-PBJ-PS-002`); `procurement-attachment-panel.jsx`, `use-procurement-attachments.jsx`, `procurement-approval-panel.jsx`, `procurement-approval-service.js`, `procurement-approval-inbox-view.jsx`, `purchase-request-lines.jsx` (rujukan tabel isian); `confirm-modal.jsx`, `base-form-control.jsx`, `modal-confirm.css`; backend `ProcurementPackagesController.cs`, `ProcurementPackagePreparationService.cs`, `ProcurementPackageApprovalService.cs`, `PackageDtos.cs`, `ProcurementMethodsController.cs`, `ProcurementPackageDocumentTypesController.cs`, `ApprovalInboxController.cs`, `RejectionReasonController.cs`, `EmployeeController.cs`/`EmployeeDtos.cs` (mencari sumber calon evaluator).

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/services/corporate/procurement/package-service.js` | Diubah | Delapan fungsi: `method-suggestion`, `PUT /{id}`, kriteria, evaluator, ajukan (ber-`Idempotency-Key`), tarik, buka ulang, sinkron |
| `src/lib/services/corporate/procurement/sourcing-master-data-service.js` | Diubah | `fetchSourcingMasterOptions` (`GET …/options`) |
| `src/lib/services/corporate/procurement/procurement-approval-service.js` | Diubah | `PBJ_PACKAGE` → `GET /procurement-packages/{id}/approval` |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Jenis dokumen `PBJ_PACKAGE` (Persiapan Paket) dan `PBJ_PACKAGE_AWARD` (Penetapan Penyedia) di Antrean; `PACKAGE_APPROVAL_DOCUMENT_TYPES`; route `packageApprovals` |
| `src/lib/hooks/corporate/procurement/use-package-detail.jsx` | Diubah | Simpan persiapan, simpan kriteria, ajukan (satu kunci idempoten per niat), tarik, buka ulang, sinkron; konstanta status |
| `src/lib/hooks/corporate/procurement/use-package-preparation-form.jsx` | Baru | Form persiapan: pilihan metode (saran ∪ semua metode aktif ∪ metode tersalin), pratinjau HPS, deteksi di luar rentang, galat isian, galat server ke isian |
| `src/components/view/corporate/procurement/sourcing/package-preparation-tab.jsx` | Baru | Tab Persiapan: form (Draf/Dikembalikan + `Update`) atau baca; tabel barang; kriteria teknis; checklist; evaluator |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah | Tab Persiapan, Lampiran, Persetujuan, Riwayat; aksi Ajukan, Tarik, Sinkron, Buka ulang beserta konfirmasi; pesan keadaan per status; pesan tolakan tetap terlihat |
| `src/components/view/corporate/procurement/shared/procurement-attachment-panel.jsx` | Diubah (EXTEND) | Prop opsional `categoryOptions`, `categoryRequired`, `onChanged` |
| `src/lib/hooks/corporate/procurement/use-procurement-attachments.jsx` | Diubah | `withdraw` mengembalikan `true`/`false` |
| `src/components/view/corporate/procurement/approvals/procurement-approval-inbox-view.jsx` | Diubah (EXTEND) | Prop opsional `documentTypes`, `title`, `description`; status tugas dipindah ke bawah Langkah |
| `src/app/corporate/procurement/approvals/packages/page.jsx` | Baru | Layar `-11` Persetujuan Paket |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir "Persetujuan Paket" di "Persetujuan & Laporan Pengadaan" (`ApprovalInbox : Read`) |

Tidak ada stylesheet baru.

### 3.3 Kepatuhan arsitektur frontend

- Tidak ada kotak masuk kedua. Layar `-11` adalah `ProcurementApprovalInboxView` yang dikunci ke jenis `PBJ_PACKAGE`/`PBJ_PACKAGE_AWARD` (`PBJ-DEC-058`).
- Lampiran memakai `ProcurementAttachmentPanel` dan endpoint lampiran bersama; persetujuan memakai `ProcurementApprovalPanel`.
- Form persiapan dipasang ulang setiap `rowVersion` berganti (`key`). Dengan begitu isian selalu berangkat dari data server terbaru, tanpa efek yang menyalin props ke state. Selama ada perubahan yang belum disimpan, aksi yang mengganti versi dikunci: kriteria, tambah/lepas baris, dan ajukan.
- Tanpa Redux slice baru.

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Isian judul, metode, alasan, spesifikasi, HPS, kriteria | `REUSE` | `BaseTextField`, `BaseSelectField`, `BaseTextAreaField`, `BaseInputField` |
| Saran metode, tolakan, pesan keadaan | `REUSE` | `InformationAlert` |
| Konfirmasi ajukan/tarik/buka ulang/lepas | `REUSE` | `ConfirmModal` (`success`/`warning`; alasan wajib untuk buka ulang, opsional untuk tarik) |
| Checklist ✓/✗ | `REUSE` | `StatusBadge` |
| Linimasa persetujuan, riwayat | `REUSE` | `ProcurementApprovalPanel`, `ProcurementHistoryPanel` |
| Tabel barang yang dapat diisi | `COMPOSE` | `styles.lineTable` + `styles.cellField` + base field, sama dengan `purchase-request-lines.jsx` |
| Lampiran dengan kategori dari daftar | `EXTEND` (prop opsional, bawaan tetap) | `ProcurementAttachmentPanel` + `categoryOptions`/`categoryRequired`/`onChanged` |
| Persetujuan Paket | `EXTEND` (prop opsional, bawaan tetap) | `ProcurementApprovalInboxView` + `documentTypes`/`title`/`description` |

Pilihan untuk elemen bukan `REUSE`:

1. **Tabel barang yang dapat diisi.**
   1. `COMPOSE` `lineTable` + base field per sel **(rekomendasi)** — pola baris PR yang sudah berjalan; satu baris per barang memuat isian, kriteria, dan asal PR.
   2. `DataTable` dengan render isian — `DataTable` dirancang untuk daftar berhalaman dan pengurutan; isian di dalamnya belum dipakai modul mana pun.
2. **Kategori lampiran paket.**
   1. `EXTEND` panel dengan `categoryOptions` opsional **(rekomendasi)** — kategori menentukan checklist (`PBJ-ASM-007`), jadi salah ketik berarti dokumen tidak terhitung. Pemakai lama tidak berubah.
   2. Tetap teks bebas — tidak ada perubahan komponen, tetapi Andi harus mengetik kode persis "DASAR_HPS".
3. **Persetujuan Paket.**
   1. `EXTEND` Antrean Persetujuan dengan `documentTypes` **(rekomendasi)** — satu kotak masuk `Wfl` (`PBJ-DEC-058`), aksi dan dialog sama.
   2. View baru — duplikasi kolom, aksi, dan dialog.

`UI GATE: PASS` — tidak ada `NEW`; kedua `EXTEND` hanya menambah prop opsional tanpa mengubah perilaku bawaan.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | "Memuat saran metode...", "Memuat rincian persetujuan...", "Memuat lampiran..." |
| Kosong | Checklist: "Checklist terbentuk setelah metode dipilih dan persiapan disimpan."; evaluator: "Belum ada evaluator." (+ peringatan bila metode wajib evaluasi teknis); kriteria: "Belum ada"; persetujuan: "Belum masuk persetujuan." |
| Isian salah | Judul kosong, alasan kosong saat di luar rentang, HPS negatif → galat di isian tanpa request; 422 `PBJ-VAL-124`/`125`/`126` dari server ditempel ke isiannya |
| Tolakan aksi | 422 `PBJ-VAL-127` (dokumen kurang), 409 `PBJ-VAL-128`/`091`, 403 tarik bukan pengaju → pesan server di bawah kepala paket dan di toast |
| Data basi | 409 `PBJ-VAL-090` → kartu "Data paket sudah diubah orang lain…" + "Muat ulang" |
| Perubahan belum disimpan | "Simpan atau batalkan perubahan persiapan lebih dulu."; tombol kriteria, tambah baris, lepas, dan ajukan nonaktif |
| Pengiriman ganda | Tombol ber-`loading`; ajukan memakai satu `Idempotency-Key` per niat |
| Harga tertutup | Tanpa `ReadPrice`: HPS satuan tidak dapat diisi ("HPS tertutup bagi Anda; HPS satuan tidak dapat diubah."), HPS tampil "—"; lampiran bertanda harga tidak dikirim server |
| Status | Pesan per status: menunggu persetujuan, dikembalikan, siap RFQ, ditolak |
| Hanya baca | Tanpa `Update` atau status bukan Draf/Dikembalikan: tab Persiapan baca saja, lampiran tanpa unggah |

---

## 5. Endpoint yang dikonsumsi

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Procurement Package | `GET /procurement-packages/{id}/method-suggestion` | Saran metode | `ProcurementPackage : Read` |
| | `PUT /procurement-packages/{id}` (`expectedRowVersion`, `title`, `methodId`, `methodDeviationReason`, `items[]`) | Simpan persiapan | `… : Update` (HPS hanya pemegang `ReadPrice`) |
| | `PUT /procurement-packages/{id}/items/{itemId}/criteria` | Kriteria teknis | `… : Update` |
| | `POST /procurement-packages/{id}/preparation/submit` (+ `Idempotency-Key`), `/withdraw`, `/workflow/synchronize` | Ajukan, Tarik, Sinkron | `… : Submit` |
| | `POST /procurement-packages/{id}/preparation/reopen` | Buka ulang | `… : Revise` |
| | `GET /procurement-packages/{id}/approval` | Tab Persetujuan | `… : Read` |
| Procurement Method (master) | `GET /master-data/procurement-methods/options` | Semua metode aktif, termasuk di luar rentang | `ProcurementMethod : Read` (tanpa izin → hanya saran dan metode tersalin) |
| Package Document Type (master) | `GET /master-data/package-document-types/options` | Kategori lampiran | `ProcurementPackageDocumentType : Read` (tanpa izin → butir checklist saja) |
| Attachment (bersama) | `GET/POST /attachments` (`documentType=PBJ_PACKAGE`), tarik | Tab Lampiran | `ProcurementAttachment : Read/Upload` |
| Approval Inbox (`Wfl`) | `GET /approval-inbox?referenceType=PBJ_PACKAGE|PBJ_PACKAGE_AWARD`, `approve`, `request-revision` | Layar `-11` | `ApprovalInbox : Read/Approve/RequestRevision` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | **Sumber calon evaluator.** `PUT /{id}/evaluators` hanya menerima `evaluatorUserIds`; kontrak `PBJ-PS-API` 1.0 tidak menyediakan daftar calon, dan opsi pegawai HR tidak membawa `userId` | **Diputuskan pemilik 2 Desember 2026: endpoint calon evaluator.** Backend: `GET /procurement-packages/{id}/evaluator-options` (amandemen `BE-PBJ-PS-007`, bagian 8 laporannya). Frontend: kartu Evaluator Teknis dengan pilihan "nama · jabatan · unit", tombol Tambah, Lepas, dan tanda "Izin evaluasi sudah dicabut"; setiap perubahan langsung disimpan. Teruji 2 Desember 2026 (`E1`..`E4`, bagian 6) |
| F-2 | Metode di luar rentang hanya dapat dipilih pengguna ber-`ProcurementMethod : Read` | `method-suggestion` hanya mengembalikan metode yang rentangnya mencakup HPS. Daftar lengkap berasal dari master options. Fixture uji memberi izin itu kepada Tim Pengadaan |
| F-3 | Kategori lampiran paket dipilih dari daftar jenis dokumen (prop baru panel lampiran) | Kategori = kode jenis dokumen penentu checklist (`PBJ-ASM-007`) |
| F-4 | Sesudah unggah atau tarik lampiran, paket dimuat ulang | Checklist dihitung server dari lampiran; tanpa muat ulang checklist basi (temuan uji jalan 1) |
| F-5 | Tolak tidak tersedia di layar `-11` | Pola Antrean Persetujuan yang ada: tolak memerlukan alasan baku `Wfl` di Kotak Masuk Terpadu |
| F-6 | Antrean Persetujuan: status tugas pindah ke bawah kolom Langkah, kolom Diajukan/SLA dipersempit | Tombol Setujui terpotong pada 1600 px (temuan uji); berlaku juga untuk Antrean Persetujuan lama karena komponennya sama |
| F-7 | `PBJ_PACKAGE_AWARD` sudah dapat disaring, tetapi tanpa tombol Lihat | Rincian penetapan (`-10`) dibuat `FE-PBJ-PS-006` |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184` (build pengguna 2 Desember 2026 09.42), dengan database `QuilvianNewDevSukma`. Skrip ada di scratchpad sesi:

- `ps003_fx.py` — fixture;
- `ps003_pw.cjs` — uji layar;
- `ps003_layout.cjs` — cek tata letak;
- `ps003_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS003-*.png`.

**Fixture run `20261202101155`, dibuat lewat API:**

- 2 unit dan 5 aktor non-SuperAdmin:
  - `reqI` — pengusul PR;
  - `ver` — verifikator;
  - `appr` — penyetuju;
  - `proc` — Tim Pengadaan berizin harga dan baca master;
  - `noprice` — tanpa `ReadPrice`.
- 5 barang dan 2 PR `APPROVED` lewat alur sebenarnya.
- 5 paket:
  - K kursi roda (Draf);
  - J servis alat jenis Jasa (Draf);
  - R tongkat (diajukan);
  - X troli (diajukan, lalu ditolak lewat API);
  - W kasur (diajukan).
- Approval uji `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` (matriks `SpecificUser` ke `appr`) dan satu alasan penolakan uji `PBJ_PACKAGE`, semuanya **lewat API**.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` berkas yang diubah | exit 0; 0 error. Satu peringatan `react-hooks/set-state-in-effect` di `use-procurement-attachments.jsx` baris 30 adalah kode lama yang tidak diubah | `PASS` | keluaran perintah |
| Grep anti-regresi (hex/`rgb(`, `style={{`, `button`/`select`/`input` mentah, `axios` langsung) | 0 temuan baru; satu `<input type="file" hidden>` milik panel lampiran sudah ada sebelumnya | `PASS` | keluaran perintah |
| `npm run build` | Dijalankan pengguna, dilaporkan berhasil 2 Desember 2026 (`.next/BUILD_ID` 14.12); tidak dijalankan agen | `PASS` (pengguna) | pesan pengguna |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy: test baru tidak wajib` | `NOT RUN` | — |
| `Q1` `AT-PS-11`: K → "Saran dari HPS tersimpan Rp 28.000.000: Penunjukan Langsung (contoh) (sampai Rp 50.000.000)." | Sesuai | `PASS` | `PS003-Q1-saran.png` |
| `Q2` `AT-PS-12` (K): pilih Pembandingan Penawaran → kolom alasan muncul; simpan tanpa alasan → galat di isian, 0 request `PUT`; kembali ke Penunjukan Langsung → kolom alasan hilang; tersimpan; checklist Dasar HPS ✗ | Perilaku sesuai; asersi skrip gagal karena `StatusBadge` menampilkan "Belum Ada" (kapital) | `FAIL` (asersi) → diulang `Q2b` | `PS003-Q2-alasan.png` |
| `Q2b` `AT-PS-12` lanjutan (R, Dikembalikan): tanpa alasan → galat isian; dengan alasan → `PUT` 200, alasan tetap tampil, checklist metode baru terbentuk | Sesuai | `PASS` | `ps003.pw.results.json` |
| `Q3` Kriteria teknis dua butir tersimpan dan tampil di baris barang | Sesuai | `PASS` | — |
| `Q4` Ajukan K tanpa Dasar HPS → 422; "Dokumen wajib belum lengkap: Dasar Harga Perkiraan Sendiri." tetap tampil | Sesuai | `PASS` | — |
| `Q5` Unggah Dasar HPS dengan kategori dari daftar (tombol unggah nonaktif sebelum kategori dipilih) → 200, baris lampiran tampil; **checklist tetap ✗** | Cacat layar ditemukan | `FAIL` → diperbaiki (F-4) | — |
| `Q5b` (J) Unggah Dasar HPS → paket dimuat ulang (`GET` terpantau); checklist Dasar HPS ✓, KAK/TOR ✗ | Sesuai | `PASS` | `PS003-Q5b-checklist.png` |
| `Q6` Ajukan K → "Menunggu Persetujuan Persiapan", nomor `PKT-000022`, linimasa "1. Penyetuju persiapan paket — Berjalan" | Sesuai | `PASS` | `PS003-Q6-diajukan.png` |
| `Q7` `AT-PS-16` pengaju (`proc`) membuka Persetujuan Paket: menu tampil, tidak ada tugas untuk `PKT-000022` | Sesuai | `PASS` | — |
| `Q8` Penyetuju melihat tugas "Persiapan Paket PKT-000022"; Setujui K; Minta revisi R dengan alasan | Sesuai | `PASS` | `PS003-Q8-antrean.png` |
| `Q9` `AT-PS-15`/`UAT-PS-03`: K "Siap RFQ" + "HPS Disetujui Rp 28.000.000" + tombol Buka ulang; R "Persiapan Dikembalikan" + pesan + form dapat diubah; X "Ditolak" + "Baris permintaan sudah dilepas…" + tab Persetujuan "Ditolak" | Sesuai | `PASS` | `PS003-Q9-disetujui.png`, `PS003-Q9-ditolak.png` |
| `Q10` Tarik pengajuan W → Draf | Sesuai | `PASS` | — |
| `Q11` Buka ulang K dengan alasan → Draf, form dapat diubah | Sesuai | `PASS` | — |
| `Q12` `AT-PS-13`/`UAT-PS-04` (J, Jasa): checklist memuat KAK_TOR; ajukan → "Dokumen wajib belum lengkap: Dasar Harga Perkiraan Sendiri, Kerangka Acuan Kerja / TOR." | Sesuai | `PASS` | `PS003-Q12-kak-tor.png` |
| `Q13` Kriteria (6): lampiran Dasar HPS R tampil bagi pengaju (1 baris) dan **tidak** tampil bagi `noprice` ("Belum ada lampiran."); `noprice` melihat "HPS tertutup bagi Anda" | Sesuai | `PASS` | `PS003-Q13-tanpa-harga.png` |
| `L1` Persetujuan Paket sesudah F-6: tombol aksi terakhir berakhir di x = 1555 px (lebar layar 1600) | Sesuai | `PASS` | `PS003-L1-antrean-lebar.png` |
| `PE` `pageerror` | 0 di ketiga jalan | `PASS` | — |

Total hasil terakhir per skenario: **17/17 `PASS`** (`Q1`, `Q2b`, `Q3`, `Q4`, `Q5b`, `Q6`..`Q13`, `L1`, `PE`; `Q2` dan `Q5` digantikan `Q2b` dan `Q5b`).

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 (`Q1`..`Q13`) | 12/14 | `Q2`: asersi huruf kecil vs "Belum Ada". `Q5`: checklist tidak diperbarui sesudah unggah (cacat) | F-4: `onChanged` di panel lampiran → detail dimuat ulang. Label metode contoh tidak lagi mencetak "(contoh)" dua kali; galat alasan dibersihkan saat metode diganti |
| 2 (`Q2b`, `Q5b`) | `Q5b` `PASS`; `Q2b` `FAIL` (asersi mengharapkan ✗, padahal W sudah berlampiran Dasar HPS dari fixture); sempat salah menjalankan `Q1`/`Q2` karena pencocokan nama skenario | Pemilih skenario memakai pencocokan persis; asersi `Q2b` diperbaiki |
| 3 (`Q2b` di R) | `PASS` | — | — |
| Tata letak | Tombol Setujui terpotong di Persetujuan Paket | — | F-6, dicek `L1` `PASS` |

Uji manual: `PASS`.

**Uji pemilih evaluator (delta F-1), 2 Desember 2026.** Backend build pengguna 14.18 (memuat amandemen `BE-PBJ-PS-007`), `next dev` dari source yang sama dengan `npm run build` pengguna 14.12. Skrip scratchpad `ps003b_fx.py`, `ps003b_pw.cjs` (fase 1 dan 2), `ps003b_revoke.py`, `ps003b_reset.py`, `ps003b_cleanup.py`. Fixture run `20261202142146` lewat API: 3 unit; 6 aktor:

- `reqI`, `ver`, `appr` — alur PR;
- `proc` — Tim Pengadaan, `ProcurementPackage : Update`;
- `eval` — unit IPSRS, jabatan berizin `ProcurementTechnicalEvaluation : Evaluate`;
- `other` — hanya `ProcurementPackage : Read`.

Satu PR `APPROVED` lewat alur sebenarnya dan satu paket Draf K. Approval uji `PBJ-PR` dikembalikan di `finally`.

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `E1` `GET /{id}/evaluator-options` sebagai `proc`: 1 calon `TEST-PBJ PS003B eval` (unit IPSRS, jabatan eval, `isAssigned=false`, `hasEvaluatePermission=true`); akun `other` (tanpa izin) dan `proc` (pengaju) tidak ada | Sesuai | `PASS` | `ps003b.pw.results.json` |
| `E2` Akun `other` tanpa `ProcurementPackage : Update` → 403; `search=ps003b ev` hanya mengembalikan nama yang cocok | Sesuai | `PASS` | — |
| `E3` Kartu Evaluator Teknis: opsi "TEST-PBJ PS003B eval · … eval … · … IPSRS …"; pilih + Tambah → toast "Evaluator ditambahkan", baris "… · ditugaskan TEST-PBJ PS003B proc, 02 Des 2026, 14.24"; calon itu tidak ditawarkan lagi (0 opsi) | Sesuai (jalan 2) | `PASS` | `PS003-E3-evaluator.png` |
| `E4` Izin `Evaluate` jabatan eval dicabut lewat API Akses Role: API mengembalikan evaluator tersimpan dengan `isAssigned=true`, `hasEvaluatePermission=false`; kartu menampilkan tanda "Izin evaluasi sudah dicabut"; Lepas → "Belum ada evaluator." dan akun tidak lagi ditawarkan | Sesuai | `PASS` | `ps003b.pw.results.json` |
| `PE1`, `PE2` `pageerror` | 0 | `PASS` | — |

Riwayat jalan: jalan 1 `E1`, `E2` `PASS`, lalu skrip berhenti di `E3` sesudah Tambah berhasil. Penyebabnya, kartu dipasang ulang saat detail dimuat ulang sehingga id pemicu pilihan berganti, dan skrip mengklik id lama. Ini kesalahan skrip, bukan cacat layar. Evaluator dikosongkan lewat API (`ps003b_reset.py`), skrip membaca ulang id, lalu jalan 2 `E1`..`E3` `PASS` dan fase 2 `E4` `PASS`. Total pemilih evaluator **6/6 `PASS`**.

Data uji: `ps003b_cleanup.py apply` (hapus lunak satu transaksi): 2 baris evaluator, 1 paket beserta barang dan sumbernya, 1 PR dan barisnya, 1 barang katalog, 22 policy, 6 pegawai, 6 jabatan, 3 unit (kode `-DEL-<run>`), 6 akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket, evaluator, unit, dan matriks uji aktif; `PBJ-PR` `Draft`/tidak aktif.

**Tidak dijalankan:**

- Tes unit.
- Lebar layar selain 1600 px.
- Tombol "Sinkronkan persetujuan" hanya diperiksa tampil saat menunggu persetujuan; aksinya tidak dipanggil, karena tidak ada hasil `Wfl` yang gagal diterapkan.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Saran metode tampil dari HPS (`AT-PS-11`) | Terpenuhi | `Q1` |
| (2) Metode di luar rentang tanpa alasan → galat di isian (`AT-PS-12`) | Terpenuhi | `Q2b` (+ `Q2` perilaku) |
| (3) Jasa tanpa KAK/TOR → daftar dokumen kurang (`AT-PS-13`, `UAT-PS-04`) | Terpenuhi | `Q12` |
| (4) Disetujui, dikembalikan, ditolak terbaca di layar (`AT-PS-15`, `UAT-PS-03`) | Terpenuhi | `Q8`, `Q9` |
| (5) Pengaju tidak mendapat tugas persetujuan (`AT-PS-16`) | Terpenuhi | `Q7` |
| (6) Lampiran Dasar HPS tidak tampil bagi pengguna tanpa `ReadPrice` | Terpenuhi | `Q13` |
| Cakupan: evaluator dapat ditetapkan | Terpenuhi | F-1; `E1`..`E4` |
| `npm run build` | Terpenuhi | Build pengguna 2 Desember 2026 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Keputusan F-1 | Diputuskan 2 Desember 2026: endpoint calon evaluator (rekomendasi). Dikodekan di backend dan frontend; `E1`..`E4` `PASS` 2 Desember 2026 |
| Masalah yang diketahui | `PBJ_PACKAGE_AWARD` belum punya tombol Lihat (F-7). Server belum menolak evaluator yang bukan calon (lihat risiko amandemen `BE-PBJ-PS-007`) |
| Dependency backend | Tidak ada untuk kriteria (1)–(6); pemilih evaluator memakai amandemen `BE-PBJ-PS-007` (`GET /{id}/evaluator-options`) ✅ 2 Desember 2026 |
| Perubahan sampingan | Antrean Persetujuan lama ikut berubah tata letaknya (F-6), sengaja. `git status --short` frontend memuat entri `FE-PBJ-PS-001`..`003` (belum di-commit) |
| Data uji | `ps003_cleanup.py apply`, atas izin pembersihan data uji 30 November 2026. **API:** R ditarik dari persetujuan; 2 matriks uji `PBJ-PKT-PERSIAPAN` dinonaktifkan dan definisinya kembali `Draft`/tidak aktif (`PBJ-PR` sudah dikembalikan saat fixture); alasan penolakan uji dinonaktifkan. **SQL (hapus lunak, satu transaksi):** 5 paket, 5 barang dan 5 sumber paket, 5 lampiran, 2 kriteria, 6 butir checklist, 5 baris PR, 2 PR, 5 barang katalog, 35 policy, 5 pegawai, 5 jabatan, 2 unit (kode `-DEL-<run>`), 5 akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket, PR, matriks uji, dan alasan uji yang aktif |
| Langkah berikutnya | `FE-PBJ-PS-005` (evaluasi teknis). Amandemen `api-contract.md` untuk `evaluator-options` oleh pemilik desain |
| Status Git | Tidak ada stage/commit/push |
