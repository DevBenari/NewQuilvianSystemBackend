# Kontrak & Pelaksanaan — Matriks Validasi

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-VAL` · `last_changed_in: 1.0` · status **`approved`** |
| Pemilik | Pengguna sesi · `approved_by` pengguna sesi · `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `PBJ-DEC-111`..`131`; `PBJ-AC-038`..`045`; `PBJ-KP-STATE` 1.0 |
| Kompatibilitas | Kode baru `PBJ-VAL-160`..`179`. Kode bersama yang dipakai ulang: `PBJ-VAL-071` (hapus master terpakai), `PBJ-VAL-090` (data basi), `PBJ-VAL-091` (alur persetujuan belum dikonfigurasi, 409, `PBJ-DEC-097`) |

Galat anotasi DTO (`[Required]`, `[MaxLength]`, `[Range]`) dijawab 400 sebelum aturan bisnis. Aturan bisnis dijawab dengan
`errors.code`. Urutan pemeriksaan setiap aksi: cakupan (404) → status (409) → versi data (409 `PBJ-VAL-090`) → isian (400) →
aturan bisnis (403/409/422).

## 1. Aturan dengan kode

| Aturan | Aksi | Kondisi | Pesan | Kode |
| --- | --- | --- | --- | --- |
| Status tidak mengizinkan | Semua aksi status | Transisi tidak tercantum di `PBJ-KP-STATE` | "Tindakan ini tidak dapat dilakukan pada status {status}." | 409 `PBJ-VAL-160` |
| Paket belum dipesan | Buat kontrak | Paket bukan `ORDERED` (`PBJ-DEC-111`) | "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat)." | 409 `PBJ-VAL-161` |
| Kontrak ganda | Buat kontrak | Paket sudah punya kontrak yang tidak ditolak (`PBJ-DEC-122`) | "Paket ini sudah punya kontrak {nomor}." | 409 `PBJ-VAL-162` |
| Aturan dokumen pengikat tidak ada | Buat kontrak | Tidak ada aturan aktif yang cocok (`PBJ-DEC-112`) | "Belum ada aturan SPK/Kontrak untuk metode dan nilai paket ini. Hubungi administrator." | 422 `PBJ-VAL-163` |
| Tanggal kontrak tidak sah | Buat, ubah, ajukan | Mulai > akhir; tanggal tanda tangan kosong saat diajukan; tanggal janji tahap di luar masa kontrak | "Tanggal kontrak tidak sah: {rincian}." | 422 `PBJ-VAL-164` |
| Jadwal tidak cocok | Buat, ubah, ajukan, addendum | Σ kuantitas tahap per barang ≠ kuantitas barang; jasa: tahap tanpa uraian atau Σ nilai tahap ≠ nilai kontrak (`PBJ-DEC-129`) | "Jadwal tidak cocok dengan barang kontrak: {rincian}." | 422 `PBJ-VAL-165` |
| Termin tidak cocok | Buat, ubah, ajukan, addendum | Σ termin ≠ nilai (kontrak atau usulan addendum); syarat `BAST_COUNT` melebihi jumlah tahap (`PBJ-DEC-012`) | "Jumlah termin Rp {jumlah} harus sama dengan nilai Rp {nilai}." | 422 `PBJ-VAL-166` |
| Geser jadwal melewati akhir kontrak | Ubah jadwal manual | Tanggal baru > tanggal akhir kontrak (`PBJ-DEC-119`) | "Tanggal baru melewati akhir kontrak {tanggal}. Ajukan addendum waktu." | 422 `PBJ-VAL-167` |
| Addendum berjalan | Buat addendum, selesaikan, putuskan | Ada addendum `DRAFT`/`PENDING_APPROVAL`/`RETURNED` | "Masih ada addendum {nomor} yang berjalan." | 409 `PBJ-VAL-168` |
| Addendum tanpa perubahan | Ajukan addendum | Tidak ada jenis perubahan, atau isi sama dengan kontrak | "Addendum tidak mengubah apa pun." | 422 `PBJ-VAL-169` |
| Kuantitas di bawah yang diterima | Ajukan addendum | Kuantitas baru < kuantitas sudah ber-BAST | "{barang}: sudah diterima {n}; kuantitas baru tidak boleh lebih kecil." | 422 `PBJ-VAL-170` |
| Pemeriksa = pencatat | Catat pemeriksaan/BAST | Pengguna = pencatat kontrak (`PBJ-DEC-122`) | "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya." | 403 `PBJ-VAL-171` |
| Nomor GR wajib | Catat pemeriksaan barang | GR kosong (`PBJ-DEC-113`) | "Isi nomor GR BLM untuk pemeriksaan barang." | 422 `PBJ-VAL-172` |
| Nomor GR ganda | Catat pemeriksaan barang | GR sudah dipakai pemeriksaan berlaku paket yang sama | "Nomor GR {nomor} sudah dipakai pemeriksaan {nomor PMR}." | 409 `PBJ-VAL-173` |
| Kuantitas melebihi sisa | Catat pemeriksaan | Σ diterima berlaku + diterima baru > kuantitas kontrak | "{barang}: sisa yang belum diterima {n}." | 422 `PBJ-VAL-174` |
| Seluruhnya ditolak tanpa NCR kritis | Catat pemeriksaan | Tidak ada yang diterima dan tidak ada NCR kritis di simpan yang sama (`D-KP-03`) | "Pemeriksaan yang seluruhnya ditolak wajib disertai NCR kritis." | 422 `PBJ-VAL-175` |
| Belum lengkap diterima | Selesaikan kontrak | Ada kuantitas/tahap belum ber-BAST (`PBJ-DEC-121`) | "Belum dapat diselesaikan: {rincian} belum diserahterimakan." | 422 `PBJ-VAL-176` |
| Alasan wajib | Putuskan, selesaikan, geser jadwal, batalkan pemeriksaan | Alasan kosong | "Tuliskan alasannya." | 422 `PBJ-VAL-177` |
| Pemeriksaan tidak dapat dibatalkan | Batalkan pemeriksaan | Masih ada NCR terbuka dari pemeriksaan itu (`D-KP-05`) | "Tutup NCR {nomor} lebih dulu." | 409 `PBJ-VAL-178` |
| Catatan penutupan NCR | Tutup NCR | Catatan kosong (`PBJ-DEC-120`) | "Tuliskan tindak lanjut yang sudah dilakukan." | 422 `PBJ-VAL-179` |

**Contoh:** pemeriksa Dedi mencatat GR-2027-0877 untuk 10 kursi roda (diterima 8, ditolak 2) dengan NCR kritis "retur/ganti"
→ tersimpan, BAST-000004 lahir untuk 8 unit. Pemeriksaan kedua memakai GR-2027-0877 lagi → 409 `PBJ-VAL-173`.

## 2. Penolakan tanpa kode khusus

| Keadaan | Jawaban |
| --- | --- |
| Kontrak di luar cakupan unit | 404 |
| Tanpa izin endpoint | 403 dari mesin hak akses |
| Mengubah nilai/harga tanpa `ProcurementContract : ReadPrice` | 403 (pola `BE-PBJ-PS-007` D-3) |
| Aturan SPK/Kontrak aktif yang rentangnya tumpang tindih dengan metode sama | 409 tanpa `errors.code`, pesan menyebut aturan yang bentrok (pola master metode) |
| Hapus aturan yang sudah dipakai kontrak | 400 `PBJ-VAL-071` |
| Alur persetujuan belum dikonfigurasi | 409 `PBJ-VAL-091` |
