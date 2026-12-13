# Laporan Perubahan Backend — `BE-LAB-111`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-111` |
| Judul | Pembaca berkas rekam medis untuk laporan PA terrilis |
| Slice | `S4e` — gelombang `MVP-19b` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ay.4 |
| Trace | `FR-24.6`; `LAB-DEC-321`; `LAB-COORD-025` (pengangkatan `RM-DEC-058`); 36.10 butir 9 |
| Contract version | `LAB-INT-v1` **`r8`** bagian 12 — **`approved` 2026-12-10** |
| Dependency | `BE-LAB-109` |
| Task mode | `BACKEND` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — harness `AC398` lulus; uji rekam medis yang ada 19/19 sesudah dua asersi lama disesuaikan; kontrol negatif tertangkap; linimasa rekam medis devYoga memuat laporan PA rilis pertama 2026-12-10 (bagian 6) |

---

## 1. Masalah yang diperbaiki

Rekam medis menandai *Hasil Patologi Anatomi* sebagai "belum tersedia" (`RM-DEC-058`), karena belum ada laporan PA yang
sah dirilis. Sesudah `BE-LAB-109` laporan terrilis ada, sehingga pembaca Lab kini mengaku jenis itu.

## 2. Perubahan

`Services/LabMedicalRecordDocumentSource.cs`: `Kinds` = `LaboratoryResult` + `PathologyAnatomyResult`. Daftar dan rincian
PA dibaca dari laporan terrilis milik pasien. Judul: *Hasil Patologi Anatomi — {nama pemeriksaan}*. Ringkasan: isian
terakhir yang tidak kosong (maks. 300 karakter). Penulis = pemfinal. Rincian berisi isian menurut urutan formulir, lalu
pemvalidasi dan perilis beserta jabatannya. Pemeriksaan PA tetap **tidak** pernah terbaca sebagai `LaboratoryResult`.

## 3. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Harness S4e | `AC398_berkas_rekam_medis_membaca_laporan_PA_terrilis` lulus |
| Kontrol negatif | Mutan `Kinds` tanpa PA → `AC398` gagal; dipulihkan, 19/19 |
| Uji rekam medis yang ada (`Tests/QuilvianSystemBackend.MedicalRecordTests`, diabaikan `.gitignore`) | `LabMedicalRecordDocumentSourceTests` + `TimelineSourceRegistryTests` **19/19**. Dua asersi yang mengunci `RM-DEC-058` disesuaikan menurut `LAB-COORD-025`: PA kini **dimuat** di `Kinds`, dan PA tidak lagi masuk `UnavailableKinds`. Satu nama uji diganti (`…pa_kini_tersambung`). Selain itu harness proyek ini ditambah `btrim` pada penyaring fungsi khusus PostgreSQL — kerusakan lama sejak merge `cce1dbf5`, yang membuat ke-19 uji gagal sebelum perubahan apa pun |

## 4. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-398` berkas rekam medis membaca laporan PA terrilis | ✅ harness + kontrol negatif |

## 5. Sisa

- Catatan pengangkatan `RM-DEC-058` di blueprint `rekam-medis` (`MVP-19e` no. 4).

## 6. UAT devYoga 2026-12-10

Sesudah rilis PA pertama di devYoga (`LAB-RSMMC-000009`, 6ay.6), `GET …/medical-records/{patientId}/timeline` (superadmin) `200` memuat entri jenis 44 *Hasil Patologi Anatomi — Histopatologi Biopsi Besar*, status integritas *Ditandatangani*; `unavailableKinds` kosong.
