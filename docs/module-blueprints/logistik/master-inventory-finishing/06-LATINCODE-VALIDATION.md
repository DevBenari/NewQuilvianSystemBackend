# 06 — Validasi LatinCode

**Status data awal: BLOCKED_VALIDATION.** Belum ada daftar LatinCode yang divalidasi apoteker. Master Bentuk Sediaan dan Instruksi Peracikan sengaja **kosong**; tidak ada seed di source, dan tidak ada seed yang dijalankan.

Contoh dari analis (`tab.`, `caps.`, `m.f.`, `d.t.d.`) dipakai hanya sebagai contoh placeholder di layar, **bukan** data klinis yang disetujui.

## 1. Aturan penulisan

- `LatinCode` disimpan **persis** seperti hasil validasi: huruf besar/kecil, titik, spasi, dan tanda baca tidak diubah. Backend hanya memangkas spasi di awal/akhir; frontend tidak mengubah ke huruf besar (diuji `pharmacy-master-data.test.mjs`).
- Kode master internal (`DosageFormCode`, `InstructionCode`) boleh dinormalisasi huruf besar sesuai standar existing.
- `LatinCode` wajib pada Bentuk Sediaan, opsional pada Instruksi Peracikan.

## 2. Template validasi

Status: **DRAFT**, **VERIFIED**, **REJECTED**, **REQUIRES REVIEW**.

### Bentuk Sediaan

| Master Code | Nama | LatinCode | Kepanjangan | Deskripsi | Referensi | Validation Status | Validated By | Validation Date | Catatan |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | | | | | | DRAFT | | | |

### Instruksi Peracikan

| Master Code | Nama | LatinCode | Kepanjangan | Deskripsi | Referensi | Validation Status | Validated By | Validation Date | Catatan |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | | | | | | DRAFT | | | |

## 3. Alur sampai data dipakai

1. Apoteker berwenang mengisi template dengan referensi yang dapat ditelusuri (mis. farmakope atau buku ajar resmi yang dipakai instalasi farmasi).
2. Baris VERIFIED dimasukkan lewat layar master (Tambah) oleh pemegang izin, atau lewat skrip seed yang disetujui terpisah.
3. Baris REJECTED / REQUIRES REVIEW tidak dimasukkan.
4. Hasil validasi disimpan sebagai bukti di folder dokumentasi modul.

## 4. LatinCode pada resep racikan (keputusan 06)

- Saat instruksi peracikan dipasang pada racikan, backend menyimpan **snapshot** `LatinCodeSnapshot` dan `InstructionNameSnapshot` pada `PhmPrescriptionCompoundInstruction`, persis seperti nilai master saat itu (tanpa pengubahan huruf atau tanda baca).
- Koreksi master setelah validasi **tidak** mengubah resep yang sudah ditulis. Resep lama tetap menampilkan snapshot aslinya; ini disengaja untuk keterlacakan klinis.
- Karena itu validasi apoteker **wajib selesai sebelum** master Instruksi Peracikan dipakai di resep. Master yang belum VERIFIED tidak boleh diaktifkan untuk pelayanan.
- Status tetap **BLOCKED_VALIDATION** sampai daftar resmi tervalidasi tersedia. Tidak ada seed yang dibuat.
