# Medical Fee — Interview Decisions

| Field | Value |
|---|---|
| Blueprint ID | `MF-BP-001` |
| Revision | `1` |
| Status | `approved` untuk `MF-DEC-001`..`010` dan `MF-DEC-012`..`018`. `MF-DEC-011` berstatus `superseded` oleh `MF-DEC-012` |
| Pass | `Scope pass` — selesai 20 September 2026 · `Capability audit` — selesai 20 September 2026 · `Closure pass` — **selesai** 20 September 2026 |
| Revision | `2` — dinaikkan pada Closure pass; `MF-DEC-012`..`018` ditambahkan, `MF-DEC-011` digantikan |
| Product/domain owner | Yasmin (owner Finance, bertindak sebagai narasumber Medical Fee) |
| Backend SHA | `09101d05` (branch `Yasmina`) |
| Frontend SHA | `abed49b03` |
| Masukan | `Referensi_Meeting_FIN-OQ_dan_Medical_Fee.pdf` (transcript meeting RS MMC) · `FIN-BP-001` keputusan `FIN-DEC-003`, `FIN-DEC-019`, `FIN-DEC-022` · `FIN-CAP-020`, `FIN-CAP-021` |
| Tanggal mulai | 20 September 2026 |

## Catatan cara kerja

Wawancara ini menjawab **"aturan bisnisnya bagaimana"**, bukan "apa yang sudah ada di sistem".

**Scope dikunci tanpa capability map formal.** Belum ada `01-existing-capability-map.md` untuk
modul ini. Yang dipakai sebagai ganti: pemeriksaan terarah ke source pada `09101d05` yang
dijalankan saat pass desain Finance, hasilnya tercatat sebagai Fact di bawah. Audit penuh lewat
`/trace-existing-capabilities` tetap disarankan sebelum arsitektur dikunci.

Rekomendasi pada setiap pertanyaan **bukan keputusan dan bukan approval**.

---

## Scope dan Outcome

**Modul:** Medical Fee (`medical-fee`)

**Satu kalimat batas scope:** Medical Fee menentukan berapa jasa yang berhak diterima setiap
tenaga medis atas layanan yang sudah diberikan, memverifikasi dan menyetujuinya, lalu
menyerahkan hasil yang sudah final ke Finance — tanpa pernah menghitung ulang tagihan pasien
maupun membayar tenaga medis.

**Catatan nama:** cakupan penerima diperluas owner menjadi dokter **dan** tenaga kesehatan lain
(`MF-DEC-002`). Nama modul tetap "Medical Fee" untuk sementara; apakah nama itu masih tepat
dicatat sebagai `MF-OQ-001`.

### Di dalam scope

| ID | Kemampuan | Keterangan |
|---|---|---|
| `MF-SC-001` | Aturan perhitungan jasa | Aturan berversi; nilai lama tidak berubah saat aturan diperbarui |
| `MF-SC-002` | Perhitungan jasa per layanan per penerima | Termasuk pembagian tim ketika satu layanan melibatkan beberapa orang |
| `MF-SC-003` | Verifikasi dan persetujuan hasil | Jenjang dan wewenangnya |
| `MF-SC-004` | Koreksi hasil sebelum disetujui | Penyesuaian dengan alasan dan jejak |
| `MF-SC-005` | Periode jasa dan penutupannya | Pola bulanan |
| `MF-SC-006` | Penyerahan hasil yang sudah disetujui ke Finance | Kontrak keluar; berupa jasa **kotor** (`MF-DEC-005`) |
| `MF-SC-007` | Data PKS/SK sisi tarif sharing | Dimiliki modul ini untuk rilis pertama (`MF-DEC-011`); bukan kontrak kerja utuh |

### Di luar scope — untuk modul lain

| ID | Kemampuan | Pemilik | Titik sentuh yang tetap dibahas |
|---|---|---|---|
| `MF-OOS-001` | Perhitungan tagihan pasien, `BilInvoiceItem.DoctorShare`, diskon dokter | Billing | Hanya bentuk kontrak nilai jasa yang mengalir dua arah |
| `MF-OOS-002` | Utang dan pembayaran ke tenaga medis | Finance (`FIN-DEC-003`) | Hanya bentuk hasil yang diserahkan |
| `MF-OOS-003` | Aturan kelayakan dan penjadwalan layanan dokter (`MstDoctorServiceRule`) | Health Services / MasterData | Tidak ada; sekadar diperjelas bahwa namanya berbeda konsep |
| `MF-OOS-004` | Master tenaga medis, identitas, kontrak kerja | HR / MasterData | Rujukan identitas dan tipe kepegawaian |
| `MF-OOS-005` | Jurnal dan buku besar | Accounting | Tidak ada; Finance yang menerbitkan kejadian |
| `MF-OOS-006` | Pencatatan siapa yang mengerjakan layanan | Modul layanan masing-masing (`MF-DEC-003`) | Kontrak masuk: daftar pelaksana beserta perannya |

---

## Aktor dan Tanggung Jawab

Belum digali secara kritis pada pass ini. Yang sudah diketahui dari bukti meeting:

| Peran | Yang dikerjakan hari ini | Sumber |
|---|---|---|
| Tim akuntansi (3 orang) | Menarik data, mengecek tarif sharing terhadap PKS/SK, membuat dan menyetujui rekap | Transcript 15 Juli 2026 |
| Dokter (DPJP) | Menyetujui diskon yang diberikan ke pasien — **di Billing, bukan di modul ini** | Transcript 24 April 2026 |

Siapa yang **seharusnya** memverifikasi dan menyetujui hasil jasa di sistem baru belum
ditentukan — lihat `MF-OQ-003`.

---

## Business Rules dan Invariants

Baris **Fact** berasal dari bukti yang sudah ada, bukan dari keputusan pass ini.

### Fakta dari source `09101d05`

| # | Fakta | Bukti |
|---|---|---|
| F1 | Bagian dokter per baris tagihan sudah ada, tetapi **diinput manual** tanpa aturan perhitungan | `BilInvoiceItem.DoctorShare`; `BillingInvoiceService` hanya memvalidasi "tidak melebihi gross item" |
| F2 | Nilai yang mengalir ke Finance hari ini = jumlah `DoctorShare` dikurangi diskon dokter yang disetujui | `BillingArApHandoffService` |
| F3 | Dokter yang diakui hanya **satu per kunjungan** | Diambil dari `RegPatientEncounter.DoctorId` |
| F4 | Untuk operasi, tim lengkap beserta perannya **sudah tercatat** | `OprTeamMember` dengan `Role`: `PrimarySurgeon`, `AssistantSurgeon`, `Anesthesiologist`, `ScrubNurse`, `CirculatingNurse`, `Other`, plus penanda `IsLead` |
| F5 | Tarif layanan tersedia sebagai angka acuan | `MstTariff.NormalPrice` |
| F6 | `MstDoctorServiceRule` **bukan** aturan perhitungan jasa — isinya aturan kelayakan layanan, nol field nominal | `FIN-CAP-020`, berstatus `Conflict` |
| F7 | Tidak ada satu pun entity perhitungan jasa medis di seluruh backend | `FIN-CAP-021` |

### Fakta dari praktik RS MMC (transcript meeting)

| # | Fakta | Sumber |
|---|---|---|
| F8 | Periode jasa **bulanan**, tanggal 1 sampai akhir bulan | 15 Juli 2026 |
| F9 | Data ditarik dari tagihan yang sudah **ditutup**, bukan berdasarkan status bayar pasien atau asuransi | 15 Juli 2026 |
| F10 | Tarif sharing berbeda menurut **tipe dokter**: Full Time (karyawan), Part Time/jaga, Dokter Tamu, serta dokter bertarif khusus | 15 Juli 2026 |
| F11 | Sumber kebenaran tarif sharing adalah **PKS/SK** masing-masing, dan pengecekannya manual — **proses paling memakan waktu** | 15 Juli 2026 |
| F12 | Pembagian tim untuk Lab, Radiologi, Anestesi, Digestive, Urologi **belum tertangani sistem**, masih Excel satelit | 15 Juli 2026 |
| F13 | Sebelum dibayar, jasa kotor disesuaikan dengan potongan dan tambahan: PPh 21, kasbon, potongan hutang pasien yang dijamin potong honor, sitting fee, KSO, iuran kerohanian | 15 Juli 2026 |
| F14 | Pembayaran dua tahap per bulan, tanggal 5 dan tanggal 10, dipisah berdasarkan apakah pasien/asuransi sudah membayar ke rumah sakit | 15 Juli 2026 |
| F15 | Diskon yang diberikan dokter ke pasien memerlukan persetujuan dokter itu sendiri — **dikerjakan di Billing** | 24 April 2026 |
| F16 | Skala: ±220 dokter per bulan, proses persetujuan satu-per-satu memakan ±4 hari kerja | 15 Juli 2026 |
| F17 | Bila ada kesalahan input, prosesnya harus dibatalkan dan diulang dari awal — tidak bisa diperbaiki langsung | 15 Juli 2026 |
| F18 | Tim rumah sakit secara eksplisit meminta proses yang lebih sederhana di sistem baru | 15 Juli 2026 |

### Batas yang sudah dikunci modul tetangga

| # | Aturan | Sumber |
|---|---|---|
| F19 | Finance mengakui utang jasa **hanya** dari hasil yang sudah disetujui, bukan dari `BilApHandoff` | `FIN-DEC-003` Opsi B |
| F20 | Kejadian akuntansi pengakuan piutang **tidak** membawa komponen jasa medis; jasa medis terbit terpisah | `FIN-DEC-003` |
| F21 | Satu pembayaran Finance boleh merekap banyak hasil jasa, dan tiap rupiahnya tetap tertelusur | `FIN-DEC-019` |

---

## Decision Log

| Decision ID | Type | Keputusan/pertanyaan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `MF-DEC-001` | Decision | Medical Fee menjadi **sumber angka jasa**. Aturan perhitungan hidup di modul ini, dan `BilInvoiceItem.DoctorShare` diisi dari hasil perhitungannya — **bukan lagi diketik petugas**. Menutup sumber kesalahan terbesar hari ini (F1). | Yasmin — **titik sentuh, butuh konfirmasi owner Billing** | `approved` (sisi Medical Fee) | Yasmin, 20 September 2026 | Jawaban langsung owner; F1, F18 |
| `MF-DEC-002` | Decision | Cakupan penerima jasa **diperluas**: bukan hanya dokter, tetapi juga tenaga kesehatan lain. **Memperluas batas scope** yang semula diusulkan hanya dokter. | Yasmin | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; F4 menunjukkan perawat sudah tercatat dalam tim operasi |
| `MF-DEC-003` | Decision | Daftar pelaksana beserta perannya dicatat **di modul layanan masing-masing** saat layanan diberikan, mengikuti pola `OprTeamMember` yang sudah berjalan untuk operasi. Medical Fee membacanya, tidak menentukan sendiri. | Yasmin — **butuh koordinasi lintas modul** (poli, rawat inap, penunjang) | `approved` (sisi Medical Fee) | Yasmin, 20 September 2026 | Jawaban langsung owner; F3, F4, F12 |
| `MF-DEC-004` | Decision | Dasar perhitungan jasa = **persentase dari tarif layanan**, berbeda per penerima dan per layanan. Aturan disimpan **berversi** sehingga perubahan tidak mengubah jasa yang sudah dihitung pada periode lalu. | Yasmin | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; F5, F10, F11 |
| `MF-DEC-005` | Decision | Medical Fee menyerahkan jasa **KOTOR** ke Finance. Seluruh potongan dan tambahan ("Atless") — PPh 21, kasbon, potongan hutang pasien yang dijamin potong honor, sitting fee, KSO, iuran kerohanian — diterapkan **Finance** saat menyusun rekap pembayaran. Alasan: potongan itu bersifat per-orang-per-periode, bukan per-layanan; memaksakannya ke level layanan berarti membagi kasbon ke puluhan baris jasa. Menutup `MF-OQ-002`. | Yasmin — **berdampak pada `FIN-BP-001`**, lihat `MF-CQ-01` | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; F13, F14 |
| `MF-DEC-006` | Decision | Tarif sharing disimpan **per kontrak/PKS-SK dengan masa berlaku**, bukan per tipe dokter atau per dokter langsung. Satu PKS/SK menjadi satu kesatuan aturan bermasa berlaku yang memuat tarif sharing penerima itu. Menutup `MF-OQ-004`. | Yasmin — **butuh kejelasan siapa yang memasukkan PKS**, lihat `MF-OQ-007` | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; F10, F11 — langsung menghapus bottleneck pengecekan manual terhadap PKS |
| `MF-DEC-007` | Decision | Selama periode jasa **belum ditutup**, perubahan tagihan memicu **perhitungan ulang otomatis** dan nilai jasa menyesuaikan sendiri. Setelah periode ditutup atau hasil disetujui, perubahan hanya lewat **penyesuaian bernilai selisih** — angka lama tidak pernah diubah. Menutup `MF-OQ-005`. | Yasmin | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; menjawab F17 langsung ("salah input harus ulang dari awal") |
| `MF-DEC-008` | Decision | Utang jasa di Finance **diperluas menjadi satu entity utang jasa tenaga medis** yang membedakan jenis penerima lewat kolom, bukan lewat tabel terpisah per jenis — mengikuti pola `FinPayment` yang sudah melayani supplier dan dokter sekaligus. `FinDoctorPayable` hasil `FIN-BP-001` karena itu **digantikan**. Menutup `MF-OQ-001`. | Yasmin — **menuntut amendment pada `FIN-BP-001`**, lihat `MF-CQ-02` | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; `MF-DEC-002` |
| `MF-DEC-009` | Decision | Hasil jasa memakai pola **maker-checker**: penyusun tidak boleh menyetujui hasil yang disusunnya sendiri, dan wewenangnya ditentukan lewat konfigurasi permission — sama seperti `FIN-DEC-012` untuk write-off piutang. Menutup `MF-OQ-003`. | Yasmin | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; menutup gap yang diakui tim RS MMC sendiri (F16, bukti `FIN-DEC-022`) |
| `MF-DEC-010` | Decision | Pola pembayaran **dua tahap dipertahankan** di V2. Medical Fee tetap menghitung jasa dari **seluruh tagihan yang sudah ditutup** tanpa memandang status bayar; **Finance** yang menentukan jasa mana masuk tahap pertama atau kedua berdasarkan status bayar tagihan sumbernya. Menutup `MF-OQ-006`. | Yasmin — **menuntut jalur data status bayar di Finance** (`FIN-OQ-012`) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner; F9, F14 |
| `MF-DEC-011` | Decision | ~~Data PKS/SK dimiliki Medical Fee untuk rilis pertama, memuat sisi tarif sharing saja. Tidak menunggu HR membangun manajemen kontrak yang belum terjadwal.~~ | Yasmin | **`superseded`** oleh `MF-DEC-012` | Yasmin, 20 September 2026 | **Digantikan pada hari yang sama.** Alasan yang mendasarinya — "HR belum punya manajemen kontrak dan belum terjadwal" — terbukti **tidak benar** lewat `MF-CAP-010`. Keputusan ini tidak dihapus agar terlihat bahwa ia pernah diambil dan atas dasar apa |
| `MF-DEC-012` | Decision | **Menggantikan `MF-DEC-011`.** Tarif sharing disimpan sebagai entity Medical Fee yang **menunjuk `WfpContractHistory` milik HR**. Nomor kontrak, masa berlaku, tanggal tanda tangan, status, dan dokumennya dipakai ulang; Medical Fee hanya menambah sisi tarifnya. Satu sumber kebenaran untuk "kontrak mana", dan tarif ikut kedaluwarsa dengan sendirinya saat kontraknya berakhir. Menutup `MF-CQ-01`. | Yasmin — **titik sentuh, perlu sepengetahuan owner HR** | `approved` | Yasmin, 20 September 2026 | `MF-CAP-010`; jawaban langsung owner |
| `MF-DEC-013` | Decision | Persentase jasa dihitung dari **nilai kotor baris layanan**, sebelum diskon apa pun. Diskon promo yang diberikan rumah sakit ke pasien **tidak** mengurangi hak tenaga medis; hanya diskon yang diberikan dan disetujui tenaga medis itu sendiri yang menguranginya. Menutup `MF-OQ-009`. | Yasmin | `approved` | Yasmin, 20 September 2026 | `MF-CAP-003` — konsisten dengan perilaku Billing yang sudah berjalan |
| `MF-DEC-014` | Decision | Porsi antar penerima pada satu layanan ditentukan **persentase per peran yang ditetapkan di aturan tarif sharing**, bukan per kasus. Sistem membagi otomatis begitu tim tercatat. Menutup `MF-OQ-010`. | Yasmin | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner. **Konsekuensi yang MUST ditangani:** menuntut daftar peran yang seragam, sementara peran baru tercatat di operasi (`OprTeamRole`) dan belum ada di tindakan klinis maupun laboratorium — dicatat sebagai `MF-OQ-011` |
| `MF-DEC-016` | Decision | Medical Fee menetapkan **daftar perannya sendiri** untuk perhitungan jasa, lalu memetakan `OprTeamRole` yang sudah ada ke dalamnya. Modul layanan lain mengikuti daftar yang sama saat kelak menambahkan pencatatan tim. Menutup `MF-OQ-011`. | Yasmin | `approved` | Yasmin, 20 September 2026 | `MF-CAP-005`; tanpa daftar tunggal, porsi "operator" di operasi dan di tindakan klinis bisa berbeda arti |
| `MF-DEC-017` | Decision | Entri bebas kasir (`ADHOC`, `ADHOC_CATALOG`) **BOLEH** menghasilkan jasa tenaga medis, **dengan syarat kasir menunjuk pelaksananya saat input**. Menutup `MF-CQ-03`. | Yasmin — **menuntut perubahan pada Billing**, lihat `MF-CQ-05` | `approved` (sisi Medical Fee) | Yasmin, 20 September 2026 | Jawaban langsung owner, menyimpang dari rekomendasi. **Konsekuensi:** `BilInvoiceItem` dan kontrak charge `BIL-INTEGRATION-0.4` saat ini **tidak punya** field pelaksana sama sekali (`MF-CAP-012`), sehingga Billing MUST menambahkannya untuk kedua sumber itu. **Risiko yang diterima:** data yang berujung pada penghasilan orang bergantung pada ketelitian kasir |
| `MF-DEC-018` | Decision | Bila pelaksana tidak tercatat saat jasa dihitung — misalnya `LabOrder.ExaminerDoctorId` kosong — baris jasanya **tetap dibuat berstatus tertahan** beserta alasannya, tidak terbit dan tidak hilang. Petugas melengkapi pelaksananya, lalu jasa terbit. Menutup `MF-CQ-04`. | Yasmin | `approved` | Yasmin, 20 September 2026 | `MF-CAP-007`. **Konsekuensi yang MUST ditangani:** perlu layar yang menampilkan jasa tertahan, dan **periode jasa tidak boleh ditutup selama masih ada baris tertahan** |
| `MF-DEC-015` | Decision | **Radiologi ditunda** dari rilis pertama. Rilis pertama hanya mencakup sumber layanan yang data pelaksananya sudah siap: operasi dan tindakan klinis. Radiologi menyusul setelah modul radiologi menambahkan pencatatan pelaksana. Menutup `MF-CQ-02`. | Yasmin — **pekerjaan lintas modul, perlu owner Radiologi** | `approved` | Yasmin, 20 September 2026 | `MF-CAP-008` — nol field pelaksana pada seluruh model radiologi. **Pengganti selama ditunda:** jasa radiologi tetap dihitung manual seperti sekarang |

---

## Acceptance Criteria

Yang sudah dapat diuji dari sebelas keputusan di atas:

1. Nilai `BilInvoiceItem.DoctorShare` berasal dari perhitungan Medical Fee, dan **tidak ada**
   jalur yang membiarkan petugas mengetiknya manual (`MF-DEC-001`).
2. Satu layanan yang dikerjakan tiga orang menghasilkan **tiga** baris jasa terpisah, masing-
   masing dapat ditelusuri ke pelaksananya (`MF-DEC-002`, `MF-DEC-003`).
3. Aturan perhitungan yang diperbarui hari ini **tidak mengubah** nilai jasa periode yang sudah
   lewat (`MF-DEC-004`).
4. Nilai yang diserahkan ke Finance adalah jasa **kotor** — tanpa PPh 21, kasbon, maupun
   potongan lain (`MF-DEC-005`).
5. Tarif sharing yang dipakai dapat ditelusuri ke PKS/SK beserta masa berlakunya, tanpa
   membuka berkas di luar sistem (`MF-DEC-006`).
6. Tagihan yang direvisi sebelum periode ditutup membuat nilai jasa menyesuaikan sendiri; bila
   periode sudah ditutup, yang muncul adalah baris penyesuaian bernilai selisih dan angka lama
   tetap terbaca (`MF-DEC-007`).
7. Penyusun hasil jasa **tidak dapat** menyetujui hasil yang disusunnya sendiri (`MF-DEC-009`).
8. Jasa dihitung untuk seluruh tagihan yang sudah ditutup, termasuk yang pasien atau
   asuransinya belum membayar (`MF-DEC-010`).

Ditambah dari Closure pass:

9. Tarif sharing yang dipakai dapat ditelusuri ke satu baris kontrak HR beserta masa
   berlakunya; ketika kontraknya berakhir, tarif itu berhenti berlaku dengan sendirinya
   (`MF-DEC-012`).
10. Tarif layanan Rp 1.000.000 dengan sharing 40% menghasilkan jasa Rp 400.000, dan nilai itu
    **tidak berubah** walaupun pasien mendapat diskon promo Rp 100.000 (`MF-DEC-013`).
11. Satu tindakan yang dikerjakan operator, asisten, dan anestesi terbagi menurut persentase
    peran pada aturan — bukan menurut angka yang diketik petugas per kasus (`MF-DEC-014`).
12. Layanan laboratorium yang pemeriksanya belum diisi menghasilkan baris jasa **tertahan**
    yang terlihat di layar, bukan jasa yang hilang tanpa jejak (`MF-DEC-018`).
13. Periode jasa **tidak dapat ditutup** selama masih ada baris tertahan (`MF-DEC-018`).
14. Layanan radiologi tidak menghasilkan jasa pada rilis pertama, dan ketiadaannya terlihat
    sebagai cakupan yang memang ditunda — bukan sebagai kegagalan perhitungan (`MF-DEC-015`).

---

## Open Questions dan Blocker

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `MF-OQ-001` | Setelah cakupan diperluas ke tenaga kesehatan non-dokter (`MF-DEC-002`), apakah nama modul "Medical Fee" masih tepat? Dan yang lebih penting: Finance hanya punya `FinDoctorPayable`, belum ada bentuk utang untuk penerima non-dokter. | Yasmin (Finance + Medical Fee) | `DESIGN` untuk Medical Fee **dan** perubahan pada `FIN-BP-001` |
Seluruh pertanyaan pembuka Scope pass sudah ditutup: ~~`MF-OQ-001`~~ (`MF-DEC-008`),
~~`MF-OQ-002`~~ (`MF-DEC-005`), ~~`MF-OQ-003`~~ (`MF-DEC-009`), ~~`MF-OQ-004`~~ (`MF-DEC-006`),
~~`MF-OQ-005`~~ (`MF-DEC-007`), ~~`MF-OQ-006`~~ (`MF-DEC-010`), ~~`MF-OQ-007`~~ (`MF-DEC-011`).

**Closure pass 20 September 2026 menutup seluruhnya.** ~~`MF-OQ-008`~~ (tidak relevan lagi —
`MF-DEC-012` justru memilih menunjuk kontrak HR, sehingga tidak ada dua sumber kebenaran),
~~`MF-OQ-009`~~ (`MF-DEC-013`), ~~`MF-OQ-010`~~ (`MF-DEC-014`), ~~`MF-OQ-011`~~ (`MF-DEC-016`),
~~`MF-CQ-01`~~ (`MF-DEC-012`), ~~`MF-CQ-02`~~ (`MF-DEC-015`), ~~`MF-CQ-03`~~ (`MF-DEC-017`),
~~`MF-CQ-04`~~ (`MF-DEC-018`).

Tidak ada pertanyaan bisnis yang tersisa. Yang tersisa adalah **konfirmasi dari modul tetangga**
atas keputusan yang sudah diambil:

| ID | Yang perlu dikonfirmasi | Owner | Memblokir |
|---|---|---|---|
| ~~`MF-CQ-05`~~ | `MF-DEC-017` menuntut Billing menambahkan **field pelaksana** pada entri `ADHOC` dan `ADHOC_CATALOG`. Saat ini `BilInvoiceItem` dan kontrak charge `BIL-INTEGRATION-0.4` tidak punya field itu sama sekali. **DITUTUP 26 Oktober 2026** — owner Billing setuju (`BKC-DEC-171`, `172`, `178`); lihat bagian "Penutupan `MF-CQ-05` dan `MF-CQ-08`" | Billing Owner | Tidak lagi menahan `DESIGN`. `IMPLEMENTATION` `BE-MDF-015` masih menunggu `BE-BKC-091` (⛔ `{OTORISASI-MIG-3}`); `BE-BKC-089` ✅ berkas migration ada, belum dijalankan ke database |
| `MF-CQ-06` | `MF-DEC-012` membuat tarif sharing menunjuk `WfpContractHistory` milik HR. HR perlu mengetahui bahwa datanya kini menjadi rujukan perhitungan penghasilan, sehingga perubahan status kontrak berdampak langsung pada jasa. | HR Owner | `DESIGN` untuk `MF-SC-007` — perlu sepengetahuan, bukan persetujuan atas bentuk internal Medical Fee |
| `MF-CQ-07` | `MF-DEC-003` menuntut tindakan klinis dan laboratorium menambahkan pencatatan **tim beserta peran**, mengikuti daftar `MF-DEC-016`. Saat ini keduanya hanya menyimpan satu orang tanpa peran. | Owner Clinical + Laboratory | `DESIGN` untuk pembagian tim di luar operasi — rumpun operasi tetap dapat berjalan |
| ~~`MF-CQ-08`~~ | **DITUTUP 26 Oktober 2026** — owner Billing memilih bentuk A, diwujudkan sebagai port in-process (`BKC-DEC-168`..`170`, `175`, `177`; `BKC-DES-093`); lihat bagian "Penutupan `MF-CQ-05` dan `MF-CQ-08`". Teks asli: **Dibuka 20 September 2026 saat gerbang `/design-business-module` diperiksa; sebelumnya terlewat.** `MF-DEC-001` memindahkan sumber kebenaran `BilInvoiceItem.DoctorShare` dari ketikan petugas Billing menjadi hasil perhitungan Medical Fee. Keputusan itu bertanda "butuh konfirmasi owner Billing" sejak Scope pass, tetapi **tidak pernah diberi closure question**, sehingga tidak muncul di daftar yang perlu dikonfirmasi. Ini perubahan **terbesar** yang dituntut modul ini pada Billing — lebih luas dari `MF-CQ-05`, karena menyentuh seluruh layanan, bukan hanya entri bebas kasir. | Billing Owner | Tidak lagi menahan `DESIGN`. Port Billing sudah tersedia (`BE-BKC-090` ✅), sehingga `BE-MDF-016` dapat dikerjakan; bukti ujung-ke-ujung menunggu `BE-BKC-092`. *(Sebelum ditutup: `DESIGN` untuk seluruh jalur nilai jasa.)* |

## Closure Questions lintas modul

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `MF-CQ-01` | **`MF-DEC-005` membuka gap nyata pada blueprint Finance yang baru saja disetujui.** `FinPayment` hasil rancangan `FIN-BP-001` hanya memiliki `TotalAmount` dan alokasi ke utang — **tidak ada tempat sama sekali** untuk potongan dan tambahan per penerima per periode (PPh 21, kasbon, iuran, KSO, sitting fee). Karena Medical Fee kini menyerahkan jasa kotor, Finance MUST diperluas agar dapat menerapkan potongan itu, dan `FinPayment.TotalAmount` tidak lagi otomatis sama dengan jumlah alokasinya. | Yasmin (owner kedua modul) | **`DESIGN` untuk `EPIC FIN-09`** — sudah `POST-MVP` sehingga tidak menahan MVP Finance, tetapi MUST diselesaikan sebelum rumpun pembayaran dibangun |
| `MF-CQ-02` | **`MF-DEC-008` menggantikan `FinDoctorPayable`** dengan satu entity utang jasa tenaga medis. Berkas `FIN-BP-001` yang terdampak dan MUST diperbarui lewat amendment pass: `02-backend-architecture.md` (model, service, controller, tabel kepemilikan data), `erd/payable.md`, `erd/data-dictionary.md`, `contracts/api-contract.md` (grup Doctor Payable), `contracts/permission-audit-matrix.md` (Resource `FinanceDoctorPayable`), `contracts/state-transition-matrix.md`, dan `04-prd-to-mvp.md` (`EPIC FIN-08`). | Yasmin (owner Finance) | **`DESIGN` untuk `EPIC FIN-08`** — sudah `POST-MVP` dan belum ada satu baris kode pun, sehingga tidak ada yang perlu dibongkar. MUST ditutup sebelum rumpun utang dokter dibangun |

## Langkah berikutnya

**Tiga pass selesai 20 September 2026:** Scope pass, capability audit, dan Closure pass.
Delapan belas keputusan diambil; tujuh belas berlaku, satu (`MF-DEC-011`) digantikan.

**Tidak ada pertanyaan bisnis yang tersisa.** Seluruh open question dan closure question dari
pass sebelumnya sudah ditutup keputusan.

**Yang tersisa adalah konfirmasi dari tiga modul tetangga** (`MF-CQ-05`, `MF-CQ-06`,
`MF-CQ-07`). *(Pembaruan 26 Oktober 2026: `MF-CQ-05` dan `MF-CQ-08` sudah ditutup owner Billing; yang tersisa `MF-CQ-06` dan `MF-CQ-07`.)* Ketiganya menyentuh rumpun tertentu saja dan **tidak menahan desain secara
keseluruhan**:

| Rumpun | Dapat didesain sekarang | Menunggu |
|---|:---:|---|
| Aturan tarif sharing dan perhitungan | Ya | `MF-CQ-06` hanya perlu sepengetahuan HR, bukan persetujuan bentuk |
| Jasa dari layanan operasi | Ya | — data pelaksananya sudah lengkap |
| Jasa dari tindakan klinis dan laboratorium | Sebagian | `MF-CQ-07` untuk pencatatan tim; perhitungan satu pelaksana sudah dapat dirancang |
| Jasa dari entri bebas kasir | Ya *(sejak 26 Oktober 2026)* | ~~`MF-CQ-05`~~ ditutup; implementasi menunggu `BE-BKC-091` (⛔ `{OTORISASI-MIG-3}`); `BE-BKC-089` ✅ berkas migration ada, belum dijalankan ke database |
| Jasa dari radiologi | Tidak | Sengaja ditunda (`MF-DEC-015`) |
| Verifikasi, persetujuan, periode, penyerahan ke Finance | Ya | — |

**Dua amendment yang dituntut modul ini pada `FIN-BP-001`** (`MF-CQ-01` dan `MF-CQ-02` versi
lama, kini tercatat sebagai `FIN-OQ-013` dan `FIN-OQ-014`) **sudah ditutup** oleh amendment
revisi 2 pada blueprint Finance, 20 September 2026.

## Penutupan `MF-CQ-05` dan `MF-CQ-08` (26 Oktober 2026)

| Field | Isi |
| --- | --- |
| Pemberi jawaban | Pemilik modul Billing, pernyataan langsung dalam sesi, 26 Oktober 2026 |
| Jawaban | `evidence/04-balasan-owner-billing.md` |
| Keputusan Billing | `BKC-DEC-168`..`178` (`billing-kasir/00-interview-decisions.md`, Amendment Pass 26 Oktober 2026) |
| Desain Billing | Revisi `2.4` approved 26 Oktober 2026: `BKC-DES-093`..`103`, `BIL-INTEGRATION-1.9` `BIL-INT-023`..`025` |
| Roadmap Billing | `MVP-38`: `BE-BKC-089`..`093`, `FE-BKC-047`..`049` |

### `MF-CQ-08` — sumber `DoctorShare` · **DITUTUP**

| Pertanyaan (`evidence/01` §2.4) | Jawaban |
| --- | --- |
| 1. `DoctorShare` diisi dari Medical Fee? | **Setuju** (`BKC-DEC-168`) |
| 2. Bentuk teknis? | **Bentuk A — Billing menarik**, tetapi lewat **port in-process** `IBillingDoctorShareResolver` milik Billing, bukan panggilan HTTP ke `sharing-rules/resolve`. Semantik masukan/jawaban sama dengan `MDF-INTEGRATION-1.0` §4.3 (`BKC-DEC-169`, `BKC-DES-093`) |
| 3. Bila belum ada aturan tarif? | `DoctorShare = 0`, tagihan tetap dapat difinalisasi, tanpa jalur ketik (`BKC-DEC-170`) |

Akibat bagi Medical Fee:

| Hal | Akibat |
| --- | --- |
| Bentuk `BE-MDF-016` | Berubah: Medical Fee **mengimplementasikan** `IBillingDoctorShareResolver` dan mendaftarkannya dengan `AddScoped`. Port dan implementasi bawaannya sudah ada (`BE-BKC-090` ✅, `Areas/HealthServices/BillingManagement/Billing/Services/IBillingDoctorShareResolver.cs`) |
| Kontrak implementasi | Tidak boleh melempar exception; kesalahan apa pun dijawab `Unavailable`. Billing memanggil sebelum transaksinya dan dengan batas waktu 2000 ms (`billing-kasir/02-backend-architecture.md` §25.5) |
| Pemetaan penerima | `DOCTOR` → `Doctor`, `WORKFORCE` → `Workforce` |
| Tim pelaksana | `DoctorShare` per baris memakai persentase **peran utama**; pembagian tim tetap dihitung Medical Fee saat periode (`BKC-DEC-175`) |
| Hitung ulang | Hanya saat sumber diperbarui; tidak ada job terjadwal (`BKC-DEC-177`) |
| `BilApHandoff` | Tetap terbit, hanya rujukan kesiapan (`BKC-DEC-173`). Billing meminta Medical Fee dan Finance menegaskan `MdfFinanceHandoff` sebagai satu-satunya sumber utang jasa — **belum ditegaskan** |

### `MF-CQ-05` — pelaksana entri kasir · **DITUTUP**

| Pertanyaan (`evidence/01` §3.4) | Jawaban |
| --- | --- |
| 4. Billing menambahkan rujukan pelaksana pada `ADHOC`/`ADHOC_CATALOG`? | **Bersedia**: `IsFeeBearing`, `PerformerType`, `PerformerReferenceId`, `PerformerRoleCode` (`BKC-DEC-171`, `178`) |
| 5. Wajib untuk seluruh entri bebas? | **Tidak** — hanya bila kasir menandai berjasa; tanpa pelaksana ditolak `422` (`BKC-DEC-172`) |

Akibat bagi Medical Fee:

| Hal | Akibat |
| --- | --- |
| Kolom tambahan | `PerformerType` (di luar dua bidang yang diminta `evidence/01` §3.2), karena sumber memakai identitas berbeda |
| Baris tidak berjasa | Bukan layanan berjasa; **tidak** dicatat `PERFORMER_MISSING`. `MDF-INTEGRATION-1.0` §5 ("seluruh entri jatuh ke `PERFORMER_MISSING`") perlu disesuaikan |
| Entri `ADHOC` tanpa tarif | `DoctorShare` selalu nol di Billing; perlakuan saat periode diputuskan Medical Fee (`BKC-OQ-150`) |
| Implementasi `BE-MDF-015` | Menunggu `BE-BKC-091` (⛔ `{OTORISASI-MIG-3}`); `BE-BKC-089` ✅ berkas migration ada, belum dijalankan ke database |

### Status penyelarasan dokumen (diperbarui 27 Oktober 2026)

Sudah diselaraskan (hanya status dan rujukan, desain tidak ditulis ulang): `blueprint-manifest.md`, `04-prd-to-mvp.md` (`MDF-07`, `MDF-11`),
`02-backend-architecture.md`, `03-frontend-architecture.md`, dan roadmap.
**Selesai 27 Oktober 2026**: `contracts/integration-contract.md` §4–5 ditulis ulang sebagai `MDF-INTEGRATION-1.1` lalu dikunci owner Medical Fee; `MF-OQ-012` diputuskan pilihan A; roadmap revisi 5 menjadwalkan `BE-MDF-015`/`016` sebagai `POST-MVP`, siap setelah `BE-MDF-010`.
Rujukan `BIL-INTEGRATION-0.4` yang masih tersisa di kepala `integration-contract.md` dikoreksi menjadi `BIL-INTEGRATION-1.9` bersama penulisan ulang kontrak itu; di `blueprint-manifest.md` ia sudah dicatat sebagai riwayat.


---

## Amendment pass `/grill-me` — jawaban surat Accounting nomor 20, butir `20.10` (`C-01`), 3 Desember 2026

| Field | Isi |
|---|---|
| Masukan | `docs/module-blueprints/accounting/evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md` bagian 8 temuan 1 dan butir `20.10` |
| Pemilik | Yasmin (owner Medical Fee, Finance, dan Payroll) |
| Source dibaca | Backend `8ba5507b` (branch `Yasmina`) |
| Catatan lintas modul | Scope dan fakta lengkap di `finance-management/00-interview-decisions.md`, bagian *Pass `/grill-me` (Amendment) — Jawaban surat Accounting nomor 20* (`FIN-DEC-293`, fakta `F-PJK-01`..`09`). Pasangan keputusan: `FIN-DEC-300` (Finance) dan `PRL-DEC-51` (Payroll) |

**Keadaan yang ditutup (`C-01`).** Persetujuan periode Medical Fee menyerahkan seluruh hasil jasa ke Finance sebagai utang; jalur Payroll untuk jasa medis mati secara bawaan dan belum menghitung PPh 21 (`PayrollMedicalFeeIntakeService`, `PolicyNote` dan `TaxNote`); Finance menolak pembayaran utang `MEDICAL_SERVICE` (`FinancePaymentService.cs` baris 123 dan 293). Hasilnya: PPh 21 jasa tenaga medis tidak dipotong siapa pun.

| ID | Jenis | Keputusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `MF-DEC-019` | Decision | **Jalur bayar dan pemotong PPh 21 jasa tenaga medis dipisah menurut status kepegawaian penerima di HR. Merevisi sebagian `MF-DEC-005` dan `MF-DEC-010` untuk penerima berstatus pegawai; keduanya tetap berlaku untuk penerima bukan pegawai.** (1) **Status dibaca otomatis**, tidak dipilih petugas: "pegawai" berarti penerima punya hubungan kerja aktif sebagai pegawai di HR pada tanggal akhir periode jasa; selain itu "bukan pegawai" (dokter mitra/tamu ber-PKS). (2) **Pegawai** (termasuk dokter dan perawat pegawai): hasil jasa tidak diserahkan ke Finance, melainkan diklaim Payroll sebagai penghasilan variabel pada slip; PPh 21 dihitung mesin Payroll bersama gaji dalam masa yang sama, dengan satu bukti potong (`PRL-DEC-51`). (3) **Bukan pegawai:** hasil jasa kotor diserahkan ke Finance sebagai utang dan dibayar dua tahap (`MF-DEC-010`); Finance memotong PPh 21 bukan pegawai saat membayar (`FIN-DEC-300`). Penerima berbentuk badan (klinik, KSO) dipotong PPh 23 oleh Finance (`FIN-DEC-296`). (4) **Satu hak jasa, satu jalur bayar** — invariant yang sudah dijaga `PayrollMedicalFeeIntakeService` (indeks unik klaim dan pemeriksaan penyerahan AP) tetap berlaku. **Contoh:** Juli 2027, dr. Sari (pegawai tetap, gaji Rp 15.000.000) berhak jasa Rp 25.000.000 — slip Juli memuat Rp 40.000.000 dan PPh 21 dihitung dari total itu; dr. Budi (dokter mitra) berhak jasa Rp 20.000.000 — menjadi utang Finance, dan saat dibayar dipotong PPh 21 bukan pegawai atas DPP 50% × Rp 20.000.000 = Rp 10.000.000 (dengan tarif contoh 5% = Rp 500.000). **Akibat:** Medical Fee berhenti menyerahkan jasa penerima pegawai ke Finance; perlakuan pajaknya dikonfirmasi PIC Pajak (`MF-OQ-013`) | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 8, pilihan A ("plihan 1"); menjawab `20.10`. Dasar praktik: tenaga medis organik dibayar lewat gaji, dokter mitra lewat honor — lazim di rumah sakit umum swasta sekelas RS MMC (`Assumption`) |

| ID | Yang perlu dikonfirmasi | Owner | Memblokir |
|---|---|---|---|
| `MF-OQ-013` | Konfirmasi perlakuan pajak `MF-DEC-019`: PPh 21 jasa tenaga medis pegawai dihitung bersama gaji di Payroll; PPh 21 bukan pegawai (DPP 50% × penghasilan bruto × tarif Pasal 17) dipotong Finance saat pembayaran; penerima berbadan dipotong PPh 23 | PIC Pajak | `IMPLEMENTATION` jalur pajak jasa medis; tidak memblokir desain |

| ID | Jenis | Keputusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `MF-DEC-020` | Decision | **Cara hitung pajak jasa tenaga medis (menutup `MF-OQ-013`; disahkan Yasmin selaku PIC Pajak, `FIN-DEC-301`).** (1) **Pegawai:** jasa dijumlahkan dengan gaji pada masa yang sama dan dipotong dengan tarif efektif bulanan pegawai; pada masa terakhir tahun pajak PPh setahun dihitung ulang — perilaku mesin Payroll yang sudah ada (`PRL-DEC-51`). (2) **Bukan pegawai (orang perorangan):** DPP = 50% × **jasa kotor hak penerima dari Medical Fee** (`MF-DEC-005`), **sebelum** potongan lain (kasbon, KSO, iuran, potongan utang pasien); tarif progresif Pasal 17 dibaca dari Kebijakan PPh berversi; dipotong Finance saat membayar (`FIN-DEC-300`). (3) **Penerima berbadan:** PPh 23 atas nilai jasa, tarif dari Kebijakan PPh. (4) Penerima tanpa NPWP/NIK terdaftar dikenai tarif lebih tinggi sesuai Kebijakan PPh. (5) **Angka tarif tidak ditulis di keputusan ini**; tarif dan perubahannya disimpan sebagai versi Kebijakan PPh yang disahkan (keputusan regulasi berversi Payroll), sehingga perubahan peraturan tidak membuka ulang keputusan ini. **Contoh:** dr. Budi (dokter mitra), jasa kotor Juli 2027 Rp 20.000.000 dan kasbon Rp 1.000.000 → DPP Rp 10.000.000; dengan tarif lapisan pertama 5%, PPh 21 Rp 500.000; transfer Rp 18.500.000. Klinik Mata Sejahtera (CV), jasa Rp 30.000.000 dengan tarif 2% → PPh 23 Rp 600.000. dr. Sari (pegawai), gaji Rp 15.000.000 + jasa Rp 25.000.000 → dipotong atas Rp 40.000.000 | Yasmin selaku PIC Pajak | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan PIC Pajak 3, pilihan A. Rujukan PMK 168/2023 dan ketentuan khusus dokter yang praktik di rumah sakit ditandai "perlu dicek" pada rekomendasi; disahkan sebagai ketetapan PIC Pajak |

`MF-OQ-013` — **ditutup** oleh `MF-DEC-020`, 3 Desember 2026.

### Keputusan pemblokir desain slice jalur jasa tenaga medis, 3 Desember 2026

| ID | Jenis | Keputusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `MF-DEC-021` | Decision | **Penentu "pegawai" untuk jalur bayar jasa (`MF-DEC-019`) = data HR per tanggal akhir periode jasa; pegawai tanpa profil payroll aktif ditahan.** (1) Saat periode disetujui, sistem membaca status kepegawaian dan tipe kepegawaian setiap penerima **per tanggal akhir periode**: riwayat perubahan bertanggal di HR dipakai bila ada; bila tidak ada, data HR saat ini. (2) **Pegawai** = status kepegawaian bertanda hubungan kerja aktif **dan** tipe kepegawaian bertanda berhak digaji. (3) Pegawai dengan profil payroll aktif → hasil jasa berjalur **Payroll** dan **tidak** diserahkan ke Finance. (4) Pegawai **tanpa** profil payroll aktif → hasil jasa **ditahan** dengan alasan "profil payroll belum aktif", terlihat di Medical Fee dan Payroll, tidak dikirim ke Finance; begitu profil payroll aktif, jasa itu dapat diklaim Payroll. (5) **Bukan pegawai** → diserahkan ke Finance seperti sekarang. **Contoh:** periode Oktober 2027 berakhir 31 Oktober; dr. Sari diangkat pegawai tetap 15 Oktober, profil payroll baru dibuat 10 November — jasanya ditahan sampai 10 November, lalu dapat diklaim Payroll; dr. Budi (mitra) diserahkan ke Finance | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan pemblokir 2, pilihan A. Menjabarkan `MF-DEC-019` butir (1) |

| ID | Yang perlu dikonfirmasi | Owner | Memblokir |
|---|---|---|---|
| `MF-OQ-014` | Jasa pegawai yang tertahan (`HELD`) lalu pegawainya keluar sebelum profil payroll dibuat: dibayar lewat jalur apa dan dengan perlakuan pajak apa? Lahir dari desain Revisi 3 | Yasmin (Medical Fee, PIC Pajak) | Tidak — jasa tetap tertahan dan terlihat; tidak ada pembayaran ganda |

## Amendment pass — jasa medis konsultasi poli dan visite, 10 Desember 2026

| Field | Isi |
|---|---|
| Masukan | Tabel keputusan yang dikirim pemilik di percakapan 10 Desember 2026 |
| Pemilik | Yasmin (owner Medical Fee) |
| Status implementasi | `MF-DEC-023` (jasa konsultasi poli) serta `MF-DEC-026`, `MF-DEC-028`, `MF-DEC-030` (tagihan visite, jasa visite, pilih/tautkan dokumen di layar visite) sudah ada di source; begitu juga `MF-DEC-031` (tindakan poli selesai dan ditagih saat konsultasi difinalkan). Pemilik sudah build backend dan menjalankan database update (10 Desember 2026); migration `20261210062457_ExtendMdfServiceFeeDetailSourceDomains` (constraint memuat `CONSULTATION`, `PHYSICIAN_VISIT`, `OPTICAL`) sudah diterapkan. Frontend `MF-DEC-031` (daftar tindakan di popup Simpan Konsultasi) dan nama "Modul Asal" sudah ada di source; belum diuji runtime dan layar belum dilihat. Tindakan yang dibatalkan tidak lagi dihitung (`Planned`/`Ordered` tetap dihitung). Belum ada: tabel pemetaan peran (`MF-DEC-025`, sementara semua peran visite memakai Peran Utama), aturan visite tambahan, dan daftar visite tertunda lintas pasien (baru penanda per perawatan) |

| ID | Jenis | Keputusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `MF-DEC-022` | Decision | **Konsultasi poli dan visite mendapat jasa medis. Memperluas cakupan sumber layanan `MF-DEC-015`.** (1) **Konsultasi poli:** konsultasi selesai, tagihan valid, dokter teridentifikasi, dan aturan sharing berlaku. (2) **Visite DPJP:** kejadian visite sah, ditagihkan, dan memiliki aturan sharing. (3) **Visite konsulen:** syarat sama, sesuai hak jasa konsulen dalam perjanjian. (4) **Visite dokter jaga:** syarat sama, sesuai kebijakan honor dokter jaga. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Tabel keputusan pemilik |
| `MF-DEC-023` | Decision | **Konsultasi poli cukup ditambah sebagai sumber hitungan.** Satu konsultasi hanya punya satu dokter, sehingga tidak memerlukan pemetaan peran sumber; dipakai Peran Utama. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Jawaban langsung owner |
| `MF-DEC-024` | Decision | **Visite harus membentuk tagihan lebih dulu sebelum dihitung jasanya.** Pekerjaan visite mencakup penghubung fakta klinis ke Billing dan tarif, sebelum sumber hitungan jasa. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Jawaban langsung owner |
| `MF-DEC-025` | Decision | **Tabel pemetaan peran generik (sumber layanan + peran asal → peran jasa medis) menggantikan kolom khusus operasi `MstMedicalFeeRole.OprTeamRoleMapping`.** Urutan: (1) tambah tabel baru; (2) pindahkan pemetaan operasi yang ada lewat backfill terverifikasi; (3) perbarui adapter dan kontrak API; (4) nonaktifkan kolom lama setelah kompatibilitas terbukti. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Jawaban langsung owner; mengubah cara penerapan `MF-DEC-016` |
| `MF-DEC-026` | Decision | **Satu visite sah = satu kejadian pelayanan; penagihannya ditentukan aturan tarif.** (1) Kejadian memuat dokter, pasien, tanggal/jam, dan referensi dokumentasi medis. (2) Billing menentukan boleh ditagih atau tidak menurut Aturan Layanan Dokter, kelas perawatan, jenis visite, penjamin, dan kebijakan tarif RS. (3) Visite berulang pada hari yang sama ditagih tambahan hanya bila aturan tarif mengizinkan. (4) Satu kejadian tidak boleh menghasilkan dua tagihan. (5) Membuka catatan tanpa pemeriksaan baru bukan visite; konsultasi dokter spesialis lain adalah pelayanan konsultasi tersendiri. **Contoh:** DPJP visite pagi lalu kembali sore karena pasien memburuk = dua kejadian; tagihan kedua mengikuti aturan visite tambahan. Menutup `MF-OQ-015`; mengisi keputusan agregasi tarif yang dibiarkan terbuka oleh `RWI-DEC-085`. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Jawaban owner; rujukan peraturan pada teks jawaban belum diverifikasi |
| `MF-DEC-027` | Decision | **Honor kesiagaan dan jasa pelayanan dipisah.** (1) Honor shift dokter jaga dan tunjangan on-call = HRD/Payroll menurut jadwal dan kontrak. (2) Jasa atas pelayanan aktual, termasuk honor kunjungan on-call bila perjanjian mengatur, = proses Jasa Medis menurut perjanjian dokter; dokter jaga tidak wajib memakai persentase yang sama. (3) Tunjangan kesiagaan dan jasa pelayanan boleh diterima bersamaan; yang dilarang adalah komponen dan kejadian yang sama dibayar dua kali. **Contoh:** tunjangan on-call Rp300.000 semalam tanpa panggilan = hanya tunjangan; bila dipanggil dan melayani, jasa pelayanannya dihitung terpisah. Menutup `MF-OQ-016`. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Jawaban owner; jalur bayar jasa tetap `MF-DEC-019` sampai `MF-OQ-018` dijawab |

**Fakta dari source (dibaca 10 Desember 2026, belum diuji di database).**

- Jasa konsultasi sudah ditagihkan saat konsultasi poli difinalkan (`ConsultationFinalizationService`); IGD dan rawat inap sengaja dikecualikan. Hitungan jasa medis belum membaca sumber ini.
- Visite (`CliPhysicianVisit`, peran `Dpjp`/`Consultant`/`OnCall`) hanya dicatat sebagai kejadian. `PhysicianVisitService` tidak mengirim fakta ke Billing, sehingga syarat "ditagihkan" belum dapat dipenuhi.
- `CK_MdfServiceFeeDetail_Source` hanya mengizinkan `OPERATING_ROOM`, `PROCEDURE`, `LABORATORY`, `ADHOC`, `ADHOC_CATALOG`. Sumber baru memerlukan migration.

| ID | Yang perlu diputuskan | Owner | Memblokir |
|---|---|---|---|
| ~~`MF-OQ-015`~~ | Cara visite ditagih — **ditutup** `MF-DEC-026` | Yasmin | — |
| ~~`MF-OQ-016`~~ | Kebijakan honor dokter jaga — **ditutup** `MF-DEC-027` | Yasmin | — |
| ~~`MF-OQ-017`~~ | Dokumentasi sebagai syarat tagih visite — **ditutup** `MF-DEC-028` | Yasmin | — |
| ~~`MF-OQ-018`~~ | Jalur bayar jasa dan honor kesiagaan — **ditutup** `MF-DEC-029` | Yasmin | — |

| ID | Jenis | Keputusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `MF-DEC-028` | Decision | **Visite dicatat dulu, ditagih setelah dokumentasi tertaut.** Visite tetap tercatat walau catatannya belum ditulis (`INV-DOK-07` tidak berubah). Baris tagihan baru terbit setelah salah satu tautan dokumen terisi. Visite yang belum tertaut tampil sebagai daftar tertunda. **Contoh:** visite pukul 07.00 tanpa catatan belum menambah tagihan; setelah catatan ditautkan pukul 09.00, tagihannya terbit dengan tanggal pelayanan pukul 07.00. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Persetujuan atas saran `MF-OQ-017` |
| `MF-DEC-029` | Decision | **`MF-DEC-019` tetap berlaku untuk jasa pelayanan:** dokter pegawai lewat Payroll, bukan pegawai lewat Finance. Honor kesiagaan dokter bukan pegawai dibayar lewat Finance. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Persetujuan atas saran `MF-OQ-018` |
| `MF-DEC-030` | Decision | **Tarif visite diambil dari Aturan Layanan Dokter jenis "Visite"; visite kedua tidak ditagih otomatis.** (1) Aturan itu menunjuk tarif visite, atau tindakan visite yang tarifnya per kelas. (2) Satu dokter, satu perawatan, satu tanggal (WIB) = paling banyak satu tagihan otomatis. **Contoh:** DPJP visite pagi dan sore pada 10 Desember = dua kejadian klinis, satu tagihan visite; visite 11 Desember menjadi tagihan baru. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Persetujuan atas usulan desain tagihan visite; menjabarkan `MF-DEC-026` butir (3) selama aturan visite tambahan belum ada |
| `MF-DEC-031` | Decision | **Tindakan yang dipilih dokter di poli ditandai selesai dan ditagih saat konsultasinya difinalkan.** Tidak ada langkah tambahan bagi dokter atau kasir. Tindakan yang tidak jadi dikerjakan harus dihapus dari konsultasi sebelum difinalkan. **Contoh:** dr. Budi memilih nebulisasi lalu menekan selesai konsultasi; nebulisasi berstatus selesai dan masuk tagihan pasien bersama jasa konsultasi. | Yasmin | `approved` | Yasmin, 10 Desember 2026 | Persetujuan atas usulan perubahan backend |

**Catatan penerapan `MF-DEC-030` (10 Desember 2026).** Dokter yang belum punya aturan "Visite" aktif tidak diterbitkan tagihan, supaya tagihan rawat inap tidak tertahan sebelum master diisi. Visite yang sudah tertaut sebelum aturannya ada tidak ditagihkan mundur sendiri; bila harus ditagih, visitenya dibatalkan lalu dicatat ulang.

**Catatan penerapan `MF-DEC-031` (10 Desember 2026).** Batas berikut dipilih saat implementasi agar tidak menagih pelayanan yang belum tentu terjadi, dan dapat dikoreksi pemilik. Yang diselesaikan otomatis hanya tindakan pilihan dokter berstatus `Planned` pada kunjungan rawat jalan. Tidak termasuk: IGD, rawat inap, MCU, telemedisin, tindakan operasi, tindakan paket, tindakan terjadwal untuk nanti, dan tindakan yang masih menunggu persetujuan. Tidak berlaku mundur untuk konsultasi yang sudah selesai sebelum perubahan ini.

**Fakta tambahan untuk desain (dibaca 10 Desember 2026).** `MstDoctorServiceRule` belum punya dimensi jenis visite, penjamin, atau aturan visite tambahan. `MdfSharingRule` hanya persentase; honor nominal per panggilan belum didukung. Kode Payroll tidak membaca jadwal on-call (`TrxOnCallAssignment`).
