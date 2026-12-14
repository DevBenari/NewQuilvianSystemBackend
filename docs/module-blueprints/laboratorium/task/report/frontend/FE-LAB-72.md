# Laporan Perubahan Frontend — `FE-LAB-72`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-72` |
| Judul | Batas nilai: isian kritis dicabut, berlaku mulai, keadaan persetujuan, daftar belum disetujui |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-72` |
| Trace | `FR-25.11`; `F23-8`; `LAB-DEC-334`, `LAB-DEC-335`; `LAB-DC-097` |
| Contract version | `LAB-API-v1` **`r53`** 48.6; `VAL-189`, `VAL-190` — `approved` 2026-12-10 |
| Dependency | `BE-LAB-114` (dan `BE-LAB-120` untuk penerapan terjadwal) — *Selesai — batas verifikasi* di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9d5a242a5` + working tree (belum di-commit) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** — unit 17/17, E2E 7/7 API tiruan, tiga kontrol mutasi tertangkap, lint nol galat, build lulus; UAT layar devYoga 2026-12-14 dengan akun asli (pengaju dr. Nabila, penyetuju dr. Bima) lulus (bagian 2 dan 5) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `lab-value-bound-constants.jsx` | Ruas *Batas Kritis Bawah/Atas* dicabut dari `LAB_VALUE_BOUND_NUMERIC_FIELDS` (formulir buat dan ubah); `criticalFieldNames` menjadi daftar tetap sebagai pagar; batas normal memakai `DECIMAL_FIELD_PROPS`; salinan `F23-8` (`createNotice` = *"Batas kritis diajukan sesudah batas nilai disimpan."*, keterangan belum disetujui, label *Berlaku Mulai*, pesan `VAL-190`); `LAB_CRITICAL_APPROVAL_STATE`, `LAB_CRITICAL_UNAPPROVED_FIELD_LABEL`; konfigurasi daftar `critical-approval-backlog` |
| `lab-value-bound-utils.jsx` | `isFieldRendered` menyembunyikan ruas kritis di semua mode; validasi kritis saat buat dicabut; `buildCreatePayload` selalu `criticalLow/High: null` dan `isCritical: false` per pilihan; keadaan persetujuan (`getCriticalApprovalState/Label/Badge`, `getScheduledChangeValueText`); pengesahan (`getStoredCriticalOptionCodes`, `buildCriticalRatifyForm`); *Berlaku mulai* (`parseEffectiveFrom`, `validateEffectiveFrom` dengan kelonggaran 1 menit yang sama dengan backend, `toDateTimeLocalValue`, `getRequestEffectiveText`); badan pengajuan + `effectiveFrom` ISO UTC (kosong = `null`) |
| `master-data-lab-value-bound-slice.jsx` | Thunk `getCriticalApprovalBacklog` + keadaan/selektor `criticalBacklog*` |
| `add/lab-value-bound-form-view.jsx` | Mode buat: panel *Batas Kritis* berisi keterangan `F23-8` |
| `add/lab-value-option-rows-editor.jsx` | Centang *Pilihan kritis* dicabut dari mode buat; keterangan pengajuan kode pilihan kritis |
| `detail/lab-value-bound-detail-view.jsx`, `use-master-data-lab-value-bound-detail.jsx` | Lencana keadaan (*Belum disetujui*, *Disetujui*, *Terjadwal mulai …*, *Tanpa batas kritis*); *Berlaku sejak …* untuk *Disetujui*; peringatan *belum disetujui*; rincian perubahan terjadwal |
| `critical-bound/lab-critical-bound-request-view.jsx`, `use-lab-critical-bound-request.jsx` | Isian *Berlaku Mulai* (`datetime-local`, `min` = saat ini); kolom *Berlaku Mulai* di daftar pengajuan (*Saat disetujui* / tanggal / *Terjadwal mulai …*); lencana keadaan + tombol *Isi dengan Nilai Tersimpan* bila *belum disetujui*; salinan dialog Setujui; toast persetujuan terjadwal; usulan angka memakai masukan desimal; `noValidate` pada form |
| **Baru** `critical-approval-backlog/` (halaman, client, view) + `use-lab-critical-approval-backlog.jsx` | Daftar *Batas Kritis Belum Disetujui*: kode, nama, berlaku untuk, batas normal, batas kritis tersimpan, ruas belum disetujui, keterangan (*Belum diajukan*/*Pengajuan menunggu*/*Perubahan terjadwal*); aksi *Sahkan lewat Pengajuan* (juga klik ganda) dan *Lihat Batas Nilai*; `403` → gerbang akses |
| `master-data-lab-value-bound-view.jsx`, `use-master-data-lab-value-bound.jsx` | Tombol *Batas Kritis Belum Disetujui* hanya bagi `LabCriticalBound : Read` (`usePermission`) |
| `menu-items.jsx` (CRLF dipertahankan) | Submenu *Batas Kritis Belum Disetujui* di Master Data Laboratorium, `requiredPermission` `LabCriticalBound : Read` |
| `tests/unit/lab-value-bound-utils.test.mjs` | S6/S7 disesuaikan `LAB-DEC-334` (badan buat tanpa batas kritis; batas kritis tidak divalidasi saat buat) |
| **Baru** `tests/unit/lab-value-bound-critical-approval.test.mjs` | 9 uji `FE-LAB-72` |
| **Baru** `tests/e2e/lab-value-bound-critical-approval.spec.mjs` | 7 uji terhadap API tiruan berbentuk DTO `BE-LAB-114` |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit batas nilai (lama + baru) | **17/17** |
| E2E `lab-value-bound-critical-approval.spec.mjs` (dev 3710, API tiruan) | **7/7** — formulir buat tanpa ruas kritis dan badan `POST` `criticalLow/High = null`, `normalLow = 3.5` dari ketikan `3,5`; bentuk pilihan tanpa centang kritis; label *Belum disetujui*/*Terjadwal mulai 21 Des 2026 …*/*Disetujui*; *Berlaku mulai* kemarin ditolak di layar tanpa `POST`, pekan depan terkirim sebagai ISO dan nilai pengesahan 2,5/6,5; penolakan server `422 VAL-190` tampil apa adanya; daftar belum disetujui + klik ganda ke halaman pengajuan; tanpa `LabCriticalBound : Read` tombol tidak tampil dan halaman tertolak |
| Kontrol mutasi | M1 badan buat membawa `criticalLow` dari isian → unit S6 + `VAL-189` gagal; M2 `validateEffectiveFrom` selalu lolos → unit `VAL-190` + E2E *lampau* gagal; M3 label keadaan selalu *Disetujui* → unit + 3 E2E gagal. Dipulihkan dengan `writeFileSync` (`cmp` sama, nol `MUT-`), lulus ulang 17/17 dan 7/7 |
| Regresi unit seluruh frontend | 6.380 uji, 162 gagal — seluruhnya modul lain. 27 berkas gagal yang mengimpor `menu-items.jsx` dijalankan dengan `menu-items.jsx` versi `HEAD` dan versi baru: 44 kegagalan **identik** |
| Lint berkas berubah | Nol galat; 3 peringatan pada kode lama (`set-state-in-effect` ×2, `exhaustive-deps` kolom halaman pengajuan) |
| Build `next build` | Lulus (exit 0, *Compiled successfully*); rute `…/lab-value-bounds/critical-approval-backlog` statis terdaftar di samping `[slug]` |
| UAT layar devYoga 2026-12-14 (FE dev 3000, backend lokal `Runtime__Role=Web` — pekerja Lab mati), akun asli | **Lulus** — lihat bagian 5 |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| Masukan desimal batas | `BaseTextField` `type: "number"` membuang koma (memori `basetextfield-number-membuang-desimal`): *Batas Normal* "13,2" tersimpan 132 dan usulan batas kritis "2,8" terkirim 28. Diperbaiki pada berkas yang memang disentuh task ini (`DECIMAL_FIELD_PROPS`); dibuktikan E2E (`3,5` → `3.5`, `2,5` → `2.5`) |
| `safeString` membuang UUID | Fungsi utils itu sengaja mengosongkan UUID agar tidak tampil di layar; id baris daftar belum disetujui karena itu dibaca dengan `String(...)`. Ditemukan lewat E2E (klik ganda tidak berpindah) |
| `noValidate` | Atribut `min` pada *Berlaku Mulai* membuat peramban menahan kirim dengan gelembung bawaan, sehingga pesan `VAL-190` di layar tidak pernah tampil. Form pengajuan kini `noValidate`; validasi layar yang menolak |
| Zona waktu *Berlaku mulai* | Dibaca menurut jam peramban dan dikirim ISO UTC; backend `AppDateTimeHelper.ToUtc` membiarkan nilai `Utc` apa adanya. Kontrak menyebut nilai tanpa zona = WIB; layar tidak bergantung pada aturan itu |
| Pengesahan | Tombol *Isi dengan Nilai Tersimpan* hanya mengisi usulan; alasan dan berlaku mulai tetap diisi petugas, dan keputusan tetap oleh penyetuju yang bukan pengaju (`VAL-33`) |

## 4. Di luar cakupan

- Lencana *Kritis* per pilihan di tabel rincian tetap menunjukkan nilai tersimpan; keadaan persetujuannya dibaca dari lencana panel *Batas Kritis*.
- Tidak ada perubahan backend, migration, atau eksekusi database.

## 5. Batas verifikasi

UAT layar di devYoga 2026-12-14 atas izin pemilik modul, dengan dua akun asli. Izin ditambahkan lewat *Role Access* (set dibaca, dikirim ulang utuh, dibandingkan sesudahnya — nol izin lama hilang): Kepala Instalasi +`LabCriticalBound : Read`, `Approve`, +`LabValueBound : Read` (56 → 59); DPJP Lab +`LabValueBound : Read`, `Update`, +`LabCriticalBound : Read` (20 → 23). Sebelumnya tidak ada jabatan yang memegang `LabCriticalBound`.

| Langkah | Akun | Hasil |
| --- | --- | --- |
| Tombol *Batas Kritis Belum Disetujui* di daftar batas nilai → halaman daftar | dr. Nabila Rahmawati (DPJP Lab, pengaju) | **Lulus** — 10 batas lama devYoga: Glukosa Darah Sewaktu, Hemoglobin L/P, Kalium, Kreatinin, Leukosit, Trombosit, Ureum (*Batas kritis bawah, Batas kritis atas*), Pewarnaan BTA (`B1,B2,B3`) dan Urinalisis Protein (`P3,P4`) (*Pilihan kritis*), semuanya *Belum Diajukan* |
| Klik ganda baris Kalium → halaman pengajuan | dr. Nabila | **Lulus** — alamat bertoken rute privat (`…/kalium-…/critical-bound`), lencana *Belum Disetujui* dan peringatan *Batas kritis belum disetujui* tampil |
| *Isi dengan Nilai Tersimpan* | dr. Nabila | **Lulus** — usulan terisi 2,5 / 6,5 |
| *Berlaku mulai* kemarin → *Kirim Pengajuan* | dr. Nabila | **Lulus** — pesan *Tanggal mulai berlaku tidak boleh sebelum saat ini.* tampil; nol kiriman API |
| *Berlaku mulai* 15 Des 2026 07.00 → *Kirim Pengajuan* | dr. Nabila | **Lulus** — `POST …/critical-change-requests` `200`, toast *Pengajuan Terkirim*; *Daftar Pengajuan* memuat baris *Diajukan* 2,5 / 6,5, *15 Des 2026, 07.00*; bagi pengaju hanya aksi *Tarik* |
| Menu aksi → *Setujui* → catatan keputusan → *Ya, Setujui* | dr. Bima Prasetya, Sp.PK (Kepala Instalasi) | **Lulus** — `POST …/approve` `200`; baris *Disetujui*, *Berlaku Mulai* *Terjadwal mulai 15 Des 2026, 07.00*, catatan keputusan tampil; lencana panel *Terjadwal Mulai 15 Des 2026, 07.00* |
| Rincian Kalium | dr. Bima | **Lulus** — lencana *Terjadwal Mulai 15 Des 2026, 07.00* dan info *Batas kritis baru 2,5 - 6,5 mmol/L sudah disetujui dan baru berlaku pada tanggal itu…* |
| Daftar belum disetujui sesudah persetujuan | dr. Bima | **Lulus** — Kalium tetap terdaftar berstatus *Perubahan Terjadwal* (belum berlaku sampai tanggalnya) |
| Baris DB (konsol baca-saja) | — | `RequestStatus` 2, `EffectiveFrom` 2026-12-15 00.00 UTC (= 07.00 WIB), pengaju ≠ penyetuju, `AppliedAt` kosong; kolom `CriticalLow/High` Kalium tetap 2,5 / 6,5 |

Tangkapan layar ada di scratchpad sesi (`uat72/fe/`).

Belum teramati: keadaan *Disetujui* sesudah 15 Des 2026 07.00. Untuk mengamatinya cukup membaca rincian Kalium sesudah jam itu, tanpa menulis apa pun lagi. Pengisian `AppliedAt` dikerjakan pekerja `BE-LAB-120`, yang sengaja dimatikan selama UAT; pekerja itu tetap berstatus batas verifikasi miliknya sendiri. Label *Disetujui* sudah dibuktikan lewat unit dan E2E (bagian 2).
