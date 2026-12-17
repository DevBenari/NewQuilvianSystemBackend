# Kontrak & Pelaksanaan — Arsitektur Frontend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, sub-modul `kontrak-pelaksanaan` (`PBJ-KP`) · status **`approved`** (`PBJ-DEC-140`, 3 Desember 2026) · amandemen A-1 **`approved`** (`PBJ-DEC-150`, Pengguna sesi, 14 Desember 2026; set kontrak 1.2) · amandemen A-2 **`approved`** (`PBJ-DEC-153`, Pengguna sesi, 17 Desember 2026; set kontrak 1.3) |
| Masukan | `02-backend-architecture.md`, `contracts/*` 1.0 (approved); `PBJ-FE-001`..`004`; `PBJ-DEC-114`, `125`, `131`. **A-1:** `PBJ-KP-PERM` 1.1 bagian 4.1 (`PBJ-DEC-142`, `143`, `148`); `PBJ-DEC-149`; `PBJ-PP-API` 1.6 §Common / Attachment; laporan `FE-PBJ-KP-009`. **A-2:** `PBJ-PP-API` 1.7 §Common / Attachment; `PBJ-KP-PERM` 1.3 bagian 4.1; `PBJ-DEC-152`; laporan `BE-PBJ-019` (`perencanaan-permintaan`, uji Playwright `AT-PP-92-403` dan `AT-PP-92-409`, bagian 7) |
| Repository | `V2QuilvianSystemFrontendDev` @`9e5b174e2`. A-1 dicocokkan dengan frontend @`1bf688861` dan backend @`246836c8b` (DTO `AddendumResponse`, `InspectionResponse`, `BastResponse`, `NcrResponse`). A-2 dicocokkan dengan frontend @`51ec9ca78` (`procurement-attachment-panel.jsx`, `use-procurement-attachments.jsx`, `isAttachmentWindowClosed` di `procurement-utils.jsx`, `InstanceAxios.jsx`, `contract-detail-view.jsx`, `contract-addendum-detail-view.jsx`, `contract-bast-detail-view.jsx`, `contract-nonconformance-detail-view.jsx`) dan backend @`14a8e3177` ditambah `BE-PBJ-019` |
| Kewenangan UI | `PBJ-FE-001` nama menu SOURCE (menu 7 dan 9 memakai nama SOURCE; menu 8 memakai label final `PBJ-DEC-114`); `PBJ-FE-004` standar layar daftar; rupa lain `PBJ-FE-002` `DEV_DISCRETION`; `PBJ-FE-003` invariant keamanan tampilan |

## Riwayat perubahan

| Revisi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| Revisi 2 | 3 Desember 2026 | `approved` (`PBJ-DEC-140`) | Arsitektur frontend awal sub-modul |
| Amandemen A-1 | 11 Desember 2026 | `approved` (`PBJ-DEC-150`, 14 Desember 2026) | Bagian 4.4 baru: wilayah Lampiran di Detail Addendum (`-06`), tab Pemeriksaan & BAST (`-03`) dan Detail BAST (`-14`), serta Detail NCR (`-15`), menurut `PBJ-KP-PERM` 1.1 bagian 4.1 dan `PBJ-DEC-149`. Baris Lampiran dan Pemeriksaan & BAST di bagian 4.1 disamakan dengan jendela unggah. Bagian 2, 5, 6, dan 7 menyebut lampiran. Bagian 1 dan 3 (peta butir menu) tidak berubah; tidak ada layar, route, atau butir menu baru. Membuka gerbang `{03-FE §4 Lampiran}` task `FE-PBJ-KP-010` |
| Amandemen A-2 | 17 Desember 2026 | `approved` (`PBJ-DEC-153`, 17 Desember 2026) | Bagian 4.4.1: tabel endpoint dan butir 2 menyebut 403 `PBJ-VAL-084` (pesan server di panel, dokumen induk tidak dimuat ulang); kalimat "Selama `BE-PBJ-018` ⛔ …" menjadi riwayat. Bagian 6 baris "Unggah lampiran ditolak" menyebut 403. Mencatat perilaku yang sudah berjalan di frontend `51ec9ca78`; tanpa perubahan source, layar, route, atau butir menu |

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
| `FE-PBJ-KP-03` | Detail Kontrak | Tab Ringkasan, Barang, Jadwal, Termin, Addendum, Pemeriksaan & BAST, NCR, Kendala, Lampiran, Persetujuan, Riwayat; aksi ajukan/tarik/selesaikan/putuskan; lampiran tiap pemeriksaan di tab Pemeriksaan & BAST (A-1) |
| `FE-PBJ-KP-04` | Termin Pembayaran | Termin lintas kontrak: syarat, status syarat, status bayar ("Belum tersedia" di MVP) |
| `FE-PBJ-KP-05` | Perubahan Kontrak | Daftar addendum |
| `FE-PBJ-KP-06` | Form/Detail Addendum | Perbandingan sekarang vs usulan, pratinjau komitmen dan tanda "melewati pagu"; Lampiran naskah addendum di Detail (A-1) |
| `FE-PBJ-KP-07` | Purchase Order (PO) | Tampilan baca nomor PO paket berkontrak; tautan ke halaman Finance hanya bila berizin Finance (`PBJ-DEC-125`) |
| `FE-PBJ-KP-08` | Jadwal Kirim / Progres Jasa / Keterlambatan | Tahap lintas kontrak; tiga butir menu dengan saringan awal berbeda (semua, jasa, terlambat) |
| `FE-PBJ-KP-09` | Perubahan Jadwal | Jejak perubahan tanggal janji |
| `FE-PBJ-KP-10` | Kendala | Kendala lintas kontrak |
| `FE-PBJ-KP-11` | Serah Terima Barang | Tampilan baca nomor GR dari pemeriksaan; tautan Finance bila berizin (`PBJ-DEC-125`) |
| `FE-PBJ-KP-12` | Pemeriksaan / Serah Terima Pengerjaan | Daftar pemeriksaan (barang atau jasa) |
| `FE-PBJ-KP-13` | Catat Pemeriksaan | Form barang (nomor GR, kuantitas) atau jasa (hasil), BAST, NCR awal |
| `FE-PBJ-KP-14` | BAST | Daftar dan detail BAST, unduh dokumen; Detail BAST memuat lampiran pemeriksaan asalnya (A-1) |
| `FE-PBJ-KP-15` | Ketidaksesuaian | Daftar NCR + detail dan tutup; Lampiran NCR di Detail (A-1) |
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
| Pemeriksaan & BAST | Pemeriksaan, BAST, NCR terkait | Detail | Catat Pemeriksaan (`ProcurementInspection : Create`), Batalkan (`Cancel`); Lampiran per baris pemeriksaan (bagian 4.4.3, A-1) | "Belum ada pemeriksaan" |
| NCR | NCR kontrak | Detail | Tutup NCR (`ProcurementNonConformance : Close`) | "Tidak ada ketidaksesuaian" |
| Kendala | Kendala | Detail | + Kendala, Selesaikan (`Monitor`) | "Tidak ada kendala" |
| Lampiran | Arsip kontrak | `ProcurementAttachmentPanel` (`PBJ_CONTRACT`) | Unggah, Ganti versi, Tarik: `ProcurementAttachment : Upload` dan `ProcurementContract : Update`, selama kontrak `DRAFT`, `RETURNED`, atau `ACTIVE` (`PBJ-DEC-142`; A-1 menyamakan teks dengan `FE-PBJ-KP-009` ✅). Di luar itu hanya baca | Kategori harga tersembunyi tanpa izin |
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

### 4.4 Lampiran dokumen pelaksanaan (amandemen A-1, `PBJ-DEC-150`)

Bagian ini menetapkan di mana petugas menempelkan berkas ke addendum, pemeriksaan, dan NCR. Jendela unggah, kategori, dan
izinnya sudah approved di `PBJ-KP-PERM` 1.1 bagian 4.1 (`PBJ-DEC-142`, `143`, `148`) dan sudah ditegakkan backend
(`BE-PBJ-KP-005` D-2..D-4, uji ulang `BE-PBJ-017` D-2). Letak panel pemeriksaan diputuskan `PBJ-DEC-149`. Tidak ada endpoint,
layar, route, atau butir menu baru.

#### 4.4.1 Aturan bersama ketiga layar

Ketiga layar memakai `ProcurementAttachmentPanel` yang sudah ada, sama seperti arsip kontrak (`FE-PBJ-KP-009` ✅). Panel
menerima jenis dokumen, id dokumen, penanda hanya baca, dan daftar kategori. Datanya dari endpoint lampiran `Common` milik
`perencanaan-permintaan` (`PBJ-PP-API` 1.6 §Common / Attachment):

| Endpoint | Dipakai untuk | Jawaban yang ditangani layar |
| --- | --- | --- |
| `GET /attachments?documentType=…&documentId=…` (`includeHistory=true` untuk semua versi) | Daftar lampiran | 200; daftar kosong bila pembaca tidak berhak |
| `POST /attachments` (multipart; `attachmentCategory`, `replacesAttachmentId` untuk versi baru) | Unggah dan Ganti versi | 201; 403 `PBJ-VAL-084` (A-2); 409 `PBJ-VAL-083`; 422 `PBJ-VAL-080`..`082`; 404 |
| `GET /attachments/{id}/download` | Unduh | Berkas; 404 |
| `POST /attachments/{id}/deactivate` | Tarik | 200; 403 `PBJ-VAL-084` (A-2); 409 `PBJ-VAL-083`; 404 |

Kapan tombol Unggah, Ganti versi, dan Tarik tampil:

| Jenis dokumen | Layar | Tombol tampil bila | Kategori yang ditawarkan (wajib dipilih) | Sumber status di layar |
| --- | --- | --- | --- | --- |
| `PBJ_CONTRACT_ADDENDUM` | `-06` Detail Addendum | Addendum `DRAFT` atau `RETURNED`, kontrak `ACTIVE`, pengguna memegang `ProcurementAttachment : Upload` dan `ProcurementContractAddendum : Update` | Naskah addendum (`ADDENDUM`), Lainnya (`LAINNYA`). Bila `canViewPrice` = `false`, hanya Lainnya | `GET /procurement-contract-addenda/{id}`: `status`, `contractStatus`, `canViewPrice` |
| `PBJ_INSPECTION` | `-03` tab Pemeriksaan & BAST; `-14` Detail BAST | Pemeriksaan `RECORDED`, kontrak bukan `COMPLETED`, `TERMINATED`, atau `REJECTED`, pengguna memegang `ProcurementAttachment : Upload` dan `ProcurementInspection : Create` | BAST bertanda tangan (`BAST`), Foto (`FOTO`), Lainnya (`LAINNYA`) | `-03`: status baris pemeriksaan dan status kontrak dari `GET /procurement-contracts/{id}`. `-14`: `GET /procurement-inspections/{inspectionId}` (`status`, `contractStatus`), dengan `inspectionId` dari `GET /procurement-basts/{id}` |
| `PBJ_NCR` | `-15` Detail NCR | NCR `OPEN`, kontrak bukan `COMPLETED`, `TERMINATED`, atau `REJECTED`, pengguna memegang `ProcurementAttachment : Upload` dan `ProcurementNonConformance : Create` | Foto (`FOTO`), Lainnya (`LAINNYA`) | `GET /procurement-nonconformances/{id}`: `status`, `contractStatus` |

Aturan yang berlaku di ketiga layar:

1. **Membaca.** Wilayah Lampiran tampil bagi pengguna yang memegang `ProcurementAttachment : Read` dan izin baca dokumennya.
   Tanpa `ProcurementAttachment : Read`, wilayah dan tombol Lampiran tidak ditampilkan, bukan diganti pesan galat. Di luar
   jendela, panel tetap tampil hanya baca: lampiran addendum yang sudah diajukan, pemeriksaan yang batal, dan NCR yang sudah
   ditutup tetap dapat dibuka dan diunduh.
2. **Server yang memutuskan** (`PBJ-FE-003`). Penanda jendela di layar hanya menyembunyikan tombol. Bila server menolak,
   pesan server tampil di panel apa adanya:
   - 422 `PBJ-VAL-080`..`082` (kategori, jenis berkas, atau ukuran) → berkas tidak tersimpan, panel tetap terbuka.
   - 409 `PBJ-VAL-083` (jendela tertutup sementara layar masih terbuka, misalnya pemeriksaan dibatalkan petugas lain atau
     kontrak baru saja diselesaikan) → dokumen induk dimuat ulang supaya tombol ikut tertutup.
   - 403 `PBJ-VAL-084` (A-2; dokumen masih di dalam jendela, tetapi pengguna tidak lagi memegang izin ubahnya, misalnya
     butir izin dicabut admin sementara layar masih terbuka) → pesan server "Anda tidak berhak mengubah lampiran dokumen
     ini." tampil di panel, berkas tidak tersimpan, dan dokumen induk **tidak** dimuat ulang. Keadaan dokumen tidak berubah,
     jadi memuat ulang dokumen tidak akan menutup tombol. `InstanceAxios` juga mengirim event `quilvian:access-denied` untuk
     setiap 403. Di frontend `51ec9ca78`
     belum ada penerima event yang terpasang, sehingga yang terlihat pengguna hanya pesan di panel. Pengguna menerima
     perilaku ini pada 17 Desember 2026 (laporan `BE-PBJ-019` bagian 7).
   Panel tidak menafsirkan ulang pesan mana pun. Bunyi pesan 409 per jenis dokumen ada di `PBJ-KP-PERM` 1.3 bagian 4.1.
   Sampai A-1 tercatat bahwa selama `BE-PBJ-018` ⛔ belum selesai, teks `PBJ-VAL-083` bisa berbunyi "sudah final" walaupun
   sebabnya hak ubah; sejak `BE-PBJ-018` ✅ dan `BE-PBJ-019` ✅ kalimat itu menjadi riwayat.
3. **Unggah sesudah dokumen tersimpan.** Lampiran butuh id dokumen, sehingga form buat addendum dan form Catat Pemeriksaan
   (`-13`) tidak memuat panel. Sesudah addendum draf pertama tersimpan, layar sudah pindah ke Detail Addendum. Sesudah
   pemeriksaan tercatat, tombol "Lihat BAST" dan "Buka kontrak" pada kartu hasil simpan menjadi jalan ke panel.
4. **Kategori dipilih dari daftar tetap**, tidak diketik. Pemeriksaan dan NCR tidak punya kategori bawaan, jadi tombol Unggah
   menunggu kategori terpilih. Addendum punya bawaan `ADDENDUM` di server, tetapi layar tetap meminta kategori dipilih supaya
   sama dengan arsip kontrak. Hanya `ADDENDUM` yang tertutup harga di bagian ini. Pemeriksa tanpa `ReadPrice` tetap melihat
   seluruh lampiran pemeriksaan dan NCR.
5. **Cegah ganda.** Tombol unggah nonaktif selama unggah berjalan (perilaku panel yang sudah ada).

#### 4.4.2 Detail Addendum — `FE-PBJ-KP-06`

```text
┌ Hero: ADD-000002 · SPK-000004 · Draf · [Ubah] [Ajukan] [Buka kontrak]          ┐
├ Rincian (sekarang vs usulan, pratinjau komitmen) | Persetujuan | Riwayat         │
├ Lampiran                                                                         │
│   [Jenis dokumen ▾] [Unggah]                       [Tampilkan semua versi]       │
│   Naskah addendum · addendum-002-ttd.pdf · v1 · [Unduh] [Ganti versi] [Tarik]    │
└──────────────────────────────────────────────────────────────────────────────────┘
Tombol Unggah, Ganti versi, dan Tarik hanya tampil di dalam jendela bagian 4.4.1
```

| Wilayah | Isi | Data | Tombol dan izin | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Lampiran | Naskah addendum bertanda tangan dan berkas pendukung; versi berlaku, atau semua versi bila diminta | `ProcurementAttachmentPanel` (`PBJ_CONTRACT_ADDENDUM`, id addendum); jendela dari `GET /procurement-contract-addenda/{id}` | Unggah, Ganti versi, Tarik: `ProcurementAttachment : Upload` dan `ProcurementContractAddendum : Update`, saat addendum `DRAFT`/`RETURNED` dan kontrak `ACTIVE`. Unduh: `ProcurementAttachment : Read` | "Belum ada lampiran."; tolakan server tampil di panel (bagian 4.4.1 butir 2) |

Contoh: ADD-000002 masih draf untuk SPK-000004 yang Aktif. Tim Pengadaan mengunggah naskah addendum bertanda tangan
berkategori Naskah addendum. Sesudah diajukan, panel hanya baca. Pembaca addendum yang tidak memegang izin baca harga hanya
melihat lampiran berkategori Lainnya.

#### 4.4.3 Lampiran pemeriksaan — tab Pemeriksaan & BAST (`-03`) dan Detail BAST (`-14`) (`PBJ-DEC-149`)

```text
Detail Kontrak, tab Pemeriksaan & BAST
┌ Pemeriksaan · Hasil · BAST · NCR · Pemeriksa · Status · Aksi                              ┐
│ PMR-000007 · 8 diterima, 2 ditolak · BAST-000004 · NCR-000003 · Tercatat · [Lampiran] [Batalkan] │
│   └ Lampiran pemeriksaan PMR-000007                                                       │
│       [Jenis dokumen ▾] [Unggah]                                                          │
│       Foto · kiriman-tahap-1.jpg · v1 · [Unduh] [Ganti versi] [Tarik]                     │
└───────────────────────────────────────────────────────────────────────────────────────────┘

Detail BAST
┌ Hero: BAST-000004 · [Kembali] [Buka kontrak] [Unduh BAST] ┐
├ Ringkasan | Barang Diterima                                │
├ Lampiran pemeriksaan PMR-000007                            │
│   [Jenis dokumen ▾] [Unggah]                               │
│   BAST bertanda tangan · bast-000004-ttd.pdf · v1          │
└────────────────────────────────────────────────────────────┘
```

| Wilayah | Isi | Data | Tombol dan izin | Kosong / gagal |
| --- | --- | --- | --- | --- |
| `-03` tombol Lampiran per baris pemeriksaan | Membuka panel lampiran pemeriksaan itu, termasuk pemeriksaan tanpa BAST dan yang sudah batal (hanya baca). Bentuk pembukanya `DEV_DISCRETION` | `ProcurementAttachmentPanel` (`PBJ_INSPECTION`, id pemeriksaan); jendela dari status baris dan status kontrak | Lampiran: `ProcurementAttachment : Read`. Unggah, Ganti versi, Tarik: `ProcurementAttachment : Upload` dan `ProcurementInspection : Create`, saat pemeriksaan `RECORDED` dan kontrak belum final | "Belum ada lampiran." |
| `-14` Lampiran pemeriksaan | Lampiran pemeriksaan asal BAST ini. Judulnya menyebut nomor pemeriksaan, karena berkas melekat pada pemeriksaan, bukan pada BAST (`PBJ_BAST` tidak berlampiran, `PBJ-KP-PERM` 1.1 bagian 4.1) | Panel yang sama, id = `inspectionId` dari `GET /procurement-basts/{id}`; jendela dari `GET /procurement-inspections/{inspectionId}` | Sama dengan baris `-03` | "Belum ada lampiran."; BAST batal → hanya baca; pemeriksaan gagal dibaca → panel hanya baca beserta pesan galatnya (tertutup bila ragu) |

Kartu hasil simpan Catat Pemeriksaan (`-13`) tidak memuat panel (`PBJ-DEC-149`).

Contoh: PMR-000007 tercatat dengan BAST-000004 untuk 8 kursi roda. Pemeriksa mengunduh BAST dari Detail BAST, meminta tanda
tangan penerima dan vendor, lalu mengunggah berkasnya berkategori BAST bertanda tangan dari wilayah Lampiran pemeriksaan di
halaman yang sama. Sesudah kontrak Selesai, panel di kedua layar hanya baca.

#### 4.4.4 Detail NCR — `FE-PBJ-KP-15`

```text
┌ Hero: NCR-000003 · Kritis · Terbuka · [Tutup NCR] ┐
├ Ringkasan NCR | Pemeriksaan dan kontrak asal       │
├ Lampiran                                           │
│   [Jenis dokumen ▾] [Unggah]                       │
│   Foto · rangka-bengkok-1.jpg · v1 · [Unduh] [Tarik] │
├ Penutupan NCR | Riwayat NCR                        │
└────────────────────────────────────────────────────┘
```

| Wilayah | Isi | Data | Tombol dan izin | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Lampiran | Foto ketidaksesuaian dan berkas pendukung | `ProcurementAttachmentPanel` (`PBJ_NCR`, id NCR); jendela dari `GET /procurement-nonconformances/{id}` | Unggah, Ganti versi, Tarik: `ProcurementAttachment : Upload` dan `ProcurementNonConformance : Create`, saat NCR `OPEN` dan kontrak belum final. Unduh: `ProcurementAttachment : Read` | "Belum ada lampiran."; NCR tertutup → hanya baca |

Contoh: NCR-000003 (rangka kursi roda bengkok) masih Terbuka, lalu pemeriksa menambah dua foto berkategori Foto. Sesudah NCR
ditutup, foto susulan tidak dapat ditambah, tetapi kedua foto tetap dapat diunduh.

## 5. Aksi per peran

| Peran | Layar utama | Aksi |
| --- | --- | --- |
| Tim Pengadaan | `-01`..`-10`, `-17` | Buat, ubah, ajukan kontrak dan addendum; geser jadwal; progres; kendala; lampiran arsip kontrak dan naskah addendum (bagian 4.1, 4.4.2) |
| Manajer Pengadaan | + `-16` | + Selesaikan, Putuskan; kelola aturan |
| Pemeriksa | `-03`, `-11`..`-15` | Catat pemeriksaan/BAST, NCR, tutup NCR (tanpa nilai); lampiran foto dan BAST bertanda tangan pada pemeriksaan, foto pada NCR terbuka (bagian 4.4.3, 4.4.4) |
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
| Unggah lampiran ditolak (A-1, A-2) | 422 `PBJ-VAL-080`..`082`: pesan server di panel, berkas tidak tersimpan. 409 `PBJ-VAL-083`: pesan server di panel, lalu dokumen induk dimuat ulang (bagian 4.4.1 butir 2). 403 `PBJ-VAL-084` (A-2): pesan server di panel, dokumen induk tidak dimuat ulang. Panel arsip kontrak di tab Lampiran `-03` (`FE-PBJ-KP-009`) sama untuk 422 dan 403; pada 409 panel itu hanya menampilkan pesan dan tidak memuat ulang kontrak, karena aturan muat ulang bagian 4.4.1 butir 2 hanya ditetapkan untuk tiga layar bagian 4.4 |

## 7. Kewenangan UI

| Hal | Status |
| --- | --- |
| Nama butir menu 7 dan 9 | SOURCE (`PBJ-FE-001`) |
| Nama butir menu 8 | Final `PBJ-DEC-114` |
| PO dan Serah Terima Barang sebagai tampilan baca Pengadaan | `PBJ-DEC-125` |
| Satu layar daftar untuk beberapa butir menu dengan saringan awal berbeda | `DEV_DISCRETION` (`PBJ-FE-002`) |
| Pembagian tab, tata letak, warna, ikon | `DEV_DISCRETION` |
| Nilai tidak tampil tanpa izin harga | Invariant (`PBJ-FE-003`, `PBJ-DEC-131`) |
| Jendela unggah lampiran per jenis dokumen | Invariant; server memutuskan (`PBJ-KP-PERM` 1.1 bagian 4.1, `PBJ-DEC-142`, `143`) |
| Lampiran pemeriksaan di tab Pemeriksaan & BAST (`-03`) dan Detail BAST (`-14`); tanpa layar Detail Pemeriksaan | `PBJ-DEC-149` |
| Bentuk pembuka panel per baris pemeriksaan (dialog, baris dibentangkan, bagian); letak wilayah Lampiran di `-06` dan `-15` (tab atau bagian); bunyi label kategori | `DEV_DISCRETION` |
