# Laporan Perubahan Frontend — `FE-PBJ-PS-008`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-008` |
| Judul | Pemetaan final submenu |
| Slice | Gerbang akhir roadmap frontend `pemilihan-penyedia` revisi 1 (tanpa nomor gelombang; semula ⛔ `PBJ-OQ-038`) |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Menu 4 dan 6, butir menu 11 dan Pengaturan milik sub-modul ini; `PBJ-FE-001` (dengan pengecualian `PBJ-DEC-105`); `AT-PS-63` |
| Keputusan | **`PBJ-DEC-105`** (pengguna sesi, 3 Desember 2026, `approved`): label usulan menjadi final; 11 nama SOURCE BRD B10 tidak dipakai; menutup `PBJ-OQ-038`. Dicatat di `00-interview-decisions.md` lewat `grill-me` amendment pass |
| Contract version | Set `1.0` — tidak ada perubahan kontrak API, status, izin, atau data |
| Wewenang UI | `PBJ-DEC-105` (nama butir menu), `PBJ-FE-001` (tampil mengikuti hak akses) |
| Dependency | `{PBJ-OQ-038}` ✅ (ditutup `PBJ-DEC-105`), `FE-PBJ-PS-005` ✅, `FE-PBJ-PS-007` ✅ |
| Klasifikasi | `LIGHT` — 2 berkas, hanya komentar rujukan; inti task adalah pembuktian keterjangkauan |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), jawaban pengguna "pakai label usulan sebagai final", 3 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `df22c4e92` (branch `sukmagpV2`; perubahan task ini belum di-commit) |
| Commit backend yang dijadikan rujukan | `2c3460e8` (branch `sukmagp`; build pengguna 2 Desember 2026 15.31) |
| Tanggal | 3 Desember 2026 |
| Status | ✅ Selesai — `AT-PS-63` terbukti: 8 butir menu berlabel final dan 7 layar anak dari layar induknya, 16/16 `PASS` dengan tangkapan layar per butir |

---

## 1. Keadaan yang ditemukan di awal

Sejak `FE-PBJ-PS-001`, butir menu sub-modul ini memakai label usulan dari `03-frontend-architecture.md` bagian 3. Task ini disiapkan untuk mengganti label itu dengan 11 nama submenu SOURCE menu 4 dan 6 (BRD B10), tetapi nama-nama itu tidak tersimpan di repo. Karena itu task tertahan `PBJ-OQ-038`.

Pada 3 Desember 2026 pemilik memilih "pakai label usulan sebagai final". Keputusan itu dicatat sebagai `PBJ-DEC-105`. Akibatnya, butir menu 4 dan 6 menjadi 4 butir, bukan 11.

---

## 2. Proses bisnis dari sisi pengguna

Pengguna menemukan setiap layar pemilihan penyedia dari menu dengan nama yang tetap. Butir yang tampil mengikuti izin di Akses Role.

| Menu | Butir (final) | Layar | Layar anak yang dibuka dari layar ini |
| --- | --- | --- | --- |
| 4. Persiapan Pengadaan | Paket Pengadaan | `-01` Daftar Paket | `-02` Buat Paket (tombol "+ Buat Paket"); `-03` Detail Paket (Buka); dari `-03`: `-08` Perbandingan (tab Penawaran → "Bandingkan & negosiasi") |
| 6. Penawaran & Pemilihan Penyedia | Permintaan Penawaran (RFQ) | `-04` Daftar RFQ | `-05` Detail RFQ (Buka; juga dari tab RFQ `-03`) |
| | Evaluasi Teknis | `-06` Antrean Evaluasi Teknis | `-07` Evaluasi Teknis Paket (Nilai/Buka) |
| | Penetapan Penyedia | `-09` Daftar Penetapan | `-10` Detail Penetapan (Buka; juga dari `-08` sesudah mengajukan, dan Lihat di `-11`) |
| 11. Persetujuan | Persetujuan Paket | `-11` | — |
| Pengaturan Pengadaan | Metode Pengadaan · Jenis Dokumen Paket · Dokumen Wajib Paket | `-12` · `-13` · `-14` | — |
| Permintaan Pengadaan (`perencanaan-permintaan`) | (butir milik sub-modul itu) | Detail PR | `-15` panel Paket Pengadaan, bagi pemegang `ProcurementPackage : ReadSummary` |

Contoh: Teknisi IPSRS yang hanya diberi izin evaluasi teknis melihat menu 6 dengan satu butir, "Evaluasi Teknis".

---

## 3. Perubahan yang dikerjakan

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah (komentar) | Komentar menu 4 dan 6: "Label submenu usulan sampai `PBJ-OQ-038`" → "Label submenu final menurut `PBJ-DEC-105` (menutup `PBJ-OQ-038`, `FE-PBJ-PS-008`)". Label, route, ikon, dan izin tidak berubah |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah (komentar) | Rujukan "label submenu usulan menunggu `PBJ-OQ-038`" → "label submenu final menurut `PBJ-DEC-105`" |

Di luar repository frontend:

- `00-interview-decisions.md`: `PBJ-DEC-105` dicatat, `PBJ-OQ-038` ditutup, pengecualian `PBJ-FE-001` dicatat (skill `grill-me`, amendment pass).
- Laporan ini, roadmap, traceability, dan `MODULE-STATUS.md`.

### Keputusan base component (gerbang keputusan)

| Elemen | Status | Bukti |
| --- | --- | --- |
| Butir menu sidebar | `REUSE` | Struktur `menu-items.jsx` yang ada (`requiredPermission` per butir) |

`UI GATE: PASS` — tidak ada perubahan tampilan.

---

## 4. Endpoint yang dikonsumsi

Tidak ada endpoint baru. Uji memakai endpoint layar yang sudah ada (`FE-PBJ-PS-001`..`007`).

### Delta terhadap kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Cakupan kartu menyebut "11 submenu SOURCE"; yang final 4 butir menu 4 dan 6 | `PBJ-DEC-105`. Kriteria `AT-PS-63` tetap sama (setiap layar terjangkau dari butir berlabel final atau layar induknya) |
| F-2 | `03-frontend-architecture.md` bagian 3 dan 7 masih menyebut label "usulan" dan "menunggu `PBJ-OQ-038`" | Dokumen desain tidak diubah task builder ini. `PBJ-DEC-105` yang berlaku; penyelarasan teks desain diserahkan ke amandemen `design-business-module` bila diperlukan |

---

## 5. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184`, dengan database `QuilvianNewDevSukma`. Skrip ada di scratchpad sesi:

- `ps008_fx.py` — fixture;
- `ps008_pw.cjs` — uji layar;
- `ps008_cleanup.py` — pembersihan.

Tangkapan layar per butir disimpan di `shots/PS008-M*.png` dan `PS008-C7-panel-pr.png`.

**Fixture run `20261203101606`, dibuat lewat API:**

- Aktor `all` (unit Pengadaan) memegang izin baca semua layar pemilihan penyedia, `ProcurementTechnicalEvaluation : Evaluate`, `ProcurementPackage : Create, ReadSummary`, dan baca PR semua unit.
- `PR-000066` disetujui.
- `PKT-000034` dengan evaluator `all`, `RFQ-000027` ditutup, dua penawaran, dan penetapan diajukan.
- Approval uji `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` dikembalikan di `finally`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 2 berkas | exit 0 | `PASS` | keluaran perintah |
| `npm run build` | Tidak dijalankan; perubahan hanya komentar sesudah build pengguna 3 Desember 2026 09.38 (verifikasi kartu task: Playwright per butir menu) | `NOT RUN` | — |
| `M1` "Paket Pengadaan" di "Persiapan Pengadaan" → `-01` | Tautan sidebar berlabel tepat | `PASS` | `PS008-M1-packages.png` |
| `M2` "Permintaan Penawaran (RFQ)" di menu 6 → `-04` | Sesuai | `PASS` | `PS008-M2-rfqs.png` |
| `M3` "Evaluasi Teknis" di menu 6 → `-06` | Sesuai | `PASS` | `PS008-M3-technical-evaluations.png` |
| `M4` "Penetapan Penyedia" di menu 6 → `-09` | Sesuai | `PASS` | `PS008-M4-awards.png` |
| `M5` "Persetujuan Paket" → `-11` | Sesuai | `PASS` | `PS008-M5-packages.png` |
| `M6`..`M8` "Metode Pengadaan", "Jenis Dokumen Paket", "Dokumen Wajib Paket" → `-12`..`-14` | Sesuai | `PASS` | `PS008-M6`..`M8-*.png` |
| `C1` `-03` dari baris `-01` (Buka) | Sesuai | `PASS` | `ps008.pw.results.json` |
| `C2` `-08` dari tab Penawaran `-03` | Sesuai | `PASS` | — |
| `C3` `-02` dari "+ Buat Paket" di `-01` | Sesuai | `PASS` | — |
| `C4` `-05` dari baris `-04` | Sesuai | `PASS` | — |
| `C5` `-07` dari baris `-06` | Sesuai | `PASS` | — |
| `C6` `-10` dari baris `-09` | Sesuai | `PASS` | — |
| `C7` `-15` panel di Detail PR (`PKT-000034` "Menunggu Persetujuan Penetapan"); menu Permintaan Pengadaan tersedia | Sesuai | `PASS` | `PS008-C7-panel-pr.png` |
| `PE` `pageerror` | 0 | `PASS` | — |

Total: **16/16 `PASS`**.

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1, 2 | Skrip berhenti di login | Turbopack panik ("needs to be on project filesystem") sehingga `/login` berputar; lingkungan uji, bukan aplikasi | Dev server dihentikan, `.next/dev` dihapus, dinyalakan ulang |
| 3 | 16/16 `PASS` | — | — |

**Tidak dijalankan:**

- Keterjangkauan dari menu dengan aktor yang izinnya terbatas per butir. Penyaringan butir menurut izin sudah diuji di `FE-PBJ-PS-005` `T12` dan `FE-PBJ-PS-006` `T10`.
- Lebar selain 1600 px.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-63`: setiap layar `-01`..`-15` terjangkau dari butir menu berlabel final atau dari layar induknya; tangkapan layar per butir | Terpenuhi | `M1`..`M8`, `C1`..`C7` |
| DoD: kriteria + laporan | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Nama di BRD B10 tidak dipakai (`PBJ-DEC-105`); dokumen yang menyebut 11 submenu SOURCE (BRD, `03-frontend-architecture.md`) berbeda dengan menu aplikasi sampai diselaraskan (F-2) |
| Masalah yang diketahui | Tidak ada di cakupan task |
| Dependency backend | Tidak ada |
| Perubahan sampingan | `NONE` — `git status --short` frontend memuat 2 berkas (komentar) dari task ini |
| Data uji | `ps008_cleanup.py apply`, atas izin pembersihan data uji 30 November 2026, hapus lunak satu transaksi: 1 paket, 1 penetapan, 1 RFQ dan 2 undangan, 2 penawaran dan barisnya, 1 evaluator, 1 lampiran, 1 PR dan barisnya, 1 barang, 2 profil/kategori vendor, 2 supplier, policy, pegawai, jabatan, 2 unit (kode `-DEL-<run>`), akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket, penetapan, PR, supplier, dan matriks uji aktif; tiga definisi `Wfl` uji `Draft`/tidak aktif |
| Langkah berikutnya | Roadmap frontend `pemilihan-penyedia` lengkap 8/8. Disarankan `verify-module-readiness` untuk sub-modul `pemilihan-penyedia` |
| Status Git | Tidak ada stage/commit/push |
