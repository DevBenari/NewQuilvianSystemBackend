# Rancangan layar — Antrean Penyesuaian Utang Jasa Medis (Finance)

Status: **USULAN, menunggu persetujuan pemilik. Belum ada kode.** Disusun 18 Des 2026. Kontrak fungsional; rupa (warna, jarak, ikon) tetap kebijakan pengembang.
Latar: koreksi Medical Fee yang disetujui, saat utang AP sudah diakui, otomatis melahirkan permohonan `FinPayableAdjustment` berstatus REQUESTED (K1–K4, 18 Des). Backend sudah lengkap; **FE belum ada sama sekali**, sehingga permohonan itu tidak dapat diputuskan dari UI.

## 1. Apa yang dibangun, dan apa yang tidak

| Dibangun | Tidak dibangun |
|---|---|
| Satu layar daftar antrean: lihat, saring, setujui, tolak | Pembuatan permohonan manual (BE memang tidak menyediakan) |
| Modal keputusan (setujui / tolak beralasan) | Penyelesaian kelebihan bayar (piutang/pengembalian) — tidak ada kontraknya |
| Penanda jumlah REQUESTED di daftar Utang Jasa Medis (jalan masuk) | Kejadian akuntansi PENYESUAIAN-HUTANG (BE belum ada) |
| Bagian riwayat penyesuaian pada detail utang (tahap 2, opsional) | Layar penyesuaian utang supplier (tipe lain, di luar lingkup) |

## 2. Jalan masuk dan izin

| Hal | Usulan | Alasan |
|---|---|---|
| Route | `/finance/medical-service-payables/adjustments` | Rute statis menang atas `[slug]`; tetap di keluarga Utang Jasa Medis |
| Menu | Butir anak baru "Penyesuaian Utang Jasa Medis" di Finance › Transaksi A/P, tepat di bawah "Utang Jasa Medis" (`financeApMedicalServiceAdjustment`) | Izin berbeda dari daftar utang; antrean kerja harian Finance |
| Penjaga layar | `FinanceMedicalServicePayable : Read` | Sama dengan `GET adjustments` |
| Tombol Setujui / Tolak | `FinanceMedicalServicePayable : ApproveAdjustment` (tampil hanya bila berizin) | Izin yang sama dipakai BE untuk setujui dan tolak; berbeda dari izin koreksi Medical Fee |
| Jalan pintas | Tombol "Penyesuaian Utang (N menunggu)" di Hero daftar Utang Jasa Medis | N = `totalData` dari `GET adjustments?status=REQUESTED&pageSize=1` |
| Nama penerima | **Tidak ditampilkan** | Respons BE sengaja tanpa identitas penerima dan tanpa nama pengguna; layar hanya memakai nomor |

## 3. Skema layar

```text
+----------------------------------------------------------------------------------+
| Finance › Transaksi A/P › Penyesuaian Utang Jasa Medis                            |
| Penyesuaian Utang Jasa Medis                          [← Utang Jasa Medis]        |
| Permohonan dari koreksi Medical Fee yang disetujui. Saldo utang berubah hanya     |
| setelah Finance menyetujui.                                                        |
+----------------------------------------------------------------------------------+
| (alert info) N permohonan butuh penyelesaian kelebihan bayar. [Lihat]  <- bila >0 |
| Filter: Status [Menunggu v] [ ] Hanya pengecualian   Cari [no. penyesuaian/utang] |
+----------------------------------------------------------------------------------+
| No. Penyesuaian | Utang | Koreksi MF | Arah | Nilai | Sisa Utang | Status | Aksi    |
| PADJ-2027...    | U-01  | ADJ-2027.. | Kurangi | 100.000 | 400.000 | Menunggu |[Setujui][Tolak]|
| PADJ-2027...    | U-02  | ADJ-2027.. | Kurangi | 900.000 | 300.000 | ⚠ Perlu Penyelesaian |[Tolak]|
+----------------------------------------------------------------------------------+
Klik dua kali baris → panel rincian (alasan, waktu, status utang, alasan penolakan).
```

Kolom: nomor penyesuaian, nomor utang (tautan ke detail utang), nomor koreksi Medical Fee, arah (DEBIT = "Kurangi utang", CREDIT = "Tambah utang"), nilai, sisa utang saat ini, status utang, status permohonan (badge: REQUESTED=warning, APPROVED=active, REJECTED=danger), waktu diajukan, aksi. Urutan dari server (terbaru dulu), tidak diurut ulang di klien.

## 4. Aturan tampilan per baris (dari BE, bukan tebakan FE)

| Keadaan baris | Tampilan | Sumber aturan |
|---|---|---|
| REQUESTED biasa | [Setujui] [Tolak] | — |
| `exceptionCode = OVERPAYMENT_REVIEW` (kurangi > sisa utang) | Badge "Perlu Penyelesaian Kelebihan Bayar", **[Setujui] disembunyikan**, hanya [Tolak]; teks dari `exceptionMessage` | BE menolak setujui dengan 409 + `errors.code` |
| REQUESTED, pengaju = pengguna saat ini | [Setujui]/[Tolak] nonaktif, tooltip "Pengaju tidak boleh memutuskan permohonannya sendiri" | `requestedBy` = id pengguna; satu-satunya aturan independensi yang dapat diprediksi FE |
| APPROVED / REJECTED | Tanpa aksi; REJECTED menampilkan alasan penolakan | — |
| Pembuat/penyetuju koreksi Medical Fee = pengguna saat ini | **Tidak dapat diprediksi FE** (id itu tidak dikirim). Tombol aktif; BE menjawab 422 dan FE menampilkan pesannya | BE |

## 5. Modal keputusan

Memakai ulang pola `decide-receivable-modal.jsx` (`ConfirmModal`, `requireReason` untuk tolak, `loading`/`disabled` = sibuk sehingga tidak dapat ditekan dua kali).

- **Setujui**: judul "Setujui Penyesuaian Utang?"; isi memuat nomor, arah, nilai, sisa utang saat ini **dan sisa sesudahnya** (dihitung hanya untuk tampilan: DEBIT → sisa − nilai, CREDIT → sisa + nilai; nilai resmi tetap dari BE). Peringatan: "Saldo utang akan berubah dan satu mutasi PENYESUAIAN dicatat."
- **Tolak**: wajib alasan 1–500 karakter (BE: kosong → 400, >500 → 400). Peringatan: "Nilai jasa di Medical Fee sudah berubah; utang tidak ikut berubah bila ditolak."
- Permintaan membawa `expectedRowVersion` dari baris.

## 6. Penanganan galat (sama gaya dengan pengaman 409 koreksi jasa)

| Respons BE | Arti | Perilaku FE |
|---|---|---|
| 409 + `errors.code = OVERPAYMENT_REVIEW` | Kurangi > sisa utang | Tutup modal, muat ulang; baris tampil sebagai pengecualian. Dibedakan **dari kode**, bukan teks |
| 409 "Data telah berubah. Muat ulang…" | rowVersion basi | Toast, tutup modal, muat ulang |
| 409 "Koreksi Medical Fee … tidak berstatus Approved" / "tidak lagi cocok…" | Sumber berubah | Toast dengan pesan BE; tutup modal; sarankan Tolak |
| 422 "Pengaju tidak boleh…" / "Pembuat atau penyetuju koreksi di Medical Fee…" | Independensi | Toast pesan BE; modal ditutup; tidak dicoba ulang |
| 422 "Permohonan ini sudah diputuskan sebelumnya" | Keputusan lain lebih dulu | Toast, muat ulang |
| 422 "menghabiskan seluruh utang yang belum pernah dibayar" | Pembatalan utang belum tersedia | Toast pesan BE; hanya jalan keluar Tolak (**tidak ditandai pengecualian oleh daftar**, lihat risiko R-2) |
| 422 "utang … dibatalkan" | Utang CANCELLED | Toast; hanya Tolak |
| 404 | Penyesuaian/utang hilang | Toast; muat ulang |
| 400 alasan kosong/ >500 | Validasi | Galat di bidang alasan; modal tetap terbuka |
| 403 | Tanpa izin | `AccessDeniedGate` |

## 7. Inventaris pemakaian ulang (REUSE > EXTEND > NEW)

| Kebutuhan | Keputusan | Berkas |
|---|---|---|
| Halaman, Hero, filter, tabel, paginasi, alert, toast, breadcrumb | REUSE | komponen `base-features` dan `FinanceBreadcrumb` seperti `medical-service-payable-view.jsx` |
| Modal setujui/tolak beralasan | REUSE `ConfirmModal`; pembungkus tipis NEW mengikuti `decide-receivable-modal.jsx` | `medical-service-payable-adjustment-decide-modal.jsx` |
| Service Axios | EXTEND `MedicalServicePayableService`: `getAdjustments`, `approveAdjustment`, `rejectAdjustment` | `medical-service-payable-service.js` |
| Konstanta (status, arah, label, pesan, izin `approveAdjustment`) | EXTEND | `medical-service-payable-constants.jsx` |
| Normalisasi/format/penjelas galat | EXTEND (`getMedicalServicePayableErrorMessage` dan sejenisnya) | `medical-service-payable-utils.jsx` |
| Hook daftar + keputusan | NEW (pola `use-medical-service-payable-list.jsx`) | `use-medical-service-payable-adjustment-list.jsx` |
| View + kolom | NEW (pola yang sama) | `medical-service-payable-adjustment-view.jsx`, `…-table-columns.jsx` |
| Route + menu | NEW | `app/finance/medical-service-payables/adjustments/page.jsx`, `menu-items.jsx` |
| CSS | Tidak ada (token dan modul gaya yang sama) | — |

Ranjau yang sudah dicatat: `DataTable` hanya memakai `data` + `column.render`; `DataFilter` memakai `searchKeyword`/`onReset`; `AccessDeniedGate` memakai `error`; `ConfirmModal.disabled` = sibuk (kunci Batal) — syarat simpan lewat `confirmProps.disabled`.

## 8. Perilaku yang MUST benar

1. Layar tidak menghitung saldo resmi; "sisa sesudah" hanya pratinjau tampilan.
2. Tombol keputusan tidak dapat ditekan dua kali (busy); satu keputusan per baris pada satu waktu.
3. Tidak ada nama penerima atau nama pengguna; hanya nomor.
4. Setelah keputusan atau galat benturan, daftar dimuat ulang dari server.
5. Baris yang diputuskan tetap terlihat (filter status), tidak hilang diam-diam.
6. Pengecualian dibedakan dari `errors.code`, bukan dari teks pesan.

## 9. Rencana pengujian

- Unit (`tests/unit/*.test.mjs`, tanpa build): normalisasi baris; aturan tampil aksi (biasa, pengecualian, pengaju = pengguna, bukan REQUESTED); pratinjau sisa sesudah (DEBIT/CREDIT); penjelas galat (OVERPAYMENT dari kode, stale, independensi, sudah diputuskan, alasan); params daftar.
- Runtime: dev server + Playwright dengan API di-mock (lihat catatan verifikasi runtime): daftar, filter pengecualian, setujui sukses, tolak tanpa alasan ditolak, 409 OVERPAYMENT, 422 independensi, izin Read tanpa ApproveAdjustment (tanpa tombol).
- BE (sudah ada): tes `FinanceMedicalServicePayableAdjustmentService` perlu diperiksa cakupannya — belum diaudit.

## 10. Risiko dan keputusan terbuka untuk pemilik

| # | Hal | Rekomendasi |
|---|---|---|
| **D-1** | Menu terpisah (rekomendasi) atau tab di layar Utang Jasa Medis? | Menu terpisah + tombol jalan pintas |
| **D-2** | Tahap 2: bagian riwayat penyesuaian di detail utang (`GET adjustments?payableId=`) | Ya, setelah layar utama stabil |
| **R-1 (penting)** | **Tolak membuat nilai jasa di Medical Fee (sudah berubah) berselisih dari utang AP (tidak berubah).** Tidak ada mekanisme "kembalikan koreksi". Jejak pembayaran Medical Fee akan menunjukkan selisih (`AP_PAYABLE_MISMATCH`). Perlu aturan: setelah tolak, apakah koreksi balik di Medical Fee, atau selisih diterima dan dicatat? | Keputusan pemilik sebelum layar dirilis |
| **R-2** | Pengurangan yang menghabiskan seluruh utang yang belum pernah dibayar baru ditolak saat disetujui (422), tidak ditandai sebagai pengecualian di daftar (hanya `amount > sisa` yang ditandai) | Perubahan kecil BE: tandai juga kasus ini di `ApplyException`; tanpa itu pengguna baru tahu setelah mencoba |
| **R-3** | Pengaju (penyetuju koreksi Medical Fee) tidak punya nama di respons, sedangkan aturan independensi bergantung padanya | Tetap tanpa nama (privasi); andalkan pesan BE |
| **R-4** | Kejadian akuntansi PENYESUAIAN-HUTANG belum ada: saldo utang berubah tetapi jurnal tidak otomatis | Catat sebagai batasan yang diketahui di layar atau dokumen; menunggu kontrak Accounting |
| **R-5** | Izin `ApproveAdjustment` baru harus diberikan di Akses Role sebelum layar berguna | Bagian operasional rilis |

## 11. Usulan pecahan tugas (ID usulan, belum terdaftar di roadmap)

1. FE-FIN-ADJ-001 service + konstanta + utils + unit tes.
2. FE-FIN-ADJ-002 hook + view + kolom + modal + route + menu + tombol jalan pintas.
3. FE-FIN-ADJ-003 (tahap 2) riwayat penyesuaian pada detail utang.
4. BE-FIN-ADJ-001 (kecil, bila R-2 disetujui) penanda pengecualian untuk "menghabiskan seluruh utang".

Tidak ada migration. Tidak ada perubahan kontrak BE untuk tugas 1–3.

## 12. Status pembangunan (18 Des 2026) — FE-FIN-ADJ-001..003 🟡

Keputusan pemilik: **D-1 setuju** (menu terpisah), **D-2 setuju** (riwayat di detail utang). R-1/R-2 ditetapkan pemilik sebagai gerbang rilis operasional; pekerjaan BE-nya **belum dirancang/dibangun** (lihat bagian 13).

Dibangun di `QuilvianSystemFrontendDev` (tanpa perubahan backend, tanpa migration, tanpa CSS/komponen dasar baru):

| Berkas | Perubahan |
|---|---|
| `lib/constants/finance/payable/medical-service-payable-constants.jsx` | EXTEND: aksi `approveAdjustment`, `adjustmentRoute`, `MEDICAL_SERVICE_ADJUSTMENT_*` (status, arah, kode pengecualian, pesan) |
| `lib/services/finance/medical-service-payable-service.js` | EXTEND: `getAdjustments`, `approveAdjustment`, `rejectAdjustment` |
| `utils/finance/payable/medical-service-payable-utils.jsx` | EXTEND: normalisasi, params, `getMedicalServiceAdjustmentRowRules`, `previewMedicalServiceAdjustmentOutstanding`, `explainMedicalServiceAdjustmentError` |
| `lib/hooks/finance/payable/use-medical-service-payable-adjustment-list.jsx` | NEW: daftar + keputusan (penjaga klik ganda) |
| `lib/hooks/finance/payable/use-medical-service-adjustment-pending-count.jsx` | NEW: jumlah menunggu untuk tombol pintas |
| `lib/hooks/finance/payable/use-medical-service-payable-adjustment-history.jsx` | NEW: riwayat per utang |
| `components/view/finance/payable/medical-service/*adjustment-view.jsx`, `*adjustment-decide-modal.jsx`, `*table-columns.jsx` (EXTEND) | NEW/EXTEND: layar, modal, kolom (aksi lewat `RowActionMenu`) |
| `app/finance/medical-service-payables/adjustments/page.jsx` | NEW: route statis (didahulukan atas `[slug]`) |
| `utils/menu-sidebar/menu-items.jsx` | Item "Penyesuaian Utang Jasa Medis" (`financeApMedicalServiceAdjustment`) |
| `medical-service-payable-view.jsx`, `...-detail-view.jsx` | Tombol pintas "(N menunggu)"; bagian "Riwayat Penyesuaian" |
| `tests/unit/finance-medical-service-payable-adjustment.test.mjs` | NEW: 21 tes; `finance-medical-service-payable.test.mjs` disesuaikan (daftar aksi bertambah `approveAdjustment`) |

Perilaku: kode pengecualian apa pun (termasuk kode baru R-2 yang belum ada di BE) menutup Setujui dan hanya mengizinkan Tolak; label generik untuk kode tak dikenal. Pengaju = pengguna sekarang → kedua aksi nonaktif beserta petunjuk. Tolak wajib alasan (maks 500). Tanpa izin `ApproveAdjustment` → tanpa kolom Aksi + keterangan hanya-baca.

### Verifikasi
- Unit: `finance-medical-service-payable-adjustment` + `finance-medical-service-payable` + `finance-medical-service-payment` = 50 lulus, 0 gagal (sebelum perbaikan modal; setelah itu dua berkas pertama 35 lulus, 0 gagal).
- ESLint berkas yang diubah: 0 galat, 8 peringatan `react-hooks/set-state-in-effect` (pola yang sama dengan hook daftar yang sudah ada).
- **Browser nyata (dev server :3100 + Playwright, API di-mock, bukan backend asli)**: daftar tampil, 0 galat render; Setujui mengirim `expectedRowVersion`; pratinjau "Sisa Sesudah" tampil; baris pengecualian hanya punya Tolak; baris pengaju = pengguna nonaktif + petunjuk; Tolak ditahan tanpa alasan; 409 → toast + modal tertutup + daftar dimuat ulang; mode hanya-baca tanpa Aksi; detail utang memuat Riwayat Penyesuaian; tombol pintas "(3 menunggu)". Pemeriksaan ini menemukan **bug** (alasan tolak terkirim `"[object Object]"` karena `ConfirmModal` memanggil `onConfirm(event, alasan)`); sudah diperbaiki dan dikunci tes regresi.
- **Belum**: backend asli, `npm run build`, 422 independensi dari BE asli, layar sempit (kolom Aksi di ujung kanan tabel perlu gulir horizontal pada lebar ±1500px).

### Catatan teknis
- Turbopack sempat mati (alokasi memori gagal saat memori bebas rendah); mode `--webpack` gagal pada `coming-soon.module.scss` lama (tidak terkait perubahan ini). Dev server saya sudah dihentikan.

## 13. Gerbang rilis R-1/R-2 (keputusan pemilik) — BELUM DIBANGUN

- **R-1**: koreksi Medical Fee yang ditolak Finance tidak dibalik otomatis; perlu pembalikan terkendali di Medical Fee (persetujuan sendiri, maker-checker, jejak audit, transaksi kompensasi), pengajuan ulang tanpa menggandakan koreksi, indikator "Selisih Belum Diselesaikan", dan **pembayaran diblokir** pada utang yang masih berselisih.
- **R-2**: tandai pengecualian sejak permohonan terbentuk dengan kode usulan `FULL_CANCELLATION_REQUIRED`, `REDUCTION_EXCEEDS_OUTSTANDING`, `PAYABLE_ALREADY_PAID` (divalidasi saat dibuat, ditampilkan, dan disetujui) + pembatalan penuh terkendali untuk utang yang belum pernah dibayar.
- Batasan: tanpa saldo negatif, tanpa piutang otomatis, tanpa hapus riwayat, tanpa bayar saat selisih, tanpa pembalikan tanpa otorisasi+audit, jurnal koreksi bila sudah dijurnal.
- Belum diverifikasi: kebutuhan migration, mekanisme pembatalan yang ada, struktur status. **Layar ini tidak boleh dipakai operasional sebelum R-1/R-2 selesai.**
