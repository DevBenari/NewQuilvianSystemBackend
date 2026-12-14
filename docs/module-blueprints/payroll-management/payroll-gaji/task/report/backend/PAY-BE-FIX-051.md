# Laporan Perubahan Backend — `PAY-BE-FIX-051`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `PAY-BE-FIX-051` |
| Judul | PPh yang ditanggung atau ditunjang perusahaan dihitung gross up dan menambah penghasilan bruto (K-13) |
| Slice | Tambahan Tahap 2 pada rencana perbaikan BPJS dan PPh 21 |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/05-rencana-perbaikan-bpjs-pph21.md` bagian 12 (M-13), 13.1, dan 14 |
| Trace | K-13 (keputusan pemilik: pilihan "hitung gross up"), M-13 |
| Contract version | Aditif; rincian pada bagian 3.3 |
| Dependency | `PAY-BE-FIX-040`, `042`, `045` — selesai di source, belum di-build |
| Klasifikasi | `MEDIUM`, skor 8: repository 0, berkas diperiksa 2, berkas diubah 2, logika bisnis 2, kontrak API 1, database 0, keamanan 0, alur kerja 1 |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`: Payroll (mesin PPh, mesin hitung, laporan), dokumen rencana |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | Dasar `f851b47b` (branch `Yasmina`). Perubahan source sesudahnya ikut commit `e0448953` yang dibuat pemilik; HEAD saat laporan ditulis `80f4aee8` |
| Tanggal | 14 Desember 2026 |
| Status | Selesai di source. Belum di-build, belum diuji jalan |

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada (snapshot disimpan sebagai JSON). `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, prefix `Prl`, `TOUCHED LEGACY`; tanpa endpoint, tabel, atau permission baru.

---

## 1. Masalah yang diperbaiki

Pegawai bermetode **Net** menerima PPh yang dibayar perusahaan. PPh itu adalah penghasilan pegawai, tetapi mesin tidak menambahkannya ke bruto kena pajak, sehingga PPh-nya kurang. Metode **GrossUp** ditolak karena belum punya rumus.

Contoh: pegawai K/0, bruto pajak Rp10.454.000 (gaji Rp10.000.000 + premi pemberi kerja Rp454.000), metode Net, Januari.

| Cara | Bruto kena pajak | Tarif TER | PPh |
| --- | ---: | ---: | ---: |
| Sebelum | 10.454.000 | 2,5% | 261.350 |
| Sesudah | 10.777.320 | 3% | 323.320 |

Selisih Rp61.970 per bulan adalah PPh atas PPh yang ditanggung.

---

## 2. Dasar aturan dan batas kepastiannya

Keputusan pemilik: PPh yang ditanggung perusahaan menambah penghasilan pegawai dan dihitung gross up.

| Hal | Sumber | Status |
| --- | --- | --- |
| Penghasilan dalam bentuk apa pun, termasuk natura dan kenikmatan, masuk bruto pegawai tetap | PMK 168/2023 Pasal 5 ayat 2 dan Pasal 8 (salinan teks di DDTC) | Dibaca dari teks |
| Pernyataan tegas bahwa pajak ditanggung perusahaan atau tunjangan pajak adalah penambah penghasilan bruto | Lampiran PMK 168/2023, **menurut kutipan DDTCNews 8 Januari 2024** | **Sumber sekunder.** Teks Lampiran dari JDIH belum terbaca (situs tidak terjangkau) |
| Contoh Lampiran: TK/0, gaji Rp51.827.997, TER A 21%, bruto gross up Rp65.605.059, PPh Rp13.777.062 | Kutipan DDTCNews yang sama | Tiruan rumus mesin menghasilkan angka yang **persis sama** (bagian 5) |
| PPh yang ditanggung pemerintah (DTP) bukan objek PPh 21 | PMK 168/2023 Pasal 7 huruf h | Dibaca dari teks. **Tidak didukung mesin**: DTP bukan metode Net |
| Masa pajak terakhir = PPh terutang setahun − yang sudah dipotong | PMK 168/2023 Pasal 15 | Dibaca dari teks |
| Contoh gross up untuk masa pajak terakhir (Desember) | Tidak ditemukan | Cara Desember di bawah adalah **turunan**, bukan kutipan |
| Apakah metode Net masih boleh pada 2024 ke atas | Tidak ditemukan larangan atau pernyataan | Tetap tersedia; hasilnya kini gross up |

Rekomendasi: minta konsultan pajak mengonfirmasi perlakuan Desember dan Lampiran aslinya sebelum run 2027 dipakai untuk pegawai Net atau GrossUp.

---

## 3. Proses bisnis

**Tujuan:** PPh yang dibayar atau ditunjang perusahaan ikut menjadi penghasilan, dan PPh dihitung atas penghasilan itu.

**Pelaku:** HRD (menetapkan metode pada profil pajak), staf Payroll (menghitung dan mengajukan run), pengesah.

**Pemicu:** hitung payroll run, simulasi, dan hitung ulang untuk penerima bermetode Net atau GrossUp dengan skema otomatis.

**Langkah:**

1. Sistem menghitung PPh atas bruto biasa, mulai dari tunjangan pajak Rp0.
2. Tunjangan pajak diisi dengan PPh itu, lalu PPh dihitung ulang atas bruto + tunjangan.
3. Diulang sampai tunjangan sama dengan PPh (paling banyak 100 putaran; tidak ketemu = penahan).
4. Bruto kena pajak yang tersimpan = bruto + tunjangan pajak. Nilai ini menjadi dasar akumulasi bulan berikutnya.
5. Pada masa pajak terakhir, rumus yang sama dipakai atas hitungan tahunan Pasal 17: dicari tunjangan Desember yang membuat PPh Desember sama dengan terutang setahun − yang sudah dipotong.

Mesin tidak menyalin rumus: gross up membungkus fungsi hitung yang sudah ada (`PayrollTaxPolicyEngine.Compute`), sehingga berlaku untuk TER bulanan, tahunan, bukan pegawai (tenaga ahli), dan PPh 26.

Perlakuan per metode:

| Metode | Slip | Gaji bersih | Bruto kena pajak | Catatan |
| --- | --- | --- | --- | --- |
| Gross | PPh dipotong dari pegawai | Berkurang sebesar PPh | Bruto biasa | Tidak berubah |
| GrossUp | PPh dipotong **dan** baris penghasilan "Tunjangan PPh 21" (`PAY_TAX_ALLOWANCE`) sebesar sama | Tetap | Bruto + tunjangan | Baru. Hanya skema otomatis |
| Net | PPh tidak tampil | Tetap | Bruto + tunjangan pajak | Nominal PPh ditanggung ada di snapshot dan keterangan rekap |

**Jalur tidak normal:**

| Keadaan | Yang terjadi |
| --- | --- |
| Metode Net dengan nominal manual disetujui | Nominal ditambahkan ke bruto **apa adanya**, tidak dihitung gross up oleh mesin. Peringatan meminta nominalnya sudah memperhitungkan pajak atas pajak |
| Metode GrossUp dengan nominal manual | Ditolak saat simpan profil (validasi) |
| Desember, metode Net, PPh sudah dipotong lebih besar dari terutang setahun | **Tetap penahan**, seperti sebelumnya. Harus diisi nominal manual dengan dasar tertulis |
| Desember, metode GrossUp, lebih potong | Diperlakukan seperti Gross: dikembalikan atau ditahan menurut kelengkapan data BPJS |
| Run lama (snapshot sebelum task ini) | **Tidak diubah.** PPh ditanggung yang tercatat di sana ditambahkan ke bruto setahun saat Desember dihitung; jumlahnya tercatat pada rincian hitung (`priorBorneTaxAddedToGross`) |
| Saldo awal PPh (Opening Tax Balance) | Dipakai apa adanya. Bruto di dalamnya harus sudah memuat tunjangan pajak, seperti pada bukti potong |
| Tabel tarif yang tarifnya turun di tingkat atas | Gross up tidak konvergen: penahan, bukan angka tebakan |
| PPh sementara (histori belum lengkap) | Estimasi ikut gross up |
| PPh ditanggung pemerintah (DTP) | Tidak didukung |

---

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`PayrollTaxPolicyEngine.cs`, `PayrollTaxInsuranceRules.cs`, `PayrollCalculationService.cs`, `PayrollRunService.cs`, `PayrollSimulationService.cs`, `PayrollReportService.cs`, `PayrollTaxOfficialReferenceProvider.cs`, `WfpTaxController.cs`, `PayrollStatusCatalog.cs`, DTO run, simulasi, dan laporan, serta layanan lain yang menghitung ulang gaji bruto dari kolom ringkasan.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/PayrollManagement/Services/PayrollTaxPolicyEngine.cs` | `ComputeGrossedUp`; `TaxAllowance` pada hasil hitung; `PriorUngrossedBorneTax` pada akumulasi; estimasi sementara mendukung gross up |
| `.../Services/PayrollTaxInsuranceRules.cs` | GrossUp didukung (skema otomatis); metode Net dan GrossUp memakai gross up; `TaxAllowance` pada hasil dan snapshot; pesan Net diperbarui, ditambah pesan Net nominal manual; pesan `GrossUpUnavailable` dan `AutoRegulatoryUnavailable` disesuaikan |
| `.../Services/PayrollCalculationService.cs` | Bruto kena pajak snapshot memuat tunjangan pajak; baris `PAY_TAX_ALLOWANCE` untuk GrossUp; tunjangan masuk gaji bruto dan penghasilan variabel; akumulasi tahun berjalan menambahkan PPh ditanggung dari run lama |
| `.../Constants/PayrollStatusCatalog.cs` | Kode komponen `PAY_TAX_ALLOWANCE` |
| `.../Controllers/WfpTaxController.cs` | Metadata metode pajak: GrossUp `isSupported = true` beserta keterangan; keterangan skema otomatis |
| `.../Services/PayrollReportService.cs`, `.../DTOs/PayrollReportDtos.cs` | Rekap PPh memuat PPh ditanggung perusahaan per penerima dan total, serta keterangan bahwa jumlah itu tetap harus disetor |
| `.../DTOs/PayrollRunDtos.cs`, `.../Services/PayrollRunService.cs` | `taxAllowance` pada hasil pajak penerima |
| `docs/module-blueprints/payroll-management/payroll-gaji/05-rencana-perbaikan-bpjs-pph21.md` | Mencatat K-13 dan task ini |

Tunjangan pajak GrossUp disimpan di kolom penghasilan variabel karena layanan lain menghitung ulang gaji bruto dari kolom ringkasan yang ada.

### 4.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Aditif. `taxableGross` kini memuat tunjangan pajak untuk Net dan GrossUp. Metode GrossUp diterima pada skema otomatis |
| Database | Tidak ada tabel atau kolom baru. Snapshot pajak (JSON) mendapat properti `TaxAllowance`; snapshot lama terbaca dengan nilai 0 |
| Keamanan/Auth | `NOT APPLICABLE` — hak akses tidak berubah |

---

## 5. Dokumentasi endpoint

Base URL `api/v1/corporate`. Bentuk request tidak berubah.

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/payroll-management/workforce-profiles/{workforceProfileId}/tax-profile/filters/metadata` | `taxMethodOptions`: GrossUp `isSupported = true`, `note` baru | Tidak berubah |
| `POST` / `PUT` | `/payroll-management/workforce-profiles/{workforceProfileId}/tax-profile` | GrossUp + skema otomatis diterima; GrossUp + nominal manual ditolak 400 | Tidak berubah |
| `GET` | `/payroll-management/payroll-runs/{id}` | Hasil pajak penerima: `taxAllowance` baru; `taxableGross` memuat tunjangan; komponen `PAY_TAX_ALLOWANCE` untuk GrossUp | Tidak berubah |
| `GET` | `/payroll-management/reports/tax-contribution` | Baris: `employerBorneTaxAmount`; hasil: `totalEmployerBorneTaxAmount`; `note` ditambah bila ada PPh ditanggung | Tidak berubah |

Simulasi (`payroll-runs/simulate`) memakai mesin yang sama sehingga angkanya ikut; bentuk responsnya sengaja tidak ditambah field (tes kontrak frontend mewajibkan setiap field dibaca layar).

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Pemeriksaan QBE (Strict, seluruh pohon kerja) | 82 berkas dinilai, 0 pelanggaran, 0 tinjauan | `PASS` | Keluaran checker |
| `git diff --check` | Bersih | `PASS` | Exit code 0 |
| Akhir baris berkas yang diubah | Konsisten (tanpa CR atau LF liar) | `PASS` | Pemindaian |
| Tiruan rumus mesin (skrip terpisah, tabel TER dibaca dari source) | Angka di bawah | Penelusuran | Bukan eksekusi C# |
| Tes teks source frontend (53 berkas, 762 tes) | Sebelum: 679 lulus, 83 gagal. Sesudah: 677 lulus, 85 gagal | Dua kegagalan baru, disengaja | Lihat di bawah |
| `dotnet build` | Tidak dijalankan | `NOT RUN` | — |
| Uji jalan dan UAT | Tidak dijalankan | `NOT RUN` | — |

**Dua kegagalan baru** adalah tes yang mengunci keadaan lama "GrossUp ditolak": `UAT-07: Gross-Up tanpa formula sah ditolak / Unsupported` dan `kontrak: skema otomatis hanya dari kebijakan berversi … GrossUp ditolak …`. Keduanya perlu ditulis ulang pada task frontend. Satu kegagalan sempat muncul dari field `taxAllowance` pada respons simulasi; field itu dibatalkan, sehingga tidak ada kegagalan di luar dua tadi.

**Penelusuran angka** (mengikuti rumus mesin, tabel TER A dan lapisan Pasal 17 dari `PayrollTaxOfficialReferenceProvider.cs`):

| Kasus | Hasil |
| --- | --- |
| Contoh Lampiran: TK/0, Rp51.827.997, TER A | Tunjangan pajak Rp13.777.062; bruto Rp65.605.059; 13 putaran. **Sama dengan contoh Lampiran** |
| Pembanding metode Gross, skenario laporan 045 (K/0, THR Rp10.000.000 Maret, lembur Rp500.000 Agustus) | Januari Rp261.350; Januari–November Rp4.521.630; terutang setahun Rp4.177.200; lebih potong Desember Rp344.430. **Sama dengan laporan 045** — rumus tiruan setia |
| Skenario yang sama, metode Net | Januari Rp323.320; Maret Rp2.022.923; Agustus Rp397.295; Januari–November Rp5.330.098; terutang setahun Rp4.976.700; **lebih potong Desember Rp353.398 → penahan** |
| TK/0, Rp30.000.000 rata tiap bulan, Net | Rp4.883.721 per bulan Januari–November; Desember Rp4.945.569; setahun Rp58.666.500 = jumlah yang dipotong |

Skenario yang disarankan sesudah build dan migration `PAY-BE-FIX-043/044/049`:

| Skenario | Harapan |
| --- | --- |
| Profil Net, TK/0, bruto Rp51.827.997, TER A | PPh ditanggung Rp13.777.062; gaji bersih tidak berubah; rekap PPh memuat catatan PPh ditanggung |
| Profil GrossUp, skenario sama | Slip memuat "Tunjangan PPh 21" dan "PPh 21" sama besar Rp13.777.062; gaji bersih tetap |
| Profil GrossUp + nominal manual | Ditolak saat simpan |
| Net, Desember kurang potong | PPh Desember > 0 dan jumlah setahun yang dipotong = terutang setahun |
| Net, Desember lebih potong | Penahan dengan pesan lebih potong; tidak ada angka otomatis |
| Hitung ulang run yang belum disahkan | Angka berubah mengikuti rumus baru; run yang sudah disahkan tidak berubah |

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Contoh Lampiran menghasilkan PPh Rp13.777.062 | Terpenuhi menurut penelusuran; belum diuji jalan | Tiruan rumus |
| Gross up berlaku untuk TER bulanan dan hitungan tahunan | Terpenuhi di source | `ComputeGrossedUp` membungkus `Compute` |
| Gaji bersih Net dan GrossUp tidak berubah oleh tunjangan | Terpenuhi di source | Tunjangan dan potongan sama besar; Net tidak punya baris |
| Run yang sudah dihitung tidak berubah | Terpenuhi di source | Hanya penghitungan baru yang memakai rumus baru; snapshot lama dibaca dengan `TaxAllowance` 0 |
| PPh ditanggung tidak hilang dari rekap | Terpenuhi di source | `employerBorneTaxAmount` dan catatan rekap |
| `dotnet build` tanpa error | Belum terpenuhi | `NOT RUN` |

`requirement-traceability.md`: `NOT APPLICABLE` — berkas itu tidak ada pada folder sub-modul ini.

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan editor | Panel Problems menampilkan `CS0246` untuk tipe BPJS (`PayrollBpjsContributionResult`, `PrlBpjsMembership`, dan sejenisnya) pada `PayrollCalculationService.cs`. Tipenya ada di berkas baru dari `PAY-BE-FIX-043` s.d. `045`, sehingga diduga basi. Hanya build yang dapat memastikan |
| Masalah yang diketahui | 1. Dua tes frontend mengunci "GrossUp ditolak" dan harus ditulis ulang. 2. Layar belum menampilkan kolom `employerBorneTaxAmount` dan `taxAllowance`; hanya catatan rekap yang tampil. 3. Lampiran PMK 168/2023 asli belum dibaca; contoh dan pernyataan "penambah penghasilan bruto" berasal dari kutipan DDTCNews |
| Risiko tersisa | Lihat di bawah |
| Perubahan sampingan | `NONE` |
| Interupsi | Satu sesi terhenti oleh batas pemakaian; pekerjaan dilanjutkan dari kondisi berkas yang diperiksa |
| Status Git | Source task ini (bagian 4.2) sudah masuk commit `e0448953` oleh pemilik. Yang belum di-commit hanya laporan ini dan pembaruan `05-rencana-perbaikan-bpjs-pph21.md`. Saya tidak melakukan commit |
| Langkah berikutnya | Build, jalankan skenario bagian 6, tulis ulang dua tes frontend (tercatat di `PAY-FE-FIX-045`), putuskan pertanyaan terbuka di bawah |

**Risiko tersisa:**

- **Biaya perusahaan naik** untuk pegawai Net: pada contoh Januari Rp261.350 menjadi Rp323.320. Run yang dihitung ulang sebelum disahkan ikut berubah.
- **Desember pegawai Net sering lebih potong** (contoh Rp353.398), terutama bila ada THR di bulan bertarif tinggi. Itu tetap ditahan dan harus diisi manual.
- **Pegawai Net atau GrossUp yang gross up-nya terlewat**: profil pajak yang belum diubah HRD tidak otomatis berpindah metode.
- **PPh 26** ikut gross up dengan rumus yang sama, tanpa contoh resmi.
- **Run lama yang sudah disahkan** menambah bruto setahun saat Desember dihitung; Desember pegawai Net bisa lebih besar daripada perkiraan.

**Keputusan terbuka untuk pemilik:**

1. Pada Desember, kelebihan potong pegawai Net (PPh yang dibayar perusahaan) dikembalikan ke siapa: pegawai, atau dikompensasi perusahaan? Sampai diputuskan, mesin menahan dan tidak mengembalikan apa pun.
2. Konfirmasi konsultan pajak atas cara gross up masa pajak terakhir (turunan, bukan kutipan Lampiran).
3. Apakah PPh DTP (ditanggung pemerintah) perlu didukung; sekarang tidak ada.
