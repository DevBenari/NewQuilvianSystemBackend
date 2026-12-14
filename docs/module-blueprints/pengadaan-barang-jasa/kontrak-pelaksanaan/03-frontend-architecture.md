# Kontrak & Pelaksanaan — Arsitektur Frontend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, sub-modul `kontrak-pelaksanaan` (`PBJ-KP`) · status **`approved`** (`PBJ-DEC-140`, 3 Desember 2026) |
| Masukan | `02-backend-architecture.md`, `contracts/*` 1.0 (approved); `PBJ-FE-001`..`004`; `PBJ-DEC-114`, `125`, `131` |
| Repository | `V2QuilvianSystemFrontendDev` @`9e5b174e2` |
| Kewenangan UI | `PBJ-FE-001` nama menu SOURCE (menu 7 dan 9 memakai nama SOURCE; menu 8 memakai label final `PBJ-DEC-114`); `PBJ-FE-004` standar layar daftar; rupa lain `PBJ-FE-002` `DEV_DISCRETION`; `PBJ-FE-003` invariant keamanan tampilan |

## 1. Lokasi kode

Mengikuti pola `pemilihan-penyedia`: route `src/app/corporate/procurement/contracts/**`, view
`src/components/view/corporate/procurement/contract/**`, hook `src/lib/hooks/corporate/procurement/use-contract-*.jsx`, service
`src/lib/services/corporate/procurement/contract-service.js`, `addendum-service.js`, `inspection-service.js`,
`nonconformance-service.js`, `contract-type-rule-service.js`; konstanta di `procurement-constants.jsx`; komponen bersama yang sudah
ada (`ProcurementApprovalPanel`, `ProcurementHistoryPanel`, `ProcurementAttachmentPanel`, `ProcurementStatusBadge`).

## 2. Kebutuhan layar

| Kode | Layar | Isi |
| --- | --- | --- |
| `FE-PBJ-KP-01` | Daftar Kontrak | SPK dan Kontrak (saringan jenis), status, periode; dipakai menu SPK, Kontrak, Arsip Kontrak, Penyelesaian, Monitoring Pesanan dengan saringan awal berbeda |
| `FE-PBJ-KP-02` | Buat Kontrak | Pilih paket siap kontrak, jenis hasil aturan, data minimum, jadwal bertahap, termin |
| `FE-PBJ-KP-03` | Detail Kontrak | Tab Ringkasan, Barang, Jadwal, Termin, Addendum, Pemeriksaan & BAST, NCR, Kendala, Lampiran, Persetujuan, Riwayat; aksi ajukan/tarik/selesaikan/putuskan |
| `FE-PBJ-KP-04` | Termin Pembayaran | Termin lintas kontrak: syarat, status syarat, status bayar ("Belum tersedia" di MVP) |
| `FE-PBJ-KP-05` | Perubahan Kontrak | Daftar addendum |
| `FE-PBJ-KP-06` | Form/Detail Addendum | Perbandingan sekarang vs usulan, pratinjau komitmen dan tanda "melewati pagu" |
| `FE-PBJ-KP-07` | Purchase Order (PO) | Tampilan baca nomor PO paket berkontrak; tautan ke halaman Finance hanya bila berizin Finance (`PBJ-DEC-125`) |
| `FE-PBJ-KP-08` | Jadwal Kirim / Progres Jasa / Keterlambatan | Tahap lintas kontrak; tiga butir menu dengan saringan awal berbeda (semua, jasa, terlambat) |
| `FE-PBJ-KP-09` | Perubahan Jadwal | Jejak perubahan tanggal janji |
| `FE-PBJ-KP-10` | Kendala | Kendala lintas kontrak |
| `FE-PBJ-KP-11` | Serah Terima Barang | Tampilan baca nomor GR dari pemeriksaan; tautan Finance bila berizin (`PBJ-DEC-125`) |
| `FE-PBJ-KP-12` | Pemeriksaan / Serah Terima Pengerjaan | Daftar pemeriksaan (barang atau jasa) |
| `FE-PBJ-KP-13` | Catat Pemeriksaan | Form barang (nomor GR, kuantitas) atau jasa (hasil), BAST, NCR awal |
| `FE-PBJ-KP-14` | BAST | Daftar dan detail BAST, unduh dokumen |
| `FE-PBJ-KP-15` | Ketidaksesuaian | Daftar NCR + detail dan tutup |
| `FE-PBJ-KP-16` | Aturan SPK/Kontrak | Master (Pengaturan Pengadaan) |
| `FE-PBJ-KP-17` | Persetujuan Kontrak | Bagian kontrak pada 11.3: tugas kontrak, addendum, pemutusan, pengecualian (perluasan layar Persetujuan Paket `pemilihan-penyedia`) |

## 3. Peta butir menu

Daftar induk seluruh modul ada di `../02-module-map.md` bagian 3.1.

| Tingkat | Induk | Butir | Route | Layar | Hak akses |
| ---: | --- | --- | --- | --- | --- |
| 1 | Pengadaan Barang & Jasa | 7. Pesanan & Kontrak | — | — | Salah satu izin di bawah |
| 2 | 7 | Purchase Order (PO) | `/corporate/procurement/contracts/purchase-orders` | `-07` | `ProcurementContract : Read` |
| 2 | 7 | SPK | `/corporate/procurement/contracts?type=SPK` | `-01` | `ProcurementContract : Read` |
| 2 | 7 | Kontrak | `/corporate/procurement/contracts?type=CONTRACT` | `-01` | `ProcurementContract : Read` |
| 2 | 7 | Termin Pembayaran | `/corporate/procurement/contracts/terms` | `-04` | `ProcurementContract : Read` |
| 2 | 7 | Perubahan Kontrak | `/corporate/procurement/contracts/addenda` | `-05` | `ProcurementContractAddendum : Read` |
| 2 | 7 | Arsip Kontrak | `/corporate/procurement/contracts/archive` | `-01` (status selesai/diputus, kolom lampiran) | `ProcurementContract : Read` |
| 1 | Pengadaan Barang & Jasa | 8. Monitoring Pelaksanaan | — | — | `ProcurementContract : Read` |
| 2 | 8 | Monitoring Pesanan | `/corporate/procurement/contracts/monitoring` | `-01` (kontrak berjalan, progres penerimaan) | `ProcurementContract : Read` |
| 2 | 8 | Jadwal Kirim | `/corporate/procurement/contracts/stages` | `-08` | `ProcurementContract : Read` |
| 2 | 8 | Progres Jasa | `/corporate/procurement/contracts/stages?type=SERVICE` | `-08` | `ProcurementContract : Read` |
| 2 | 8 | Keterlambatan | `/corporate/procurement/contracts/stages?late=true` | `-08` | `ProcurementContract : Read` |
| 2 | 8 | Perubahan Jadwal | `/corporate/procurement/contracts/schedule-changes` | `-09` | `ProcurementContract : Read` |
| 2 | 8 | Kendala | `/corporate/procurement/contracts/issues` | `-10` | `ProcurementContract : Read` |
| 1 | Pengadaan Barang & Jasa | 9. Serah Terima Hasil | — | — | Salah satu izin di bawah |
| 2 | 9 | Serah Terima Barang | `/corporate/procurement/handovers/goods-receipts` | `-11` | `ProcurementContract : Read` |
| 2 | 9 | Pemeriksaan Barang/Jasa | `/corporate/procurement/handovers/inspections` | `-12` | `ProcurementInspection : Read` |
| 2 | 9 | Serah Terima Pengerjaan | `/corporate/procurement/handovers/inspections?type=SERVICE` | `-12` | `ProcurementInspection : Read` |
| 2 | 9 | BAST | `/corporate/procurement/handovers/basts` | `-14` | `ProcurementInspection : Read` |
| 2 | 9 | Ketidaksesuaian | `/corporate/procurement/handovers/nonconformances` | `-15` | `ProcurementNonConformance : Read` |
| 2 | 9 | Penyelesaian | `/corporate/procurement/contracts/completion` | `-01` (kontrak berjalan siap/menunggu selesai) | `ProcurementContract : Read` |
| 2 | 11 | Persetujuan Paket & Kontrak (bagian kontrak) | `/corporate/procurement/approvals/packages` (sudah ada) | `-17` | `ApprovalInbox : Read` |
| 2 | Pengaturan Pengadaan | Aturan SPK/Kontrak | `/corporate/procurement/settings/contract-type-rules` | `-16` | `ProcurementContractTypeRule : Read` |

Route adalah `DEV_DISCRETION` (`PBJ-FE-002`); nama butir mengikuti SOURCE dan `PBJ-DEC-114`.

**Layar anak:** `-02` dari tombol "+ Buat Kontrak" di `-01` dan dari Detail Paket `pemilihan-penyedia` (paket "Sudah dipesan");
`-03` dari baris `-01`, `-04`, `-05`, `-08`, `-09`, `-10`, `-12`, `-14`, `-15`, `-17`; `-06` dari tab Addendum `-03` dan baris
`-05`; `-13` dari tombol "Catat Pemeriksaan" di tab Pemeriksaan `-03` dan di `-12`.

## 4. Skema fitur per layar

### 4.1 Detail Kontrak — `FE-PBJ-KP-03`

```text
┌ Hero: SPK-000001 · PT Sehat Medika · status · [Ajukan] [Tarik] [Selesaikan] [Putuskan] ┐
├ Ringkasan: paket PKT-000014, PO, jenis, tanggal, nilai*, penanda tangan               │
├ Tab: Barang | Jadwal | Termin | Addendum | Pemeriksaan & BAST | NCR | Kendala | Lampiran │
│       | Persetujuan | Riwayat                                                          │
└──────────────────────────────────────────────────────────────────────────────────────────┘
* nilai tersembunyi tanpa izin baca harga
```

| Wilayah | Isi | Data | Tombol dan izin | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Hero | Nomor, vendor, status | `GET /procurement-contracts/{id}` | Ajukan/Tarik (`Submit`), Selesaikan (`Complete`), Putuskan (`Terminate`) — tampil sesuai status | 404 → "Kontrak tidak ditemukan atau di luar cakupan Anda" |
| Barang | Kuantitas awal/berlaku, diterima, sisa, harga* | Detail | — | — |
| Jadwal | Tahap, tanggal janji, status dan hari terlambat, progres jasa | Detail | Geser jadwal, Catat progres (`Monitor`) | "Belum ada tahap" |
| Termin | Nilai*, syarat, status syarat, status bayar | Detail | — | Status bayar "Belum tersedia" |
| Addendum | Daftar addendum kontrak | Detail | + Addendum (`ProcurementContractAddendum : Create`) | "Belum ada addendum" |
| Pemeriksaan & BAST | Pemeriksaan, BAST, NCR terkait | Detail | Catat Pemeriksaan (`ProcurementInspection : Create`), Batalkan (`Cancel`) | "Belum ada pemeriksaan" |
| NCR | NCR kontrak | Detail | Tutup NCR (`ProcurementNonConformance : Close`) | "Tidak ada ketidaksesuaian" |
| Kendala | Kendala | Detail | + Kendala, Selesaikan (`Monitor`) | "Tidak ada kendala" |
| Lampiran | Arsip kontrak | `ProcurementAttachmentPanel` (`PBJ_CONTRACT`) | Unggah (`ProcurementAttachment : Upload`) | Kategori harga tersembunyi tanpa izin |
| Persetujuan / Riwayat | Linimasa, riwayat | `GET /{id}/approval`, `/{id}/history` | — | "Belum diajukan" |

### 4.2 Catat Pemeriksaan — `FE-PBJ-KP-13`

| Wilayah | Isi | Data | Aturan tampilan | Gagal |
| --- | --- | --- | --- | --- |
| Kepala | Kontrak, tahap, jenis (barang/jasa) | Detail kontrak | Jenis mengikuti kontrak | — |
| Barang | Nomor GR (wajib barang), per barang: dikirim, diterima, ditolak (sisa ditampilkan) | Barang kontrak | Ditolak > 0 meminta NCR | 409 GR ganda → pesan menyebut pemeriksaan pemakai |
| Jasa | Hasil (diterima / dengan catatan / ditolak) | Tahap jasa | — | — |
| BAST | Tanggal, penerima unit, petugas Pengadaan | Unit kontrak | Tampil bila ada yang diterima | — |
| NCR | Tingkat, tindak lanjut, kuantitas, uraian | — | Wajib kritis bila seluruhnya ditolak | 422 `PBJ-VAL-175` |
| Simpan | `POST /procurement-inspections` | — | Tombol nonaktif selama menyimpan (cegah ganda) | 403 `PBJ-VAL-171` → "Anda mencatat kontrak ini…" |

### 4.3 Daftar dan layar lain

Semua daftar (`-01`, `-04`, `-05`, `-07`..`-12`, `-14`, `-15`, `-16`) mengikuti `PBJ-FE-004`: hero tanpa tombol, satu baris saringan
(periode, 1–2 saringan, status, cari, jumlah baris), tabel dengan tombol baris. Form addendum (`-06`) menampilkan dua kolom
"sekarang" dan "usulan", jumlah termin berjalan, dan pratinjau komitmen per unit dengan tanda "melewati pagu". Form buat kontrak
(`-02`) menyalin barang dan nilai dari paket (tidak dapat diubah), menampilkan jenis SPK/Kontrak hasil aturan, dan menghitung
Σ jadwal serta Σ termin saat diketik.

## 5. Aksi per peran

| Peran | Layar utama | Aksi |
| --- | --- | --- |
| Tim Pengadaan | `-01`..`-10`, `-17` | Buat, ubah, ajukan kontrak dan addendum; geser jadwal; progres; kendala |
| Manajer Pengadaan | + `-16` | + Selesaikan, Putuskan; kelola aturan |
| Pemeriksa | `-03`, `-11`..`-15` | Catat pemeriksaan/BAST, NCR, tutup NCR (tanpa nilai) |
| Penyetuju | `-17`, `-03` | Setuju/kembalikan/tolak |
| Keuangan | `-04`, `-03` | Baca termin dan nilai |
| Unit Peminta | `-01`, `-03` (unitnya) | Baca status, jadwal, BAST (tanpa nilai) |

## 6. Penanganan keadaan

| Keadaan | Perilaku |
| --- | --- |
| Memuat / kosong / gagal | Pola komponen bersama; pesan kosong per tab di bagian 4 |
| Data basi (409 `PBJ-VAL-090`) | Toast "Data sudah diubah orang lain" + muat ulang detail |
| Alur belum dikonfigurasi (409 `PBJ-VAL-091`) | Toast dari pesan server |
| Tanpa izin harga | Kolom nilai menampilkan "—" dan tidak dikirim server |
| Simpan ganda | Tombol simpan nonaktif selama permintaan berjalan; ajukan memakai `Idempotency-Key` |

## 7. Kewenangan UI

| Hal | Status |
| --- | --- |
| Nama butir menu 7 dan 9 | SOURCE (`PBJ-FE-001`) |
| Nama butir menu 8 | Final `PBJ-DEC-114` |
| PO dan Serah Terima Barang sebagai tampilan baca Pengadaan | `PBJ-DEC-125` |
| Satu layar daftar untuk beberapa butir menu dengan saringan awal berbeda | `DEV_DISCRETION` (`PBJ-FE-002`) |
| Pembagian tab, tata letak, warna, ikon | `DEV_DISCRETION` |
| Nilai tidak tampil tanpa izin harga | Invariant (`PBJ-FE-003`, `PBJ-DEC-131`) |
