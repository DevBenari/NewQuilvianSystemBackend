# Laporan Perubahan Frontend — `FE-PBJ-PS-006`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-006` |
| Judul | Perbandingan, negosiasi, penetapan |
| Slice | Gelombang 5 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Layar `FE-PBJ-PS-08`, `-09`, `-10`; tab Penetapan `-03`; jenis penetapan di `-11`; menu 6 butir "Penetapan Penyedia"; `PBJ-ASM-005`; `PBJ-DEC-070`, `073`, `076`, `078`, `084`, `085`, `093`; `AT-PS-34`, `40`, `41`, `55`, `65`; `UAT-PS-09`, `10` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Procurement Quotation `comparison`/`negotiations`, §Package Award; `-VAL` `PBJ-VAL-090`, `128`, `131`, `137`..`143`, `146`, `148`) + amandemen `BE-PBJ-PS-013` (`GET /procurement-package-awards/{id}/approval`, keputusan pemilik 2 Desember 2026) |
| Wewenang UI | `PBJ-FE-001` (label "Penetapan Penyedia" usulan sampai `PBJ-OQ-038`), `PBJ-FE-003` (harga tertutup tanpa `ReadPrice`), `PBJ-FE-004`; tata letak `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-PS-004` ✅, `BE-PBJ-PS-013` ✅ (amandemen ✅ 2 Desember 2026) |
| Klasifikasi | `HEAVY` — 3 layar baru, tab baru di Detail Paket, 2 form, 3 hook, 1 service baru + 2 diperluas, amandemen backend kecil |
| Task mode | `CROSS-REPO` (tulis frontend; amandemen backend atas keputusan pemilik; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 2 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `d8e6d370e` (branch `sukmagpV2`; perubahan `FE-PBJ-PS-001`..`006` belum di-commit) |
| Commit backend yang dijadikan rujukan | `66be13b6` (branch `sukmagp`); jalan 1–2 memakai build pengguna 14.18 (belum memuat amandemen), jalan 3 memakai build pengguna 15.31 (memuat amandemen) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai, 2 Desember 2026 — kriteria (1)–(7) terbukti di layar; uji ulang penuh sesudah `dotnet build` dan `npm run build` pengguna 15/15 `PASS` |

---

## 1. Keadaan yang ditemukan di awal

Backend perbandingan, negosiasi (`BE-PBJ-PS-012` ✅), dan penetapan (`BE-PBJ-PS-013` ✅) sudah lengkap. Paket berhenti di status Evaluasi tanpa jalan lanjut dari layar. Antrean Persetujuan Paket (`-11`) sudah menerima jenis `PBJ_PACKAGE_AWARD`, tetapi tugasnya belum punya tombol Lihat (`FE-PBJ-PS-003` F-7).

Pemeriksaan kontrak menemukan dua celah:

1. Linimasa persetujuan penetapan belum ada endpoint-nya. Kontrak 1.0 tidak memuatnya, sedangkan kartu task meminta "langkah tambahan tampil di linimasa".
2. Daftar penetapan tidak punya saringan paket, padahal arsitektur frontend bagian 4.3 menyebut `?packageId=`.

---

## 2. Proses bisnis dari sisi pengguna

Contoh dari uji: paket `PKT-000027` kursi roda 10 unit, HPS Rp 28.000.000, tiga penawaran dengan PPN 11%.

1. **Membandingkan.** Dari tab Penawaran Detail Paket, "Bandingkan & negosiasi" membuka Perbandingan Penawaran. Tabelnya memuat:
   - peringkat;
   - vendor dan nomor RFQ;
   - sah dan layak;
   - evaluasi teknis (Lulus / Tidak lulus / Belum lengkap / Tidak wajib);
   - total akhir termasuk PPN dan selisih terhadap HPS.

   Vendor A Rp 27.750.000 (peringkat 1, ★ Terendah, −Rp 250.000). Vendor B Rp 29.415.000 dan Vendor C Rp 29.970.000 bertanda "Di atas HPS".
2. **Negosiasi.** "Negosiasi" pada baris Vendor B membuka form putaran: waktu, peserta, ringkasan, dan harga baru sebelum pajak per barang.
   - Harga yang naik ditolak di layar: "Harga hasil negosiasi tidak boleh lebih tinggi dari harga sebelumnya."
   - Turun ke Rp 2.450.000 → total Rp 27.195.000; Vendor B menjadi peringkat 1 ★, Vendor A peringkat 2.
   - "Rincian" menampilkan harga ditawarkan, harga terkini, dan riwayat putaran.
   - Berita acara diunggah di tab Lampiran Detail RFQ (jenis Berita Acara Negosiasi).
3. **Mengajukan penetapan.** "Ajukan penetapan" membuka form: pilih penawaran yang sah dan lulus evaluasi. Isian alasan muncul hanya bila kondisinya berlaku:
   - bukan terendah;
   - di atas HPS ("Penetapan di atas HPS mendapat langkah persetujuan tambahan.");
   - vendor dibatasi.

   Tanpa alasan, layar menolak dengan pesan yang sama dengan server. Sesudah diajukan, layar pindah ke Detail Penetapan.
4. **Persetujuan.** Penyetuju membuka Persetujuan Paket, memilih jenis "Penetapan Penyedia", lalu Setujui, Minta revisi, atau Lihat (membuka Detail Penetapan).
   - Dikembalikan → pengaju "Ajukan ulang", boleh mengganti penawaran. Contoh: Vendor A diganti Vendor B yang kini terendah, tanpa alasan.
   - Disetujui → penetapan "Disetujui", paket "Penyedia Ditetapkan", komitmen pagu IGD · Operasional · Umum · 2027 Rp 27.195.000 Aktif.
5. **Tarik dan cabut.** Pengaju dapat menarik pengajuan yang menunggu. Pemegang `Revoke` (Manajer) dapat mencabut penetapan disetujui sebelum nomor PO dengan alasan → "Dicabut", komitmen "Dilepas", paket kembali Evaluasi. Tim Pengadaan tanpa `Revoke` tidak melihat tombolnya.
6. **Keuangan.** Daftar Penetapan menampilkan nilai penetapan (Rp 27.195.000). Detail penetapan menampilkan peringkat tersimpan tanpa angka harga dan HPS "—". Perbandingan penawaran tertutup (403, tombolnya tidak tampil).

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

**Backend:**

- `ProcurementQuotationsController.cs`, `QuotationDtos.cs` (perbandingan, negosiasi);
- `ProcurementQuotationService.cs` (aturan negosiasi `PBJ-VAL-137`/`138`, waktu, peserta);
- `ProcurementPackageAwardsController.cs`, `AwardDtos.cs`;
- `ProcurementAwardService.cs`: urutan aturan `139`→`140`→`143`→`131`→`141`→`142`; status; tarik hanya pengaju; cabut sebelum PO; cakupan per paket;
- `ProcurementPackageService.cs` (cakupan unit, `ReadAllUnits`);
- `ProcurementApprovalTimelineService.cs`;
- `ProcurementSourcingAccessProvider.cs`;
- definisi `Wfl` `PBJ-PKT-PENETAPAN` (dua langkah, `PBJ_OVER_HPS`) dan `PBJ-PAGU`.

**Frontend:**

- `rfq-detail-view.jsx`, `quotation-list.jsx`, `quotation-form.jsx` (`FE-PBJ-PS-004`);
- `procurement-approval-panel.jsx`, `procurement-approval-inbox-view.jsx` (`FE-PBJ-PS-003`);
- `package-detail-view.jsx`, `package-sourcing-tabs.jsx`;
- `procurement-list-filter.jsx`, `confirm-modal.jsx`, `status-badge.jsx`, `information-alert.jsx`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/services/corporate/procurement/award-service.js` | Baru | Metadata, daftar, detail, riwayat, ajukan, ajukan ulang, tarik, cabut, sinkron ulang |
| `src/lib/services/corporate/procurement/quotation-service.js` | Diubah | `fetchQuotationComparison`, `recordNegotiation` |
| `src/lib/services/corporate/procurement/procurement-approval-service.js` | Diubah | Linimasa `PBJ_PACKAGE_AWARD` → `/procurement-package-awards/{id}/approval` |
| `src/lib/hooks/corporate/procurement/use-package-comparison.jsx` | Baru | Perbandingan + ringkasan penetapan paket; negosiasi; ajukan penetapan |
| `src/lib/hooks/corporate/procurement/use-award-list.jsx` | Baru | Daftar penetapan + pilihan status dan tahun dari metadata |
| `src/lib/hooks/corporate/procurement/use-award-detail.jsx` | Baru | Detail, riwayat, tarik, cabut, ajukan ulang (perbandingan dimuat saat dibutuhkan), sinkron ulang, `stale` |
| `src/components/view/corporate/procurement/sourcing/quotation-comparison-view.jsx` | Baru | Layar `-08` |
| `src/components/view/corporate/procurement/sourcing/negotiation-form.jsx` | Baru | Form putaran negosiasi + `NegotiationHistory` |
| `src/components/view/corporate/procurement/sourcing/award-submit-form.jsx` | Baru | Form ajukan/ajukan ulang penetapan dengan alasan bersyarat |
| `src/components/view/corporate/procurement/sourcing/award-list-view.jsx` | Baru | Layar `-09` |
| `src/components/view/corporate/procurement/sourcing/award-detail-view.jsx` | Baru | Layar `-10`: ringkasan, peringkat tersimpan, komitmen pagu, tab Persetujuan (linimasa) dan Riwayat |
| `src/components/view/corporate/procurement/sourcing/package-sourcing-tabs.jsx` | Diubah | Tombol "Bandingkan & negosiasi" di tab Penawaran; `PackageAwardTab` baru |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah | Tab Penetapan (`ProcurementPackageAward : Read`) |
| `src/components/view/corporate/procurement/sourcing/quotation-list.jsx` | Diubah | `QuotationLines` diekspor + `children` opsional (riwayat negosiasi); perilaku daftar penawaran tetap |
| `src/app/corporate/procurement/sourcing/packages/[slug]/comparison/page.jsx`, `awards/page.jsx`, `awards/[slug]/page.jsx` | Baru | Entry point `-08`, `-09`, `-10` (token bukan GUID → 404) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Menu 6 → butir "Penetapan Penyedia" (`ProcurementPackageAward : Read`) |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint dan route `awards`; Lihat `PBJ_PACKAGE_AWARD` → `-10`; `NOT_REQUIRED` "Tidak wajib"; label riwayat `REVOKE`, `NOT_APPLIED`, `APPLY_FAILED` |

Amandemen backend (keputusan pemilik): lihat laporan `BE-PBJ-PS-013` bagian 8.

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Hero, baris filter, tabel daftar, paginasi | `REUSE` | `Hero`, `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl`, `DataTable`, `Pagination` |
| Tabel perbandingan, peringkat tersimpan, komitmen, tab Penetapan | `REUSE` | `DataTable` `pagination={false}` |
| Tanda status, keabsahan, kelayakan | `REUSE` | `ProcurementStatusBadge` (`award`, `package`, `technicalEvaluation`), `QuotationValidityBadges`, `StatusBadge` |
| Isian form | `REUSE` | `BaseSelectField`, `BaseDateTimeField` (+ `showNowButton`), `BaseTextField`, `BaseTextAreaField`, `BaseInputField` |
| Tarik, cabut | `REUSE` | `ConfirmModal` (`warning`/`danger`; alasan wajib untuk cabut) |
| Linimasa persetujuan | `REUSE` | `ProcurementApprovalPanel` (jenis `PBJ_PACKAGE_AWARD`) |
| Riwayat | `REUSE` | `ProcurementHistoryPanel` |
| Rincian harga + riwayat negosiasi | `EXTEND` | `QuotationLines` (`FE-PBJ-PS-004`) diekspor dengan `children` opsional; tanpa `children` perilakunya sama |
| Tabel harga baru per barang, riwayat putaran | `COMPOSE` | `lineTable` + base field per sel (pola `quotation-form.jsx`) |
| Tab Ringkasan / Persetujuan / Riwayat | `COMPOSE` | `styles.tabs` + `BaseButton role="tab"` |

Pilihan untuk elemen bukan `REUSE`:

1. **Rincian dan riwayat negosiasi.**
   1. Ekspor `QuotationLines` dengan `children` opsional **(rekomendasi)**. Satu tampilan harga untuk Detail RFQ dan Perbandingan; tanpa `children`, Detail RFQ tidak berubah.
   2. Salin tabel rincian ke layar perbandingan. Kode ganda dan tampilan bisa berbeda kelak.
2. **Form harga negosiasi.**
   1. `lineTable` + `BaseInputField` per baris **(rekomendasi)**, pola form penawaran.
   2. `DataTable` dengan sel isian: belum dipakai modul mana pun untuk isian.
3. **Form ajukan penetapan.** Kartu di layar Perbandingan **(rekomendasi)**, karena datanya (peringkat, HPS, kelayakan) sudah ada di sana. Alternatifnya rute terpisah yang memuat ulang perbandingan.

`UI GATE: PASS` — tidak ada `NEW`. `EXTEND` hanya pada komponen bersama modul sendiri (`QuotationLines`), tanpa mengubah perilaku bawaan.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | "Memuat perbandingan penawaran..."; "Mengambil data penetapan..."; "Memuat penetapan..."; "Memuat rincian penawaran..." |
| Kosong | "Belum ada penawaran yang sah."; "Belum ada penetapan."; "Peringkat tidak tersimpan."; "Belum ada komitmen pagu."; "Belum ada negosiasi."; "Belum ada penawaran yang sah dan lulus evaluasi." |
| Gagal | Pesan server + "Coba lagi"; "Penetapan tidak ditemukan." + "Kembali ke daftar" |
| Isian salah | Harga naik (`PBJ-VAL-137`), harga ≤ 0, peserta/ringkasan/waktu kosong, tanpa harga baru; tanpa penawaran dipilih; alasan bukan terendah (`142`), di atas HPS (`141`), vendor dibatasi (`131`) → galat di isian, tanpa request |
| Tolakan server | 422 `139`/`140`/`143` dan galat lain → pesan di form + toast; kode `141`/`142`/`131` ditandai di isiannya |
| Status paket | Bukan Evaluasi → "Negosiasi dan pengajuan penetapan hanya saat paket berstatus Evaluasi…"; penetapan hidup → "Paket sudah punya penetapan …" + "Buka penetapan", tombol Ajukan tidak tampil |
| Minimum penawaran | Tanda "Minimum penawaran sah terpenuhi/belum terpenuhi"; peringatan di form ajukan |
| Status penetapan | Pesan per status (menunggu, dikembalikan, disetujui, ditolak, ditarik, dicabut, tidak dapat diterapkan) |
| Belum dapat diterapkan | `applyError` + "Sinkronkan persetujuan" |
| Data basi | 409 `PBJ-VAL-090` → kartu "Data penetapan sudah diubah orang lain…" + "Muat ulang" |
| Harga tertutup | Tanpa `ReadPrice`: total, HPS, peringkat "—"; form ajukan menampilkan alasan harga sebagai opsional dan server yang memeriksa |
| Izin | Negosiasi = `ProcurementQuotation : Negotiate` + izin harga; Ajukan/Tarik/Ajukan ulang/Sinkron = `ProcurementPackageAward : Submit`; Cabut = `Revoke` dan hanya sebelum nomor PO; Perbandingan = `ProcurementQuotation : Read`; tab Penetapan dan menu = `ProcurementPackageAward : Read` |

---

## 5. Endpoint yang dikonsumsi

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Procurement Quotation | `GET /procurement-quotations/comparison?packageId=` | `-08`, form ajukan ulang | `ProcurementQuotation : Read` |
| | `GET /procurement-quotations/{id}` | Rincian, form negosiasi | `… : Read` |
| | `POST /procurement-quotations/{id}/negotiations` | Catat negosiasi | `… : Negotiate` |
| Package Award | `GET /procurement-package-awards/filters/metadata`, `GET /procurement-package-awards` | `-09`, tab Penetapan | `ProcurementPackageAward : Read` |
| | `GET /{id}`, `GET /{id}/history`, `GET /{id}/approval` (amandemen) | `-10` | `… : Read` |
| | `POST /`, `POST /{id}/resubmit`, `POST /{id}/withdraw`, `POST /{id}/workflow/synchronize` | Ajukan, ajukan ulang, tarik, sinkron | `… : Submit` |
| | `POST /{id}/revoke` | Cabut | `… : Revoke` |
| Procurement Package | `GET /procurement-packages/{id}` | Ringkasan penetapan terakhir paket di `-08` | `ProcurementPackage : Read` |
| Approval Inbox | `GET`/`POST approval-inbox` (`referenceType=PBJ_PACKAGE_AWARD`) | `-11` (layar `FE-PBJ-PS-003`) | `ApprovalInbox : *` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Linimasa persetujuan penetapan tidak ada di kontrak 1.0 | **Diputuskan pemilik 2 Desember 2026: amandemen `BE-PBJ-PS-013`** — `GET /procurement-package-awards/{id}/approval`. Uji menunggu `dotnet build` |
| F-2 | Daftar penetapan tanpa saringan `packageId` (arsitektur bagian 4.3 menyebutnya; kontrak 1.0 hanya status dan tahun) | Tab Penetapan mencari dengan nomor paket (`search`, 100 baris) lalu menyaring `packageId` di layar. Tanpa perubahan backend |
| F-3 | Layar `-11` menyaring satu jenis dokumen; bawaannya Persiapan Paket | Penyetuju memilih "Penetapan Penyedia" pada saringan Jenis dokumen (perilaku `FE-PBJ-PS-003`). Tombol Lihat kini membuka `-10` (menutup `FE-PBJ-PS-003` F-7) |
| F-4 | Form ajukan penetapan berada di layar Perbandingan, bukan rute `-10` terpisah | `DEV_DISCRETION`; Detail Penetapan (`-10`) menjadi layar sesudah diajukan, tempat ajukan ulang |
| F-5 | Berita acara negosiasi | Diunggah lewat tab Lampiran Detail RFQ (jenis Berita Acara Negosiasi tahap Negosiasi); form negosiasi tidak punya unggah sendiri |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184`, dengan database `QuilvianNewDevSukma`. Jalan 1 memakai build pengguna 2 Desember 2026 14.18, yang **belum** memuat amandemen. Skrip ada di scratchpad sesi:

- `ps006_fx.py` — fixture;
- `ps006_pw.cjs` — uji layar;
- `ps006_layout.cjs` — cek tata letak;
- `ps006_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS006-*.png`.

**Fixture run `20261202150804`, dibuat lewat API:**

- 3 unit dan 6 aktor non-SuperAdmin:
  - `reqI`, `ver` — alur PR;
  - `appr` — penyetuju: kotak masuk, baca paket dan penetapan;
  - `proc` — Tim Pengadaan, termasuk `Negotiate` dan `ProcurementPackageAward : Read, Submit`;
  - `mgr` — `ProcurementPackageAward : Read, Revoke`;
  - `fin` — Keuangan: `ProcurementPackageAward : Read`, `ProcurementPackage : Read, ReadAllUnits` tanpa `ReadPrice`, pagu.
- Pagu IGD 2027 · Operasional · Umum Rp 100.000.000 disetujui lewat `Wfl` uji `PBJ-PAGU`.
- Paket `PKT-000027` sampai Evaluasi lewat alur sebenarnya.
- `RFQ-000021` dengan tiga penawaran.
- Approval uji `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PAGU` dikembalikan di `finally`. `PBJ-PKT-PENETAPAN` (dua langkah) aktif selama uji, lalu dikembalikan oleh `ps006_cleanup.py`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 19 berkas | exit 0, 0 error, 0 warning | `PASS` | keluaran perintah |
| Grep anti-regresi (hex/`rgb(`, `style={{`, `button`/`select`/`input` mentah, `axios` langsung) | 0 temuan; 2 `<table>` = pola `lineTable` | `PASS` | keluaran perintah |
| `npm run build` | Dijalankan pengguna, dilaporkan berhasil 2 Desember 2026 (`.next/BUILD_ID` 15.23, sesudah berkas task terakhir 15.14); tidak dijalankan agen | `PASS` (pengguna) | pesan pengguna |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy` | `NOT RUN` | — |
| `T1` Tab Penawaran → "Bandingkan & negosiasi" → `-08`: V1 peringkat 1 ★ Rp 27.750.000 (−Rp 250.000); V2 +Rp 1.415.000 dan V3 di atas HPS; HPS Rp 28.000.000 | Sesuai | `PASS` | `PS006-T1-perbandingan.png` |
| `T2` `AT-PS-34`: harga naik 2.700.000 → galat di isian, 0 request; turun 2.450.000 → V2 1 putaran, peringkat 1 ★ Rp 27.195.000; V1 peringkat 2 | Sesuai | `PASS` | `PS006-T2-negosiasi.png` |
| `T3` Rincian V2: ditawarkan Rp 2.650.000, terkini Rp 2.450.000; riwayat "Rp 2.650.000 → Rp 2.450.000" + peserta | Sesuai | `PASS` | `ps006.pw.results.json` |
| `T4` `AT-PS-41`/`UAT-PS-10`: V1 bukan terendah tanpa alasan → "Vendor ini bukan penawar terendah. Tuliskan alasan memilihnya.", 0 request; isian alasan HPS tidak muncul | Sesuai | `PASS` | — |
| `T5` `AT-PS-40`: V3 di atas HPS tanpa alasan HPS → galat isian, 0 request; dengan alasan → `-10` Menunggu Persetujuan, Di atas HPS, Bukan terendah, V3 Dipilih di peringkat tersimpan; linimasa dua langkah | Galat dan pengajuan sesuai; linimasa "Rincian persetujuan gagal dimuat." (404, build lama tanpa amandemen) | `FAIL` → `PASS` di jalan 3 | `PS006-T5-di-atas-hps.png` |
| `T6` Tarik pengajuan → Ditarik; paket Evaluasi | Sesuai | `PASS` | — |
| `T7` `-11`: tugas "Penetapan Penyedia PKT-000027" dengan Lihat; Minta revisi → Dikembalikan; Ajukan ulang dengan V2 (terendah, 0 isian alasan) → pengajuan ke-2 | Sesuai (jalan 2) | `PASS` | — |
| `T8` `UAT-PS-09`: Setujui → Disetujui, paket "Penyedia Ditetapkan", komitmen IGD · Operasional · Umum · 2027 Rp 27.195.000 Aktif; `AT-PS-55`: Tim Pengadaan tanpa `Revoke` tidak melihat Cabut | Sesuai | `PASS` | `PS006-T8-disetujui.png` |
| `T9` `AT-PS-55`: Manajer (`Revoke`) mencabut dengan alasan → Dicabut, komitmen "Dilepas", paket Evaluasi | Sesuai | `PASS` | — |
| `T10` `-09`: butir menu; 2 penetapan paket; `AT-PS-65`: 7 kontrol filter satu baris (selisih 1 px) | Sesuai | `PASS` | `PS006-T10-daftar.png` |
| `T11` Tab Penetapan `-03`: Vendor C Ditarik, Vendor B Dicabut + "Ajukan penetapan" | Sesuai | `PASS` | — |
| `T12` Keuangan: `-09` nilai Rp 27.195.000; `-10` peringkat tanpa angka, HPS "—"; perbandingan 403 dan tombolnya tidak tampil | Sesuai | `PASS` | `PS006-T12-keuangan.png` |
| `L1` Lebar 1600 px: `-08`, `-09`, `-10` tanpa wadah bergulir menyamping | `-08` dan `-09` sempat meluap (cacat F-6); sesudah kolom digabung: 0 luapan | `FAIL` → diperbaiki → `PASS` | `PS006-L1-*.png` |
| `PE` `pageerror` | 0 | `PASS` | — |

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 | `T1`..`T4`, `T6` `PASS`; `T5` `FAIL` (linimasa 404); skrip berhenti di `T7` | `T5`: backend belum dibangun ulang dengan amandemen. `T7`: skrip tidak memilih jenis "Penetapan Penyedia" di `-11` (F-3) | Skrip memilih jenis dokumen |
| 2 (`T7`..`T12`, `PE`) | `PASS` | — | — |
| Tata letak | Tabel `-08` bergulir menyamping (tombol Negosiasi menggeser kolom Peringkat/Vendor keluar layar); `-09` meluap 53 px; tanda "Tidak wajib" merah; peringkat tersimpan tidak urut | Cacat layar F-6 | Kolom digabung (Sah · Layak; Total · Selisih HPS; negosiasi di bawah vendor; tahun di bawah paket; catatan di bawah vendor); "Tidak wajib" bernada info; peringkat diurutkan. `L1` `PASS` |


**Jalan 3 — uji ulang penuh sesudah build pengguna 2 Desember 2026** (backend 15.31 dengan amandemen `BE-PBJ-PS-013`, frontend 15.23). Fixture baru run `20261202153519` (`PKT-000028`, `RFQ-000022`), susunan sama dengan jalan 1.

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `T1`..`T4` | Sama dengan jalan 1; kolom tabel sesudah perbaikan F-6 ("Sah · Layak", "negosiasi 1 putaran" di bawah vendor) | `PASS` | `PS006-T1-perbandingan.png`, `PS006-T2-negosiasi.png` |
| `T5` `AT-PS-40` | Galat alasan HPS tanpa request; diajukan → Menunggu Persetujuan, Di atas HPS, Bukan terendah; tab Persetujuan: "1. Penyetuju penetapan penyedia — Berjalan", "2. Persetujuan nilai melebihi HPS — Menunggu giliran" | `PASS` | `PS006-T5-di-atas-hps.png` |
| `T6`..`T12`, `PE` | Sama dengan jalan 1 dan 2 (tarik; minta revisi → ajukan ulang V2; setujui → Penyedia Ditetapkan + komitmen Rp 27.195.000; cabut oleh Manajer → komitmen dilepas; `-09` satu baris filter selisih 1 px; tab Penetapan; Keuangan tanpa angka harga, perbandingan 403; 0 `pageerror`) | `PASS` | `ps006.pw.results.json` |
| `L1` Lebar 1600 px | `-08`, `-09`, `-10` tanpa wadah bergulir menyamping | `PASS` | `PS006-L1-*.png` |
| `A1`..`A5` API amandemen | `GET /procurement-package-awards/{id}/approval`: penetapan di atas HPS → 200, dua langkah; pengajuan ulang di bawah HPS → 200, satu langkah; tanpa `ProcurementPackageAward : Read` → 403; id tidak ada → 404; lampiran `PBJ_PACKAGE_AWARD` → 200 daftar kosong | `PASS` | `ps006.api.results.json` |

Total hasil terakhir: **15/15 `PASS`** (`T1`..`T12`, `L1`, `PE`, dan `A1`..`A5` sebagai satu kelompok API).

**Tidak dijalankan:**

- Tes unit.
- Sinkron ulang (`applyError`): pagu uji sudah ada sehingga penetapan langsung diterapkan.
- 409 `PBJ-VAL-090` dari layar.
- Lebar selain 1600 px.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Harga negosiasi naik → galat (`AT-PS-34`) | Terpenuhi | `T2` |
| (2) Di atas HPS tanpa alasan → galat; dengan alasan → langkah tambahan tampil di linimasa (`AT-PS-40`) | Terpenuhi | `T5` jalan 3; API `A1`, `A2` |
| (3) Bukan terendah tanpa alasan → galat (`AT-PS-41`, `UAT-PS-10`) | Terpenuhi | `T4` |
| (4) Disetujui → paket "Ditetapkan" (`UAT-PS-09`) | Terpenuhi | `T8` |
| (5) Cabut hanya tampil bagi pemegang `Revoke` (`AT-PS-55`) | Terpenuhi | `T8`, `T9` |
| (6) Keuangan melihat nilai penetapan di `-09` tanpa rincian penawaran | Terpenuhi | `T12` |
| (7) `AT-PS-65` untuk `-09` | Terpenuhi | `T10` |
| `npm run build` | Terpenuhi | Build pengguna 2 Desember 2026 15.23 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Keputusan F-1 | Amandemen `BE-PBJ-PS-013` (pemilik, 2 Desember 2026); kontrak `api-contract.md` perlu amandemen oleh pemilik desain |
| Masalah yang diketahui | Tab Penetapan Detail Paket bergantung pada pencarian nomor paket (F-2); paket tanpa nomor tidak punya penetapan, jadi tidak terdampak |
| Dependency backend | Amandemen `BE-PBJ-PS-013` ✅ (build pengguna 15.31, uji `A1`..`A5`) |
| Perubahan sampingan | `procurement-approval-service.js` dan `PROCUREMENT_DOCUMENT_TYPES` (Lihat penetapan di `-11`) — sengaja, menutup `FE-PBJ-PS-003` F-7. `git status --short` frontend memuat entri `FE-PBJ-PS-001`..`006` (belum di-commit) |
| Data uji | `ps006_cleanup.py apply` (run `20261202150804`), atas izin pembersihan data uji 30 November 2026. **API:** `PBJ-PKT-PENETAPAN` dan matriksnya dikembalikan (`Draft`/tidak aktif). **SQL** (hapus lunak satu transaksi): 1 paket, 2 penetapan, 1 komitmen, 1 pagu, 1 RFQ dan 3 undangan, 3 penawaran dan 3 barisnya, 1 negosiasi dan barisnya, 1 lampiran, 1 PR, 1 barang, 3 profil/kategori vendor, 3 supplier, 55 policy, 6 pegawai, 6 jabatan, 3 unit (kode `-DEL-<run>`), 6 akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket, penetapan, pagu, komitmen, supplier, dan matriks uji aktif; empat definisi `Wfl` uji `Draft`/tidak aktif. Jalan 3 (run `20261202153519`) dibersihkan dengan cara dan jumlah yang sama, hasil SELECT sama |
| Langkah berikutnya | `FE-PBJ-PS-007` (nomor PO, pecah, batal, panel di Detail PR). Amandemen `api-contract.md` untuk `GET /procurement-package-awards/{id}/approval` oleh pemilik desain |
| Status Git | Tidak ada stage/commit/push |
