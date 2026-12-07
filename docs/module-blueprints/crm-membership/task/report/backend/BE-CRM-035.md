# Laporan Perubahan Backend — `BE-CRM-035`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-035` |
| Judul | Role Access untuk Rekap Iuran (bukan task kode) |
| Slice | `MVP-3`, `EPIC CRM-10` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-035` |
| Trace | `FR-CRM-107`, `FR-CRM-109`; `CRM-DEC-041`; `02-backend-architecture.md` bagian 18 |
| Contract version | Izin `v2` |
| Dependency | `BE-CRM-031` (aksi `ReadFeeRecap` terdaftar saat aplikasi mulai) |
| Klasifikasi | Konfigurasi data di devYoga, tanpa perubahan source |
| Wewenang | Izin tulis devYoga diberikan Yoga Aji Pratama 2026-12-04 (pendaftaran aksi + pemasangan izin pada dua jabatan). Pilihan jabatan "staf Finance" = Analis Laboratorium, juga keputusan Yoga |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Tanggal | 2026-12-04 |
| Status | Selesai |

## 1. Yang dikerjakan

1. Backend lokal (`http://localhost:5107`, Development, `PatientMembership__Lifecycle__Enabled=false`,
   `Seeders__ContinueOnFailure=true`) dinyalakan pada devYoga. Startup mendaftarkan aksi
   `PatientMembership : ReadFeeRecap` (`f0c47f81…`, `AccessType = Read`, tampil di Role Access,
   bukan system-only) pukul 15.42 WIB. Seeder tanpa galat.
2. Kueri baca-saja (sesi `READ ONLY`) menghitung izin aktif kedua jabatan dan yang tampil di Role
   Access. POST Role Access menimpa seluruh set, jadi izin tersembunyi akan hilang bila ada.

   | Jabatan | Departemen / posisi | Izin aktif | Tampil | Tersembunyi |
   | --- | --- | --- | --- | --- |
   | Pendaftaran / Customer Service (`citra.amelia`) | `e56f8697…` / `0e21dcb7…` | 6 | 6 | 0 |
   | Penunjang Medis / Analis Laboratorium (`gilang.mahendra`, juga `vina.aprilianti`) | `e9141f03…` / `8cc1c3e1…` | 35 | 35 | 0 |

3. Sebagai superadmin: `GET …/role-access/policies` membaca set lama (6 dan 35, sama dengan kueri),
   lalu `POST …/role-access/policies` mengirim set lama utuh ditambah `ReadFeeRecap`. Keduanya `200`.
4. Pembacaan ulang lewat API dan kueri baca-saja:

   | Jabatan | Sebelum | Sesudah | Hilang | Baru |
   | --- | --- | --- | --- | --- |
   | Customer Service | 6 | 7 | 0 | `ReadFeeRecap` |
   | Analis Laboratorium | 35 | 36 | 0 | `ReadFeeRecap` |

5. `GET /api/v1/auth/permissions` (sumber menu frontend) per akun:

   | Akun | Izin `PatientMembership` |
   | --- | --- |
   | `citra.amelia` | Cancel, Create, Read, ReadFeeRecap, Update, Verify |
   | `gilang.mahendra` | ReadFeeRecap |
   | dr. Bima (`bima.kepala.lab`) | (kosong) |

## 2. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Dua akun uji memegang set izin yang dimaksud | Terpenuhi | Bagian 1 langkah 4–5 |
| Set izin lain pada jabatan itu tidak berkurang | Terpenuhi (0 hilang, 0 tersembunyi sebelum kirim) | Bagian 1 langkah 2 dan 4 |
| Kedua akun siap dipakai `AT-52`, `AT-53`, `UAT-19`, `UAT-20` | Terpenuhi untuk sisi backend; uji endpoint lulus (laporan `BE-CRM-031` dan `032`, bagian Pembaruan) | `scratchpad\uji035-hasil.json` |

## 3. Catatan penutup

| Hal | Isi |
| --- | --- |
| Efek samping | `vina.aprilianti` (jabatan Analis Laboratorium) ikut dapat membuka rekap iuran di devYoga; disetujui Yoga |
| Kredensial | Sandi akun uji diberikan Yoga di chat dan dipakai lewat variabel lingkungan sekali jalan; tidak disimpan |
| Migration / database | Tidak ada migration. Tulis devYoga hanya: pendaftaran aksi oleh startup dan dua penyimpanan Role Access lewat API. Kueri langsung hanya baca-saja |
| Status Git | Tidak ada perubahan source |
