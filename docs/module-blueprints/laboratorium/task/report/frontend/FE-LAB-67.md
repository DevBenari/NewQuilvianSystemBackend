# Laporan Perubahan Frontend — `FE-LAB-67`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-67` |
| Judul | Panel hasil untuk pasien pada halaman laporan PA |
| Slice | `S4e` — gelombang `MVP-19d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-19`* — `FE-LAB-67` |
| Trace | `FR-24.8`, `FR-24.9`; `F22-4`, `F22-6`; `LAB-DEC-323`, `325` |
| Contract version | `LAB-API-v1` `r51` 46.2; **`r52`** 47.5 — **`approved` 2026-12-10** |
| Dependency | `BE-LAB-112` — selesai di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `ca4d2335e` (branch `YogaV2`) + working tree |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — E2E 1/1 untuk task ini, kontrol mutasi tertangkap, regresi panel PK 24/24, build lulus; uji layar devYoga dengan akun asli 2026-12-10 (bagian 4) |

---

## 1. Perubahan

`lab-pathology-report-view.jsx` memasang `useLabPatientResult` + `LabPatientResultPanel` yang sama dengan PK/Mikro, tanpa
percabangan disiplin (`F22-4`). Kunci muat ulang = status order + keadaan laporan, sehingga panel menyegar sesudah rilis.
Tombol *Preview/Print Hasil* masuk bilah aksi lewat `patientResult`. Tulisan lama *belum tersedia* dicabut. Tingkat
temuan tidak ditampilkan di panel (`LAB-DEC-325`).

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| E2E uji FE-LAB-67 | Panel tampil pada laporan PA, ringkasan `by-order` dipanggil, alasan gerbang dari server tampil, nol teks *belum tersedia*, nol *Tingkat temuan* di panel |
| Kontrol mutasi | Panel dicabut dari halaman → uji gagal; dipulihkan, lulus |
| Regresi | `lab-patient-result.spec.mjs` + dua spec Lab lain 24/24 |
| Build | Lulus |

## 3. Sisa

- ~~Terbit versi dan cetak untuk order PA nyata sesudah rilis PA pertama dan aktivasi (`MVP-19e` no. 5–6).~~ Diuji 2026-12-10 — bagian 4.

## 4. Uji layar devYoga 2026-12-10

Akun asli Gilang (analis); order `LAB-RSMMC-000033` (laporan PA dirilis, order *Selesai*, V1 `26.0003-V1`). Login di layar (Playwright).

| Keadaan | Teramati |
|---|---|
| PA nonaktif | Panel: versi berlaku V1, *Belum Dapat Diserahkan*, alasan "Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Anatomi."; nol *Tingkat temuan*, nol *belum tersedia*. *Preview Hasil* aktif → `GET …/preview` `200 application/pdf`; *Unduh Hasil* dan *Print Hasil* nonaktif dengan title alasan gerbang |
| PA diaktifkan sementara oleh dr. Bima | Panel *Dapat Diserahkan*; *Preview* `200`; *Print* → `GET …/versions/1/file?purpose=print` `200 application/pdf`; *Unduh* → `?purpose=download` `200`, berkas `26.0003-V1.pdf` (PDF PA, nomor dokumen, kalimat kode QR — dibaca PdfPig), toast *Dokumen Diunduh* |
| Sesudah uji | dr. Bima menonaktifkan PA kembali; gerbang `DeliveryNotActivated` |

Tab PDF tetap `about:blank` di Chromium headless (tanpa penampil PDF); respons PDF dan pemasangan berkasnya teramati.
