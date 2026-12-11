# Test Case — Menu Tata Kelola & Kepatuhan

| Field | Nilai |
| --- | --- |
| Tanggal disusun | Rabu, 2 Desember 2026 |
| Menu | Sumber Daya Manusia › **Tata Kelola & Kepatuhan** — 4 sub-menu, 29 layar: Kompetensi & Kredensial (7), Pemantauan Kinerja Klinis (5), Hubungan Industrial & Terminasi (9), Kesehatan & Keselamatan Kerja RS / K3RS (8) |
| Tujuan | Menilai kesiapan go-live: semua layar terbuka, alur tidak buntu, isi kiriman sesuai DTO backend, form menolak isian salah seperti backend, izin per peran benar, galat tampil sebagai pesan yang dimengerti petugas |
| Dipakai untuk | (1) uji otomatis agen di Chrome headed (CDP 9346) dan API langsung, (2) lembar UAT — kolom "Langkah" dan "Hasil yang diharapkan" bisa diikuti penguji manusia |
| Lingkungan | Frontend `http://localhost:3000` (`next dev` milik pengguna, branch `HamzahV2`, HEAD `e74de8cab`), backend `https://localhost:7184` (milik pengguna, `bin/Debug`, branch `MHamzah`, HEAD `3583d289`), DB dev `QuilvianNewDevHamzah` |
| Perbaikan terkait | [PLAN-REPAIR-018](../docs/plan-repair/plan-repair-018-tata-kelola-kepatuhan-siap-go-live.md) |
| Status | **Lulus** per 3 Desember 2026 sesudah PLAN-REPAIR-018 putaran 1–2 (bagian 5–6) |

## 1. Cakupan

| Sub-menu | Layar (label menu → alamat) | Sumber data backend |
| --- | --- | --- |
| Kompetensi & Kredensial | Data STR/ SIP `/corporate/hrd/credentialing/psv` | `v1/corporate/hrd/credentialing/licenses/*` |
| | Sertifikasi Kompetensi `/corporate/hrd/learning/certificates` (layar bersama "Registri Portofolio e-Sertifikat") | `v1/corporate/hrd/learning/certificates/*` |
| | Persyaratan Jabatan `/hr/master-data/competency` | `v1/.../master-data/competencies` |
| | Status Kredensial `/corporate/hrd/credentialing/peer-review` | `credentialing/applications/peer-review-worklist` |
| | Masa Berlaku Kewenangan `/corporate/hrd/credentialing/recredentialing-cycle` | `credentialing/recredentialing/cycles` |
| | Kalkulator Rapor Komposit 3 Tahun `/corporate/hrd/credentialing/recred-composite-scorecard` | `recredentialing/scorecards/{id}`, `verdicts`, `override-tier` |
| | Konsol Sinkronisasi SIMRS EMR `/corporate/hrd/credentialing/recred-simrs-sync` | `recredentialing/simrs-sync/audit-logs`, `dispatch-simrs` |
| Pemantauan Kinerja Klinis | Dashboard Rapor Kinerja Klinis (OPPE) `/corporate/hrd/performance/clinical-oppe` | `clinical-performance/oppe/*` |
| | Manajemen Periode & Matriks OPPE `/corporate/hrd/performance/oppe-periods` | `oppe/periods`, `oppe/metric-catalogs` |
| | Pusat Deteksi Pemicu FPPE `/corporate/hrd/performance/fppe-triggers` | `fppe/triggers/feed`, `fppe/engagements` |
| | Pemantauan Proctoring FPPE `/corporate/hrd/performance/fppe-proctoring` | `fppe/engagements/{id}`, `case-logs` |
| | Sidang Pleno Putusan FPPE `/corporate/hrd/performance/fppe-conclusions` | `fppe/engagements/{id}/conclude`, `sync-privilege` |
| Hubungan Industrial & Terminasi | Dasbor `/hrd/relations/dashboard`; Tindak Disiplin `/hrd/relations/sanctions`; Pelanggaran `/hrd/relations/incidents`; Riwayat Penyelesaian `/hrd/relations/sanctions/history`; Skorsing `/hrd/relations/suspensions`; Pengaduan & Whistleblowing `/hrd/relations/grievance`; Bipartit `/hrd/relations/bipartite`; PHK & Pesangon `/hrd/relations/separations`; Exit Clearance `/hr/exit-clearance` | `v1/hrd/disciplinary/*`, `grievances/*`, `bipartite/forums`, `separations`, `lifecycle-management/exit-clearances` |
| K3RS | Dasbor `/hrd/occupational-health/dashboard`; Rekam Kesehatan `/records`; Pembatasan Tugas `/restrictions`; Tertusuk Jarum `/needlestick`; Imunisasi `/vaccinations`; Surveilans TLD `/surveillance`; MCU `/mcu`; KAK/PAK `/injuries` | `v1/hrd/occupational-health/*` |

Di luar cakupan: layar pegawai di Ruang Kerja Saya (keluhan saya, lapor tertusuk jarum mandiri, kesehatan saya di portal), wizard pengajuan kredensial di portal, konsol Direktur SPK/RKK, registri kewenangan klinis.

## 2. Akun, data, dan aturan uji

| Hal | Keterangan |
| --- | --- |
| Akun admin | `superadmin` — semua izin, **tanpa** data pegawai |
| Akun tanpa izin modul | `bukanAtasan_nonAdmin` (Dewi Anggraeni) — pegawai biasa |
| Data DB dev saat uji | Hampir kosong: lisensi STR/SIP 0, periode/rapor OPPE 0, penugasan FPPE 0, permohonan kredensial 0, K3RS 0 di semua tabel; hanya 2 insiden disiplin + 2 BAP + 2 SP (data UAT 23 Nov) dan data master (6 jenis lisensi, 8 jenis sertifikasi, 9 jenis sanksi, 3 kompetensi). Alur yang butuh data diuji dengan GET tiruan berbentuk DTO backend |
| Tombol simpan/kirim | **Tidak menulis DB.** Setiap POST/PUT/DELETE dari browser yang tidak ditiru diblokir (418). Uji API langsung memakai ID acak / isian salah agar ditolak sebelum simpan |
| Gagal otomatis | 5xx, galat JavaScript halaman, teks "Request failed with status code" |
| Skrip | `QuilvianSystemFrontendDev/test-with-agy/scripts/tkk-1202-*.mjs`; screenshot `test-with-agy/screenshots/tkk-1202/` |

Prioritas: **P0** layar terbuka / data benar / alur tidak buntu · **P1** aturan bisnis, izin, isi kiriman · **P2** validasi "data ngasal" · **P4** tampilan & bahasa · **P5** kenyamanan.

## 3. Test case

### 3.1 Umum (semua layar)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 | P0 | Login `superadmin`, buka 29 alamat; klik tiap tab dan tombol "+" di hero | Semua terbuka tanpa galat/5xx; modal terbuka |
| UM-02 | P1 | Login `bukanAtasan_nonAdmin`; lihat sidebar; ketik langsung 29 alamat | Grup tidak tampil; tiap layar menolak dengan pesan ("tidak memiliki hak …"), bukan layar kosong |
| UM-03 | P4 | Buka 16 modal form utama | Lebar ≥ 600 px, label & catatan rata kiri (pola `hrStyles.formModal`) |
| UM-04 | P4 | Baca judul & eyebrow 29 layar | Judul = label menu; eyebrow seragam "Sumber Daya Manusia › Tata Kelola & Kepatuhan"; tanpa kata server/backend; tanpa kode aturan (VR-…) |
| UM-05 | P4 | Lebar 390 px | Tidak ada elemen yang membuat halaman bergeser ke samping |

### 3.2 API langsung (`tkk-1202-02-api.mjs`)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| API-01–27 | P0 | GET daftar tiap layar | 200 |
| API-30–43 | P1 | GET rincian dengan ID acak (lisensi, rapor komposit, rapor OPPE, penugasan FPPE, insiden, pesangon, rekam klinis, kelaikan, validasi jadwal, BPJS JKK, kesehatan saya) | 404 dengan pesan (atau 200 kosong untuk riwayat); **bukan 500**, bukan data karangan |
| API-50–101 | P1 | POST/PUT isian salah atau ID acak ke 40 aksi tulis | 400/404/422 dengan pesan, tanpa simpan; **bukan 500**, bukan 201 |

### 3.3 Alur layar

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| K01 | P0 | Data STR/ SIP | Buka layar | Daftar STR/SIP seluruh tenaga kesehatan tampil (saring jenis, status PSV, radar); tidak perlu memilih orang satu per satu |
| K02 | P1 | Data STR/ SIP | Daftarkan SIP → isi "Nomor Praktik di Faskes" | Pilihan SIP-1 / SIP-2 / SIP-3 (aturan backend), bukan teks bebas |
| K03 | P1 | Data STR/ SIP | Catat PSV, data tidak cocok, tanpa catatan | Simpan nonaktif + pesan catatan wajib |
| K04 | P0 | Status Kredensial | Login petugas SDM (izin `SpkRkkIssuance : Read`, bukan Mitra Bestari) | Daftar permohonan kredensial beserta status tampil; Mitra Bestari tetap melihat worklist penilaiannya |
| K05 | P1 | Kalkulator Rapor Komposit | Pilih dokter yang tidak ada / sahkan putusan untuk profil fiktif | 404 "profil tidak ditemukan"; tidak ada putusan tersimpan |
| O01 | P0 | Dashboard OPPE | Komite membuka layar | Daftar rapor OPPE per periode (dokter, KSM, skor, status) tampil; klik baris membuka rapor |
| O02 | P0 | Dashboard OPPE | Buka rapor yang ada | Rapor tampil (bukan 500) |
| O03 | P0 | Pemantauan Proctoring FPPE | Buka dari menu | Daftar penugasan FPPE tampil; klik baris membuka rincian (bukan layar kosong) |
| O04 | P0 | Sidang Pleno FPPE | Buka dari menu | Daftar penugasan yang siap/menunggu pleno tampil; rincian terbuka (bukan 500) |
| R01 | P0 | Pelanggaran | Buka daftar | Kolom Pegawai (nama + nomor) tampil |
| R02 | P2 | Pelanggaran | Laporkan insiden, uraian "Terlambat." | Simpan nonaktif + pesan minimal 50 karakter |
| R03 | P2 | Pelanggaran | Waktu kejadian besok | Simpan nonaktif + pesan tidak boleh di masa depan |
| R04 | P2 | Pelanggaran › Mulai Investigasi | Tim pemeriksa 1 nama | Simpan nonaktif + pesan minimal 2 pemeriksa |
| R05 | P1 | Tindak Disiplin | API: terbitkan SP tanpa BAP dan tanpa persetujuan direktur / pegawai fiktif | Ditolak 400/404; tidak tersimpan |
| R06 | P4 | Tindak Disiplin | Teguran Lisan baru | Nomor surat berawalan "TL/HRD/…", bukan "VerbalWarning/HRD/…" |
| R07 | P2 | Skorsing | Perkiraan akhir 200 hari setelah mulai | Simpan nonaktif + pesan maksimal 180 hari |
| R08 | P2 | PHK | Mengundurkan diri, pemberitahuan 10 hari sebelum efektif | Simpan nonaktif + pesan minimal 30 hari |
| R09 | P2 | Bipartit › Kesepakatan | Tautan dokumen bukan .pdf | Simpan nonaktif + pesan wajib PDF |
| H01 | P1 | K3RS (semua aksi) | API: pegawai/data acak, tanggal pembatasan terbalik | 400/404 dengan pesan, bukan 500 |
| H02 | P1 | Rekam Kesehatan › Kesehatan Saya | Akun tanpa data pegawai | Pesan "akun belum terhubung dengan data pegawai", bukan 500 |
| H03 | P2 | Imunisasi › Catat Vaksinasi | Kedaluwarsa vaksin kemarin | Simpan nonaktif + pesan vaksin sudah kedaluwarsa |
| H04 | P1 | Pembatasan Tugas › Cek Kunci Jadwal | Pilih pegawai + tanggal + shift → Periksa | Hasil cek tampil (bukan 500) |

## 4. Hasil uji — baseline sebelum perbaikan (2 Desember 2026)

| Kelompok | Skrip | Hasil | Catatan |
| --- | --- | --- | --- |
| UM-01 sapuan superadmin | `tkk-1202-01-sweep.mjs` | 41 pemeriksaan: **40 PASS, 1 FAIL** | FAIL: tab "Kesehatan Saya" → 500 `my-health` |
| API langsung | `tkk-1202-02-api.mjs` | 82 kasus: **55 PASS, 27 FAIL** | 500 di 14 aksi K3RS, rapor OPPE, penugasan FPPE, hitung ulang SIMRS, kirim ulang SIMRS; **2 kiriman tersimpan** (SP pegawai fiktif tanpa BAP, putusan rekredensial profil fiktif — keputusan hapus K1); rapor komposit profil fiktif 200 "Dokter Terkait"; 3 FAIL karena skrip/desain (API-33 403 sesuai desain, API-41 409 fitur BPJS nonaktif, API-52 ID payload ≠ URL) |
| UM-02 izin pegawai biasa | `tkk-1202-03-izin.mjs bukanAtasan_nonAdmin 1` | 30 kasus: **23 PASS, 7 FAIL** | Sidebar 0/29 (benar). 7 layar kosong tanpa pesan: Dashboard OPPE, Tindak Disiplin, Skorsing, Exit Clearance, Pembatasan Tugas, Imunisasi, KAK/PAK |
| UM-03 + validasi form | `tkk-1202-04-form.mjs` | 23 kasus: **1 PASS, 22 FAIL** | 16/17 modal 430 px label rata tengah; R02, R04, R08, K02, H03 lolos ke tombol simpan (R03 belum teruji: skrip) |
| Analisis kode | — | — | O01/O03/O04/K01/K04 buntu: endpoint daftar tidak ada; R01 DTO tanpa nama pegawai; R06 format nomor |

## 5. Hasil uji ulang sesudah PLAN-REPAIR-018 putaran 1 (2 Desember 2026, frontend dev `:3000`)

| Kelompok | Skrip | Hasil | Catatan |
| --- | --- | --- | --- |
| UM-03 + validasi form (M5, M6) | `tkk-1202-04-form.mjs` | **25/25 PASS** (baseline 1/23) | 17 modal ≥ 640 px rata kiri; R02, R03, R04, R07, R08, R09, K02, H03 ditolak di layar dengan pesan aturan yang sama dengan backend |
| UM-02 izin pegawai biasa (M7) | `tkk-1202-03-izin.mjs bukanAtasan_nonAdmin 1` | **30/30 PASS** (baseline 23/30) | Skrip menunggu layar siap sebelum membaca |
| M9 kode aturan | `tests/unit/hr-internal-rule-code-utils.test.mjs` | **7/7 PASS** | Kasus baru "… sesuai aturan VR-EMP-04." |
| ESLint 70 berkas berubah | `npx eslint` | **0 galat, 0 peringatan** | |
| Unit test FE dibanding HEAD | `baseline-unit-test.ps1` | Sekarang 156 gagal, HEAD 195; 6 "calon regresi" **bukan dari perubahan ini**: 4 berkas uji sidebar gagal dimuat karena `left-sidebar-menu-handle.jsx` (diubah sesi lain 15.52, `getItemLabel` dideklarasikan dua kali), 2 uji membaca berkas backend (appsettings/tender) yang di salinan HEAD tidak ada | |
| Daftar baru A1–A5 (K01, K04, O01, O03, O04, R01) | `tkk-1202-06-daftar.mjs` (GET ditiru sesuai DTO) | **6/6 PASS** | Proctoring & Pleno tidak lagi buntu; rapor OPPE per periode; STR/SIP seluruh nakes; kolom Pegawai; Status Permohonan Kredensial |
| UM-05 ponsel 390 px | `tkk-1202-05-mobile.mjs` | **29/29 PASS** | |
| Build | `npm run build` | **Compiled successfully** | Backend: build scratch 0 galat; unit test 17/17 PASS |
| API nyata | `TKK_FIXED_BACKEND=1 tkk-1202-02-api.mjs` | Lihat bagian 6 | |

## 6. Hasil uji ulang dengan backend nyata (3 Desember 2026)

Backend dibangun ulang di tempat dan dijalankan agen di `:7184` (DLL 3 Des 09.54), frontend `next dev` `:3000`.

| Kelompok | Skrip | Hasil |
| --- | --- | --- |
| API langsung (90 kasus, termasuk endpoint baru A1–A4) | `TKK_FIXED_BACKEND=1 tkk-1202-02-api.mjs` | **90/90 PASS** (baseline 55/82) |
| UM-01 sapuan superadmin | `tkk-1202-01-sweep.mjs superadmin` | **41 pemeriksaan, 0 FAIL** (Kesehatan Saya kini 404 dengan pesan, bukan 500) |
| Daftar baru A1–A5 | `tkk-1202-06-daftar.mjs` | **6/6 PASS** |
| H02 Kesehatan Saya | `tkk-1202-07-kesehatan-saya.mjs` | **PASS** (peringatan kuning) |
| Unit test backend | `TkkHrTests` | **18/18 PASS** |
| DB dev | `tkk-1202-db-cek-sampah.sql` | 0 baris data uji tersimpan |

Judul "Sertifikasi Kompetensi" dan "Persyaratan Jabatan" sengaja mengikuti menu lain yang memakai alamat sama (layar bersama).
