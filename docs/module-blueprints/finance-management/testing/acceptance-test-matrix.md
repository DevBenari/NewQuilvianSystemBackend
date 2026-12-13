# Matriks Uji Penerimaan — Finance Management

| Field | Nilai |
|---|---|
| Contract version | `FIN-TEST-1.12` |
| `last_changed_in` (1.12) | `FIN-TEST-1.12` — AMENDMENT REVISI 18, 6 Oktober 2026 (bagian M baru: kriteria uji integrasi lintas domain untuk S1, S3, S4b, S5, S6 menyusul penutupan gerbang `evidence/23`). Status **`draft`** |
| `last_changed_in` | `FIN-TEST-1.11` — AMENDMENT REVISI 17, 5 Oktober 2026 (bagian L: 63 kriteria uji untuk S2a, S2b, S4a, S7a, S8). Status `approved` (Yasmin, 5 Oktober 2026) |
| Status | `approved` — Revisi 1.12 disetujui pemilik (Yasmin) 6 Oktober 2026 |
| Owner | Yasmin (Product/Domain Owner Finance) |
| `approved_by` / `approved_at` | Yasmin / 2026-10-06 (untuk `1.12`) |
| Input revision | `00-interview-decisions.md` — `FIN-DEC-183`..`202`, `02-backend-architecture.md` bagian P, `contracts/integration-contract.md` bagian P |
| Catatan project test | Project test terpisah belum terdeteksi di repository pada `09101d05`, dan **belum diperiksa ulang** pada `cba60cb0`. Kolom "Jenis test" menyatakan **jenis yang seharusnya**, bukan yang sudah tersedia |

Matriks ini memuat jalur gagal, bukan hanya jalur berhasil. Uji yang hanya membuktikan jalur
berhasil tidak membuktikan apa pun tentang uang.

---

## 1. Fakta masuk dari Billing

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-001` | Fakta AR yang sama dikirim dua kali | Integrasi | Hanya satu `FinBillingHandoffIntake` dan satu `FinReceivable`; permintaan kedua dibalas `409` |
| `FIN-VAL-001` | Dua permintaan pengolahan berjalan hampir bersamaan untuk fakta yang sama | Integrasi, konkuren | Tepat satu piutang tersimpan; satunya gagal karena unique index, bukan karena pemeriksaan di kode |
| `FIN-VAL-002` | Fakta berstatus `CONSUMED` diminta diulang | Integrasi | `422`; tidak ada piutang kedua |
| `FIN-STATE` | Pengolahan gagal di tengah jalan | Integrasi | Status `ERROR`, `ErrorMessage` terisi, **tidak ada** piutang setengah jadi |
| `FIN-STATE` | Fakta `ERROR` diulang dan kali ini berhasil | Integrasi | Status `CONSUMED`, `RetryCount` bertambah satu |

## 2. Piutang

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-011` | Piutang Rp 10.000.000 dilunasi Rp 4.000.000 | Integrasi | Sisa Rp 6.000.000, terbayar Rp 4.000.000, status `PARTIAL`, jumlahnya tetap Rp 10.000.000 |
| `FIN-VAL-010` | Alokasi Rp 12.000.000 ke piutang Rp 10.000.000 | Integrasi | `422`; sisa piutang tidak berubah sama sekali |
| `FIN-VAL-012` | Fakta AR dengan `SourceHandoffKey` yang sudah dipakai | Integrasi | `409`; jumlah baris piutang tetap |
| `FIN-VAL-013` | Fakta AR penjamin datang tanpa satu pun berkas klaim | Integrasi | Piutang **tetap dibuat** berstatus `OUTSTANDING`, `ClaimStatus` = `INCOMPLETE` |
| `FIN-VAL-014` | Penghapusan diajukan atas piutang berstatus `SETTLED` | Integrasi | `422` |
| `FIN-VAL-016` | Fakta AR `EMPLOYEE_BENEFIT` tanpa `BenefitOwnerId` | Integrasi | `422`; piutang tidak dibuat |
| `FIN-STATE` | Aging dihitung untuk piutang jatuh tempo 95 hari lalu | Unit | Masuk kelompok "di atas 90 hari", bukan "61-90" |
| `FIN-STATE` | Aging untuk piutang jatuh tempo tepat 30 hari lalu | Unit | Masuk kelompok "0-30", bukan "31-60" |

## 3. Maker-checker

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-020` | Pengaju koreksi menyetujui koreksinya sendiri | Integrasi | `422` dengan pesan "Pengaju tidak boleh menyetujui permohonannya sendiri" |
| `FIN-VAL-020` | Koreksi disimpan langsung ke database dengan `ApprovedBy` = `RequestedBy` | Integrasi database | Ditolak check constraint, bukan hanya oleh service |
| `FIN-VAL-020` | Pengguna lain yang berwenang menyetujui | Integrasi | Status `APPROVED`, sisa piutang berubah sesuai arah koreksi |
| `FIN-VAL-024` | Koreksi pengurang Rp 5.000.000 atas sisa piutang Rp 3.000.000 | Integrasi | `422`; sisa piutang tetap Rp 3.000.000 |
| `FIN-VAL-025` | Koreksi yang sudah `APPROVED` disetujui lagi | Integrasi | `422`; nilai piutang tidak berubah dua kali |
| `FIN-STATE` | Koreksi masih `REQUESTED` | Integrasi | Sisa piutang **belum** berubah sama sekali |

## 4. Penerimaan dan pembagian bayar-vs-piutang

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-030` | Tender berhasil dikirim dua kali | Integrasi | Satu `FinReceipt`; yang kedua `409` |
| `FIN-VAL-030` | Dua permintaan bersamaan untuk tender yang sama | Integrasi, konkuren | Tepat satu penerimaan; dijaga partial unique index |
| `FIN-DES-011` | Pasien membayar lunas Rp 500.000 di kasir | Integrasi | Satu `FinReceipt` Rp 500.000; **nol** `FinReceivable` untuk jumlah itu |
| `FIN-DES-011` | Pasien membayar Rp 300.000 dari tagihan Rp 500.000, sisanya jadi piutang penjamin | Integrasi | Satu penerimaan Rp 300.000 **dan** satu piutang Rp 200.000. Totalnya Rp 500.000, tanpa dobel-hitung |
| `FIN-VAL-032` | Alokasi Rp 2.500.000 dari penerimaan yang sisa uangnya Rp 2.000.000 | Integrasi | `422` dengan pesan yang menyebut sisa Rp 2.000.000 |
| `FIN-VAL-036` | Penerimaan tunai tanpa `CashierShiftId` | Integrasi | `422` |
| `FIN-VAL-031` | Nominal penerimaan berbeda dari `BilTender.Amount` | Integrasi | `422`; Finance tidak boleh menyimpan nilai yang berbeda |

## 5. Pembalikan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-021` | Penerimaan yang sudah dialokasikan ke piutang dibalik | Integrasi | Baris alokasi pembalik dibuat; piutang **otomatis** kembali `OUTSTANDING`; baris lama tetap ada |
| `FIN-DES-012` | Penerimaan dibalik | Integrasi | Jumlah baris `FinReceipt` **bertambah**, tidak berkurang; baris asli tetap terbaca |
| `FIN-VAL-035` | Alokasi diminta atas penerimaan berstatus `REVERSED` | Integrasi | `422` |
| `FIN-STATE` | Penerimaan `RECONCILED` dibalik | Integrasi | Diizinkan dengan alasan tertulis; menghasilkan baris pembalik |
| `FIN-DES-012` | Riwayat ditelusuri setelah pembalikan | Integrasi | Penerimaan asli, alokasi asli, dan keduanya versi pembalik semuanya terbaca berurutan |

## 6. Utang dan pembayaran rekap

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-040` | Faktur supplier dengan nomor yang sama diinput dua kali | Integrasi | `409`; hanya satu utang |
| `FIN-VAL-041` | Rincian Rp 9.000.000 untuk faktur Rp 10.000.000 | Integrasi | `422` dengan pesan yang menyebut kedua angka |
| `FIN-VAL-042` | Fee dokter yang sama dicatat dua kali | Integrasi | `409`; satu utang dokter |
| `FIN-VAL-043` | Fee dokter yang belum disetujui dicatat sebagai utang | Integrasi | `422` |
| `FIN-VAL-050` | Pembayaran rekap Rp 24.500.000 hanya mengalokasikan Rp 21.500.000 | Integrasi | `422` saat diajukan; pesan menyebut kedua angka |
| `FIN-DEC-019` | Pembayaran rekap melunasi tiga utang dokter sekaligus | Integrasi | Satu `FinPayment`, tiga `FinPaymentAllocation`, ketiga utang menjadi `PAID` |
| `FIN-DEC-019` | Telusur balik dari satu pembayaran rekap | Integrasi | Ketiga fee penyusunnya terbaca beserta nominalnya masing-masing |
| `FIN-VAL-057` | Satu utang dipilih dua kali dalam satu pembayaran | Integrasi | `400`; pembayaran tidak tersimpan |
| `FIN-VAL-054` | Baris alokasi menunjuk utang supplier **dan** utang dokter sekaligus | Integrasi database | Ditolak check constraint |
| `FIN-VAL-051` | Pengaju pembayaran menyetujui pembayarannya sendiri | Integrasi | `422` |
| `FIN-STATE` | Pembayaran berstatus `APPROVED` tetapi belum `PAID` | Integrasi | Sisa utang **belum** berkurang |
| `FIN-STATE` | Pembayaran ditandai `PAID` | Integrasi | Sisa utang baru berkurang saat ini |

## 7. Kas

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-060` | Setoran Rp 5.000.000 padahal saldo tersedia Rp 4.800.000 | Integrasi | `422` dengan pesan menyebut Rp 4.800.000; tidak ada setoran tersimpan |
| `FIN-VAL-061` | Setoran Rp 3.000.000 dari saldo tersedia Rp 4.800.000 | Integrasi | Diterima; saldo tersedia menjadi Rp 1.800.000 |
| `FIN-VAL-060` | Dua petugas memposting setoran hampir bersamaan dari saldo yang sama | Integrasi, konkuren | Satu berhasil, satu ditolak; saldo **tidak pernah** menjadi negatif |
| `FIN-VAL-062` | Layar mengirim saldo tersedia yang sudah basi | Integrasi | Nilai dari layar diabaikan; backend menghitung ulang |
| `FIN-VAL-064` | Penutupan hari sementara masih ada setoran `DRAFT` | Integrasi | `422` dengan pesan menyebut jumlah setoran yang tertunda |
| `FIN-VAL-063` | Penerimaan terlambat masuk untuk tanggal yang sudah `CLOSED` | Integrasi | Angka tanggal itu **tidak berubah**; penerimaan masuk tanggal berikutnya |
| `FIN-DEC-020` | Pencairan kas kecil terjadi pada hari yang sama | Integrasi | `FinDailyCashSnapshot` **tidak berubah** sama sekali |
| `FIN-VAL-066` | Saldo awal hari ini dibandingkan saldo akhir kemarin | Integrasi | Sama persis |

## 8. Kejadian ke Accounting

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-017` | Penyimpanan piutang gagal di tengah transaksi | Integrasi | **Nol** piutang dan **nol** baris kejadian; keduanya batal bersama |
| `FIN-DES-017` | Piutang berhasil disimpan | Integrasi | Tepat satu baris kejadian `PENGAKUAN-PIUTANG` ikut tersimpan |
| ~~`FIN-DEC-004`~~ | ~~Tender berhasil saat tagihan masih `OPEN` → baris `HELD_FOR_FINALIZATION`~~ | — | **DICABUT revisi 1.1** — digantikan `FIN-DEC-030` di bawah |
| ~~`FIN-DEC-004`~~ | ~~Tagihan kemudian menjadi `FINAL` → status berubah `PENDING`~~ | — | **DICABUT revisi 1.1** |
| ~~`FIN-VAL-076`~~ | ~~Worker melewati baris tertahan~~ | — | **DICABUT revisi 1.1**; digantikan `FIN-VAL-078` untuk baris warisan saja |
| `FIN-VAL-072` | Dua kejadian dengan `EventNumber` sama | Integrasi database | Ditolak unique index |
| `FIN-VAL-073` | Kejadian dengan nomor berbeda tetapi identitas sumber sama | Integrasi database | Ditolak unique index lapis kedua |
| `FIN-VAL-074` | Koreksi dikirim dengan `SourceVersion` yang sama | Integrasi | `422`; koreksi tidak terkirim sebagai duplikat |
| `FIN-VAL-071` | Payload memuat `PatientId` | Unit | `422`; kejadian tidak tersimpan |
| `FIN-VAL-070` | Kejadian bermata uang selain `IDR` | Integrasi database | Ditolak check constraint |
| `FIN-DEC-003` | Kejadian `PENGAKUAN-PIUTANG` untuk tagihan yang memuat jasa medis | Integrasi | Payload **tidak** memuat komponen `JASA_MEDIS` |
| `FIN-DEC-003` | Fee dokter kemudian disetujui | Integrasi | Kejadian `PENGAKUAN-HUTANG-DOKTER` terbit terpisah |
| `FIN-STATE` | Accounting membalas `422` | Integrasi | Status `HELD`, **tidak** membuat kejadian baru |
| `FIN-STATE` | Kejadian `FAILED` dikirim ulang manual | Integrasi | Nomor kejadian tetap sama; tidak ada baris baru |

### 8a. Uang muka, deposit, kelebihan bayar, dan selisih kas — AMENDMENT REVISI 3

Seluruh baris di bawah **belum dapat dijalankan** sampai tujuh kode baru diratifikasi Accounting
(`FIN-OQ-017`). Ditulis sekarang supaya kriterianya sudah terkunci sebelum kodenya disentuh.

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-030` | Tender berhasil saat tagihan masih `OPEN` | Integrasi | Penerimaan terlihat penuh di Finance; baris kejadian **`PENERIMAAN-UANG-MUKA` berstatus `PENDING`**, bukan tertahan |
| `FIN-DEC-030` | Tender berhasil saat tagihan sudah `FINAL` | Integrasi | Baris kejadian `PENERIMAAN-KASIR` berstatus `PENDING` |
| `FIN-DEC-030` | Tagihan kemudian `FINAL` dan uang muka dipakai melunasi piutang | Integrasi | Baris kejadian **baru** `PEMAKAIAN-UANG-MUKA-DEPOSIT`; baris `PENERIMAAN-UANG-MUKA` **tidak** diubah |
| `FIN-DES-034`, `FIN-VAL-085` | Penerimaan `PENERIMAAN-UANG-MUKA` dibalik **setelah** tagihannya menjadi `FINAL` | Integrasi | Pembalikannya `PEMBALIKAN-PENERIMAAN-UANG-MUKA` — **bukan** `PEMBALIKAN-PENERIMAAN-KASIR`, walaupun tagihan sekarang `FINAL` |
| `FIN-DES-034` | Penerimaan `PENERIMAAN-KASIR` dibalik | Integrasi | Pembalikannya `PEMBALIKAN-PENERIMAAN-KASIR`, tidak berubah dari perilaku lama |
| `FIN-DEC-040`, `FIN-DES-029` | `BilDepositMovement` `ALLOCATION` disinkronkan | Integrasi | Satu baris intake `DEPOSIT_MOVEMENT` berstatus `CONSUMED`; satu baris kejadian `PEMAKAIAN-UANG-MUKA-DEPOSIT`; **tidak ada** `FinReceipt` baru |
| `FIN-DEC-041` | `BilDepositMovement` `RELEASE` disinkronkan | Integrasi | ~~Baris kejadian `PENGEMBALIAN-UANG-MUKA`, bukan kode pemakaian~~ — **baris uji ini DIGANTIKAN §F.1** oleh AMENDMENT REVISI 9 (`FIN-DES-064`): yang benar justru `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`, karena mutasi `RELEASE` tidak mengeluarkan kas. Memakai baris ini apa adanya akan **meloloskan** kesalahan yang dicegah `FIN-VAL-144` |
| `FIN-DEC-041` | `BilRefundCase` `EXECUTED` bersumber `ALLOCATION_EXCESS` | Integrasi | Baris kejadian `PENGEMBALIAN-UANG-MUKA` |
| `FIN-DEC-041`, `FIN-OQ-018` | `BilRefundCase` `EXECUTED` bersumber `SETTLEMENT` | Integrasi | **Nol** baris kejadian — sengaja di luar cakupan; tidak boleh diam-diam ikut terkirim |
| `FIN-DEC-042` | `BilRefundableCredit` `ALLOCATION_EXCESS` diakui | Integrasi | Baris kejadian `PENGAKUAN-KELEBIHAN-BAYAR` bernilai selisihnya saja, bukan nilai penerimaan penuh |
| `FIN-DEC-043`, `FIN-VAL-086` | Shift kasir ditutup dengan selisih, **belum** disahkan | Integrasi | **Nol** baris kejadian `SELISIH-KAS-SHIFT` |
| `FIN-DEC-043`, `FIN-DES-036` | Selisih shift disahkan (`BilCashVarianceReview` terbentuk) | Integrasi | Satu baris kejadian `SELISIH-KAS-SHIFT`; `SourceTransactionId` = `BilCashVarianceReview.Id`; `AccountingDate` = **tanggal shift**, bukan tanggal pengesahan |
| `FIN-VAL-080` | Shift ditutup tanpa selisih (`Variance` = 0) | Integrasi | **Nol** baris kejadian |
| `FIN-VAL-079`, `FIN-DES-031` | Selisih kas berupa kekurangan Rp 30.000 | Unit | Kejadian tersimpan dengan `Amount` = `-30000.00`; **tidak** ditolak validasi |
| `FIN-VAL-079` | Kejadian `PENERIMAAN-UANG-MUKA` bernilai nol | Unit | `400`; kejadian tidak tersimpan |
| `FIN-DEC-035`, `FIN-VAL-081` | Pesan `SALDO-SUBLEDGER` tanpa `SubledgerBalance` | Unit | `400`; kejadian tidak tersimpan |
| `FIN-DEC-035`, `FIN-VAL-082` | `AccountingPeriodCode` berisi `2026-11-30` | Unit | `400`; bentuk wajib `YYYY-MM` |
| `FIN-DEC-035`, `FIN-DES-032` | Pesan `SALDO-SUBLEDGER` bersaldo nol | Integrasi | Tersimpan dan terkirim; `Amount` = `0.00` tidak ditolak |
| `FIN-VAL-083` | Pernyataan ulang saldo periode yang sama dengan versi lebih rendah | Integrasi | `422`; koreksi tidak menimpa versi yang lebih tinggi |
| `FIN-VAL-084` | `SubledgerBalance` terisi pada kejadian `PENERIMAAN-KASIR` | Unit | `400`; rincian saldo hanya untuk pesan saldo |
| `FIN-DES-029` | Satu `BilDepositMovement` disinkronkan dua kali | Integrasi database | Baris intake kedua ditolak unique index `(HandoffType, SourceHandoffKey)`; **nol** kejadian kedua |
| `FIN-DES-030` | Satu `BilCashVarianceReview` disinkronkan dua kali | Integrasi database | Ditolak unique index lapis kedua kotak keluar; tidak ada jurnal ganda |
| `FIN-DEC-039` | Accounting membalas `201` dengan `JournalNumber` kosong | Integrasi | Status **`ACKNOWLEDGED`**; `AccountingJournalNumber` kosong; **tidak** ditandai `FAILED` dan **tidak** dikirim ulang otomatis |
| `FIN-VAL-078` | Worker berjalan sementara ada baris warisan `HELD_FOR_FINALIZATION` | Integrasi | Baris dilewati **dan dilaporkan**, tidak diam-diam diabaikan |
| Aturan bisnis #9 | Sinkronisasi deposit/refund/selisih kas dijalankan | Integrasi database | **Nol** perubahan pada tabel `Bil*` mana pun — dibuktikan dengan membandingkan `RowVersion`/`UpdateDateTime` sebelum dan sesudah |

## 9. Ketahanan terhadap pengulangan dan perebutan data

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-085` | Petugas menekan Simpan dua kali dengan `Idempotency-Key` sama | Integrasi | Satu catatan tersimpan; permintaan kedua mengembalikan hasil yang sama, bukan galat |
| `FIN-VAL-084` | Perintah uang dikirim tanpa `Idempotency-Key` | Integrasi | `400` |
| `FIN-VAL-083` | Dua petugas mengubah piutang yang sama; yang kedua memakai versi lama | Integrasi | `409` dengan pesan "Data telah berubah. Muat ulang sebelum melanjutkan." |
| `FIN-VAL-082` | Perintah pengubah tanpa `ExpectedRowVersion` | Integrasi | `400` |
| `FIN-VAL-086` | Data Finance dihapus lewat API | Integrasi | Baris tetap ada dengan `IsDelete = true`; tidak hilang dari tabel |

## 10. Hak akses

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-PERM` | Auditor membuka daftar piutang | Integrasi | `200` |
| `FIN-PERM` | Auditor mencoba menyetujui penghapusan piutang | Integrasi | `403` |
| `FIN-PERM` | Staf AR mencoba menyetujui koreksinya sendiri | Integrasi | `403` bila tidak punya butir `ApproveAdjustment`; `422` bila punya tetapi dialah pengajunya |
| `FIN-VAL-052` | Penyetuju dengan jenjang di bawah nominal pembayaran | Integrasi | `403` |
| `FIN-PERM` | Staf Accounting mencoba mengubah piutang Finance | Integrasi | `403` |
| `FIN-PERM` | Catatan log diperiksa setelah persetujuan penghapusan | Integrasi | Log memuat `EntityId`, controller, action, pelaku — **tanpa** `PatientId` maupun `BenefitOwnerId` |

## 11. Yang sengaja belum dapat diuji

| Hal | Alasan | Kapan dapat diuji |
|---|---|---|
| Pengiriman nyata ke Accounting | Endpoint penerima belum dibangun (`FIN-CAP-018`) | Setelah Accounting membangunnya |
| Penanganan balasan `200`/`201`/`400`/`403`/`409` | Sama seperti di atas | Sama |
| Konsumsi `BilCollectionHandoff` | Tabelnya milik Billing dan belum ada | Setelah Billing membangunnya |
| Rumpun manfaat karyawan | `OPEN DECISION` sampai konfirmasi Billing + HR | Setelah konfirmasi turun |
| Ambang nominal jenjang persetujuan AP | `FIN-OQ-010` belum dijawab | Setelah angka ambangnya ditetapkan |

Lima hal di atas **MUST NOT** ditandai lulus dengan uji tiruan yang seolah-olah membuktikannya.
Menguji dengan endpoint palsu hanya membuktikan bahwa kode Finance memanggil sesuatu — bukan
bahwa kontraknya cocok dengan yang sebenarnya dibangun modul sebelah.

---

# AMENDMENT REVISI 2

| Field | Nilai |
|---|---|
| Contract version | `FIN-TEST-0.2` — status `locked` 20 September 2026 |
| Tanggal | 20 September 2026 |
| Keputusan | `FIN-DES-025`..`028` |

## A.1 Utang jasa tenaga medis

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-042` | Hasil jasa yang sama dicatat dua kali | Integrasi | `409`; satu utang jasa |
| `FIN-VAL-043` | Hasil jasa yang belum disetujui Medical Fee dicatat sebagai utang | Integrasi | `422` |
| `FIN-DES-025` | Utang dibuat untuk perawat, bukan dokter | Integrasi | Tersimpan dengan `PayeeType` = `NURSE`; **tidak** memerlukan tabel terpisah |
| `FIN-DES-025` | Satu pembayaran merekap utang dokter **dan** perawat sekaligus | Integrasi | Satu `FinPayment`, alokasi ke keduanya, semuanya lunas |

## A.2 Potongan dan nilai transfer

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-027` | Jasa Rp 24.500.000, potongan Rp 4.325.000, tambahan Rp 500.000 | Unit | `NetTransferAmount` = Rp 20.675.000; `TotalAmount` tetap Rp 24.500.000 |
| `FIN-DES-028` | Pembayaran di atas ditandai sudah dibayar | Integrasi | Ketiga utang jasa berstatus **lunas penuh**; sisa nol — **bukan** Rp 4.325.000 |
| `FIN-VAL-090` | Kasbon Rp 5.000.000 atas jasa Rp 3.000.000 | Integrasi | `422` dengan pesan menyebut kedua angka; pembayaran tidak dapat diajukan |
| `FIN-VAL-091` | Potongan persis menghabiskan seluruh jasa | Integrasi | `422`; diarahkan memakai koreksi utang |
| `FIN-VAL-093` | Pos `OTHER` tanpa alasan | Integrasi database | Ditolak check constraint, bukan hanya oleh service |
| `FIN-VAL-094` | Potongan ditambahkan pada pembayaran berstatus `SUBMITTED` | Integrasi | `422` |
| `FIN-DES-027` | Baris potongan dihapus saat masih draf | Integrasi | `NetTransferAmount` dihitung ulang seketika |
| `FIN-VAL-096` | Pembayaran jenis jasa medis dialokasikan ke utang supplier | Integrasi | `400` |

## A.3 Privasi yang bertambah

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-PERM` A.4 | Pembayaran jasa medis disimpan, lalu log diperiksa | Integrasi | Log **tidak memuat** `PayeeReferenceId`, `PayeeType`, maupun `Reason` potongan |
| `FIN-PERM` A.4 | Auditor membuka rincian pembayaran jasa medis | Integrasi | Total potongan terlihat; **rincian per pos tidak** |
| `FIN-VAL-071` | Kejadian akuntansi untuk pembayaran jasa medis | Unit | Payload tidak memuat identitas penerima maupun rincian potongan |

Baris terakhir penting: potongan seperti kasbon dan PPh 21 adalah urusan rumah sakit dengan
penerimanya. Accounting cukup menerima nilai yang relevan bagi jurnal, bukan alasan di balik
tiap potongan.


---

# AMENDMENT REVISI 4

| Field | Nilai |
|---|---|
| Contract version | `FIN-TEST-1.2` — status `locked` 25 September 2026 (disetujui Yasmin bersama `FIN-DES-037`..`044`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-045`..`055` |

## B.1 Purchase Order dan approval berjenjang

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-100` | PO diajukan tanpa satu pun baris item | Integrasi | `400` |
| `FIN-VAL-101` | Pengaju PO menyetujui PO-nya sendiri | Integrasi | `422` |
| `FIN-VAL-101` | PO disimpan langsung ke database dengan `ApprovedByUserId` = `RequestedByUserId` | Integrasi database | Ditolak check constraint |
| `FIN-VAL-102` | PO Rp 62.000.000 diajukan, Supervisor Finance mencoba menyetujui | Integrasi | `403`; hanya Manajer Finance yang berhak |
| `FIN-VAL-102` | PO Rp 40.000.000 disetujui Supervisor Finance | Integrasi | `200`; status `APPROVED` |
| `FIN-DEC-052` | PO, Purchasing Invoice, **dan pembayaran** tepat Rp 50.000.000 diajukan | Unit | Ketiganya `ApprovalTier = TIER_2` — **bukan** `TIER_1`. Nilai batas ini yang berubah dari kode sebelum revisi 4 (`FIN-DES-039` koreksi) |
| `FIN-DEC-052` | Pembayaran tepat Rp 50.000.000 yang sudah `SUBMITTED` sebelum resolver diganti | Review diff + verifikasi data | `ApprovalTier` tersimpannya **tidak** dihitung ulang; tetap `TIER_1` sesuai saat diajukan |
| `FIN-VAL-103` | PO yang sudah ada GR dibatalkan | Integrasi | `422` |
| `FIN-STATE` B.1 | PO `APPROVED`, GR sebagian dicatat | Integrasi | Status PO menjadi `PARTIALLY_RECEIVED`, bukan `FULLY_RECEIVED` |

## B.2 Tanda Terima Barang dan Tukar Faktur

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-104` | GR mencatat kuantitas melebihi sisa baris PO | Integrasi | `422`; kuantitas diterima PO tidak berubah |
| `FIN-STATE` B.3 | Tukar Faktur dicatat tanpa PO maupun GR | Integrasi | Berhasil disimpan, `PurchaseOrderId` dan `GoodsReceiptId` `NULL` (`FIN-DEC-051`) |
| `FIN-DES-037` | Tukar Faktur dicatat dengan `MstSupplier.PaymentTermDays` = 30, `ReceivedDate` = 1 November | Unit | `EstimatedDueDate` = 1 Desember, dihitung backend bukan diterima dari layar |

## B.3 Purchasing Invoice

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-105` | Dua Purchasing Invoice dibuat dari satu Tukar Faktur yang sama, hampir bersamaan | Integrasi, konkuren | Tepat satu invoice tersimpan; yang kedua `409` dijaga unique index, bukan hanya pemeriksaan service |
| `FIN-VAL-106` | Purchasing Invoice dibuat dari Tukar Faktur berstatus `CANCELLED` | Integrasi | `422` |
| `FIN-VAL-107` | `TotalAmount` dikirim tidak sama dengan `Subtotal - Discount + PPN - DownPayment - OtherDeduction` | Integrasi | `422` |
| `FIN-STATE` B.4 | Purchasing Invoice disetujui | Integrasi | `FinSupplierPayable` baru tercipta dengan `SourcePurchasingInvoiceId` terisi; Tukar Faktur sumber menjadi `LINKED_TO_INVOICE`; baris outbox `PPN-MASUKAN-PEMBELIAN` `PENDING` — seluruhnya dalam satu transaksi |
| `FIN-VAL-122` | Worker pengiriman berjalan sebelum Accounting meratifikasi `PPN-MASUKAN-PEMBELIAN` | Integrasi | Baris outbox tetap `PENDING`, **tidak** dikirim; baris kejadian lain yang sudah teratifikasi tetap terkirim normal |
| `FIN-DES-040` | Input utang supplier manual (tanpa Purchasing Invoice) tetap dipakai | Integrasi | Berhasil; `SourcePurchasingInvoiceId` `NULL` — jalur lama tidak rusak |

## B.4 Retur Pembelian dan Deposit Retur

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-110` | Retur diajukan atas invoice berstatus `DRAFT` | Integrasi | `422` |
| `FIN-VAL-111` | Nilai retur melebihi nilai invoice sumber | Integrasi | `422` |
| `FIN-STATE` B.5 | Retur dikonfirmasi | Integrasi | `FinSupplierReturnDeposit` baru tercipta, `AvailableAmount` = `TotalAmount` retur |
| `FIN-VAL-112` | Deposit Retur saldo Rp 2.000.000 dipakai Rp 3.000.000 | Integrasi | `422` dengan pesan menyebut saldo Rp 2.000.000 |
| `FIN-VAL-113` | Deposit Retur milik Supplier A dipakai ke invoice Supplier B | Integrasi | `422` |
| `FIN-DEC-047` | Deposit Retur dipakai sebagian ke satu invoice, sisanya ke invoice lain (lintas Purchasing Invoice) | Integrasi | Dua baris `FinSupplierReturnDepositUsage`; `AvailableAmount` berkurang sesuai jumlah keduanya, tidak pernah negatif |

## B.5 Batch Tagihan AR

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-114` | Piutang yang sudah tergabung batch `DRAFT` dimasukkan ke batch lain | Integrasi | `409` |
| `FIN-VAL-115` | Batch dibuat dari piutang dua penjamin berbeda | Integrasi | `400` |
| `FIN-VAL-116` | Batch kosong diterbitkan | Integrasi | `422` |
| `FIN-STATE` B.7 | Batch `DRAFT` dibatalkan | Integrasi | Anggotanya bisa langsung digabung ke batch baru lain — tidak terkunci selamanya |
| `FIN-DEC-048` | Batch diterbitkan, dokumennya diminta | Integrasi | Response memuat rincian per `FinReceivable` anggota, masing-masing merujuk dokumen `BillingCompanyGuarantorInvoiceDocumentService` — **bukan** data yang disalin ulang ke tabel Finance |
| `FIN-STATE` B.7 | Sebagian piutang anggota batch dilunasi lewat alokasi penerimaan biasa | Integrasi | Status batch otomatis `PARTIALLY_PAID`; status `FinReceivable` anggota berubah lewat jalur alokasi yang sudah ada, **bukan** endpoint batch |

## B.6 Potongan penerimaan (AR)

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-118` | Potongan PPh 23 dengan `Amount` = 0 dicatat | Integrasi | `400` |
| `FIN-VAL-119` | Potongan jenis `OTHER` tanpa `Reason` | Integrasi database | Ditolak check constraint |
| `FIN-DEC-055` | Piutang sisa Rp 10.000.000 diselesaikan dengan penerimaan tunai Rp 9.770.000 + potongan PPh 23 Rp 230.000 | Integrasi | `OutstandingAmount` piutang menjadi **nol** — bukan Rp 230.000; `AllocatedAmount` memuat kedua komponen |
| `FIN-VAL-120` | Potongan ditambahkan setelah penerimaan `ALLOCATED` | Integrasi | `422` |
| `FIN-VAL-071` | Kejadian akuntansi untuk penerimaan dengan potongan | Unit | Payload tidak memuat `Reason` potongan bila memuat keterangan pihak ketiga (Sensitif) |

## B.7 Ringkasan arah aliran yang paling mudah tertukar

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-028` vs `FIN-DEC-055` | Potongan sisi Payable (`FinPaymentDeduction`) dan potongan sisi AR (`FinReceiptDeduction`) dicatat pada nilai yang sama, lalu efeknya ke saldo dibandingkan | Integrasi | Sisi Payable: `OutstandingAmount` utang **tidak berkurang** oleh potongan. Sisi AR: `OutstandingAmount` piutang **berkurang** oleh potongan. Keduanya harus terbukti dalam satu skenario perbandingan, bukan diuji terpisah — inilah kesalahan paling mahal pada amendment ini (`02-backend-architecture.md` C.11) |

---

# AMENDMENT REVISI 5

| Field | Nilai |
|---|---|
| Contract version | `FIN-TEST-1.3` — status `locked` 26 September 2026 (disetujui Yasmin bersama `FIN-DES-045`..`050`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-057`, `058`, `061`, `062`; `FIN-DES-045`..`050` |
| Menggantikan | B.4 tiga baris terakhir (pemakaian deposit lewat `apply`) dan B.6 (potongan lewat endpoint terpisah) |

## C.1 Deposit Retur sebagai sumber dana pembayaran

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-045` | Pembayaran dua faktur Rp 6.000.000 + Rp 4.000.000, deposit Rp 2.500.000 ditambahkan | Integrasi | `DepositAppliedAmount` = Rp 2.500.000; `NetTransferAmount` = Rp 7.500.000; tetap **dua** baris alokasi, bukan tiga |
| `FIN-DES-045` | Pembayaran di atas ditandai `PAID` | Integrasi | Kedua utang `OutstandingAmount = 0`; deposit `AvailableAmount = 0`, status `EXHAUSTED`; baris pemakaian `APPLIED` |
| `FIN-DES-046` | Dua pembayaran `DRAFT` hampir bersamaan memakai deposit Rp 2.500.000 yang sama, masing-masing Rp 2.500.000 | Integrasi, konkuren | Tepat satu berhasil; yang kedua `422` saldo kurang; `AvailableAmount` tidak pernah negatif |
| `FIN-DES-046` | Pembayaran ber-deposit ditolak penyetuju | Integrasi | Baris pemakaian `RELEASED`, `ReleasedAt` terisi; saldo deposit kembali penuh; deposit kembali `AVAILABLE` |
| `FIN-DES-046` | Petugas melepas baris deposit saat pembayaran masih `DRAFT` | Integrasi | Baris **tidak terhapus**, status `RELEASED`; `DepositAppliedAmount` kembali 0 |
| `FIN-VAL-091` diubah | Pembayaran Rp 2.000.000 seluruhnya dari deposit Rp 2.000.000, diajukan | Integrasi | Diterima walau `NetTransferAmount = 0` |
| `FIN-VAL-091` tidak berubah | Pembayaran tanpa deposit dengan `NetTransferAmount = 0` karena potongan | Integrasi | Tetap ditolak `422` seperti sebelumnya |
| `FIN-VAL-056` diubah | Pembayaran seluruhnya dari deposit ditandai `PAID` tanpa nomor bukti transfer | Integrasi | Diterima |
| `FIN-VAL-113` | Deposit milik Supplier A ditambahkan ke pembayaran Supplier B | Integrasi | `422` |
| `FIN-VAL-123` | Deposit ditambahkan ke pembayaran `MEDICAL_SERVICE` | Integrasi | `422` |
| `FIN-VAL-124` | Deposit ditambahkan ke pembayaran `SUBMITTED` | Integrasi | `422` |
| `FIN-VAL-126` | Deposit Rp 12.000.000 pada pembayaran yang butuh Rp 10.000.000 | Integrasi | `422` menyebut maksimum Rp 10.000.000 |
| `FIN-DES-046` | Deposit yang punya baris `RESERVED` dibatalkan | Integrasi | `422` |

## C.2 Kejadian Accounting retur dan deposit

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-061` | Retur Rp 2.500.000 dikonfirmasi | Integrasi | Satu baris outbox `RETUR-PEMBELIAN` Rp 2.500.000 `PENDING`, satu transaksi dengan penerbitan deposit |
| `FIN-VAL-131` | Pembayaran Rp 10.000.000 dengan deposit Rp 2.500.000 ditandai `PAID` | Integrasi | Dua baris: `AP_PAYMENT` Rp 7.500.000 dan `PEMAKAIAN-DEPOSIT-RETUR` Rp 2.500.000; jumlah = `TotalAmount` |
| `FIN-VAL-131` | Pembayaran seluruhnya dari deposit ditandai `PAID` | Integrasi | **Nol** baris `AP_PAYMENT`; satu `PEMAKAIAN-DEPOSIT-RETUR` |
| Regresi | Pembayaran tanpa deposit ditandai `PAID` | Integrasi | `AP_PAYMENT` bernilai `TotalAmount` — **identik** dengan sebelum revisi 5; nol baris `PEMAKAIAN-DEPOSIT-RETUR` |

## C.3 Potongan AR bersama alokasinya

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-048` | Piutang Rp 10.000.000; satu permintaan alokasi: uang Rp 9.745.000 + PPh 23 Rp 230.000 + biaya bank Rp 25.000 | Integrasi | Piutang `SETTLED`; `UnallocatedAmount` penerimaan 0; **dua** baris `FinReceiptDeduction` dengan `DeductionNumber` berbeda |
| `FIN-DES-050` | Idem | Integrasi | Dua baris outbox `POTONGAN-PIUTANG-NON-TUNAI` (Rp 230.000 dan Rp 25.000) dengan `SourceTransactionId` berbeda; nol `AR_PAYMENT`/`PENYESUAIAN-PIUTANG` untuk potongan |
| `FIN-VAL-033` diperluas | Uang Rp 9.800.000 + potongan Rp 230.000 ke piutang Rp 10.000.000 | Integrasi | `422`; tidak ada satu pun baris alokasi maupun potongan tersimpan |
| `FIN-VAL-128` | Potongan pada baris `INVOICE_DIRECT` | Integrasi | `400` |
| `FIN-DES-048` | Permintaan alokasi tanpa field `deductions` | Integrasi | Perilaku persis sebelum revisi 5 — regresi nol |
| `FIN-DES-049` | Alokasi ber-potongan di atas dibalik manual | Integrasi | Dua baris potongan pembalik; piutang kembali Rp 10.000.000; dua `PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI` |
| `FIN-DES-049` | Tender Billing sumber penerimaan dibatalkan | Integrasi | Idem, **otomatis** — potongan ikut terbalik tanpa tindakan petugas |
| `FIN-DES-049` | Potongan yang sudah dibalik dibalik lagi | Integrasi database | Ditolak unique index `ReversalOfDeductionId` |
| `FinanceReceivableService` satu penulis | Review diff | Review | `FinanceReceiptService` tidak menulis kolom `FinReceivable` langsung; seluruh efek lewat `ApplyAllocationAsync`/`ReverseAllocationAsync` |

## C.4 Gerbang ratifikasi

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-132` | Worker berjalan sebelum `FIN-OQ-026` turun | Integrasi | Baris keempat kode tetap `PENDING`, tidak terkirim; baris kode yang sudah teratifikasi tetap terkirim |

---

# D. AMENDMENT REVISI 6 — Katalog final kejadian

Menurunkan `FIN-DES-051`..`058`. Setiap bagian memuat jalur berhasil **dan** jalur gagal.

## D.1 Penamaan ulang dan penghapusan alias

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-058` | Utang supplier diakui | Integrasi | Baris outbox ber-`EventTypeCode = PENGAKUAN-HUTANG-SUPPLIER`; **tidak ada** baris `AP_CREATED` |
| `FIN-DES-058` | Pembayaran supplier ditandai sudah dibayar | Integrasi | `PEMBAYARAN-HUTANG-SUPPLIER`; **tidak ada** `AP_PAYMENT` |
| `FIN-DES-058` | Penerimaan piutang dicatat | Integrasi | `PENERIMAAN-PIUTANG`; **tidak ada** `AR_PAYMENT` |
| `FIN-DES-058` | Write-off piutang disetujui | Integrasi | `PEMUTIHAN-PIUTANG`; **tidak ada** `AR_WRITEOFF` |
| `FIN-DES-051` | **Jalur gagal:** kode mencoba menulis nama yang sudah dihapus | Unit/kompilasi | Konstanta alias tidak ada lagi, sehingga penulisannya **tidak dapat dikompilasi** — bukan gagal saat berjalan |
| `FIN-DES-058` | Baris outbox lama bernama pendek | Integrasi | Baris lama **tetap** bernama lama dan tetap `PENDING`; tidak ada migration yang menimpanya |

## D.2 Bentuk pesan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-139` | Kejadian tanpa komponen diterbitkan | Unit | `PayloadJson` **tidak memuat** kunci `Components` sama sekali; `ComponentsJson` kolom tetap `null` |
| `FIN-VAL-139` | Kejadian **dengan** komponen diterbitkan | Unit | `PayloadJson` memuat `Components` berisi daftar `{ComponentCode, Amount}` |
| `FIN-VAL-138` | **Jalur gagal:** kejadian transaksi bernilai nol | Unit | Ditolak `AccountingOutboxException`; baris outbox tidak dibuat |
| `FIN-VAL-138` | Kode penanda bernilai nol | Unit | Diterima; baris outbox dibuat dengan `Amount = 0` |
| `FIN-DES-058` | **Jalur gagal:** kejadian bernilai negatif | Unit | Ditolak; tidak ada baris outbox |

## D.3 Selisih kas dan penanda shift

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-053` | Shift kurang Rp 30.000, disahkan sekali langsung selesai | Integrasi | Satu `SELISIH-KAS-KURANG` bernilai `30000.00`, `AccountingDate` = tanggal shift, `SourceTransactionId` = Id shift |
| `FIN-DES-053` | Shift lebih Rp 15.000, disahkan | Integrasi | Satu `SELISIH-KAS-LEBIH` bernilai `15000.00` |
| `FIN-VAL-140` | **Jalur gagal:** pengesahan pertama "perlu tindak lanjut", lalu diselesaikan | Integrasi | **Nol** kejadian dari pengesahan pertama; **tepat satu** dari yang menyelesaikan. Total kejadian selisih untuk shift itu = 1 |
| `FIN-VAL-140` | **Jalur gagal:** kode mencoba menerbitkan kejadian selisih kedua | Integrasi | Ditolak unique index outbox (`409`), bukan tersimpan sebagai versi 2 |
| `FIN-DES-054` | Shift ditutup dengan kas **pas** (`CLOSED`) | Integrasi | Satu `PENUTUPAN-SHIFT-KASIR` bernilai `0` — inilah skenario yang paling mudah terlewat |
| `FIN-DES-054` | Shift dengan selisih, sesudah disahkan (`REVIEWED`) | Integrasi | Satu `PENUTUPAN-SHIFT-KASIR` **dan** satu `SELISIH-KAS-*` |
| `FIN-DES-054` | **Jalur gagal:** shift masih `CLOSED_WITH_VARIANCE` | Integrasi | **Nol** penanda — shift itu memang harus tetap menahan tutup bulan |
| `FIN-DES-054` | **Jalur gagal:** shift `PERLU_TINDAK_LANJUT` | Integrasi | **Nol** penanda |
| `FIN-DES-054` | Shift tertutup lalu dibuka kembali | Integrasi | Satu `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` bernilai `0`; penanda penutupan berikutnya boleh terbit lagi pada siklus baru |

## D.4 Potongan piutang sesudah dipecah

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-052` | Piutang Rp 10.000.000, masuk Rp 9.745.000, PPh 23 Rp 230.000, biaya bank Rp 25.000 | Integrasi | Tiga kejadian: penerimaan Rp 9.745.000, `POTONGAN-PPH23-PIUTANG` Rp 230.000, `POTONGAN-BIAYA-BANK-PIUTANG` Rp 25.000. Piutang `SETTLED` |
| `FIN-DES-052` | Alokasi pembawa kedua potongan dibalik | Integrasi | Dua kejadian pembalik dengan kode yang bersesuaian, keduanya bernilai positif; piutang terbuka kembali Rp 255.000 |
| `FIN-VAL-137` | **Jalur gagal:** potongan berjenis lain-lain | API | `400` dengan pesan yang menyebut jenis yang tersedia; **seluruh** permintaan alokasi ditolak, nol piutang berkurang |
| `FIN-VAL-130` | **Jalur gagal:** potongan ditulis dengan kode kas | Unit | Tertangkap sebagai kesalahan kode; tidak ada baris outbox berkode kas untuk potongan |

## D.5 Retur pembelian dan porsi PPN

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-055` | Retur pokok Rp 1.000.000 + PPN Rp 110.000 dikonfirmasi | Integrasi | `RETUR-PEMBELIAN` Rp 1.000.000 **dan** `PPN-MASUKAN-RETUR-PEMBELIAN` Rp 110.000; kredit retur `AvailableAmount` Rp 1.110.000 |
| `FIN-DES-055` | Retur tanpa PPN dikonfirmasi | Integrasi | Hanya `RETUR-PEMBELIAN`; **nol** kejadian PPN; kredit retur = nilai pokok |
| `FIN-VAL-133` | **Jalur gagal:** PPN retur negatif | API | `400`, retur tidak tersimpan |
| `FIN-VAL-134` | **Jalur gagal:** nilai pokok tidak sama dengan jumlah barisnya | API | `422`, retur tidak dikonfirmasi |
| `FIN-VAL-136` | **Jalur gagal:** kejadian retur dikirim termasuk PPN | Unit | Tertangkap sebagai kesalahan kode |
| `FIN-VAL-143` | **Jalur gagal:** retur pokok sebesar total faktur ber-PPN, lalu PPN ditambahkan di atasnya | API | `400`; retur tidak tersimpan. Tanpa aturan ini kredit retur melebihi nilai faktur yang diretur |
| `FIN-DES-055` | Kredit retur dipakai melunasi utang supplier | Integrasi | `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` sebesar porsi yang dipakai; **tidak ada** baris bernama `PEMAKAIAN-DEPOSIT-RETUR` |

## D.6 Refund kas dan gap Billing

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-056` | Kelebihan bayar `SETTLEMENT` diakui | Integrasi | `PENGAKUAN-KELEBIHAN-BAYAR` terbit — cakupan diperluas, bukan kode baru |
| `FIN-DES-056` | Refund tunai atas kredit `SETTLEMENT` | Integrasi | `PENGEMBALIAN-UANG-MUKA` terbit |
| `FIN-DEC-067` | **Jalur gagal:** kelebihan berasal dari uang muka pasien | Integrasi | **Nol** `PENGAKUAN-KELEBIHAN-BAYAR` — syarat ketiga; kewajiban tidak tercatat dua kali |
| `FIN-VAL-141` | **Jalur gagal:** refund kredit `REFERRED_OUTPATIENT_ADMIN` dieksekusi | Integrasi | Baris intake `ERROR` dengan sebab yang menyebut jenis kreditnya; **nol** kejadian; baris terlihat di layar pantauan |
| `FIN-VAL-142` | **Jalur gagal:** tender top-up deposit dibalik tanpa mutasi pembalik | Integrasi | Baris intake `ERROR` menunjuk `FIN-OQ-034`; **nol** kejadian; nol tulisan ke tabel Billing |
| `FIN-DES-057` | Pembalikan top-up deposit yang dananya **belum** terpakai | Integrasi | `PEMBALIKAN-PENERIMAAN-UANG-MUKA` terbit seperti rancangan yang sudah ada |

## D.7 Layar pantauan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-058` | Petugas membuka filter jenis kejadian | API | Daftar pilihan memuat **seluruh** kode katalog, termasuk yang ditambahkan revisi 4, 5, dan 6 |
| `FIN-VAL-141`/`142` | Petugas mencari fakta yang gagal disinkronkan | API | Baris intake `ERROR` dapat ditemukan beserta sebabnya, tanpa membaca database langsung |

---

# E. AMENDMENT REVISI 7 — gerbang penanda dan penyelarasan menu

Menurunkan `FIN-DES-059`, `FIN-DES-060`, dan `FR-FIN-108`..`110`.

## E.1 Gerbang worker kode penanda

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-059` | Shift tertutup selama gerbang `FIN-OQ-035` masih tertutup | Integrasi | Baris outbox penanda ditulis `PENDING`; **tidak** dikirim; **tidak** ditandai `FAILED`; `AttemptCount` tetap `0` |
| `FIN-DES-059` | **Jalur gagal:** worker mencoba mengirim kode penanda walau gerbang tertutup | Integrasi | Baris dilewati (pola `FIN-VAL-132`), bukan dikirim lalu gagal `400` |
| `FIN-DES-059` | Gerbang dibuka sesudah Accounting menjawab | Integrasi | Seluruh baris penanda yang menumpuk terkirim berurutan; yang sudah pernah diterima dijawab `200` dan **tetap dihitung sukses** |
| `5.11` | Kotak masuk menjawab `200` untuk pesan yang sudah pernah diterima | Unit/integrasi | Worker menandainya `ACKNOWLEDGED`, **bukan** `FAILED` dan **bukan** diulang — kesalahan yang paling mudah terjadi |

## E.2 Penyelarasan menu dan daftar Purchasing

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FR-FIN-109` | Petugas membuka daftar PO, Tanda Terima Barang, Tukar Faktur, Faktur Pembelian, Retur | Integrasi | Kelima endpoint `GET /` mengembalikan `PagedResult` sesuai `api-contract.md` `B.1`-`B.5` |
| `FR-FIN-109` | **Jalur gagal:** penyaringan memakai nilai status yang tidak dikenal | API | `400` dengan pesan yang menyebut nilai yang sah |
| `FR-FIN-108` | Petugas membuka sidebar Keuangan | Manual/visual | Submenu "Pembelian" ada, label Bahasa Indonesia, "Faktur Pembelian" terbaca, butir "Faktur & Tagihan Supplier" **tidak** berpindah |
| `FR-FIN-108` | **Jalur gagal:** butir menu didaftarkan sebelum layarnya punya sumber data | Manual | Dihitung **gagal** — urutan `03-frontend-architecture.md` bagian 15.3 dilanggar |
| `FR-FIN-110` | Petugas dengan hak akses AP terbatas membuka menu | Integrasi | Butir yang tampil hanya yang endpoint-nya mengizinkan. **Belum dapat diuji** sampai `FIN-OQ-036` turun |
| `FIN-CAP-032` | **Jalur gagal:** butir "Tagihan Gabungan Penjamin" didaftarkan | Manual | Dihitung **gagal** — entity `FinReceivableInvoiceBatch` masih nol baris |

---

# F. AMENDMENT REVISI 9 — arti tunggal mutasi `RELEASE`

Menurunkan `FIN-DES-064` dan `FIN-DES-065` via `FIN-DEC-080` dan `FIN-DEC-081`. Seluruh baris di bawah berstatus **`approved`** (29 September 2026).

## F.1 Pembatalan alokasi uang muka

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-064` | Tender top-up deposit dibalik **sesudah** dananya dipakai melunasi tagihan | Integrasi | **Dua** kejadian dari satu pembalikan: `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` sebesar porsi yang terpakai **dan** `PEMBALIKAN-PENERIMAAN-UANG-MUKA` sebesar nilai tender |
| `FIN-DES-064` | Nilai kedua kejadian itu | Integrasi | Hasil bersihnya debit Piutang dan kredit Kas; saldo Uang Muka Pasien kembali nol — **bukan** minus |
| `FIN-VAL-144` | **Jalur gagal:** mutasi `RELEASE` dikirim sebagai `PENGEMBALIAN-UANG-MUKA` | Unit | Tertangkap sebagai kesalahan kode. Nol baris outbox berkode `PENGEMBALIAN-UANG-MUKA` untuk mutasi `RELEASE` mana pun |
| `FIN-VAL-146` | **Jalur gagal:** hanya satu dari dua kejadian yang terbit | Integrasi | Dihitung **gagal**. Kas dikredit tanpa piutang terbuka kembali, atau sebaliknya |
| `FIN-DES-064` | Tender top-up dibalik **sebelum** dananya dipakai | Integrasi | Hanya `PEMBALIKAN-PENERIMAAN-UANG-MUKA`; **nol** `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`, karena tidak ada alokasi yang dibatalkan |

## F.2 Mutasi pelepasan yang asalnya belum dikenal

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-VAL-145` | **Jalur gagal:** mutasi `RELEASE` tanpa mutasi `REVERSAL` ber-`SettlementId` sama | Integrasi | Baris intake `ERROR` dengan sebab yang menyebut jenis mutasinya dan menunjuk `FIN-OQ-037`; **nol** kejadian; baris terlihat di layar pantauan |
| `FIN-VAL-145` | Baris `ERROR` itu dicari petugas | API | Dapat ditemukan beserta sebabnya tanpa membaca database — jalur yang sama dengan `FIN-VAL-141`/`142` pada §D.7 |
| `FIN-DES-065` | **Jalur gagal:** kode menebak lawan jurnal dari kolom `Reason` | Unit | Dihitung **gagal**. `Reason` adalah teks bebas dan **MUST NOT** menjadi kunci logika akuntansi |

## F.3 Kode yang cakupannya dipersempit

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DES-064` | Refund kas atas kredit `ALLOCATION_EXCESS` atau `SETTLEMENT` dieksekusi | Integrasi | `PENGEMBALIAN-UANG-MUKA` **tetap** terbit — kode ini tidak mati, hanya pemicunya dipersempit ke `BilRefundCase` |
| `FIN-DES-064` | Seluruh mutasi `RELEASE` pada satu periode | Integrasi | **Nol** di antaranya menerbitkan `PENGEMBALIAN-UANG-MUKA` |

## G.1 Pelacakan klaim penjamin dan pemecahan layar ke bentuk V1

`last_changed_in`: `FIN-TEST-1.6` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-094`..`FIN-DEC-098`.

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-097` | **Berhasil.** Batch `ISSUED` ditandai berkasnya diterima penjamin, lalu dicatat disetujui penuh sebesar total tagihan, lalu ditutup | Manual/runtime | `ClaimStatus` berpindah `SUBMITTED` ke `PAYER_VERIFIED` ke `APPROVED` ke `CLOSED`; ketiga tanda waktu terisi; `ClaimVarianceAmount` bernilai nol |
| `FIN-DEC-097` | **Berhasil.** Penjamin menyetujui lebih kecil dari tagihan, disertai alasan | Manual/runtime | `ApprovedAmount` tersimpan; `ClaimVarianceAmount` sama dengan selisihnya; `OutstandingAmount` seluruh piutang anggota **tidak berubah sama sekali** |
| `FIN-DES-071` | **Berhasil.** Petugas menindaklanjuti selisih lewat write-off pada piutang anggota | Manual/runtime | Write-off tetap melewati maker-checker yang sudah ada; `OutstandingAmount` baru berkurang setelah write-off **disetujui**, bukan saat klaim disetujui |
| `FIN-VAL-147` | **Gagal.** Aksi klaim dijalankan pada batch yang masih `DRAFT` | Manual/runtime | `422` beserta pesan bahwa tagihan belum diterbitkan; `ClaimStatus` tetap kosong |
| `FIN-VAL-150` | **Gagal.** Nominal disetujui melebihi total tagihan | Manual/runtime | `422`; nilai lama tidak tertimpa |
| `FIN-VAL-151` | **Gagal.** Nominal disetujui lebih kecil dari tagihan tanpa alasan | Manual/runtime | `400`; perpindahan status tidak terjadi |
| `FIN-VAL-152` | **Gagal.** Klaim yang sudah `CLOSED` dicoba diubah lagi | Manual/runtime | `422`; status tetap `CLOSED` |
| `FIN-VAL-153` | **Gagal.** Dua petugas mengubah klaim batch yang sama dari layar yang dibuka bersamaan | Manual/runtime | Petugas kedua menerima `409` beserta ajakan memuat ulang; nol perubahan tertimpa diam-diam |
| `FIN-DES-070` | **Berhasil.** Batch berstatus klaim `APPROVED` menerima pembayaran sebagian dari penjamin | Manual/runtime | `Status` berpindah ke `PARTIALLY_PAID` oleh sistem, sementara `ClaimStatus` **tetap** `APPROVED` — kedua sumbu bergerak sendiri-sendiri |
| `FIN-DES-072` | **Gagal.** Pengguna tanpa `FinanceReceivableInvoiceBatch : Update` membuka layar Manajemen Klaim | Manual/runtime | Tombol aksi klaim tidak tampil; pemanggilan langsung endpoint ditolak `403` |
| `FIN-DEC-094` | **Berhasil.** Seluruh butir menu Transaksi A/R dan Transaksi A/P dapat dibuka dari sidebar | Manual/runtime | Setiap butir pada peta menu `03-frontend-architecture.md` bagian 17 membuka layar yang benar; nol butir mengarah ke rute yang tidak ada |
| `FIN-DEC-096` | **Berhasil.** Butir menu "Ayat Silang" membuka layar alokasi penerimaan yang sudah ada | Manual/runtime | Nol endpoint baru dipanggil; layar yang terbuka sama dengan yang dipakai `FE-FIN-004` |
| `FIN-DEC-094` | **Gagal.** Pengguna tanpa hak akses pada salah satu layar hasil pemecahan | Manual/runtime | Butir menunya tersembunyi (penyaring *fail-closed*), bukan tampil lalu ditolak |

## H.1 Piutang sewa non-pasien (Parkir dan Tenant)

`last_changed_in`: `FIN-TEST-1.7` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-099`..`FIN-DEC-104`.

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-104` | **Berhasil.** Catat tagihan sewa kategori Parkir dan satu lagi kategori Tenant | Manual/runtime | Keduanya tersimpan pada tabel yang sama dengan `Category` berbeda; keduanya muncul pada daftar saat disaring kategorinya masing-masing |
| `FIN-DEC-100` | **Berhasil.** Catat tagihan untuk periode berikutnya bagi penyewa yang sama | Manual/runtime | Tersimpan sebagai baris baru yang berdiri sendiri; **nol** entity kontrak yang terbentuk |
| `FIN-DEC-101` | **Berhasil.** Sesudah mencatat beberapa tagihan sewa | Review kode + runtime | Tabel `FinReceivable` **tidak bertambah satu baris pun**; umur piutang pasien tidak berubah angkanya |
| `FIN-DES-074` | **Berhasil.** Buka umur piutang sewa dan umur piutang pasien | Manual/runtime | Kedua laporan memakai kelompok yang sama persis (`0-30`, `31-60`, `61-90`, `di atas 90 hari`), tetapi angkanya terpisah |
| `FIN-DEC-102` | **Berhasil.** Catat denda keterlambatan pada tagihan yang lewat jatuh tempo | Manual/runtime | Nominal denda tersimpan apa adanya; **nol** perhitungan otomatis terjadi walau tagihan sudah lama lewat tempo |
| `FIN-DEC-103` | **Berhasil.** Staf AR menghapus piutang sewa yang tidak tertagih | Manual/runtime | Status menjadi `WRITTEN_OFF` **dalam satu aksi**, tanpa antrean persetujuan; alasan tersimpan |
| `FIN-VAL-158` | **Gagal.** Hapus piutang tanpa mengisi alasan | Manual/runtime | `400`; status tidak berubah |
| `FIN-VAL-159` | **Gagal.** Koreksi tagihan yang sudah menerima pembayaran | Manual/runtime | `422`; isi tagihan tidak berubah |
| `FIN-VAL-161` | **Gagal.** Catat pelunasan melebihi nilai tagihan | Manual/runtime | `422`; sisa tagihan tidak berubah |
| `FIN-VAL-162` | **Gagal.** Catat pelunasan minus melebihi pembayaran yang pernah tercatat | Manual/runtime | `422` |
| `FIN-VAL-164` | **Gagal.** Dua petugas mengubah tagihan yang sama dari layar yang dibuka bersamaan | Manual/runtime | Petugas kedua menerima `409`; nol perubahan tertimpa diam-diam |
| `FIN-DES-075` | **Berhasil — dan inilah yang MUST diperiksa pemilik.** Catat pelunasan sewa, lalu buka kas harian, setoran bank, dan pemantauan kejadian akuntansi | Manual/runtime | Sisa tagihan sewa berkurang, **tetapi** uangnya **tidak muncul** pada ketiga layar itu, dan **nol** baris kotak keluar terbit. Ini perilaku yang dirancang dan **diputuskan** (`FIN-DEC-109`: sewa terpisah dari kas; `FIN-DEC-110`: rilis dengan banner), bukan cacat. Kejadian akuntansi masih menunggu ratifikasi Accounting (`FIN-OQ-044(b)`) |
| `FIN-DES-077` | **Gagal.** Pengguna tanpa `FinanceNonPatientReceivable : Update` membuka layar tagihan sewa | Manual/runtime | Tombol catat pelunasan, hapus, dan batalkan tidak tampil; pemanggilan langsung endpoint ditolak `403` |
| `FIN-DEC-104` | **Berhasil.** Butir menu "Umur Piutang — Parkir" dan "— Tenant" | Manual/runtime | Keduanya membuka laporan umur piutang yang sama dengan saringan kategori berbeda; **nol** endpoint terpisah dipanggil |

---

# Bagian I — Revisi 14: buku mutasi, pengiriman, cutover, dan pembayaran langsung

| Field | Nilai |
|---|---|
| Contract version | `FIN-TEST-1.8` — status **`draft`** |
| Naik dari | `FIN-TEST-1.7` (`approved` 1 Oktober 2026) |
| Traceability | `FIN-DEC-111`..`137`; `FIN-DES-078`..`091` |

Jalur gagal ditulis bersama jalur berhasil, bukan sesudahnya.

## I.1 Buku mutasi dan posisi saldo

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-123` | Setiap jalur pada daftar `FIN-DES-079` menulis tepat satu baris mutasi | Integration, satu kasus per jalur | 17 kasus; masing-masing satu baris mutasi dengan `MovementType` yang benar |
| `FIN-DEC-123` | **Gagal:** jalur yang tidak menulis mutasi terdeteksi | Integration | `BalanceAfter` mutasi terakhir **berbeda** dari `OutstandingAmount` → `FIN-VAL-167` memberi `500`. Test ini sengaja dibuat untuk menangkap jalur yang terlewat |
| `FIN-DEC-123` | Pembayaran langsung piutang menulis mutasi membawa metode, sumber dana, dan bukti | Integration | Satu baris `PEMBAYARAN-LANGSUNG` dengan `PaymentMethodCode`, `FundingSourceType`, `ProofId` terisi |
| `FIN-DEC-114` | Posisi piutang pada tanggal akhir periode **tidak** memuat pembayaran sesudahnya | Integration | Dua pembayaran, satu 30 September dan satu 1 Oktober; posisi periode `2026-09` hanya memuat yang pertama |
| `FIN-DEC-114` | **Gagal:** posisi diminta untuk tanggal sebelum cutover | Integration | `FIN-VAL-170` memberi `422`, bukan angka yang kelihatan wajar |
| `FIN-DES-079` | Mutasi bersamaan atas satu piutang tidak membuat rantai saldo bercabang | Integration, dua transaksi paralel | Satu berhasil, satu menunggu lock; rantai `BalanceBefore`/`BalanceAfter` tetap tunggal |
| `FIN-DES-079` | **Gagal:** baris mutasi dengan `BalanceAfter` tidak konsisten ditolak database | Integration | `CK_FinReceivableMovement_Balance` menolak |

## I.2 Kas Kasir

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-125` | Posisi Kas Kasir menjumlah hanya shift `CLOSED`/`REVIEWED` | Integration | Tiga shift: `CLOSED`, `REVIEWED`, `OPEN`. Hanya dua yang pertama menghasilkan mutasi `KAS-SHIFT` |
| `FIN-DEC-132` | Pembayaran supplier tunai lewat `FinPayment` mengurangi kas sebesar `NetTransferAmount`, **bukan** jumlah alokasi | Integration | Pembayaran dengan potongan dan deposit terpakai: mutasi kas bernilai `NetTransferAmount`; jumlah alokasi lebih besar dan **tidak** dipakai |
| `FIN-DEC-127` | Penerimaan tunai langsung piutang menambah Kas Kasir | Integration | Satu mutasi kas `IN` bertanggal WIB hari itu |
| `FIN-DEC-133` | Pembayaran supplier tunai **tidak** mengurangi anggaran kas kecil | Integration | `FinPettyCashBudget.CurrentBalance` tidak berubah; posisi `KAS-KECIL` tidak berubah |
| `FIN-DEC-124` | Rekap kas harian dapat ditutup walau ada shift `OPEN` | Integration | Penutupan berhasil; nol galat |
| `FIN-DEC-125` | Shift yang tertutup sesudah rekap ditutup mengubah posisi periode | Integration | Mutasi `KAS-SHIFT` bertanggal tanggal shift; posisi periode berubah; penjadwal menerbitkan ulang dengan `SourceVersion` lebih tinggi |
| `FIN-DEC-125` | Selisih rekap harian terhadap posisi terhitung ditampilkan | Integration | `GET .../variance` memuat kedua angka beserta mutasi yang menjelaskan selisihnya |
| `FIN-DES-079` | **Gagal:** sinkronisasi penanda shift berjalan dua kali tidak menggandakan kas shift | Integration | Unique index `IX_FinCashMovement_Source` menahan; jumlah mutasi tetap satu |
| `FIN-DEC-128` | Posisi Kas Kasir dimulai dari saldo awal cutover | Integration | Saldo awal `LOCKED` menerbitkan mutasi `SALDO-AWAL`; posisi tanggal cutover sama dengan nominalnya |

## I.3 Pemetaan akun control dan snapshot

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-113` | Snapshot menerbitkan satu baris per akun control aktif | Integration | Enam pemetaan aktif → enam baris `SALDO-SUBLEDGER` |
| `FIN-DEC-113` | **Gagal:** kelompok tanpa pemetaan menahan snapshot | Integration | `FIN-VAL-177` memberi `422`; **nol** baris outbox tertulis |
| `FIN-DEC-113` | **Gagal:** kelompok dengan segmen terpetakan sebagian menahan snapshot | Integration | `FIN-VAL-178` memberi `422`; nol baris outbox. Ini bentuk kegagalan paling berbahaya, jadi diuji tersendiri |
| `FIN-DES-080` | **Gagal:** satu kelompok dengan pemetaan menyeluruh **dan** per segmen ditolak | Unit | `FIN-VAL-176` memberi `422` |
| `FIN-DEC-112` | Saldo negatif terkirim apa adanya | Integration | Kas Kasir bernilai negatif terkirim negatif, **bukan** `0.00` |
| `FIN-DEC-122` | Saldo utang jasa medis terkirim `0.00` selama tabel kosong | Integration | Satu baris bernilai `0.00`, bukan baris yang hilang |
| `FIN-DEC-114` | Pernyataan ulang hanya menyentuh akun yang berubah | Integration | Satu akun berubah dari enam; hanya satu baris baru ber-`SourceVersion` lebih tinggi |
| `FIN-DEC-092` | Snapshot terbit otomatis tanggal 1 pukul 00.05 WIB tanpa dipicu manual | Integration dengan waktu disuntik | Baris outbox terbit; nol panggilan endpoint |
| `FIN-DEC-092` | Penjadwal dijalankan dua kali untuk periode yang sama tidak menggandakan baris | Integration | Jumlah baris tetap; unique index outbox menahan |

## I.4 Tanggal WIB

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-116` | Pembayaran pukul 02.00 WIB tanggal 1 Oktober menghasilkan `AccountingDate` `2026-10-01` | Unit | Bukan `2026-09-30` |
| `FIN-DEC-116` | **Gagal:** kejadian pukul 23.30 WIB 30 September **tidak** jatuh ke Oktober | Unit | `AccountingDate` `2026-09-30` |
| `FIN-DEC-116` | Batas akhir periode snapshot piutang memakai akhir hari WIB | Unit | Piutang yang diakui 30 September pukul 23.50 WIB **ikut** periode `2026-09` |
| `FIN-DES-082` | Helper tetap bekerja ketika id zona `Asia/Jakarta` tidak tersedia | Unit | Cadangan `SE Asia Standard Time` dipakai; nol galat |
| `FIN-VAL-210` | **Gagal:** pesan saldo dengan tanggal bukan akhir periode WIB ditolak | Unit | `400` beserta tanggal yang diharapkan |

## I.5 Penanda shift dan dimensi kejadian

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-121` | Shift `CLOSED_WITH_VARIANCE` yang belum pernah terlihat menerbitkan penanda pembukaan | Integration | Satu baris `PEMBUKAAN-SHIFT-KASIR` bernilai nol |
| `FIN-DEC-121` | Shift `CLOSED` **tidak** menerbitkan penanda pembukaan | Integration | Hanya `PENUTUPAN-SHIFT-KASIR` |
| `FIN-DES-084` | Shift dibuka kembali lalu ditutup lagi menghasilkan urutan yang benar | Integration | `PEMBALIKAN-PENUTUPAN-` siklus lama terbit **sebelum** `PEMBUKAAN-` siklus baru |
| `FIN-DES-084` | Sinkronisasi berjalan berulang tidak menggandakan penanda | Integration | Satu penanda per jenis per siklus |
| `FIN-DEC-111` | Dua kuitansi pada satu shift menghasilkan dua kejadian, masing-masing membawa nomor shift dan metode | Integration | Dua baris outbox; payload memuat `CashierShiftNumber` dan `PaymentMethodCode` |
| `FIN-DEC-120` | Kuitansi pembalik membawa shift pembalikan dan rujukan kuitansi asli | Integration | `CashierShiftId` shift pembalikan; `ReversalOfSourceTransactionId` nomor kuitansi asli |
| `FIN-DEC-118` | Worker pengiriman **melewati** penanda shift selama G6 belum siap | Integration | Baris tetap `PENDING`; `AttemptCount` tidak bertambah |
| `FIN-DEC-118` | Worker mati secara bawaan | Integration | Tanpa konfigurasi, nol pengiriman dan satu baris log yang menyatakan ia mati |
| `FIN-DEC-118` | **Gagal:** kotak masuk Accounting menjawab galat | Integration | Baris menjadi `FAILED` beserta satu baris `FinAccountingEventAttempt`; dicoba ulang pada siklus berikutnya |
| `FIN-DEC-093` | Balasan `200` dan `201` keduanya dianggap sukses | Unit | Kedua kode menghasilkan `SENT` |

## I.6 Pembayaran langsung, ambang, dan bukti

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-126` | Pembayaran langsung tunai dan transfer menghasilkan kejadian identik kecuali metodenya | Integration | Dua kasus; selisih payload hanya `PaymentMethodCode` dan sumber dananya |
| `FIN-DEC-126` | **Gagal:** pembayaran langsung tanpa metode ditolak | Integration | `FIN-VAL-199` memberi `400` |
| `FIN-DEC-135` | **Gagal:** pembayaran langsung tanpa bukti ditolak | Integration | `FIN-VAL-202` memberi `422` |
| `FIN-DEC-135` | **Gagal:** bukti yang sudah dipakai ditolak | Integration | `FIN-VAL-203` memberi `409`; unique index `ProofId` menahan |
| `FIN-DEC-131` | **Gagal:** pembayaran melewati ambang ditolak dan diarahkan ke jalur berjenjang | Integration | `FIN-VAL-198` memberi `422` beserta pesan yang menyebut jalur `FinPayment` |
| `FIN-DEC-134` | **Gagal:** tanpa baris ambang aktif, seluruh pembayaran langsung ditolak | Integration | `FIN-VAL-197` memberi `404`. Ini perilaku fail-closed yang disengaja |
| `FIN-DEC-134` | **Gagal:** mengubah ambang tanpa alasan ditolak | Integration | `FIN-VAL-205` memberi `422` |
| `FIN-DEC-134` | Ambang yang sama berlaku pada piutang dan utang | Integration | Dua kasus dengan nominal sama di atas ambang; keduanya ditolak |
| `FIN-DEC-130` | Pembayaran langsung utang tunai mengurangi Kas Kasir | Integration | Satu mutasi kas `OUT` bertanggal WIB |
| `FIN-DEC-137` | Pembayaran transfer membawa identitas rekening ke kejadian | Integration | Payload memuat `PaymentMethodAccountId` |
| `FIN-DEC-137` | **Gagal:** pembayaran transfer tanpa rekening sumber ditolak | Integration | `FIN-VAL-200` memberi `422` |
| `FIN-DEC-137` | **Nol** baris `SALDO-SUBLEDGER` untuk rekening bank | Integration | Daftar kelompok saldo tidak memuat bank |

## I.7 Saldo awal dan migrasi

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FIN-DEC-128` | Saldo awal kas dicatat, disetujui, lalu dikunci | Integration | Status berpindah `DRAFT` → `APPROVED` → `LOCKED`; satu mutasi kas `SALDO-AWAL` |
| `FIN-DEC-128` | **Gagal:** kelompok yang sudah punya baris aktif ditolak | Integration | `FIN-VAL-180` memberi `409` |
| `FIN-DES-088` | **Gagal:** saldo awal kelompok piutang diisi selain nol | Integration | `FIN-VAL-181` memberi `422`; dijaga juga check constraint |
| `FIN-DES-088` | **Gagal:** mengubah saldo awal `LOCKED` | Integration | `FIN-VAL-183` memberi `409` |
| `FIN-DEC-136` | Batch migrasi piutang: unggah, validasi, nyatakan, setujui | Integration | Status berpindah ke `LOCKED`; item lahir beserta mutasi `PEMBUKAAN-MIGRASI` |
| `FIN-DEC-129` | Item migrasi **tidak** menerbitkan kejadian akuntansi | Integration | **Nol** baris outbox sesudah batch disetujui |
| `FIN-DEC-129` | **Gagal:** batch dengan total berbeda dari saldo awal yang dinyatakan tidak dapat disetujui | Integration | `FIN-VAL-192` memberi `422` beserta kedua angka |
| `FIN-DEC-129` | **Gagal:** batch dengan baris bergalat tidak dapat disetujui | Integration | `FIN-VAL-193` memberi `422` |
| `FIN-DEC-129` | Item migrasi mengikuti proses normal sesudah diposting | Integration | Pembayaran atas item migrasi menulis mutasi dan menerbitkan `PENERIMAAN-PIUTANG` seperti piutang biasa |
| `FIN-DES-089` | **Gagal:** piutang non-migrasi tanpa kolom asal Billing ditolak database | Integration | `CK_FinReceivable_OpeningItem` menolak |
| `FIN-DES-089` | **Gagal:** item migrasi yang juga membawa kolom asal Billing ditolak | Integration | Check constraint yang sama menolak kedua cabang |
| `FIN-DES-089` | Baris piutang lama tetap sah sesudah migration | Integration, atas data yang sudah ada | Nol baris melanggar check constraint baru |
| `FIN-DES-089` | Idempotensi intake Billing tetap terjaga sesudah index diganti filternya | Integration | Handoff yang sama disinkron dua kali tetap menghasilkan satu piutang |
| `FIN-DEC-136` | **Gagal:** unggah ulang batch yang sama tidak menggandakan item | Integration | Batch `LOCKED` menolak tindakan lanjutan (`FIN-VAL-196`) |
| `FIN-DES-090` | Rekonsiliasi hanya memeriksa kecocokan angka, bukan kebenarannya | Unit | Angka dinyatakan salah tetapi cocok dengan total item → batch **lolos**. Didokumentasikan sebagai batas yang diterima, bukan cacat |

## I.8 Yang TIDAK diuji, beserta alasannya

| Yang tidak diuji | Alasan |
|---|---|
| Pembacaan berkas spreadsheet | Paketnya belum ada dan belum disetujui (`FIN-OQ-077`). Validasi per baris diuji dengan data yang disuntik langsung, bukan lewat berkas |
| Jenis dan ukuran berkas bukti | Daftarnya belum ditetapkan (`FIN-OQ-075`) |
| Pengiriman sungguhan ke kotak masuk Accounting di lingkungan nyata | Kredensial akun layanan belum diputuskan (G3). Diuji terhadap kotak masuk pada lingkungan integrasi |
| Aturan posting kejadian | Milik Accounting |
| Pembayaran yang dipecah di bawah ambang | Sengaja tidak dideteksi (`FIN-DEC-134`) |
| Buku mutasi utang jasa medis | Belum dibangun karena tabelnya belum punya penulis (`FIN-DES-091`) |
| Posisi saldo untuk tanggal sebelum cutover | Sengaja ditolak, dan penolakannya **diuji** pada `I.1` |

---

# AMENDMENT REVISI 15 — Berkas bukti dan paritas dua format

`last_changed_in`: `FIN-TEST-1.9` — status `draft`, 2 Oktober 2026.
Diturunkan dari `FIN-DEC-139`, `FIN-DEC-140`; dirancang `FIN-DES-092`, `FIN-DES-093`.
Kesembilan kriteria penerimaan pada closure pass 1 Oktober 2026 dipetakan di bawah, **tidak**
diringkas — supaya tidak ada yang hilang saat task mengerjakannya.

## J.1 Berkas bukti — jalur berhasil

| # | Skenario | Hasil yang diharapkan |
|---:|---|---|
| J.1.1 | Unggah `.pdf` berukuran di bawah batas konfigurasi | `201`, `ProofId` terbit, satu baris metadata tertulis, berkas ada di bawah akar penyimpanan |
| J.1.2 | Unggah `.jpg` hasil foto ponsel, lalu catat pembayaran memakai `ProofId` itu | Pembayaran tercatat, satu baris mutasi membawa `ProofId`, saldo bergerak |
| J.1.3 | Unduh bukti memakai pemegang `FinanceTransactionProof : Read` | Berkas terkirim apa adanya; satu baris log pengunduh tercatat **tanpa** isi berkas |

## J.2 Berkas bukti — jalur gagal (kriteria penerimaan 1-5 closure pass)

| # | Kriteria asal | Skenario | Hasil yang diharapkan |
|---:|---|---|---|
| J.2.1 | Kriteria 1 | Unggah `.docx` (di luar daftar konfigurasi) | `400`, pesan menyebut jenis yang diterima, **nol** baris metadata, **nol** berkas tertulis |
| J.2.2 | Kriteria 2 | Unggah berkas bernama `bukti.pdf` yang isinya sebenarnya ZIP | `400` — ekstensi lolos, **tipe media ditolak** (`FIN-VAL-218`) |
| J.2.3 | Kriteria 3 | Hapus `MaxFileSizeBytes` dari konfigurasi, lalu unggah `.pdf` kecil yang sah | `503`, pesan menyebut **konfigurasi belum lengkap**; **MUST NOT** `400` dan **MUST NOT** diterima sebagai tak terbatas |
| J.2.4 | Kriteria 4 | Pakai `ProofId` yang sudah terpakai satu mutasi untuk pembayaran kedua | `409`, pesan "bukti sudah dipakai"; **nol** mutasi kedua tertulis |
| J.2.5 | Kriteria 4 | Cari endpoint untuk **mengganti** bukti sebuah mutasi | **Tidak ada** endpoint `PUT`/`DELETE` pada grup bukti — ketiadaannya adalah hasil yang diuji, bukan galat |
| J.2.6 | Kriteria 5 | Unggah dengan nama berkas memuat `../` sehingga jalurnya keluar akar | `400`, dan percobaannya **tercatat** |
| J.2.7 | — | Unggah berkas nol byte | `400` (`FIN-VAL-214`) |
| J.2.8 | — | Unggah berkas bernama 300 karakter | `400` (`FIN-VAL-215`) |
| J.2.9 | — | Unggah berhasil, lalu pembayarannya gagal karena saldo; ulangi pembayaran dengan `ProofId` yang sama | Pembayaran kedua **berhasil** — bukti menggantung tetap sah selama belum terpakai mutasi |
| J.2.10 | — | Penulisan metadata gagal sesudah berkas tersimpan | Berkas yang sudah tersimpan **dihapus** pada jalur gagal itu; **nol** berkas yatim tertinggal |

## J.3 Paritas dua format — kriteria penerimaan 6-9 closure pass

Bagian ini adalah **inti** mitigasi risiko `FIN-DEC-140`: jalur yang jarang dipakai staf hanya akan
teruji bila kasus ujinya memaksanya.

| # | Kriteria asal | Skenario | Hasil yang diharapkan |
|---:|---|---|---|
| J.3.1 | **Kriteria 6** | Siapkan **satu** isi data 120 baris; simpan sebagai `.csv` **dan** `.xlsx`; unggah keduanya sebagai dua batch terpisah | Kedua batch menghasilkan **baris terurai yang identik**: jumlah baris sama, nilai per sel sama, galat per baris sama, `TotalOutstandingAmount` sama. Satu-satunya yang berbeda adalah `SourceFormat` |
| J.3.2 | **Kriteria 7** | CSV dengan satu baris bernilai `1.500.000,00` saat templat mengunci format lain | Baris itu **ditolak beserta nomor barisnya** (`FIN-VAL-226`); **MUST NOT** ditebak menjadi angka apa pun; batch tetap `DRAFT` |
| J.3.3 | **Kriteria 8** | Bandingkan baris judul keempat berkas templat | Kolom pada pasangan CSV/XLSX jenis yang sama **sama persis**; perbedaan apa pun adalah **cacat** |
| J.3.4 | **Kriteria 9** | Periksa `QuilvianSystemBackend.csproj` sesudah task XLSX selesai | **Tepat satu** paket pembaca XLSX; lisensinya permisif; **nol** `EPPlus` v5+ |
| J.3.5 | — | XLSX dengan sel tanggal bertipe teks yang tidak dapat diurai | Baris ditolak beserta nomor barisnya (`FIN-VAL-227`) — bentuk kegagalan yang **berbeda** dari J.3.2, dan diuji tersendiri |
| J.3.6 | — | Unduh templat tanpa ruas `format` | `400` (`FIN-VAL-224`) |
| J.3.7 | — | Unggah berkas `.ods` | `400` (`FIN-VAL-225`), pesan menyebut CSV dan XLSX |
| J.3.8 | — | Ganti implementasi pembaca XLSX dengan ganda palsu pada test | Validasi `FIN-VAL-186`..`191` tetap lulus **tanpa diubah** — bukti bahwa tipe milik paket tidak bocor melewati antarmuka (`FIN-DES-093`) |

## J.4 Satu test yang sengaja dibuat untuk menangkap kelalaian

| # | Skenario | Kenapa test ini ada |
|---:|---|---|
| J.4.1 | Tambahkan format ketiga palsu pada test (misalnya `.tsv`) tanpa menambah implementasi pembaca | Unggahan **MUST** ditolak `400`, **bukan** jatuh ke pembaca CSV secara diam-diam. Test ini menangkap pemilihan pembaca yang terlalu longgar — bentuk cacat yang tidak terlihat sampai ada format baru |
| J.4.2 | Jalankan J.3.1 dengan berkas yang **satu barisnya bergalat** | Nomor baris yang dilaporkan **sama** pada kedua format. Penomoran baris yang bergeser satu (karena baris judul dihitung pada satu format saja) adalah cacat paritas yang paling mudah lolos review |


---

# AMENDMENT REVISI 16 — Benturan versi ambang, batas baris, dan keadaan tanpa rekap kas

```yaml
contract_version: FIN-TEST-1.10
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin (Product/Domain Finance)
approved_at: 2026-10-04
input_revision: 00-interview-decisions.md — dua Amendment pass 4 Oktober 2026 (FIN-DEC-141..FIN-DEC-160)
input_design: 02-backend-architecture.md AMENDMENT REVISI 16; contracts/api-contract.md Bagian G; contracts/validation-matrix.md H.1
naik_dari: FIN-TEST-1.9 (approved 2 Oktober 2026)
```

## K.1 Ambang pembayaran langsung — jalur berhasil

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.1.1` | Penetapan ambang pertama tanpa penanda versi | Tabel ambang kosong. Kirim `PUT` berisi nominal dan alasan, **tanpa** `ExpectedRowVersion` | `200`. Baris pertama terbentuk. **Ini jalur yang MUST ada** — tanpanya ambang tidak akan pernah dapat ditetapkan |
| `K.1.2` | Ambang berlaku seketika | Tetapkan ambang Rp 10.000.000, lalu segera catat pembayaran langsung Rp 12.000.000 | Pembayaran ditolak `422` (`FIN-VAL-198`). Tidak ada jeda tanggal berlaku |
| `K.1.3` | Ubah ambang dengan penanda versi yang cocok | `GET`, ambil `RowVersion`, kirim `PUT` membawanya | `200`. Nilai, alasan, dan nama pengubah pada respons mengikuti perubahan |
| `K.1.4` | Nama pengubah terkirim | `GET` sesudah `K.1.3` | `LastChangedByName` berisi nama tampilan pelaku, bukan ID |
| `K.1.5` | Staf AR pemegang `Read` membaca angkanya | `GET` memakai token staf AR yang diberi `MstDirectPaymentThreshold : Read` | `200` beserta angkanya. **Bukan** `403` |

## K.2 Ambang pembayaran langsung — jalur gagal

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.2.1` | Benturan versi ditolak, **bukan** ditimpa | Dua sesi membaca ambang Rp 5.000.000. Sesi A menyimpan Rp 8.000.000. Sesi B menyimpan Rp 3.000.000 memakai versi lama | Sesi B dijawab `409` (`FIN-VAL-228`). `GET` sesudahnya tetap **Rp 8.000.000** — nilai A tidak hilang |
| `K.2.2` | Penanda versi tidak dikirim padahal baris sudah ada | `PUT` tanpa `ExpectedRowVersion` sementara ambang sudah ada | `409`. Pengecualian penetapan pertama **MUST NOT** berlaku di sini |
| `K.2.3` | Urutan pemeriksaan | `PUT` dengan alasan **kosong** **dan** penanda versi basi sekaligus | `422` (`FIN-VAL-205`), **bukan** `409`. Isian yang jelas salah dijawab lebih dulu |
| `K.2.4` | Nominal nol atau negatif | `PUT` bernilai `0` lalu `-1`, penanda versi cocok | Keduanya `400` (`FIN-VAL-206`) |
| `K.2.5` | Staf tanpa `Update` mencoba mengubah | `PUT` memakai token pemegang `Read` saja | `403`. Pembatasan backend, bukan hanya layar |
| `K.2.6` | Ruas tanggal berlaku yang masih dikirim klien lama | `PUT` menyertakan `EffectiveFrom` | `200`. Ruas diabaikan dan **tidak** tersimpan ke mana pun |

## K.3 Batas baris berkas migrasi

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.3.1` | Tepat pada batas diterima | Unggah CSV berisi **10.000** baris data | `200`. Batas bersifat inklusif |
| `K.3.2` | Melewati batas ditolak | Unggah CSV berisi **10.001** baris data | `400` (`FIN-VAL-229`) beserta pesan yang menyebut batas dan menyarankan memecah berkas |
| `K.3.3` | Berkas yang ditolak **nol** meninggalkan jejak | Sesudah `K.3.2`: periksa daftar batch dan folder penyimpanan | Nol baris batch baru, dan nol berkas tersimpan di disk |
| `K.3.4` | Batas berlaku pada unggah ulang | Batch `DRAFT` yang sah, lalu unggah ulang berkas 10.001 baris | `400` (`FIN-VAL-229`). Batch tetap memakai berkas lamanya, dan hasil validasi lamanya **tidak** terhapus |
| `K.3.5` | Baris judul tidak dihitung | Unggah CSV dengan 1 baris judul + 10.000 baris data | `200`. Yang dihitung baris data |
| `K.3.6` | Migrasi besar lewat beberapa batch | Pecah 23.000 tagihan menjadi 10.000 + 10.000 + 3.000, unggah ketiganya, nyatakan saldo awal masing-masing, setujui | Ketiganya disetujui terpisah. Bila batch kedua bergalat, batch pertama yang sudah disetujui **tidak** terpengaruh |

## K.4 Unggah ulang berkas batch

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.4.1` | Unggah ulang pada `DRAFT` membuang hasil validasi lama | Batch `DRAFT` bergalat 3 baris. Unggah ulang berkas yang sudah diperbaiki | `200`. Nomor batch **sama**. Hasil validasi lama hilang; batch perlu divalidasi lagi |
| `K.4.2` | Saldo awal Accounting yang sudah dinyatakan dipertahankan | Nyatakan saldo awal, lalu unggah ulang | Nominal dan rujukan dokumen **tetap** — ia pernyataan petugas, bukan hasil berkas |
| `K.4.3` | Jenis item tidak dapat diganti | Unggah ulang batch piutang memakai berkas berformat utang supplier | `400` kolom templat tidak lengkap. Jenis item batch **tidak** berubah |
| `K.4.4` | Status selain `DRAFT` ditolak | Unggah ulang pada batch `VALIDATED`, `APPROVED`, `LOCKED`, dan `REJECTED` | Keempatnya `409` |
| `K.4.5` | Penanda versi basi ditolak | Unggah ulang memakai `ExpectedRowVersion` lama | `409` |
| `K.4.6` | Berkas lama tidak rusak bila basis data gagal | Simulasi kegagalan `SaveChanges` saat unggah ulang | Berkas lama tetap utuh dan batch tetap dapat divalidasi memakai berkas itu |

## K.5 Selisih kas — keadaan tanpa rekap kas harian

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.5.1` | Periode tanpa rekap dinyatakan eksplisit | Periode yang nol memiliki `FinDailyCashSnapshot`. Panggil endpoint selisih | `HasDailyCashSnapshot` **false**; `DailyCashClosingBalance` dan `VarianceAmount` **kosong**; `HasVariance` **false** |
| `K.5.2` | Nol **tidak** lagi menyamar sebagai saldo | Respons `K.5.1` | Kedua ruas itu **MUST NOT** bernilai `0`. Ini inti `FIN-DEC-152` |
| `K.5.3` | Posisi terhitung tetap dikirim | Respons `K.5.1` | `CalculatedCashPosition` berisi angka sebenarnya — ia tidak bergantung pada rekap harian |
| `K.5.4` | Mutasi penjelas tetap dikirim | Periode tanpa rekap tetapi punya mutasi kas | `ExplainingMovements` berisi mutasi periode itu |
| `K.5.5` | Periode dengan rekap dan angka sama | Rekap ada, saldo penutupan sama dengan posisi terhitung | `HasDailyCashSnapshot` true; selisih `0`; `HasVariance` **false** |
| `K.5.6` | Periode dengan rekap dan angka berbeda | Rekap Rp 68.500.000, posisi terhitung Rp 70.000.000 | Kedua angka terkirim; selisih `-1.500.000`; `HasVariance` **true** |
| `K.5.7` | Layar tidak menampilkan `Rp 0` pada keadaan tanpa rekap | Buka layar snapshot pada periode `K.5.1` | Kolom saldo penutupan berbunyi "Belum ada rekap", kolom selisih "Tidak dapat dinyatakan" |

## K.6 Mutasi `SALDO-AWAL` bernilai nol

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `K.6.1` | Penguncian Kas Kasir bernilai nol menerbitkan mutasi | Catat, setujui, lalu kunci saldo awal `KAS-KASIR` bernilai `0` | `200`. **Tepat satu** mutasi `SALDO-AWAL` bernilai `0` muncul pada buku mutasi kas |
| `K.6.2` | Jenis lain bernilai nol tetap ditolak | Coba catat mutasi kas bernilai `0` berjenis selain `SALDO-AWAL` | `400` (`FIN-VAL-168`) |
| `K.6.3` | Nilai negatif tetap ditolak untuk semua jenis | Coba catat mutasi `SALDO-AWAL` bernilai `-1` | `400` |
| `K.6.4` | Batasan basis data menjaga hal yang sama | Coba sisipkan baris mutasi bernilai `0` berjenis lain **langsung** lewat SQL | Ditolak batasan `CK_FinCashMovement_Amount`. Pengecualian dijaga **dua lapis**, bukan hanya di service |

## K.7 Satu test yang sengaja dibuat untuk menangkap kelalaian

| ID | Yang diuji | Kenapa test ini ada |
|---|---|---|
| `K.7.1` | Komponen tabel bersama meneruskan nama prop lama ke nama kanoniknya, dan **nama kanonik menang** | `FIN-CQ-10` menunjukkan 59 pemakaian nama prop yang diabaikan diam-diam selama berbulan-bulan. Yang berbahaya bukan cacatnya, melainkan **perbaikannya**: bila urutan prioritas terbalik, 307 pemakaian yang sudah benar ikut berubah tanpa ada yang tahu. Test ini menambatkan urutannya |
| `K.7.2` | Konfigurasi `MaxFileSizeBytes` yang kosong membuat unggah bukti dijawab `503`, **bukan** diterima tanpa batas | Capability map 20.4 menemukan konfigurasi Finance kosong seluruhnya. Perilaku fail-closed inilah yang menjaga keadaan itu tetap aman, dan ia **MUST** tetap teruji walaupun kelak nilainya diisi |

## K.8 Yang TIDAK diuji, beserta alasannya

| Hal | Alasan |
|---|---|
| Paritas hasil urai CSV terhadap XLSX | Pembaca XLSX belum ada (`FIN-DEC-149`). Kriteria penerimaan `J.3` revisi 15 **tetap berlaku** dan diuji ketika slice XLSX dibuka |
| Perubahan terjadwal ambang | Tidak ada kemampuannya; ambang berlaku seketika (`FIN-DEC-145`) |
| Riwayat perubahan ambang | Tidak ada tabelnya (`FIN-DES-086`) |
| Migrasi utang jasa medis lama | `FIN-DEC-157` menundanya; saldo awalnya tetap nol dan batch tidak mengenal jenis itu |
| Migrasi piutang sewa non-pasien lewat batch | `FIN-DEC-158` menetapkan jalurnya lewat layar yang sudah ada |
| Penahanan snapshot karena saldo negatif | `FIN-DEC-159` menetapkan saldo negatif terbit apa adanya dan ditandai |

---

# AMENDMENT REVISI 17 — Piutang manfaat karyawan, sisi Finance

```yaml
contract_version: FIN-TEST-1.11
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin
approved_at: 2026-10-05
input_revision: 00-interview-decisions.md — Amendment pass 5 Oktober 2026 (FIN-DEC-161..FIN-DEC-179)
input_design: 02-backend-architecture.md bagian O (FIN-DES-099..FIN-DES-104); contracts/api-contract.md bagian O; contracts/validation-matrix.md bagian O; contracts/state-transition-matrix.md bagian O
input_gate: evidence/24-gerbang-kelengkapan-requirement-piutang-manfaat-karyawan.md
slices: S2a, S2b, S4a, S7a, S8
naik_dari: FIN-TEST-1.10 (approved 4 Oktober 2026)
```

**Batas bagian ini.** Hanya kelima slice yang lolos gerbang. Kriteria penerimaan untuk `S1`, `S3`,
`S4b`, `S5`, dan `S6` **tidak** ditulis di sini, karena menulisnya berarti menguji perilaku yang
kontraknya belum ada.

## L.1 Perjanjian angsuran — jalur berhasil (`S2a`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.1.1` | Pengajuan atas piutang manfaat karyawan | Kartu piutang manfaat karyawan bersisa Rp 4.000.000. Ajukan 4 angsuran × Rp 1.000.000, periode gaji pertama bulan depan | `201`, status `MENUNGGU`. **Nol baris jadwal** terbentuk pada tahap ini |
| `L.1.2` | Jadwal lahir dari persetujuan, bukan dari pengajuan | Setujui pengajuan `L.1.1` memakai pengguna **lain** | `200`, status `DISETUJUI`, **empat** baris jadwal terbentuk sekaligus, masing-masing `DIJADWALKAN` |
| `L.1.3` | Periode gaji berurutan | `GET` rincian sesudah `L.1.2` | Periode baris ke-2, ke-3, ke-4 berurutan sesudah periode pertama. Tidak ada periode yang terlewat atau berulang |
| `L.1.4` | Pembulatan sisa angsuran terakhir | Sisa Rp 1.000.000 dibagi 3 angsuran | Jumlah seluruh baris jadwal **sama persis** dengan total yang disepakati. Pembulatan jatuh pada baris terakhir, bukan dibagi rata dengan selisih menggantung |
| `L.1.5` | Penolakan beserta alasannya | Tolak satu pengajuan `MENUNGGU` beserta alasan | `200`, status `DITOLAK`, alasan tersimpan, **nol** baris jadwal |
| `L.1.6` | Menarik pengajuan sendiri | Pengaju membatalkan pengajuannya yang masih `MENUNGGU` | `200`, status `DIBATALKAN`. Pengaju **boleh** membatalkan pengajuannya sendiri — yang dilarang `FIN-DEC-166` adalah **menyetujui**, bukan membatalkan |
| `L.1.7` | Perjanjian selesai otomatis | Catat hasil potongan penuh atas seluruh angsuran | Perjanjian berpindah ke `SELESAI` **oleh sistem**, dan kartu piutangnya `SETTLED` |

## L.2 Perjanjian angsuran — jalur gagal (`S2a`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.2.1` | Pengaju menyetujui pengajuannya sendiri | Ajukan lalu setujui memakai **pengguna yang sama**, yang memegang hak `Create` **dan** `Approve` | `422` (`FIN-VAL-234`). **Ini test terpenting pada bagian ini**: ia menguji invariant, bukan hak akses, sehingga **MUST** tetap ditolak walaupun administrator memberi satu peran kedua hak itu |
| `L.2.2` | Jenis debitur selain manfaat karyawan | Ajukan perjanjian atas piutang penjamin dan atas piutang sewa | Keduanya `422` (`FIN-VAL-230`) |
| `L.2.3` | Dua perjanjian berjalan atas satu piutang | Ajukan perjanjian kedua sementara yang pertama masih `MENUNGGU`; ulangi sementara yang pertama `DISETUJUI` | Keduanya `409` (`FIN-VAL-231`). Ditolak **unique index**, bukan hanya pemeriksaan layanan — buktikan dengan dua permintaan hampir bersamaan |
| `L.2.4` | Perjanjian baru sesudah yang lama ditolak atau dibatalkan | Ajukan ulang sesudah perjanjian terdahulu `DITOLAK`, lalu sesudah `DIBATALKAN` | Keduanya `201`. Status akhir **tidak** menahan pengajuan baru |
| `L.2.5` | Total tidak cocok dengan jumlah dikali nominal | Ajukan total Rp 4.000.000 dengan 3 × Rp 1.000.000 | `422` (`FIN-VAL-232`) |
| `L.2.6` | Sisa piutang berubah antara pengajuan dan persetujuan | Ajukan atas sisa Rp 4.000.000. Catat penerimaan tunai Rp 500.000. Lalu setujui | `422` (`FIN-VAL-233`). Jadwal **MUST NOT** terbentuk. Pesan menyebut sisa yang baru |
| `L.2.7` | Periode gaji pertama yang sudah lewat | Ajukan dengan periode bulan lalu, lalu dengan periode yang sedang berjalan | Keduanya `422` (`FIN-VAL-235`) |
| `L.2.8` | Piutang yang sudah lunas, dihapus buku, atau dibatalkan | Ajukan atas masing-masing ketiga keadaan itu | Ketiganya `422` (`FIN-VAL-236`) |
| `L.2.9` | Jumlah angsuran di luar batas | Ajukan 1 angsuran, lalu 61 angsuran | Keduanya `400` (`FIN-VAL-237`) |
| `L.2.10` | Alasan kosong saat menolak atau membatalkan | Kirim keduanya tanpa alasan | Keduanya `400` (`FIN-VAL-238`) |
| `L.2.11` | Menyetujui yang sudah ditolak | Setujui perjanjian berstatus `DITOLAK` | `409`. Status akhir **MUST NOT** dapat dihidupkan kembali |
| `L.2.12` | Mengubah status angsuran langsung | Coba ubah satu baris jadwal dari `DIJADWALKAN` menjadi `TERBAYAR` tanpa hasil potongan | **Tidak ada** permukaan yang mengizinkannya. Bila ada, itu cacat — status angsuran hanya berpindah karena hasil potongan atau pembatalan induknya |

## L.3 Tunggakan menumpuk (`S2b`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.3.1` | Potongan sebagian | Angsuran Rp 1.000.000, hasil potongan Rp 600.000 | Angsuran `TERBAYAR_SEBAGIAN`, sisa Rp 400.000. Kartu piutang `PARTIAL`, satu baris mutasi `POTONGAN-GAJI` |
| `L.3.2` | Sisa ikut periode berikutnya | Jalankan periode berikutnya sesudah `L.3.1` | Jadwal periode itu membawa Rp 400.000 **ditambah** angsuran periode itu sendiri. Sisa **tidak** hangus (`FIN-DEC-168`) |
| `L.3.3` | Potongan gagal sama sekali | Lewatkan satu periode tanpa potongan | Angsuran `TERTUNGGAK`. Perjanjian **tetap** `DISETUJUI` — satu kegagalan **MUST NOT** membatalkannya |
| `L.3.4` | Tunggakan terbayar sebagian pada periode berikutnya | Potong sebagian atas angsuran `TERTUNGGAK` | `TERTUNGGAK` → `TERBAYAR_SEBAGIAN`. Jalur ini sah dan **MUST** ada |
| `L.3.5` | Tunggakan terbayar penuh | Potong seluruh tunggakan | `TERTUNGGAK` → `TERBAYAR` |
| `L.3.6` | Finance tidak memeriksa batas potongan | Kirim hasil potongan yang jauh lebih kecil daripada jadwal, berkali-kali | Finance menerimanya apa adanya setiap kali (`FIN-DEC-179`). **Nol** penolakan karena "melebihi batas" — batas itu milik HR |
| `L.3.7` | Hasil potongan melebihi sisa angsuran | Kirim Rp 1.500.000 atas angsuran bersisa Rp 1.000.000 | `422` (`FIN-VAL-239`). Piutang **MUST NOT** menjadi lebih kecil daripada nol |
| `L.3.8` | Kiriman ganda aman | Kirim hasil potongan yang **sama persis** dua kali untuk satu angsuran pada satu periode | Kiriman kedua `200` beserta penanda sudah tercatat (`FIN-VAL-240`). Saldo piutang bergerak **satu kali**, dan hanya ada **satu** baris mutasi |
| `L.3.9` | Pembatalan induk membatalkan angsuran yang belum terbayar | Batalkan perjanjian `DISETUJUI` yang separuh terbayar | Baris `DIJADWALKAN`, `TERBAYAR_SEBAGIAN`, dan `TERTUNGGAK` menjadi `DIBATALKAN`. Baris `TERBAYAR` **tetap** `TERBAYAR` — yang sudah dipotong dari gaji tidak dapat dianggap tidak pernah terjadi |

## L.4 Status bebas tanggungan (`S4a`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.4.1` | Pegawai tanpa piutang aktif | Minta status pegawai yang tidak punya piutang sama sekali | `200`, **bebas tanggungan**. Ini hasil yang sah, **bukan** `404` dan bukan "data tidak ditemukan" |
| `L.4.2` | Pegawai dengan piutang terbuka | Satu kartu `OUTSTANDING` Rp 2.000.000 | `200`, **tidak** bebas, total Rp 2.000.000, jumlah kartu 1 |
| `L.4.3` | Piutang untuk keluarga pegawai ikut terhitung | Satu kartu atas hubungan `SPOUSE`, satu atas `SELF` | Keduanya terhitung pada pemilik manfaat yang sama. Piutang istri **tetap** tanggungan pegawainya |
| `L.4.4` | Piutang lunas, dihapus buku, dan dibatalkan tidak menahan status | Satu kartu masing-masing ketiga keadaan itu, nol kartu terbuka | **Bebas tanggungan** |
| `L.4.5` | Cicilan berjalan menahan status | Perjanjian `DISETUJUI` dengan sisa angsuran | **Tidak** bebas, dan jumlah angsuran tertunggak terbaca |
| `L.4.6` | Pegawai berhenti kerja dengan sisa cicilan | Sisa Rp 700.000, pegawai berhenti | **Tidak** bebas. Sisa **MUST NOT** terhapus otomatis (`FIN-DEC-169`) |
| `L.4.7` | Status tidak dapat diisi tangan | Cari permukaan apa pun yang menerima nilai status bebas tanggungan dari permintaan | **Tidak ada**. Nol kolom tersimpan (`FIN-DES-101`, `FIN-VAL-244`). Bila ada, itu cacat |
| `L.4.8` | Pemeriksaan sekaligus | Minta 100 pegawai, lalu 101 pegawai | 100 → `200` berisi 100 baris. 101 → `400` (`FIN-VAL-245`) |
| `L.4.9` | Hak akses | Minta memakai token tanpa `FinanceReceivable : Read` | `403`. **Nol** resource hak akses baru dipakai di sini |

## L.5 Pelunasan internal porsi benefit (`S7a`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.5.1` | Hitung awal tidak mengubah apa pun | Jalankan hitung awal tiga kali atas periode yang sama | Ketiganya `200` beserta angka yang sama. **Nol** baris baru, **nol** perubahan saldo. Bandingkan saldo piutang sebelum dan sesudah |
| `L.5.2` | Hitung awal periode kosong | Periode tanpa piutang porsi benefit | `200` beserta nol kartu dan total nol. **Bukan** `404` dan bukan galat |
| `L.5.3` | Membuat draf | Buat draf dari hasil hitung awal berisi 3 kartu Rp 85.000.000 | `201`, status `DRAF`, tiga baris rincian. Saldo piutang **belum** bergerak |
| `L.5.4` | Menerbitkan menutup seluruhnya | Terbitkan draf `L.5.3` | `200`, status `DITERBITKAN`. Ketiga kartu `SETTLED`, masing-masing satu baris mutasi `PELUNASAN-INTERNAL` |
| `L.5.5` | Penerbitan bersifat satu kesatuan | Buat satu kartu pada daftar menjadi tidak sah sesaat sebelum diterbitkan | `409` (`FIN-VAL-243`). **Nol** kartu tertutup — bukan dua dari tiga |
| `L.5.6` | Pelunasan kedua atas periode dan penjamin yang sama | Terbitkan dua pelunasan atas periode dan penjamin yang sama, hampir bersamaan | Yang kedua `409` (`FIN-VAL-241`), ditolak **unique index**. Pesan menyebut nomor pelunasan yang pertama |
| `L.5.7` | Pelunasan kosong | Terbitkan draf tanpa satu pun baris | `422` (`FIN-VAL-242`) |
| `L.5.8` | Membatalkan draf | Batalkan draf sebelum diterbitkan | `200`, `DIBATALKAN`. **Nol** akibat pada saldo piutang mana pun |
| `L.5.9` | Membatalkan yang sudah diterbitkan | Batalkan pelunasan `DITERBITKAN` beserta alasan | `200`. Ketiga kartu kembali terbuka, dan setiap kartu menerima satu baris mutasi **pembalik**. Baris semula **tetap ada** |
| `L.5.10` | Periode yang dibatalkan boleh ditutup ulang | Terbitkan pelunasan baru atas periode yang pelunasannya sudah dibatalkan | `201` lalu `200`. Unique index hanya mengikat pelunasan yang **tidak** dibatalkan |
| `L.5.11` | Nol penghapusan buku | Cari permukaan apa pun yang menutup piutang porsi benefit lewat penghapusan buku | **Tidak ada** jalur yang menyarankannya. `FIN-DEC-178` melarangnya; bila muncul di layar atau API, itu cacat |
| `L.5.12` | Penanda kejadian akuntansi tetap kosong | `GET` rincian pelunasan yang sudah diterbitkan | Penanda kejadian akuntansi **kosong**, dan itu **benar** — kontraknya belum ada (`FIN-OQ-103`). Penutupan piutang **tetap** berhasil tanpanya |
| `L.5.13` | Hak akses `preview` | Jalankan hitung awal memakai token pemegang `Read` saja | `200`. Hitung awal **MUST NOT** menuntut `Create` — ia tidak mengubah apa pun |
| `L.5.14` | Hak akses `post` | Terbitkan memakai token tanpa hak `Post` | `403` |

## L.6 Penghapusan buku dan penyesuaian piutang karyawan (`S8`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.6.1` | Pengajuan penghapusan buku atas piutang karyawan | Ajukan lewat permukaan pengajuan yang **sudah ada** | `201`. **Nol** endpoint baru dan **nol** layar baru dibutuhkan (`FIN-DEC-176`) |
| `L.6.2` | Pengaju tidak menyetujui sendiri | Setujui pengajuan `L.6.1` memakai pengguna yang sama | Ditolak, sama seperti piutang penjamin (`FIN-DEC-012`) |
| `L.6.3` | Nol ambang nominal bertingkat | Ajukan Rp 700.000 lalu Rp 70.000.000 | Keduanya menempuh jalur persetujuan yang **sama**. Tidak ada nominal yang lolos tanpa penyetuju, dan tidak ada yang menuntut penyetuju tambahan |
| `L.6.4` | Saringan jenis debitur menjangkau karyawan | Saring daftar piutang dan tiga laporan AR dengan jenis manfaat karyawan | Hasilnya berisi, bukan nol. Ini **MUST** diuji ulang sesudah `FE-FIN-FIX-002`, karena benturan nilai pernah membuat saringan sejenis selalu kosong (`FIN-CQ-11`) |

## L.7 Migration dan kesiapan hak akses

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `L.7.1` | Migration tidak membutuhkan pengisian data lama | Terapkan migration pada basis data berisi piutang yang sudah ada | Berhasil. Nol baris lama disentuh — keempat tabelnya **baru** |
| `L.7.2` | Dua nilai jenis mutasi baru tidak butuh migration | Tulis baris mutasi `POTONGAN-GAJI` dan `PELUNASAN-INTERNAL` | Keduanya diterima. Tidak ada check constraint pada jenis mutasi, sehingga **nol** migration diperlukan — pastikan keadaan itu masih benar |
| `L.7.3` | Dua resource hak akses baru muncul di layar Akses Role | Buka Pengaturan → Manajemen Role → Akses Role sesudah penerapan | Keduanya muncul, masing-masing **satu kali**. Resource yang muncul dua kali berarti ada `ControllerName` yang kembar |
| `L.7.4` | Endpoint bebas tanggungan tidak menambah resource | Hitung resource Finance sebelum dan sesudah | Resource `FinanceReceivable` tetap **satu**, dan action-nya tidak bertambah |
| `L.7.5` | Peran tanpa hak sama sekali | Panggil kelima permukaan baru memakai peran kosong | Kelimanya `403`, **bukan** `500` dan bukan diam-diam lolos |

## L.8 Satu test yang sengaja dibuat untuk menangkap kelalaian

| ID | Yang diuji | Kenapa test ini ada |
|---|---|---|
| `L.8.1` | Check constraint pengaju–penyetuju menolak walaupun satu peran memegang `Create` **dan** `Approve` | Pemisahan wewenang yang hanya ditegakkan layar atau hanya ditegakkan hak akses dapat dibatalkan administrator dengan satu centang, tanpa ada yang menyadarinya. Test ini menambatkan penegakan itu di tingkat data, tempat administrator tidak dapat mencabutnya |
| `L.8.2` | Nilai jenis debitur di frontend dan di backend **sama persis** | `FIN-CQ-11` adalah satu nilai yang berbeda satu kata, dan akibatnya empat permukaan selalu mengembalikan nol hasil tanpa satu pun galat. Test ini membandingkan kedua himpunan nilai, bukan satu nilai, supaya kelalaian yang sama tidak terulang pada nilai berikutnya |
| `L.8.3` | Kiriman hasil potongan yang sama dua kali tidak mengurangi piutang dua kali | Jalur HR belum ada, sehingga tidak ada yang akan memergoki kesalahan ini sampai gaji seseorang terpotong dua kali. Kriteria ini ditulis **sekarang** supaya kontrak HR nanti menyesuaikan diri padanya |

## L.9 Yang TIDAK diuji, beserta alasannya

| Hal | Alasan |
|---|---|
| Pembuatan piutang porsi pegawai dari serah terima Billing | Slice `S1`, kini diuji pada Bagian M.1 di bawah menyusul penutupan gerbang `evidence/23` B1/B2 |
| Bentuk pesan hasil potongan dari HR | Slice `S3`, kini diuji pada Bagian M.2 di bawah menyusul penutupan gerbang `evidence/23` H2/H3 |
| Gerbang berhenti kerja di HR | Slice `S4b`, kini diuji pada Bagian M.3 di bawah menyusul penutupan gerbang `evidence/23` H5 |
| Koreksi ketika pemilik manfaat salah orang | Slice `S5`, kini diuji pada Bagian M.4 di bawah menyusul penutupan gerbang `evidence/23` B5/H7/R4 |
| Batch migrasi piutang karyawan lama | Slice `S6`, kini diuji pada Bagian M.5 di bawah menyusul penutupan gerbang `evidence/23` H8 |
| Jurnal beban manfaat karyawan di Accounting | `FIN-OQ-103`. Yang diuji di sini hanya bahwa penanda kejadiannya tetap kosong dan penutupan tetap berhasil (`L.5.12`) |
| Master penjamin "RS Benefit" | `FIN-OQ-102`. Master penjamin milik Administrator, bukan Finance |
| Nilai batas potongan per periode | Milik HR (`FIN-DEC-179`). Yang diuji Finance adalah bahwa ia **tidak** memeriksanya (`L.3.6`) |

---

# AMENDMENT REVISI 18 — Piutang Manfaat Karyawan: Kriteria Uji Integrasi Lintas Domain (`FIN-TEST-1.12`)

```yaml
contract_version: FIN-TEST-1.12
status: draft
owner: Yasmin (Product/Domain Finance)
last_changed_in: Revisi 18 (6 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-183..FIN-DEC-202)
input_design: 02-backend-architecture.md bagian P; contracts/integration-contract.md bagian P; contracts/api-contract.md bagian P
input_contracts: FIN-INTEGRATION-1.8; FIN-API-1.9; FIN-VAL-1.11; FIN-STATE-1.8; FIN-PERM-1.10
slices: S1, S3, S4b, S5, S6
naik_dari: FIN-TEST-1.11 (approved 5 Oktober 2026)
```

## M.1 Serah Terima Billing Dua Baris (`S1`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `M.1.1` | Tagihan manfaat karyawan menghasilkan 2 baris serah terima | Finalisasi invoice pasien penjamin RS Benefit dengan tagihan melebihi plafon | Terbit tepat 2 baris `BilArHandoff`: 1 baris `PAYER` ("RS Benefit") dan 1 baris `EMPLOYEE_BENEFIT` (`FIN-DEC-183`) |
| `M.1.2` | Baris `EMPLOYEE_BENEFIT` memuat identitas pegawai sah | Periksa kolom `BilArHandoff` baris `EMPLOYEE_BENEFIT` | `BenefitOwnerId` (Guid) terisi dan valid ke `MstEmployee`, `BenefitRelationship` terisi (`SELF`/`SPOUSE`/`CHILD`) (`FIN-DEC-184`, `FIN-DEC-198`) |
| `M.1.3` | Nominal piutang pegawai adalah kelebihan di atas plafon | Periksa nominal baris `EMPLOYEE_BENEFIT` | Nilai `Amount` sama persis dengan selisih lebih plafon yang dihitung Billing (`FIN-DEC-185`) |
| `M.1.4` | Serah terima `EMPLOYEE_BENEFIT` tanpa `BenefitOwnerId` ditolak | Kirim serah terima `EMPLOYEE_BENEFIT` dengan `BenefitOwnerId = null` | Ditolak `422` dan basis data menolak lewat check constraint keras `CK_FinReceivable_EmployeeBenefit_BenefitOwnerId` (`FIN-VAL-247`) |
| `M.1.5` | Konsumsi serah terima menerbitkan kartu piutang pegawai | Proses serah terima via `FinanceReceivableIntakeService` | Terbit kartu `FinReceivable` dengan `DebtorType = EMPLOYEE_BENEFIT`, `OutstandingAmount = Amount`, status `OUTSTANDING` |

## M.2 Sinkronisasi Jadwal & Hasil Payroll HR (`S3`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `M.2.1` | Jadwal cicilan disetujui otomatis masuk ke input variabel payroll HR | Setujui perjanjian cicilan `FinReceivableInstallmentPlan` | Baris jadwal tercatat di `TrxPayrollVariableInput` dengan `SourceType = 'FinanceReceivableInstallment'` dan `SourceId = InstallmentId` (`FIN-DEC-190`) |
| `M.2.2` | Hasil potongan payroll HR sukses penuh | Panggil `POST /receivables/installments/payroll-results` dengan status `"BERHASIL"` dan `DeductedAmount = Angsuran` | Status baris angsuran menjadi `TERBAYAR`, saldo `OutstandingAmount` berkurang, mutasi `POTONGAN-GAJI` tercatat (`FIN-DEC-191`) |
| `M.2.3` | Hasil pemotongan payroll sebagian | Panggil `POST /receivables/installments/payroll-results` dengan status `"SEBAGIAN"` | Status baris angsuran menjadi `TERBAYAR_SEBAGIAN`, sisa belum terpotong otomatis dibawa ke jadwal angsuran periode berikutnya (`FIN-DEC-192`, `FIN-VAL-248`) |
| `M.2.4` | Idempotensi kiriman ganda hasil payroll | Kirim pesan hasil payroll yang sama dua kali dengan `(InstallmentId, PayrollPeriodId)` identik | Kiriman kedua dibalas `200 OK` dengan flag `isIdempotentReplay = true`, saldo piutang bergerak tepat satu kali (`FIN-VAL-240`) |

## M.3 Validasi Exit Clearance HR (`S4b`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `M.3.1` | Pegawai dengan piutang aktif ditolak pada exit clearance | Panggil `GET /receivables/clearance/{benefitOwnerId}` untuk pegawai berpiutang aktif | `isCleared = false`, rincian kartu piutang dan angsuran yang menahan ditampilkan; kolom `TrxExitClearance.IsFinanceCleared` diset `false` (`FIN-DEC-193`) |
| `M.3.2` | Pegawai lunas dinyatakan bebas tanggungan | Panggil `GET /receivables/clearance/{benefitOwnerId}` untuk pegawai tanpa saldo piutang aktif | `isCleared = true`, `outstandingAmount = 0`, tombol simpan offboarding HR dapat diselesaikan |

## M.4 Koreksi Serah Terima Salah Orang (`S5`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `M.4.1` | Billing menerbitkan penyesuaian pembalik dan serah terima baru | Billing memproses koreksi pemilik manfaat setelah tagihan final | Terbit `BilHandoffAdjustment` (`REVERSAL`) dan `BilArHandoff` baru atas pegawai yang benar (`FIN-DEC-187`, `FIN-DEC-200`) |
| `M.4.2` | Finance membatalkan piutang lama dan membuat piutang baru | Finance mengonsumsi fakta pembalik dan fakta baru | Kartu piutang lama berstatus `CANCELLED`, kartu piutang baru berstatus `OUTSTANDING` atas pegawai yang benar tanpa manipulasi manual identitas debitur |
| `M.4.3` | Restitusi salah potong ditangani lewat adjustment payroll HR | Finance mengirim notifikasi pembalikan angsuran ke HR atas angsuran yang terlanjur terpotong | HR menyisipkan penyesuaian penambah gaji net pada slip gaji periode depan; Finance tidak melakukan pengeluaran kas manual (`FIN-DEC-195`) |

## M.5 Migrasi Batch Piutang Karyawan Berbasis NIP (`S6`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `M.5.1` | Unggah berkas impor dengan NIP sah | Unggah berkas CSV/XLSX ke `POST /receivables/migration-batches/employee` dengan NIP terdaftar di `MstEmployee` | `201 Created`, seluruh baris tervalidasi dan dipetakan ke `BenefitOwnerId` (Guid) pegawai terkait (`FIN-DEC-196`) |
| `M.5.2` | NIP tidak terdaftar di HR ditolak | Unggah berkas dengan satu baris memuat NIP fiktif / tidak aktif di HR | Ditolak `422`, baris dilaporkan pada daftar error dengan pesan `FIN-VAL-246` |
| `M.5.3` | Selisih total kontrol nominal impor | Unggah berkas dengan `ControlTotalAmount` berbeda dari jumlah baris | Ditolak `422`, batch tidak diproses |

## M.6 Batasan yang Sengaja Tetap di Luar Pengujian

| Hal | Alasan |
|---|---|
| Jurnal beban manfaat karyawan di Accounting | `S7b`, menunggu kesepakatan jenis kejadian dan akun beban dengan Accounting (`FIN-OQ-103`) |
| Format dan formula potongan PPh 21 internal HR | Perhitungan internal modul Payroll HR, di luar domain Finance |
| Konfigurasi master penjamin "RS Benefit" | Master data Administrator (`FIN-OQ-102`), ditangani terpisah sebelum eksekusi seeder |



---

# AMENDMENT REVISI 19 — Piutang Manfaat Karyawan: Kriteria Uji Plafon Benefit, Verifikasi Tanggungan, dan Pilihan Pegawai (`FIN-TEST-1.13`)

```yaml
contract_version: FIN-TEST-1.13
status: draft
owner: Pemilik Finance (Product/Domain)
last_changed_in: Revisi 19 (13 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-204..FIN-DEC-210)
input_hash: a1fe769be5cdfe5b   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 19
input_design: 02-backend-architecture.md bagian R; contracts/integration-contract.md bagian R; contracts/api-contract.md bagian R
input_contracts: FIN-INTEGRATION-1.9; FIN-API-1.10; FIN-VAL-1.12; FIN-STATE-1.9; FIN-PERM-1.11 (seluruhnya draft)
naik_dari: FIN-TEST-1.12
```

Bukti verifikasi backend mengikuti kebijakan backend: QBE preflight, review diff dan cakupan, `dotnet build`, verifikasi kontrak
API, verifikasi proses bisnis, dan verifikasi manual/runtime. **Tidak ada** kewajiban pengujian otomatis kecuali pemilik memintanya.
Seluruh data contoh adalah data samaran.

## N.1 Tautan Kartu dan Kelayakan (Registrasi ↔ HR)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `N.1.1` | Pencarian pegawai | Ketik "198" | Pegawai aktif yang NIP, NIK, atau namanya mengandung "198"; maksimum 20; NIK tersamar (empat digit awal dan akhir) |
| `N.1.2` | Kata kunci terlalu pendek | Ketik "19" | `400` dengan pesan minimal 3 karakter |
| `N.1.3` | Anak terdaftar dan terverifikasi | Kartu untuk Sari (`Child`, tanggungan `Verified`, berlaku) | Kartu terbit; `BenefitRelationship = CHILD` ditentukan sistem; `FamilyMemberId` terisi |
| `N.1.4` | Orang tidak terdaftar | Kartu untuk Pak Andi yang tidak ada di HR | Tidak bisa dipilih; kartu internal tidak terbit; petugas mendaftarkan Pasien Umum tunai |
| `N.1.5` | Tanggungan belum terverifikasi | Sari berstatus `Requested` | Ditolak `DEPENDENT_NOT_VERIFIED` |
| `N.1.6` | Pegawai tanpa enrollment aktif | Budi sendiri, enrollment berakhir kemarin | Ditolak `ENROLLMENT_NOT_ACTIVE` (`FIN-DEC-209`) |
| `N.1.7` | Hubungan di luar plan | Plan `Individual`, pasien pasangan | Ditolak `RELATIONSHIP_NOT_COVERED` |
| `N.1.8` | Kartu lama tanpa tautan | Buka kartu yang dibuat sebelum revisi | Tetap terbaca; ketiga kolom tautan kosong; tidak ada kesalahan |
| `N.1.9` | Klien mengirim kode hubungan | Kirim `BenefitRelationship` pada permintaan kartu | `400`; kode hubungan hanya dari sistem |

## N.2 Enrollment dan Tanggungan di HR

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `N.2.1` | Aktivasi menetapkan saldo awal | Aktifkan enrollment pada plan berplafon Rp 10.000.000 | `RemainingAmount` Rp 10.000.000; `UsedAmount` Rp 0 |
| `N.2.2` | Pengaju menyetujui sendiri | Satu pengguna mengajukan lalu menyetujui | Ditolak `403` (`FIN-VAL-271`) |
| `N.2.3` | Dua enrollment layanan RS berimpit | Aktifkan enrollment kedua pada periode yang sama | Ditolak `422` (`FIN-VAL-249`) |
| `N.2.4` | Melebihi batas tanggungan | Daftarkan tanggungan ke-4 pada plan `MaximumDependents = 3` | Ditolak `422` (`FIN-VAL-253`) |
| `N.2.5` | Verifikasi tanpa masa berlaku | Verifikasi tanpa tanggal atau batas plafon | Ditolak `422` (`FIN-VAL-254`) |

## N.3 Pemakaian dan Pengembalian Plafon (`INT-BIL-HR-001`)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `N.3.1` | Pakai plafon | Sisa Rp 3.000.000; pakai Rp 3.000.000 untuk invoice A | Sisa Rp 0; satu mutasi `USE` dengan saldo sebelum Rp 3.000.000 dan sesudah Rp 0 |
| `N.3.2` | Pengulangan aman | Pakai lagi dengan kunci dan nominal yang sama | `ALREADY_APPLIED`; saldo dan mutasi tidak berubah |
| `N.3.3` | Melebihi sisa | Sisa Rp 1.000.000; pakai Rp 1.500.000 | `INSUFFICIENT` `422` membawa sisa terkini; saldo tidak berubah |
| `N.3.4` | Kunci sama, nominal beda | Pakai Rp 2.000.000 dengan kunci yang sudah dipakai Rp 3.000.000 | `KEY_CONFLICT` `409` |
| `N.3.5` | Kembalikan | Kembalikan kunci invoice A; ulangi | Sisa pulih penuh Rp 3.000.000; pengulangan `ALREADY_RETURNED`, tidak berubah |
| `N.3.6` | Dua finalisasi bersamaan | Dua permintaan bersamaan menguras saldo yang sama | Saldo tidak pernah negatif; yang kedua menerima `INSUFFICIENT` lalu menghitung ulang |
| `N.3.7` | Rekonsiliasi | Bandingkan `UsedAmount` dengan Σ`USE` − Σ`RETURN` setelah rangkaian uji | Sama persis |

## N.4 Finalisasi, Pembagian Porsi, dan Pilihan Pegawai (`INT-FIN-BIL-001` versi 1.9)

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `N.4.1` | Plafon kurang | Cakupan Rp 5.000.000 (100%), sisa Rp 3.000.000 | `PAYER` Rp 3.000.000; `EMPLOYEE_BENEFIT` Rp 2.000.000; jumlah Rp 5.000.000 |
| `N.4.2` | Co-pay dibayar tunai | Tagihan Rp 5.000.000, cakupan 80%, sisa Rp 3.000.000, `D = 0` | `PAYER` Rp 3.000.000; `EMPLOYEE_BENEFIT` Rp 1.000.000; tunai Rp 1.000.000 |
| `N.4.3` | Co-pay dijadikan utang | Kasus yang sama, `D = Rp 1.000.000` | `EMPLOYEE_BENEFIT` Rp 2.000.000; tunai Rp 0; `DeferredPatientAmount` Rp 1.000.000 |
| `N.4.4` | Plafon habis | Sisa Rp 0 | Tidak ada baris `PAYER`; `EMPLOYEE_BENEFIT` Rp 5.000.000 |
| `N.4.5` | Plafon cukup | Cakupan Rp 2.000.000, sisa Rp 3.000.000 | `PAYER` Rp 2.000.000; tidak ada baris `EMPLOYEE_BENEFIT` |
| `N.4.6` | Pilihan melebihi sisa tagihan | `D` lebih besar dari sisa tagihan pasien | Ditolak `422` (`FIN-VAL-262`) |
| `N.4.7` | Plafon tidak terbaca | Enrollment tidak aktif saat finalisasi | Finalisasi ditahan `422` (`FIN-VAL-264`); nol baris serah terima; plafon tidak berubah |
| `N.4.8` | Penjamin kedua | Kunjungan berpenjamin internal dengan penjamin kedua | Ditolak `422` (`FIN-VAL-265`) |
| `N.4.9` | Finalisasi diulang | Kirim ulang permintaan yang sama | Penanda `IsReplay`; tidak ada baris ganda; plafon tidak berkurang dua kali |
| `N.4.10` | Atomik | Paksa penerbitan serah terima gagal setelah pembacaan plafon | Plafon **tidak** berkurang |
| `N.4.11` | Kunjungan non-internal | Finalisasi tagihan berpenjamin asuransi | Perilaku lama tidak berubah; nol panggilan ke HR |
| `N.4.12` | Tidak ada baris nol | Periksa seluruh hasil `N.4.4` dan `N.4.5` | Tidak ada baris dengan `Amount = 0` |

## N.5 Koreksi dan Kompatibilitas Finance

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `N.5.1` | Koreksi salah orang | Pindahkan kunjungan dari pegawai A ke B setelah final | Plafon A pulih penuh; plafon B berkurang dengan kunci baru; piutang A `CANCELLED`, piutang B terbit |
| `N.5.2` | Identitas pemilik manfaat | Periksa `BenefitOwnerId` pada baris `EMPLOYEE_BENEFIT` | Sama dengan `MstEmployee.Id` pegawai (bukan `WorkforceProfileId`) |
| `N.5.3` | Intake satu baris | Finance memproses serah terima yang hanya berisi satu baris | Satu kartu piutang terbit; tidak ada galat karena "kurang satu baris" |
| `N.5.4` | Panjang hubungan | Simpan `BenefitRelationship` 50 karakter ke Finance | Tersimpan tanpa terpotong |


---

# AMENDMENT REVISI 20 — Kriteria Uji Jembatan Manual Potong Gaji (`FIN-TEST-1.14`)

```yaml
contract_version: FIN-TEST-1.14
status: approved
approved_by: Pemilik Finance, HR, dan Billing (pengguna sesi); konfirmasi pemilik Registrasi belum turun
approved_at: 2026-10-13
last_changed_in: Revisi 20 (13 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-215..FIN-DEC-222)
input_hash: 8a6fe25e7beb0973   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 20
input_contracts: FIN-INTEGRATION-1.10; FIN-API-1.11; FIN-VAL-1.13; FIN-STATE-1.10; FIN-PERM-1.12 (draft)
naik_dari: FIN-TEST-1.13
```

Bukti verifikasi backend: QBE preflight, review diff, `dotnet build` (atas permintaan pemilik), verifikasi kontrak dan proses bisnis.
Data contoh samaran.

## O.1 Jadwal

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `O.1.1` | Nominal terutang termasuk tunggakan | Cicilan Rp 1.000.000 gagal Juli dan Agustus; ekspor September | Budi terutang Rp 3.000.000; baris Juli dan Agustus tidak muncul |
| `O.1.2` | Hanya perjanjian disetujui | Perjanjian `MENUNGGU` berperiode September | Tidak muncul |

## O.2 Batch reguler

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `O.2.1` | Validasi baris | Unggah berkas tiga baris benar | Semua `VALID`; total berkas dihitung |
| `O.2.2` | Kelengkapan | Hapus baris Ani lalu ajukan | Ditolak `422` (`FIN-VAL-278`); Ani di daftar belum ada |
| `O.2.3` | Total kontrol | Total kontrol Rp 2.100.000, berkas Rp 2.000.000 | Ditolak `422` (`FIN-VAL-279`) |
| `O.2.4` | Pengaju ≠ pengesah | Pengaju mengesahkan | Ditolak `403` |
| `O.2.5` | NIP tidak cocok | Kode angsuran Budi dengan NIP Sari | Baris `INVALID` (`FIN-VAL-274`); batch tidak dapat diajukan |
| `O.2.6` | Atomik | Paksa satu baris gagal saat pengesahan | Tidak ada saldo berubah; batch tetap `DIAJUKAN` |
| `O.2.7` | Satu batch per periode | Unggah batch reguler kedua September | Ditolak `409` |
| `O.2.8` | Status vs nominal | `BERHASIL` Rp 900.000 untuk terutang Rp 1.000.000 | Baris `INVALID` (`FIN-VAL-276`) |

## O.3 Koreksi

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `O.3.1` | Selisih negatif | Tercatat Rp 1.500.000, benar Rp 1.200.000 | Mutasi pembalikan Rp 300.000; tunggakan Oktober Rp 1.800.000 |
| `O.3.2` | Batas koreksi | Oktober sudah menerima hasil, lalu koreksi September | Ditolak `422` (`FIN-VAL-285`) |
| `O.3.3` | Pengesah koreksi | Penyelia tanpa `ApproveCorrection` | Ditolak `403` |

## O.4 Peralihan

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `O.4.1` | Manual ditolak setelah peralihan | Peralihan `2027-01`; unggah manual Januari 2027 | Ditolak `422` (`FIN-VAL-286`) |
| `O.4.2` | Mesin ditolak sebelum peralihan | Hasil dengan `PayrollRunId` untuk Desember 2026 | Ditolak `422` (`FIN-VAL-288`) |
| `O.4.3` | Tidak boleh mundur | Ubah peralihan ke `2026-09` padahal September punya batch disahkan | Ditolak `422` |
| `O.4.4` | Jalan pintas ditolak | Panggil penerima hasil langsung tanpa `PayrollRunId` | Ditolak `422` (`FIN-VAL-287`) |

## O.5 Persetujuan pegawai

| ID | Yang diuji | Cara | Hasil yang diharapkan |
|---|---|---|---|
| `O.5.1` | Wajib untuk non-pegawai | Anak berobat, utang Rp 400.000, nama kosong | Ditolak `422` (`FIN-VAL-289`) |
| `O.5.2` | Tidak wajib untuk pegawai sendiri | Pegawai berobat, utang Rp 400.000, nama kosong | Diterima |

## V. Revisi 22 (3 November 2026) — Benefit RS

```yaml
last_changed_in: FIN-TEST-1.15
status: approved
owner: Pemilik HR, Registrasi, dan Finance (pengguna sesi)
approved_by: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_at: 2026-11-03
input_revision: 00-interview-decisions.md AC-01..AC-25; permintaan pemilik TC-01..TC-22
compatibility: Butir N.2.2 (pengaju menyetujui sendiri ditolak 403) superseded oleh V.2.4.
```

Kolom **TC** merujuk ke daftar uji pada permintaan awal pemilik; **AC** ke acceptance criteria di `00-interview-decisions.md`.

### V.1 Pengajuan (`S1`)

| ID | Requirement | Skenario | Jenis test | Bukti yang diharapkan | AC / TC |
|---|---|---|---|---|---|
| V.1.1 | `FR-FIN-261` | Isian lengkap, tekan Ajukan Benefit | Integration + FE | Satu enrollment `Submitted`, `SubmittedAt`/`SubmittedByUserId` terisi, daftar menampilkan "Diajukan" | AC-01 / TC-01 |
| V.1.2 | `FIN-VAL-290` | Program Benefit kosong | Integration | 422; **nol** baris enrollment | AC-02 / TC-02 |
| V.1.3 | `FR-FIN-261` | Ajukan dua kali cepat | Integration (PostgreSQL) | Satu enrollment; permintaan kedua 409 | AC-03 / TC-03 |
| V.1.4 | `FIN-VAL-293` | Penerima dokter tamu | Integration | 422 `OWNER_TYPE_NOT_ALLOWED` | AC-23 |
| V.1.5 | `FR-FIN-261` | Draft lama tetap dapat diajukan lewat tombol Ajukan di detail | Integration | `POST /{id}/submit` tetap 200 | — |

### V.2 Persetujuan dan aktivasi (`S2`, `S3`)

| ID | Requirement | Skenario | Jenis test | Bukti | AC / TC |
|---|---|---|---|---|---|
| V.2.1 | `FR-FIN-262` | Setujui, tanggal mulai sudah tiba | Integration | `Active`, `ApprovedAt` dan `ActivatedAt` terisi, `CoverageLimitAmount` = plafon plan, `UsedAmount = 0`, ringkasan sinkronisasi ada di respons | AC-04 / TC-04 |
| V.2.2 | `FIN-VAL-292` | Setujui, irisan periode dengan benefit Medical aktif | Integration | 422; status tetap `Submitted`; `ApprovedAt` kosong | AC-05 |
| V.2.3 | `FR-FIN-263` | Setujui dengan tanggal mulai masa depan; penjadwal berjalan pada tanggalnya | Integration (jam tiruan) | `Approved` lalu `Active`; `ActivatedByUserId` = akun layanan; kartu belum ada sebelum tanggal | AC-06 / TC-05 |
| V.2.4 | `FIN-DEC-233` | Pengaju menyetujui sendiri | Integration | Diizinkan; `SubmittedByUserId` = `ApprovedByUserId`, keduanya tercatat | AC-09 |
| V.2.5 | `FR-FIN-262` | Setujui atau Aktifkan diulang pada enrollment `Active` | Integration | 400; saldo tidak berubah | AC-07 / TC-11, TC-20 |
| V.2.6 | `FR-FIN-262` | Dua HRD menyetujui bersamaan | Integration (PostgreSQL) | Satu 200, satu 409; satu kali aktivasi | AC-08 |
| V.2.7 | `FIN-VAL-291` | Aktifkan manual sebelum tanggal mulai | Integration | 422; tetap `Approved` | — |
| V.2.8 | `FIN-OQ-127` | Penjadwal menemukan `Approved` yang seluruh periodenya sudah lewat | Integration | Tidak diaktifkan; log `ActivationSkipped` | — |
| V.2.9 | `FR-FIN-262` | Penjadwal dan Aktifkan manual bersamaan | Integration (PostgreSQL) | Satu kali `Active`; saldo awal sekali | TC-11 |

### V.3 Sinkronisasi kartu (`S5a`, `S5b`, `S6`)

| ID | Requirement | Skenario | Jenis test | Bukti | AC / TC |
|---|---|---|---|---|---|
| V.3.1 | `FR-FIN-265` | Karyawan; tepat satu pasien KTP, NIK dan tanggal lahir sama | Integration | Satu kartu `SYS-RS-BENEFIT`, `LastEligibilityReferenceNumber` = nomor enrollment, catatan `SYNCED` | AC-10 / TC-06 |
| V.3.2 | `FR-FIN-265` | Dokter tetap tanpa `EmployeeId` | Integration | Kartu dengan `BenefitOwnerWorkforceProfileId`, `EmployeeId` kosong | AC-10 / TC-07, TC-19 |
| V.3.3 | `FR-FIN-265` | Tidak ada pasien cocok | Integration | `WAITING_PATIENT` `NO_MATCH`; nol pasien baru | AC-13 / TC-08 |
| V.3.4 | `FIN-DEC-237` | Enrollment Rendy; pasien Gilang dengan NIK sama tetapi tanggal lahir berbeda | Integration | Tidak ada kartu pada Gilang; `WAITING_PATIENT` | AC-12 / TC-09 |
| V.3.5 | `FIN-DEC-250` | NIK dan tanggal lahir sama, jenis ID "SIM" | Integration | `WAITING_PATIENT` `IDENTITY_TYPE_NOT_ALLOWED`; setelah jenis dibetulkan dan Sinkronkan ulang → `SYNCED` | AC-20 |
| V.3.6 | `FIN-DES-115` | NIK pasien bertanda spasi atau titik | Unit | Cocok setelah dinormalkan | — |
| V.3.7 | `FIN-DEC-251` | Pasien sudah punya kartu internal untuk pemilik lain | Integration | `ON_HOLD` `OTHER_INTERNAL_CARD_EXISTS`; tidak ada kartu dibuat; `IsPrimary` kartu lain tidak berubah | AC-21 |
| V.3.8 | `FIN-DEC-251` | Pasien sudah punya kartu internal milik pemilik yang sama | Integration | Dipakai ulang; tetap satu kartu | AC-15 / TC-10 |
| V.3.9 | `FIN-DEC-244` | Pembacaan HR gagal saat sinkronisasi | Integration (tiruan galat) | Persetujuan tetap `Active`; catatan `FAILED_RETRYABLE`; putaran berikut berhasil tanpa kartu ganda | AC-14 / TC-12 |
| V.3.10 | `FIN-DES-113` | Server mati sesudah commit persetujuan, sebelum sinkronisasi | Integration | Putaran rekonsiliasi berikut membuat catatan dan kartu | TC-12 |
| V.3.11 | `FIN-DEC-253` | Registrasi menonaktifkan kartu salah pasien | Integration | `REVOKED`; putaran berikut tidak memasang ulang; Sinkronkan ulang memasang setelah data benar | AC-22 |
| V.3.12 | `FIN-DEC-242` | Enrollment dibatalkan | Integration | Kartu `IsActive = false`, tidak terhapus; snapshot kunjungan lama utuh | AC-16 / TC-14, TC-21 |
| V.3.13 | `FIN-DES-125` | Penjadwal dinyalakan tanpa `ActivationCutoffUtc` | Integration | Tidak ada yang diproses; peringatan log | — |
| V.3.14 | `FIN-DES-125` | Enrollment `Active` sebelum batas | Integration | Tidak disentuh penjadwal; Sinkronkan ulang memprosesnya | — |
| V.3.15 | `FR-FIN-267` | Daftar kerja Registrasi | Integration + FE | Tanpa izin → 403; berisi pemilik dan alasan, **tanpa** data pasien | AC-24 |
| V.3.16 | `FIN-VAL-294` | Sinkronkan ulang pada enrollment `Approved` | Integration | 400 | — |
| V.3.17 | `FR-FIN-265` | Pasien punya asuransi eksternal dan penjamin perusahaan lain | Integration | Keduanya tidak berubah | AC-15 / TC-13 |
| V.3.18 | `FIN-DEC-244` | Approval dan sinkronisasi | Integration | Nol mutasi plafon, nol invoice, nol piutang, nol kwitansi | AC-18 |

### V.4 Registrasi dan Patient Management (`S7`, `S8`, `S9`)

| ID | Requirement | Skenario | Jenis test | Bukti | AC / TC |
|---|---|---|---|---|---|
| V.4.1 | `FR-FIN-269` | Pilih `SYS-RS-BENEFIT` pada modal | FE | Isian nomor kartu bebas dan masa aktif hilang; pemilih penerima HR tampil | AC-17 |
| V.4.2 | `FR-FIN-269` | Simpan dengan penerima dari HR yang NIK-nya cocok | FE + Integration | Payload membawa `benefitOwnerWorkforceProfileId`; 200 | AC-17 |
| V.4.3 | `FR-FIN-269` | Backend menolak 422 | FE | Pesan Backend tampil apa adanya; **bukan** "Coba kembali" | AC-17 / TC-18 |
| V.4.4 | `FIN-VAL-297` | Pasien sudah punya kartu internal aktif | FE | Kartu yang ada ditampilkan; tidak ada POST | AC-17 / TC-10 |
| V.4.5 | `FIN-VAL-298` | Pemilik masih menunggu HRD | Integration | Pesan "…sedang menunggu persetujuan HRD." | TC-18 |
| V.4.6 | `FR-FIN-270` | Tab pada kartu aktif, belum mulai, berakhir, HR tidak terbaca | Integration + FE | `ACTIVE` / `NOT_YET_EFFECTIVE` / `ENDED` / `HR_UNAVAILABLE`; tidak pernah tampak aktif palsu | AC-16 / TC-15 |
| V.4.7 | `FR-FIN-271` | Kunjungan dengan kartu otomatis, NIK pasien diubah | Integration | Loket ditolak (400 usulan); ganti penanggung 422 `PATIENT_IDENTITY_MISMATCH`; pendaftaran tetap bisa sebagai Pasien Umum | AC-25 |
| V.4.8 | `FR-FIN-271` | Kunjungan dengan kartu manual lama | Integration | Tidak dicek ulang (perilaku sekarang) | AC-25 |
| V.4.9 | `FR-FIN-269` | Pendaftaran pasien dengan kartu otomatis yang sah | Integration | Kartu dapat dipilih tanpa pendaftaran kartu manual; Billing tetap membaca plafon HR | AC-19 / TC-16, TC-22 |
| V.4.10 | `FIN-VAL-298` | Pasien tidak layak memilih `SYS-RS-BENEFIT` | Integration | Ditolak dengan alasan tepat | TC-17 |
| V.4.11 | `FR-FIN-264` | Uji resolver dokter tamu yang sudah ada | xUnit | `WorkforceBenefitOwnerAcceptanceTests` baris 150 dan 240 lulus | AC-23 |

## W. Revisi 23 (9 November 2026) — Penampung Data PO/GR dari BLM

```yaml
last_changed_in: FIN-TEST-1.16
status: approved   # 2026-11-09, pemilik (pengguna sesi), termasuk FIN-DES-141
input_revision: 02-backend-architecture.md bagian W; contracts/validation-matrix.md bagian W (putaran 2)
automated_test: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)
```

Bukti diambil dari review diff, build, penerapan migration pada database uji, SQL, dan pemeriksaan manual. Build dan
migration butuh wewenang terpisah (`FIN-DEC-273`). Baris BLM disisipkan lewat SQL pada database uji karena pengolah
kiriman belum ada.

### W.1 Dokumen lama tidak berubah

| ID | Requirement | Skenario | Cara uji | Bukti yang diharapkan |
|---|---|---|---|---|
| W.T1 | `FIN-DES-138` | Aplikasi baru sesudah migration diterapkan | Manual | Daftar dan detail PO/GR lama 200; tidak ada galat kolom |
| W.T2 | `FR-FIN-272`, `FIN-VAL-306` | Data lama sesudah migration | SQL | PO/GR lama `QUILVIAN`; semua kolom BLM pada item kosong |
| W.T3 | `FR-FIN-281` | Buat, koreksi, batal GR lokal lewat layar yang ada | Manual | Perilaku dan status PO sama dengan sebelum migration; kolom BLM tetap kosong |
| W.T4 | `FR-FIN-281` | Respons `GET` PO/GR lama | Bandingkan sebelum dan sesudah | Field lama sama persis; field baru `null` atau `QUILVIAN` |

### W.2 Penerimaan BLM (baris disisipkan lewat SQL, status dihitung lewat penghitung)

PO BLM: 1 BOX produk A, `QuantityPerBaseUnit = 12`, `BaseUomCode = PCS`, `BaseQuantity = 12`.

| ID | Requirement | Skenario | Bukti yang diharapkan |
|---|---|---|---|
| W.T5 | `FR-FIN-282`, `FIN-VAL-316` | GR-1 6 PCS `GOOD` | Sah 6, sisa 6, status `PARTIALLY_RECEIVED`, `ReceivedQuantity` baris = 0.50 |
| W.T6 | `FR-FIN-282` | GR-2 6 PCS `GOOD` | Sah 12, sisa 0, `FULLY_RECEIVED` |
| W.T7 | `FIN-DEC-268` | GR-2 diganti 4 `GOOD` + 2 `PENDING_INSPECTION` | Sah 10, menunggu 2, `PARTIALLY_RECEIVED` |
| W.T8 | `FIN-DEC-268` | Baris 2 `DAMAGED` | Sah tidak bertambah, rusak 2 |
| W.T9 | `FR-FIN-282` | GR dalam satuan BOX: 1 BOX `GOOD`, `QuantityPerBaseUnit = 12` | Sah 12, `FULLY_RECEIVED` |
| W.T10 | `FIN-VAL-311`, `316` | Baris GR dengan `BaseUomCode` berbeda dari item PO | Penghitung `IsConversionResolved = false`; status **bukan** `FULLY_RECEIVED` |
| W.T11 | `FR-FIN-282` | GR-2 dibatalkan (`Status = CANCELLED`) lalu status dihitung ulang | Kembali `PARTIALLY_RECEIVED` |
| W.T12 | `FR-FIN-282` | PO dua item; item 1 penuh, item 2 nol | `PARTIALLY_RECEIVED` (bukan penuh walau total satuan dasar besar) |

### W.3 Penjaga dan constraint

| ID | Requirement | Skenario | Bukti yang diharapkan |
|---|---|---|---|
| W.T13 | `FIN-VAL-315` | Buat GR untuk PO BLM; ubah dan batal GR BLM lewat endpoint `goods-receipts` | 409 `PURCHASING_EXTERNAL_DOCUMENT`; tidak ada baris berubah |
| W.T14 | `FIN-VAL-301`, `303` | PO `BLM` tanpa ID eksternal; PO `BLM` dengan `TIER_1` | Ditolak check |
| W.T15 | `FIN-VAL-302` | Dua PO `BLM` ber-ID eksternal sama | Ditolak index unik |
| W.T16 | `FIN-VAL-305`, `306` | Baris GR BLM `DAMAGED` dengan sah > 0; sah > fisik; kolom BLM terisi sebagian; isi per satuan 0 | Ditolak check |
| W.T17 | `FIN-VAL-308`, `309`, `312`, `313` | `EventId` ganda; `APPLIED` tanpa sasaran; konflik `RESOLVED` tanpa kode; pembatalan keluar tanpa pengguna | Ditolak |
| W.T18 | Mundur | Langkah mundur migration pada database uji | Skema kembali; data lama utuh |

---

## X. Revisi 24 (3 Desember 2026) — Utang dan pembayaran jasa tenaga medis

| ID | Aturan | Skenario | Hasil |
|---|---|---|---|
| X.T1 | `FR-FIN-285` | Intake satu penyerahan `Created` | Utang, item, mutasi, outbox, ACK dalam satu transaksi |
| X.T2 | `FIN-VAL-328` | Intake ulang | Nol utang baru, ACK idempoten |
| X.T3 | `FIN-VAL-327` | Penyerahan `Withdrawn` | Tidak dibaca |
| X.T4 | `FR-FIN-285` | Penyerahan bernilai 0 | `Failed` beralasan |
| X.T5 | `FIN-VAL-317`, `318` | Alokasi utang orang lain / melebihi sisa | 422 |
| X.T6 | `FR-FIN-290` | Bruto Rp 12.000.000, kebijakan per pembayaran | DPP Rp 6.000.000; PPh 21 sesuai tabel tarif kebijakan; versi tersimpan |
| X.T7 | `FR-FIN-290` | Kebijakan kumulatif, pembayaran kedua di tahun yang sama | Tarif melanjutkan lapisan dari pembayaran pertama |
| X.T8 | `FIN-VAL-319` | Penerima tanpa `PrlTax` | 422 |
| X.T9 | `FIN-VAL-321` | Klien mengirim baris `isSystemCalculated` | 400 |
| X.T10 | `FR-FIN-290` | Kebijakan berubah antara pengajuan dan persetujuan | Nilai mengikuti versi saat disetujui; sesudahnya tidak berubah |
| X.T11 | `FR-FIN-292` | Tandai dibayar | Sisa utang, status, mutasi, kejadian, masa pajak benar |
| X.T12 | `FIN-VAL-322` | Baris PPh 23 ketik tidak sama dengan DPP × tarif | 400 |
| X.T13 | `FR-FIN-294` | Koreksi `RECALCULATE` | Pembalik + pengganti bermasa asal; transfer dan sisa tetap |
| X.T14 | `FIN-VAL-324` | Koreksi kedua | 409 (service), ditolak unique parsial (DB) |
| X.T15 | `FIN-VAL-329` | Setiap jalur yang mengubah sisa utang | Ada tepat satu mutasi |
| X.T16 | Mundur | `Down` migration di database uji | Skema kembali; data lama utuh |

## Y. Revisi 25 (9 Desember 2026) — Register setoran pajak

| ID | Aturan | Skenario | Hasil |
|---|---|---|---|
| Y.T1 | `FR-FIN-295` | Catat setoran PPh 21 masa 2027-07, 10 Agustus 2027, NTPN `0A1B2C3D4E5F6G7H`, Rp 15.000.000 | 201; nomor `SPJ…`; badan hukum = badan hukum utama |
| Y.T2 | `FIN-VAL-339` | Catat ulang NTPN yang sama untuk jenis dan masa yang sama | 409; ditolak juga oleh unique parsial |
| Y.T3 | `FIN-DES-154` | NTPN sama untuk PPh 23 masa yang sama | 201 |
| Y.T4 | `FIN-VAL-334` | Masa 2027-09, tanggal setor 31 Agustus 2027 | 400 |
| Y.T5 | `FIN-VAL-333` | Tanggal setor besok | 400 |
| Y.T6 | `FIN-VAL-335`, `336` | NTPN 15 karakter; nominal Rp 15.000.000,50 | 400 dengan pesan per field |
| Y.T7 | `FIN-VAL-338` | Dua badan hukum bertanda utama | 409 pesan guard |
| Y.T8 | `FR-FIN-296` | Batalkan setoran aktif dengan alasan sah | `IsCancel = true`, alasan dan pelaku tersimpan; tetap tampil di daftar `ALL` |
| Y.T9 | `FIN-VAL-341`, `342` | Batalkan kedua kali; batalkan dengan versi lama | 409 |
| Y.T10 | `FR-FIN-298` (`AC-PJK-02`) | Total PPh 21 Juli Rp 15.000.000; setoran Rp 15.000.000 / Rp 10.000.000 / tanpa setoran / setoran dibatalkan | `DEPOSITED` / `PARTIALLY_DEPOSITED` / `NOT_DEPOSITED` / `NOT_DEPOSITED` dan setoran lama tetap di riwayat |
| Y.T11 | `FIN-DES-156` butir 3 | Run Payroll Juli disahkan 2 Agustus | Ringkasan masa Juli memuat PPh 21 Payroll (jendela Juli–September) |
| Y.T12 | `FIN-DES-156` butir 5 | Sumber Payroll `Available = false` | `totalTaxAmount = null`, status kosong "total pajak masa dari modul lain belum tersedia" |
| Y.T13 | `FR-FIN-299` (`AC-PJK-14`) | Agustus: PPN Keluaran Rp 40.000.000, Masukan Rp 25.000.000, setoran PPN Rp 15.000.000 | `netVatAmount` 15.000.000; tanpa status setor |
| Y.T14 | `FR-FIN-300` | `GetTaxDepositsAsync` masa Agustus; setoran 10 September masa Agustus dan satu setoran batal | Keduanya terbaca; PPN `TaxType = 8`; batal `IsCancelled = true` beralasan |
| Y.T15 | `FR-FIN-301` | Setoran PPh 25 Agustus Rp 5.000.000, lalu dibatalkan 3 September | Baris arah 3 `TaxType 6` di Agustus (`IsCorrected = true` setelah batal); baris Pembalik bertanggal 3 September masa Agustus |
| Y.T16 | `FR-FIN-302` | Pengguna tanpa `FinanceTaxDeposit:Cancel` | 403; tombol Batalkan tidak tampil |
| Y.T17 | Mundur | `Down` migration `AddFinTaxDeposit` di database uji | Tabel hilang; tabel lain utuh |
