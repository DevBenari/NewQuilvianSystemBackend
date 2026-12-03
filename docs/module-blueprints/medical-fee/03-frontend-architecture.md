# Medical Fee — Arsitektur Frontend

| Field | Nilai |
|---|---|
| Blueprint ID | `MF-BP-001` |
| Revision | `1` — `draft` |
| Frontend SHA | `66f36b432` |
| Kewenangan | **Product Owner.** Belum ada UI brief yang disetujui |
| Tanggal | 20 September 2026 |

---

## 1. Batas dokumen ini

Dokumen ini **bukan** rancangan antarmuka. Ia menetapkan **kontrak fungsional**: kemampuan apa
yang MUST dapat dilakukan pengguna, data apa yang MUST terlihat, dan pembatasan apa yang MUST
berlaku. Tata letak, komponen, navigasi, dan gaya visual adalah kewenangan Product Owner dan
belum diputuskan.

Alasannya tercatat: audit kemampuan menemukan **nol** klaim frontend untuk modul ini —
tidak ada layar, menu, Redux slice, maupun hook yang sudah ada. Merancang antarmuka tanpa UI
brief berarti mengambil keputusan yang bukan milik pass ini.

Yang tertulis di bawah adalah hal-hal yang **tidak boleh** diputuskan sendiri oleh frontend
karena berakar pada aturan bisnis yang sudah disetujui.

## 2. Kemampuan yang MUST tersedia

| # | Kemampuan | Untuk siapa | Berakar pada |
|---:|---|---|---|
| F-01 | Menyusun dan memetakan daftar peran | Admin Master | `MF-DEC-016` |
| F-02 | Menyusun kesepakatan tarif dan baris tarifnya | Staf Medical Fee | `MF-DEC-004`, `MF-DEC-012` |
| F-03 | Melihat kontrak HR yang ditunjuk satu kesepakatan | Staf Medical Fee | `MDF-DES-008` |
| F-04 | Mengganti tarif dengan versi baru bermasa berlaku | Staf Medical Fee | `MDF-DES-009` |
| F-05 | Membuka periode dan menjalankan perhitungan | Staf Medical Fee | `MF-DEC-006` |
| F-06 | Melihat ringkasan hasil perhitungan satu periode | Staf, Supervisor, Manajer | — |
| F-07 | **Melihat daftar layanan yang belum dapat dihitung, berikut alasannya** | Staf, Supervisor | `MF-DEC-018` |
| F-08 | Mengesampingkan layanan belum terhitung dengan catatan wajib | Manajer | `MF-DEC-018` |
| F-09 | Melihat hasil jasa per penerima | Staf, Supervisor, Manajer | — |
| F-10 | **Melihat rincian per layanan: peran, persentase, kesepakatan asal** | Seluruhnya | `MDF-DES-010` |
| F-11 | Memverifikasi hasil jasa dan periode | Supervisor | `MF-DEC-009` |
| F-12 | Menyetujui periode | Manajer | `MF-DEC-009` |
| F-13 | Menutup periode | Manajer | `MDF-DES-016` |
| F-14 | Mengajukan koreksi dengan alasan | Staf | `MF-DEC-007` |
| F-15 | Menyetujui atau menolak koreksi | Manajer | `MF-DEC-009` |
| F-16 | Melihat status penyerahan ke Finance | Staf, Finance | `MDF-DES-018` |
| F-17 | **Tenaga medis melihat jasanya sendiri beserta rinciannya** | Tenaga medis | `MDF-DES-011`, `MF-DEC-010` |

F-07 dan F-10 adalah dua kemampuan yang membedakan modul ini dari keadaan sekarang. Tanpa F-07,
layanan yang terlewat tetap tak terlihat — persis masalah yang dilaporkan di meeting. Tanpa
F-10, pertanyaan "mengapa jasa saya sekian" tetap dijawab dengan membuka Excel.

## 3. Yang MUST terlihat pada setiap rincian jasa

Ini bukan saran tata letak, melainkan daftar data yang MUST sampai ke pengguna (`MDF-DES-010`):

| Data | Mengapa wajib |
|---|---|
| Nama layanan dan tanggalnya | Menaut angka ke pekerjaan nyata |
| Modul asal layanan | Membedakan operasi, tindakan poli, dan laboratorium |
| Peran yang dipakai | Porsi berbeda menurut peran |
| Nilai kotor baris (`BaseAmount`) | Dasar perhitungan |
| Persentase yang dipakai | **Snapshot**, bukan tarif yang berlaku sekarang |
| Hasilnya (`CalculatedAmount`) | — |
| Nomor kesepakatan tarif asal | Menjawab "aturan mana yang dipakai" tanpa menebak |

Menyembunyikan persentase atau nomor kesepakatan akan mengembalikan modul ini ke keadaan
sekarang: angka yang benar tetapi tidak dapat dipertanggungjawabkan.

## 4. Matriks kewenangan UI

Frontend MUST menyembunyikan atau menonaktifkan aksi yang tidak berizin. Itu **bukan** pengganti
pemeriksaan backend — backend tetap menolak sendiri (`permission-audit-matrix.md`).

| Aksi | Izin yang dibutuhkan | Disembunyikan bila tidak ada |
|---|---|:---:|
| Susun / ubah peran | `MedicalFeeRole.Manage` | Ya |
| Susun / ubah kesepakatan tarif | `MedicalFeeSharingAgreement.Manage` | Ya |
| Aktifkan kesepakatan | `MedicalFeeSharingAgreement.Approve` | Ya |
| Jalankan perhitungan | `MedicalFeePeriod.Calculate` | Ya |
| Verifikasi | `MedicalFeePeriod.Verify` / `MedicalFeeServiceFee.Verify` | Ya |
| Setujui periode | `MedicalFeePeriod.Approve` | Ya |
| Tutup periode | `MedicalFeePeriod.Close` | Ya |
| Ajukan koreksi | `MedicalFeeServiceFee.RequestAdjustment` | Ya |
| Setujui / tolak koreksi | `MedicalFeeServiceFee.ApproveAdjustment` | Ya |
| Kesampingkan layanan belum terhitung | `MedicalFeeUnresolvedService.Waive` | Ya |
| Konfirmasi penyerahan | `MedicalFeeHandoff.Acknowledge` | Ya |

### 4.1 Aturan pemisahan wewenang di layar

Pengguna yang sudah memverifikasi satu periode MUST NOT melihat tombol setujui pada periode itu,
walau izinnya ada. Hal yang sama berlaku pada koreksi: pengaju MUST NOT melihat tombol setujui
pada koreksi yang ia ajukan sendiri.

Ini menghemat satu putaran gagal, bukan menggantikan penjagaan. Backend tetap menolak lewat
service **dan** check constraint (`MDF-DES-017`).

## 5. Pembatasan data untuk tenaga medis

`MedicalFeeServiceFee.View` yang dipegang tenaga medis **hanya** membuka barisnya sendiri, dan
penyaringannya terjadi di backend. Frontend MUST NOT mengandalkan penyembunyian di layar untuk
ini.

| Yang terlihat | Yang tidak |
|---|---|
| Hasil jasa dan rincian miliknya | Milik orang lain |
| Kesepakatan tarif dirinya sendiri | Milik orang lain |
| Riwayat koreksi pada jasanya | Rekap periode seluruh rumah sakit |
| — | Daftar layanan belum terhitung seluruh rumah sakit |

## 6. Perilaku yang MUST benar

| # | Keadaan | Perilaku |
|---:|---|---|
| 1 | Perhitungan periode berjalan | Menunjukkan bahwa proses sedang berjalan; MUST NOT mengizinkan perhitungan kedua bersamaan |
| 2 | Perhitungan selesai | Menampilkan jumlah penerima, total, **dan jumlah yang belum terhitung per alasan** |
| 3 | Penutupan periode ditolak | Menyebut jumlah layanan yang menahannya, dengan tautan ke daftarnya |
| 4 | `409` bentrok concurrency | Memberi tahu bahwa data berubah, memuat ulang, tanpa mengirim ulang diam-diam |
| 5 | Perintah pengubah nilai uang | Membawa `Idempotency-Key` yang dibuat sekali per percobaan, **bukan** per pengiriman ulang |
| 6 | Percobaan ulang setelah jaringan putus | Memakai `Idempotency-Key` yang sama |
| 7 | Nilai uang | Ditampilkan 2 desimal; MUST NOT dibulatkan ulang di frontend |
| 8 | Persentase pada rincian | Ditampilkan apa adanya sebagai snapshot, tanpa dibandingkan dengan tarif berjalan |
| 9 | Daftar belum terhitung kosong | Dinyatakan sebagai keadaan baik, bukan halaman kosong tanpa penjelasan |
| 10 | Layanan radiologi | MUST NOT ditampilkan sama sekali pada rilis ini (`MF-DEC-015`) |

Butir 5 dan 6 mudah terbalik. `Idempotency-Key` yang dibuat ulang setiap kali tombol ditekan
justru menghapus perlindungannya.

## 7. Yang MUST NOT dilakukan frontend

| Larangan | Alasan |
|---|---|
| Menghitung ulang nilai jasa di sisi klien | Satu-satunya sumber angka adalah backend; dua tempat perhitungan akan berbeda |
| Membulatkan ulang nilai uang | `fee-calculation.md` bagian 4 — pembulatan hanya terjadi sekali |
| Menyediakan cara menghapus layanan belum terhitung | Tidak ada endpoint-nya, dan itu disengaja |
| Menyediakan entri hasil jasa manual | Tidak ada endpoint-nya (`api-contract.md` bagian 9) |
| Mengandalkan penyembunyian tombol sebagai penjagaan wewenang | Backend yang menjaga |
| Menampilkan `DoctorShare` sebagai hasil Medical Fee | `OPEN DECISION` — `MF-CQ-08` ditutup 26 Oktober 2026, tetapi belum ada keputusan UI yang menampilkannya |

## 8. Yang belum diputuskan dan menunggu Product Owner

| Hal | Catatan |
|---|---|
| Penempatan menu | Health Services atau kelompok tersendiri |
| Bentuk layar periode | Satu halaman bertahap, atau halaman terpisah per tahap |
| Cara menampilkan 15 ribu baris rincian | Paging server sudah tersedia; bentuk tampilnya belum diputuskan |
| Jalur masuk tenaga medis | Menu tersendiri atau bagian dari portal yang sudah ada |
| Cetak dan unduh | Belum ada keputusan bisnis; tidak termasuk rilis pertama |
| Pemberitahuan saat periode siap diverifikasi | Belum diputuskan |

Seluruhnya MUST diputuskan lewat UI brief sebelum pekerjaan frontend dimulai. Kontrak fungsional
pada dokumen ini berlaku apa pun bentuk yang dipilih.

---

## 9. Amandemen Revisi 3 (3 Desember 2026) — Jalur bayar jasa tenaga medis

Status `draft`. Kontrak fungsional; rupa (warna, ikon, letak persis) tetap `DEV_DISCRETION`.

### 9.1 Peta butir menu

**Tidak ada butir menu baru.** Seluruh perubahan berada di layar yang sudah punya butir menu.

| Layar | Route yang sudah ada | Hak akses penjaga | Perubahan |
|---|---|---|---|
| Detail Periode Jasa | `/health-services/medical-fee/periods/[slug]` | `MedicalFeePeriods:Read` | Ringkasan jalur bayar; kolom jalur pada daftar hasil jasa |
| Penyerahan ke Finance | `/health-services/medical-fee/finance-handoffs` | `MedicalFeeHandoff:View`; tombol `MedicalFeeHandoff:Manage` | Status "Ditarik"; tombol **Alihkan Jasa Pegawai ke Payroll** |
| Jasa Saya | `/health-services/medical-fee/my-fees` | Hak Jasa Saya yang sudah ada | Label jalur bayar per hasil jasa |

### 9.2 Skema layar

**Detail Periode Jasa — wilayah baru "Jalur Bayar"** (tampil setelah periode disetujui)

```text
+----------------------------------------------------------------------+
| Jalur Bayar                                                          |
| [Dibayar bersama gaji]  12 hasil jasa   Rp 310.000.000               |
| [Dibayar Finance]       27 hasil jasa   Rp 540.000.000               |
| [Ditahan]                3 hasil jasa   Rp  45.000.000  (lihat sebab)|
+----------------------------------------------------------------------+
| Daftar hasil jasa: ... | Jalur Bayar (badge) | Sebab (teks pendek)   |
+----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Kosong / gagal |
|---|---|---|---|
| Ringkasan jalur | Jumlah dan nilai per jalur | `GET /fee-periods/{id}` → `paymentRouteSummary` | Periode belum disetujui: wilayah tidak tampil |
| Kolom Jalur Bayar | Badge + sebab; untuk jalur gaji, nomor run bila sudah masuk | Daftar hasil jasa → `paymentRouteLabel`, `paymentRouteReason`, `payrollRunNumber` | Data lama tanpa jalur: "—" |

**Penyerahan ke Finance — tombol Alihkan Jasa Pegawai ke Payroll** (modal)

```text
+--------------------------------------------------------------+
| Alihkan Jasa Pegawai ke Payroll                               |
| Alasan* [______________________________________________]     |
| [Periksa Dulu]                                               |
| Hasil pemeriksaan: 42 dinilai · 12 ke Payroll · 3 ditahan    |
|                    27 tetap ke Finance · 0 dilewati          |
| (tabel: nomor jasa, periode, inisial, jalur, sebab, hasil)   |
| [Batal]                                   [Jalankan Pengalihan]|
+--------------------------------------------------------------+
```

| Wilayah | Isi | Sumber | Penjaga | Kosong / gagal |
|---|---|---|---|---|
| Periksa Dulu | Hasil `dryRun = true` | `POST /finance-handoffs/employee-reroute` | `MedicalFeeHandoff:Manage` | "Tidak ada penyerahan lama yang perlu dialihkan" |
| Jalankan Pengalihan | Aktif hanya sesudah Periksa Dulu berhasil dan alasan tidak berubah | Endpoint yang sama, `dryRun = false` | Sama | Pesan galat backend apa adanya; daftar dimuat ulang |

**Jasa Saya** — kolom "Cara Dibayar": "Bersama gaji (run NOV-2027)", "Oleh Finance", atau "Ditahan — profil payroll belum aktif, hubungi HR".

### 9.3 Perilaku yang MUST benar

| # | Perilaku |
|---:|---|
| 1 | Tombol Jalankan Pengalihan tidak dapat ditekan dua kali (status sibuk) dan tidak aktif tanpa pemeriksaan |
| 2 | Inisial penerima saja yang tampil di hasil pengalihan; nominal per orang tidak ditampilkan di modal |
| 3 | Layar tidak menghitung jalur sendiri; seluruh jalur dari backend |
