# API Contract — Modul Laboratorium

| Field | Value |
|---|---|
| Contract version | `LAB-API-v1` |
| Revision | **`55` — `approved`** 2026-12-16, bagian 50 (koreksi ganti nilai sesudah rilis `S6-1`). Sebelumnya: **`54` — `approved`** 2026-12-14, bagian 49 (pilihan penerima setelan batas waktu kritis, `LAB-DEC-339`). Sebelumnya: **`53` — `approved`** 2026-12-10, bagian 48 (nilai kritis dan pelaporannya `S5`). Sebelumnya: **`52` — `approved`** 2026-12-10, bagian 47 (validasi dan rilis Patologi Anatomi `S4e`). Sebelumnya: **`51` — `approved`** 2026-11-27, bagian 46 (penyerahan hasil kepada pasien `S17-1`). Sebelumnya: **`50` — `approved`** 2026-11-25, bagian 45 (penjadwalan ulang `S20-1`). Sebelumnya: **`49` — `approved`** 2026-10-20, bagian 44 (Laporan Pembatalan dan Statistik Pesanan `S16b-1`/`S16b-2`; `VAL-155` pada batal pemeriksaan/wadah). Sebelumnya: **`48` — `approved`** 2026-10-14, bagian 43 (kartu informasi halaman hasil v1: delapan ruas baca aditif di `LabOrderDetailResponse` dan `resultEnteredByName` di `LabExaminationResultFormResponse`; nol endpoint/izin/migration; persetujuan susulan atas kode 2026-10-13) — disetujui Yoga Aji Pratama lewat `LAB-REQ-025`. Sebelumnya: **`47` — `approved`** 2026-10-09, bagian 42 (kolom tabel v1 pada daftar pantau: delapan ruas baca aditif di `LabMonitoringItemResponse`; nol endpoint/izin/migration) — disetujui Yoga Aji Pratama lewat `LAB-REQ-024`. Sebelumnya: **`46` — `approved`** 2026-10-09, bagian 41 (rencana ulang sesudah wadah dibatalkan; pendahulu tanpa penanda membaca permintaan) — disetujui Yoga Aji Pratama lewat `LAB-REQ-023`. Sebelumnya: **`45` — `approved`** 2026-10-09, bagian 40 (CITO dari pemesanan sampai ke pemeriksaan: perilaku `urgency` saat rencana wadah dan ambil ulang, perbaikan data lama; nol endpoint/ruas baru) — disetujui Yoga Aji Pratama lewat `LAB-REQ-022`. Sebelumnya: **`44` — `approved`** 2026-10-08, bagian 39 (data ringkasan Beranda Lab, BR-140: tiga endpoint baca baru `dashboard/today`, `dashboard/yearly`, `dashboard/recent-orders`) — disetujui Yoga Aji Pratama lewat `LAB-REQ-021`. Sebelumnya: **`43` — `approved`** 2026-10-08, bagian 38 (lingkup kunci Lunas: nilai `paymentStatus` `Deferred`, `start-process` lolos bagi rawat inap/IGD) — disetujui Yoga Aji Pratama lewat `LAB-REQ-020`. Sebelumnya: **`42` — `approved`** 2026-10-08, bagian 37 (alur Lab dari kiosk sampai hasil mengikuti FE v1, BR-141) — dua endpoint baca baru, enam ruas respons, dua `409` `start-process` — disetujui Yoga Aji Pratama lewat `LAB-REQ-019`. Sebelumnya: **`41` — `approved`** 2026-10-07, bagian 36 (daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian pesanan, BR-139) — satu endpoint baca baru dan satu perbaikan kesesuaian `r13`, disetujui Yoga Aji Pratama. Sebelumnya: **`40` — `approved`** 2026-10-07, bagian 35 (Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1, BR-138) — dua perubahan perilaku dan satu perubahan hak akses, disetujui Yoga Aji Pratama. Sebelumnya: **`39` — `approved`** 2026-10-06, bagian 34 (Spesifik Specimen pada respons specimen, `LAB-DEC-167`) — aditif pada respons dan satu perubahan perilaku penggantian, disetujui Yoga Aji Pratama. Sebelumnya: **`38` — `approved`** 2026-10-01, bagian 33 (identitas pasien pada rincian order, `LAB-DEC-166`) — aditif, disetujui Yoga Aji Pratama. Sebelumnya: **`37` — `approved`** 2026-09-28, bagian 32 (`S16a` tiga laporan operasional) — disetujui Yoga Aji Pratama beserta kedelapan butir `02-backend-architecture.md` 23.10. Sebelumnya: **`36` — `approved`** 2026-09-25, bagian 31 (penjaga penyelesaian order, `LAB-DEC-154`) — disetujui Yoga Aji Pratama beserta keempat butir `02-backend-architecture.md` 22.7. Sebelumnya: **`35` — `approved`** 2026-09-25, bagian 30 (`S4d-1` validasi dan rilis Mikrobiologi) — disetujui Yoga Aji Pratama beserta kelima butir `02-backend-architecture.md` 21.10, **termasuk perubahan bunyi `VAL-126`**. Sebelumnya: **`34` — `approved`** 2026-09-25, bagian 29 (`S4` validasi dan rilis Patologi Klinik) — disetujui Yoga Aji Pratama beserta kesepuluh butir `02-backend-architecture.md` 20.10. Terakhir `approved`: `33` — **`approved`** 2026-09-24, bagian 28. *Baris ini sempat tertinggal di `r25` sejak `r26`; dirapikan 2026-09-24* |
| `r55` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-16** — (*"saya setujui lanjutkan"*) atas kelima kontrak `S6-1`, keenam belas butir `02-backend-architecture.md` 38.10, dan butir `F24-1`..`F24-11`; migration **belum** diizinkan (izin tersendiri saat eksekusi) |
| `r54` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-14** — *"Endpoint pilihan Lab (Recommended)"* — endpoint pilihan penerima setelan batas waktu kritis milik Laboratorium (`LAB-DEC-339`, bagian 49) |
| `r51` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-11-27** — *"Setujui semua (Recommended)"* atas pertanyaan persetujuan sesudah *"lanjutkan"* — keempat kontrak `S17-1`, kedua belas butir `02-backend-architecture.md` 34.10, dan butir frontend F-1 (a)/F-2 (a) |
| `r50` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-11-25** — *"setuju semua sesuai rekomendasi, lanjut plan-module-delivery"* — atas keempat kontrak `S20-1` dan keenam butir `02-backend-architecture.md` 33.10 |
| `r49` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-20** — *"Setuju keenam butir (Direkomendasikan)"* — pilihan pemilik modul pada sesi 2026-10-20 atas keempat kontrak dan keenam butir `02-backend-architecture.md` 32.10 |
| `r48` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-14** — *"saya setuju buatkan surat permintaan persetujuannya dan bagian kontraknya"* atas `LAB-REQ-025`, keempat butir |
| `r47` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-09** — *"Ya, tambahkan semua"* atas `LAB-REQ-024`, ketiga butir |
| `r46` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-09** — *"setuju kelima butir"* atas `LAB-REQ-023`, kelima butir |
| `r45` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-09** — *"setuju keenam butir"* atas `LAB-REQ-022`, keenam butir |
| `r44` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-08** — *"Setuju 11 butir"* atas `LAB-REQ-021`, kesebelas butir |
| `r43` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-08** — *"setuju keenam butir"* atas `LAB-REQ-020`, keenam butir |
| `r42` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-08** — *"Setuju ketujuh butir"* atas `LAB-REQ-019`, ketujuh butir |
| `r41` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-07** — *"Setuju kelima butir"* atas `LAB-REQ-017`, kelima butir |
| `r40` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-07** — *"saya setujui kelima butir di atas, lanjutkan"* atas `LAB-REQ-016`, kelima butir |
| `r39` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-06** — *"yaaa saya setujui"* atas `LAB-REQ-015`, pilihan A ketiga butir |
| `r38` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-10-01** — *"Informasi pasien … tambahkan di backend"* |
| `r36` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-25** — termasuk bunyi pesan `409` yang disesuaikan dan `400` → `409` bagi order bukan `InProcess` |
| `r35` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-25** — termasuk perubahan bunyi `VAL-126` (`LAB-VAL-v1` `r13`) |
| `r33` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-24** — termasuk pencabutan tiga route Mikrobiologi |
| `r25` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-18** |
| Isi amandemen `r25` | **`approved` — 2026-09-18.** Laporan Patologi Anatomi **per pesanan** (`S4c` sesudah dirancang ulang), menurunkan `LAB-DEC-085`..`LAB-DEC-088` dan `LAB-DEC-091`..`LAB-DEC-094` beserta `LAB-DA-001` rev 7. Enam endpoint laporan/konteks klinis dan empat data induk. **Menggantikan bagian 19.3** yang ditandai `superseded` — jalur `/lab-examinations/{id}/result/pathology` salah alamat karena laporan PA melekat pada **pesanan**, bukan pemeriksaan. **Aditif terhadap yang berjalan**: bagian 19.3 nol pernah dibangun, sehingga penggantiannya nol memutus pemakai. Bagian 19.2 Mikrobiologi dan 19.4 data induk Mikrobiologi **tidak tersentuh**. Disetujui bersama `LAB-VAL-v1` `r8` dan `LAB-PERM-v1` rev 7 pada hari yang sama. Lihat bagian 20 |
| `r24` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-18** |
| Isi amandemen `r24` | **`approved` — 2026-09-18.** Pengisian hasil Mikrobiologi dan Patologi Anatomi (`S4b`, `S4c`), menurunkan `LAB-DEC-027`, `LAB-DEC-080`, `LAB-DEC-081`, dan `LAB-DEC-084`. Empat jalur hasil dan delapan jalur data induk. **Aditif** — nol endpoint yang sudah ada berubah, nol ruas bergeser. Disetujui bersama `LAB-VAL-v1` `r7` dan `LAB-PERM-v1` rev 6 pada hari yang sama |
| `r19` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-17 |
| Isi amandemen `r19` | **`approved` — 2026-09-17.** Satu ruas `gender` pada `LabMonitoringItemResponse`, menutup `REC3-NEW-010`. **Mengoreksi catatan lama yang menyebutnya "kewenangan UI, tidak menyentuh kontrak backend"** — DTO itu ternyata **nol** membawa gender, sehingga ikonnya mustahil dibangun dari sisi layar saja. Aditif; nol endpoint, nol permission, nol migration. **Artifact hanya menyebut dua warna dan diam soal dua nilai enum lainnya beserta `null`;** kediaman itu tidak ditebak melainkan diputuskan pemilik modul — ikon netral abu-abu dengan **label yang tetap membedakan** "tidak diketahui" dari "tidak diinformasikan". Lihat bagian 14 |
| `r18` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-17 |
| Isi amandemen `r18` | **`approved` — 2026-09-17.** Dua ruas opsional pada `LabMonitoringQuery`, menurunkan `BR-50` butir 1: `identityNumber` (penyaring **NIK**, menutup `REC3-NEW-003`) dan `dateCategory` (**Kategori Periode**, menutup `REC3-NEW-002` **sebagian**). Aditif seluruhnya — nol endpoint, ruas respons, permission, dan migration. **Nilai `ExaminationDate` sengaja TIDAK dicantumkan** pada enumnya: `LabExamination` nol punya kolom waktu pemeriksaan, dan mencantumkannya berarti mendirikan pilihan yang tidak menuju ke mana-mana — pola yang sudah enam kali menimpa modul ini. **Dua keputusan pemilik diambil 2026-09-17:** bentuk penyaring memakai **dua ruas terpisah beserta pilihan di layar** (13.2.1 pilihan A), dan Kategori Periode berjalan **dua pilihan sekarang** tanpa menampilkan yang ketiga. Lihat bagian 13 |
| `r16` / `r17` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-17 |
| Isi amandemen `r17` | **`approved` — 2026-09-17.** Satu endpoint baca baru `GET /lab-specimens`: daftar penerimaan **lintas pesanan**, disaring rentang **waktu kedatangan sebenarnya**. Menutup celah yang menahan `FE-LAB-12` — nol endpoint mengembalikan daftar wadah lintas pesanan; yang ada hanya rekap tanpa baris dan daftar per satu pesanan. Aditif, nol migration, nol permission baru. **Satu peringatan dibawa serta:** rentangnya wajib disaring pada `PhysicallyReceivedAt ?? CreateDateTime`, karena bila keliru seluruh guna kolom itu hilang tanpa satu pun kesalahan yang terlihat. Lihat bagian 12 |
| Isi amandemen `r16` | **`approved` — 2026-09-17. Memuat DUA hal dari dua tempat berbeda.** Pertama, ruas `orderNumber` pada `LabOrderListResponse` dan `LabMonitoringItemResponse` — kolomnya berdiri lewat `BE-LAB-36` tetapi nol DTO mengembalikannya. Kedua, ruas `collectedAt` opsional pada `PlanLabSpecimenRequest`, menurunkan **`LAB-CONFLICT-006` pilihan A yang sudah diputuskan 2026-09-16** tetapi amandemennya tidak pernah ditulis; laporan `BE-LAB-22` §6 menyebut sasaran "`r10`" yang ditulis ketika kontrak masih `r7`. Membukanya membuat `VAL-59` dan `AC-66` dapat ditegakkan penuh. Aditif seluruhnya, nol migration, nol permission baru. Lihat bagian 11 |
| `r15` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-16 |
| Isi amandemen `r15` | **`approved` — 2026-09-16.** Satu ruas `orderedProcedures` pada `LabOrderDetailResponse`, berisi pemeriksaan yang benar-benar dipesan. Menutup celah yang menahan `FE-LAB-17`: `LabOrderedProcedure` berdiri sejak `BE-LAB-26` dan terisi sejak `BE-LAB-27`, tetapi **nol DTO dan nol endpoint mengembalikannya**, sedangkan `LabOrder.ProcedureId` hanyalah penunjuk **wakil**. Aditif, nol migration, nol permission baru. Lihat bagian 10 |
| `r14` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-16 |
| Isi amandemen `r14` | **`approved` — 2026-09-16. Koreksi atas `r13`, bukan kebutuhan baru.** Tiga ruas tampil ditambahkan pada `LabMonitoringItemResponse`: `confirmedAt`, `confirmedByName`, dan `examinerDoctorName`. `r13` menyebut `LabOrderListResponse`, padahal ketiga menu pemeriksaan membaca grup `Lab Monitoring` — dan `GET /lab-orders/by-discipline/{discipline}` yang menerima ruas `r13` nol dipakai frontend. Nol penunjuk dikirim: daftar pantau adalah layar baca. Aditif, nol migration, nol permission baru. Lihat bagian 9 |
| Status | `approved` — `r3`..`r6` dikunci sebelumnya; **amandemen `r7`, `r8`, dan `r9` disetujui pemilik modul 2026-09-14**; **amandemen `r10` disetujui pemilik modul 2026-09-15**; **amandemen `r11` (pencabutan satu ruas) disetujui pemilik modul 2026-09-15**; **amandemen `r12` disetujui pemilik modul 2026-09-15**; **amandemen `r13` disetujui pemilik modul 2026-09-16** |
| `r13` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-16 |
| Isi amandemen `r13` | **`approved` — 2026-09-16.** Lima ruas respons konfirmasi ditambahkan: `confirmedAt`, `confirmedByName`, dan `examinerDoctorName` pada `LabOrderListResponse`; `confirmedByUserId` dan `examinerDoctorId` pada `LabOrderDetailResponse`. **Seluruhnya aditif** — nol endpoint, ruas, nilai enum, permission, dan migration yang berubah. Menutup celah yang ditemukan `BE-LAB-31`: nilai konfirmasi sudah tersimpan sejak `BE-LAB-30` tetapi tidak punya jalan keluar, sehingga `FE-LAB-15` dan `FE-LAB-17` tertahan dan `AC-94`/`AC-95` hanya terpenuhi sebagian. Lihat bagian 8 |
| `r11` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-15 |
| Isi amandemen `r12` | **`approved` — 2026-09-15.** Satu endpoint baru `POST /lab-orders/{id}/confirm` menurunkan `LAB-DEC-061`, dan `PUT /lab-orders/{id}/cancel` diperketat menurunkan `LAB-DEC-063`: `cancelReason` menjadi **wajib** dan pembatalan hanya sah pada `Requested`/`Confirmed`. **Ini perubahan breaking pada endpoint yang sudah dipakai** — lihat bagian 7. Nol permission baru. Status pembayaran `LAB-DEC-062` sengaja tidak dikontrakkan di sini: endpointnya milik Billing dan tertahan `LAB-COORD-010` |
| Isi amandemen `r11` | **`approved` — 2026-09-15. Ruas `clinicalNote` pada `POST /lab-orders/by-examinations` dicabut sebelum sempat dibangun.** `BE-LAB-27` menemukan `LabOrder` **tidak memiliki kolom catatan**, sedangkan cakupan task itu nol migration — sehingga ruas yang diterima kontrak tidak punya tempat disimpan. Menerima lalu membuangnya diam-diam ditolak: pemanggil akan mengira catatannya tersimpan dan baru tahu tidak ketika seseorang mencarinya. **Ini selisih pada kontrak yang ditulis sesi perancangan `r10` sendiri**, bukan temuan pada pekerjaan orang lain. Pemilik modul memilih mencabut, bukan menambah kolom, atas dasar **tidak ada peminta**: `FE-LAB-14` — satu-satunya layar yang memanggil endpoint ini — tidak menyebut catatan klinis sama sekali dan tidak memuat kotak isian untuknya. **Nol dampak kode**: penelusuran `ClinicalNote` di seluruh modul Laboratorium menemukan nol kemunculan, sehingga pencabutan ini menghapus janji, bukan perilaku. Bila catatan klinis kelak benar dibutuhkan, ia masuk sebagai task tersendiri berisi satu kolom beserta migration-nya, dengan peminta yang jelas |
| `r10` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-15 |
| `r7` / `r8` / `r9` approved_by / approved_at | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-14 |
| Isi amandemen `r10` | **`approved` — 2026-09-15.** Satu endpoint baru pada grup `Lab Order`: `POST /lab-orders/by-examinations`, yang menerima daftar pemeriksaan lalu membentuk **satu pesanan per disiplin**. **Aditif** — `POST /lab-orders` yang sudah ada tidak berubah bentuk, ruas, maupun perilakunya. Menurunkan `LAB-DEC-055`, `LAB-DEC-056`, dan `LAB-DEC-057`. Sambungan kiosk **dibuka penuh** oleh `LAB-REQ-006` pada 2026-09-15; endpoint pembacaan sesi kiosk milik `registration-management` dan dikontrakkan di sisi modul itu, bukan di sini |
| Isi amandemen `r9` | **Ruas `Quantity` pada `POST /lab-examinations` dicabut sebelum sempat dibangun.** `BE-LAB-23` menemukan index unik `(SpecimenId, ProcedureId)` — dipasang atas dasar `BR-20` dan `AC-35` pada 2026-09-01 — membuat `Quantity` > 1 untuk jenis pemeriksaan yang sama pada wadah yang sama mustahil. Akibatnya `POST /lab-examinations` **tidak berubah sama sekali** dari `r6` ke `r9`. Ditutup `LAB-DEC-050` |
| Isi amandemen `r8` | Dua endpoint baca ditambahkan pada grup `Lab Specimen Type`: `GET /filters/metadata` dan `GET /summary`. **Aditif** — tidak satu pun endpoint, ruas, atau nilai enum yang berubah, berganti nama, atau hilang. Keduanya adalah permukaan baseline yang diwajibkan `rules/backend/master-data-endpoint-standard.md` dan sudah menjadi pola nyata pada grup master data Laboratorium lain; ketiadaannya pada `r7` adalah kelalaian penulisan kontrak, bukan keputusan. Ditemukan dan ditutup saat `BE-LAB-20` dikerjakan. Jumlah endpoint grup naik dari **7 menjadi 9** |
| Isi amandemen `r7` | Satu grup baru `Lab Specimen Type` berisi tujuh endpoint, ditambah perluasan aditif pada `POST /lab-specimens/by-order/{labOrderId}` (lima ruas jenis, volume, dan waktu penerimaan fisik) dan `POST /lab-examinations` (ruas `Quantity` yang memperbanyak baris). **Tidak satu pun endpoint, ruas, atau nilai enum `r3`..`r6` berubah, berganti nama, atau hilang.** Endpoint pengusulan instansi perujuk dan pembacaan metode pembayaran **sengaja tidak dicantumkan** karena milik modul lain dan masih menunggu `LAB-REQ-005`. Menurunkan `LAB-DEC-038`, `LAB-DEC-040`, `LAB-DEC-041`, `LAB-DEC-042` |
| Isi amandemen `r4` | Sepuluh endpoint baca ditambahkan: `GET /filters/metadata` dan `GET /summary` pada kelima grup Laboratorium yang sudah punya controller. Seluruhnya **aditif** — tidak satu pun endpoint, ruas, atau nilai enum `r3` yang berubah, berganti nama, atau hilang. Dikerjakan `BE-LAB-17` |
| Isi amandemen `r5` | `GET /lab-orders` memperoleh penyaring, pengurutan, dan pagination di sisi server lewat `LabOrderPagedQuery`. **Ini satu-satunya perubahan breaking**: bentuk responsnya berubah dari `ApiResponse<List<LabOrderListResponse>>` menjadi `ApiResponse<PagedResult<LabOrderListResponse>>`. Dampak konsumen dinilai — lihat catatan di bawah. Dikerjakan `BE-LAB-18` |
| Isi amandemen `r6` | Satu endpoint baca ditambahkan: `GET /lab-rejection-reasons/{id}`. **Aditif** — tidak satu pun endpoint, ruas, atau nilai enum yang berubah, berganti nama, atau hilang. Grup ini semula satu-satunya grup Laboratorium tanpa jalur detail, sehingga formulir ubah `FE-LAB-03` memuat barisnya dari halaman daftar yang sedang terbuka dan diam-diam gagal pada tautan langsung maupun muat ulang. Jumlah endpoint grup naik dari **7 menjadi 8**, dan penjaga `ControllerPengelolaan_MemakaiBaseRouteYangDikunciKontrak` disesuaikan bersamaan |

| Batas penguncian | **Terkunci penuh sejak 2026-09-02.** `LAB-OPEN-021` dijawab: penamaan memakai prefix `Lab`, sehingga tidak ada lagi bagian yang dikecualikan |
| Owner | Yoga Aji Pratama (`yogaaji452@gmail.com`) |
| `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-02 |
| Input revision | Decisions rev 20; `LAB-DA-001` rev 4 |
| Input hash | `sha256:6504b18a327b9966526bd1df8f3cb878d7f6d6519dacc1f7df16b1066729ae82` atas `00-interview-decisions.md`, dihitung 2026-09-02 |
| Dampak kompatibilitas | **Breaking** pada endpoint sampel — lihat bagian 3 |
| Backend SHA | `c87d9c0` |

Seluruh endpoint memerlukan login (`[Authorize]`). Pembungkus respons memakai
`ApiResponse<T>.Ok(data, pesan)` dan `ApiResponse<T>.Fail(kode, pesan)`.

Endpoint yang belum ada di kode ditandai **`Rencana (belum tersedia)`**. Per 2026-09-08 tidak
ada satu pun endpoint yang menyandangnya — lihat koreksi di bawah.

> **Koreksi status, 2026-09-08 — bukan amandemen.** Enam belas baris masih tertulis
> `Rencana (belum tersedia)` padahal endpointnya sudah ada sejak `BE-LAB-04`, `BE-LAB-05`, dan
> `BE-LAB-06` selesai pada 2026-09-02 dan 2026-09-03. Selisih ini dicatat `FE-LAB-02` pada
> 2026-09-04 dan tidak pernah ditindaklanjuti, sehingga dokumen kontrak menyatakan sebagian
> modulnya belum dibangun padahal sudah.
>
> **Yang berubah hanya kolom status.** Tidak ada endpoint yang ditambah, dihapus, diubah
> route, verb, hak akses, maupun bentuk permintaan dan jawabannya. `LAB-API-v1` tetap
> revision `5` dan tetap terkunci; koreksi ini membuat dokumen menyebutkan keadaan yang
> sebenarnya, bukan mengubah kesepakatannya.
>
> **Bukti**, dibaca langsung dari controller pada tanggal koreksi:
>
> | Grup | Baris dikoreksi | Endpoint yang terbukti ada |
> |---|---:|---|
> | Lab Value Bound | 6 | `GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `PUT /{id}/deactivate`, `GET /{id}/history` |
> | Lab Critical Bound Approval | 5 | `GET /`, `POST /`, `POST /{requestId}/approve`, `POST /{requestId}/reject`, `POST /{requestId}/withdraw` |
> | Lab Rejection Reason | 5 | `GET /`, `POST /`, `PUT /{id}`, `PUT /{id}/activation`, `PUT /{id}/system-flags` |
>
> Ketiga grup itu **tidak** memperoleh endpoint baru lewat koreksi ini. Khususnya Lab
> Rejection Reason tetap tanpa `GET /{id}`: penambahannya adalah amandemen kontrak yang
> belum disetujui, dan uji `ControllerPengelolaan_MemakaiBaseRouteYangDikunciKontrak`
> menegakkannya dengan mengunci jumlah endpoint grup itu pada tujuh.

> **Penilaian dampak amandemen `r5`.** Satu-satunya konsumen `GET /lab-orders` yang ditemukan
> adalah modul IGD pada
> `src/lib/state/slice/health-services/emergency-installation-management/emergency-assessment-slice.jsx`.
> Pembungkusnya memakai `unwrapItems`, yang sudah menangani **kedua** bentuk — larik langsung
> maupun objek ber-`items` — sehingga perubahan bentuk ini **tidak memutusnya**.
>
> Yang berubah bagi IGD adalah perilaku, bukan bentuk: sebelumnya ia menerima seluruh isi
> tabel lalu menyaringnya sendiri di browser; kini ia menerima halaman pertama saja. Selama
> ia belum mengirim `?encounterId=`, pesanan pasien yang berada di luar halaman pertama tidak
> akan tampil. **Perbaikannya satu baris di sisi IGD** dan justru menutup keterbatasan yang
> sudah mereka catat sendiri sebagai `IGD-DEC-105`. Laboratorium tidak mengubah source
> frontend; temuan ini dilaporkan sebagaimana diwajibkan `AGENTS.md`.

---

## 1. Kontrak As-Is — yang benar-benar ada pada `c87d9c0`

### Health Services / Laboratory Management / Lab Order

Base URL: `api/v1/health-services/laboratory-management/lab-orders`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar pesanan lab — **tanpa satu pun parameter**, mengembalikan seluruh isi tabel | `LabOrder : Read` | — | `ApiResponse<List<LabOrderListResponse>>` | Tersedia pada `c87d9c0`; **digantikan `r5`** |
| `GET` | `/{id}` | Detail satu pesanan | `LabOrder : Read` | — | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `POST` | `/` | Membuat pesanan lab | `LabOrder : Create` | `CreateLabOrderRequest` | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `PUT` | `/{id}/start-process` | Menandai pesanan mulai dikerjakan | `LabOrder : Process` | — | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `PUT` | `/{id}/complete` | Menandai pesanan selesai | `LabOrder : Process` | — | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `PUT` | `/{id}/hold` | Menahan pesanan | `LabOrder : Hold` | `HoldLabRequest` | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `PUT` | `/{id}/resume` | Melanjutkan pesanan | `LabOrder : Hold` | `ResumeLabRequest` | `ApiResponse<LabOrderDetailResponse>` | Tersedia |
| `PUT` | `/{id}/cancel` | Membatalkan pesanan | `LabOrder : Update` | — | `ApiResponse<LabOrderDetailResponse>` | Tersedia |

### Health Services / Laboratory Management / Lab Specimen

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/rejection-reasons` | Daftar alasan penolakan | `LabSpecimen : Read` | — | `ApiResponse<List<LabRejectionReasonResponse>>` | Tersedia |
| `GET` | `/by-order/{labOrderId}` | Daftar sampel satu pesanan | `LabSpecimen : Read` | — | `ApiResponse<List<LabSpecimenResponse>>` | Tersedia |
| `GET` | `/by-order/{labOrderId}/history` | Riwayat perpindahan status | `LabSpecimen : Read` | — | `ApiResponse<List<LabTransitionHistoryResponse>>` | Tersedia |
| `POST` | `/by-order/{labOrderId}` | Menambah sampel | `LabSpecimen : Plan` | `PlanLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/collect` | Mencatat pengambilan | `LabSpecimen : Collect` | `CollectLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/receive` | Mencatat tiba di lab | `LabSpecimen : Receive` | `ReceiveLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/accept` | Menyatakan layak | `LabSpecimen : Accept` | `AcceptLabSpecimenRequest` | `ApiResponse<LabBillingHandoffResponse>` | Tersedia |
| `POST` | `/{id}/reject` | Menolak sampel | `LabSpecimen : Accept` | `RejectLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/request-recollection` | Meminta ambil ulang | `LabSpecimen : Accept` | `RequestLabRecollectionRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/hold` | Menahan sampel | `LabSpecimen : Hold` | `HoldLabRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/resume` | Melanjutkan sampel | `LabSpecimen : Hold` | `ResumeLabRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |
| `POST` | `/{id}/cancel` | Membatalkan sampel | `LabSpecimen : Update` | `CancelLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` | Tersedia |

**Batas kontrak as-is.** Pada `c87d9c0`, `PlanLabSpecimenRequest` membawa satu `ProcedureId`,
sehingga satu sampel sama dengan satu pemeriksaan. Ini yang diubah oleh `LAB-DEC-024`.

---

## 2. Kontrak To-Be — target yang disetujui pemilik modul

### Health Services / Laboratory Management / Lab Order

Base URL: `api/v1/health-services/laboratory-management/lab-orders`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar pesanan dengan penyaring, pengurutan, dan pagination di sisi server | `LabOrder : Read` | `LabOrderPagedQuery` | `ApiResponse<PagedResult<LabOrderListResponse>>` | **Tersedia** — `r5`, `BE-LAB-18`. **Breaking**: bentuk respons berubah dari `List<T>` menjadi `PagedResult<T>` |
| `GET` | `/filters/metadata` | Pilihan penyaring, urutan, dan ukuran halaman untuk layar daftar pesanan | `LabOrder : Read` | — | `ApiResponse<LabOrderFilterMetadataResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/summary` | Rekap pesanan pada satu rentang waktu, per status dan per disiplin | `LabOrder : Read` | `startDate`, `endDate` | `ApiResponse<LabOrderSummaryResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/by-discipline/{discipline}` | Daftar pesanan per disiplin: Patologi Klinik, Patologi Anatomi, atau Mikrobiologi | `LabOrder : Read` | `LabOrderPagedQuery` | `ApiResponse<PagedResult<LabOrderListResponse>>` | **Tersedia** — `BE-LAB-15` |
| `POST` | `/by-examinations` | Membuat pesanan dari **daftar pemeriksaan sekaligus**, terpecah otomatis menjadi satu pesanan per disiplin | `LabOrder : Create` | `CreateLabOrderByExaminationsRequest` | `ApiResponse<List<LabOrderDetailResponse>>` | `Rencana (belum tersedia)` — **`r10` `approved`** |

#### Perluasan `r10` — `POST /by-examinations`

**Permintaan — `CreateLabOrderByExaminationsRequest`:**

| Ruas | Tipe | Wajib | Catatan |
|---|---|:---:|---|
| `encounterId` | `guid` | ya | Kunjungan yang sudah ada, dari mana pun asalnya. **Laboratorium tidak membentuk kunjungan** (`AC-45`) |
| `inpEpisodeId` | `guid?` | tidak | Diteruskan apa adanya ke setiap pesanan, mengikuti `CreateLabOrderRequest` |
| `examinations` | `guid[]` | ya | Daftar `MstProcedure`. Sekurang-kurangnya satu (`VAL-64`), tidak boleh kembar (`VAL-65`) |
| `citoExaminations` | `guid[]` | tidak | Bagian dari `examinations` yang ditandai cito. Penanda cito melekat pada pemeriksaan sejak `LAB-DEC-026` |

**Respons.** Satu `LabOrderDetailResponse` **per disiplin**, terurut: Patologi Klinik, Patologi
Anatomi, Mikrobiologi, lalu kelompok tanpa disiplin. DTO-nya **dipakai ulang apa adanya**, tidak
dibuat varian baru.

**Perilaku yang dikunci:**

| Hal | Ketentuan |
|---|---|
| Pemecahan | Satu pesanan per nilai `MstProcedure.LabDiscipline`. Pemeriksaan yang belum digolongkan berkumpul menjadi **satu** pesanan ber-`discipline` `null` (`AC-85`, `AC-87`) |
| Transaksi | **Seluruhnya satu transaksi.** Satu pemeriksaan ditolak berarti nol pesanan terbentuk |
| `procedureId` pada tiap pesanan | Diisi pemeriksaan **pertama** kelompoknya sebagai penunjuk wakil, supaya pembaca lama tetap memperoleh nilai yang masuk akal |
| Endpoint lama | `POST /lab-orders` **tidak berubah sama sekali** — bentuk, ruas, maupun perilakunya (`AC-88`) |

> **Endpoint pembacaan sesi kiosk tidak ada di sini karena bukan milik Laboratorium.** Bentuknya
> ditetapkan pemilik `registration-management` di bawah wewenang `LAB-REQ-006`, bukan oleh blueprint ini. Kewenangan Registrasi
> membentuk serta menutup kunjungan tetap utuh (`AC-45`).
> Endpoint di atas menerima `encounterId` yang sudah jadi, sehingga pembukaan kedua penahan itu
> **tidak mengubah satu baris pun** pada kontraknya.

Delapan endpoint pesanan yang sudah ada tetap berlaku apa adanya. `LabOrderDetailResponse`
bertambah satu ruas: `discipline` (`LAB-DEC-025`).

> **Penanda cito pindah.** Pada revision 1 kontrak ini, penandaan cito berada di
> `PUT /lab-orders/{id}/urgency`. `LAB-DEC-026` memindahkannya ke tingkat pemeriksaan, sehingga
> endpoint itu **dibatalkan** dan digantikan `PUT /lab-examinations/{id}/urgency` di bawah.

### Health Services / Laboratory Management / Lab Examination

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId}` | Daftar pemeriksaan terpesan pada satu pesanan | `LabExamination : Read` | — | `ApiResponse<List<LabExaminationResponse>>` | **Tersedia** — `BE-LAB-16` |
| `GET` | `/by-specimen/{specimenId}` | Daftar pemeriksaan yang ditopang satu wadah | `LabExamination : Read` | — | `ApiResponse<List<LabExaminationResponse>>` | **Tersedia** — `BE-LAB-16` |
| `POST` | `/by-order/{labOrderId}` | Menambah pemeriksaan terpesan dan menautkannya ke wadah | `LabExamination : Create` | `AddLabExaminationRequest` | `ApiResponse<LabExaminationResponse>` | **Tersedia** — `BE-LAB-16` |
| `POST` | `/{id}/cancel` | Membatalkan satu pemeriksaan terpesan | `LabExamination : Update` | `CancelLabExaminationRequest` | `ApiResponse<LabExaminationResponse>` | **Tersedia** — `BE-LAB-16` |
| `PUT` | `/{id}/urgency` | Menandai **satu pemeriksaan** sebagai cito atau mengembalikannya menjadi biasa | `LabExamination : Update` | `SetLabExaminationUrgencyRequest` | `ApiResponse<LabExaminationResponse>` | **Tersedia** — `BE-LAB-10` |
| `PUT` | `/{id}/duplo` | Menandai satu pemeriksaan dikerjakan ganda | `LabExamination : Update` | `SetLabExaminationDuploRequest` | `ApiResponse<LabExaminationResponse>` | **Tersedia** — `BE-LAB-10` |

`LabExaminationResponse` memuat `urgency`, `urgencyMarkedAt`, `urgencyMarkedByUserName`, dan
`isDuplo` (`LAB-DEC-026`).

### Health Services / Laboratory Management / Lab Specimen

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan status wadah, sebab ambil ulang, urutan, dan ukuran halaman | `LabSpecimen : Read` | — | `ApiResponse<LabSpecimenFilterMetadataResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/summary` | Rekap wadah pada satu rentang waktu, per status dan per sebab ambil ulang | `LabSpecimen : Read` | `startDate`, `endDate` | `ApiResponse<LabSpecimenSummaryResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `POST` | `/by-order/{labOrderId}` | Merencanakan **satu wadah** beserta pemeriksaan yang ditopangnya | `LabSpecimen : Plan` | `PlanLabSpecimenRequest` **(berubah)** | `ApiResponse<LabSpecimenResponse>` | **Tersedia** — `BE-LAB-12` |
| `POST` | `/{id}/accept` | Menyatakan wadah layak; seluruh pemeriksaan yang ditopangnya menjadi layak tagih | `LabSpecimen : Accept` | `AcceptLabSpecimenRequest` | `ApiResponse<LabBillingHandoffResponse>` **(berubah)** | **Tersedia** — `BE-LAB-12`; penerbitan fakta per pemeriksaan menunggu `BE-LAB-13` |
| `POST` | `/{id}/reject` | Menolak wadah; menggugurkan seluruh pemeriksaan yang ditopangnya | `LabSpecimen : Accept` | `RejectLabSpecimenRequest` | `ApiResponse<LabSpecimenResponse>` **(berubah)** | **Tersedia** — `BE-LAB-12` |

Sembilan endpoint sampel lainnya tetap berlaku apa adanya.

### Health Services / Laboratory Management / Lab Value Bound

Base URL: `api/v1/health-services/laboratory-management/lab-value-bounds`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan bentuk hasil, jenis kelamin, urutan, ukuran halaman, dan penanda bahwa batas kritis hanya berubah lewat pengajuan | `LabValueBound : Read` | — | `ApiResponse<LabValueBoundFilterMetadataResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/summary` | Rekap batas nilai: aktif, nonaktif, per bentuk hasil, dan yang menunggu persetujuan batas kritis | `LabValueBound : Read` | — | `ApiResponse<LabValueBoundSummaryResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/` | Daftar batas nilai, dapat disaring per jenis pemeriksaan | `LabValueBound : Read` | `LabValueBoundPagedQuery` | `ApiResponse<PagedResult<LabValueBoundListResponse>>` | Tersedia |
| `GET` | `/{id}` | Detail satu batas nilai beserta pilihannya | `LabValueBound : Read` | — | `ApiResponse<LabValueBoundDetailResponse>` | Tersedia |
| `POST` | `/` | Membuat batas nilai baru | `LabValueBound : Create` | `CreateLabValueBoundRequest` | `ApiResponse<LabValueBoundDetailResponse>` | Tersedia |
| `PUT` | `/{id}` | Mengubah satuan, batas normal, batas waktu cito, dan daftar pilihan | `LabValueBound : Update` | `UpdateLabValueBoundRequest` | `ApiResponse<LabValueBoundDetailResponse>` | Tersedia |
| `PUT` | `/{id}/deactivate` | Menonaktifkan batas nilai | `LabValueBound : Update` | — | `ApiResponse<LabValueBoundDetailResponse>` | Tersedia |
| `GET` | `/{id}/history` | Riwayat perubahan batas nilai | `LabValueBound : Read` | — | `ApiResponse<List<LabValueBoundHistoryResponse>>` | Tersedia |

### Health Services / Laboratory Management / Lab Critical Bound Approval

Base URL: `api/v1/health-services/laboratory-management/lab-value-bounds/{id}/critical-change-requests`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan status pengajuan, urutan, ukuran halaman, dan dua penanda keselamatan: larangan menyetujui pengajuan sendiri serta batas satu pengajuan belum diputuskan | `LabCriticalBound : Read` | — | `ApiResponse<LabCriticalBoundApprovalFilterMetadataResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/summary` | Rekap pengajuan untuk **satu** batas nilai, per status | `LabCriticalBound : Read` | — | `ApiResponse<LabCriticalBoundApprovalSummaryResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/` | Daftar pengajuan perubahan batas kritis | `LabCriticalBound : Read` | — | `ApiResponse<List<LabBoundChangeRequestResponse>>` | Tersedia |
| `POST` | `/` | Mengajukan perubahan batas kritis | `LabValueBound : Update` | `SubmitCriticalBoundChangeRequest` | `ApiResponse<LabBoundChangeRequestResponse>` | Tersedia |
| `POST` | `/{requestId}/approve` | Menyetujui pengajuan; batas baru mulai berlaku | `LabCriticalBound : Approve` | `DecideCriticalBoundChangeRequest` | `ApiResponse<LabBoundChangeRequestResponse>` | Tersedia |
| `POST` | `/{requestId}/reject` | Menolak pengajuan | `LabCriticalBound : Approve` | `DecideCriticalBoundChangeRequest` | `ApiResponse<LabBoundChangeRequestResponse>` | Tersedia |
| `POST` | `/{requestId}/withdraw` | Menarik pengajuan sendiri | `LabValueBound : Update` | — | `ApiResponse<LabBoundChangeRequestResponse>` | Tersedia |

### Health Services / Laboratory Management / Lab Worklist

Base URL: `api/v1/health-services/laboratory-management/lab-worklists`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/pending` | Daftar kerja pekerjaan yang belum selesai, cito di urutan atas | `LabWorklist : Read` | `LabWorklistPagedQuery` | `ApiResponse<PagedResult<LabWorklistItemResponse>>` | **Tersedia** — `BE-LAB-14` |
| `GET` | `/cito-overdue` | Daftar pantau pesanan cito yang melewati batas waktu | `LabWorklist : Read` | `LabWorklistPagedQuery` | `ApiResponse<PagedResult<LabCitoOverdueResponse>>` | **Tersedia** — `BE-LAB-14` |

### Health Services / Laboratory Management / Lab Rejection Reason

Base URL: `api/v1/health-services/laboratory-management/lab-rejection-reasons`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan urutan, ukuran halaman, dan daftar ruas yang terkunci bagi kepala instalasi | `LabRejectionReason : Read` | — | `ApiResponse<LabRejectionReasonFilterMetadataResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/summary` | Rekap alasan penolakan: aktif, nonaktif, berpenanda kesalahan internal, dan wajib catatan | `LabRejectionReason : Read` | — | `ApiResponse<LabRejectionReasonSummaryResponse>` | **Tersedia** — `r4`, `BE-LAB-17` |
| `GET` | `/` | Daftar alasan penolakan untuk pengelolaan | `LabRejectionReason : Read` | `LabRejectionReasonPagedQuery` | `ApiResponse<PagedResult<LabRejectionReasonResponse>>` | Tersedia |
| `GET` | `/{id}` | Detail satu alasan penolakan beserta kedua penanda sistemnya | `LabRejectionReason : Read` | — | `ApiResponse<LabRejectionReasonResponse>` | **Tersedia** — `r6`, 2026-09-08 |
| `POST` | `/` | Menambah alasan penolakan | `LabRejectionReason : Create` | `CreateLabRejectionReasonRequest` | `ApiResponse<LabRejectionReasonResponse>` | Tersedia |
| `PUT` | `/{id}` | Mengubah nama, keterangan, dan urutan | `LabRejectionReason : Update` | `UpdateLabRejectionReasonRequest` | `ApiResponse<LabRejectionReasonResponse>` | Tersedia |
| `PUT` | `/{id}/activation` | Mengaktifkan atau menonaktifkan | `LabRejectionReason : Update` | `SetLabRejectionReasonActivationRequest` | `ApiResponse<LabRejectionReasonResponse>` | Tersedia |
| `PUT` | `/{id}/system-flags` | Menyetel penanda kesalahan internal dan penanda wajib catatan | `LabRejectionReason : SystemFlag` | `SetLabRejectionReasonSystemFlagsRequest` | `ApiResponse<LabRejectionReasonResponse>` | Tersedia |

`GET /lab-specimens/rejection-reasons` yang sudah ada **tetap dipertahankan** sebagai jalur baca
bagi petugas yang sedang menolak sampel. Endpoint pengelolaan di atas adalah jalur terpisah.

### Health Services / Laboratory Management / Lab Patient Registration

Base URL: `api/v1/health-services/laboratory-management/lab-patient-registrations`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/patient-search` | Mencari pasien terdaftar sebelum mendaftarkan yang baru | `LabPatientRegistration : Read` | `LabPatientSearchQuery` | `ApiResponse<PagedResult<LabPatientSearchResponse>>` | **Tersedia** — `BE-LAB-08` |
| `POST` | `/walk-in` | Mendaftarkan pasien datang langsung; memanggil Registrasi lalu mengembalikan penunjuk kunjungan | `LabPatientRegistration : Create` | `RegisterLabWalkInRequest` | `ApiResponse<LabRegistrationResultResponse>` | **Tersedia** — `BE-LAB-08` |
| `POST` | `/external-referral` | Mendaftarkan pasien rujukan luar beserta instansi dan dokter perujuknya | `LabPatientRegistration : Create` | `RegisterLabExternalReferralRequest` | `ApiResponse<LabRegistrationResultResponse>` | **Tersedia** — `BE-LAB-08` |

**Yang perlu dipahami tentang tiga endpoint ini.** Ketiganya **tidak membuat kunjungan sendiri**.
Endpoint pendaftaran meneruskan isian ke Registrasi, menunggu jawabannya, lalu mengembalikan
penunjuk kunjungan yang dibuat Registrasi. Bila Registrasi menolak, penolakan itu diteruskan apa
adanya dan **tidak ada data yang disimpan Laboratorium**.

`LabRegistrationResultResponse` memuat penunjuk kunjungan, nomor kunjungan, dan identitas pasien
seadanya — cukup untuk langsung membuat pesanan lab pada layar berikutnya.

### Health Services / Laboratory Management / Lab Catalog

Base URL: `api/v1/health-services/laboratory-management/lab-catalog`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/examinations` | Daftar pemeriksaan laboratorium yang dapat dipesan, disaring per disiplin | `LabCatalog : Read` | `LabCatalogQuery` | `ApiResponse<PagedResult<LabCatalogItemResponse>>` | **Tersedia** — `BE-LAB-07` |
| `GET` | `/examinations/{procedureId}/price` | Harga berlaku dan status cakupan penjamin untuk satu pemeriksaan | `LabCatalog : Read` | `LabPriceQuery` | `ApiResponse<LabPriceResponse>` | **Tersedia** — `BE-LAB-07` |
| `GET` | `/tariffs` | Tampilan tersaring daftar tarif pemeriksaan laboratorium — **baca saja** | `LabCatalog : Read` | `LabTariffQuery` | `ApiResponse<PagedResult<LabTariffViewResponse>>` | **Tersedia** — `BE-LAB-07` |

`LabCatalogItemResponse` memuat nama pemeriksaan, disiplin, harga satuan berlaku, dan penanda
tercakup penjamin. `LabPriceResponse` memuat harga rumah sakit, harga kontrak penjamin bila ada,
dan penanda tidak tercakup.

**Batas yang tegas.** Seluruh grup ini **baca saja**. Tidak ada `POST`, `PUT`, maupun `DELETE`.
Pengubahan tarif dilakukan lewat modul Master Data (`LAB-DEC-033`).

### Health Services / Laboratory Management / Lab Monitoring

Base URL: `api/v1/health-services/laboratory-management/lab-monitoring`
Contract version: `LAB-API-v1` — status `approved`, dikunci 2026-09-02

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/clinical-pathology` | Daftar pantau pesanan Patologi Klinik | `LabMonitoring : Read` | `LabMonitoringQuery` | `ApiResponse<PagedResult<LabMonitoringItemResponse>>` | **Tersedia** — `BE-LAB-15` |
| `GET` | `/anatomic-pathology` | Daftar pantau pesanan Patologi Anatomi | `LabMonitoring : Read` | `LabMonitoringQuery` | `ApiResponse<PagedResult<LabMonitoringItemResponse>>` | **Tersedia** — `BE-LAB-15` |
| `GET` | `/microbiology` | Daftar pantau pesanan Mikrobiologi | `LabMonitoring : Read` | `LabMonitoringQuery` | `ApiResponse<PagedResult<LabMonitoringItemResponse>>` | **Tersedia** — `BE-LAB-15` |

Ketiganya memakai penyaring yang sama: pasien, nomor rekam medis, nomor pesanan, periode, jenis
kunjungan, unit atau ruangan, penjamin, status pesanan, status wadah, dan penanda cito.

**Kenapa tiga jalur terpisah, bukan satu dengan penyaring disiplin.** Bukti lapangan menunjukkan
laboratorium memakai **tiga daftar sejajar** sebagai tiga menu berbeda, karena petugasnya pun
berbeda. Menyatukannya menjadi satu jalur berpenyaring akan memaksa petugas memilih disiplin
setiap kali membuka layar.

---

## 3. Dampak Kompatibilitas

| Perubahan | Sifat | Yang terdampak |
|---|---|---|
| `PlanLabSpecimenRequest` menerima daftar `ProcedureId`, bukan satu | **Breaking** | Pemanggil endpoint rencana sampel |
| `LabSpecimenResponse` tidak lagi memuat jenis pemeriksaan dan tarif | **Breaking** | Pemanggil yang membaca tarif dari sampel |
| `LabBillingHandoffResponse` memuat daftar pemeriksaan, bukan satu | **Breaking** | Pemanggil endpoint menyatakan layak |
| `LabOrderDetailResponse` bertambah tiga ruas kesegeraan | Aman | Penambahan ruas tidak memecah pembaca lama |
| Enam grup endpoint baru | Aman | Tidak menyentuh yang sudah ada |

**Kenapa breaking change ini berbiaya rendah.** Capability map `CAP-21` membuktikan **tidak ada
satu pun pemanggil di frontend**. Dua puluh endpoint Laboratorium selama ini tidak punya layar.
Sepanjang tidak ada pemanggil di luar repository, perubahan ini tidak memutus siapa pun. Bila
ternyata ada pemanggil luar, `LAB-OPEN-012` wajib dijawab lebih dulu.

---

## 4. Kode Status dan Artinya bagi Pengguna

| Kode | Arti bagi pengguna |
|---|---|
| `200` | Permintaan berhasil |
| `201` | Data berhasil dibuat |
| `400` | Isian yang dikirim tidak lengkap atau formatnya salah |
| `401` | Pengguna belum masuk atau sesinya sudah berakhir |
| `403` | Pengguna tidak punya hak akses untuk tindakan ini |
| `404` | Data yang dicari tidak ditemukan |
| `409` | Data sedang diubah petugas lain, atau tindakan ini tidak sah pada status sekarang |
| `422` | Aturan bisnis dilanggar, misalnya menolak wadah tanpa alasan terkendali |
| `500` | Terjadi kesalahan pada sistem |

**Kode `409` paling sering muncul pada dua keadaan.** Pertama, dua petugas menyatakan layak
wadah yang sama pada waktu hampir bersamaan — hanya satu yang berhasil, yang lain diminta
memuat ulang. Kedua, tindakan tidak sah pada status sekarang, misalnya menyatakan layak wadah
yang belum pernah diterima di laboratorium.

---

## 5. Traceability

| Endpoint baru | Decision ID | Acceptance criteria |
|---|---|---|
| `PUT /lab-orders/{id}/urgency` | `LAB-DEC-013` | AC-18 |
| Grup Lab Examination | `LAB-DEC-024` | AC-35, AC-37 |
| `POST /lab-specimens/{id}/reject` yang berubah | `LAB-DEC-024` | AC-36 |
| Grup Lab Value Bound | `LAB-DEC-006`, `LAB-DEC-018`, `LAB-DEC-021` | AC-24, AC-25, AC-28 |
| Grup Lab Critical Bound Approval | `LAB-DEC-023` | AC-33, AC-34 |
| Grup Lab Worklist | `LAB-DEC-013` | AC-10, AC-17 |
| Grup Lab Rejection Reason | `LAB-DEC-019` | AC-26 |
| Grup Lab Specimen Type | `LAB-DEC-040` | AC-58, AC-59, AC-60 |
| `POST /lab-specimens/by-order/{labOrderId}` yang berubah — `r7` | `LAB-DEC-040`, `LAB-DEC-041`, `LAB-DEC-042` | AC-58, AC-59, AC-62, AC-63, AC-64, AC-66 |
| ~~`POST /lab-examinations` yang berubah — `r7`~~ | ~~`LAB-DEC-038`~~ | **Dicabut `r9` 2026-09-14** bersama `AC-52`..`AC-54`, oleh `LAB-DEC-050` |

---

## 6. Amandemen `r7` — 2026-09-14, Penerimaan Sampling/Specimen

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-14. Label
`Rencana (belum tersedia)` pada tabel di bawah berarti **endpointnya belum ada di kode**, bukan
kontraknya belum disetujui.

**Aditif, dengan satu perluasan yang kompatibel ke belakang.** Tidak satu pun endpoint, ruas,
atau nilai enum `r3`..`r6` yang berubah, berganti nama, atau hilang.

> **Batas amandemen ini.** Endpoint untuk pengusulan instansi perujuk dan pembacaan metode
> pembayaran **tidak dicantumkan**, karena keduanya milik modul lain dan masih menunggu
> `LAB-REQ-005`. Menuliskan bentuknya sekarang akan dibaca implementer sebagai kesepakatan yang
> belum pernah terjadi.

### Health Services / Laboratory Management / Lab Specimen Type

Base URL: `api/v1/health-services/laboratory-management/lab-specimen-types`
Contract version: `LAB-API-v1` — amandemen `r7` dan `r8`, status `approved` 2026-09-14

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan urutan, ukuran halaman, dan penanda tidak-dapat-dihapus serta penanda `Lainnya` yang tidak dapat disetel | `LabSpecimenType : Read` | — | `ApiResponse<LabSpecimenTypeFilterMetadataResponse>` | **Tersedia** — `r8`, `BE-LAB-20` |
| `GET` | `/summary` | Rekap total, aktif, nonaktif, dan jumlah jalan keluar `Lainnya` yang aktif | `LabSpecimenType : Read` | — | `ApiResponse<LabSpecimenTypeSummaryResponse>` | **Tersedia** — `r8`, `BE-LAB-20` |
| `GET` | `/options` | Daftar pilihan jenis specimen untuk layar penerimaan, hanya yang aktif | `LabSpecimenType : Read` | `LabSpecimenTypeOptionQuery` | `ApiResponse<PagedResult<LabSpecimenTypeOptionResponse>>` | **Tersedia** — `BE-LAB-20` |
| `GET` | `/` | Daftar jenis specimen untuk pengelolaan kepala instalasi | `LabSpecimenType : Read` | `LabSpecimenTypePagedQuery` | `ApiResponse<PagedResult<LabSpecimenTypeResponse>>` | **Tersedia** — `BE-LAB-20` |
| `GET` | `/{id:guid}` | Detail satu jenis specimen | `LabSpecimenType : Read` | — | `ApiResponse<LabSpecimenTypeResponse>` | **Tersedia** — `BE-LAB-20` |
| `GET` | `/other-usage` | **Daftar pantau** pemakaian `Lainnya`: keterangan yang pernah dipakai beserta jumlah dan pemakaian terakhirnya | `LabSpecimenType : Read` | `startDate`, `endDate` | `ApiResponse<PagedResult<LabSpecimenOtherUsageResponse>>` | **Tersedia** — `BE-LAB-25`, 2026-09-15 |
| `POST` | `/` | Menambah jenis specimen | `LabSpecimenType : Create` | `CreateLabSpecimenTypeRequest` | `ApiResponse<LabSpecimenTypeResponse>` | **Tersedia** — `BE-LAB-20` |
| `PUT` | `/{id:guid}` | Mengubah nama, keterangan, dan urutan | `LabSpecimenType : Update` | `UpdateLabSpecimenTypeRequest` | `ApiResponse<LabSpecimenTypeResponse>` | **Tersedia** — `BE-LAB-20` |
| `PUT` | `/{id:guid}/activation` | Mengaktifkan atau menonaktifkan | `LabSpecimenType : Update` | `SetLabSpecimenTypeActivationRequest` | `ApiResponse<LabSpecimenTypeResponse>` | **Tersedia** — `BE-LAB-20` |

**`GET /other-usage` adalah jalur yang menutup `AC-60`.** Ia tidak membaca tabel ringkasan;
rekapnya diturunkan dengan mengelompokkan wadah yang jenisnya ber-`IsOtherBucket` menurut
keterangannya. Dari layar ini kepala instalasi melihat bahwa "cairan kista", "Cairan Kista",
dan "c. kista" sebenarnya satu hal, lalu menaikkannya menjadi nilai tetap lewat `POST /`.

**Tidak ada `DELETE`.** Jenis yang sudah pernah dipakai wadah dinonaktifkan, bukan dihapus —
sama seperti pola `MstLabRejectionReason` dan `VAL-38`.

### Health Services / Laboratory Management / Lab Specimen — perluasan `r7`

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`

| Method | Path | Yang berubah pada `r7` | Sifat |
|---|---|---|---|
| `POST` | `/by-order/{labOrderId}` | `PlanLabSpecimenRequest` bertambah `SpecimenTypeId`, `SpecimenTypeOtherNote`, `VolumeAmount`, `VolumeUnitId`, dan `PhysicallyReceivedAt` | **Aditif.** Wajib untuk wadah baru; permintaan tanpa ruas ini ditolak `422` |
| `GET` | `/{id}` dan seluruh jalur baca | `LabSpecimenResponse` bertambah kelima ruas di atas beserta nama jenis dan simbol satuannya | **Aditif.** Konsumen lama mengabaikan ruas yang tidak dikenalnya |

**`ReceivedAt` tidak menjadi ruas permintaan pada endpoint mana pun.** Bila dikirim, diabaikan
tanpa pesan kesalahan (`AC-65`). Yang diisi petugas adalah `PhysicallyReceivedAt`.

### Health Services / Laboratory Management / Lab Examination — perluasan `r7`

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

| Method | Path | Yang berubah pada `r7` | Keadaan pada `r9` |
|---|---|---|---|
| `POST` | `/` | ~~`CreateLabExaminationRequest` bertambah `Quantity` (`int`, bawaan `1`)~~ | **Dicabut `r9`, 2026-09-14.** Ruas `Quantity` **tidak jadi dibuat** |

> **Kenapa dicabut sebelum sempat dibangun.** `BE-LAB-23` menemukan `LabExamination` memiliki
> index unik di tingkat database atas `(SpecimenId, ProcedureId)`, dipasang atas dasar `BR-20`
> dan `AC-35` pada 2026-09-01. `Quantity` bernilai lebih dari satu untuk jenis pemeriksaan yang
> sama pada wadah yang sama karena itu **mustahil** — baris kedua ditolak service, dan bila
> lolos, ditolak database.
>
> Petugas yang memerlukan dua pemeriksaan memilih **dua butir katalog yang berbeda**; pada
> katalog yang tergolong benar, Glukosa Puasa dan Glukosa 2 Jam PP memang dua `MstProcedure`
> terpisah. Ditutup `LAB-DEC-050`.
>
> **`POST /lab-examinations` karena itu tidak berubah sama sekali** dari `r6` ke `r9`.

### Hak akses baru

| Permission | Dipakai |
|---|---|
| `[AccessPermission("LabSpecimenType", "Read")]` | Keempat endpoint baca |
| `[AccessPermission("LabSpecimenType", "Create")]` | `POST /` |
| `[AccessPermission("LabSpecimenType", "Update")]` | `PUT /{id}` dan `PUT /{id}/activation` |

Mengikuti `RJ-BIL-GATE-DEC-003`: hak membaca daftar jenis specimen tidak memberi hak
mengelolanya, dan jabatan organisasi tidak memberi kewenangan apa pun dengan sendirinya.

### Dampak kompatibilitas `r7`

| Konsumen | Dampak |
|---|---|
| `FE-LAB-06` formulir wadah | **Perlu penyesuaian** — tiga ruas baru wajib diisi |
| `FE-LAB-06` daftar dan detail wadah | Tidak ada. Ruas baru bersifat tambahan |
| Konsumen `POST /lab-examinations` yang sudah ada | **Tidak ada.** `Quantity` bernilai bawaan `1` |
| Penjaga base route yang dikunci kontrak | Perlu satu baris tambahan untuk grup `lab-specimen-types` |

---

## 7. Amandemen `r12` — Konfirmasi pesanan dan pembatalan beralasan, 2026-09-15

Menurunkan `LAB-DEC-061` dan `LAB-DEC-063`. Disetujui pemilik modul 2026-09-15.

### 7.1 Satu endpoint baru — `POST /lab-orders/{id}/confirm`

| Butir | Isi |
|---|---|
| Verb dan path | `POST /api/v1/health-services/laboratory-management/lab-orders/{id}/confirm` |
| Hak akses | `LabOrder : Update` — **tidak** membuat resource permission baru |
| Permintaan | `ConfirmLabOrderRequest` |
| Respons | `ApiResponse<LabOrderDetailResponse>`, status `200` |

**Permintaan.**

| Ruas | Tipe | Wajib | Catatan |
|---|---|:---:|---|
| `examinerDoctorId` | `guid` | ya | Dokter pemeriksa. Wajib ada dan aktif (`VAL-72`, `VAL-73`) |

**Yang sengaja tidak ada pada permintaan ini.** Nol ruas konfirmator dan nol ruas waktu
konfirmasi. Keduanya diturunkan server dari pengguna yang login dan jam server — ruas yang dapat
dikirim pemanggil adalah ruas yang dapat dipalsukan pemanggil, dan nama konfirmator adalah
pertanyaan audit, bukan pertanyaan tampilan.

**Akibat pada status.** `Requested` → `Confirmed` (`LAB-STATE-v1` `r3`). Konfirmasi hanya sah
sekali (`VAL-70`, `VAL-71`).

### 7.2 Satu endpoint yang sudah ada dan ruasnya diperketat — `PUT /lab-orders/{id}/cancel`

| Butir | `r11` | `r12` |
|---|---|---|
| Badan permintaan | Tercatat `—` pada kontrak, padahal source menerima `CancelLabSpecimenRequest?` yang **opsional** | `CancelLabOrderRequest` dengan `cancelReason` **wajib** |
| Status yang sah | Selain `Cancelled` dan `Completed` | Hanya `Requested` dan `Confirmed` (`VAL-75`) |

> **Koreksi kontrak, bukan amandemen.** Baris `r11` menulis badan permintaan endpoint ini sebagai
> `—`. Source menerima badan opsional bertipe `CancelLabSpecimenRequest` sejak jalur pembatalan
> dibangun, dan alasannya sudah tersimpan sebagai `ReasonNote` pada `LabTransitionHistory`.
> Kontraknya yang tertinggal, bukan sourcenya.

**Ini perubahan breaking, dan ditulis terang.** Pemanggil yang hari ini membatalkan pesanan tanpa
mengirim alasan akan mulai ditolak `422` (`VAL-74`), dan pembatalan dari `Accepted`, `InProcess`,
atau `OnHold` akan mulai ditolak `409` (`VAL-75`).

| Yang wajib diperiksa sebelum ditegakkan | Kenapa |
|---|---|
| Berapa pesanan berstatus `Accepted`, `InProcess`, `OnHold` hari ini | Mereka kehilangan jalur pembatalannya |
| Siapa saja pemanggil `PUT /{id}/cancel` hari ini | Frontend yang belum punya kotak alasan akan gagal menyimpan |

**Alasan pembatalan tetap disimpan di tempatnya yang sekarang** — `ReasonNote` pada jejak audit.
Nol kolom baru pada `LabOrder`, dan nol migration untuk bagian ini.

### 7.3 Yang **tidak** berubah

`POST /lab-orders`, `POST /lab-orders/by-examinations`, seluruh endpoint wadah, pemeriksaan, dan
data induk tidak berubah bentuk, ruas, maupun perilakunya. Nol permission baru pada seluruh
amandemen `r12`.

### 7.4 Status pembayaran — **tidak dikontrakkan di sini**

`LAB-DEC-062` menetapkan layar Laboratorium mengunci tombol Proses Pemeriksaan bagi pasien
Mandiri/tunai sampai `Lunas`, dengan nilainya **dibaca dari Billing**. Endpoint bacanya milik
Billing dan belum ada; ia tertahan `LAB-COORD-010` dan **sengaja tidak** dicantumkan di sini,
mengikuti cara `r10` memperlakukan endpoint sesi kiosk milik `registration-management`.

---

## 8. Amandemen `r13` — Ruas respons konfirmasi, 2026-09-16

Menutup celah yang ditemukan `BE-LAB-31` saat endpoint konfirmasi selesai dibangun: `r12` §7.1
mendefinisikan **badan permintaan** tetapi tidak menambah satu pun ruas respons, sehingga nilai
yang sudah tersimpan tidak punya jalan keluar. Disetujui pemilik modul 2026-09-16.

### 8.1 Masalahnya, ditulis terang

`BE-LAB-30` mendirikan tiga kolom dan `BE-LAB-31` mengisinya. Ketiganya **tersimpan dengan benar
dan terbukti** — tetapi tidak dapat dibaca siapa pun lewat API.

Akibatnya berantai pada dua layar sekaligus:

| Layar | Yang diwajibkan | Yang menghalanginya |
|---|---|---|
| `FE-LAB-15` | Kolom Konfirmasi memuat **nama konfirmator beserta tanggal dan waktu** | Ketiga nilai tidak dikembalikan endpoint mana pun |
| `FE-LAB-17` | Tanda tangan **konfirmator** dan **dokter pemeriksa** pada ringkasan cetak | Sama |

`AC-94` dan `AC-95` karena itu hanya terpenuhi sebagian, dan penyebabnya bukan pekerjaan yang
kurang melainkan bentuk kontraknya.

### 8.2 Lima ruas ditambahkan

| Ruas | Tipe | Pada | Isi |
|---|---|---|---|
| `confirmedAt` | `datetime?` | `LabOrderListResponse` | Waktu konfirmasi. Kosong selama pesanan belum dikonfirmasi |
| `confirmedByName` | `string?` | `LabOrderListResponse` | Nama konfirmator, **siap tampil** |
| `examinerDoctorName` | `string?` | `LabOrderListResponse` | Nama dokter pemeriksa, **siap tampil** |
| `confirmedByUserId` | `guid?` | `LabOrderDetailResponse` | Penunjuk konfirmator |
| `examinerDoctorId` | `guid?` | `LabOrderDetailResponse` | Penunjuk dokter pemeriksa |

`LabOrderDetailResponse` mewarisi `LabOrderListResponse`, sehingga detail memperoleh kelima-limanya.

### 8.3 Kenapa nama di daftar dan penunjuk di detail

**Nama ada di daftar karena layar tidak boleh menampilkan penunjuk.** Aturan `no-uuid-display`
sudah dipakai `requestedByName`, dan kolom Konfirmasi menampilkan nama orang — bukan UUID. Daftar
yang hanya membawa penunjuk memaksa layar memanggil endpoint kedua per baris hanya untuk
menerjemahkannya.

**Penunjuk ada di detail karena aksi membutuhkannya.** Layar yang kelak mengubah dokter pemeriksa
perlu nilai yang dapat dikirim balik, dan nama bukan nilai yang dapat dikirim balik.

Pembagian ini **sama persis** dengan `RequestedByUserId` dan `RequestedByName` yang sudah berlaku
sejak `LAB-API-v1` `r3`; nol pola baru diperkenalkan.

### 8.4 Aman bagi pembaca lama

Kelimanya **penambahan**. Tidak satu pun endpoint, ruas, nilai enum, atau bentuk pembungkus yang
berubah, berganti nama, atau hilang.

| Yang dinilai | Hasil |
|---|---|
| Pemanggil yang mengabaikan ruas baru | Tidak terpengaruh — penilaian yang sama sudah dipakai `r3` untuk tiga ruas kesegeraan |
| Pesanan yang belum pernah dikonfirmasi | Kelima ruas `null`, dan itu keadaan sah |
| Permission | **Nol** resource maupun action baru |
| Migration | **Nol.** Ketiga kolomnya sudah berdiri sejak `BE-LAB-30` |

### 8.5 Sumber nilainya

| Ruas | Dari mana |
|---|---|
| `confirmedAt`, `confirmedByUserId`, `examinerDoctorId` | Kolom `LabOrder` yang didirikan `BE-LAB-30`, dibaca apa adanya |
| `confirmedByName` | `ResolveUserNameAsync` — **jalur yang sama** dengan `RequestedByName`, supaya satu orang tidak terbaca dengan dua nama berbeda antar layar |
| `examinerDoctorName` | `MstDoctor.FullName` lewat penunjuk `ExaminerDoctorId` |

### 8.6 Yang **tidak** berubah

`POST /lab-orders/{id}/confirm` dan `PUT /lab-orders/{id}/cancel` tidak berubah sama sekali —
badan permintaan, kode status, maupun aturan validasinya. Amandemen ini hanya menambah ruas pada
respons yang sudah ada.

**`LabOrderSummaryResponse` sengaja tidak disentuh.** Rekap pesanan belum mengenal `Confirmed` —
tercatat pada [`BE-LAB-31.md`](../task/report/backend/BE-LAB-31.md) bagian 7.1 — tetapi
memperbaikinya berarti menambah ember status, dan itu keputusan tersendiri yang tidak dibutuhkan
`FE-LAB-15` maupun `FE-LAB-17`.

---

## 9. Amandemen `r14` — Ruas konfirmasi pada daftar pantau, 2026-09-16

**Koreksi atas `r13`, bukan kebutuhan baru.** Disetujui pemilik modul 2026-09-16.

### 9.1 Apa yang salah pada `r13`, ditulis terang

`r13` bagian 8.1 menyatakan tujuannya sendiri: membuat nilai konfirmasi dapat dibaca layar yang
membutuhkannya — `FE-LAB-15`, kolom Konfirmasi pada **ketiga menu pemeriksaan**. Tujuannya benar.
**DTO yang disebutnya tidak.**

| Yang disebut `r13` | Yang sebenarnya dibaca ketiga menu itu |
|---|---|
| `LabOrderListResponse` — dipakai `GET /lab-orders` dan `GET /lab-orders/by-discipline/{discipline}` | `LabMonitoringItemResponse` — dipakai grup `Lab Monitoring` |

Ketiga menu pemeriksaan adalah `lab-monitoring/clinical-pathology`,
`lab-monitoring/anatomic-pathology`, dan `lab-monitoring/microbiology`, dan seluruhnya membaca
grup `Lab Monitoring`. Endpoint `GET /lab-orders/by-discipline/{discipline}` yang memang menerima
kelima ruas `r13` **nol dipakai frontend**.

**Yang tidak terbuang dari `r13`.** Detail pesanan dan setiap jawaban aksi yang melewati
`GetDetailAsync` — termasuk `POST /lab-orders/{id}/confirm` — kini membawa kelima ruasnya. Pop-up
konfirmasi `FE-LAB-15` memakai itu untuk menampilkan hasilnya seketika tanpa memuat ulang daftar.
Yang belum tertutup hanyalah **kolomnya**.

### 9.2 Tiga ruas ditambahkan

| Ruas | Tipe | Pada | Isi |
|---|---|---|---|
| `confirmedAt` | `datetime?` | `LabMonitoringItemResponse` | Waktu konfirmasi. Kosong selama pesanan belum dikonfirmasi |
| `confirmedByName` | `string?` | `LabMonitoringItemResponse` | Nama konfirmator, **siap tampil** |
| `examinerDoctorName` | `string?` | `LabMonitoringItemResponse` | Nama dokter pemeriksa, **siap tampil** |

### 9.3 Kenapa hanya tiga, bukan lima

**Nol penunjuk dikirim, dan itu disengaja.** Daftar pantau adalah layar **baca**: ia menampilkan
antrean, tidak melakukan aksi apa pun terhadap dokter pemeriksa maupun konfirmator. Penunjuk hanya
dibutuhkan aksi, dan aksi pada modul ini berjalan lewat detail pesanan — yang sudah membawa
`confirmedByUserId` dan `examinerDoctorId` sejak `r13`.

Mengirim penunjuk yang tidak dipakai berarti mengirim nilai yang tidak boleh ditampilkan
(`no-uuid-display`) ke layar yang tidak membutuhkannya.

### 9.4 Aman bagi pembaca lama

| Yang dinilai | Hasil |
|---|---|
| Bentuk respons | **Aditif.** Nol endpoint, ruas, nilai enum, atau pembungkus yang berubah, berganti nama, atau hilang |
| Pesanan yang belum dikonfirmasi | Ketiganya `null`, dan itu keadaan sah |
| Permission | **Nol** resource maupun action baru. Grup `Lab Monitoring` tetap `LabMonitoring : Read` |
| Migration | **Nol.** Ketiga kolomnya sudah berdiri sejak `BE-LAB-30` |

### 9.5 Sumber nilainya

Sama persis dengan `r13` bagian 8.5: `ConfirmedAt` dibaca apa adanya dari `LabOrder`;
`confirmedByName` lewat jalur yang sama dengan `RequestedByName`; `examinerDoctorName` dari
`MstDoctor.FullName`. Nol jalur terjemahan baru diperkenalkan.

### 9.6 Pelajaran yang dicatat, supaya tidak terulang

`r13` disusun dengan membaca **apa yang dibutuhkan layar**, tetapi tanpa memeriksa **endpoint mana
yang layar itu benar-benar panggil**. Keduanya pertanyaan yang berbeda, dan hanya yang kedua dapat
dijawab dari source. Amandemen berikutnya yang menambah ruas respons wajib menyebut **endpoint dan
DTO yang diverifikasi dari source konsumennya**, bukan DTO yang paling masuk akal namanya.

---

## 10. Amandemen `r15` — Daftar pemeriksaan terpesan pada detail pesanan, 2026-09-16

> **Status: `approved` — disetujui pemilik modul 2026-09-16, pada hari yang sama ia diusulkan.**
> Ditulis ketika `FE-LAB-17` diputuskan **ditunda sampai amandemen ini jalan**, bukan diturunkan
> menjadi versi sebagian. `BE-LAB-35` boleh dimulai.

### 10.1 Celah yang ditemukan, dan bagaimana ia lolos selama ini

`BR-47` menetapkan satu tindakan petugas menghasilkan **satu pesanan per disiplin**, dan
pemeriksaan yang sedisiplin **berkumpul pada pesanan yang sama**. `BE-LAB-26` mendirikan
`LabOrderedProcedure` untuk menyimpan daftarnya, dan `BE-LAB-27` mengisinya.

Yang tidak pernah dikerjakan: **mengembalikannya**.

| Yang dinilai | Keadaan hari ini |
|---|---|
| DTO respons yang memuat daftar pemeriksaan terpesan | **Nol.** Pencarian `ProcedureNameSnapshot` pada seluruh area `LaboratoryManagement` menghasilkan nol kemunculan |
| Endpoint yang mengembalikannya | **Nol** |
| `LabOrder.ProcedureId` | **Penunjuk wakil, bukan satu-satunya.** Dinyatakan oleh komentar kodenya sendiri pada `LabOrderService.cs` — *"Penunjuk wakil, bukan satu-satunya pemeriksaan pesanan ini"* |
| `LabMonitoringItemResponse.ExaminationCount` | Menghitung `LabExamination`, yaitu yang **sedang dikerjakan dari wadah** — bukan yang dipesan. Pesanan yang belum berwadah bernilai `0` |

Akibatnya tunggal dan berkonsekuensi: **tidak ada satu pun konsumen yang dapat mengetahui isi
sebuah pesanan.** Untuk pesanan Hemoglobin + Kalium yang sengaja digabung `BR-47`, layar hanya
mengetahui satu nama.

**Kenapa celah ini tidak ketahuan lebih awal.** Ia tidak memutus apa pun. Ketiga menu pemeriksaan
adalah layar **antrean** — mereka memang tidak menampilkan isi pesanan, dan `VAL-68` serta `VAL-69`
membaca `LabOrderedProcedure` **di dalam backend**, sehingga aturannya tetap tegak tanpa ruas
respons. Yang pertama membutuhkannya adalah konsumen yang mencetak.

### 10.2 Siapa yang membutuhkannya, dan endpointnya diverifikasi dari source

`FE-LAB-17` — ringkasan cetak pesanan. Pemilik modul menetapkan 2026-09-16: **tombol berdiri per
baris pada ketiga menu pemeriksaan, dan satu klik mencetak satu pesanan.**

Mengikuti pelajaran `r14` bagian 9.6, jalur konsumennya ditelusuri dari source lebih dulu, bukan
ditebak dari nama DTO:

| Yang dibutuhkan dokumen cetak | Sudah tersedia? | Dari mana |
|---|---|---|
| Nama pasien dan No. Rekam Medis | **Ya** | `LabMonitoringItemResponse` — baris yang tombolnya ditekan |
| No. Kunjungan, disiplin, status, kesegeraan, waktu diminta | **Ya** | Baris yang sama |
| Tanda tangan konfirmator dan dokter pemeriksa | **Ya**, sejak `r13` dan `r14` | `confirmedByName`, `examinerDoctorName` |
| Tanda tangan pembuat order | **Ya**, sejak `r3` | `LabOrderDetailResponse.requestedByName` |
| **Daftar pemeriksaan yang dipesan** | **Tidak** | — inilah satu-satunya yang kurang |

Jalur detailnya `GET /v1/health-services/laboratory-management/lab-orders/{id}`, mengembalikan
`LabOrderDetailResponse` dengan hak akses `LabOrder : Read`. Jalur itu **sudah dipanggil
frontend** lewat `getLabOrderDetail` pada `lab-order.service.js`, sehingga amandemen ini tidak
melahirkan jalur baru — ia mengisi jalur yang sudah dipakai.

### 10.3 Satu ruas ditambahkan

| Ruas | Tipe | Pada | Isi |
|---|---|---|---|
| `orderedProcedures` | `LabOrderedProcedureResponse[]` | `LabOrderDetailResponse` | Pemeriksaan yang benar-benar dipesan, urut sesuai penyimpanannya |

Bentuk `LabOrderedProcedureResponse`:

| Ruas | Tipe | Isi |
|---|---|---|
| `procedureCode` | `string` | Kode pemeriksaan **pada saat dipesan** |
| `procedureName` | `string` | Nama pemeriksaan **pada saat dipesan**, siap tampil |
| `urgency` | `string` | `Routine` atau `Cito`, mengikuti nama enum `LabExaminationUrgency` |
| `orderedStatus` | `string` | `Ordered`, `Fulfilled`, atau `Cancelled`, mengikuti `LabOrderedProcedureStatus` |

### 10.4 Kenapa nol penunjuk dikirim

Sama dengan alasan `r14` bagian 9.3, dan diterapkan lagi di sini dengan sengaja: dokumen cetak
adalah keluaran **baca**. Ia tidak melakukan aksi apa pun terhadap baris pemeriksaan, sehingga
`procedureId` tidak dibutuhkan — dan mengirimnya berarti mengirim nilai yang tidak boleh
ditampilkan (`no-uuid-display`) ke konsumen yang tidak membutuhkannya. Bila kelak ada layar yang
benar-benar **mengubah** baris terpesan, penunjuknya ditambahkan oleh amandemen milik layar itu.

### 10.5 Kenapa snapshot, bukan katalog hari ini

Keempat ruas dibaca dari kolom snapshot `LabOrderedProcedure`, bukan dari `MstProcedure` yang
berlaku saat dokumen dicetak. Dokumen resmi harus menyebut apa yang **dipesan waktu itu**; nama
katalog yang kemudian diganti tidak boleh mengubah isi dokumen yang sudah pernah dicetak.

### 10.6 Kenapa hanya pada detail, bukan pada daftar pantau

Ketiga menu pemeriksaan menampilkan antrean, dan menambahkan daftar bersarang pada setiap baris
akan memperbesar respons layar yang paling sering dimuat demi data yang hanya dibaca ketika
tombol cetak ditekan. Cetak per baris memanggil detail **satu kali**, saat dibutuhkan.

### 10.7 Pesanan lama tidak punya baris, dan itu keadaan sah

Pesanan yang dibuat lewat `POST /lab-orders` — jalur lama berpemeriksaan tunggal — **nol
memiliki** baris `LabOrderedProcedure`. Keadaan itu sudah diakui `LabSpecimenService` sejak
`BE-LAB-28`, yang menegakkan `VAL-69` hanya bila pesanannya memiliki baris terpesan.

`orderedProcedures` karena itu mengembalikan **array kosong**, bukan galat. Aturan bagi
konsumennya ditulis di sini supaya tidak ditafsirkan sendiri-sendiri:

> Bila `orderedProcedures` **kosong**, pesanan itu berpemeriksaan tunggal dan `procedureName`
> pada pesanan **adalah** isi lengkapnya — cetak itu. Bila **terisi**, `procedureName` hanyalah
> wakil dan **tidak boleh** dicetak sebagai isi pesanan; yang dicetak adalah daftarnya.

### 10.8 Aman bagi pembaca lama

| Yang dinilai | Hasil |
|---|---|
| Bentuk respons | **Aditif.** Nol endpoint, ruas, nilai enum, atau pembungkus yang berubah, berganti nama, atau hilang |
| Pembaca lama `GET /lab-orders/{id}` | Menerima satu ruas tambahan yang boleh diabaikan |
| Permission | **Nol** resource maupun action baru. Tetap `LabOrder : Read` |
| Migration | **Nol.** Tabel beserta keempat kolom snapshotnya sudah berdiri sejak `BE-LAB-26` |
| Pesanan lama | Array kosong — lihat 10.7 |

### 10.9 Pelajaran yang dicatat

Celah ini lahir dari pola yang sudah tiga kali muncul pada modul ini — `LAB-CONFLICT-007`,
`r13`, dan kedua cacat `FE-LAB-14`: **tabel yang ditulis tanpa pembacanya tidak akan menghasilkan
galat apa pun sampai seseorang membutuhkannya.** `LabOrderedProcedure` berdiri, terisi, dan
menegakkan dua aturan validasi dengan benar selama dua hari, sementara isinya tidak pernah dapat
dilihat siapa pun di luar backend.

Yang menemukannya bukan lint, build, uji, maupun tinjauan kontrak — melainkan pertanyaan
"apa yang akan tercetak pada dokumen ini". **Task yang menghasilkan dokumen resmi wajib
menelusuri setiap ruas dokumennya sampai ke sumbernya sebelum dimulai**, karena dokumen yang
salah tidak menimbulkan galat; ia hanya dipercaya orang.

---

## 11. Amandemen `r16` — Nomor order terbaca dan waktu pengambilan yang dinyatakan, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif seluruhnya.** Tidak satu pun endpoint, ruas, nilai enum, permission, atau migration
`r3`..`r15` yang berubah, berganti nama, atau hilang.

> **Amandemen ini memuat DUA hal yang datang dari dua tempat berbeda**, dan digabung justru
> supaya nomornya tidak bertabrakan. Yang kedua **sudah menjadi keputusan sejak 2026-09-16** dan
> hanya kurang dituliskan; laporan `BE-LAB-22` §6 menyebut sasarannya "`r10`" — angka itu ditulis
> ketika kontrak masih `r7`, dan sasaran sebenarnya adalah revisi ini.

### 11.1 Isi pertama — `orderNumber` dapat dibaca

`BE-LAB-36` mendirikan kolom `LabOrder.OrderNumber` menurunkan `LAB-DEC-072`: nomor pesanan yang
dapat dibaca, dicetak, dan **disebut lewat telepon**. Kolomnya `NOT NULL`, unik, dan kedelapan
pesanan lama sudah terisi — tetapi **nol DTO mengembalikannya**, sehingga ia tidak dapat dibaca
siapa pun di luar backend.

| Ruas | DTO | Tipe | Alasan penempatan |
|---|---|---|---|
| `orderNumber` | `LabOrderListResponse` | `string` | Kolom `No. Order` pada daftar pesanan. Siap tampil, bukan penunjuk |
| `orderNumber` | `LabMonitoringItemResponse` | `string` | Ketiga menu pemeriksaan membaca grup **Lab Monitoring**, bukan `LabOrderListResponse` |

`LabOrderDetailResponse` **tidak perlu disebut terpisah**: ia mewarisi `LabOrderListResponse`.

> **Kenapa dua DTO, bukan satu.** Ini pelajaran `r13`/`r14` yang diterapkan sejak awal, bukan
> diulang. `r13` menambahkan ruas pada DTO yang **paling masuk akal namanya** dan ternyata nol
> dipakai layar; `r14` harus mengoreksinya pada hari yang sama. Penempatan di sini diperiksa dari
> **source konsumennya** lebih dulu.

### 11.2 Isi kedua — `collectedAt` yang dinyatakan petugas

Menurunkan **`LAB-CONFLICT-006` pilihan A**, yang diputuskan pemilik modul pada 2026-09-16.

| Ruas | DTO | Tipe | Ketentuan |
|---|---|---|---|
| `collectedAt` | `PlanLabSpecimenRequest` | `DateTime?` | Waktu pengambilan sampel **yang dinyatakan petugas**. Boleh kosong |

**Alasan yang menentukan bukan aturannya, melainkan datanya.** Waktu pengambilan di klinik
perujuk memang diketahui petugas, dan hari ini **hilang — tidak tersimpan di mana pun**.
`CollectedAt` yang ada diisi server pada tindakan pengambilan, dan pada jalur rujukan luar cap
waktu itu justru **lebih akhir** daripada waktu kedatangan sampel.

**Yang dibuka ruas ini:** `VAL-59` dan `AC-66` menjadi dapat ditegakkan penuh. Keduanya selama ini
terpenuhi separuh — `VAL-58` tegak, `VAL-59` tidak, karena pembandingnya tidak ada pada satu pun
DTO permintaan.

> **Pilihan B ditolak, dan alasannya dicatat supaya tidak diusulkan ulang.** Mempersempit
> `VAL-59` akan membuat aturannya tidak pernah menyala — sama dengan mencabutnya — tetapi
> meninggalkan satu baris matriks validasi yang **terlihat aktif padahal tidak**. Aturan yang
> tampak berlaku dan diam-diam tidak pernah berjalan lebih berbahaya daripada aturan yang
> dicabut terang-terangan, seperti `VAL-60`.

### 11.3 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Bentuk respons | **Aditif.** Pembaca lama menerima satu ruas tambahan yang boleh diabaikan |
| Bentuk permintaan | **Aditif dan opsional.** `collectedAt` boleh tidak dikirim; pemanggil lama tidak berubah |
| Permission | **Nol** resource maupun action baru |
| Migration | **Nol.** `LabOrder.OrderNumber` sudah berdiri lewat `BE-LAB-36`; `LabSpecimen.CollectedAt` sudah ada sejak semula |

---

## 12. Amandemen `r17` — Daftar penerimaan lintas pesanan, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif.** Satu endpoint baca baru; nol endpoint yang sudah ada berubah.

### 12.1 Kenapa amandemen ini ada

`FE-LAB-12` menuntut *"layar daftar penerimaan beserta penyaring rentang tanggal"* — daftar wadah
**lintas pesanan**. Penelusuran source membuktikan **nol endpoint mengembalikannya**:

| Jalur yang ada | Yang dikembalikan |
|---|---|
| `GET /lab-specimens/summary` | **Angka rekap saja** — nol baris |
| `GET /lab-specimens/by-order/{labOrderId}` | Baris untuk **satu** pesanan |

Ditelusuri pula ke luar controller wadah: `LabMonitoringService` menyentuh `LabSpecimens` hanya
untuk **mencacah** dan sebagai sub-query penyaring; `LabWorklistService` nol menyentuhnya.

**Setengahnya justru sudah siap.** `GetSummaryAsync` menyaring tepat pada
`PhysicallyReceivedAt ?? CreateDateTime`, dan `AC-67` sudah terpenuhi di sana. **Yang hilang
barisnya, bukan aturannya.**

### 12.2 Endpoint

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/` | Daftar penerimaan lintas pesanan | `LabSpecimen : Read` | `LabSpecimenPagedQuery` | `ApiResponse<PagedResult<LabSpecimenListResponse>>` |

**`LabSpecimenPagedQuery`** mengikuti bentuk `LabOrderPagedQuery` yang sudah berjalan sejak `r5`:

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `startDate`, `endDate` | `DateTime?` | Rentang **waktu kedatangan sebenarnya** — lihat 12.3 |
| `specimenStatus` | `LabSpecimenStatus?` | Menyaring menurut status wadah |
| `search` | `string?` | Barcode wadah, nomor order, nama pasien, atau No. RM |
| `pageNumber`, `pageSize` | `int` | Bawaan 1 dan 20; paling banyak 100 |

**`LabSpecimenListResponse`** memuat seluruh ruas `LabSpecimenResponse` yang sudah ada, ditambah:

| Ruas | Tipe | Alasan |
|---|---|---|
| `labOrderId` | `Guid` | Menautkan baris ke pesanannya |
| `orderNumber` | `string` | Nomor yang dapat disebut petugas. **Bergantung `r16`** |
| `patientName` | `string` | Daftar ini dibaca per pasien, bukan per penunjuk |
| `medicalRecordNumber` | `string` | Pembeda ketika nama pasien sama |
| `createDateTime` | `DateTime` | **Supaya selisihnya dapat ditampilkan** — lihat 12.3 |

### 12.3 Satu hal yang menentukan, dan paling mudah keliru

**Rentangnya wajib disaring pada `PhysicallyReceivedAt ?? CreateDateTime`** — persis seperti
`GetSummaryAsync`, bukan pada `CreateDateTime` saja.

Inilah inti `LAB-DEC-042`. Wadah yang tiba **Senin 21.10** dan baru diregistrasi **Selasa 08.05**
wajib muncul pada hari **Senin**. Bila penyaringnya keliru, seluruh guna kolom
`PhysicallyReceivedAt` hilang **tanpa satu pun kesalahan yang terlihat**: layarnya tetap tampil
benar, hanya tanggalnya yang salah.

`createDateTime` ikut dikembalikan justru supaya **selisih** kedua waktu itu dapat dilihat kepala
instalasi, sebagaimana dituntut DoD `FE-LAB-12`.

### 12.4 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint yang sudah ada | **Nol berubah** |
| Permission | **Nol** resource baru. Memakai ulang `LabSpecimen : Read` |
| Migration | **Nol.** Seluruh kolomnya sudah berdiri sejak `BE-LAB-21` dan `BE-LAB-22` |

---

## 13. Amandemen `r18` — Penyaring NIK dan Kategori Periode pada daftar pantau, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif seluruhnya.** Dua ruas opsional pada satu DTO permintaan. Nol endpoint baru, nol ruas
respons, nol nilai enum yang bergeser, nol permission, nol migration.

### 13.1 Kenapa amandemen ini ada

`BR-50` butir 1 menetapkan penyaring menu Hasil: **NIK/No. RM, Kategori Periode, Tgl Awal, Tgl
Akhir, dan Jenis Kunjungan.** Empat dari enam sudah berjalan. Dua belum, dan keduanya
diturunkan di sini.

| Penyaring `BR-50` | Keadaan hari ini |
|---|---|
| Tgl Awal / Tgl Akhir | ✅ `StartDate` / `EndDate`, beserta penjagaan tanggal masa depan (`FE-LAB-18`, `AC-98`) |
| Jenis Kunjungan | ✅ `EncounterType` |
| No. RM | ✅ `MedicalRecordNumber` |
| Keyword Search | ✅ `Search` — nama pasien, No. RM, nomor kunjungan |
| **NIK** | ❌ `MstPatient.IdentityNumber` **ada** (`MstPatient.cs:54`), tetapi nol dijangkau penyaring Laboratorium |
| **Kategori Periode** | ❌ `LabMonitoringService.cs:172-182` menyaring **hanya** pada `RequestedAt ?? CreateDateTime` |

> **Kenapa diusulkan sekarang padahal menu Hasil sendiri tertahan `LAB-SIGN-001`.** Keduanya
> **tidak** bergantung pada hasil pemeriksaan. Ia menyaring pesanan, dan pesanan sudah ada.
> Ketiga menu Pemeriksaan yang berjalan hari ini memakai DTO yang sama dan memperoleh keduanya
> seketika. Sisa `BR-50` tetap tertahan; dua butir ini memang tidak.

### 13.2 Ruas pertama — `identityNumber`

Ditambahkan pada **`LabMonitoringQuery`**.

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `identityNumber` | `string?` | NIK pasien, **cocok sebagian**, mengikuti persis pola `medicalRecordNumber` yang sudah berjalan |

Dibaca dari `MstPatient.IdentityNumber` lewat sub-query ke `Encounter.PatientId` — **cara yang
sama** dengan `PatientName` dan `MedicalRecordNumber` pada service itu, bukan lewat navigation
property baru. `BR-50` butir 1 melarang mengarang kolom; ruas ini memakai kolom yang sudah ada.

**`Search` sengaja TIDAK ikut diperlebar, dan itu keputusan, bukan kelalaian.** Memasukkan NIK
ke pencarian bebas membuat ketiga menu Pemeriksaan yang sudah berjalan **mengembalikan baris
yang sebelumnya tidak muncul**, tanpa satu pun layar meminta perubahan itu. Pelebaran diam-diam
sama merusaknya dengan pengetatan diam-diam — pelajaran `BE-LAB-21`, yang di sini berlaku ke
arah sebaliknya.

#### 13.2.1 Satu hal yang perlu diputuskan pemilik modul

Artifact menuliskannya sebagai **satu** kotak, `NIK/No. RM`. Kontrak ini menyediakan **dua**
ruas terpisah. Keduanya dapat benar, tetapi bentuk layarnya berbeda:

| # | Bentuk | Konsekuensinya |
|---:|---|---|
| **A** | Dua ruas tetap terpisah; layar menampilkan **pilihan** `Cari menurut: NIK / No. RM` di samping satu kotak | Tegas dan dapat diaudit. Petugas tahu persis apa yang dicarinya. **Nol tebakan format** |
| B | Satu kotak; layar **menebak** dari bentuk isian — 16 digit dianggap NIK, selainnya No. RM | Satu kotak, tetapi tebakannya rapuh: No. RM 16 digit akan dibaca sebagai NIK dan hasilnya kosong tanpa sebab yang terlihat |
| C | Satu ruas baru yang mencocokkan **NIK atau No. RM** sekaligus di backend | Paling dekat dengan artifact, tetapi menduplikasi `medicalRecordNumber` yang sudah ada, dan dua ruas yang saling tumpang tindih akan membingungkan pemanggil berikutnya |

**Usul: A.** Ia menghindari tebakan format yang gagalnya tidak terlihat, dan nol menduplikasi
ruas yang sudah berjalan. Pilihan ada pada pemilik modul.

### 13.3 Ruas kedua — `dateCategory`

Ditambahkan pada **`LabMonitoringQuery`**.

| Ruas | Tipe | Bawaan |
|---|---|---|
| `dateCategory` | `LabDateCategory?` | Kosong berarti `OrderDate` |

**`LabDateCategory`** — enum baru, **dua** nilai:

| Nilai | Angka | Disaring pada | Sumber |
|---|---:|---|---|
| `OrderDate` | `1` | `RequestedAt ?? CreateDateTime` | Perilaku yang berjalan hari ini |
| `SamplingDate` | `2` | `LabSpecimen.CollectedAt` | `BE-LAB-21`; ruas tulisnya dibuka `r16` |

#### 13.3.1 Kompatibilitas: pemanggil lama tidak boleh berubah perilakunya

**Ruasnya opsional, dan kosong berarti `OrderDate`.** Ketiga menu Pemeriksaan yang berjalan hari
ini nol mengirimnya, sehingga keduanya menempuh cabang yang **persis sama** dengan hari ini.
Inilah butir DoD yang paling mudah dilanggar diam-diam, dan ia wajib dibuktikan terbalik saat
dibangun: muatan lama **tetap** menghasilkan baris yang sama.

#### 13.3.2 Aturan `SamplingDate` — satu pesanan, beberapa wadah

Satu pesanan dapat memiliki beberapa wadah dengan waktu pengambilan berbeda. Aturannya:

> Sebuah pesanan ikut tersaring bila **salah satu** wadahnya ber-`CollectedAt` di dalam rentang.

Pola ini **bukan baru** — ia persis aturan `SpecimenStatus` yang sudah berlaku pada DTO yang
sama, dan alasannya ditulis di sana. Memakai ulang aturan yang sudah dipahami petugas lebih baik
daripada memperkenalkan aturan kedua untuk perkara yang sama.

#### 13.3.3 `CollectedAt` kosong tidak pernah cocok — dan kenapa ini BERBEDA dari `r17`

Wadah yang belum dinyatakan waktu pengambilannya ber-`CollectedAt` **`null`**. Aturannya:
**baris itu tidak pernah cocok ke rentang mana pun** pada kategori `SamplingDate`. **Tidak ada
jatuh-tempo ke `CreateDateTime`.**

Ini **sengaja berbeda** dari `r17`, yang justru menyaring pada `PhysicallyReceivedAt ??
CreateDateTime`, dan perbedaannya ditulis terang supaya tidak terbaca sebagai ketidakkonsistenan:

| | `r17` — laporan penerimaan | `r18` — kategori periode |
|---|---|---|
| Pertanyaannya | *"Wadah apa saja yang masuk hari itu?"* | *"Pesanan mana yang **diambil sampelnya** dalam rentang ini?"* |
| Substitusi terlihat pembaca? | **Ya** — `FE-LAB-12` menandai terang-terangan baris yang waktu tibanya tidak pernah dicatat, beserta selisihnya | **Tidak** — hasilnya hanya daftar; baris bersubstitusi tidak dapat dibedakan |
| Akibat substitusi | Baris tetap terhitung, dan pembacanya tahu | Pesanan yang **tidak pernah diambil sampelnya** akan muncul sebagai *"diambil tanggal sekian"* |

Jatuh-tempo di sini akan menjawab pertanyaan yang tidak ditanyakan, dan salahnya **tidak terlihat
dari layar**. Itu kelas kesalahan yang sudah enam kali menimpa modul ini.

#### 13.3.4 `ExaminationDate` sengaja TIDAK ada pada enum

Artifact menawarkan **tiga** pilihan; yang ketiga adalah **Tanggal Pemeriksaan**. Ia **tidak
dicantumkan**, dan itu keputusan yang paling penting pada amandemen ini.

`LabExamination` hari ini punya 20 properti dan **nol** di antaranya waktu pemeriksaan —
diverifikasi ulang 2026-09-17. Mencantumkan nilai enum yang tidak punya kolom pendukung berarti
mendirikan **pilihan yang tidak menuju ke mana-mana**: layar menawarkannya, petugas memilihnya,
dan daftarnya kosong atau salah tanpa satu pun galat.

**Itu persis pola yang sudah enam kali menimpa modul ini** — sesuatu yang berdiri tanpa
pasangannya dan nol menimbulkan galat sampai seseorang membutuhkannya. Nilai `ExaminationDate`
masuk **bersama** kolomnya, pada amandemen tersendiri, ketika `S4` terbuka.

**Akibatnya pada layar, ditulis supaya tidak ditemukan belakangan:** pilihan Kategori Periode
memuat **dua** butir, bukan tiga. Bila yang ketiga wajib terlihat sebagai penanda arah, ia
ditampilkan **nonaktif beserta alasannya** — bukan aktif dan kosong.

### 13.4 Validasi

Satu aturan baru pada `LAB-VAL-v1`:

| ID | Aturan | Kode | Ditegakkan oleh |
|---|---|---|---|
| `VAL-76` | `dateCategory` wajib salah satu nilai yang dikenal | `400` | **Pengikatan query ASP.NET Core**, bukan penjaga di controller |

**Penegaknya diperiksa, bukan diasumsikan — dan hasilnya membalik rancangan awal.** Penjaga
`Enum.IsDefined` sempat ditulis di controller, lalu dibuktikan **tidak pernah tercapai**:
pengikatan query menjalankan pemeriksaan yang sama lebih dulu, sehingga `?dateCategory=99`
maupun `=0` sudah ditolak sebelum satu baris controller pun berjalan. Penjaganya **dicabut** —
penjaga yang tidak pernah tercapai terbaca seolah menjadi penegaknya, dan pesannya akan
dipelihara orang tanpa pernah sampai ke siapa pun.

**Bentuk jawaban yang benar-benar diterima pemanggil**, dibaca apa adanya dari aplikasi yang
berjalan pada 2026-09-17:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "DateCategory": ["The value '99' is invalid."] }
}
```

> **Satu selisih dilaporkan, tidak diperbaiki di sini.** Bentuk itu adalah `ProblemDetails`
> bawaan framework, **bukan** amplop `ApiResponse` yang dipakai seluruh jawaban modul ini, dan
> pesannya berbahasa Inggris. Selisih ini **berlaku bagi setiap ruas enum pada query string di
> seluruh aplikasi**, bukan hanya ruas ini — menyeragamkannya adalah keputusan tingkat aplikasi
> di luar cakupan amandemen ini. Yang perlu diketahui sisi layar: nilai di luar daftar **ditolak**
> dengan benar, tetapi pesannya tidak siap ditampilkan apa adanya kepada petugas. Layar memang
> tidak pernah mengirimkannya — pilihannya datang dari daftar tertutup.

**Nol aturan baru untuk `identityNumber`** — ia dirapikan dan diabaikan bila kosong, persis
`medicalRecordNumber`.

> **Satu catatan teknis yang pernah menelan biaya.** `Program.cs` **nol** mendaftarkan
> `JsonStringEnumConverter`, sehingga enum pada **body** JSON hanya terbaca sebagai angka —
> temuan `FE-LAB-13`. `dateCategory` adalah ruas **query string**, dan pengikatan query mengenali
> **nama**; `?dateCategory=SamplingDate` sah. Ditulis di sini supaya tidak diperdebatkan ulang
> saat dibangun.

### 13.4b Cacat yang sudah ada, ditemukan saat amandemen ini diverifikasi

**Penyaring tanggal pada ketiga layar Pemeriksaan menjawab `500`, bukan daftar** — dan sudah
begitu sebelum amandemen ini. Ditemukan 2026-09-17 ketika `dateCategory` diuji terhadap aplikasi
yang benar-benar berjalan; **cabang `OrderDate` yang tidak disentuh `r18` gagal identik**,
sehingga ia bukan regresi amandemen ini.

| Hal | Temuan |
|---|---|
| Yang dikirim layar | `YYYY-MM-DD` apa adanya — `FilterDatePicker` menghasilkan bentuk itu, dan `cleanParams` hanya membuang nilai kosong |
| Yang dikontrakkan | `Type = "date"`, `Example = "2026-09-01"` — **bentuk itu memang kontraknya** |
| Yang terjadi | Nilai tanpa zona terikat `DateTimeKind.Unspecified`; Npgsql **menolak** menulisnya ke `timestamp with time zone` |
| Jawabannya | `500 Terjadi kesalahan pada server.` |

**Dua hal diperbaiki sekaligus, dan yang kedua tidak akan terlihat tanpa yang pertama.**

1. **Penormalan zona.** Nilai tanpa zona dibaca sebagai **jam dinding WIB** — bukan UTC — karena
   itulah yang dimaksud petugas ketika mengetik satu tanggal. Ditempatkan pada
   `AppDateTimeHelper.ToUtc`, bukan disalin ke controller.
2. **Akhir rentang dinaikkan ke penghabisan hari.** `LAB-DEC-071` menetapkan pembandingnya
   **inklusif** justru supaya pencarian **satu hari** mungkin. Tanpa ini,
   `startDate=2026-09-16&endDate=2026-09-16` berarti 00:00 sampai 00:00 dan mengembalikan **nol
   baris** — persis kegagalan yang keputusan itu tulis untuk dicegah. Hanya nilai yang jamnya
   tepat tengah malam yang dinaikkan; nilai yang membawa jam sendiri tidak disentuh.

Terbukti sesudah perbaikan, dengan format polos yang **persis** dikirim layar:

| Pencarian satu hari | Hasil |
|---|---:|
| `OrderDate` 2026-09-09 | 3 baris |
| `OrderDate` 2026-09-16 | 1 baris |
| `SamplingDate` 2026-09-09 | 3 baris |
| `SamplingDate` 2026-09-16 | **0 baris** — benar; pesanan hari itu nol wadah terambil |

> **Cakupan perbaikan pertama hanya grup `Lab Monitoring`;** grup lain dicatat sebagai pekerjaan
> tersendiri, bukan diperbaiki diam-diam di luar cakupan. **Pemeriksaan itu dijalankan pada hari
> yang sama — lihat 13.4c.**

### 13.4c Pemeriksaan susulan — cacat yang sama ternyata mengenai lima endpoint lain

Dijalankan 2026-09-17 sebagai penutup utang 13.4b. **Setiap** ruas tanggal pada grup Laboratorium
diprobe dengan bentuk polos `YYYY-MM-DD` terhadap aplikasi yang berjalan.

| Endpoint | Sebelum | Sesudah |
|---|---|---|
| `GET /lab-orders` | **`500`** | `200` |
| `GET /lab-orders/summary` | **`500`** | `200` |
| `GET /lab-specimens` | **`500`** | `200` |
| `GET /lab-specimens/summary` | **`500`** | `200` |
| `GET /lab-specimen-types/other-usage` | **`500`** | `200` |
| `GET /lab-monitoring/*` | sudah diperbaiki 13.4b | `200` |

> **Satu negatif palsu dicatat supaya caranya tidak ditiru.** Putaran pertama menyimpulkan
> `lab-specimen-types` **selamat**, padahal yang diprobe adalah `/summary` — endpoint yang
> **nol menerima** ruas tanggal, sehingga parameternya diabaikan dan jawabannya `200` tanpa
> membuktikan apa pun. Endpoint yang sebenarnya, `/other-usage`, ternyata ikut terkena.
> **Probe yang menjawab `200` karena tidak membaca masukannya terlihat persis sama dengan probe
> yang benar-benar lulus.**

**Aturannya dipindah ke satu tempat, bukan disalin enam kali.** `LabQueryDateRange` memegang
penormalan zona dan kenaikan akhir hari; keenam pemanggilnya menyebut nama yang sama. Enam
salinan aturan yang sama pasti bercabang, dan cabangnya **tidak menimbulkan galat** — hanya
tanggal yang salah pada satu layar dan benar pada layar lain.

**Dibuktikan isinya, bukan hanya kode statusnya:** pencarian satu hari pada `lab-orders`
mengembalikan 3, 2, dan 3 baris untuk 09-09, 09-14, dan 09-16 — berjumlah **8**, yaitu seluruh
pesanan aktif. Bentuk polos dan bentuk `...Z` menghasilkan angka yang sama pada data ini.

> **Keduanya bukan rentang yang identik, dan itu disengaja.** Bentuk polos berarti hari kalender
> **WIB**; bentuk `...Z` dihormati apa adanya sebagai UTC. Keduanya kebetulan sama di sini karena
> barisnya jauh dari batas hari. Pemanggil yang sudah mengirim `...Z` karena itu **nol berubah
> perilakunya**.

### 13.5 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint | **Nol berubah.** Keduanya ruas pada DTO permintaan yang sudah ada |
| Ruas respons | **Nol.** Tidak ada satu pun ruas baru dikembalikan |
| Nilai enum yang sudah ada | **Nol bergeser.** `LabDateCategory` enum **baru**, bukan sisipan ke enum lama |
| Pemanggil lama | **Nol diketatkan.** Kedua ruas opsional; kosong berarti perilaku hari ini |
| Permission | **Nol** resource baru. Memakai ulang `LabOrder : Read` |
| Migration | **Nol.** `MstPatient.IdentityNumber` dan `LabSpecimen.CollectedAt` keduanya sudah berdiri |

### 13.6 Traceability

| Butir | Menurunkan | Menutup |
|---|---|---|
| `identityNumber` | `BR-50` butir 1; `LAB-DEC-065` | `REC3-NEW-003` |
| `dateCategory` | `BR-50` butir 1 | `REC3-NEW-002` **sebagian** — dua dari tiga pilihan |

`REC3-NEW-002` **tidak** tertutup penuh, dan itu ditulis terang: pilihan ketiga menunggu `S4`.

### 13.7 Keputusan pemilik modul — 2026-09-17

| # | Pertanyaan | Keputusan |
|---:|---|---|
| 1 | Bentuk penyaring NIK/No. RM | **A** — dua ruas tetap terpisah; layar menampilkan pilihan `Cari menurut: NIK / No. RM` di samping satu kotak. Nol tebakan format |
| 2 | Kategori Periode dua pilihan sekarang, atau tunggu `S4` | **Dua sekarang.** Pilihan ketiga **tidak** ditampilkan sama sekali — bukan ditampilkan nonaktif — sampai kolomnya ada |

---

## 14. Amandemen `r19` — Gender pasien pada daftar pantau, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif.** Satu ruas respons. Nol endpoint, nol ruas permintaan, nol permission, nol migration.

### 14.1 Kenapa amandemen ini ada — dan koreksi atas catatan sebelumnya

`REC3-NEW-010` sempat dicatat sebagai **"kewenangan UI, tidak menyentuh kontrak backend"**.
Pemeriksaan source 2026-09-17 membantahnya: **`LabMonitoringItemResponse` nol membawa gender**,
dan penelusuran seluruh DTO Laboratorium hanya menemukannya pada
`LabPatientRegistrationDtos.cs` — jalur pendaftaran, bukan daftar pantau.

Ikon gender karena itu **tidak dapat dibangun dari sisi layar saja**. Catatan lamanya keliru
karena mengandaikan datanya sudah sampai; ia tidak.

### 14.2 Ruas

Ditambahkan pada **`LabMonitoringItemResponse`**.

| Ruas | Tipe | Nilai |
|---|---|---|
| `gender` | `string?` | `Male`, `Female`, `Unknown`, `NotDisclosed`, atau `null` |

**Bentuknya mengikuti ruas enum lain pada DTO yang sama** — `orderStatus`, `encounterType`, dan
`paymentType` seluruhnya `string` berisi **nama enum**, dihasilkan `.ToString()`. Nol pola baru
diperkenalkan.

**`null` tetap mungkin dan bukan kelalaian:** `MstPatient.Gender` nullable, dan pesanan tanpa
kunjungan tidak punya pasien yang dapat dibaca.

### 14.3 Empat keadaan, tiga tampilan — keputusan pemilik modul

Artifact hanya menyebut **dua** warna: biru/navy untuk laki-laki, pink untuk perempuan. Ia
**diam** soal dua nilai enum lainnya dan soal `null`. Kediaman itu tidak ditebak.

| Nilai | Tampilan | Label aksesibel |
|---|---|---|
| `Male` | Ikon **biru/navy** | Laki-laki |
| `Female` | Ikon **pink** | Perempuan |
| `Unknown` / `null` | Ikon **netral abu-abu** | Gender tidak diketahui |
| `NotDisclosed` | Ikon **netral abu-abu** | Gender tidak diinformasikan |

**Kenapa bukan "tanpa ikon".** Baris tanpa ikon tidak dapat dibedakan dari baris yang ikonnya
gagal dimuat — petugas tidak tahu apakah datanya memang kosong atau layarnya bermasalah.

**Kenapa bukan tanda tanya.** `NotDisclosed` adalah pilihan **sadar** pasien, bukan pengisian
yang kurang. Tanda tanya membacanya sebagai kekurangan data; keduanya hal yang berbeda.
Warnanya disamakan karena keduanya sama-sama "bukan laki-laki/perempuan yang dapat ditampilkan",
tetapi **labelnya dibedakan** sehingga perbedaannya tetap terbaca pembaca layar dan tooltip.

### 14.4 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint | **Nol berubah** |
| Ruas yang sudah ada | **Nol berubah**; `gender` murni tambahan |
| Pemanggil lama | **Nol diketatkan** — ruas baru pada respons diabaikan pemanggil yang tidak membacanya |
| Permission | **Nol** resource baru |
| Migration | **Nol.** `MstPatient.Gender` sudah berdiri |

### 14.5 Traceability

| Butir | Menurunkan | Menutup |
|---|---|---|
| `gender` | `BR-50` bagian 5.3 baris kolom Pasien | `REC3-NEW-010` |

> **Cakupannya ketiga layar Pemeriksaan, bukan Menu Hasil.** Kolom Pasien pada artifact adalah
> kolom **Datatable Hasil** (`S17`), yang belum ada. Karena `LAB-DEC-070` menetapkan Menu Hasil
> mengikuti pola **tiga daftar sejajar** yang sama, ruas ini berdiri pada DTO yang kelak
> dipakainya — dan ketiga layar Pemeriksaan memperolehnya sekarang.

---

## 15. Amandemen `r20` — Golongan darah pada daftar pantau, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif.** Satu ruas respons. Nol endpoint, nol ruas permintaan, nol permission, nol migration.

### 15.1 Kenapa amandemen ini ada

`REC3-NEW-009` dipindahkan ke **Rilis 1** atas keputusan pemilik modul 2026-09-17, mengamandemen
penempatan `LAB-DEC-030`. Dari ketiga dokumennya, **Label Goldar** ditempel pada tube berisi
sampling pasien dan — atas keputusan pemilik modul pada tanggal yang sama — **menampilkan
golongan darahnya**.

Artifact sendiri hanya menulis *"informasi utama pasien"* untuk label ini dan **tidak menyebut
golongan darah**, walaupun namanya menyebutnya. Kediaman itu tidak ditebak: pemilik modul
memutuskan golongan darahnya ikut, karena label tube tanpa golongan darah sulit dibedakan
gunanya dari Label Lab.

`MstPatient.BloodType` **sudah berdiri**; yang tidak ada adalah jalannya ke layar.

### 15.2 Ruas

Ditambahkan pada **`LabMonitoringItemResponse`**.

| Ruas | Tipe | Nilai |
|---|---|---|
| `bloodType` | `string?` | `APositive`, `ANegative`, `BPositive`, `BNegative`, `ABPositive`, `ABNegative`, `OPositive`, `ONegative`, `Unknown`, `NotDisclosed`, atau `null` |

**Ditempatkan bersama `gender` dan `patientName`, bukan pada detail pesanan.** Dokumen cetak
mengambil identitas pasien dari **baris daftar**; detail hanya dipanggil untuk dua hal yang tidak
dimiliki baris — nama pembuat order dan daftar pemeriksaan terpesan (`r15`). Menempatkan
golongan darah di detail berarti label tube sebesar 50×25 mm memaksa satu panggilan tambahan
untuk satu kata.

**Bentuknya nama enum**, mengikuti `orderStatus`, `encounterType`, `paymentType`, dan `gender`
pada DTO yang sama. Nol pola baru.

> **`MstPatient.BloodType` non-nullable dan berbawaan `Unknown`**, tetapi ruas ini tetap `string?`
> karena pesanan tanpa kunjungan nol punya pasien yang dapat dibaca. Layar memperlakukan `null`
> sama dengan `Unknown`.

### 15.3 Singkatannya milik layar, bukan kontrak

Kontrak mengirim **nama enum**; `A+` dan `O−` dibentuk layar. Alasannya: singkatan adalah
keputusan tampilan yang berbeda per media — label tube 50×25 mm menuntut `A+`, sedangkan layar
dan Nota Lab masih muat menuliskan `A Positif`. Mengirim singkatannya dari backend mengunci
keduanya pada satu bentuk.

**`Unknown`, `NotDisclosed`, dan `null` ditampilkan sebagai tanda pisah beserta katanya, bukan
dikosongkan.** Label tube yang kosong pada bagian golongan darah tidak dapat dibedakan dari label
yang tercetak tidak sempurna — dan ini label yang menempel pada spesimen pasien.

### 15.4 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint | **Nol berubah** |
| Ruas yang sudah ada | **Nol berubah** |
| Pemanggil lama | **Nol diketatkan** — ruas baru pada respons diabaikan pemanggil yang tidak membacanya |
| Permission | **Nol** resource baru |
| Migration | **Nol.** `MstPatient.BloodType` sudah berdiri |

### 15.5 Traceability

| Butir | Menurunkan | Menutup |
|---|---|---|
| `bloodType` | `BR-50` bagian 5.5 Label Goldar; `LAB-DEC-030` sebagaimana diamandemen 2026-09-17 | Bagian `REC3-NEW-009` yang menuntut golongan darah |

---

## 16. Amandemen `r21` — Pengisian hasil pemeriksaan, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17,
menurunkan `LAB-DEC-005` di bawah pemecahan slice `LAB-DEC-076`.

**Satu endpoint tulis baru.** Nol endpoint yang sudah ada berubah.

### 16.1 Batas yang paling penting pada amandemen ini

**Endpoint ini mengisi hasil. Ia tidak memvalidasi, tidak merilis, tidak menandai nilai kritis,
dan tidak mengoreksi.** Keempatnya tertahan `LAB-SIGN-001` lewat `LAB-DEC-003`, `LAB-DEC-004`,
dan `LAB-DEC-007`.

**Nol status hasil diperkenalkan.** `LabExaminationStatus` tetap berisi empat nilainya yang lama,
dan komentar pada enum itu — yang sudah menyatakan `Pending`/`InProcess`/`Completed`/
`Validated`/`Released` sengaja ditahan — **tetap berlaku apa adanya**.

> *"Hasil sudah diisi"* dibaca dari `resultEnteredAt != null`. Itu **fakta yang tercatat**, bukan
> **janji tentang apa yang terjadi berikutnya** — dan perbedaan itu persis yang memisahkan `S4a`
> dari `S4`.

### 16.2 Endpoint

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `PUT` | `/{id}/result` | Mengisi atau memperbaiki hasil yang **belum** divalidasi | `LabExamination : Update` | `LabExaminationResultRequest` | `ApiResponse<LabExaminationResultResponse>` |

**Memakai ulang `LabExamination : Update`, bukan resource baru.** Selama validasi dan rilis belum
ada, memecah izin pengisian dari izin pemeriksaan lain berarti menetapkan pembagian wewenang yang
justru menunggu jawaban `LAB-SIGN-001`.

**`LabExaminationResultRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `resultNumeric` | `decimal?` | Diisi **hanya** bila bentuk hasilnya `Numeric` |
| `resultOptionId` | `Guid?` | Diisi **hanya** bila bentuk hasilnya `Choice`; wajib menunjuk `LabValueOption` milik batas nilai yang berlaku |
| `examinedAt` | `DateTime?` | **Kapan pemeriksaannya dikerjakan.** Boleh kosong; bila kosong diisi waktu sekarang |

**Yang sengaja TIDAK diterima:** satuan, batas nilai, waktu pengetikan, dan pelakunya.
Keempatnya **diturunkan server** — satuan dan batas dari `LabValueBound` yang berlaku, waktu dan
pelaku dari sesi. Menerimanya dari pemanggil berarti mengizinkan hasil mengaku diperiksa dengan
batas yang tidak pernah berlaku baginya.

### 16.3 Validasi

| ID | Aturan | Kode |
|---|---|---|
| `VAL-77` | Pemeriksaan wajib ada dan belum terhapus | `404` |
| `VAL-78` | Pemeriksaan yang `Voided` atau `Cancelled` tidak dapat diisi hasilnya | `409` |
| `VAL-79` | Bentuk hasilnya wajib punya batas nilai yang berlaku bagi pemeriksaan itu | `422` |
| `VAL-80` | Bentuk `Numeric` menuntut `resultNumeric` dan **menolak** `resultOptionId`; bentuk `Choice` sebaliknya | `422` |
| `VAL-81` | `resultOptionId` wajib milik batas nilai yang berlaku, bukan pilihan dari pemeriksaan lain | `422` |
| `VAL-82` | `examinedAt` **tidak boleh di masa depan** | `422` |

**`VAL-82` mengikuti `LAB-DEC-064`** yang sudah melarang tanggal masa depan pada penyaring —
aturan yang sama, diterapkan pada waktu kejadian. Pemeriksaan yang mengaku dikerjakan besok
adalah data yang salah, dan salahnya baru ketahuan ketika laporannya dibaca.

### 16.4 Batas nilai dipilih server, dan snapshot-nya disimpan

`LabValueBound` dibedakan menurut **jenis kelamin** dan **kelompok umur** (`LAB-DEC-018`), jadi
satu jenis pemeriksaan dapat punya beberapa baris batas. Server memilih baris yang berlaku bagi
pasien pemeriksaan itu, lalu menyimpan **penunjuknya** (`resultValueBoundId`) beserta **satuannya**
(`resultUnitSnapshot`).

**Tanpa ini, hasil lama berubah artinya ketika batasnya diperbarui.** Kalium 3,4 yang hari ini di
bawah normal dapat menjadi normal besok bila batasnya digeser — dan perubahan itu berlaku surut
pada hasil yang sudah tercetak.

### 16.5 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint yang sudah ada | **Nol berubah** |
| Nilai enum | **Nol bertambah** — `LabExaminationStatus` tidak disentuh |
| Permission | **Nol** resource baru |
| Migration | **Satu**, aditif — tujuh kolom nullable pada `LabExamination`; ketujuh baris lama utuh |

---

## 17. Amandemen `r22` — Jalur baca pengisian hasil, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Aditif.** Satu endpoint baca baru dan dua ruas pada daftar kerja. Nol endpoint yang sudah ada
berubah bentuk maupun perilakunya.

### 17.1 Kenapa amandemen ini ada

`r21` membuka jalur **tulis** hasil, tetapi layar tidak dapat memakainya tanpa mengetahui **bentuk
hasil** pemeriksaan itu lebih dulu: kotak angka untuk `Numeric`, daftar pilihan untuk `Choice`.
Bentuk itu ditentukan `LabValueBound` yang berlaku bagi **pasien tertentu** — dibedakan jenis
kelamin dan kelompok umur — sehingga layar tidak dapat menurunkannya sendiri dari jenis
pemeriksaan saja.

**Menebaknya berarti menampilkan kotak angka untuk pemeriksaan yang hanya menerima pilihan**, dan
petugas baru mengetahuinya sesudah `422` datang.

### 17.2 Endpoint

| Method | Path | Kegunaan | Hak akses | Response |
|---|---|---|---|---|
| `GET` | `/lab-examinations/{id}/result` | Bentuk hasil yang berlaku, batas rujukannya, pilihan yang sah, dan hasil yang sudah terisi | `LabExamination : Read` | `ApiResponse<LabExaminationResultFormResponse>` |

**Batas yang berlaku dipilih server dengan aturan yang sama persis** seperti pada `r21` — yang
paling khusus menang. Satu jalur pemilihan, dipakai baca maupun tulis; dua salinan aturan yang
sama pasti bercabang, dan cabangnya membuat layar menampilkan rujukan yang berbeda dari yang
dipakai menilai hasilnya.

**`LabExaminationResultFormResponse`**

| Ruas | Tipe | Keterangan |
|---|---|---|
| `resultForm` | `string` | `Numeric` atau `Choice` |
| `unit`, `normalLow`, `normalHigh` | — | **Rujukan yang ditampilkan kepada analis** saat mengetik |
| `options[]` | daftar | Hanya terisi pada `Choice`: `id`, `optionName`, `isOutOfReference` |
| `resultNumeric`, `resultOptionId`, `examinedAt`, `resultEnteredAt` | — | Hasil yang **sudah** terisi, supaya layar dapat menampilkan dan memperbaikinya |
| `canEnterResult` | `bool` | `false` bila pemeriksaannya `Voided`/`Cancelled` atau nol punya batas nilai |

> **`criticalLow` dan `criticalHigh` sengaja TIDAK dikembalikan.** Batas kritis adalah
> `LAB-DEC-004`, yang tertahan `LAB-SIGN-001`. Mengirimkannya akan mengundang layar menandai
> nilai kritis — dan penandaan itu menjanjikan alur pelaporan yang belum diputuskan pihak klinis.

### 17.3 Dua ruas pada daftar kerja

Ditambahkan pada **`LabWorklistItemResponse`**: `examinedAt` dan `resultEnteredAt`.

**Tanpa keduanya, daftar kerja tidak dapat membedakan pemeriksaan yang sudah diisi dari yang
belum** — dan analis akan mengetik ulang hasil yang sudah ada tanpa satu pun tanda.

Keduanya **waktu, bukan status**. Disiplin `r21` tetap berlaku: yang dikirim adalah **apa yang
tercatat**, bukan **apa yang terjadi berikutnya**.

### 17.4 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint yang sudah ada | **Nol berubah** |
| Pemanggil lama | **Nol diketatkan** — dua ruas baru pada respons diabaikan yang tidak membacanya |
| Permission | **Nol** resource baru; memakai ulang `LabExamination : Read` |
| Migration | **Nol** |

---

## 18. Amandemen `r23` — Pilihan ketiga Kategori Periode, 2026-09-17

**Status `approved`**, disetujui Yoga Aji Pratama selaku pemilik modul pada 2026-09-17.

**Satu nilai enum baru.** Nol endpoint, nol ruas, nol permission, nol migration.

### 18.1 Kenapa sekarang, padahal `r18` menolaknya

`r18` menolak mencantumkan `ExaminationDate` dengan alasan yang ditulis terang: `LabExamination`
nol punya kolom waktu pemeriksaan, sehingga mencantumkannya berarti mendirikan **pilihan yang
tidak menuju ke mana-mana** — layar menawarkannya, petugas memilihnya, dan daftarnya kosong tanpa
satu pun galat.

**Kedua syarat itu kini terpenuhi:**

| Syarat | Dipenuhi oleh |
|---|---|
| Kolomnya ada | `LabExamination.ExaminedAt` — `r21`, migration `AddLabExaminationResultEntry` |
| **Ada yang mengisinya** | `PUT /lab-examinations/{id}/result` (`r21`) beserta layar pengisiannya (`r22`) |

Syarat kedua yang menentukan. Kolom tanpa penulis adalah persis kesalahan `BE-EXT-04`, dan
mencantumkan pilihannya saat itu akan mengulangnya dari sisi yang berbeda.

> **Penjagaan `r18` bekerja sebagaimana dirancang.** Uji unit dan pemeriksaan layar yang mengunci
> **ketiadaan** pilihan ketiga adalah gerbangnya — dan gerbang itu baru dibuka sekarang, bukan
> dicabut diam-diam. Keduanya diperbarui bersama amandemen ini, dan perubahannya sendiri yang
> menjadi bukti bahwa prasyaratnya berubah.

### 18.2 Nilai

`LabDateCategory` memperoleh nilai ketiga:

| Nilai | Angka | Disaring pada |
|---|---:|---|
| `OrderDate` | `1` | `RequestedAt ?? CreateDateTime` |
| `SamplingDate` | `2` | `LabSpecimen.CollectedAt` |
| **`ExaminationDate`** | **`3`** | **`LabExamination.ExaminedAt`** |

**Nilai lama nol bergeser**, sehingga pemanggil yang mengirim `1` atau `2` — maupun namanya —
memperoleh perilaku yang persis sama.

### 18.3 Aturannya sama dengan `SamplingDate`, dan itu disengaja

> Sebuah pesanan ikut tersaring bila **salah satu** pemeriksaannya ber-`ExaminedAt` di dalam
> rentang.

Satu pesanan dapat memuat beberapa pemeriksaan yang dikerjakan pada waktu berbeda — elektrolit
pagi, kultur sore. Pola ini sudah dipakai `SamplingDate` dan penyaring status wadah pada DTO yang
sama; memperkenalkan aturan kedua untuk perkara yang sama hanya akan membuat dua penyaring
bertetangga berperilaku berbeda tanpa sebab yang terbaca.

**`ExaminedAt` kosong tidak pernah cocok, dan tidak jatuh-tempo ke waktu mana pun.** Sebab yang
sama dengan `CollectedAt` pada `r18` bagian 13.3.3: pertanyaannya *"pesanan mana yang
**dikerjakan** dalam rentang ini"*, dan pemeriksaan yang belum dikerjakan bukan bagian dari
jawabannya.

### 18.4 Dampak kompatibilitas

| Yang dinilai | Hasil |
|---|---|
| Endpoint | **Nol berubah** |
| Nilai enum yang sudah ada | **Nol bergeser** — `ExaminationDate` disisipkan sebagai `3`, bukan menggeser yang lain |
| Pemanggil lama | **Nol diketatkan** — ruasnya tetap opsional dan bawaannya tetap `OrderDate` |
| Permission, migration | **Nol** |

### 18.5 Traceability

Menutup **`REC3-NEW-002` sepenuhnya**. Ketiga pilihan yang artifact tawarkan kini berdiri, dan
ketiganya punya sumber data yang benar-benar terisi.

---

## 19. Amandemen `r24` — Pengisian hasil Mikrobiologi dan Patologi Anatomi, 2026-09-18

> ### ✅ STATUS: `approved` — 2026-09-18
>
> Disetujui **Yoga Aji Pratama** selaku pemilik modul pada 2026-09-18, bersama `LAB-VAL-v1` `r7`
> dan `LAB-PERM-v1` revision 6.
>
> | Field | Nilai |
> |---|---|
> | `contract_version` | `LAB-API-v1` |
> | Revision | `r24` |
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-18 |
> | `input_revision` | decisions rev 44; `LAB-RCG-001-r7`; `LAB-DA-001` rev 6 |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` |
> | Dampak kompatibilitas | **Aditif.** Nol endpoint yang sudah ada berubah; nol ruas yang sudah ada bergeser |
>
> **Label `Rencana (belum tersedia)` pada tabel di bawah tetap berlaku apa adanya.** Ia menyatakan
> endpointnya **belum ada di kode**, bukan bahwa kontraknya belum disetujui. Keduanya hal yang
> berbeda, dan label itu baru dicabut ketika task pembangunannya selesai.

Menurunkan `LAB-DEC-027` (BR-23), `LAB-DEC-084`, `LAB-DEC-080`, dan `LAB-DEC-081`.

### 19.1 Batas yang paling penting pada amandemen ini

Sama seperti `r21`, dan perlu diulang karena scope-nya persis sekelas:

**Seluruh endpoint di bawah mengisi hasil. Nol di antaranya memvalidasi, merilis, menandai nilai
kritis, atau mengoreksi hasil yang sudah dirilis.** Keempatnya milik `S4`, `S4d`, `S4e`, dan
`S6` — dan ketiga slice validasi masih tertahan `DEC-LAB-011`.

**Nol status hasil diperkenalkan** (`LAB-DEC-080`, ditegakkan `INV-29`). *"Hasil sudah diisi"*
tetap dibaca dari `resultEnteredAt != null`.

**Nol penanda `Definitif`** (`LAB-DEC-081`). **Nol penilaian kritis otomatis** (`INV-28`) — BR-23
menyatakan bakteri resisten dan kesimpulan patologi adalah penilaian klinis, bukan perbandingan
angka.

### 19.2 Endpoint — hasil Mikrobiologi (`S4b`)

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

`[Tags("Health Services / Laboratory Management / Lab Examination")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `PUT` | `/{id}/result/microbiology` | Mengisi status temuan beserta seluruh isolat dan kepekaannya sekaligus | `LabExamination : Update` | `LabMicrobiologyResultRequest` | `ApiResponse<LabMicrobiologyResultResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/result/microbiology` | Membaca hasil mikrobiologi yang sudah diisi | `LabExamination : Read` | — | `ApiResponse<LabMicrobiologyResultResponse>` | **Rencana (belum tersedia)** |

> **Kenapa satu `PUT` utuh, bukan endpoint terpisah per isolat.** Isolat dan kepekaannya adalah
> **isi sebuah hasil**, bukan benda yang berdiri sendiri — `LAB-DA-001` menempatkan keduanya di
> dalam `AGG-LAB-01` lewat pemeriksaan. Endpoint `POST /isolates` tersendiri akan membuat separuh
> hasil dapat tersimpan tanpa separuh lainnya, dan itu persis batas konsistensi yang dilindungi
> aggregate. Mengganti seluruh isi dalam satu panggilan juga membuatnya **idempoten** — pola yang
> sama dengan `PUT /{id}/result` pada `r21`.

**`LabMicrobiologyResultRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `microbiologyFinding` | `LabMicrobiologyFinding` | **Wajib.** `Normal` / `Positive` / `Negative`. **Status TEMUAN, bukan status lifecycle** |
| `examinedAt` | `DateTime?` | Kapan pemeriksaannya dikerjakan; bila kosong diisi waktu sekarang |
| `isolates` | `LabMicrobiologyIsolateRequest[]` | Boleh **kosong** — nol pertumbuhan adalah hasil yang sah |

**`LabMicrobiologyIsolateRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labOrganismId` | `Guid` | **Wajib**, menunjuk `LabOrganism` yang aktif. Pengetikan bebas **ditolak** (`INV-30`) |
| `note` | `string?` | Maks 500 |
| `susceptibilities` | `LabIsolateSusceptibilityRequest[]` | Boleh kosong |

**`LabIsolateSusceptibilityRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labAntibioticId` | `Guid` | **Wajib**, menunjuk `LabAntibiotic` yang aktif |
| `concentration` | `decimal?` | Kadar; opsional |
| `zoneDiameterMm` | `int?` | Lebar zona hambat dalam milimeter; opsional |
| `result` | `LabSusceptibilityResult` | **Wajib.** `Resistant` / `Intermediate` / `Sensitive` |

**Yang sengaja TIDAK diterima:** nama organisme, nama antibiotik, waktu pengetikan, dan
pelakunya. Nama **diturunkan server** dari data induk lalu disimpan sebagai snapshot; waktu dan
pelaku dari sesi. Menerimanya dari pemanggil berarti mengizinkan hasil menyebut kuman yang tidak
ada di daftar mana pun.

### 19.3 Endpoint — hasil Patologi Anatomi (`S4c`)

> ### ⚠ BAGIAN INI `superseded` — 2026-09-18 sore, pada hari ia disetujui
>
> Bukti lapangan `LAB-EVD-003` datang beberapa jam sesudah `r24` disetujui, dan amendment pass
> putaran 8 mengubah **tiga hal yang menjadi dasar bagian ini**:
>
> | Keputusan | Yang berubah |
> |---|---|
> | `LAB-DEC-085` | Hasil Patologi Anatomi melekat pada **order**, bukan pada pemeriksaan. Path `/lab-examinations/{id}/result/pathology` **salah alamat** |
> | `LAB-DEC-086` | Ruas hasilnya **bukan tiga kolom tetap**, melainkan nilai per parameter dari data induk — dan ada **15** parameter, bukan 3 |
> | `LAB-DEC-088` | Bertambah `Simpan Final` dan `Reopen`, dicatat sebagai fakta `FinalizedAt`/`FinalizedByUserId` |
>
> **Bagian 19.2 hasil Mikrobiologi dan bagian 19.4 data induk TIDAK terdampak** dan tetap
> `approved` — artifact itu nol membahas Mikrobiologi.
>
> **Amandemen `r25` dibutuhkan sebelum bagian ini dibangun.** Ia belum ditulis. `BE-LAB-46` dan
> `FE-LAB-25` dibekukan sampai itu selesai dan disetujui.
>
> Isi di bawah dipertahankan apa adanya sebagai jejak — **bukan** sebagai kontrak yang berlaku.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `PUT` | `/{id}/result/pathology` | Mengisi laporan makroskopik, mikroskopik, dan kesimpulan | `LabExamination : Update` | `LabPathologyResultRequest` | `ApiResponse<LabPathologyResultResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/result/pathology` | Membaca laporan yang sudah diisi | `LabExamination : Read` | — | `ApiResponse<LabPathologyResultResponse>` | **Rencana (belum tersedia)** |

**`LabPathologyResultRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `macroscopic` | `string` | **Wajib**, maks 4000 |
| `microscopic` | `string` | **Wajib**, maks 4000 |
| `conclusion` | `string` | **Wajib**, maks 4000 |
| `examinedAt` | `DateTime?` | Bila kosong diisi waktu sekarang |

> **Ketiganya wajib, dan itu bukan pilihan desain melainkan `INV-25`** yang diturunkan langsung
> dari BR-23 aturan turunan butir 3. Laporan dengan mikroskopik terisi tetapi kesimpulan kosong
> **ditolak**, bukan disimpan sebagai draft — sebab laporan patologi tanpa kesimpulan tidak dapat
> dipakai dokter untuk memutuskan apa pun.
>
> **Gambar contoh TIDAK ada pada amandemen ini.** Ia menunggu `DEC-LAB-016`, keputusan privasi
> penyimpanan berkas klinis.

### 19.4 Endpoint — dua data induk baru (`LAB-DEC-084`)

`[Tags("Health Services / Laboratory Management / Lab Organism")]`
Base URL: `api/v1/health-services/laboratory-management/lab-organisms`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/` | Daftar organisme, ber-pagination dan penyaring aktif | `LabOrganism : Read` | **Tersedia** — `BE-LAB-44` |
| `GET` | `/options` | Daftar ringkas untuk pilihan di layar | `LabOrganism : Read` | **Tersedia** — `BE-LAB-44` |
| `POST` | `/` | Menambah organisme | `LabOrganism : Create` | **Tersedia** — `BE-LAB-44` |
| `PUT` | `/{id}` | Mengubah nama atau penanda aktif | `LabOrganism : Update` | **Tersedia** — `BE-LAB-44` |

`[Tags("Health Services / Laboratory Management / Lab Antibiotic")]`
Base URL: `api/v1/health-services/laboratory-management/lab-antibiotics`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/` | Daftar antibiotik | `LabAntibiotic : Read` | **Tersedia** — `BE-LAB-44` |
| `GET` | `/options` | Daftar ringkas untuk pilihan di layar | `LabAntibiotic : Read` | **Tersedia** — `BE-LAB-44` |
| `POST` | `/` | Menambah antibiotik | `LabAntibiotic : Create` | **Tersedia** — `BE-LAB-44` |
| `PUT` | `/{id}` | Mengubah nama atau penanda aktif | `LabAntibiotic : Update` | **Tersedia** — `BE-LAB-44` |

> ### Kedua kelompok endpoint ini bukan pelengkap
>
> **Nol `DELETE` disediakan**, dan itu disengaja: menghapus organisme yang sudah dipakai berarti
> menghapus temuan pasien. Penonaktifan lewat `IsActive` sudah cukup, dan `INV-31` menjamin baris
> lama tidak ikut berubah.
>
> **Keduanya bagian dari definisi selesai slice ini, bukan tambahan yang boleh menyusul.**
> `LAB-COORD-006` dan `MST-POS-WRITE` membuktikan tabel data induk tanpa endpoint tulis adalah
> kegagalan yang **sudah berulang dua kali** di modul ini — satu masih terbuka sampai hari ini,
> satu lagi harus ditambal lewat SQL langsung ke basis data.

### 19.5 Validasi

| ID | Aturan | Kode |
|---|---|---|
| `VAL-83` | Pemeriksaan wajib ada, belum terhapus, dan tidak `Voided`/`Cancelled` | `404` / `409` |
| `VAL-84` | Jalur `/microbiology` **hanya** untuk pemeriksaan berbentuk `MicrobiologyStructured`; jalur `/pathology` **hanya** untuk `AnatomicPathologyNarrative` | `422` |
| `VAL-85` | `labOrganismId` wajib menunjuk organisme yang **ada dan aktif** | `422` |
| `VAL-86` | `labAntibioticId` wajib menunjuk antibiotik yang **ada dan aktif** | `422` |
| `VAL-87` | Satu antibiotik **tidak boleh** muncul dua kali pada isolat yang sama | `422` |
| `VAL-88` | Ketiga ruas laporan Patologi Anatomi wajib terisi dan tidak boleh hanya berisi spasi | `422` |
| `VAL-89` | `examinedAt` **tidak boleh di masa depan** — aturan yang sama dengan `VAL-82` | `422` |
| `VAL-90` | `zoneDiameterMm` bila diisi wajib **lebih besar dari nol** | `422` |
| `VAL-91` | Kode organisme dan kode antibiotik **unik** pada data induknya | `409` |

> **`VAL-85` dan `VAL-86` menyebut "aktif", dan itu berlaku hanya bagi baris BARU.** Hasil lama
> yang menunjuk organisme yang kemudian dinonaktifkan **tetap sah dan tetap terbaca** — `INV-31`.
> Menegakkan "aktif" pada pembacaan akan membuat hasil pasien menghilang karena data induknya
> dirapikan, dan itu kelas kesalahan yang sama dengan mengubah batas nilai secara surut.

### 19.6 Permission yang diusulkan

| Resource | Action | Keterangan |
|---|---|---|
| `LabExamination` | `Update`, `Read` | **Dipakai ulang**, nol resource baru untuk pengisian hasil — mengikuti alasan `r21` |
| `LabOrganism` | `Read`, `Create`, `Update` | **Baru.** Nol `Delete` |
| `LabAntibiotic` | `Read`, `Create`, `Update` | **Baru.** Nol `Delete` |

### 19.7 Traceability

| Yang diusulkan | Keputusan | Invariant |
|---|---|---|
| Jalur hasil Mikrobiologi | `LAB-DEC-027` (BR-23) | `INV-24`, `INV-26`, `INV-27` |
| Jalur hasil Patologi Anatomi | `LAB-DEC-027` (BR-23) | `INV-24`, `INV-25` |
| Dua data induk beserta endpoint tulisnya | `LAB-DEC-084` | `INV-30`, `INV-31` |
| Nol status hasil | `LAB-DEC-080` | `INV-29` |
| Nol penilaian kritis otomatis | BR-23 | `INV-28` |
| Nol penanda `Definitif` | `LAB-DEC-081` | — |

---

## 20. Amandemen `r25` — Laporan Patologi Anatomi per pesanan, 2026-09-18

> ### ✅ STATUS: `approved` — **DISETUJUI 2026-09-18**
>
> **Menggantikan bagian 19.3** yang sudah ditandai `superseded`. Bagian 19.2 Mikrobiologi dan
> 19.4 data induk Mikrobiologi **tidak tersentuh** dan tetap `approved`.
>
> | Field | Nilai |
> |---|---|
> | Revision | `r25` |
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-09-18** |
> | `input_revision` | decisions rev 48; `LAB-DA-001` rev 7 |
> | Dampak kompatibilitas | **Aditif terhadap yang berjalan.** `r24` bagian 19.3 belum pernah dibangun, sehingga penggantiannya nol memutus pemakai |
>
> **Label "Rencana (belum tersedia)" pada tabel endpoint di bawah TETAP berlaku** dan tidak
> berubah oleh persetujuan ini. Ia menyatakan endpointnya belum ada **di kode**, bukan bahwa
> kontraknya belum disetujui. Yang membangunnya: `BE-LAB-50` (bagian 20.3), `BE-LAB-51`, dan
> `BE-LAB-52` (bagian 20.2).

### 20.1 Batas amandemen ini

**Mengisi laporan. Bukan memvalidasi, bukan merilis, bukan mengirim.** `S4e` tertahan
`DEC-LAB-011`. **Nol status hasil** (`INV-36`). **Nol ruas `issuedAt` dan `effectiveAt` yang
dapat dikirim pemanggil** — keduanya diturunkan server (`INV-38`).

### 20.2 Endpoint — laporan Patologi Anatomi

`[Tags("Health Services / Laboratory Management / Lab Pathology Report")]`
Base URL: `api/v1/health-services/laboratory-management/lab-orders`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/{labOrderId}/pathology-report` | Membaca laporan beserta **parameter yang berlaku** bagi pesanan itu | `LabExamination : Read` | — | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{labOrderId}/pathology-report` | Menyimpan seluruh isi laporan sekaligus | `LabExamination : Update` | `LabPathologyReportRequest` | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{labOrderId}/pathology-report/finalize` | Menyatakan laporan selesai ditulis | `LabExamination : Update` | — | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{labOrderId}/pathology-report/reopen` | Membuka kembali laporan yang sudah final | `LabExamination : Update` | `LabPathologyReopenRequest` | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{labOrderId}/pathology-context` | Membaca konteks klinis pesanan | `LabOrder : Read` | — | `ApiResponse<LabPathologyOrderContextResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{labOrderId}/pathology-context` | Menulis konteks klinis | `LabOrder : Update` | `LabPathologyOrderContextRequest` | `ApiResponse<LabPathologyOrderContextResponse>` | **Rencana (belum tersedia)** |

> **Base URL-nya `lab-orders`, bukan `lab-examinations`, dan itu bukan kerapian.** `LAB-DEC-085`
> menetapkan laporan PA melekat pada **pesanan**. Jalur `/lab-examinations/{id}/result/pathology`
> pada `r24` **salah alamat**, dan itu sebab utama ia digantikan.

> **`finalize` dan `reopen` dipisahkan dari `PUT`, dan itu disengaja.** Keduanya **pernyataan
> profesional**, bukan penyimpanan. Menggabungkannya ke dalam `PUT` akan membuat seseorang dapat
> memfinalkan laporan **tanpa sadar** hanya karena mengirim satu ruas tambahan.

> **Konteks klinis memakai `LabOrder : Update`, bukan `LabExamination : Update`.** `LAB-DEC-091`
> menetapkan penulisnya **dokter pemesan**, bukan patolog — dan keduanya tidak boleh berbagi satu
> hak akses.

**`LabPathologyReportRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `findingStatus` | `LabPathologyFindingStatus?` | `Normal` / `NeedsAttention` / `Critical`. **Nilai temuan, bukan status lifecycle** |
| `analystUserId` | `Guid?` | Penanggung jawab analis |
| `values` | `LabPathologyReportValueRequest[]` | Nilai per parameter. Boleh sebagian saat menyimpan; kelengkapannya diuji saat `finalize` |

**`LabPathologyReportValueRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labPathologyParameterId` | `Guid` | **Wajib**, dan wajib berlaku bagi kategori pesanan ini (`VAL-93`) |
| `value` | `string` | Teks tanpa batas panjang (`RULE-011`) |

**`LabPathologyReportResponse`** — selain isinya, **wajib membawa daftar parameter yang berlaku**
beserta penanda wajibnya, sehingga layar nol perlu menebak bentuk formulirnya. Ditambah dua ruas
**turunan**: `issuedAt` dari `FinalizedAt`, dan `effectiveAt` dari `LabSpecimen.CollectedAt`.

**`LabPathologyReopenRequest`** — satu ruas `reason` (`string`, **wajib**).

**Yang sengaja TIDAK diterima:** `issuedAt`, `effectiveAt`, waktu finalisasi, pelaku, dan nama
parameter. Seluruhnya **diturunkan server**. Menerimanya berarti mengizinkan laporan mengaku
terbit pada waktu yang tidak pernah terjadi.

### 20.3 Endpoint — empat data induk Patologi Anatomi

`[Tags("Health Services / Laboratory Management / Lab Pathology Master Data")]`

| Resource | Base URL | Method yang disediakan | Hak akses |
|---|---|---|---|
| Parameter | `.../lab-pathology-parameters` | `GET`, `GET /options`, `POST`, `PUT /{id}` | `LabPathologyParameter : Read/Create/Update` |
| Kategori | `.../lab-pathology-categories` | `GET`, `GET /options`, `POST`, `PUT /{id}` | `LabPathologyCategory : Read/Create/Update` |
| Keberlakuan | `.../lab-pathology-categories/{id}/parameters` | `GET`, `PUT` (mengganti seluruh daftar) | `LabPathologyCategory : Update` |
| Pemetaan pemeriksaan | `.../lab-procedure-pathology-categories` | `GET`, `POST`, `PUT /{id}`, `GET /suggestions` | `LabPathologyCategory : Read/Update` |

**Nol `DELETE` pada keempatnya.** Penonaktifan lewat `IsActive`; `INV-37` menjamin laporan lama
tidak berubah.

> **`GET /suggestions` adalah satu-satunya tempat keenam keyword artifact hidup.** Ia
> **mengusulkan** pemetaan awal dengan mencocokkan `HISTO`, `PAPSMEAR`, `LBC`, `HPV`,
> `NON GINEKOLOGI`, dan `IHK` pada nama pemeriksaan — lalu **manusia memeriksanya sebelum
> disimpan**. Sesudah pengisian awal selesai, endpoint ini boleh tidak dipakai lagi
> (`LAB-DEC-087`).

### 20.4 Validasi

| ID | Aturan | Kode |
|---|---|---|
| `VAL-92` | Pesanan wajib ada, belum dibatalkan, dan berdisiplin **Patologi Anatomi** | `404` / `422` |
| `VAL-93` | Setiap `labPathologyParameterId` wajib **berlaku bagi sekurang-kurangnya satu kategori** yang melekat pada pesanan itu | `422` |
| `VAL-94` | Satu parameter **tidak boleh** dikirim dua kali dalam satu permintaan | `422` |
| `VAL-95` | `finalize` **ditolak** selama masih ada parameter **wajib** yang kosong; jawabannya menyebut parameter mana saja | `422` |
| `VAL-96` | `PUT` **ditolak** ketika laporan sudah final; yang tersedia hanya `reopen` | `409` |
| `VAL-97` | `reopen` menuntut **alasan**; kosong atau hanya spasi ditolak | `422` |
| `VAL-98` | `reopen` **ditolak** bila laporan belum pernah difinalkan | `409` |
| `VAL-99` | Parameter atau kategori yang **dinonaktifkan** ditolak pada nilai **baru**; laporan lama tetap terbaca utuh | `422` |
| `VAL-100` | Pesanan yang **nol punya pemetaan kategori** menjawab daftar parameter **kosong**, dan `finalize` ditolak dengan sebab yang menyebutkan pemetaannya belum diatur | `422` |
| `VAL-101` | Kode parameter dan kode kategori **unik** | `409` |

> **`VAL-100` adalah keadaan yang PASTI terjadi pada hari pertama**, sebelum pemetaan diisi.
> Menjawabnya dengan daftar kosong tanpa sebab akan membuat patolog mengira sistemnya rusak.
> Pesannya wajib menyebut **apa yang belum diatur dan siapa yang mengaturnya**.

### 20.5 Permission yang diusulkan

| Resource | Action | Keterangan |
|---|---|---|
| `LabExamination` | `Read`, `Update` | **Dipakai ulang** untuk laporan PA — mengikuti alasan `r21` dan `r24` |
| `LabOrder` | `Read`, `Update` | **Dipakai ulang** untuk konteks klinis; penulisnya dokter pemesan |
| `LabPathologyParameter` | `Read`, `Create`, `Update` | **Baru.** Nol `Delete` |
| `LabPathologyCategory` | `Read`, `Create`, `Update` | **Baru.** Nol `Delete`. Mencakup keberlakuan dan pemetaan |

### 20.6 Traceability

| Yang diusulkan | Keputusan | Invariant |
|---|---|---|
| Laporan per pesanan | `LAB-DEC-085` | `INV-32` |
| Parameter berindentitas + keberlakuan | `LAB-DEC-086` | `INV-33`, `INV-34`, `INV-37` |
| Pemetaan kategori + `GET /suggestions` | `LAB-DEC-087` | `INV-39` |
| `finalize` / `reopen` sebagai fakta | `LAB-DEC-088` | `INV-35`, `INV-36` |
| Konteks klinis ber-hak akses `LabOrder` | `LAB-DEC-091` | `INV-40` |
| `issuedAt` / `effectiveAt` turunan | `LAB-DEC-092` | `INV-38` |
| `analystUserId` | `LAB-DEC-093` | — |
| `findingStatus` sebagai nilai | `LAB-DEC-094` | — |

---

## 21. Amandemen `r26` — `S4b` sesudah amendment pass putaran 9 dan 10, 2026-09-21

> ### ✅ STATUS: `approved` — 2026-09-21
>
> Disetujui **Yoga Aji Pratama** selaku pemilik modul pada 2026-09-21, bersama `LAB-VAL-v1`
> `r9` dan `LAB-PERM-v1` revision 8.
>
> **Label `Rencana (belum tersedia)` pada tabel di bawah tetap berlaku apa adanya.** Ia
> menyatakan endpointnya belum ada di kode, bukan bahwa kontraknya belum disetujui.
>
> | Field | Nilai |
> |---|---|
> | `contract_version` | `LAB-API-v1` |
> | Revision | `r26` |
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-21 |
> | `input_revision` | decisions **rev 50** (`LAB-DEC-095`..`LAB-DEC-113`); capability map **rev 4**; `LAB-DA-001` rev 6 bagian A3 |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk `S4b` |
> | Dampak kompatibilitas | **Aditif.** Nol endpoint yang sudah ada dihapus. **Satu response diperluas** — `LabMicrobiologyResultResponse` bertambah ruas turunan, dan penambahan ruas response bersifat aditif bagi pemanggil |

Menurunkan `LAB-DEC-096`, `097`, `098`, `099`, `100`, `103`, `104`, `106`, `107`, `111`, `112`,
dan `113`.

### 21.1 Batas amandemen ini

**Seluruh endpoint di bawah tetap mengisi hasil.** Nol di antaranya memvalidasi, merilis, atau
mengoreksi hasil yang sudah dirilis — ketiganya tetap `S4d` dan `S6`, dan `S4d` masih tertahan
`DEC-LAB-011`.

**Tiga batas yang berubah dari `r24`, dan ketiganya karena keputusan pemilik modul:**

| Batas `r24` | Keadaan `r26` | Dasar |
|---|---|---|
| *"Nol status hasil diperkenalkan"* | **Tetap berlaku.** `FinalizedAt` adalah **fakta**, bukan status — pola `LAB-DEC-088` | `LAB-DEC-097` |
| *"Nol penanda `Definitif`"* | **DICABUT.** `LAB-DEC-081` digantikan; maknanya sudah ditetapkan `LAB-DEC-106` | `LAB-DEC-106` |
| *"Nol penilaian kritis otomatis (`INV-28`)"* | **DICABUT untuk Mikrobiologi.** Penandanya kini dihitung dari data induk aturan, bukan dari perbandingan angka — yang justru ditolak BR-23 | `LAB-DEC-103` |

> **`INV-28` tidak salah ketika ditulis, dan itu perlu dicatat jujur.** Ia menolak penilaian
> kritis lewat **mekanisme batas nilai**, dan penolakan itu tetap benar — bakteri resisten
> bukan angka yang dapat dibandingkan dengan ambang. `LAB-DEC-103` menyediakan mekanisme
> **ketiga** yang belum ada ketika `INV-28` ditulis: pencocokan terhadap daftar kombinasi yang
> disahkan wewenang klinis. Invariant itu karena itu **dipersempit**, bukan dibatalkan.

### 21.2 Kelengkapan dan konsultasi hasil Mikrobiologi

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

`[Tags("Health Services / Laboratory Management / Lab Examination")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/result/microbiology/finalize` | Menyatakan penulisan hasil selesai | `LabExamination : Update` | — | `ApiResponse<LabMicrobiologyResultResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/result/microbiology/reopen` | Membuka kembali penulisan sebelum rilis | `LabExamination : Update` | `LabReopenRequest` | `ApiResponse<LabMicrobiologyResultResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}/result/microbiology/consultation` | Mencatat fakta konsultasi (penanda `Definitif`) | `LabExamination : Update` | `LabConsultationRequest` | `ApiResponse<LabMicrobiologyResultResponse>` | **Rencana (belum tersedia)** |

**`LabReopenRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `reason` | `string` | **Wajib**, maks 500. Alasan membuka kembali |

**`LabConsultationRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `consultedToName` | `string` | **Wajib**, maks 200. Kepada siapa dikonsultasikan |
| `consultedAt` | `DateTime` | **Wajib.** Tidak boleh masa depan (`VAL-108`) |

**Yang sengaja TIDAK diterima:** `consultedByUserId` dan `finalizedByUserId`. Keduanya diturunkan
dari sesi. Menerimanya dari pemanggil berarti mengizinkan seseorang mencatat konsultasi atas nama
orang lain — alasan yang sama dipakai `LAB-DEC-105` menolak ruas `Analis` yang dapat dipilih.

> **Kenapa konsultasi memakai `PUT` tersendiri, bukan ikut `PUT /result/microbiology`.**
> Mencatat konsultasi dan mengisi hasil adalah dua tindakan pada waktu berbeda: hasil diisi
> analis hari ini, konsultasi dicatat sesudah berbicara dengan konsultan besok. Menggabungkannya
> memaksa pemanggil mengirim ulang seluruh isolat hanya untuk menambah satu tanggal — dan setiap
> pengiriman ulang adalah kesempatan isolat tertimpa.

> **Kenapa `finalize` tidak menerima apa pun.** Ia menyatakan bahwa penulisnya selesai, dan
> seluruh isinya sudah tersimpan lewat `PUT /result/microbiology`. Menerima badan permintaan
> akan membuat dua jalur menulis hasil yang sama.

### 21.3 Ruas turunan pada pembacaan hasil Mikrobiologi

`LabMicrobiologyResultResponse` **bertambah** ruas berikut. Seluruhnya **baca-saja** dan
**tidak** diterima pada request mana pun.

| Ruas | Tipe | Diturunkan dari | Dasar |
|---|---|---|---|
| `effectiveAt` | `DateTime?` | `LabSpecimen.CollectedAt` pada specimen pemeriksaan itu | `LAB-DEC-096` |
| `issuedAt` | `DateTime?` | `LabExamination.FinalizedAt` | `LAB-DEC-096` |
| `analystName` | `string?` | `ResultEnteredByUserId` | `LAB-DEC-105` |
| `isFinalized` | `bool` | `FinalizedAt != null` | `LAB-DEC-097` |
| `reopenCount` | `int` | Kolomnya | `LAB-DEC-097` |
| `isConsulted` | `bool` | `ConsultedAt != null` | `LAB-DEC-106` |
| `criticalRuleAvailable` | `bool` | Ada tidaknya baris `LabMicrobiologyCriticalRule` yang aktif | `LAB-DEC-103` butir 5 |
| `susceptibilities[].isCritical` | `bool` | Pencocokan terhadap aturan kritis **saat dibaca** | `LAB-DEC-103` |

> **`criticalRuleAvailable` bukan ruas hiasan.** `LAB-DEC-103` butir 5 mewajibkan layar
> menyatakan secara terbaca ketika aturan kritis masih kosong — bukan diam. Tanpa ruas ini,
> layar tidak punya cara membedakan *"tidak ada yang kritis"* dari *"belum ada aturannya"*, dan
> keduanya terlihat persis sama: nol penanda menyala.

> **`isCritical` dihitung saat dibaca, bukan disimpan.** Aturan kritis dapat berubah; nilai
> tersimpan akan membekukan penilaian lama sebagai kalau-kalau fakta. Konsekuensinya diterima:
> hasil yang dibaca ulang tahun depan dinilai dengan aturan tahun depan.

### 21.4 Koreksi Informasi Specimen dari halaman hasil

Base URL: `api/v1/health-services/laboratory-management/lab-specimens`

`[Tags("Health Services / Laboratory Management / Lab Specimen")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `PATCH` | `/{id}/correction` | Mengoreksi dan melengkapi ruas specimen dari halaman hasil | `LabSpecimen : Update` | `LabSpecimenCorrectionRequest` | `ApiResponse<LabSpecimenResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/field-changes` | Membaca jejak perubahan ruas specimen | `LabSpecimen : Read` | `ApiResponse<LabFieldChangeResponse[]>` | **Rencana (belum tersedia)** |

**`LabSpecimenCorrectionRequest`** — seluruh ruas **opsional**; yang tidak dikirim tidak diubah.

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `specimenTypeId` | `Guid?` | Menunjuk `LabSpecimenType` yang aktif |
| `specimenTypeOtherNote` | `string?` | **Wajib** bila jenis yang dipilih bertanda `IsOtherBucket` (`VAL-104`) |
| `detailTypeIds` | `Guid[]?` | Spesifik Specimen; **menggantikan seluruh** pilihan yang ada |
| `volumeAmount` | `decimal?` | Angka volume |
| `volumeUnitId` | `Guid?` | Menunjuk `MstMeasurement` bertanda `IsForLaboratory` |
| `specimenDescription` | `string?` | Keterangan operasional bebas, maks 500 |
| `physicallyReceivedAt` | `DateTime?` | Waktu nyata penerimaan; aturan BR-37 tetap berlaku |

> **Kenapa `PATCH`, bukan `PUT`.** Halaman hasil mengoreksi **sebagian** — biasanya satu ruas
> yang keliru. `PUT` menuntut pemanggil mengirim seluruh isi specimen, dan ruas yang lupa
> disertakan akan terhapus diam-diam. Itu risiko yang tidak sebanding untuk memperbaiki satu
> salah pilih.

> **Kenapa endpoint tersendiri, bukan menambah `PUT` pada `LabSpecimenController`.** Controller
> itu hari ini murni berisi **aksi siklus hidup** — `collect`, `receive`, `accept`, `reject`,
> `hold`, `resume`, `cancel`. Koreksi ruas bersumbu berbeda, dan `/correction` membuat
> perbedaannya terbaca dari path-nya sendiri. Alasan yang sama dipakai `LAB-DEC-112` memisahkan
> jejaknya dari `LabTransitionHistory`.

**`LabFieldChangeResponse`**

| Ruas | Tipe | Keterangan |
|---|---|---|
| `fieldName` | `string` | Nama ruas yang berubah |
| `fieldLabel` | `string` | Nama ruas dalam Bahasa Indonesia untuk layar |
| `oldValue` | `string?` | Nilai lama, sudah dibaca-manusiakan |
| `newValue` | `string?` | Nilai baru |
| `changedByName` | `string` | Nama pelaku |
| `changedAt` | `DateTime` | Waktu |

### 21.5 Data induk Spesifik Specimen

Base URL: `api/v1/health-services/laboratory-management/lab-specimen-detail-types`

`[Tags("Health Services / Laboratory Management / Lab Specimen Detail Type")]`

Mengikuti **master-data-endpoint-standard** yang sama dengan `LabSpecimenType` dan `LabOrganism`.

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata` | Metadata penyaring | `LabSpecimenDetailType : Read` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Ringkasan | `LabSpecimenDetailType : Read` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar berhalaman | `LabSpecimenDetailType : Read` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Pilihan untuk layar, **disaring `specimenTypeId`** | `LabSpecimenDetailType : Read` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Satu baris | `LabSpecimenDetailType : Read` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah | `LabSpecimenDetailType : Create` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Mengubah | `LabSpecimenDetailType : Update` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id}` | Menonaktifkan | `LabSpecimenDetailType : Delete` | **Rencana (belum tersedia)** |

> **Nol endpoint yang membuat baris baru dari halaman hasil.** `LAB-DEC-098` butir 5 menegakkan
> `LAB-DEC-040`: petugas memakai jalan keluar `Lainnya` beserta keterangannya, dan hanya kepala
> instalasi yang menaikkannya menjadi nilai tetap lewat `POST` di atas. Menyediakan jalan pintas
> dari halaman hasil akan mengubah tata kelolanya diam-diam.

### 21.6 Data induk aturan kritis Mikrobiologi

Base URL: `api/v1/health-services/laboratory-management/lab-microbiology-critical-rules`

`[Tags("Health Services / Laboratory Management / Lab Microbiology Critical Rule")]`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/` | Daftar berhalaman | `LabMicrobiologyCriticalRule : Read` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Satu baris | `LabMicrobiologyCriticalRule : Read` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah aturan | `LabMicrobiologyCriticalRule : Create` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Mengubah aturan | `LabMicrobiologyCriticalRule : Update` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id}` | Menonaktifkan aturan | `LabMicrobiologyCriticalRule : Delete` | **Rencana (belum tersedia)** |

**`LabMicrobiologyCriticalRuleRequest`**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labOrganismId` | `Guid?` | Kosong berarti **kuman apa saja** |
| `labAntibioticId` | `Guid?` | Kosong berarti **antibiotik apa saja** |
| `susceptibilityResult` | `LabSusceptibilityResult?` | Kosong berarti **hasil apa saja** |
| `ruleNote` | `string?` | Maks 500. Alasan klinis aturan ini |

> **Hak akses ketiga tindakan tulis dipegang wewenang klinis Mikrobiologi (`DR-LAB-002`), bukan
> kepala instalasi.** Ini berbeda dari `LabOrganism` dan `LabAntibiotic` yang memang urusan
> panel uji. Menetapkan kombinasi mana yang membahayakan pasien adalah **penilaian klinis**, dan
> `LAB-DEC-103` butir 4 menyerahkannya secara tegas.

### 21.7 Pembacaan dokter konfirmator

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`

| Method | Path | Kegunaan | Hak akses | Response | Status |
|---|---|---|---|---|---|
| `GET` | `/{id}/confirming-doctor-options` | Pilihan dokter konfirmator beserta sumbernya | `LabExamination : Read` | `ApiResponse<LabConfirmingDoctorOptionsResponse>` | **Rencana (belum tersedia)** |

**`LabConfirmingDoctorOptionsResponse`**

| Ruas | Tipe | Keterangan |
|---|---|---|
| `attendingDoctor` | `LabDoctorOption?` | DPJP dari pesanan |
| `onDutyDoctors` | `LabDoctorOption[]` | Dari `TrxOnCallAssignment` yang aktif pada waktu permintaan |
| `onDutyScheduleAvailable` | `bool` | Bernilai salah ketika `onDutyDoctors` kosong karena jadwal jaga belum terisi |
| `fallbackDoctors` | `LabDoctorOption[]` | Daftar dokter aktif yang dapat dicari; **hanya terisi** ketika `onDutyScheduleAvailable` bernilai salah |

`LabDoctorOption` memuat `doctorId`, `fullName`, dan `whatsAppNumber` — ketiganya dibaca dari
`MstDoctor`, nol disalin ke tabel Laboratorium.

> **`onDutyScheduleAvailable` adalah ruas yang membuat `LAB-DEC-111` dapat diuji.** Tanpa ia,
> layar tidak dapat membedakan *"malam ini memang tidak ada dokter jaga"* dari *"jadwal jaganya
> belum pernah diisi siapa pun"* — dan `TrxOnCallAssignment` hari ini nol punya endpoint
> pengisi (`LAB-COORD-014`), sehingga keadaan kedua itulah yang pasti terjadi lebih dulu.
> `AC-174` menguji ruas ini secara langsung.

### 21.8 Yang TIDAK ditambahkan amandemen ini

| Yang ditolak | Alasan |
|---|---|
| Ruas dan endpoint `HL7` | `LAB-DEC-109` |
| Endpoint validasi dan rilis Mikrobiologi | `S4d`, tertahan `DEC-LAB-011` |
| Endpoint pengiriman hasil dan cetak dwibahasa | `LAB-COORD-011`, `LAB-COORD-013` |
| Endpoint tulis `TrxOnCallAssignment` | Milik `human-resource` (`LAB-COORD-014`) |
| Endpoint tulis `MstMeasurement` | `MeasurementController` sudah menyediakan `POST`/`PUT`/`DELETE`; satuan baru `LAB-DEC-100` cukup lewat data induk awal |

### 21.9 Traceability `r26`

| Yang berubah | Keputusan | Invariant |
|---|---|---|
| `finalize` / `reopen` Mikrobiologi sebagai fakta | `LAB-DEC-097` | Menutup `ARCH-GAP-LAB-04` |
| `issuedAt` / `effectiveAt` turunan | `LAB-DEC-096` | — |
| `PUT /consultation` dan penanda `Definitif` | `LAB-DEC-106` | Menggantikan `LAB-DEC-081` |
| `isCritical` dan `criticalRuleAvailable` | `LAB-DEC-103` | Mempersempit `INV-28` |
| `PATCH /correction` dan `GET /field-changes` | `LAB-DEC-107`, `LAB-DEC-112` | — |
| Data induk `LabSpecimenDetailType` | `LAB-DEC-098`, `LAB-DEC-099` | Menegakkan `LAB-DEC-040` |
| `analystName` turunan | `LAB-DEC-105` | — |
| `confirming-doctor-options` beserta jalur jatuhnya | `LAB-DEC-111` | — |

---

## 22. Amandemen `r27` — `S4b` sesudah bukti cetak, 2026-09-21

> ### ✅ STATUS: `approved` — 2026-09-21
>
> Disetujui **Yoga Aji Pratama** selaku pemilik modul pada 2026-09-21, bersama `LAB-VAL-v1`
> `r10` dan `LAB-PERM-v1` revision 9. **Persetujuan ini mencakup perubahan yang TIDAK
> aditif** pada butir 10 bagian 22.1 — `result` turun dari wajib menjadi opsional.
>
> | Field | Nilai |
> |---|---|
> | `contract_version` | `LAB-API-v1` |
> | Revision | `r27` |
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-21 |
> | `input_revision` | decisions **rev 52** (`LAB-DEC-114`..`LAB-DEC-128`); `LAB-EVD-005`, `LAB-EVD-006` |
> | Dampak kompatibilitas | **Sebagian TIDAK aditif.** Satu ruas request berubah sifat: `result` pada baris kepekaan turun dari **wajib** menjadi **opsional** karena kini dihitung server |
>
> ⚠ **`r26` berumur beberapa jam ketika amandemen ini disusun.** Nol endpoint `r26` dihapus,
> tetapi **dua belas** perubahan menumpuk di atasnya. Siapa pun yang membaca `r26` sendirian
> akan salah.

### 22.1 Yang berubah dari `r26`, diringkas

| # | Perubahan | Keputusan | Sifat |
|---|---|---|---|
| 1 | `resultQualifier` — `Definitif`/`Sementara` | `LAB-DEC-114` | Aditif |
| 2 | `concentrationUnitId` pada baris kepekaan | `LAB-DEC-115` | Aditif |
| 3 | `cultureType` — Bakteri/Jamur | `LAB-DEC-116`, `124` | Aditif |
| 4 | `susceptibilityMethod` — Difusi/Dilusi | `LAB-DEC-124` | Aditif |
| 5 | `labReportNumber` pada pembacaan order | `LAB-DEC-117` | Aditif |
| 6 | Pemetaan tanggal cetak | `LAB-DEC-118` | Nol perubahan kontrak |
| 7 | Data induk pengaturan disiplin | `LAB-DEC-119`, `127` | Aditif — endpoint baru |
| 8 | `Petugas Otorisasi` dari perilis | `LAB-DEC-120` | Aditif, **tampil kosong sampai `S4d`** |
| 9 | `discContentUg` dan rentang breakpoint | `LAB-DEC-122` | Aditif — endpoint baru |
| 10 | **`result` turun dari wajib menjadi opsional** | `LAB-DEC-123` | **TIDAK aditif** |
| 11 | Profil Mikrobiologi pada katalog | `LAB-DEC-125` | Aditif — endpoint baru |
| 12 | `isSusceptibilityTested` pada isolat | `LAB-DEC-126` | Aditif |

### 22.2 `LabMicrobiologyResultRequest` — ruas yang ditambahkan

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `resultQualifier` | `LabResultQualifier?` | `Definitif` / `Sementara`. Dicetak pada baris `HASIL YANG DIPEROLEH` |
| `cultureType` | `LabCultureType?` | `Bacterial` / `Fungal`. Menentukan **kata pada label cetak** |
| `susceptibilityMethod` | `LabSusceptibilityMethod?` | `DiscDiffusion` / `Dilution`. Menentukan **kolom mana yang berlaku** |

Ketiganya **opsional** — lihat 22.8.

**`LabMicrobiologyIsolateRequest` bertambah:**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `isSusceptibilityTested` | `bool` | Berdefault benar. Bernilai salah untuk kuman yang ditemukan tetapi tidak diuji (`LAB-DEC-126`) |

**`LabIsolateSusceptibilityRequest` — bentuk barunya:**

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labAntibioticId` | `Guid` | **Wajib** |
| `concentration` | `decimal?` | Nilai MIC. Hanya bermakna pada metode **dilusi** |
| `concentrationUnitId` | `Guid?` | **Wajib bila `concentration` terisi** (`VAL-112`). Menunjuk `MstMeasurement` |
| `zoneDiameterMm` | `int?` | Hanya bermakna pada metode **difusi**. **`0` adalah nilai sah**; kosong berarti belum diukur (`LAB-DEC-128`) |
| `result` | `LabSusceptibilityResult?` | **Turun dari wajib menjadi opsional.** Diisi server bila breakpoint tersedia |
| `resultOverrideReason` | `string?` | **Wajib bila `result` dikirim DAN berbeda dari hitungan server** (`VAL-113`) |

**Yang TIDAK diterima dari pemanggil:** `discContentUg`, rentang breakpoint, dan
`computedResult`. Ketiganya **diturunkan server** dari data induk lalu disimpan sebagai
snapshot. Menerimanya berarti mengizinkan pemanggil menyebut breakpoint yang tidak pernah
disahkan siapa pun.

> **Kenapa `result` tidak dihapus sama sekali dari request.** Ketika breakpoint untuk kombinasi
> organisme dan antibiotik itu **belum terisi**, server nol punya dasar menghitung. Pada
> keadaan itu ruasnya kembali menjadi satu-satunya sumber, dan `VAL-114` mewajibkannya.
> Ini keadaan yang **pasti terjadi lebih dulu**, sama seperti jadwal jaga pada `LAB-DEC-111`.

### 22.3 Ruas turunan yang ditambahkan pada pembacaan

`LabMicrobiologyResultResponse` bertambah, seluruhnya **baca-saja**:

| Ruas | Diturunkan dari | Dasar |
|---|---|---|
| `labReportNumber` | Nomor cetak per disiplin per tahun pada order | `LAB-DEC-117` |
| `printReceivedAt` | Waktu penerimaan fisik specimen | `LAB-DEC-118` |
| `printCompletedAt` | `FinalizedAt` | `LAB-DEC-118` |
| `consultantLabel`, `consultantName` | `LabDisciplineSetting` | `LAB-DEC-119` |
| `standingNote` | `LabDisciplineSetting` | `LAB-DEC-127` |
| `authorizingOfficerName` | **Perilis hasil.** Kosong selama belum dirilis | `LAB-DEC-120` |
| `validatedByName` | Pemvalidasi. Kosong selama belum divalidasi | `LAB-DEC-120` |
| `usesSusceptibilitySet` | `LabProcedureMicrobiologyProfile` | `LAB-DEC-125` |
| `breakpointAvailable` | Ada tidaknya breakpoint untuk kombinasi pada hasil ini | `LAB-DEC-123` |
| `susceptibilities[].discContentUg` | Snapshot | `LAB-DEC-122` |
| `susceptibilities[].breakpointLowerMm`, `...UpperMm` | Snapshot | `LAB-DEC-122` |
| `susceptibilities[].computedResult` | Hitungan saat disimpan | `LAB-DEC-123` |
| `susceptibilities[].isResultOverridden` | `computedResult != result` | `LAB-DEC-123` |

> **`breakpointAvailable` sekerabat dengan `criticalRuleAvailable` pada `r26`, dan alasannya
> sama.** Tanpa ia, layar tidak dapat membedakan *"interpretasinya memang perlu diketik"* dari
> *"sistem gagal menghitung"*. Keduanya terlihat persis sama: ruas kosong.

### 22.4 Aturan perhitungan interpretasi

Server menghitung `computedResult` dari `zoneDiameterMm` terhadap rentang breakpoint:

| Keadaan | Hasil |
|---|---|
| `zone < lowerMm` | `Resistant` |
| `lowerMm <= zone <= upperMm` | `Intermediate` |
| `zone > upperMm` | `Sensitive` |
| `zone` kosong **atau** breakpoint tidak tersedia | **Nol dihitung** — `result` wajib dikirim |

Contoh dari `LAB-EVD-006`: zona `13` pada rentang `12 - 15` menghasilkan `Intermediate`; zona
`11` pada `12 - 16` menghasilkan `Resistant`; zona `32` pada `13 - 16` menghasilkan
`Sensitive`; zona `0` pada `12 - 15` menghasilkan `Resistant`.

### 22.5 Data induk breakpoint

Base URL: `api/v1/health-services/laboratory-management/lab-susceptibility-breakpoints`

`[Tags("Health Services / Laboratory Management / Lab Susceptibility Breakpoint")]`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/` | Daftar berhalaman, dapat disaring organisme dan antibiotik | `LabSusceptibilityBreakpoint : Read` | **Tersedia** — `BE-LAB-60` |
| `GET` | `/{id}` | Satu baris | `LabSusceptibilityBreakpoint : Read` | **Tersedia** — `BE-LAB-60` |
| `POST` | `/` | Menambah | `LabSusceptibilityBreakpoint : Create` | **Tersedia** — `BE-LAB-60` |
| `PUT` | `/{id}` | Mengubah | `LabSusceptibilityBreakpoint : Update` | **Tersedia** — `BE-LAB-60` |
| `DELETE` | `/{id}` | Menonaktifkan | `LabSusceptibilityBreakpoint : Delete` | **Tersedia** — `BE-LAB-60` |

Ruas: `labOrganismId` dan `labAntibioticId` **wajib**, `lowerMm` dan `upperMm` **wajib** dengan
`lowerMm <= upperMm` (`VAL-115`), `guidelineVersion` opsional.

**Hak tulis dipegang wewenang klinis Mikrobiologi (`DR-LAB-002`)**, sama seperti aturan kritis
`r26` bagian 21.6 dan atas alasan yang sama: angka breakpoint menentukan pasien mendapat
antibiotik yang benar.

### 22.6 Data induk profil Mikrobiologi katalog

Base URL: `api/v1/health-services/laboratory-management/lab-procedure-microbiology-profiles`

`[Tags("Health Services / Laboratory Management / Lab Procedure Microbiology Profile")]`

Lima endpoint bergaya sama. Ruas: `procedureId` **wajib dan unik**, `usesSusceptibilitySet`
**wajib**, `defaultCultureType` dan `defaultSusceptibilityMethod` opsional. Hak tulis pada
**kepala instalasi**.

> Mengikuti pola `LabProcedurePathologyCategory` yang sudah berdiri. **Nol kolom ditambahkan ke
> `MstProcedure`** — lihat alasannya pada ERD amandemen kedua.

### 22.7 Data induk pengaturan disiplin

Base URL: `api/v1/health-services/laboratory-management/lab-discipline-settings`

Empat endpoint: `GET /`, `GET /{discipline}`, `PUT /{discipline}`, dan `GET /options`. **Nol
`POST` dan nol `DELETE`** — barisnya tetap tiga, satu per disiplin, dan hanya isinya yang
berubah. Hak tulis pada **kepala instalasi**.

Ruas: `consultantLabel` **wajib**, `consultantName` opsional, `standingNote` opsional,
`reportNumberPrefix` opsional.

### 22.8 Kenapa tiga ruas baru dibuat OPSIONAL, bukan wajib

`resultQualifier`, `cultureType`, dan `susceptibilityMethod` seluruhnya **boleh kosong**, dan
itu keputusan sadar.

> `LAB-OPEN-039` masih menyisakan **enam varian cetak yang belum pernah dilihat**, dan
> `LAB-DEC-116` sudah sekali terkoreksi kurang dari satu jam sesudah dicatat justru karena
> disimpulkan dari satu contoh. Mewajibkan ketiganya sekarang berarti menutup kemungkinan
> bentuk kelima yang belum terlihat — dan bila ia muncul, kolom wajib jauh lebih mahal
> dibongkar daripada nilai enum ditambah.
>
> Kewajibannya dinaikkan **sesudah** keenam varian diterima, lewat amandemen tersendiri.

### 22.9 Yang TIDAK ditambahkan amandemen ini

| Yang ditolak | Alasan |
|---|---|
| Endpoint validasi dan rilis | `S4d`, tertahan `DEC-LAB-011` |
| Endpoint cetak itu sendiri | `LAB-COORD-011` — pembangkit PDF nol pada platform |
| Ruas `HL7` | `LAB-DEC-109` |
| Susunan cetak dua isolat berantibiogram | Belum pernah terlihat — `LAB-OPEN-039` |
| Kalimat untuk hasil nol pertumbuhan | Belum pernah terlihat — `LAB-OPEN-039` |

### 22.10 Traceability `r27`

| Yang berubah | Keputusan | AC |
|---|---|---|
| `resultQualifier` | `LAB-DEC-114` | `AC-177` |
| `concentrationUnitId` | `LAB-DEC-115` | `AC-178` |
| `cultureType` + `susceptibilityMethod` | `LAB-DEC-116`, `124` | `AC-179`, `AC-188` |
| `labReportNumber` | `LAB-DEC-117` | `AC-180` |
| Pemetaan tanggal cetak | `LAB-DEC-118` | `AC-181` |
| `LabDisciplineSetting` | `LAB-DEC-119`, `127` | `AC-182` |
| `authorizingOfficerName` | `LAB-DEC-120` | `AC-183` |
| `discContentUg` + breakpoint snapshot | `LAB-DEC-122` | `AC-185` |
| Interpretasi terhitung + penimpaan | `LAB-DEC-123` | `AC-186`, `AC-187` |
| Profil Mikrobiologi katalog | `LAB-DEC-125` | `AC-189` |
| `isSusceptibilityTested` | `LAB-DEC-126` | `AC-190` |
| Zona `0` sah | `LAB-DEC-128` | `AC-191` |

---

## 23. Amandemen `r28` — Data induk specimen dari `LAB-EVD-007`, 2026-09-21

> ### ✅ STATUS: `approved` — 2026-09-21
>
> Disetujui **Yoga Aji Pratama** selaku pemilik modul pada 2026-09-21. **Aditif penuh** —
> nol endpoint berubah, dan `LabSpecimenType` hanya bertambah isinya.
>
> | Field | Nilai |
> |---|---|
> | `contract_version` | `LAB-API-v1` |
> | Revision | `r28` |
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-21 |
> | `input_revision` | decisions **rev 53** (`LAB-DEC-129`..`LAB-DEC-132`); `LAB-EVD-007` |
> | Dampak kompatibilitas | **Aditif.** Nol endpoint berubah; tiga ruas response bertambah, dan daftar nilai `LabSpecimenType` bertambah dari 7 menjadi 31 |

### 23.1 Yang berubah dari `r27`

| # | Perubahan | Keputusan |
|---|---|---|
| 1 | `LabSpecimenType` berisi **31** nilai, bukan 7 | `LAB-DEC-129` |
| 2 | `LabSpecimenDetailType` bertambah `subTypeName` | `LAB-DEC-129` |
| 3 | `LabSpecimenDetailType` bertambah `snomedCode` | `LAB-DEC-132` |
| 4 | Nama Indonesia **boleh kosong**; Inggris tampil sementara | `LAB-DEC-131` |
| 5 | Penyaring **belum diterjemahkan** pada daftar data induk | `LAB-DEC-131` |
| 6 | 166 baris ter-seed **nonaktif** | `LAB-DEC-130` |

### 23.2 `LabSpecimenDetailType` — bentuk akhirnya

| Ruas | Tipe | Ketentuan |
|---|---|---|
| `labSpecimenTypeId` | `Guid` | **Wajib.** Induknya, salah satu dari 31 kelompok |
| `detailTypeCode` | `string` | **Wajib**, dinormalkan huruf kapital, unik parsial (`VAL-91`) |
| `detailTypeNameId` | `string?` | Nama Indonesia. **Boleh kosong** (`LAB-DEC-131`) |
| `detailTypeNameEn` | `string` | **Wajib.** Nama SNOMED CT berbahasa Inggris |
| `subTypeName` | `string?` | `subjenis_specimen` — **atribut pengelompokan**, bukan tingkat pilihan |
| `snomedCode` | `string?` | Kode SNOMED CT. **Kosong** untuk baris yang ditambahkan lewat `Lainnya` |
| `sortOrder` | `int` | Urutan tampil |
| `isActive` | `bool` | Ke-166 baris berkonfidensi `Rendah` ter-seed bernilai **salah** |

> **`detailTypeNameEn` wajib, `detailTypeNameId` boleh kosong — dan urutannya sengaja
> begitu.** Seluruh 1.767 baris punya nama Inggris hari ini; nol punya nama Indonesia.
> Mewajibkan yang belum ada berarti seeder gagal pada baris pertama.

**Aturan tampil:** layar menampilkan `detailTypeNameId` bila terisi, `detailTypeNameEn` bila
belum. Pencarian dan pemeriksaan duplikasi membandingkan **keduanya** (`RULE-007`).

### 23.3 Penyaring yang ditambahkan

`GET /lab-specimen-detail-types` bertambah:

| Penyaring | Kegunaan |
|---|---|
| `labSpecimenTypeId` | Menyaring per kelompok |
| `subTypeName` | Menyaring per subjenis, untuk pelaporan |
| `untranslatedOnly` | **Hanya baris yang `detailTypeNameId`-nya kosong** |
| `includeInactive` | Menyertakan ke-166 baris nonaktif |

> **`untranslatedOnly` bukan penyaring hiasan.** `LAB-DEC-131` mewajibkan ada **cara melihat
> mana yang belum diterjemahkan**. Tanpa ruas ini, pekerjaan menerjemahkan 1.767 baris tidak
> punya cara diketahui kemajuannya, dan ia akan berhenti di tengah tanpa ada yang menyadari.

`GET /lab-specimen-detail-types/options` **hanya mengembalikan baris aktif**, disaring
`labSpecimenTypeId`.

### 23.4 Ruas yang ditambahkan pada pembacaan specimen

`LabSpecimenResponse.details[]` bertambah `subTypeName` dan `snomedCode`, keduanya baca-saja
dan diturunkan dari data induk lewat snapshot nama yang sudah ada.

### 23.5 Yang TIDAK berubah

| Hal | Alasan |
|---|---|
| Endpoint tulis `LabSpecimenDetailType` | `r27` bagian 21.5 tetap berlaku apa adanya |
| Tata kelola `Lainnya` | `LAB-DEC-098` butir 5 utuh — hanya kepala instalasi yang menaikkan nilai tetap |
| `LabSpecimenType` sebagai tabel | Hanya **isinya** yang bertambah dari 7 ke 31 |

### 23.6 Traceability `r28`

| Yang berubah | Keputusan | AC |
|---|---|---|
| 31 nilai `LabSpecimenType` | `LAB-DEC-129` | `AC-192` |
| `subTypeName` | `LAB-DEC-129` | `AC-192` |
| Seed 1.601 aktif + 166 nonaktif | `LAB-DEC-130` | `AC-193` |
| Nama dua bahasa + `untranslatedOnly` | `LAB-DEC-131` | `AC-194` |
| `snomedCode` | `LAB-DEC-132` | `AC-195` |

---

## 24. Amandemen `r29` — Bentuk nomor cetak per disiplin, 2026-09-22

> ### ✅ STATUS: `approved` — 2026-09-22
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-22 |
> | Menutup | `LAB-OPEN-043` |
> | Sifat | **ADITIF.** Dua kolom ditambahkan; nol ruas dicabut, nol ruas berubah arti |
> | Dilaksanakan | Migration `20260922064824_AddLabReportNumberShape`, diterapkan hari yang sama |

### 24.1 Kenapa amandemen ini ada

`r27` bagian 22.7 menyetujui **satu** ruas `reportNumberPrefix`. Bukti cetak `LAB-EVD-005`
memperlihatkan bahwa satu ruas awalan **tidak cukup**:

| Disiplin | Bukti | Awalan | Pemisah | Lebar urut |
|---|---|---|---|---|
| Mikrobiologi | `26-1129` | — | `-` | 4 |
| Patologi Anatomi | `26.0919` | — | `.` | 4 |
| Patologi Klinik | `25039254` | — | **kosong** | **6** |

`BE-LAB-63` membangunnya dengan `-` dan empat digit bagi ketiganya — **cocok Mikrobiologi
saja** — lalu mengangkat selisihnya sebagai `LAB-OPEN-043` alih-alih menutupnya diam-diam.

### 24.2 `LabDisciplineSetting` bertambah dua kolom

| Ruas | Tipe | Keterangan |
|---|---|---|
| `reportNumberSeparator` | `string?`, maks 5 | Pemisah tahun dan nomor urut. **Teks kosong = sengaja tanpa pemisah**; `null` = belum pernah disetel, jatuh ke `-` |
| `reportNumberLength` | `int`, 1..12, default 4 | Lebar minimum nomor urut, diisi nol di depan |

**`null` dan teks kosong sengaja DIBEDAKAN**, dan itu satu-satunya kehalusan pada amandemen
ini. Patologi Klinik memang menempelkan tahun langsung pada nomornya, sehingga "tanpa
pemisah" adalah jawaban yang sah — bukan pertanyaan yang belum dijawab. Karena itu
`LabDisciplineSettingService` **tidak** menormalkan ruas ini menjadi `null` seperti ruas teks
lainnya.

### 24.3 Satu ruas baca-saja ditambahkan pada respons

| Ruas | Isi |
|---|---|
| `reportNumberExample` | Contoh nomor yang dihasilkan bentuk ini pada tahun berjalan — `26-0001`, `26.0001`, `26000001` |

Ia ada supaya kepala instalasi melihat akibat setelannya **sebelum** lembar pertama tercetak,
bukan sesudah.

### 24.4 Kenapa dua kolom, bukan satu template

Jalan `ReportNumberFormat` berisi `{yy}.{0000}` sempat dinilai dan **ditolak**: yang dibutuhkan
hanya dua hal dan keduanya berhingga — pemisah dan lebar. Kolom bertipe tegas dapat
divalidasi saat disimpan (`Range(1,12)`, `MaxLength(5)`); template teks bebas hanya gagal
ketika lembarnya sudah tercetak dan berada di tangan pasien.

### 24.5 AKIBAT YANG WAJIB DIBACA — mengubah bentuk MENGULANG penghitung

Nomor urut dihitung dengan mencocokkan **awalan tetap** nomor (`prefix` + dua digit tahun +
pemisah). Mengubah pemisah atau awalan berarti awalan tetapnya berubah, sehingga pencarian
nomor tertinggi **nol menemukan nomor lama** dan urutannya mulai dari satu lagi.

Terbukti saat pengujian: Patologi Anatomi sudah memiliki `26-0001`; sesudah pemisahnya diubah
menjadi `.`, pesanan berikutnya memperoleh **`26.0001`**, bukan `26.0002`.

> **Ini bukan cacat, dan bukan pula hal yang boleh dilupakan.** Dua seri penomoran dalam satu
> tahun pada satu disiplin adalah akibat langsung dari mengubah bentuknya di tengah tahun.
> Index unik atas `(Discipline, LabReportNumber)` tetap menjaga nol ada dua lembar bernomor
> sama — `26-0001` dan `26.0001` memang berbeda — tetapi **urutannya patah**, dan itu terbaca
> oleh siapa pun yang mengarsipkan lembar per nomor.
>
> **Anjuran: ubah bentuk nomor hanya pada pergantian tahun.**

### 24.6 Yang TIDAK diubah amandemen ini

| Yang tetap | Alasan |
|---|---|
| `OrderNumber` | `LAB-DEC-072` utuh — ia identitas internal dan sumber barcode |
| Index unik `(Discipline, LabReportNumber)` parsial | Nol alasan berubah |
| Alokasi per disiplin per tahun | `LAB-DEC-117` nol disentuh |
| `reportNumberPrefix` | Tetap ada dan tetap kosong pada ketiga baris awal |

### 24.7 Traceability `r29`

| Keputusan | Ruas | Dilaksanakan | Terbukti |
|---|---|---|---|
| `LAB-OPEN-043` ditutup | `reportNumberSeparator`, `reportNumberLength` | `BE-LAB-63` diperluas | Tiga pesanan nyata: `26.0001`, `26000001`, `26-0004` |

---

## 25. Amandemen `r30` — Permukaan baseline data induk Mikrobiologi, 2026-09-22

> ### ✅ STATUS: `approved` — 2026-09-22
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-22 |
> | Menutup | Selisih antara `r26`/`r27` dan `rules/backend/master-data-endpoint-standard.md` |
> | Sifat | **ADITIF.** Delapan endpoint ditambahkan; nol endpoint berubah route, verb, bentuk, atau hak akses |
> | Migration | **Nol.** Nol kolom, nol tabel, nol index |
> | Permission baru | **Nol.** Kedelapannya menumpang `Read` dan `Update` yang sudah ada |

### 25.1 Kenapa amandemen ini ada

`rules/backend/master-data-endpoint-standard.md` mewajibkan **sembilan** endpoint bagi setiap
grup data induk berkoleksi. Dua grup Mikrobiologi berdiri hanya dengan **lima**:

| Grup | Dikontrakkan | Dibangun | Kurang |
|---|---|---|---|
| `lab-susceptibility-breakpoints` | `r27` 22.5 — lima | `BE-LAB-60` — lima | `filters/metadata`, `summary`, `options`, `PATCH {id}/status` |
| `lab-procedure-microbiology-profiles` | `r27` 22.6 — "lima endpoint bergaya sama" | `BE-LAB-62` — lima | keempat yang sama |

**Ini kelalaian penulisan kontrak, bukan keputusan** — bentuk kelalaian yang sama persis
dengan `r8`, yang dahulu menambahkan dua endpoint baseline pada `Lab Specimen Type` atas alasan
identik. `r27` menyebut kelimanya dan berhenti di situ; nol baris menyatakan keempat sisanya
sengaja ditiadakan, dan nol alasan dapat dikemukakan mengapa dua grup Mikrobiologi berbeda dari
tujuh grup data induk Laboratorium lain yang sudah memenuhi baseline.

Selisihnya tidak terlihat sampai `FE-LAB-34` hendak dibangun: standar frontend
`master-data-feature-standard.md` menuntut layar data induk memuat kartu ringkasan, penyaring
yang bentuknya dibaca dari server, dan sakelar aktif per baris. Ketiganya mustahil dibangun di
atas lima endpoint.

### 25.2 Delapan endpoint yang ditambahkan

Keduanya memakai bentuk baku yang sama dengan grup data induk Laboratorium lain.

**`api/v1/health-services/laboratory-management/lab-susceptibility-breakpoints`**

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabSusceptibilityBreakpoint : Read` | **Tersedia** |
| `GET` | `/summary` | Enam angka ringkasan | `LabSusceptibilityBreakpoint : Read` | **Tersedia** |
| `GET` | `/options` | Pilihan berhalaman untuk dropdown | `LabSusceptibilityBreakpoint : Read` | **Tersedia** |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu baris | `LabSusceptibilityBreakpoint : Update` | **Tersedia** |

**`api/v1/health-services/laboratory-management/lab-procedure-microbiology-profiles`**

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, ditambah pilihan enum jenis biakan dan metode uji | `LabProcedureMicrobiologyProfile : Read` | **Tersedia** |
| `GET` | `/summary` | Lima angka ringkasan | `LabProcedureMicrobiologyProfile : Read` | **Tersedia** |
| `GET` | `/options` | Pilihan berhalaman untuk dropdown | `LabProcedureMicrobiologyProfile : Read` | **Tersedia** |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu pemetaan | `LabProcedureMicrobiologyProfile : Update` | **Tersedia** |

### 25.3 Bentuk `summary`

| Grup | Ruas |
|---|---|
| Breakpoint | `totalBreakpoint`, `activeBreakpoint`, `inactiveBreakpoint`, `coveredOrganism`, `coveredAntibiotic`, `missingDiscContent` |
| Profil | `totalProfile`, `activeProfile`, `inactiveProfile`, `usesSusceptibilitySet`, `withoutSusceptibilitySet` |

**Keempat angka cakupan dihitung atas baris AKTIF saja**, dan itu disengaja.
`coveredOrganism` menjawab "berapa kuman yang interpretasinya dapat dihitung hari ini" —
baris nonaktif nol dipakai penghitung `r27` 22.4, sehingga memasukkannya akan melaporkan
kesiapan yang tidak dimiliki. Ia dibuktikan pada bagian 25.6.

`missingDiscContent` menghitung breakpoint aktif yang antibiotiknya **nol** punya
`discContentUg`. Angka itu bukan kesalahan melainkan pekerjaan yang tersisa: tanpa kandungan
cakram, lembar antibiogram kehilangan kolom UG-nya.

### 25.4 Bentuk `options`

| Grup | Ruas | Penyaring |
|---|---|---|
| Breakpoint | `id`, `label`, `labOrganismId`, `labAntibioticId` | `search`, `onlyActive` (default `true`), `pageNumber`, `pageSize` |
| Profil | `id`, `procedureId`, `label`, `usesSusceptibilitySet` | sama |

`label` breakpoint berbentuk `"<nama kuman> — <nama antibiotik>"`. Kedua penunjuk **tetap
dikirim di samping label** karena pemanggil yang hendak menyaring antibiogram per kuman
membutuhkan penunjuknya, dan mengurainya kembali dari teks label adalah cara yang pasti pecah
pada nama kuman yang memuat tanda pisah.

### 25.5 `PATCH /{id}/status`

Permintaan: `{ "isActive": true | false }`. Jawaban: **baris utuh** dalam bentuk respons
detail yang sudah dikontrakkan, bukan sekadar `204`, supaya layar dapat memperbarui satu baris
tanpa memuat ulang daftarnya.

`404` ketika penunjuknya tidak ditemukan atau barisnya sudah terhapus.

> **`PATCH /{id}/status` dan `DELETE /{id}` bukan dua nama untuk satu hal.** `DELETE`
> menonaktifkan **dan** menandai `IsDelete`, sehingga barisnya lenyap dari daftar. `PATCH`
> hanya membalik `IsActive`, dan barisnya tetap terlihat beserta sakelarnya. Menggabungkan
> keduanya akan membuat menonaktifkan satu breakpoint sementara — hal yang lazim ketika
> pedoman CLSI sedang ditinjau — mustahil dibatalkan dari layar.

### 25.6 Bukti terhadap database sungguhan

Dijalankan 2026-09-22 atas `QuilvianNewDevYoga`, seluruhnya lewat HTTP.

| Yang diuji | Hasil |
|---|---|
| Kedelapan endpoint | `200` |
| `PATCH` breakpoint → `false` | `activeBreakpoint` 1→0, `inactiveBreakpoint` 0→1 |
| Akibatnya pada cakupan | `coveredOrganism` 1→0, `coveredAntibiotic` 1→0, `missingDiscContent` 1→0 — membuktikan 25.3 |
| `options?onlyActive=true` sesudahnya | `totalData` 0 |
| `options?onlyActive=false` sesudahnya | `totalData` 1 |
| `PATCH` profil → `false` | `activeProfile` 1→0, `usesSusceptibilitySet` 1→0 |
| `options?search=Leuko` / `search=zzz` | `totalData` 1 / 0 |
| `PATCH` dengan penunjuk asing | `404` beserta pesan Indonesia |
| Keduanya dikembalikan ke `true` | `activeBreakpoint` 1, `activeProfile` 1 — **data dev pulih seperti semula** |

### 25.7 Yang TIDAK diubah amandemen ini

| Butir | Alasan |
|---|---|
| Kelima endpoint lama pada kedua grup | Nol berubah route, verb, bentuk, maupun hak akses |
| `lab-discipline-settings` | **Sengaja tetap empat endpoint.** Standar backend menyebut varian sah **"master data pengaturan tunggal"**: baris yang jumlahnya tetap tiga dan hanya isinya berubah nol memerlukan `summary`, `metadata`, maupun `DELETE`. Bagian `r29` 24 nol tersentuh |
| Hak akses | Nol permission baru. `Read` dan `Update` yang sudah ada menaungi kedelapannya |
| Skema database | Nol migration |

### 25.8 Satu koreksi status yang dibawa serta

Bagian 22.5 menandai kelima endpoint breakpoint **`Rencana (belum tersedia)`** padahal
`BE-LAB-60` membangunnya pada 2026-09-21. Kolom statusnya dikoreksi menjadi **`Tersedia`**.
**Yang berubah hanya kolom status** — nol endpoint ditambah, dihapus, atau diubah oleh koreksi
itu.

### 25.9 Traceability `r30`

| Yang ditutup | Endpoint | Dilaksanakan | Terbukti |
|---|---|---|---|
| Selisih baseline data induk Mikrobiologi | Delapan | `BE-LAB-64` | Bagian 25.6 — seluruhnya terhadap `QuilvianNewDevYoga` |
| Status `22.5` yang tertinggal | — | Koreksi dokumen | Kelimanya dipanggil dan menjawab `200` |

---

## 26. Amandemen `r31` — Permukaan baseline dua data induk Mikrobiologi, 2026-09-22

> ### ✅ STATUS: `approved` — 2026-09-22
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-22 |
> | Menutup | Selisih `19.4` terhadap `rules/backend/master-data-endpoint-standard.md`, dan satu kolom yang nol punya jalan diisi |
> | Sifat | **ADITIF.** Delapan endpoint dan satu ruas ditambahkan; nol endpoint berubah route, verb, bentuk, atau hak akses |
> | Migration | **Nol.** `DiscContentUg` sudah ada pada tabel sejak `BE-LAB-60`; yang kurang hanya jalan keluarnya |
> | Permission baru | **Nol.** Kedelapannya menumpang `Read` dan `Update` yang sudah ada |

### 26.1 Kenapa amandemen ini ada

Ini **pengulangan `r30` pada dua grup berikutnya**, dan sebabnya sama persis: `r24` bagian 19.4
menyebut empat endpoint, empat endpoint itulah yang dibangun `BE-LAB-44`, dan
`master-data-endpoint-standard.md` nol dibaca saat itu.

| Grup | Dikontrakkan `r24` | Dibangun | Kurang |
|---|---|---|---|
| `lab-organisms` | empat | empat | `filters/metadata`, `summary`, `GET /{id}`, `PATCH {id}/status` |
| `lab-antibiotics` | empat | empat | keempat yang sama |

**`GET /{id}` adalah yang paling mahal di antara keempatnya.** Tanpa jalur detail, formulir ubah
yang dibuka lewat tautan langsung atau sesudah halaman disegarkan nol punya cara memuat
barisnya — dan **gagalnya diam**: layarnya sekadar tampak kosong. Modul ini sudah membayar kelas
kesalahan itu sekali lewat `r6`, sesudah `FE-LAB-03` diam-diam gagal di luar halaman daftar.
Roadmap frontend revision 33 sudah mencatatnya sebagai peringatan bagi `FE-LAB-27`; di sini ia
ditutup untuk kedua data induk Mikrobiologi.

### 26.2 Delapan endpoint yang ditambahkan

**`api/v1/health-services/laboratory-management/lab-organisms`**

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabOrganism : Read` | **Tersedia** |
| `GET` | `/summary` | Empat angka ringkasan | `LabOrganism : Read` | **Tersedia** |
| `GET` | `/{id}` | Satu baris beserta seluruh ruasnya | `LabOrganism : Read` | **Tersedia** |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu baris | `LabOrganism : Update` | **Tersedia** |

**`api/v1/health-services/laboratory-management/lab-antibiotics`**

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabAntibiotic : Read` | **Tersedia** |
| `GET` | `/summary` | Lima angka ringkasan | `LabAntibiotic : Read` | **Tersedia** |
| `GET` | `/{id}` | Satu baris beserta seluruh ruasnya | `LabAntibiotic : Read` | **Tersedia** |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu baris | `LabAntibiotic : Update` | **Tersedia** |

> ### `DELETE` tetap NOL disediakan, dan itu bukan kelalaian
>
> `r24` bagian 19.4 menolaknya atas alasan klinis: isolat yang sudah tercatat menunjuk ke baris
> ini, dan menghapusnya berarti menghapus temuan pasien. `AC-117` menuntut layarnya nol
> menampilkan tombol Hapus. Kedua grup karena itu berhenti di **delapan** endpoint, bukan
> sembilan — dan `filters/metadata` menyatakannya lewat `isDeletable: false`, supaya layar
> membacanya alih-alih menyimpulkan dari ada-tidaknya endpoint.

### 26.3 Satu ruas ditambahkan — `discContentUg`

| Ruas | Tipe | Ada pada |
|---|---|---|
| `discContentUg` | `int?` | `LabAntibioticResponse`, `CreateLabAntibioticRequest`, `UpdateLabAntibioticRequest` |

**Kolomnya sudah ada di tabel sejak `BE-LAB-60`, tetapi nol satu pun DTO membawanya.** Akibatnya
`missingDiscContent` pada ringkasan breakpoint (`r30` bagian 25.3) adalah angka yang **nol dapat
diturunkan dari layar mana pun** — ia melaporkan pekerjaan yang tersisa tanpa menyediakan jalan
mengerjakannya.

`null` berarti **belum diisi**, bukan nol mikrogram. Lembar antibiogram mencetaknya sebagai
kolom `UG`, dan baris tanpa angka ini tercetak dengan kolom kosong.

### 26.4 Bentuk `summary`

| Grup | Ruas |
|---|---|
| Organisme | `totalOrganism`, `activeOrganism`, `inactiveOrganism`, `withBreakpoint` |
| Antibiotik | `totalAntibiotic`, `activeAntibiotic`, `inactiveAntibiotic`, `withBreakpoint`, `missingDiscContent` |

**`withBreakpoint` menghitung baris yang AKTIF dan punya breakpoint AKTIF — kedua syarat.**
Menghitung hanya breakpoint aktif tanpa memeriksa barisnya sendiri menghasilkan ringkasan yang
membantah dirinya: nol organisme aktif, tetapi satu tercakup. Perilaku ini **dibuktikan** pada
bagian 26.6, bukan diasumsikan.

### 26.5 `PATCH /{id}/status` bukan jalan pintas `PUT /{id}`

`PUT` menuntut seluruh ruas dikirim. Menonaktifkan satu baris dari halaman daftar lewat `PUT`
karena itu memaksa layar memuat detailnya lebih dulu hanya untuk mengirim balik ruas yang nol
berubah — dan **setiap ruas yang ikut terkirim adalah ruas yang dapat tertimpa nilai basi**.

Permintaan: `{ "isActive": true | false }`. Jawaban: baris utuh. `404` bila penunjuknya tidak
ditemukan.

### 26.6 Bukti terhadap database sungguhan

Dijalankan 2026-09-22 atas `QuilvianNewDevYoga`, seluruhnya lewat HTTPS.

| Yang diuji | Hasil |
|---|---|
| Kedelapan endpoint baru | `200` |
| `GET /{id}` penunjuk asing | `404` |
| `PATCH` penunjuk asing | `404` |
| `PUT` antibiotik dengan `discContentUg: 10` | Tersimpan dan terbaca |
| `missingDiscContent` ringkasan **antibiotik** sesudahnya | 1 → **0** |
| `missingDiscContent` ringkasan **breakpoint** sesudahnya | 1 → **0** |
| Kolom `discContentUg` pada daftar breakpoint | `null` → **10** |
| `PATCH` organisme → `false` | `activeOrganism` 1→0, `withBreakpoint` 1→**0** |
| `GET /options` sesudahnya | `totalData` **0** — `VAL-85` tegak, kuman nonaktif nol dapat dipilih |
| `GET /` sesudahnya | `totalData` **1** — `AC-118` tegak, barisnya tetap terlihat |
| Seluruhnya dikembalikan | `missingDiscContent` kembali 1, keduanya aktif — **data dev pulih seperti semula** |
| Baris `SysActionAccess` sesudah seeder | **3 per controller** — `Read`, `Create`, `Update`; **nol baris `Delete`**, sejalan dengan nol endpoint `DELETE` |

### 26.7 Yang TIDAK diubah amandemen ini

| Butir | Alasan |
|---|---|
| Keempat endpoint lama pada kedua grup | Nol berubah route, verb, bentuk, maupun hak akses |
| `DELETE` | Bagian 26.2 — ditolak atas alasan klinis, bukan kelalaian |
| Hak akses | Nol permission baru |
| Skema database | Nol migration — `DiscContentUg` sudah ada sejak `BE-LAB-60` |

### 26.8 Satu koreksi status yang dibawa serta

Bagian 19.4 menandai kedelapan endpoint lama **`Rencana (belum tersedia)`** padahal `BE-LAB-44`
membangunnya 2026-09-18. Kolom statusnya dikoreksi menjadi **`Tersedia`**. Yang berubah hanya
kolom status.

### 26.9 Traceability `r31`

| Yang ditutup | Endpoint/ruas | Dilaksanakan | Terbukti |
|---|---|---|---|
| Selisih baseline `19.4` | Delapan endpoint | `BE-LAB-65` | Bagian 26.6 |
| `missingDiscContent` nol punya jalan diisi | `discContentUg` | `BE-LAB-65` | 1 → 0 pada **kedua** ringkasan |
| Status `19.4` yang tertinggal | — | Koreksi dokumen | Kedelapannya dipanggil dan menjawab `200` |

---

## 27. Amandemen `r32` — Permukaan baseline tiga data induk Patologi Anatomi, 2026-09-23

> ### ✅ STATUS: `approved` — 2026-09-23
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-23 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-23, memilih **"Setujui penuh — 11 endpoint"** atas usul `BE-LAB-66` bagian 6ae.6 |
> | Menutup | Selisih bagian `20` terhadap `rules/backend/master-data-endpoint-standard.md` pada ketiga grup Patologi Anatomi |
> | Sifat | **ADITIF.** Sebelas endpoint ditambahkan; nol endpoint berubah route, verb, bentuk, atau hak akses |
> | Migration | **Nol.** Keempat tabel berdiri sejak `BE-LAB-50`; yang kurang hanya jalan keluarnya |
> | Permission baru | **Nol.** Kesebelasnya menumpang `Read` dan `Update` yang sudah ada |

### 27.1 Kenapa amandemen ini ada

Ini **pengulangan `r30` dan `r31` pada tiga grup terakhir**, dan sebabnya sama persis: `r25`
menyebut sepuluh endpoint data induk, sepuluh itulah yang dibangun `BE-LAB-50`, dan
`master-data-endpoint-standard.md` nol dibaca saat itu.

Bedanya dengan dua pendahulunya: **selisih ini sudah diketahui sejak 2026-09-22 dan sengaja
dicatat.** `BE-LAB-65` bagian 6ad.1 menyapu kedua puluh dua controller Laboratorium, menemukan
ketiga grup ini kurang, lalu meninggalkannya — mengerjakannya di sana berarti dua task dalam satu
pemanggilan. Amandemen ini menutup catatan itu.

| Grup | Dikontrakkan `r25` | Dibangun | Kurang |
|---|---|---|---|
| `lab-pathology-parameters` | empat | empat | `filters/metadata`, `summary`, `GET /{id}`, `PATCH {id}/status` |
| `lab-pathology-categories` | enam | enam | keempat yang sama |
| `lab-procedure-pathology-categories` | empat | empat | `filters/metadata`, `summary`, `GET /{id}` — **tiga**, lihat 27.4 |

### 27.2 Sebelas endpoint yang ditambahkan

**`api/v1/health-services/laboratory-management/lab-pathology-parameters`**

| Method | Path | Kegunaan | Hak akses |
|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabPathologyParameter : Read` |
| `GET` | `/summary` | Empat angka ringkasan | `LabPathologyParameter : Read` |
| `GET` | `/{id}` | Satu baris beserta seluruh ruasnya | `LabPathologyParameter : Read` |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu baris | `LabPathologyParameter : Update` |

**`api/v1/health-services/laboratory-management/lab-pathology-categories`**

| Method | Path | Kegunaan | Hak akses |
|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabPathologyCategory : Read` |
| `GET` | `/summary` | Empat angka ringkasan | `LabPathologyCategory : Read` |
| `GET` | `/{id}` | Satu baris beserta jumlah keberlakuannya | `LabPathologyCategory : Read` |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan satu baris | `LabPathologyCategory : Update` |

**`api/v1/health-services/laboratory-management/lab-procedure-pathology-categories`**

| Method | Path | Kegunaan | Hak akses |
|---|---|---|---|
| `GET` | `/filters/metadata` | Bentuk penyaring, pengurutan, dan ukuran halaman | `LabPathologyCategory : Read` |
| `GET` | `/summary` | Tiga angka ringkasan, termasuk `unmappedProcedure` | `LabPathologyCategory : Read` |
| `GET` | `/{id}` | Satu pemetaan beserta pemeriksaan dan golongannya | `LabPathologyCategory : Read` |

### 27.3 Bentuk `summary`

| Grup | Ruas |
|---|---|
| Parameter | `totalParameter`, `activeParameter`, `inactiveParameter`, `usedInCategory` |
| Golongan | `totalCategory`, `activeCategory`, `inactiveCategory`, `withParameter` |
| Pemetaan | `totalProcedure`, `mappedProcedure`, `unmappedProcedure` |

**`usedInCategory` dan `withParameter` dihitung dari keberlakuan yang hidup** — baris
`LabPathologyParameterCategory` yang belum ditandai terhapus. Keduanya menjawab pertanyaan yang
sama dari dua arah: parameter yang nol pernah dipakai golongan mana pun, dan golongan yang nol
punya satu pun ruas. **Golongan tanpa ruas menghasilkan formulir kosong**, dan tanpa angka ini
keadaannya baru ketahuan ketika patolog sudah membuka layar hasil.

**`unmappedProcedure` bukan hiasan.** Ia angka yang menjawab penahan `FE-LAB-28`: berapa jenis
pemeriksaan Patologi Anatomi yang belum digolongkan. Ketiganya memakai definisi yang **sama
persis** dengan `GET /suggestions` yang sudah berjalan — `IsLaboratory` benar dan `LabDiscipline`
bernilai `AnatomicalPathology`. Memakai definisi lain akan membuat ringkasan dan daftar usulan
saling membantah.

### 27.4 `PATCH /{id}/status` dan `GET /options` NOL berlaku bagi grup pemetaan

**`LabProcedurePathologyCategory` nol punya `IsActive`.** Ia memuat `Id`, `ProcedureId`,
`LabPathologyCategoryId`, dan dua navigasi di atas `IdentityModel` — baris pemetaan, bukan data
induk berstatus. Menambahkan kolom status di atasnya berarti **migration**, dan itu keluar dari
sifat aditif amandemen ini. Memindahkan penggolongan satu pemeriksaan dilakukan lewat `PUT /{id}`
yang sudah ada sejak `r25`.

**`GET /options` nol dibangun bagi grup itu.** Nol satu pun layar memilih sebuah *pemetaan* dari
kotak pilihan — yang dipilih adalah jenis pemeriksaan dan golongannya, dan keduanya sudah punya
`/options` sendiri. `QBE-OPT-001` menetapkan options disediakan **hanya bila dikonsumsi**;
membangunnya di sini berarti mengulang pola `BE-LAB-26`, yaitu sesuatu yang berdiri tanpa pembaca
lalu nol menghasilkan galat apa pun sampai seseorang membutuhkannya.

> Bagian 6ad.1 pada roadmap backend sempat mencatat grup ini *"kurang kelimanya"*. Angka itu
> diturunkan dari baseline sembilan tanpa memeriksa entity-nya. **Tiga** yang benar-benar
> berlaku, dan ini koreksinya — bukan pengurangan cakupan.

### 27.5 `DELETE` tetap NOL disediakan pada ketiganya

Alasannya sama dengan `r24` 19.4 dan `r31` 26.2, dan di sini lebih tajam: **parameter yang
dihapus menarik ruas dari laporan pasien yang sudah tersimpan**, dan **golongan yang dihapus
membuat pesanan lama nol punya bentuk formulir**. `AC-143` menuntut layarnya nol menampilkan
tombol Hapus.

Ketiga `filters/metadata` menyatakannya lewat `isDeletable: false`, supaya layar membacanya
alih-alih menyimpulkan dari ada-tidaknya endpoint.

### 27.6 Yang NOL berubah

| Butir | Alasan |
|---|---|
| Kesepuluh endpoint lama pada ketiga grup | Nol berubah route, verb, bentuk, maupun hak akses |
| `{id}/parameters` dan `suggestions` | Endpoint tambahan di luar baseline, sah menurut standar bagian 3, dan sudah dipakai rancangan `FE-LAB-27` |
| `DELETE` | Bagian 27.5 |
| Hak akses | Nol permission baru; grup pemetaan tetap menumpang `LabPathologyCategory` |
| Skema database | **Nol migration** |

### 27.7 Traceability `r32`

| Yang ditutup | Endpoint | Dilaksanakan | Terbukti |
|---|---|---|---|
| Selisih baseline ketiga grup PA | Sebelas endpoint | `BE-LAB-66` | `AC-192`..`AC-194`, roadmap bagian 6af |
| Penahan `FE-LAB-27` | Keseluruhan | `BE-LAB-66` | Ketiga layar dapat dibangun sesuai `master-data-feature-standard` |
| Catatan `BE-LAB-65` 6ad.1 | — | `BE-LAB-66` | Ketiga grup nol lagi tercatat kurang |

---

## 28. Amandemen `r33` — Perluasan hasil Patologi Klinik dan perbaikan `S4b`, 2026-09-24

> ### ✅ STATUS: `approved` — 2026-09-24
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-24 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-24: *"kerjakan semua langkah"*, atas daftar langkah yang butir pertamanya berbunyi *"Setujui empat kontrak `EPIC-LAB-14`, termasuk perubahan route secara eksplisit"*. **Pencabutan tiga route `/result/microbiology/*` (28.4) termasuk yang disetujui.** Usulan teks penanda hasil pilihan (`02-backend-architecture.md` 19.10 butir 2) **tidak** termasuk dan tetap terbuka |
> | `input_revision` | decisions rev 71; capability map rev 5; `02-backend-architecture.md` rev 9 bagian 19 |
> | Keputusan | `LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-146`, `LAB-DEC-147`, `LAB-DEC-149`, `LAB-FE-015` |
> | Sifat | **Sebagian memecah kompatibilitas** — tiga route dicabut dan digantikan route netral (28.4). Selebihnya aditif |
> | Migration | **Nol** |
> | Permission | Satu resource baru `LabExaminationResult` — `LAB-PERM-v1` revision 10 |
> | Header dokumen | Tertinggal sejak `r26` (tertulis `r25`); dirapikan bersama amandemen ini |

### 28.1 Kenapa amandemen ini ada

Putaran 14 dan 15 memutuskan tiga hal yang menyentuh jalur hasil yang sudah berdiri:

1. **Siapa boleh menulis hasil** — tindakan atas hasil dipisah ke izin tersendiri (`LAB-DEC-146`),
   sebab hari ini satu izin `LabExamination : Update` juga dipegang dokter pemesan untuk cito.
2. **Final harus stabil** — hasil yang sudah Final ditolak bila disimpan ulang (`LAB-DEC-147`).
3. **Patologi Klinik mendapat Draft/Final/Reopen/konsultasi** dan diisi di **halaman per order**
   (`LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-149`), dengan penanda `L`/`H` berupa teks
   (`LAB-FE-015`).

### 28.2 `[Tags("Health Services / Laboratory Management / Lab Examination")]`

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`
Contract version: `LAB-API-v1` `r33` — status `draft`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId}/results` | Membaca **seluruh** pemeriksaan Patologi Klinik yang tidak batal pada satu order beserta bentuk hasil, nilai, penanda, Final, dan konsultasinya — satu panggilan untuk satu halaman | `LabExamination : Read` | - | `ApiResponse<List<LabExaminationResultFormResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/result` | Membaca bentuk dan isi hasil satu pemeriksaan | `LabExamination : Read` | - | `ApiResponse<LabExaminationResultFormResponse>` — **ruas bertambah**, 28.3 | Sudah ada — **diperbarui** |
| `PUT` | `/{id}/result` | Mengisi hasil Patologi Klinik | **`LabExaminationResult : Update`** — sebelumnya `LabExamination : Update` | `LabExaminationResultRequest` | `ApiResponse<LabExaminationResultResponse>` — tambah `referenceFlag` | Sudah ada — **hak akses dan penjaga berubah** |
| `PUT` | `/{id}/result/microbiology` | Mengisi hasil Mikrobiologi | **`LabExaminationResult : Update`** | `LabMicrobiologyResultRequest` | `ApiResponse<LabMicrobiologyResultResponse>` | Sudah ada — **hak akses dan penjaga berubah** |
| `POST` | `/{id}/result/finalize` | Menyatakan penulisan hasil selesai — **bukan rilis** — untuk Patologi Klinik dan Mikrobiologi | **`LabExaminationResult : Update`** | - | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — menggantikan `/result/microbiology/finalize` |
| `POST` | `/{id}/result/reopen` | Membuka kembali penulisan sebelum validasi; alasan wajib | **`LabExaminationResult : Update`** | `LabReopenRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — menggantikan `/result/microbiology/reopen` |
| `PUT` | `/{id}/result/consultation` | Mencatat siapa mengonsultasikan, kepada siapa, kapan | **`LabExaminationResult : Update`** | `LabConsultationRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — menggantikan `/result/microbiology/consultation` |

**Tidak berubah:** `POST /{id}/cancel`, `PUT /{id}/urgency`, dan `PUT /{id}/duplo` tetap
`LabExamination : Update`; `GET /{id}/result/microbiology` dan
`GET /{id}/confirming-doctor-options` tetap `LabExamination : Read`. Seluruh jalur laporan
Patologi Anatomi tidak disentuh.

**Kode status dan artinya bagi pengguna:**

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `200` | Berhasil | — |
| `403` | Pengguna tidak memegang `LabExaminationResult : Update` — misalnya dokter pemesan | Anda tidak punya hak mengisi atau menyelesaikan hasil laboratorium |
| `404` | Pemeriksaan atau order tidak ditemukan | Data tidak ditemukan |
| `409` | Hasil sudah Final ketika disimpan ulang atau dicatat konsultasinya (`VAL-120`, `VAL-121`); Final ditekan dua kali; atau baris baru saja diubah orang lain (token `Version`) | Hasil ini sudah dinyatakan selesai. Buka kembali lebih dulu bila perlu diubah |
| `422` | Isian tidak sah — Reopen tanpa alasan (aturan yang sudah berjalan), Reopen atas hasil yang belum Final (`VAL-107`), tindakan atas pemeriksaan Patologi Anatomi (`VAL-122`), atau order bukan Patologi Klinik pada jalur baca per order (`VAL-123`) | Pesan per aturan pada `LAB-VAL-v1` `r11` |

### 28.3 Ruas respons yang bertambah

**`LabExaminationResultFormResponse`** — dipakai `GET /{id}/result` dan jalur baca per order:

| Ruas | Tipe | Boleh kosong | Arti |
|---|---|:---:|---|
| `urgency` | string | Tidak | `Routine` atau `Cito` — supaya halaman dapat mendahulukan pemeriksaan cito |
| `referenceFlag` | string | Ya | `Normal`, `Low`, `High`, atau `OutOfReference`. Kosong bila hasil belum diisi atau batas nilainya tidak punya rentang |
| `isFinalized` | bool | Tidak | `finalizedAt` terisi |
| `finalizedAt` | DateTime | Ya | Kapan penulis menyatakan selesai |
| `finalizedByUserId` | Guid | Ya | Siapa yang menyatakan selesai |
| `reopenCount` | int | Tidak | Berapa kali penulisan dibuka kembali |
| `isConsulted` | bool | Tidak | `consultedAt` terisi |
| `consultedToName` | string | Ya | Kepada siapa dikonsultasikan |
| `consultedAt` | DateTime | Ya | Kapan dikonsultasikan |

**`LabExaminationResultResponse`** — dipakai `PUT /{id}/result`: tambah `referenceFlag`.
`isOutOfNormalRange` **tetap** dikirim demi konsumen lama.

**Contoh `referenceFlag`:**

| Hasil | Batas normal | `referenceFlag` | Tampil |
|---|---|---|---|
| Kalium 6,4 mmol/L | 3,5 – 5,1 | `High` | `H 6,4` |
| Hemoglobin 9,4 g/dL | 13,0 – 17,0 | `Low` | `L 9,4` |
| Natrium 140 mmol/L | 135 – 145 | `Normal` | `140` |
| Protein urin `+2` | pilihan `+1`, `+2` ditandai di luar rujukan | `OutOfReference` | `+2 — Di luar rujukan` (usulan, 19.10 butir 2) |

Penanda dihitung dari **batas nilai yang tersimpan bersama hasil** (`ResultValueBoundId`), bukan
batas yang berlaku hari ini. **Nilai kritis tidak termasuk** — itu `S5`.

### 28.4 Perubahan yang memecah kompatibilitas

| Dicabut | Pengganti | Konsumen yang terdampak |
|---|---|---|
| `POST /{id}/result/microbiology/finalize` | `POST /{id}/result/finalize` | Frontend `lab-microbiology-result-constants.jsx:16` |
| `POST /{id}/result/microbiology/reopen` | `POST /{id}/result/reopen` | Frontend `lab-microbiology-result-constants.jsx:19` |
| `PUT /{id}/result/microbiology/consultation` | `PUT /{id}/result/consultation` | Frontend `lab-microbiology-result-constants.jsx:22` |

**Penilaian konsumen:** nol konsumen lain di kedua repository; `S4b` belum masuk Rilis 1.
Backend dan frontend **wajib dirilis bersama**. Alternatif bila pemilik menolak:
`02-backend-architecture.md` 19.10 butir 1.

### 28.5 Traceability

| Yang dikontrakkan | Keputusan | AC |
|---|---|---|
| Izin hasil pada lima tindakan | `LAB-DEC-146` | `AC-221`..`AC-224` |
| `409` sesudah Final | `LAB-DEC-147` | `AC-225`..`AC-228` |
| Final, Reopen, konsultasi netral disiplin | `LAB-DEC-135`, `LAB-DEC-141` | `AC-196`, `AC-197`, `AC-214` |
| Jalur baca per order | `LAB-DEC-149` | `AC-234`, `AC-236` |
| `referenceFlag` | `LAB-FE-015` | `AC-219` |

## 29. Amandemen `r34` — Validasi dan rilis hasil Patologi Klinik (`S4`), 2026-09-25

> ### ✅ STATUS: `approved` — 2026-09-25
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-25, apa adanya: *"Setujui kelima kontrak beserta 10 butir itu dan lanjut ke /quilvian-engineering-skills:plan-module-delivery"*. **Kesepuluh butir `02-backend-architecture.md` 20.10 termasuk yang disetujui**, dalam bunyi usulan rancangannya — butir 5 (bunyi penanda) **kata per kata**, dan butir 6 (penanda tangan dokumen rekam medis) **pilihan A: perilis** |
> | `input_revision` | decisions rev 74; capability map rev 5; `LAB-RCG-001-r8` bagian 0C; `LAB-DA-001` rev 8 bagian A5; `02-backend-architecture.md` rev 10 bagian 20 |
> | Keputusan | `LAB-DEC-003`, `LAB-DEC-008`, `LAB-DEC-017`, `LAB-DEC-080`, `LAB-DEC-082`, `LAB-DEC-120`, `LAB-DEC-135`, `LAB-DEC-138`, `LAB-DEC-142`, `LAB-DEC-143`, `LAB-DEC-148`, `LAB-DEC-150` |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` **untuk desain saja** — pemakaian nyata tertahan `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016` |
> | Dibangun di atas | `r33` bagian 28 (**approved**, belum dibangun): resource `LabExaminationResult`, route netral Final/Reopen, jalur baca per order |
> | Sifat | **Aditif**, dengan dua perubahan perilaku yang disengaja (29.8) |
> | Migration | **Satu** — `AddLabResultValidationAndRelease` (`02-backend-architecture.md` 20.7) |
> | Permission | Tiga aksi baru pada `LabExaminationResult` dan dua resource data induk — `LAB-PERM-v1` revision 11 |
> | Yang wajib disetujui tersendiri | Sepuluh butir `02-backend-architecture.md` 20.10 — termasuk **bunyi penanda yang tercetak** dan **penanda tangan dokumen rekam medis** |

### 29.1 Kenapa amandemen ini ada

Sampai `r33`, hasil Patologi Klinik berhenti di Final: penulisnya selesai menulis, tetapi **tidak
seorang pun dapat menyatakannya sah**. Amandemen ini menambah tiga tindakan yang sudah diputuskan
— **Validasi** oleh dokter berkewenangan laboratorium (`LAB-DEC-150`), **Rilis** oleh orang kedua
(`LAB-DEC-120`), dan ***Kembalikan ke analis*** sebelum rilis (`LAB-DEC-138`) — beserta antrean
yang menyajikan hasil yang menunggu, dan dua daftar alasan terkendali yang dibutuhkan keduanya.

### 29.2 `[Tags("Health Services / Laboratory Management / Lab Examination")]`

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`
Contract version: `LAB-API-v1` `r34` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/result/validate` | Menyatakan angka hasil Patologi Klinik yang sudah Final **benar** | `LabExaminationResult : Validate` | `LabResultSignOffRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/result/release` | Merilis hasil tervalidasi sehingga menjadi dokumen klinis pasien — **sekaligus** mendaftarkannya ke rekam medis | `LabExaminationResult : Release` | `LabResultSignOffRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/result/return` | Mengembalikan hasil tervalidasi yang **belum** dirilis kepada analis; hasil kembali Draft | `LabExaminationResult : Return` | `LabResultReturnRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/result/reopen` | Tetap — kini **ditolak** bila hasil sudah divalidasi (`VAL-136`) | `LabExaminationResult : Update` | `LabReopenRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — lahir `r33`, penjaganya bertambah di sini |
| `GET` | `/by-order/{labOrderId}/results` | Tetap — setiap baris bertambah ruas validasi dan rilis (29.3) | `LabExamination : Read` | - | `ApiResponse<List<LabExaminationResultFormResponse>>` | **Rencana (belum tersedia)** — lahir `r33` |
| `GET` | `/{id}/result` | Tetap — ruas bertambah sama | `LabExamination : Read` | - | `ApiResponse<LabExaminationResultFormResponse>` | Sudah ada — **diperbarui** |
| `POST` | `/{id}/cancel` | Tetap — kini **ditolak** bila hasil pemeriksaan sudah dirilis (`VAL-143`, arah sementara `DEC-LAB-019`) | `LabExamination : Update` | Tetap | Tetap | Sudah ada — **penjaga bertambah** |

**Hanya Patologi Klinik.** Ketiga tindakan baru menolak pemeriksaan Mikrobiologi dan Patologi
Anatomi dengan `422` `VAL-126`; validasi dan rilis keduanya adalah `S4d` dan `S4e`.

**Kode status dan artinya bagi pengguna:**

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `200` | Berhasil | — |
| `403` | (a) Pengguna tidak memegang aksi `Validate`, `Release`, atau `Return` — lapis jabatan. (b) Pengguna memegangnya tetapi **tidak ditunjuk** pada kredensial Human Resource — lapis orang (`VAL-128`) | (a) *"Anda tidak punya hak memvalidasi hasil laboratorium."* (b) Pesan menyebut **sebabnya** — belum ditunjuk, masa berlaku habis, belum berlaku, ditangguhkan, dicabut, layanan klinis diblokir, atau akun belum terhubung data tenaga kerja (`AC-233`) |
| `404` | Pemeriksaan, alasan, atau order tidak ditemukan | Data tidak ditemukan |
| `409` | Sudah divalidasi (`VAL-125`); sudah dirilis (`VAL-133`); dikembalikan sesudah dirilis (`VAL-134`); Reopen sesudah validasi (`VAL-136`); baris baru saja diubah orang lain — token `Version` (`02-backend-architecture.md` 20.1) | Pesan per aturan pada `LAB-VAL-v1` `r12` |
| `422` | Belum Final (`VAL-124`); bukan Patologi Klinik (`VAL-126`); batal atau gugur (`VAL-127`); merangkap peran tanpa alasan pengecualian (`VAL-129`, `VAL-131`); alasan tidak sah atau catatan wajib kosong (`VAL-132`, `VAL-135`); pengisi hasil tidak tercatat (`VAL-130`); belum divalidasi saat dirilis atau dikembalikan (`VAL-133`, `VAL-134`); pendaftaran rekam medis gagal (`VAL-137`) | Pesan per aturan |
| `503` | Data kewenangan Human Resource **tidak dapat dibaca** saat itu | *"Data kewenangan klinis tidak dapat dibaca saat ini. Tindakan tidak dilakukan; coba lagi."* — **fail-closed**, tidak pernah diteruskan sebagai izin |

### 29.3 Bentuk permintaan dan ruas respons

**`LabResultSignOffRequest`** — dipakai Validasi **dan** Rilis:

| Ruas | Tipe | Wajib | Batas | Arti |
|---|---|:---:|---|---|
| `exceptionReasonId` | Guid | Bila pelaku merangkap peran | Alasan **aktif** pada `lab-four-eyes-exception-reasons` | Validasi: pelaku juga pengisi hasil. Rilis: pelaku juga pemvalidasi. **Dikirim tanpa perlu → ditolak** `422`, supaya penanda pengecualian tidak pernah tercatat pada hasil yang tidak merangkap |
| `exceptionNote` | string | Bila alasannya `requiresNote` | Maks. 500 karakter | Catatan bebas; disimpan pada riwayat, **tidak** tercetak |

Contoh — dr. Bima merilis Kalium yang ia validasi sendiri pukul 02.14:

```json
{
  "exceptionReasonId": "4f1c2e0a-6b1d-4c1e-9a55-0d3c2b7e8f10",
  "exceptionNote": null
}
```

**`LabResultReturnRequest`:**

| Ruas | Tipe | Wajib | Batas | Arti |
|---|---|:---:|---|---|
| `correctionReasonId` | Guid | Ya | Alasan **aktif** pada `lab-result-correction-reasons` | Kenapa hasil dikembalikan |
| `note` | string | Bila alasannya `requiresNote` | Maks. 500 karakter | Catatan bebas pada riwayat |

**Ruas yang bertambah pada `LabExaminationCompletionResponse`, `LabExaminationResultFormResponse`,
dan setiap baris jalur baca per order:**

| Ruas | Tipe | Boleh kosong | Arti |
|---|---|:---:|---|
| `resultStatus` | string | Tidak | Keadaan **turunan**: `NotEntered`, `Draft`, `Final`, `Validated`, `Released` (`LAB-DEC-080`) — bukan kolom tersimpan |
| `isValidated` | bool | Tidak | `validatedAt` terisi |
| `validatedAt` | DateTime | Ya | Kapan divalidasi |
| `validatedByUserId` | Guid | Ya | Pemvalidasi |
| `validatedByName` | string | Ya | Nama pemvalidasi — baris *Validasi oleh* |
| `validatedByPositionName` | string | Ya | Jabatan pemvalidasi **saat itu** |
| `validationExceptionMarker` | string | Ya | Bunyi penanda bila pemvalidasi juga pengisi — usulan 20.10 butir 5. Kosong bila tidak merangkap |
| `isReleased` | bool | Tidak | `releasedAt` terisi. **Kini bernilai sebenarnya** untuk Patologi Klinik; Mikrobiologi tetap `false` sampai `S4d` |
| `releasedAt` | DateTime | Ya | Kapan dirilis |
| `releasedByUserId` | Guid | Ya | Perilis |
| `releasedByName` | string | Ya | Nama perilis — baris *Otorisasi oleh* (`LAB-DEC-120`) |
| `releasedByPositionName` | string | Ya | Jabatan perilis saat itu — **usulan** 20.10 butir 1 |
| `releaseExceptionMarker` | string | Ya | Bunyi penanda bila perilis juga pemvalidasi |
| `deliveryBlockedReason` | string | Ya | Kosong bila sudah dirilis. Selebihnya tetap: *"Hasil ini belum dirilis, sehingga belum boleh dikirim kepada pasien."* |
| `resultEnteredByUserId` | Guid | Ya | **Hanya pada `LabExaminationResultFormResponse`** — supaya layar dapat memperingatkan pengisi **sebelum** ia menekan Validasi |

Contoh respons sesudah rilis berpengecualian:

```json
{
  "labExaminationId": "0a7d2c1e-3f4b-4e55-8c21-9b6a0e4d7f33",
  "procedureName": "Kalium",
  "resultStatus": "Released",
  "isFinalized": true,
  "isValidated": true,
  "validatedAt": "2026-09-26T19:12:00Z",
  "validatedByName": "dr. Contoh Pemvalidasi, Sp.PK",
  "validatedByPositionName": "Dokter Penanggung Jawab Laboratorium",
  "validationExceptionMarker": null,
  "isReleased": true,
  "releasedAt": "2026-09-26T19:14:00Z",
  "releasedByName": "dr. Contoh Pemvalidasi, Sp.PK",
  "releasedByPositionName": "Dokter Penanggung Jawab Laboratorium",
  "releaseExceptionMarker": "Dirilis oleh pemvalidasi sendiri — dr. Contoh Pemvalidasi, Sp.PK — Shift tunggal, tidak ada dokter lain bertugas",
  "deliveryBlockedReason": null
}
```

Nama pada contoh adalah **samaran**.

### 29.4 `[Tags("Health Services / Laboratory Management / Lab Worklist")]`

Base URL: `api/v1/health-services/laboratory-management/lab-worklists`
Contract version: `LAB-API-v1` `r34` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/validation-queue` | Antrean hasil Patologi Klinik yang **menunggu validasi** atau **menunggu rilis** | `LabWorklist : Read` | `LabValidationQueueQuery` | `ApiResponse<PagedResult<LabValidationQueueItemResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/pending` | Tetap — pemeriksaan yang sudah **dirilis** kini tidak lagi termasuk | `LabWorklist : Read` | `LabWorklistPagedQuery` | Tetap | Sudah ada — **perilaku berubah** (29.8) |
| `GET` | `/cito-overdue` | Tetap — keterlambatan berhenti dihitung saat pemeriksaan **dirilis** (`AC-17`) | `LabWorklist : Read` | `LabWorklistPagedQuery` | Tetap | Sudah ada — **perilaku berubah** (29.8) |

**`LabValidationQueueQuery`** — mewarisi `LabWorklistPagedQuery` (`pageNumber`, `pageSize`,
`onlyCito`, `search`), ditambah:

| Ruas | Tipe | Wajib | Nilai |
|---|---|:---:|---|
| `stage` | string | Ya | `AwaitingValidation` — Final, belum divalidasi. `AwaitingRelease` — tervalidasi, belum dirilis |

Disiplin **selalu Patologi Klinik** pada `r34`; ruas `discipline` diabaikan. Urutan: **cito lebih
dulu**, lalu yang paling lama menunggu (`LAB-FE-006`).

**`LabValidationQueueItemResponse`:** `examinationId`, `labOrderId`, `orderNumber`, `encounterId`,
`patientName`, `medicalRecordNumber`, `procedureName`, `urgency`, `resultStatus`,
`referenceFlag`, `finalizedAt`, `validatedAt`, `validatedByName`, `waitingSince` — `finalizedAt`
untuk tahap validasi, `validatedAt` untuk tahap rilis.

### 29.5 Ruas `resultProgress` — label order turunan

| Endpoint | Tag | Perubahan |
|---|---|---|
| `GET /lab-monitoring/clinical-pathology` | `Health Services / Laboratory Management / Lab Monitoring` | Setiap item bertambah `resultProgress` |
| `GET /lab-orders/{id}` | `Health Services / Laboratory Management / Lab Order` | Detail bertambah `resultProgress` |

| Nilai | Tampil | Kapan |
|---|---|---|
| `InProgress` | *Dalam Pemeriksaan* | Masih ada pemeriksaan tidak batal yang belum dirilis |
| `AllReleased` | *Selesai* | Seluruh pemeriksaan tidak batal sudah dirilis |
| kosong | — | Order tanpa pemeriksaan tidak batal, atau bukan Patologi Klinik |

**Nol kolom tersimpan** (`LAB-DEC-135`, `AC-199`). Namanya sengaja **bukan** `Completed`:
`orderStatus` = `Completed` sudah ada dengan arti *ditandai selesai secara manual*, dan kedua arti
itu belum diselaraskan — `LAB-CONFLICT-014`.

### 29.6 Dua data induk alasan

#### `[Tags("Health Services / Laboratory Management / Lab Result Correction Reason")]`

Base URL: `api/v1/health-services/laboratory-management/lab-result-correction-reasons`
Contract version: `LAB-API-v1` `r34` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar alasan, berhalaman | `LabResultCorrectionReason : Read` | `LabResultReasonPagedQuery` | `ApiResponse<PagedResult<LabResultReasonResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Pilihan alasan **aktif** untuk *Kembalikan ke analis* | `LabResultCorrectionReason : Read` | - | `ApiResponse<PagedResult<LabResultReasonOptionResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/filters/metadata` | Pilihan penyaring layar | `LabResultCorrectionReason : Read` | - | `ApiResponse<LabResultReasonFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Jumlah aktif, nonaktif, dan wajib catatan | `LabResultCorrectionReason : Read` | - | `ApiResponse<LabResultReasonSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail satu alasan | `LabResultCorrectionReason : Read` | - | `ApiResponse<LabResultReasonResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah alasan | `LabResultCorrectionReason : Create` | `LabResultReasonCreateRequest` | `ApiResponse<LabResultReasonResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Mengubah nama, keterangan, urutan. **Kode tidak dapat diubah** | `LabResultCorrectionReason : Update` | `LabResultReasonUpdateRequest` | `ApiResponse<LabResultReasonResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id}/status` | Mengaktifkan atau menonaktifkan | `LabResultCorrectionReason : Update` | `LabResultReasonStatusRequest` | `ApiResponse<LabResultReasonResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}/system-flags` | Menyetel `requiresNote` | `LabResultCorrectionReason : SystemFlag` | `LabResultReasonSystemFlagsRequest` | `ApiResponse<LabResultReasonResponse>` | **Rencana (belum tersedia)** |

#### `[Tags("Health Services / Laboratory Management / Lab Four Eyes Exception Reason")]`

Base URL: `api/v1/health-services/laboratory-management/lab-four-eyes-exception-reasons`
Contract version: `LAB-API-v1` `r34` — status `approved` 2026-09-25

Sembilan endpoint **berbentuk sama persis** dengan tabel di atas, dengan resource
`LabFourEyesExceptionReason` pada setiap hak akses. `GET /options` dipakai layar Validasi dan Rilis
ketika pelaku merangkap peran.

**Nol endpoint hapus** pada kedua data induk — alasan yang pernah dipakai tidak boleh hilang dari
riwayat; dinonaktifkan, bukan dihapus. Pola permukaan mengikuti `LabOrganism` (`r31` bagian 26),
ditambah `system-flags` dari `LabRejectionReason`.

**Bentuk `LabResultReasonCreateRequest`:** `reasonCode` (string, wajib, maks. 32, huruf besar,
angka, dan tanda hubung), `reasonName` (string, wajib, maks. 200), `description` (string, maks.
256), `sortOrder` (int, bawaan 0). `requiresNote` **tidak** diterima di sini — hanya lewat
`system-flags`.

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `409` | Kode alasan sudah dipakai baris yang belum dihapus (`VAL-140`) | *"Kode alasan ini sudah dipakai."* |
| `422` | Kode atau nama kosong atau terlalu panjang; format kode tidak sah (`VAL-141`); mengubah kode (`VAL-142`) | Pesan per aturan |

### 29.7 Akibat rilis di luar Laboratorium

Rilis menambah **satu** baris `MrcClinicalDocumentIntegrity` berjenis `LaboratoryResult`, tertanda
tangan dan terkunci — `LAB-INT-v1` `r4` `INT-08`. Isi hasil **tidak** disalin ke rekam medis
(`LAB-DEC-017`). Rilis **tidak** mengirim pemberitahuan dan **tidak** menerbitkan fakta tagihan.

### 29.8 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Endpoint dan ruas baru | Aditif | Nol |
| `isReleased` bernilai sebenarnya untuk Patologi Klinik | Perilaku berubah pada ruas yang sudah ada | Nol konsumen membacanya sebagai "selalu salah"; ruas itu justru dibuat untuk hari ini |
| Reopen ditolak sesudah validasi | Aturan baru | Nol — validasi belum pernah ada |
| Batal pemeriksaan ditolak sesudah rilis (`VAL-143`) | Aturan baru pada endpoint yang sudah ada | Nol hari ini — rilis belum pernah ada. **Arah sementara**: `DEC-LAB-019` dapat mengubahnya |
| `GET /pending` dan `GET /cito-overdue` mengeluarkan pemeriksaan yang sudah dirilis | Perilaku berubah | Layar Daftar Kerja. Tidak ada yang hilang: pemeriksaan yang dirilis memang sudah selesai dikerjakan |

### 29.9 Traceability

| Yang dikontrakkan | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Validasi | `LAB-DEC-135`, `LAB-DEC-150` | `INV-41`, `INV-45`, `INV-46` | `AC-196`, `AC-229`, `AC-238`, `AC-239` |
| Rilis | `LAB-INH-007`, `LAB-DEC-120` | `INV-43`, `INV-44`, `INV-50` | `AC-217` |
| Pengecualian empat mata | `LAB-DEC-003` | `INV-42`, `INV-43`, `LAB-DC-058` | `AC-01`, `AC-02` |
| *Kembalikan ke analis* | `LAB-DEC-138` | `INV-47` | `AC-205`..`AC-207` |
| Reopen sesudah validasi | `LAB-DEC-135` butir 3 | `INV-48` | `AC-197` |
| Sebab penolakan terbaca | `LAB-DEC-148` | `LAB-DC-055` | `AC-230`, `AC-233` |
| Antrean validasi | `LAB-DEC-135` butir 2 | A5.2 | `AC-196` |
| `resultProgress` | `LAB-DEC-008`, `LAB-DEC-135` | A5.7 | `AC-198`, `AC-199` |
| Dua data induk alasan | `LAB-DEC-082`, `LAB-DEC-138`, `LAB-DEC-003` | `LAB-DC-054`, `LAB-DC-058` | `AC-205` |

## 30. Amandemen `r35` — Validasi dan rilis hasil Mikrobiologi (`S4d-1`), 2026-09-25

> ### ✅ STATUS: `approved` — 2026-09-25
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-25, apa adanya: *"Setujui keempat kontrak beserta lima butir di atas, termasuk perubahan bunyi VAL-126, lalu jalankan /plan-module-delivery untuk MVP-10a sampai MVP-10c. Gelombang ini baru bisa dikerjakan setelah MVP-9b selesai."* **Kelima butir `02-backend-architecture.md` 21.10 termasuk yang disetujui**, dalam bunyi kolom *Usulan rancangan* — butir 5 (bunyi baru `VAL-126`) **kata per kata** |
> | `input_revision` | decisions rev 76; `LAB-RCG-001-r9` bagian 0D; `LAB-DA-001` rev 9 bagian A6; `02-backend-architecture.md` rev 11 bagian 21 |
> | Keputusan | `LAB-DEC-085`, `LAB-DEC-097`, `LAB-DEC-106`, `LAB-DEC-114`, `LAB-DEC-120`, `LAB-DEC-152`, `LAB-DEC-153` — ditambah seluruh yang mengikat `r34` |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk desain saja |
> | Dibangun di atas | `r34` bagian 29 (**approved**, belum dibangun) |
> | Sifat | **Aditif**, dengan **satu aturan approved yang diubah bunyinya**: `VAL-126` (30.6) |
> | Migration | **Nol** |
> | Permission | **Nol string baru.** `LAB-PERM-v1` revision 11 berlaku **apa adanya**: aksi `Validate`, `Release`, dan `Return` tidak berdimensi disiplin, sebab pembagian per disiplin ditegakkan lapis orang lewat kode kewenangan |
> | Yang wajib disetujui tersendiri | Lima butir `02-backend-architecture.md` 21.10 |

### 30.1 Kenapa amandemen ini ada

`r34` merancang validasi dan rilis **Patologi Klinik saja**, dan `VAL-126` menolak Mikrobiologi
dengan pesan *"belum tersedia"*. Sesudah `LAB-DEC-152` menetapkan pemegang validasi
Mikrobiologi, gerbang `r9` menaikkan `S4d-1` — hasil Mikrobiologi yang bukan `Sementara` — ke
desain. Amandemen ini membuka ketiga tindakan `r34` bagi Mikrobiologi dan menambah satu penjaga.

### 30.2 `[Tags("Health Services / Laboratory Management / Lab Examination")]`

Base URL: `api/v1/health-services/laboratory-management/lab-examinations`
Contract version: `LAB-API-v1` `r35` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/result/validate` | Tetap — kini **menerima Mikrobiologi**; hasil `Sementara` ditolak | `LabExaminationResult : Validate` | `LabResultSignOffRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — lahir `r34` |
| `POST` | `/{id}/result/release` | Tetap — kini **menerima Mikrobiologi**; satu dokumen rekam medis per pemeriksaan | `LabExaminationResult : Release` | `LabResultSignOffRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — lahir `r34` |
| `POST` | `/{id}/result/return` | Tetap — kini **menerima Mikrobiologi** | `LabExaminationResult : Return` | `LabResultReturnRequest` | `ApiResponse<LabExaminationCompletionResponse>` | **Rencana (belum tersedia)** — lahir `r34` |
| `GET` | `/{id}/result/microbiology` | Membaca hasil Mikrobiologi — **ruas pengesah kini terisi** (30.3) | `LabExamination : Read` | - | `ApiResponse<LabMicrobiologyResultResponse>` | Sudah ada — **diperbarui** |

**Kode status tambahan:**

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `422` | Hasil Mikrobiologi berkualifikasi `Sementara` (`VAL-144`) | *"Hasil Mikrobiologi sementara belum dapat divalidasi maupun dirilis. Buka kembali dan ubah kualifikasinya bila hasil sudah definitif."* |
| `422` | Pemeriksaan Patologi Anatomi (`VAL-126` bunyi baru) | *"Validasi dan rilis hasil Patologi Anatomi belum tersedia."* |
| `403` | Pemegang kode Patologi Klinik memvalidasi Mikrobiologi | Pesan `VAL-128` 14.2 dengan kata **Mikrobiologi** — *"Anda belum ditunjuk sebagai pemegang kewenangan validasi Mikrobiologi."* (`AC-241`) |

Kode status lain `r34` 29.2 berlaku apa adanya.

### 30.3 `LabMicrobiologyResultResponse` — ruas yang berubah dan bertambah

| Ruas | Tipe | Boleh kosong | Sebelumnya | Sekarang |
|---|---|:---:|---|---|
| `authorizingOfficerName` | string | Ya | **Selalu `null`** (`LAB-DEC-120`) | Nama **perilis** — baris *Petugas Otorisasi*. Kosong sampai dirilis |
| `validatedByName` | string | Ya | **Selalu `null`** | Nama **pemvalidasi** — baris *Validasi oleh*. Kosong sampai divalidasi |
| `isReleased` | bool | Tidak | **Selalu `false`** | `releasedAt` terisi |
| `resultStatus`, `validatedAt`, `validatedByUserId`, `validatedByPositionName`, `validationExceptionMarker`, `releasedAt`, `releasedByUserId`, `releasedByPositionName`, `releaseExceptionMarker`, `resultEnteredByUserId` | — | — | Tidak ada | **Baru** — bentuk dan arti sama dengan `r34` 29.3 |

**Tetap dilarang:** mengisi `authorizingOfficerName` atau `validatedByName` dari pencetak atau
penulis hasil (`LAB-DEC-120`). Ruas yang tidak punya pengesah **dibiarkan kosong**.

### 30.4 `[Tags("Health Services / Laboratory Management / Lab Worklist")]`

Base URL: `api/v1/health-services/laboratory-management/lab-worklists`
Contract version: `LAB-API-v1` `r35` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/validation-queue` | Tetap — kini **dua disiplin** | `LabWorklist : Read` | `LabValidationQueueQuery` | `ApiResponse<PagedResult<LabValidationQueueItemResponse>>` | **Rencana (belum tersedia)** — lahir `r34` |

| Perubahan | `r34` | **`r35`** |
|---|---|---|
| Ruas `discipline` | Diabaikan; selalu Patologi Klinik | **Dibaca:** `ClinicalPathology`, `Microbiology`, atau kosong = **keduanya**. `AnatomicalPathology` atau nilai lain → `422` `VAL-145` |
| Hasil `Sementara` | — | **Tidak masuk** antrean tahap mana pun |
| Item | — | Bertambah `discipline` (string) dan `resultQualifier` (string, boleh kosong) |

### 30.5 Ruas `resultProgress` — Mikrobiologi

| Endpoint | Perubahan |
|---|---|
| `GET /lab-monitoring/microbiology` | Setiap item bertambah `resultProgress` — arti sama dengan `r34` 29.5 |
| `GET /lab-orders/{id}` | `resultProgress` kini terisi juga bagi order Mikrobiologi |

Pemeriksaan `Sementara` **menahan** label *Selesai* — hasilnya memang belum akhir.

### 30.6 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| **`VAL-126` berubah bunyi** — dari menolak *"Mikrobiologi serta Patologi Anatomi"* menjadi menolak **Patologi Anatomi saja** | **Mengubah aturan approved `r12`** | Nol konsumen — validasi belum dibangun |
| Tiga tindakan menerima Mikrobiologi | Perilaku berubah | Nol konsumen |
| Ruas pengesah Mikrobiologi terisi; `isReleased` bernilai sebenarnya | Perilaku berubah pada ruas yang sudah ada | Layar hasil Mikrobiologi — ruas itu **dibuat untuk hari ini**; nol konsumen yang mengandalkannya selalu kosong |
| `discipline` pada antrean dibaca | Perilaku berubah | Nol konsumen — antrean belum dibangun |
| Ruas baru | Aditif | Nol |

### 30.7 Traceability

| Yang dikontrakkan | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Tiga tindakan bagi Mikrobiologi | `LAB-DEC-097`, `LAB-DEC-152`, `LAB-DEC-153` | A6 | `AC-241` |
| Penolakan hasil `Sementara` | `LAB-DEC-114`; `DEC-LAB-020` terbuka | `INV-52` | Baris `VAL-144` matriks uji |
| Ruas pengesah Mikrobiologi | `LAB-DEC-120` | A6.10 | `AC-183` sebelum rilis; baris 30.3 matriks uji sesudahnya |
| Antrean dua disiplin | `LAB-DEC-135` butir 2 | A5.2 | `AC-196` |
| Label order Mikrobiologi | `LAB-DEC-135` | A6.7 | `AC-199` |

## 31. Amandemen `r36` — Penjaga penyelesaian order (`LAB-DEC-154`), 2026-09-25

> ### ✅ STATUS: `approved` — 2026-09-25
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-25 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-25, apa adanya: *"Setujui r36, r14, r7 beserta empat butir 22.7, lalu rencanakan BE-LAB-81"*. **Keempat butir `02-backend-architecture.md` 22.7 termasuk yang disetujui**, dalam bunyi kolom *Usulan rancangan*: pesan *"…yang belum dirilis"* **kata per kata**, `code`/`details` di dalam `errors`, order tanpa pemeriksaan tidak batal **diterima**, order bukan `InProcess` → `409` |
> | `input_revision` | decisions rev 77; bukti `LAB-EVD-011`; `02-backend-architecture.md` rev 12 bagian 22 |
> | Keputusan | `LAB-DEC-154` (menutup `LAB-CONFLICT-014`), `LAB-DEC-156`; arti *Selesai* dari `LAB-DEC-135` dan `AC-199` |
> | Dibangun di atas | `r34` bagian 29 (**approved**, belum dibangun): `ReleasedAt` dan turunan `resultStatus` |
> | Sifat | **Mengubah perilaku endpoint yang sudah tersedia.** Pemanggil yang mengandalkan penyelesaian tanpa syarat akan ditolak — **nol pemanggil hari ini**; frontend tidak memanggil endpoint ini |
> | Migration | **Nol** |
> | Permission | **Nol string baru** — tetap `LabOrder : Process` |
> | Yang wajib disetujui tersendiri | Empat butir `02-backend-architecture.md` 22.7 — termasuk **bunyi pesan yang disesuaikan** dari tangkapan dan perubahan `400` → `409` |

### 31.1 Kenapa amandemen ini ada

Hari ini `PUT /{id}/complete` memindahkan order `InProcess` → `Completed` **tanpa memeriksa hasil**,
dan layar menampilkan status itu sebagai *Selesai*. Sesudah `S4`, label hasil order juga berbunyi
*Selesai* — tetapi dengan arti *seluruh pemeriksaan tidak batal sudah dirilis* (`AC-199`). Dua
*Selesai* dengan dua arti adalah `LAB-CONFLICT-014`. Pemilik modul memutuskan status order hanya
boleh menjadi *Selesai* sesudah syarat hasilnya terpenuhi (`LAB-DEC-154`).

### 31.2 `[Tags("Health Services / Laboratory Management / Lab Order")]`

Base URL: `api/v1/health-services/laboratory-management/lab-orders`
Contract version: `LAB-API-v1` `r36` — status `approved` 2026-09-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `PUT` | `/{id}/complete` | Menandai pesanan selesai — **kini hanya bila seluruh pemeriksaan yang tidak batal sudah dirilis** | `LabOrder : Process` | - | `ApiResponse<LabOrderDetailResponse>` | Sudah ada — **penjaganya Rencana (belum tersedia)** |

**Kode status:**

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `200` | Seluruh pemeriksaan tidak batal sudah dirilis, atau order tidak punya pemeriksaan tidak batal | *"Order laboratorium selesai dikerjakan."* |
| `404` | Order tidak ada | *"Pesanan laboratorium tidak ditemukan."* |
| `409` | Order bukan `InProcess` — **berubah dari `400`**, menyelaraskan dengan `LAB-STATE-v1` bagian 1 | Pesan hari ini **dipertahankan**: *"Pesanan berstatus {status} tidak dapat dipindahkan ke Completed."* — hanya kode statusnya yang berubah |
| `409` | Masih ada pemeriksaan tidak batal yang belum dirilis (`VAL-146`) | *"Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis."* — beserta rincian 31.3 |
| `409` | Order diubah orang lain bersamaan | Pesan bentrokan versi yang sudah berlaku |

### 31.3 Rincian penolakan `VAL-146`

`message` berada di tingkat atas `ApiResponse`; kode dan rincian berada di `errors` — pola Farmasi
`DrugReturnController.cs:153`.

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis.",
  "data": null,
  "errors": {
    "code": "LAB_ORDER_COMPLETION_BLOCKED",
    "details": [
      { "examinationId": "3f6c…", "procedureName": "Hemoglobin", "resultStatus": "Validated", "status": "Tervalidasi" },
      { "examinationId": "9a21…", "procedureName": "Kalium", "resultStatus": "Final", "status": "Menunggu Validasi" }
    ]
  }
}
```

| Ruas | Tipe | Boleh kosong | Isi |
|---|---|:---:|---|
| `errors.code` | string | Tidak | Selalu `LAB_ORDER_COMPLETION_BLOCKED` |
| `errors.details[]` | array | Tidak | **Setiap** pemeriksaan tidak batal yang belum dirilis — bukan hanya yang pertama |
| `details[].examinationId` | Guid | Tidak | Id pemeriksaan |
| `details[].procedureName` | string | Tidak | Nama pemeriksaan dari snapshot katalog |
| `details[].resultStatus` | string | Tidak | `NotEntered`, `Draft`, `Final`, atau `Validated` — tidak pernah `Released` |
| `details[].status` | string | Tidak | Label `LAB-DEC-156`: *Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi* |

Keadaan pemeriksaan Patologi Anatomi diturunkan dari laporan PA ordernya (`LAB-DEC-085`). Hasil
Mikrobiologi `Sementara` berlabel *Menunggu Validasi*.

### 31.4 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Penyelesaian ditolak selama ada pemeriksaan tidak batal belum dirilis | **Perilaku berubah** pada endpoint yang sudah tersedia | **Nol** — frontend tidak memanggil endpoint ini (`0bcd15724`) |
| Order Patologi Anatomi dan Mikrobiologi tidak dapat diselesaikan sampai jalur validasinya berdiri | Perilaku berubah, **disengaja** (`LAB-DEC-154` butir 5) | Nol |
| Order bukan `InProcess`: `400` → `409` | Kode status berubah | Nol |
| `errors.code` dan `errors.details` | Aditif pada respons galat | Nol |

### 31.5 Traceability

| Yang dikontrakkan | Keputusan | AC |
|---|---|---|
| Penjaga penyelesaian order | `LAB-DEC-154` | `AC-243`, `AC-244` |
| Pemeriksaan tanpa jalur validasi menahan order | `LAB-DEC-154` butir 5 | `AC-245` |
| Label pada rincian | `LAB-DEC-156` | `AC-247` bagian backend |
| `409` bagi order bukan `InProcess` | `LAB-STATE-v1` bagian 1 | Baris matriks uji |

## 32. Amandemen `r37` — Tiga laporan operasional (`S16a`), 2026-09-25

> ### ✅ STATUS: `approved` — 2026-09-28
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-09-28 |
> | Dasar persetujuan | Instruksi pemilik modul pada sesi 2026-09-28, apa adanya: *"saya setujui semuanya yaa sebagai pemilik modul lab atas nama yoga aji pratama"* — diberikan sesudah ketiga kontrak dan kedelapan butir 23.10 disajikan satu per satu. **Kedelapan butir `02-backend-architecture.md` 23.10 termasuk yang disetujui**, dalam bunyi kolom *Usulan rancangan*: CSV UTF-8 BOM berpemisah titik koma, `Export` terpisah dari `Read`, 366 hari, rincian per jenis pemeriksaan, batas cito saat laporan dibuka, tiga usulan arsitektur, unduhan dicatat, butir menu tersendiri |
> | `input_revision` | decisions rev 81; `LAB-RCG-001-r11` bagian 0F; `LAB-DA-001` rev 10 bagian A7; `02-backend-architecture.md` rev 13 bagian 23 |
> | Keputusan | `LAB-DEC-155`, `LAB-DEC-159`, `LAB-DEC-160`, `LAB-DEC-071` |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` |
> | Dibangun di atas | `r34` bagian 29 (**approved**, belum dibangun) — `ReleasedAt` dan penjaga disiplin `VAL-126` |
> | Sifat | **Aditif** — satu grup endpoint baru; nol endpoint lama berubah |
> | Migration | **Satu index**, `AddLabSpecimenDecidedAtIndex`; nol kolom |
> | Permission | Satu resource baru `LabOperationalReport` — `LAB-PERM-v1` revision 12 |
> | Yang wajib disetujui tersendiri | Delapan butir `02-backend-architecture.md` 23.10 — butir 8 (letak menu) keputusan tampilan |

### 32.1 Kenapa amandemen ini ada

Kepala instalasi dan manajemen belum punya satu pun angka ringkas tentang **berapa banyak** hasil yang
keluar, **seberapa sering** sampel ditolak, dan **seberapa cepat** hasil sampai ke dokter. Pemilik modul
memutuskan tiga laporan pertama beserta definisinya (`LAB-DEC-159`) dan pembacanya (`LAB-DEC-160`).

### 32.2 `[Tags("Health Services / Laboratory Management / Lab Operational Report")]`

Base URL: `api/v1/health-services/laboratory-management/lab-operational-reports`
Contract version: `LAB-API-v1` `r37` — status `approved` 2026-09-28

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan penyaring — periode dan disiplin | `LabOperationalReport : Read` | - | `ApiResponse<LabOperationalReportFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/examination-count` | Jumlah pemeriksaan yang **dirilis** pada periode itu, per disiplin dan per jenis pemeriksaan | `LabOperationalReport : Read` | `LabOperationalReportQuery` | `ApiResponse<LabExaminationCountReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/specimen-rejection` | Angka penolakan wadah per disiplin, beserta rincian per alasan | `LabOperationalReport : Read` | `LabOperationalReportQuery` | `ApiResponse<LabSpecimenRejectionReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/turnaround-time` | Waktu penyelesaian dari wadah layak sampai hasil dirilis, per disiplin dan kesegeraan | `LabOperationalReport : Read` | `LabOperationalReportQuery` | `ApiResponse<LabTurnaroundTimeReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/examination-count/export` | Mengunduh laporan jumlah pemeriksaan sebagai CSV | `LabOperationalReport : Export` | `LabOperationalReportQuery` | Berkas `text/csv` | **Rencana (belum tersedia)** |
| `GET` | `/specimen-rejection/export` | Mengunduh laporan penolakan sebagai CSV | `LabOperationalReport : Export` | `LabOperationalReportQuery` | Berkas `text/csv` | **Rencana (belum tersedia)** |
| `GET` | `/turnaround-time/export` | Mengunduh laporan waktu penyelesaian sebagai CSV | `LabOperationalReport : Export` | `LabOperationalReportQuery` | Berkas `text/csv` | **Rencana (belum tersedia)** |

**Kode status:**

| Kode | Kapan | Yang dibaca pengguna |
|---|---|---|
| `200` | Laporan terbentuk — termasuk periode tanpa data | Angka, atau baris kosong beralasan |
| `400` | Periode tidak diisi (`VAL-147`); tanggal awal sesudah tanggal akhir (`VAL-148`); disiplin tidak dikenal | *"Periode laporan wajib diisi."* / *"Tanggal awal tidak boleh melewati tanggal akhir."* |
| `403` | Pengguna tidak memegang izin laporan, atau memegang `Read` tanpa `Export` saat mengunduh | Pesan izin yang berlaku di platform |
| `422` | Periode lebih dari 366 hari (`VAL-149`) | *"Periode laporan paling panjang 366 hari. Persempit rentang tanggalnya."* |

### 32.3 Bentuk permintaan dan respons

**`LabOperationalReportQuery`**

| Ruas | Tipe | Wajib | Isi |
|---|---|:---:|---|
| `startDate` | tanggal `YYYY-MM-DD` | Ya | Tanggal operasional **WIB**, inklusif |
| `endDate` | tanggal `YYYY-MM-DD` | Ya | Tanggal operasional **WIB**, inklusif |
| `discipline` | `ClinicalPathology` / `AnatomicalPathology` / `Microbiology` | Tidak | Kosong = seluruh disiplin |

**Contoh respons `/turnaround-time`** — data samaran:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Laporan waktu penyelesaian berhasil dibentuk.",
  "data": {
    "period": { "startDate": "2026-09-01", "endDate": "2026-09-30", "generatedAt": "2026-10-01T02:15:00Z" },
    "rows": [
      { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "urgency": "Cito",
        "isCountable": true, "notCountableReason": null, "releasedCount": 412,
        "averageMinutes": 48.6, "overdueCount": 19, "withoutLimitCount": 3 },
      { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "urgency": "Routine",
        "isCountable": true, "notCountableReason": null, "releasedCount": 3905,
        "averageMinutes": 131.2, "overdueCount": null, "withoutLimitCount": null },
      { "discipline": "AnatomicalPathology", "disciplineName": "Patologi Anatomi", "urgency": "Routine",
        "isCountable": false, "notCountableReason": "Rilis hasil Patologi Anatomi belum tersedia.",
        "releasedCount": null, "averageMinutes": null, "overdueCount": null, "withoutLimitCount": null }
    ]
  },
  "errors": null
}
```

| Ruas | Arti |
|---|---|
| `isCountable` | `false` bila disiplin itu **belum punya jalur rilis** — angkanya kosong, **bukan 0** |
| `averageMinutes` | Rata-rata selang *wadah layak → hasil dirilis*, satu desimal; kosong bila `releasedCount` 0 |
| `overdueCount` | Pemeriksaan **cito** yang selangnya melebihi batas cito — batas yang **sama** dengan daftar pantau keterlambatan |
| `withoutLimitCount` | Pemeriksaan cito yang batas waktunya belum diatur, sehingga tidak dapat dinilai terlambat |
| `rejectionRatePercent` | Wadah tidak layak ÷ wadah yang diputuskan × 100, satu desimal; kosong bila nol wadah diputuskan |
| `procedures[]` | Rincian jumlah per jenis pemeriksaan, memakai nama yang tersimpan saat dipesan |

**Berkas CSV** — UTF-8 dengan BOM, pemisah **titik koma**, desimal **koma**, baris pertama periode
laporan, judul kolom Bahasa Indonesia. Contoh isi `/specimen-rejection/export`:

```text
Periode;1 September 2026 - 30 September 2026
Disiplin;Wadah diputuskan;Wadah ditolak;Angka penolakan (%)
Patologi Klinik;400;12;3,0
```

### 32.4 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Grup endpoint baru | Aditif | Nol |
| Index `LabSpecimen.DecidedAt` | Aditif | Nol |
| Batas cito dan disiplin yang dapat dirilis dipindah ke tempat bersama | Nol perubahan perilaku | Daftar pantau cito dan validasi — harus terbukti tidak berubah |

### 32.5 Traceability

| Yang dikontrakkan | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Jumlah pemeriksaan | `LAB-DEC-159` butir 2 | `INV-55` | `AC-250` |
| Penolakan wadah | `LAB-DEC-159` butir 3 | `INV-56` | `AC-251` |
| Waktu penyelesaian | `LAB-DEC-159` butir 4; `AC-17` | `INV-57` | `AC-252` |
| Izin tersendiri | `LAB-DEC-160` | A7.8 | `AC-253` |

## 33. Amandemen `r38` — Identitas pasien pada rincian order, 2026-10-01

| Field | Nilai |
|---|---|
| Status | **`approved`** 2026-10-01 — Yoga Aji Pratama, pemilik modul |
| Keputusan | `LAB-DEC-166` |
| Alasan | Halaman Hasil Patologi Klinik per order (`03-frontend-architecture.md` amandemen 2026-09-24) wajib menampilkan *Informasi pasien* dengan "sumber sama dengan halaman Mikrobiologi" — rincian order. Rincian order tidak membawa satu pun ruas pasien, sehingga hasil diisi tanpa identitas pasien di layar |
| Sifat | **Aditif** — nol ruas berubah arti, nol ruas dihapus, nol endpoint baru |
| Task | `BE-LAB-87` (backend), `FE-LAB-36` (layar) |

### 33.1 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Order")]` — base URL
`api/v1/health-services/laboratory-management/lab-orders`.

| Method | Path | Kegunaan | Hak akses | Response | Status |
|---|---|---|---|---|---|
| `GET` | `/{id}` | Rincian order — kini beserta identitas pasien | `LabOrder : Read` — **tidak berubah** | `ApiResponse<LabOrderDetailResponse>` — **ruas bertambah**, 33.2 | Sudah ada — **diperbarui** |

### 33.2 Ruas yang bertambah pada `LabOrderDetailResponse`

| Ruas | Tipe | Boleh kosong | Arti |
|---|---|:---:|---|
| `patientId` | Guid | Ya | Pasien kunjungan order |
| `patientName` | string | Ya | Nama pasien |
| `medicalRecordNumber` | string | Ya | No. rekam medis |
| `gender` | string | Ya | Nama enum, `Male` atau `Female` — sama dengan daftar pantau |
| `birthDate` | DateTime | Ya | Tanggal lahir; **umur dihitung layar** pada tanggal hari ini, supaya tidak usang |
| `encounterNumber` | string | Ya | No. kunjungan |
| `encounterType` | string | Ya | Nama enum tipe kunjungan (`Outpatient`, `Emergency`, `Inpatient`, `MedicalCheckup`, `Telemedicine`) |
| `serviceUnitName` | string | Ya | Nama unit layanan kunjungan |

**Satu pasien terbaca sama di semua layar.** Ruas dibaca lewat jalur yang sama dengan daftar pantau
(`MstPatient` lewat `Encounter.PatientId`), sehingga nama dan No. RM pada rincian order identik dengan
daftar pantau.

**Hanya `GET /{id}`.** Respons tindakan tulis yang memakai bentuk yang sama — pembuatan dan pemecahan
order — mengirim kedelapan ruas ini **kosong**; pemanggilnya sudah memegang identitas pasien.

**Contoh** — order `LAB-RSMMC-000001`:

| Ruas | Nilai |
|---|---|
| `patientName` | `AGNES YULIANI RAJA GUK GUK` |
| `medicalRecordNumber` | `00-00-00-13` |
| `gender` | `Female` → tampil *Perempuan* |
| `birthDate` | `2000-07-13T00:00:00` → tampil *26 tahun* pada 1 Oktober 2026 |
| `encounterType` | `Outpatient` → tampil *Rawat Jalan* |
| `serviceUnitName` | `Laboratorium Klinik` |

### 33.3 Privasi dan dampak

| Hal | Isi |
|---|---|
| Privasi | Identitas yang sama sudah dibuka daftar pantau kepada pemegang `LabMonitoring : Read`; rincian order kini membukanya kepada pemegang `LabOrder : Read` — keduanya petugas laboratorium. Nol nilai hasil ikut |
| Konsumen lama | Nol dampak — ruas baru diabaikan pembaca lama. Laporan Patologi Anatomi yang **sudah** membaca `patientName`/`medicalRecordNumber` dari rincian order kini terisi (sebelumnya "-") |
| Kinerja | Lima sub-query satu baris per pembacaan rincian — pola daftar pantau |

## 34. Amandemen `r39` — Spesifik Specimen pada respons specimen, 2026-10-06

| Field | Nilai |
|---|---|
| Status | **`approved`** 2026-10-06 — Yoga Aji Pratama, pemilik modul |
| Keputusan | `LAB-DEC-167` |
| Permintaan | [`LAB-REQ-015`](../approval-requests/2026-10-06-permintaan-spesifik-specimen-pada-respons-specimen.md) — pilihan A pada ketiga butir |
| Alasan | Formulir koreksi Informasi Specimen (`FE-LAB-32`) tidak dapat menampilkan Spesifik Specimen yang tercatat, padahal `detailTypeIds` pada koreksi **menggantikan seluruh** pilihan (21.4). Mencentang satu kotak menghapus pilihan lain tanpa peringatan |
| Sifat | **Aditif** pada respons; **satu perubahan perilaku** pada penggantian (34.3); nol endpoint baru, nol migration, nol izin baru |
| Task | `BE-LAB-88` (backend), sisa `FE-LAB-32` (layar) |

### 34.1 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Specimen")]` — base URL
`api/v1/health-services/laboratory-management/lab-specimens`.

| Method | Path | Perubahan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId}` | Setiap wadah membawa `specimenDetails` (34.2) | `LabSpecimen : Read` — tidak berubah | **Tersedia** — `BE-LAB-88` ✅ 2026-10-06 |
| `PATCH` | `/{id}/correction` | Penggantian `detailTypeIds` berdasar selisih (34.3) | `LabSpecimen : Update` — tidak berubah | **Tersedia** — `BE-LAB-88` ✅ 2026-10-06 |

**Koreksi dokumen 21.4.** Respons `PATCH /{id}/correction` adalah `ApiResponse<object>` berisi pesan
jumlah ruas tercatat — *"Informasi Specimen berhasil dikoreksi; 3 ruas tercatat."* — sebagaimana source
sejak `BE-LAB-57`, **bukan** `ApiResponse<LabSpecimenResponse>` seperti tertulis di 21.4. Bentuk itu
dipertahankan: layar memuat ulang `/by-order/{labOrderId}` sesudah koreksi berhasil.

### 34.2 Ruas yang bertambah pada `LabSpecimenResponse`

| Ruas | Tipe | Boleh kosong | Arti |
|---|---|:---:|---|
| `specimenDetails` | `LabSpecimenDetailItem[]` | Ya | Spesifik Specimen yang tercatat, urut nama. **`null` = tidak dimuat** — respons tindakan siklus hidup (`collect`, `receive`, `accept`, …) dan daftar berhalaman `GET /`. **`[]` = nol rincian** |

**`LabSpecimenDetailItem`**

| Ruas | Tipe | Arti |
|---|---|---|
| `labSpecimenDetailTypeId` | `Guid` | Data induk yang dipilih |
| `detailName` | `string` | **Nama snapshot** saat dipilih (`LabSpecimenDetail.DetailNameSnapshot`) — bukan nama data induk hari ini |
| `isActive` | `bool` | Keadaan data induknya **hari ini**; `false` berarti kepala instalasi sudah menonaktifkannya |

### 34.3 Penggantian berdasar selisih

Bila `detailTypeIds` dikirim:

| Id yang dikirim | Perlakuan |
|---|---|
| **Sudah tercatat** pada wadah itu | **Dibiarkan** — baris, nama snapshot, dan keadaan nonaktifnya tidak disentuh |
| Tercatat tetapi **tidak dikirim** | Dihapus |
| **Baru** | Ditambahkan dengan snapshot nama saat ini; **wajib** menunjuk data induk aktif (`VAL-150`) |

`VAL-105` (rincian ganda) tetap. Jejak ruas (`LAB-DEC-112`) tetap **satu baris** berisi daftar nama
lama dan baru, dan **nol baris** bila himpunannya sama — `LabFieldChangeRecorder` melewati nilai yang
sama. Bila `detailTypeIds` tidak dikirim, Spesifik Specimen tidak disentuh (21.4).

### 34.4 Dampak

| Hal | Isi |
|---|---|
| Konsumen lama | Nol dampak — ruas baru diabaikan pembaca lama; layar pesanan yang memakai `/by-order` tidak berubah |
| Perilaku yang berubah | Koreksi yang mengirim ulang pilihan lama yang **kini nonaktif** sebelumnya ditolak seluruhnya; kini diterima. Nama snapshot rincian yang dikirim ulang tidak lagi ditulis ulang |
| Privasi | Nol — Spesifik Specimen bukan identitas pasien, dan hak baca tidak berubah |
| Kinerja | Satu sub-koleksi per wadah pada `/by-order`; satu pesanan biasanya satu–dua wadah |

## 35. Amandemen `r40` — Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1, 2026-10-07

| Field | Nilai |
|---|---|
| Status | **`approved`** 2026-10-07 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"saya setujui kelima butir di atas, lanjutkan"* atas `LAB-REQ-016` — kelima butir |
| Keputusan | `LAB-DEC-193`..`LAB-DEC-197` (BR-138), `LAB-DEC-199` |
| `input_revision` | decisions rev 88 (sha256 `e4f394bf…34da0d`); `02-backend-architecture.md` bagian 24 |
| Sifat | **Dua perubahan perilaku** dan **satu perubahan hak akses**; nol endpoint baru, nol ruas baru, nol migration |
| Dampak kompatibilitas | **Breaking bagi pemegang `LabOrder : Update`** yang memakai Konfirmasi — hari ini hanya jabatan *Dokter Umum*. Pemanggil frontend `confirm` hanya daftar pasien lab |

### 35.1 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Order")]` — base URL
`api/v1/health-services/laboratory-management/lab-orders`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/confirm` | Mengonfirmasi pesanan beserta dokter pemeriksa — **kini juga pada pesanan yang wadahnya sudah layak** | **`LabOrder : Confirm`** (sebelumnya `LabOrder : Update`) | `ConfirmLabOrderRequest` — tidak berubah | `LabOrderDetailResponse` — tidak berubah | **Tersedia** — `BE-LAB-90` ✅ 2026-10-07 (harness, penolakan HTTP, dan jalur `200` HTTP dengan akun analis) |
| `PUT` | `/{id}/start-process` | Memulai pemeriksaan — **kini hanya pada pesanan yang sudah dikonfirmasi** | `LabOrder : Process` — tidak berubah | — | `LabOrderDetailResponse` — tidak berubah | **Tersedia** — `BE-LAB-90` ✅ 2026-10-07 (harness, penolakan HTTP, dan jalur `200` HTTP dengan akun analis) |

### 35.2 Kode status

**`POST /{id}/confirm`**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Konfirmasi tersimpan. Pesanan *Diminta* menjadi *Dikonfirmasi*; pesanan *Diterima* **tetap *Diterima*** | Wadah sudah layak, analis mengonfirmasi → kolom Konfirmasi terisi, status tetap |
| `403` | Jabatan tidak memegang `LabOrder : Confirm` | Dokter Umum menekan Konfirmasi |
| `404` | Pesanan tidak ada | — |
| `409` | Sudah pernah dikonfirmasi (`VAL-70`), atau status bukan *Diminta*/*Diterima* (`VAL-71`) | Pesanan *Sedang Dikerjakan* |
| `422` | Dokter pemeriksa belum dipilih, tidak ada, atau tidak aktif (`VAL-72`, `VAL-73`) | — |

**`PUT /{id}/start-process`**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Pesanan *Sedang Dikerjakan* | — |
| `403` | Tanpa `LabOrder : Process` | — |
| `404` | Pesanan tidak ada | — |
| `409` | Status bukan *Diterima* — **sebelumnya `400`** (`LAB-STATE-v1` bagian 1) | *"Pesanan berstatus InProcess tidak dapat dipindahkan ke InProcess."* |
| `409` | **Baru** — belum dikonfirmasi (`VAL-151`) | *"Pesanan ini belum dikonfirmasi. Konfirmasi dan pilih dokter pemeriksa sebelum memproses."* |

### 35.3 Dampak

| Hal | Isi |
|---|---|
| Konsumen lama | Daftar pasien lab: Konfirmasi kini harus membaca izin baru dan menawarkan Konfirmasi pada *Diterima*; Proses harus redup sebelum konfirmasi (`FE` `MVP-12b`) |
| Pemegang izin | Lihat `LAB-PERM-v1` revision 13 bagian 15 |
| Data | Nol perubahan |
| Privasi | Nol |

### 35.4 Traceability `r40`

| Perubahan | Keputusan | AC |
|---|---|---|
| `confirm` pada `Accepted`, status tetap | `LAB-DEC-193`, `LAB-DEC-195` | `AC-283`, `AC-284` |
| `confirm` → `LabOrder : Confirm` | `LAB-DEC-197` | `AC-288` |
| `start-process` `VAL-151` | `LAB-DEC-194` | `AC-285` |
| `start-process` status salah `409` | `LAB-DEC-199` | `AC-276` |

## 36. Amandemen `r41` — Daftar dokter pemeriksa bagi pengonfirmasi dan jejak konfirmasi pada rincian pesanan, 2026-10-07

| Field | Nilai |
|---|---|
| Status | **`approved`** 2026-10-07 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"Setuju kelima butir"* atas `LAB-REQ-017` — kelima butir |
| Keputusan | `LAB-DEC-200`..`LAB-DEC-203` (BR-139), `LAB-FE-034` — `approved` 2026-10-07 |
| `input_revision` | decisions rev 89 (sha256 `27e83fac…77ea104`); `02-backend-architecture.md` bagian 25 |
| Sifat | **Satu endpoint baca baru** dan **satu perbaikan kesesuaian** `r13`; nol ruas request berubah, nol aksi izin baru, nol migration |
| Dampak kompatibilitas | **Aditif.** Ruas yang ditambahkan ke jawaban rincian pesanan sudah dijanjikan `r13`; konsumen yang mengabaikannya tidak terdampak |

### 36.1 Kenapa amandemen ini ada

Verifikasi `FE-LAB-50` dengan akun analis asli menemukan dua hal:

1. **Analis tidak dapat memilih dokter pemeriksa.** Dialog Konfirmasi memuat dokter dari
   `GET /v1/corporate/human-resource/master-data/doctors/options` milik SDM, yang dijaga kebijakan `KioskRead`
   (hanya SuperAdmin, Administrator, dan akun kios). Analis yang memegang `LabOrder : Confirm` mendapat `403`.
2. **Rincian pesanan tidak membawa jejak konfirmasi.** Jawaban `confirm` dan `GET /lab-orders/{id}` membalas
   `confirmedAt`, `confirmedByName`, `examinerDoctorName`, `confirmedByUserId`, dan `examinerDoctorId` kosong
   walaupun tersimpan — padahal `r13` bagian 8 menjanjikannya. Sejak Konfirmasi pada *Diterima* tidak mengubah
   status (`r40`), layar tidak dapat lagi menebak bahwa pesanan sudah dikonfirmasi dari statusnya.

### 36.2 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Order")]` — base URL
`api/v1/health-services/laboratory-management/lab-orders`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/examiner-doctor-options` | Daftar dokter aktif yang dapat dipilih sebagai dokter pemeriksa saat Konfirmasi; dapat dicari dan berhalaman | **`LabOrder : Confirm`** | Query `LabExaminerDoctorOptionQuery` | `ApiResponse<PagedResult<LabExaminerDoctorOptionResponse>>` | **Tersedia** — `BE-LAB-91` ⚠ 2026-10-07 (harness 47/47 + HTTP baca-saja 10/10; `403` runtime belum diamati) |
| `GET` | `/{id}` | Rincian pesanan — **kini membawa lima ruas jejak konfirmasi** | `LabOrder : Read` — tidak berubah | — | `LabOrderDetailResponse` — ruas terisi (36.4) | **Tersedia** — `BE-LAB-91` ⚠ 2026-10-07 (harness 47/47 + HTTP baca-saja 10/10; `403` runtime belum diamati) |
| `POST` | `/{id}/confirm` | Tidak berubah — jawabannya ikut membawa lima ruas | `LabOrder : Confirm` | `ConfirmLabOrderRequest` | `LabOrderDetailResponse` | **Tersedia** — `BE-LAB-91` ⚠ 2026-10-07 (harness 47/47 + HTTP baca-saja 10/10; `403` runtime belum diamati) |

Endpoint aksi lain yang menjawab rincian lewat jalur yang sama — `PUT /{id}/verify-instruction`,
`start-process`, `complete`, `hold`, `resume`, dan `cancel` (di dalam `LabOrderCancellationResult`) — ikut
membawa kelima ruas. `POST /` dan `POST /by-examinations` menyusun jawabannya dari pesanan yang baru dibuat;
pesanan baru belum pernah dikonfirmasi, sehingga kelima ruasnya kosong di sana dan **tidak** perlu diubah.

### 36.3 `GET /examiner-doctor-options`

**Request — `LabExaminerDoctorOptionQuery` (query string)**

| Parameter | Tipe | Wajib | Bawaan | Batas | Validasi | Contoh |
|---|---|:---:|---|---|---|---|
| `search` | `string` | Tidak | kosong | 100 karakter | Dipangkas; dicocokkan tanpa membedakan huruf besar/kecil pada nama, kode, dan spesialisasi | `adit` |
| `pageNumber` | `int` | Tidak | `1` | ≥ 1 | Nilai < 1 dibaca `1` | `1` |
| `pageSize` | `int` | Tidak | `25` | 1–50 | Di luar batas dijepit ke 1 atau 50 | `25` |

Parameter lain yang dikirim pemilih frontend umum (mis. `onlyActive`) **diabaikan**: daftar ini selalu hanya
memuat dokter aktif.

**Response — `LabExaminerDoctorOptionResponse` per butir**

| Ruas | Tipe | Boleh kosong | Isi | Sensitif |
|---|---|:---:|---|:---:|
| `id` | `guid` | Tidak | `MstDoctor.Id` — nilai yang dikirim sebagai `examinerDoctorId` saat Konfirmasi | Tidak |
| `doctorCode` | `string` | Tidak | `MstDoctor.DoctorCode` | Tidak |
| `fullName` | `string` | Tidak | `MstDoctor.FullName`, siap tampil | Tidak |
| `specialistName` | `string?` | Ya | `MstDoctor.SpecialistName` | Tidak |

**Aturan isi (`LAB-DEC-200`, `LAB-DEC-201`):**

1. Hanya dokter dengan `IsDelete = false` **dan** `IsActive = true` — syarat yang **sama persis** dengan `VAL-73`,
   sehingga setiap dokter di daftar lolos validasi Konfirmasi saat dipilih.
2. Tanpa penyaring dokter laboratorium, spesialisasi, disiplin, unit, maupun jadwal jaga.
3. Urut nama lalu kode.
4. **Tidak pernah** memuat nomor telepon, WhatsApp, surel, alamat, tanggal lahir, NIK, foto, maupun ruas
   pribadi lain dari `MstDoctor`.

**Contoh jawaban `200`:**

```json
{
  "statusCode": 200,
  "message": "Daftar dokter pemeriksa berhasil diambil.",
  "data": {
    "pageNumber": 1,
    "pageSize": 25,
    "totalData": 1,
    "totalPage": 1,
    "items": [
      {
        "id": "aaaa0000-0000-0000-0000-000000000101",
        "doctorCode": "DOK-0001",
        "fullName": "dr. Contoh Dokter, Sp.PK",
        "specialistName": "Patologi Klinik"
      }
    ]
  }
}
```

**Kode status**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Daftar terbaca; boleh kosong bila pencarian tidak cocok | Ketik "adit" → satu dokter |
| `401` | Belum masuk | — |
| `403` | Jabatan tidak memegang `LabOrder : Confirm` | Petugas pendaftaran membuka daftar |

### 36.4 Lima ruas jejak konfirmasi pada `LabOrderDetailResponse`

Bentuk ruas **tidak berubah** dari `r13` bagian 8 dan `r14` bagian 9; yang berubah hanya bahwa backend kini
mengisinya.

| Ruas | Tipe | Sumber | Kosong bila |
|---|---|---|---|
| `confirmedAt` | `datetime?` | `LabOrder.ConfirmedAt` | Belum pernah dikonfirmasi |
| `confirmedByUserId` | `guid?` | `LabOrder.ConfirmedByUserId` | Belum pernah dikonfirmasi |
| `confirmedByName` | `string?` | Nama tampil pengguna — jalur yang sama dengan `requestedByName` dan daftar pantau | Belum pernah dikonfirmasi |
| `examinerDoctorId` | `guid?` | `LabOrder.ExaminerDoctorId` | Belum pernah dikonfirmasi |
| `examinerDoctorName` | `string?` | `MstDoctor.FullName` | Belum pernah dikonfirmasi |

**Contoh.** Sesudah analis mengonfirmasi pesanan *Diterima*, jawaban `confirm` membawa
`"orderStatus": "Accepted"`, `"confirmedAt": "2026-10-07T05:44:58Z"`, `"confirmedByName": "Analis Contoh"`, dan
`"examinerDoctorName": "dr. Contoh Dokter, Sp.PK"`. Layar langsung menulis kolom Konfirmasi dan membuka Proses.

### 36.5 Dampak

| Hal | Isi |
|---|---|
| Konsumen lama | Dialog Konfirmasi di ketiga daftar pasien lab berpindah dari daftar dokter SDM ke 36.3 (`FE`). Reducer konfirmasi sudah menyalin kelima ruas dari jawaban — nol perubahan di sana |
| Pemegang izin | Tidak berubah — `LabOrder : Confirm` sudah ada (`LAB-PERM-v1` revision 13); lihat revision 14 bagian 16 untuk baris pemetaan endpoint |
| `LAB-STATE-v1`, `LAB-VAL-v1` | **Tidak berubah.** `VAL-72`/`VAL-73` tetap penjaga terakhir; daftar hanya memudahkan memilih |
| Data | Nol perubahan skema |
| Privasi | Daftar dokter sengaja tanpa data kontak dan pribadi (36.3 butir 4) |
| Urutan rilis | `LAB-DEC-202`: dideploy **serempak** dengan `r40` dalam gelombang `MVP-12` |

### 36.6 Traceability `r41`

| Perubahan | Keputusan | AC |
|---|---|---|
| `GET /examiner-doctor-options`, dokter aktif tanpa penyaring | `LAB-DEC-200`, `LAB-DEC-201` | `AC-289` |
| Dijaga `LabOrder : Confirm`, isi terbatas | `LAB-DEC-201` | `AC-290` |
| Lima ruas jejak konfirmasi pada rincian | `LAB-DEC-203` | `AC-292` |
| Rilis serempak | `LAB-DEC-202` | `AC-293` |

## 37. Amandemen `r42` — Alur Lab dari kiosk sampai hasil mengikuti FE v1, 2026-10-08

| Field | Nilai |
|---|---|
| Status | **`approved`** 2026-10-08 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"Setuju ketujuh butir"* atas `LAB-REQ-019` |
| Keputusan | `LAB-DEC-212`..`LAB-DEC-221` (BR-141) — `approved` 2026-10-07/08 |
| `input_revision` | decisions rev 91 (Amendment Pass putaran 26); `02-backend-architecture.md` bagian 26 |
| Sifat | **Dua endpoint baca baru**, **enam ruas respons baru**, satu ruas yang dijanjikan kini **diisi**, dan **dua penolakan baru** pada `start-process`. Nol ruas request berubah, nol migration |
| Dampak kompatibilitas | **Aditif untuk pembaca.** **Memperketat** `start-process`: pasien Tunai yang belum lunas kini ditolak `409` (sebelumnya diterima) |
| Catatan | **Implementasi mendahului kontrak** atas arahan pemilik modul (BE `6564e04d`). Kolom *Status* tabel menyebut keadaan kode, bukan persetujuan |

### 37.1 Kenapa amandemen ini ada

Pemilik modul memutuskan alur Lab V2 mengikuti FE v1: kiosk mendeteksi pesanan Lab pasien, ada daftar pasien
kiosk yang belum dipesan (OTC), Terima Sampling dijalankan dari daftar, dan Proses Pemeriksaan dikunci bagi pasien
Tunai yang belum lunas. Empat kebutuhan itu tidak terlayani kontrak `r41`: tidak ada bacaan pesanan untuk akun
kiosk, tidak ada daftar kunjungan kiosk tanpa pesanan, daftar pantau tidak membawa status bayar, dan layar tidak
dapat merencanakan wadah pesanan dokter karena prosedur terpesan tidak membawa penunjuknya.

### 37.2 Endpoint

`[Tags("Health Services / Laboratory Management / Lab Order")]` — base URL
`api/v1/health-services/laboratory-management/lab-orders`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/kiosk/pending-by-patient/{patientId}` | Pesanan Lab aktif satu pasien, per kunjungan — kiosk memutuskan *Konfirmasi Kehadiran* atau pendaftaran | Kebijakan **`KioskRead`** (bukan `AccessPermission`) | Path `patientId` (`guid`) | `ApiResponse<List<LabKioskPendingOrderGroupResponse>>` | **Tersedia** — `6564e04d`; cacat status 37.3 butir 2 |
| `GET` | `/{id}` | Rincian pesanan — `orderedProcedures` **kini diisi** dan membawa `procedureId` | `LabOrder : Read` — tidak berubah | — | `LabOrderDetailResponse` (37.6) | **Tersedia** — `6564e04d` |
| `PUT` | `/{id}/start-process` | Mulai dikerjakan — **kini menolak pasien Tunai yang belum lunas** | `LabOrder : Process` — tidak berubah | — | `LabOrderDetailResponse` | **Tersedia** — `6564e04d` (`409` diamati sungguhan 2026-10-08) |

`[Tags("Health Services / Laboratory Management / Lab Patient Registration")]` — base URL
`api/v1/health-services/laboratory-management/lab-patient-registrations`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/kiosk-encounters` | Daftar Pasien OTC — kunjungan kiosk ke Laboratorium yang belum punya pesanan | `LabPatientRegistration : Read` | Query `LabKioskEncounterQuery` | `ApiResponse<PagedResult<LabKioskEncounterResponse>>` | **Tersedia** — `6564e04d` |

`[Tags("Health Services / Laboratory Management / Lab Monitoring")]` — base URL
`api/v1/health-services/laboratory-management/lab-monitoring`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/clinical-pathology`, `/anatomic-pathology`, `/microbiology` | Daftar pantau — **tiga ruas pembayaran baru** per baris | `LabMonitoring : Read` — tidak berubah | `LabMonitoringQuery` — tidak berubah | `LabMonitoringItemResponse` (37.5) | **Tersedia** — `6564e04d` |

`[Tags("Health Services / Laboratory Management / Lab Specimen")]` — base URL
`api/v1/health-services/laboratory-management/lab-specimens`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId}` dan `/` | Daftar wadah — **membawa pengambil sampel** | `LabSpecimen : Read` — tidak berubah | — / query lama | `LabSpecimenResponse` (37.7) | **Tersedia** — `6564e04d` |

**Dipakai ulang tanpa perubahan kontrak:** `POST /lab-patient-registrations/walk-in` dan `/external-referral`,
`POST /lab-orders/by-examinations` (ruas `citoExaminations` sudah ada), `POST /lab-specimens/by-order/{id}`,
`/{id}/collect`, `/{id}/receive`, `/{id}/accept`, `/{id}/reject` (ruas `reasonCode` wajib — layar lama tidak
mengirimnya), `GET /health-services/master-data/service-units/options` (`serviceUnitType=Laboratory`),
`POST /registration-management/kiosk-scan-sessions/scan-result`, `POST /registration-management/patient-encounters/kiosk`.

### 37.3 `GET /lab-orders/kiosk/pending-by-patient/{patientId}`

**Aturan isi (`LAB-DEC-213`):**

1. Pesanan tidak terhapus pada kunjungan milik `patientId`, dibuat **30 hari terakhir**.
2. Status aktif: `Requested`, **`Confirmed`**, `Accepted`, `InProcess`, `OnHold`. `Confirmed` ditambahkan
   2026-10-08 sesudah butir 6 `LAB-REQ-019` (cacat `02-backend-architecture.md` 26.6 diperbaiki).
3. Paling banyak 200 pesanan; dikelompokkan per kunjungan; kelompok dan isinya urut waktu diminta, kelompok terbaru
   lebih dulu.
4. Daftar kosong adalah jawaban sah (`200`), bukan `404`.

**Response — `LabKioskPendingOrderGroupResponse`**

| Ruas | Tipe | Boleh kosong | Isi | Sensitif |
|---|---|:---:|---|:---:|
| `encounterId` | `guid` | Tidak | Kunjungan yang menaungi pesanan | Tidak |
| `encounterNumber` | `string?` | Ya | Nomor kunjungan siap tampil | Tidak |
| `requestedAt` | `datetime?` | Ya | Waktu diminta pesanan pertama kelompok (UTC) | Tidak |
| `clinicName` | `string?` | Ya | Poliklinik kunjungan; kosong bila kunjungan dari Laboratorium | Tidak |
| `doctorName` | `string?` | Ya | Dokter kunjungan | Tidak |
| `items[]` | `LabKioskPendingOrderItemResponse` | Tidak | Lihat bawah | — |

| Ruas `items[]` | Tipe | Isi |
|---|---|---|
| `labOrderId` | `guid` | Penunjuk pesanan |
| `orderNumber` | `string` | `LAB-RSMMC-000019` |
| `disciplineLabel` | `string?` | *Patologi Klinik*, *Patologi Anatomi*, *Mikrobiologi*; kosong bila belum digolongkan |
| `procedureName` | `string` | Nama prosedur wakil pesanan |
| `orderStatus` | `string` | Nama enum `LabOrderStatus` |

**Contoh `200`** (data samaran):

```json
{
  "statusCode": 200,
  "message": "Pesanan laboratorium pasien berhasil diambil.",
  "data": [
    {
      "encounterId": "aaaa0000-0000-0000-0000-000000000176",
      "encounterNumber": "ENC-RSMMC-00176",
      "requestedAt": "2026-10-07T08:01:09Z",
      "clinicName": "Poli Penyakit Dalam",
      "doctorName": "dr. Contoh Dokter",
      "items": [
        { "labOrderId": "bbbb0000-0000-0000-0000-000000000019", "orderNumber": "LAB-RSMMC-000019",
          "disciplineLabel": "Mikrobiologi", "procedureName": "Pewarnaan BTA Sputum", "orderStatus": "Requested" }
      ]
    }
  ]
}
```

**Kode status:** `200` (boleh daftar kosong — kiosk lanjut ke pendaftaran); `401` belum masuk; `403` akun bukan
kiosk/Administrator/SuperAdmin.

### 37.4 `GET /lab-patient-registrations/kiosk-encounters`

**Request — `LabKioskEncounterQuery`**

| Parameter | Tipe | Wajib | Bawaan | Batas / validasi | Contoh |
|---|---|:---:|---|---|---|
| `isReferral` | `bool?` | Tidak | kosong = keduanya | `true` tab Rujukan, `false` tab Umum | `false` |
| `search` | `string?` | Tidak | kosong | Nomor kunjungan, No. RM, nama, atau telepon | `IKBAL` |
| `startDate` / `endDate` | `date?` | Tidak | kosong | Tanggal polos; akhir dinaikkan ke penghabisan hari; awal > akhir → `400` *"Tanggal awal tidak boleh melewati tanggal akhir."* | `2026-10-08` |
| `pageNumber` | `int` | Tidak | `1` | < 1 dibaca 1 | `1` |
| `pageSize` | `int` | Tidak | `25` | dijepit 1–100 | `25` |

**Isi:** kunjungan `IsFromKiosk`, unit bertipe `Laboratory`, bukan `Cancelled`/`NoShow`, tanpa satu pun pesanan Lab;
urut tanggal kunjungan terbaru.

**Response — `LabKioskEncounterResponse`**

| Ruas | Tipe | Boleh kosong | Sensitif |
|---|---|:---:|:---:|
| `encounterId`, `encounterNumber`, `encounterDate`, `serviceUnitId` | `guid` / `string` / `datetime` / `guid` | Tidak | Tidak |
| `patientId`, `medicalRecordNumber`, `fullName` | `guid` / `string` / `string` | Tidak | **Ya** (identitas pasien) |
| `birthDate`, `gender`, `address`, `phoneNumber`, `email` | `datetime?` / `string?` ×4 | Ya | **Ya** |
| `isReferral`, `referralNumber` | `bool` / `string?` | `referralNumber` ya | Tidak |
| `paymentType` | `string` — `Cash`/`Insurance`/`CompanyGuarantor` | Tidak | Tidak |

**Contoh:** pasien kiosk *IKBAL* (samaran), kunjungan `ENC-RSMMC-00177` Tunai, belum dipesan → satu baris pada tab
Umum. Sesudah Penerimaan membentuk `LAB-RSMMC-000022`, baris itu hilang.

**Kode status:** `200`; `400` rentang terbalik; `401`; `403` tanpa `LabPatientRegistration : Read`.

### 37.5 Tiga ruas pembayaran pada `LabMonitoringItemResponse`

| Ruas | Tipe | Isi |
|---|---|---|
| `paymentStatus` | `string?` | `Paid` (*Lunas*), `Unpaid` (*Belum Lunas*), `Guaranteed` (*Asuransi / Penjamin*), `NotBilled` (*Belum Ditagih*) |
| `isPaymentCleared` | `bool` | Benar bila Proses Pemeriksaan boleh dijalankan dari sisi pembayaran |
| `outstandingAmount` | `decimal` | Sisa tanggungan pasien Tunai; `0` selain `Unpaid` |

Satuannya **kunjungan**: semua pesanan pada kunjungan yang sama membawa nilai sama. Rumus:
`02-backend-architecture.md` 26.4. Sumbernya adapter sementara `LAB-INT-v1` `r6` `INT-09`.

### 37.6 `orderedProcedures` pada `LabOrderDetailResponse`

| Ruas | Tipe | Isi |
|---|---|---|
| **`procedureId`** (baru) | `guid` | Penunjuk prosedur terpesan — nilai yang dikirim pada `examinations` saat merencanakan wadah |
| `procedureCode`, `procedureName` | `string?` | Salinan saat dipesan — tidak berubah |
| `urgency` | `string` | `Routine`/`Cito` — tidak berubah |
| `orderedStatus` | `string` | `Ordered`/`Fulfilled`/`Cancelled` — tidak berubah |

**Koreksi as-is:** daftar ini dideklarasikan sejak `r15` tetapi **tidak pernah diisi** sampai `6564e04d`. Urut
waktu dibuat.

### 37.7 Pengambil sampel pada `LabSpecimenResponse`

| Ruas | Tipe | Isi | Sensitif |
|---|---|---|:---:|
| `collectedByUserId` | `guid?` | Pengguna yang mencatat pengambilan (`LabSpecimen.CollectedByUserId`) | Tidak |
| `collectedByName` | `string?` | Nama tampil pengguna itu | Tidak |

Layar membandingkan `collectedByUserId` dengan pengguna yang masuk agar penolakan `VAL-09` terlihat **sebelum**
tombol ditekan; backend tetap penjaga terakhir.

### 37.8 Penolakan baru pada `PUT /lab-orders/{id}/start-process`

| Urutan | Kondisi | Kode | Pesan | Aturan |
|---|---|---|---|---|
| sesudah `VAL-151` | Pasien Tunai, tagihan belum terbit | `409` | "Tagihan pemeriksaan belum terbit. Pastikan sampling sudah diterima, lalu selesaikan pembayaran di kasir sebelum memproses." | `VAL-153` |
| sesudah `VAL-151` | Pasien Tunai, sisa tagihan > 0 | `409` | "Pemeriksaan belum dapat diproses karena pembayaran belum lunas (sisa Rp 35.000)." — angka menurut sisa, format Indonesia | `VAL-152` |

Asuransi dan Penjamin Perusahaan tidak pernah ditolak karena pembayaran.

### 37.9 Dampak

| Hal | Isi |
|---|---|
| Konsumen lama | Layar lama tidak membaca ruas baru; `start-process` kini dapat menolak — layar menampilkan pesan backend apa adanya (`LAB-DEC-199`) |
| Pemegang izin | Nol aksi baru; `LAB-PERM-v1` revision 15 memetakan dua endpoint |
| `LAB-STATE-v1`, `LAB-VAL-v1`, `LAB-INT-v1` | `r9`, `r18`, `r6` — usulan bersama |
| Data | Nol perubahan skema |
| Privasi | Daftar OTC membawa identitas pasien setara Daftar Pasien Lab; tidak dicatat ke log audit |

### 37.10 Traceability `r42`

| Perubahan | Keputusan | AC |
|---|---|---|
| `kiosk/pending-by-patient` | `LAB-DEC-213` | `AC-302`..`AC-304` |
| `kiosk-encounters` | `LAB-DEC-215` | `AC-305` |
| Tiga ruas pembayaran | `LAB-DEC-218`, `LAB-DEC-220` | `AC-311` |
| `orderedProcedures[].procedureId` | `LAB-DEC-216` | `AC-308` |
| `collectedByUserId`/`Name` | `LAB-DEC-219` | `AC-309` |
| `start-process` `409` belum lunas | `LAB-DEC-218` | `AC-310` |

## 38. Amandemen `r43` — Lingkup kunci Lunas: rawat inap dan IGD *Ditagih Kemudian*, 2026-10-08

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r43` |
| Status | **`approved`** 2026-10-08 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"setuju keenam butir"* atas `LAB-REQ-020` |
| `input_revision` | decisions rev 92 (`LAB-DEC-223`, `LAB-DEC-224`); capability map revision 8 (`LAB-CONFLICT-018`) |
| Sifat | **Aditif pada nilai**, satu perubahan perilaku. Nol endpoint baru, nol ruas baru |
| Compatibility impact | Konsumen yang memeriksa `isPaymentCleared` tidak terdampak. Konsumen yang memetakan `paymentStatus` ke label wajib mengenal `Deferred` (27.6 arsitektur) |

### 38.1 Kenapa amandemen ini ada

Kunci Lunas `r42` berlaku untuk semua jenis kunjungan. Pasien rawat inap membayar saat pulang, dan tagihan Lab IGD
tidak pernah terbit, sehingga pemeriksaan keduanya tertahan (`LAB-CONFLICT-018`). Pemilik modul memutuskan keduanya
lolos dengan label sendiri.

### 38.2 Perubahan pada `LabMonitoringItemResponse` (bagian 37.5)

#### `[Tags("Health Services / Laboratory Management / Lab Monitoring")]`

| Method | Path | Hak akses | Perubahan |
|---|---|---|---|
| `GET` | `/api/v1/health-services/laboratory-management/lab-monitoring/clinical-pathology` | `LabMonitoring : Read` | Nilai `paymentStatus` baru |
| `GET` | `/api/v1/health-services/laboratory-management/lab-monitoring/anatomic-pathology` | `LabMonitoring : Read` | Sama |
| `GET` | `/api/v1/health-services/laboratory-management/lab-monitoring/microbiology` | `LabMonitoring : Read` | Sama |

| Ruas | Sebelum (`r42`) | Sesudah (`r43`) |
|---|---|---|
| `paymentStatus` | `Paid`, `Unpaid`, `Guaranteed`, `NotBilled` | ditambah **`Deferred`** (*Ditagih Kemudian*) — pasien Tunai kunjungan `Inpatient`/`Emergency` yang belum lunas |
| `isPaymentCleared` | Benar bila Proses boleh dijalankan dari sisi pembayaran | Tidak berubah — **`true`** untuk `Deferred` |
| `outstandingAmount` | Sisa tanggungan; `0` selain `Unpaid` | Sisa tanggungan untuk `Unpaid` **dan `Deferred`**; `0` selain keduanya |

**Contoh potongan respons** (data tiruan):

```json
{
  "orderNumber": "LAB-RSMMC-000099",
  "encounterType": "Inpatient",
  "paymentType": "Cash",
  "paymentStatus": "Deferred",
  "isPaymentCleared": true,
  "outstandingAmount": 85000
}
```

### 38.3 Perubahan perilaku `PUT /lab-orders/{id}/start-process` (bagian 37.8)

#### `[Tags("Health Services / Laboratory Management / Lab Order")]`

| Method | Path | Hak akses | Perubahan |
|---|---|---|---|
| `PUT` | `/api/v1/health-services/laboratory-management/lab-orders/{id}/start-process` | `LabOrder : Process` | `409` `VAL-152`/`VAL-153` **tidak dilempar** bagi kunjungan `Inpatient`/`Emergency` |

| Kode | Kapan | Berubah? |
|---|---|---|
| `200` | Pesanan berpindah ke `InProcess` — kini juga pasien Tunai rawat inap/IGD yang belum lunas | Diperluas |
| `404` | Pesanan tidak ada | Tidak |
| `409` | Status bukan `Accepted`; `VAL-151`; `VAL-152`/`VAL-153` **hanya** kunjungan selain `Inpatient`/`Emergency` | Dipersempit |

### 38.4 Traceability `r43`

| Perubahan | Keputusan | AC |
|---|---|---|
| Nilai `Deferred` | `LAB-DEC-224` | `AC-314`, `AC-315`, `AC-317` |
| `start-process` lolos bagi rawat inap/IGD | `LAB-DEC-223` | `AC-314`..`AC-316` |

## 39. Amandemen `r44` — Data ringkasan Beranda Lab mengikuti susunan v1 (BR-140), 2026-10-08

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r44` |
| Status | **`approved`** 2026-10-08 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"Setuju 11 butir"* atas [`LAB-REQ-021`](../approval-requests/2026-10-08-permintaan-kontrak-beranda.md). Belum ada di kode |
| Owner | Yoga Aji Pratama (`yogaaji452@gmail.com`) |
| `approved_by` / `approved_at` | Yoga Aji Pratama / 2026-10-08 |
| Keputusan | `LAB-DEC-204`..`LAB-DEC-211` (BR-140), `LAB-FE-035` — `approved` 2026-10-07 |
| `input_revision` | decisions rev 92 (sha256 `66e759a8…f55399f`); capability map revision 8; `02-backend-architecture.md` bagian 28 |
| Sifat | **Tiga endpoint baca baru.** Nol endpoint lama berubah, nol ruas lama berubah, nol aksi izin baru, nol migration |
| Compatibility impact | **Aditif.** `GET /lab-orders/summary` dan konsumennya (Rekap Status Pesanan) tidak tersentuh |

### 39.1 Kenapa amandemen ini ada

Pemilik modul memutuskan Beranda Lab mengikuti susunan Beranda v1 (putaran 25). Endpoint yang ada hanya `summary` —
rekap per status dan per disiplin untuk rentang bebas, menurut waktu baris dibuat. Ia tidak punya kesegeraan, hitungan
pemeriksaan, tren bulanan, antrean validasi, maupun daftar pesanan terbaru. Alasan memilih endpoint baru, bukan
memperluas `summary`, ada di `02-backend-architecture.md` 28.2 bahan 3.

### 39.2 `[Tags("Health Services / Laboratory Management / Lab Order")]`

Base URL `api/v1/health-services/laboratory-management/lab-orders`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/dashboard/today` | Kartu *hari ini* dan kartu *fokus operasional* | `LabOrder : Read` | — | `ApiResponse<LabDashboardTodayResponse>` | **Tersedia** — `BE-LAB-92` ⚠ 2026-10-08 (harness 34/34 + HTTP baca-saja 18/18; `403` runtime belum diamati) |
| `GET` | `/dashboard/yearly` | Grafik per disiplin, sebaran, *Jenis laboratorium*, tren bulanan | `LabOrder : Read` | Query `LabDashboardYearlyQuery` | `ApiResponse<LabDashboardYearlyResponse>` | **Tersedia** — `BE-LAB-93` ⚠ 2026-10-08 (harness 56/56 + HTTP baca-saja 16/16; `403` runtime belum diamati) |
| `GET` | `/dashboard/recent-orders` | 10 pesanan terakhir diminta | `LabOrder : Read` | — | `ApiResponse<List<LabDashboardRecentOrderResponse>>` | **Tersedia** — `BE-LAB-92` ⚠ 2026-10-08 (harness 34/34 + HTTP baca-saja 18/18; `403` runtime belum diamati) |

**Aturan bersama ketiganya:**

1. *Waktu diminta* = `RequestedAt`, jatuh ke `CreateDateTime` bila kosong (pesanan lama).
2. *Hari ini* dan *tahun* dibaca dalam **WIB** (Asia/Jakarta); batas atas eksklusif.
3. Pesanan dan pemeriksaan yang dihapus (`isDelete`) tidak pernah dihitung.
4. Nama status dan disiplin dikirim sebagai **nama enum** (`Completed`, `ClinicalPathology`), seperti endpoint
   Laboratorium lain; labelnya disusun frontend.

### 39.3 `GET /dashboard/today`

**Request:** tanpa parameter.

**Response — `LabDashboardTodayResponse`**

| Ruas | Tipe | Boleh kosong | Isi | Sensitif |
|---|---|:---:|---|:---:|
| `operationalDate` | `string` (`YYYY-MM-DD`) | Tidak | Tanggal WIB yang dihitung sebagai *hari ini* | Tidak |
| `generatedAt` | `datetime` (UTC) | Tidak | Waktu server menghitung | Tidak |
| `todayOrderCount` | `int` | Tidak | Pesanan yang diminta hari ini, **termasuk** *Dibatalkan* | Tidak |
| `waitingOrderCount` | `int` | Tidak | Dari pesanan hari ini: bukan `Completed` dan bukan `Cancelled` | Tidak |
| `completedOrderCount` | `int` | Tidak | Dari pesanan hari ini: `Completed` | Tidak |
| `completionPercent` | `int` (0–100) | Tidak | `round(completedOrderCount ÷ todayOrderCount × 100)`, pembulatan setengah ke atas; `0` bila `todayOrderCount` = 0. Dipakai kartu *Selesai* **dan** *Tingkat penyelesaian* | Tidak |
| `citoOrderCount` | `int` | Tidak | Dari pesanan hari ini: memuat permintaan atau pemeriksaan CITO (39.6) | Tidak |
| `totalRecordedOrderCount` | `int` | Tidak | Seluruh pesanan sepanjang waktu, termasuk *Dibatalkan* | Tidak |
| `awaitingValidationCount` | `int` | Tidak | Pemeriksaan yang hasilnya *Final* dan belum divalidasi — sama dengan `totalData` `GET /lab-worklists/validation-queue?stage=AwaitingValidation` tanpa penyaring (39.7) | Tidak |

**Contoh jawaban `200`** (data tiruan, 2026-10-08 09.15 WIB):

```json
{
  "statusCode": 200,
  "message": "Ringkasan hari ini berhasil diambil.",
  "data": {
    "operationalDate": "2026-10-08",
    "generatedAt": "2026-10-08T02:15:04Z",
    "todayOrderCount": 12,
    "waitingOrderCount": 8,
    "completedOrderCount": 3,
    "completionPercent": 25,
    "citoOrderCount": 2,
    "totalRecordedOrderCount": 4812,
    "awaitingValidationCount": 7
  }
}
```

**Kode status**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Angka terbaca; semua boleh 0 | Pukul 00.05 WIB → `todayOrderCount` 0, `completionPercent` 0 |
| `401` | Belum masuk | — |
| `403` | Jabatan tidak memegang `LabOrder : Read` | Petugas gizi membuka Beranda Lab |

### 39.4 `GET /dashboard/yearly`

**Request — `LabDashboardYearlyQuery` (query string)**

| Parameter | Tipe | Wajib | Bawaan | Batas | Validasi | Contoh |
|---|---|:---:|---|---|---|---|
| `year` | `int` | Tidak | Tahun berjalan WIB | 2000 sampai tahun berjalan WIB | `VAL-154`; bukan angka → `400` pengikatan bawaan ASP.NET | `2026` |

**Response — `LabDashboardYearlyResponse`**

| Ruas | Tipe | Boleh kosong | Isi | Sensitif |
|---|---|:---:|---|:---:|
| `year` | `int` | Tidak | Tahun terpilih (sesudah bawaan) | Tidak |
| `previousYear` | `int` | Tidak | `year - 1` | Tidak |
| `generatedAt` | `datetime` (UTC) | Tidak | Waktu server menghitung | Tidak |
| `disciplines` | `LabDashboardDisciplineCountResponse[]` | Tidak | **Selalu tiga butir**, urutan tetap: `ClinicalPathology`, `AnatomicalPathology`, `Microbiology` | Tidak |
| `disciplines[].discipline` | `string` | Tidak | Nama enum `LabDiscipline` | Tidak |
| `disciplines[].examinationCount` | `int` | Tidak | Pemeriksaan tidak batal pada pesanan tidak batal yang diminta di `year` (39.8) | Tidak |
| `unclassifiedExaminationCount` | `int` | Tidak | Pemeriksaan yang disiplin pesanan dan katalognya kosong | Tidak |
| `activeDisciplineCount` | `int` (0–3) | Tidak | Banyaknya disiplin dengan `examinationCount` > 0 — kartu *Jenis laboratorium* | Tidak |
| `monthlyOrders` | `LabDashboardMonthlyOrderResponse[]` | Tidak | **Selalu 12 butir**, `month` 1 sampai 12 | Tidak |
| `monthlyOrders[].month` | `int` | Tidak | Bulan WIB | Tidak |
| `monthlyOrders[].orderCount` | `int` | Tidak | Pesanan bukan `Cancelled`/`Draft` yang diminta pada bulan itu di `year` | Tidak |
| `monthlyOrders[].previousYearOrderCount` | `int` | Tidak | Sama, di `previousYear` | Tidak |

**Contoh permintaan:** `GET /api/v1/health-services/laboratory-management/lab-orders/dashboard/yearly?year=2026`

**Contoh jawaban `200`** (dipotong pada `monthlyOrders`):

```json
{
  "statusCode": 200,
  "message": "Ringkasan tahunan berhasil diambil.",
  "data": {
    "year": 2026,
    "previousYear": 2025,
    "generatedAt": "2026-10-08T02:15:04Z",
    "disciplines": [
      { "discipline": "ClinicalPathology", "examinationCount": 1240 },
      { "discipline": "AnatomicalPathology", "examinationCount": 95 },
      { "discipline": "Microbiology", "examinationCount": 310 }
    ],
    "unclassifiedExaminationCount": 0,
    "activeDisciplineCount": 3,
    "monthlyOrders": [
      { "month": 1, "orderCount": 351, "previousYearOrderCount": 298 },
      { "month": 5, "orderCount": 402, "previousYearOrderCount": 361 },
      { "month": 12, "orderCount": 0, "previousYearOrderCount": 377 }
    ]
  }
}
```

**Kode status**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Angka terbaca; tahun tanpa pesanan menghasilkan 0 di semua ruas | `year=2019` → semua 0 |
| `400` | `year` bukan angka | `year=duaribu` |
| `401` | Belum masuk | — |
| `403` | Jabatan tidak memegang `LabOrder : Read` | — |
| `422` | `VAL-154` — tahun di luar 2000 sampai tahun berjalan | `year=2027` pada 2026 → *"Tahun tidak sah. Pilih tahun 2000 sampai tahun berjalan."* |

### 39.5 `GET /dashboard/recent-orders`

**Request:** tanpa parameter. Jumlah baris tetap **10**; tidak berhalaman (`LAB-DEC-209`).

**Response — `LabDashboardRecentOrderResponse` per butir**

| Ruas | Tipe | Boleh kosong | Isi | Sensitif |
|---|---|:---:|---|:---:|
| `labOrderId` | `guid` | Tidak | Dipakai frontend membuka halaman pesanan | Tidak |
| `orderNumber` | `string` | Tidak | `LAB-RSMMC-000001` | Tidak |
| `medicalRecordNumber` | `string?` | Ya | No. RM pasien kunjungan | **Ya** |
| `patientName` | `string?` | Ya | Nama pasien | **Ya** |
| `procedureNames` | `string[]` | Tidak | Nama permintaan pemeriksaan yang tidak dibatalkan, urut waktu dibuat; bagi pesanan lama tanpa permintaan, nama pemeriksaan utama pesanan. Boleh kosong bila keduanya tidak ada | Tidak |
| `discipline` | `string?` | Ya | Nama enum disiplin pesanan; kosong bila belum tergolong | Tidak |
| `orderStatus` | `string` | Tidak | Nama enum `LabOrderStatus`, **termasuk** `Cancelled` | Tidak |
| `requestedAt` | `datetime` (UTC) | Tidak | *Waktu diminta* (39.2 butir 1) | Tidak |

Urutan: `requestedAt` terbaru, lalu `CreateDateTime` terbaru, lalu `labOrderId`.

**Contoh jawaban `200`** (satu butir, data tiruan):

```json
{
  "statusCode": 200,
  "message": "Pesanan laboratorium terbaru berhasil diambil.",
  "data": [
    {
      "labOrderId": "bbbb0000-0000-0000-0000-000000000123",
      "orderNumber": "LAB-RSMMC-000123",
      "medicalRecordNumber": "00-00-01",
      "patientName": "Pasien Contoh",
      "procedureNames": ["Kalium", "Natrium"],
      "discipline": "ClinicalPathology",
      "orderStatus": "Accepted",
      "requestedAt": "2026-10-08T02:05:00Z"
    }
  ]
}
```

**Kode status**

| Kode | Arti bagi petugas | Contoh |
|---|---|---|
| `200` | Paling banyak 10 butir; boleh kosong pada sistem baru | — |
| `401` | Belum masuk | — |
| `403` | Jabatan tidak memegang `LabOrder : Read` | — |

### 39.6 Arti CITO pada `citoOrderCount`

Sebuah pesanan CITO bila memuat **salah satu**:

- permintaan pemeriksaan (`LabOrderedProcedure`) yang tidak dibatalkan dan bertanda cito — tanda yang dipilih saat
  memesan (`citoExaminations` pada `POST /lab-orders/by-examinations`); **atau**
- pemeriksaan (`LabExamination`) yang tidak gugur/batal dan bertanda cito — termasuk lewat *Tandai Cito*.

**Contoh.** Pukul 09.00 dokter memesan Kalium CITO; sampel belum datang. Beranda sudah menghitungnya CITO. Daftar
Pasien Lab hari ini **belum** menampilkan lencana CITO untuk pesanan yang sama — cacat as-is yang dicatat terpisah
(`02-backend-architecture.md` 28.8) dan **tidak** diubah amandemen ini.

### 39.7 Arti *hasil menunggu validasi*

Pemeriksaan **Patologi Klinik dan Mikrobiologi** yang hasilnya sudah *Final* tetapi belum divalidasi, tidak gugur/batal,
pesanannya tidak dibatalkan, dan bukan hasil Mikrobiologi *Sementara*. **Tanpa batas tanggal.** Patologi Anatomi belum
ikut karena tahap validasinya belum ada (`S4e`). Angkanya dihitung dengan kueri yang **sama** dengan Antrean Validasi.

### 39.8 Arti *pemeriksaan* pada grafik tahunan

Pada pesanan yang **tidak** dibatalkan dan diminta di tahun terpilih, dihitung:

1. setiap `LabExamination` yang tidak `Voided`/`Cancelled`; **ditambah**
2. setiap `LabOrderedProcedure` yang masih `Ordered` — sudah dipesan tetapi belum masuk wadah.

Permintaan yang sudah `Fulfilled` tidak dihitung lagi karena sudah terwakili pemeriksaannya. **Angka ini berbeda dari
laporan operasional** (`r37`), yang menghitung pemeriksaan **dirilis** menurut tanggal rilis — keduanya menjawab
pertanyaan berbeda.

### 39.9 Dampak

| Hal | Isi |
|---|---|
| Konsumen lama | Nol. `summary` tidak berubah |
| Pemegang izin | Tidak berubah — `LabOrder : Read`; lihat `LAB-PERM-v1` revision 16 bagian 18 |
| `LAB-VAL-v1` | `r20` bagian 22 — `VAL-154` |
| `LAB-STATE-v1`, `LAB-INT-v1` | **Tidak berubah.** Nol perpindahan status, nol integrasi baru |
| Data | Nol perubahan skema |
| Privasi | Hanya `recent-orders` membawa nama dan No. RM (setara Daftar Pasien Lab) |
| Urutan rilis | Backend boleh lebih dulu; frontend Beranda baru membutuhkannya |

### 39.10 Traceability `r44`

| Perubahan | Keputusan | AC |
|---|---|---|
| `dashboard/today` — kartu hari ini, CITO | `LAB-DEC-205` | `AC-295` |
| `dashboard/today` — fokus operasional, menunggu validasi | `LAB-DEC-208` | `AC-296` |
| `dashboard/yearly` — per disiplin, sebaran | `LAB-DEC-206` | `AC-297` |
| `dashboard/yearly` — tren bulanan | `LAB-DEC-207` | `AC-298` |
| `dashboard/recent-orders` | `LAB-DEC-209` | `AC-299` |
| `generatedAt`, tiga endpoint terpisah | `LAB-DEC-210`, `LAB-DEC-204` | `AC-300` |
| `LabOrder : Read` | `LAB-DEC-211` | `AC-301` |

## 40. Amandemen `r45` — CITO dari pemesanan sampai ke pemeriksaan, 2026-10-09

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r45` |
| Status | **`approved`** 2026-10-09 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"setuju keenam butir"* atas [`LAB-REQ-022`](../approval-requests/2026-10-09-permintaan-kontrak-cito-wadah.md) |
| `input_revision` | decisions rev 93 (`LAB-DEC-225`..`LAB-DEC-228`); `02-backend-architecture.md` bagian 29 |
| `input_hash` | `00-interview-decisions.md` `2303a5f9…` (metode `tr -d '\r' \| sha256sum`) |
| Sifat | **Perubahan perilaku saja.** Nol endpoint baru, nol ruas baru, nol nilai enum baru, nol izin baru |
| Compatibility impact | Konsumen yang menganggap *`urgency = Cito` selalu disertai `urgencyMarkedAt`* wajib menerima `urgencyMarkedAt = null` pada pemeriksaan Cito. Konsumen yang hanya membaca `urgency` (daftar pantau, daftar kerja, laporan, label cetak) tidak perlu diubah |

### 40.1 Kenapa amandemen ini ada

Pilihan CITO dokter/kiosk saat memesan (`citoExaminations`, `r7`) tersimpan pada permintaan, tetapi pemeriksaan yang
dibuat saat wadah direncanakan selalu `Routine`. Akibatnya pasien CITO tidak didahulukan di Daftar Kerja, tidak
terpantau keterlambatannya, dan labelnya tercetak biasa (`LAB-CONFLICT-019`). Wadah pengganti juga menghapus
*Tandai Cito* dokter (F28-3).

### 40.2 Perilaku `POST /lab-specimens/by-order/{labOrderId}` (rencana wadah)

#### `[Tags("Health Services / Laboratory Management / Lab Specimen")]`

| Method | Path | Hak akses | Perubahan |
|---|---|---|---|
| `POST` | `/api/v1/health-services/laboratory-management/lab-specimens/by-order/{labOrderId}` | `LabSpecimen : Plan` | Pemeriksaan yang dibuat mewarisi `urgency` permintaan yang dipenuhinya |

| Ruas `LabExaminationResponse` | Sebelum (`r44`) | Sesudah (`r45`) |
|---|---|---|
| `urgency` | Selalu `Routine` saat lahir | `Cito` bila permintaannya `Cito`; selain itu `Routine`. Pesanan tanpa baris permintaan → `Routine` |
| `urgencyMarkedAt` | `null` saat lahir | Tetap `null` saat lahir, **termasuk bila `urgency = Cito`** — arti ruas ini tetap *ditandai susulan lewat Tandai Cito* |
| `urgencyMarkedByUserName` | `null` saat lahir | Sama — `null` |

Request, kode status, dan pesan galat **tidak berubah**.

**Contoh** — pesanan dengan permintaan Hemoglobin CITO dan Leukosit biasa, sesudah wadah direncanakan
(`GET /lab-examinations/by-order/{labOrderId}`, data tiruan):

```json
[
  { "procedureName": "Hemoglobin", "urgency": "Cito",    "urgencyMarkedAt": null, "urgencyMarkedByUserName": null },
  { "procedureName": "Leukosit",   "urgency": "Routine", "urgencyMarkedAt": null, "urgencyMarkedByUserName": null }
]
```

### 40.3 Perilaku `POST /lab-specimens/{id}/request-recollection` (ambil ulang)

#### `[Tags("Health Services / Laboratory Management / Lab Specimen")]`

| Method | Path | Hak akses | Perubahan |
|---|---|---|---|
| `POST` | `/api/v1/health-services/laboratory-management/lab-specimens/{id}/request-recollection` | `LabSpecimen : Accept` | Pemeriksaan di wadah pengganti mewarisi keadaan **terakhir** pemeriksaan yang digantikan |

| Ruas pemeriksaan pengganti | Sebelum (`r44`) | Sesudah (`r45`) |
|---|---|---|
| `urgency` | Selalu `Routine` | Sama dengan pemeriksaan yang digantikan |
| `urgencyMarkedAt`, `urgencyMarkedByUserName` | `null` | **Disalin** dari pemeriksaan yang digantikan |

Request, kode status, dan pesan galat **tidak berubah**.

### 40.4 Perbaikan data lama (bukan endpoint)

Dilakukan sekali lewat migration data `BackfillLabExaminationUrgencyFromOrderedProcedure` (`02-backend-architecture.md`
29.6), mencakup permintaan CITO (`LAB-DEC-228`) **dan** wadah pengganti yang kehilangan *Tandai Cito* (`LAB-REQ-022`
butir 4). Yang terlihat konsumen API:

| Ruas | Pada pemeriksaan yang diperbaiki |
|---|---|
| `urgency` | `Routine` → `Cito` |
| `urgencyMarkedAt`, `urgencyMarkedByUserName` | Tetap `null` untuk permintaan CITO; **disalin dari pemeriksaan yang digantikan** untuk wadah pengganti (butir 4) |
| `version` | Naik satu — penyimpanan dengan versi lama menerima `409` sekali |

Endpoint lain **tidak berubah**: `PUT /lab-examinations/{id}/urgency` (*Tandai Cito*, `VAL-03`/`VAL-04`) dan
`POST /lab-examinations/by-order/{labOrderId}` (tambah manual, tetap `Routine`).

### 40.5 Traceability `r45`

| Perubahan | Keputusan | AC |
|---|---|---|
| Rencana wadah mewarisi `urgency` permintaan | `LAB-DEC-226` | `AC-318`, `AC-319`, `AC-322` |
| Ambil ulang mewarisi keadaan terakhir beserta penanda | `LAB-DEC-227` | `AC-320` |
| Perbaikan data lama | `LAB-DEC-228` | `AC-321` |

## 41. Amandemen `r46` — Rencana ulang sesudah wadah dibatalkan, 2026-10-09

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r46` |
| Status | **`approved`** 2026-10-09 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"setuju kelima butir"* atas [`LAB-REQ-023`](../approval-requests/2026-10-09-permintaan-kontrak-rencana-ulang.md) |
| `input_revision` | decisions rev 94 (`LAB-DEC-229`); `02-backend-architecture.md` bagian 30 |
| Sifat | **Perubahan perilaku saja.** Nol endpoint, ruas, nilai enum, izin, migration |
| Compatibility impact | Tidak ada bagi konsumen — bentuk `LabExaminationResponse` sama dengan `r45` |

### 41.1 Perilaku `POST /lab-specimens/by-order/{labOrderId}` dan `POST /lab-specimens/{id}/request-recollection`

#### `[Tags("Health Services / Laboratory Management / Lab Specimen")]`

| Method | Path | Hak akses | Perubahan |
|---|---|---|---|
| `POST` | `/api/v1/health-services/laboratory-management/lab-specimens/by-order/{labOrderId}` | `LabSpecimen : Plan` | Bila prosedur itu pernah punya pemeriksaan **berpenanda** pada pesanan yang sama (wadahnya dibatalkan), pemeriksaan baru menyalin `urgency` dan penandanya; selain itu tetap seperti `r45` 40.2 |
| `POST` | `/api/v1/health-services/laboratory-management/lab-specimens/{id}/request-recollection` | `LabSpecimen : Accept` | Pemeriksaan lama **berpenanda** → disalin (seperti `r45` 40.3); **tanpa penanda** → `urgency` permintaan, penanda `null` |

Request, response, kode status, dan pesan galat **tidak berubah**.

**Contoh** — Leukosit ditandai Cito oleh dokter, wadahnya dibatalkan, analis merencanakan wadah baru (data tiruan):

```json
{ "procedureName": "Leukosit", "urgency": "Cito", "urgencyMarkedAt": "2026-10-09T06:20:00Z", "urgencyMarkedByUserName": "dr. Arif" }
```

### 41.2 Traceability `r46`

| Perubahan | Keputusan | AC |
|---|---|---|
| Rencana ulang mewarisi pendahulu berpenanda | `LAB-DEC-229` | `AC-323`, `AC-324` |
| Pendahulu tanpa penanda → permintaan (rencana ulang dan ambil ulang) | `LAB-REQ-023` butir 2, 3 | `AC-325` |

## 42. Amandemen `r47` — Kolom tabel v1 pada daftar pantau, 2026-10-09

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r47` |
| Status | **`approved`** 2026-10-09 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"Ya, tambahkan semua"* atas [`LAB-REQ-024`](../approval-requests/2026-10-09-permintaan-kolom-tabel-v1.md) |
| `input_revision` | `LAB-EVD-013`; tangkapan layar tabel v1 dari pemilik modul 2026-10-09 |
| Sifat | **Aditif.** Delapan ruas respons baru; nol endpoint, penyaring, nilai enum, izin, migration |
| Compatibility impact | Tidak ada — ruas lama tidak berubah; konsumen yang mengabaikan ruas baru tetap berjalan |

### 42.1 Ruas baru `LabMonitoringItemResponse`

#### `[Tags("Health Services / Laboratory Management / Lab Monitoring")]`

Berlaku untuk ketiga jalur `GET /api/v1/health-services/laboratory-management/lab-monitoring/{clinical-pathology|anatomic-pathology|microbiology}` (`LabMonitoring : Read`).

| Ruas | Tipe | Sumber | Kolom v1 |
|---|---|---|---|
| `patientEmail` | `string?` | `MstPatient.Email` | Pasien (Daftar Pasien Lab), Email (Hasil dan Riwayat) |
| `clinicName` | `string?` | Klinik kunjungan `MstClinic.ClinicName` | Kunjungan / Poli, Poliklinik |
| `serviceUnitName` | `string?` | Unit layanan kunjungan — cadangan layar bila `clinicName` kosong | Kunjungan / Poli, Poliklinik |
| `payerName` | `string?` | `RegPatientEncounterGuarantor.PaymentSourceNameSnapshot`, baris aktif tidak terhapus, utama lebih dulu lalu `Priority` | Penjamin |
| `requestedByName` | `string?` | Nama tampilan pengguna `RequestedByUserId`, cadangan `CreateBy` | User Order |
| `firstCollectedAt` | `DateTime?` | `CollectedAt` paling awal pada wadah pesanan (tidak terhapus) — sumber yang sama dengan penyaring `SamplingDate` | Tanggal — Sampling |
| `firstExaminedAt` | `DateTime?` | `ExaminedAt` paling awal pada pemeriksaan pesanan (tidak terhapus) — sumber yang sama dengan penyaring `ExaminationDate` | Tanggal — Pemeriksaan |
| `orderedProcedures` | `array` | `LabOrderedProcedure` pesanan (tidak terhapus), urut waktu pemesanan | Nama Pemeriksaan |

Butir `orderedProcedures[]`: `procedureCode`, `procedureName` (salinan saat dipesan, cadangan katalog),
`procedureCategoryName` (katalog), `urgency` (`Routine`/`Cito`), `orderedStatus` (`Ordered`/`Fulfilled`/`Cancelled`).
Dibaca dari **permintaan**, bukan `LabExamination`, sehingga pesanan yang belum punya wadah tetap memuat daftarnya.

**Contoh** (data tiruan, ruas lama dipotong):

```json
{
  "orderNumber": "LAB-RSMMC-000046",
  "patientEmail": "pasien@contoh.id",
  "clinicName": "Poli Penyakit Dalam",
  "serviceUnitName": "Rawat Jalan",
  "payerName": "Allianz",
  "requestedByName": "Eren",
  "firstCollectedAt": "2026-08-04T02:00:00Z",
  "firstExaminedAt": null,
  "orderedProcedures": [
    { "procedureCode": "LAB-HISTO-CITO", "procedureName": "Histo Cito Biopsi", "procedureCategoryName": "Biopsi", "urgency": "Cito", "orderedStatus": "Fulfilled" }
  ]
}
```

### 42.2 Traceability `r47`

| Perubahan | Keputusan |
|---|---|
| Delapan ruas baru | `LAB-REQ-024` butir 1 |
| Susunan kolom layar "persis v1"; *Terkirim ke Pasien* berisi "Belum Terkirim" | `LAB-REQ-024` butir 2, 3 (kewenangan UI, bukan kontrak) |

### 42.3 Bukti uji

2026-10-14, HTTP baca-saja terhadap devYoga: akun Gilang (Analis) menerima kedelapan ruas pada ketiga jalur (PK 11, PA 4, Mikro 7 pesanan); akun dr. Bima (Kepala Instalasi) `403` karena jabatannya tanpa `LabMonitoring : Read` — sesuai. Layar diuji di peramban, 54/54 bersama `r48` (`testing/acceptance-test-matrix.md`, amandemen 2026-10-14).

## 43. Amandemen `r48` — Kartu informasi halaman hasil v1, 2026-10-14

| Field | Nilai |
|---|---|
| `contract_version` | `LAB-API-v1` |
| Revision | `r48` |
| Status | **`approved`** 2026-10-14 — Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul: *"saya setuju buatkan surat permintaan persetujuannya dan bagian kontraknya"* atas [`LAB-REQ-025`](../approval-requests/2026-10-14-permintaan-kartu-info-halaman-hasil-v1.md) |
| `input_revision` | `LAB-EVD-013`; `r47` (bagian 42); kode BE `36422a4d` (2026-10-13) |
| Sifat | **Aditif, persetujuan susulan.** Sembilan ruas respons baru; nol endpoint, penyaring, nilai enum, izin, migration. Kodenya sudah ada sejak 2026-10-13 dan tidak diubah oleh amandemen ini |
| Compatibility impact | Tidak ada. Ruas lama tidak berubah; konsumen yang mengabaikan ruas baru tetap berjalan |
| Konsumen | Halaman hasil Patologi Klinik, Mikrobiologi, dan Patologi Anatomi bersusunan v1 (FE `9aba9929d`, `lab-result-v1-layout.jsx`) |

### 43.1 Ruas baru `LabOrderDetailResponse`

#### `[Tags("Health Services / Laboratory Management / Lab Order")]`

| Method | Path | Hak akses | Response | Status |
|---|---|---|---|---|
| `GET` | `/api/v1/health-services/laboratory-management/lab-orders/{id}` | `LabOrder : Read` — **tidak berubah** | `ApiResponse<LabOrderDetailResponse>` — **ruas bertambah** | Sudah ada — **diperbarui** |

| Ruas | Tipe | Sumber | Isian kartu v1 |
|---|---|---|---|
| `clinicName` | `string?` | `Encounter.Clinic.ClinicName` | Poliklinik / Kamar |
| `roomName` | `string?` | `Encounter.Room.RoomName` | Poliklinik / Kamar |
| `patientClassName` | `string?` | `Encounter.PatientClass.PatientClassName` | Kelas |
| `paymentType` | `string?` | `Encounter.PaymentType`, nama enum: `Cash`, `Insurance`, `CompanyGuarantor` | Jenis penjamin |
| `payerName` | `string?` | `RegPatientEncounterGuarantor.PaymentSourceNameSnapshot`, baris aktif tidak terhapus, utama lebih dulu lalu `Priority`. **Sama dengan daftar pantau `r47`** | Penjamin |
| `referringDoctorName` | `string?` | `Encounter.Doctor.FullName` (dokter internal kunjungan); bila kosong, `Encounter.ReferralDoctor.DoctorName` (dokter perujuk luar) | Dokter Perujuk / DPJP |
| `firstCollectedAt` | `DateTime?` | `CollectedAt` paling awal pada wadah pesanan (tidak terhapus). **Sama dengan daftar pantau `r47`** | Tanggal Sampling / Specimen |
| `firstExaminedAt` | `DateTime?` | `ExaminedAt` paling awal pada pemeriksaan pesanan (tidak terhapus). **Sama dengan daftar pantau `r47`** | Tanggal Pemeriksaan |

**Hanya `GET /{id}`.** Sama seperti ruas `r38` (bagian 33.2): respons tindakan tulis yang memakai
bentuk yang sama mengirim kedelapan ruas ini kosong. Seluruhnya boleh kosong, misalnya order tanpa
kunjungan atau pesanan yang belum punya wadah.

### 43.2 Ruas baru `LabExaminationResultFormResponse`

#### `[Tags("Health Services / Laboratory Management / Lab Examination")]`

| Method | Path | Hak akses | Status |
|---|---|---|---|
| `GET` | `/api/v1/health-services/laboratory-management/lab-examinations/{id}/result` | `LabExamination : Read` — **tidak berubah** | Sudah ada — **ruas bertambah** |
| `GET` | `/api/v1/health-services/laboratory-management/lab-examinations/by-order/{labOrderId}/results` | `LabExamination : Read` — **tidak berubah** | Sudah ada — **ruas bertambah** |

| Ruas | Tipe | Sumber | Isian kartu v1 |
|---|---|---|---|
| `resultEnteredByName` | `string?` | Nama tampilan pengguna `ResultEnteredByUserId` (`DisplayName`, cadangan `UserName`, `Email`, `UserCode`) | Penanggung Jawab Analis |

Nama dibaca **berkelompok** bersama nama pemvalidasi dan perilis (`r34` 29.3): satu kueri untuk
seluruh baris, bukan satu kueri per baris.

**Contoh** (data tiruan, ruas lama dipotong):

```json
{
  "orderNumber": "LAB-RSMMC-000046",
  "clinicName": "Poli Penyakit Dalam",
  "roomName": null,
  "patientClassName": "Kelas 1",
  "paymentType": "Insurance",
  "payerName": "Allianz",
  "referringDoctorName": "dr. Contoh, Sp.PD",
  "firstCollectedAt": "2026-08-04T02:00:00Z",
  "firstExaminedAt": "2026-08-04T03:15:00Z"
}
```

### 43.3 Privasi dan dampak

| Hal | Isi |
|---|---|
| Privasi | Data kunjungan dan penjamin yang sama sudah dibuka daftar pantau `r47` kepada petugas laboratorium. Nama pengisi hasil sejenis dengan nama pemvalidasi dan perilis sejak `r34` |
| Konsumen lama | Nol dampak. Ruas baru diabaikan pembaca lama |
| Kinerja | Rincian order: tiga navigasi kunjungan dan tiga sub-query satu baris per pembacaan, pola `r38`. Jalur hasil: nol kueri tambahan, karena nama pengisi ikut kueri nama yang sudah ada |

### 43.4 Traceability `r48`

| Perubahan | Keputusan |
|---|---|
| Delapan ruas rincian order | `LAB-REQ-025` butir 1, 3 |
| `resultEnteredByName` | `LAB-REQ-025` butir 2 |
| Persetujuan susulan atas kode 2026-10-13 | `LAB-REQ-025` butir 4 |

### 43.5 Bukti uji

2026-10-14, HTTP baca-saja terhadap devYoga dengan akun dr. Bima dan Gilang: `GET /lab-orders/{id}` 8/8 ruas pada `LAB-RSMMC-000001`, `000009`, `000014`, `000024`; `resultEnteredByName` = *Vina Aprilianti* pada `000001`. Kartu halaman hasil PK, Mikro, PA cocok dengan respons di peramban untuk kedua akun.

## 44. Amandemen `r49` — Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`), 2026-10-20

> ### ✅ STATUS: `approved` — 2026-10-20
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-10-20 — *"Setuju keenam butir (Direkomendasikan)"* — pilihan pemilik modul pada sesi 2026-10-20 atas keempat kontrak dan keenam butir `02-backend-architecture.md` 32.10 |
> | `input_revision` | decisions **rev 115**; `LAB-RCG-001` **rev 13** bagian 0H; `LAB-DA-001` **rev 11** bagian A8; `02-backend-architecture.md` **rev 22** bagian 32; capability map rev 9 |
> | Keputusan | `LAB-DEC-230`..`LAB-DEC-249` |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A8.14) |
> | Dibangun di atas | `r37` bagian 32 (**approved**, sudah berjalan) — pola periode, izin, dan unduhan; `r44` bagian 39 (**approved**) — definisi hitung Beranda yang dipindah ke satu tempat |
> | Sifat | **Aditif** bagi dua grup endpoint baru; **satu perubahan perilaku**: batal pemeriksaan dan batal wadah kini menolak alasan kosong (`422`) |
> | Migration | **Satu index** bila 32.10 no. 3 disetujui; nol kolom |
> | Permission | Dua resource baru — `LAB-PERM-v1` revision 17 |
> | Yang wajib disetujui tersendiri | Enam butir `02-backend-architecture.md` 32.10 |

### 44.1 Kenapa amandemen ini ada

Pemilik modul melengkapi kesebelas butir definisi bagi dua laporan dari artifact *Menu Laporan v2* (`LAB-EVD-014`):
**Laporan Pembatalan** — siapa membatalkan apa, kapan, mengapa (`LAB-DEC-240`) — dan **Statistik Pesanan** — beban
permintaan per jenis kunjungan, unit, dan disiplin (`LAB-DEC-245`, `LAB-DEC-246`). Supaya setiap pembatalan beralasan,
batal pemeriksaan dan batal wadah ikut mewajibkan alasan (`LAB-DEC-237`, `LAB-DEC-247`).

### 44.2 `[Tags("Health Services / Laboratory Management / Lab Cancellation Report")]`

Base URL: `api/v1/health-services/laboratory-management/lab-cancellation-reports`
Contract version: `LAB-API-v1` `r49` — status `approved` 2026-10-20

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan penyaring: periode, disiplin, jenis (Order/Pemeriksaan), unit layanan | `LabCancellationReport : Read` | - | `ApiResponse<LabCancellationReportFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/cancelled-by-options` | Petugas yang membatalkan dalam periode itu — pilihan penyaring *Dibatalkan oleh* | `LabCancellationReport : Read` | `startDate`, `endDate` | `ApiResponse<List<LabCancelledByOptionResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar peristiwa pembatalan, satu baris per peristiwa, terbaru di atas, berhalaman; total per jenis atas **seluruh** hasil penyaring | `LabCancellationReport : Read` | `LabCancellationReportQuery` | `ApiResponse<LabCancellationReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{historyId:guid}` | Detail satu peristiwa: pesanan, pemeriksaan dan wadahnya, riwayat transisi | `LabCancellationReport : Read` | - | `ApiResponse<LabCancellationReportDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/export` | Mengunduh seluruh baris hasil penyaring sebagai `.xlsx` | `LabCancellationReport : Export` | `LabCancellationReportQuery` (paging diabaikan) | Berkas `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` | **Rencana (belum tersedia)** |
| `POST` | `/print-log` | Mencatat cetak **sebelum** dialog cetak dibuka layar | `LabCancellationReport : Export` | `LabCancellationReportPrintRequest` | `ApiResponse<LabReportPrintLogResponse>` | **Rencana (belum tersedia)** |

**Kode status:**

| Kode | Kapan | Yang dibaca pengguna |
|---|---|---|
| `200` | Laporan atau detail terbentuk — termasuk periode tanpa pembatalan; cetak tercatat | Baris, atau tabel kosong beralasan |
| `400` | Periode kosong (`VAL-147`); awal sesudah akhir (`VAL-148`); penyaring enum tidak dikenal | *"Periode laporan wajib diisi."* / *"Tanggal awal tidak boleh melewati tanggal akhir."* |
| `403` | Tanpa `Read`; atau tanpa `Export` saat mengunduh/mencetak | Pesan izin platform |
| `404` | `historyId` tidak ada, atau bukan peristiwa `Order.Cancel`/`Examination.Cancel` | *"Peristiwa pembatalan tidak ditemukan."* |
| `422` | Periode lebih dari 366 hari (`VAL-149`) | *"Periode laporan paling panjang 366 hari. Persempit rentang tanggalnya."* |

### 44.3 `[Tags("Health Services / Laboratory Management / Lab Order Statistics Report")]`

Base URL: `api/v1/health-services/laboratory-management/lab-order-statistics-reports`
Contract version: `LAB-API-v1` `r49` — status `approved` 2026-10-20

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan penyaring: periode, jenis kunjungan, unit layanan, disiplin | `LabOrderStatisticsReport : Read` | - | `ApiResponse<LabOrderStatisticsReportFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Jumlah pesanan dan pemeriksaan per jenis kunjungan → unit layanan → disiplin, dengan *Sub Total* dan *Total* | `LabOrderStatisticsReport : Read` | `LabOrderStatisticsReportQuery` | `ApiResponse<LabOrderStatisticsReportResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/export` | Mengunduh laporan sebagai `.xlsx` | `LabOrderStatisticsReport : Export` | `LabOrderStatisticsReportQuery` | Berkas `.xlsx` | **Rencana (belum tersedia)** |
| `POST` | `/print-log` | Mencatat cetak sebelum dialog cetak dibuka | `LabOrderStatisticsReport : Export` | `LabOrderStatisticsReportPrintRequest` | `ApiResponse<LabReportPrintLogResponse>` | **Rencana (belum tersedia)** |

**Kode status:** `200`, `400` (`VAL-147`, `VAL-148`, enum), `403`, `422` (`VAL-149`) — bunyi sama dengan 44.2.

### 44.4 Bentuk permintaan dan respons

**`LabCancellationReportQuery`**

| Ruas | Tipe | Wajib | Isi |
|---|---|:---:|---|
| `startDate`, `endDate` | tanggal `YYYY-MM-DD` | Ya | Tanggal operasional **WIB**, inklusif; dibandingkan dengan **waktu pembatalan** |
| `discipline` | `ClinicalPathology` / `AnatomicalPathology` / `Microbiology` | Tidak | Kosong = seluruh disiplin |
| `cancellationKind` | `Order` / `Examination` | Tidak | Kosong = keduanya |
| `cancelledByUserId` | GUID | Tidak | Dari `/cancelled-by-options` |
| `serviceUnitId` | GUID | Tidak | Unit layanan kunjungan |
| `pageNumber`, `pageSize` | bilangan | Tidak | Bawaan 1 dan 25; `pageSize` dijepit 1..100 |

**Contoh respons `GET /lab-cancellation-reports`** — data samaran:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Laporan pembatalan berhasil dibentuk.",
  "data": {
    "period": { "startDate": "2026-10-01", "endDate": "2026-10-31", "generatedAt": "2026-11-01T02:00:00Z" },
    "totals": { "orderCount": 4, "examinationCount": 17, "totalCount": 21 },
    "items": [
      {
        "historyId": "6f1c…", "cancelledAt": "2026-10-31T07:05:00Z", "kind": "Examination",
        "labOrderId": "a2b3…", "orderNumber": "LAB-RSMMC-000052",
        "medicalRecordNumber": "00-00-00-99", "patientName": "Pasien Contoh",
        "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik",
        "labExaminationId": "c4d5…", "examinationName": "Kolesterol Total", "examinationCount": null,
        "fromStatus": "ChargeEligible", "wasChargeEligible": true,
        "reason": "Pasien puasa belum cukup", "isReasonRecorded": true,
        "cancelledByUserId": "9e8f…", "cancelledByName": "Analis Contoh",
        "serviceUnitName": "Poli Penyakit Dalam"
      },
      {
        "historyId": "1a2b…", "cancelledAt": "2026-10-03T01:10:00Z", "kind": "Order",
        "labOrderId": "d6e7…", "orderNumber": "LAB-RSMMC-000031",
        "medicalRecordNumber": "00-00-00-98", "patientName": "Pasien Contoh Dua",
        "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik",
        "labExaminationId": null, "examinationName": null, "examinationCount": 5,
        "fromStatus": "Confirmed", "wasChargeEligible": null,
        "reason": null, "isReasonRecorded": false,
        "cancelledByUserId": "9e8f…", "cancelledByName": "Analis Contoh",
        "serviceUnitName": "Rawat Jalan"
      }
    ],
    "pageNumber": 1, "pageSize": 25, "totalItems": 21
  },
  "errors": null
}
```

| Ruas | Arti |
|---|---|
| `cancelledAt` | Waktu peristiwa (UTC); layar menampilkan WIB |
| `kind` | `Order` — satu baris mewakili pembatalan seluruh pesanan; `Examination` — satu pemeriksaan dibatalkan sendiri |
| `examinationCount` | Hanya baris `Order`: jumlah pemeriksaan di dalam pesanan itu |
| `wasChargeEligible` | Hanya baris `Examination`: `true` bila status sebelum batal `ChargeEligible` |
| `reason`, `isReasonRecorded` | `isReasonRecorded = false` → layar menulis ***Alasan tidak dicatat*** (`AC-328`) |
| `totals` | Dihitung atas **seluruh** hasil penyaring — sama di setiap halaman dan sama dengan jumlah baris berkas (`AC-332`) |

**`LabOrderStatisticsReportQuery`**

| Ruas | Tipe | Wajib | Isi |
|---|---|:---:|---|
| `startDate`, `endDate` | tanggal `YYYY-MM-DD` | Ya | Tanggal operasional WIB, inklusif; dibandingkan dengan **waktu diminta** pesanan |
| `encounterType` | `Outpatient` / `Emergency` / `Inpatient` / `MedicalCheckup` / `Telemedicine` | Tidak | Kosong = seluruh jenis kunjungan |
| `serviceUnitId` | GUID | Tidak | Unit layanan kunjungan |
| `discipline` | sama dengan 44.4 | Tidak | Kosong = seluruh disiplin |

**Contoh respons `GET /lab-order-statistics-reports`** — data samaran:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Statistik pesanan berhasil dibentuk.",
  "data": {
    "period": { "startDate": "2026-10-01", "endDate": "2026-10-31", "generatedAt": "2026-11-01T02:00:00Z" },
    "groups": [
      {
        "encounterType": "Inpatient", "encounterTypeName": "Rawat Inap",
        "units": [
          { "serviceUnitId": "…", "serviceUnitName": "Kamar Bersalin",
            "cells": [ { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "orderCount": 30, "examinationCount": 84 } ],
            "orderCount": 30, "examinationCount": 84 }
        ],
        "subtotal": { "orderCount": 30, "examinationCount": 84, "cells": [ { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "orderCount": 30, "examinationCount": 84 } ] }
      }
    ],
    "total": { "orderCount": 30, "examinationCount": 84, "cells": [ { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "orderCount": 30, "examinationCount": 84 } ] }
  },
  "errors": null
}
```

| Ruas | Arti |
|---|---|
| `orderCount` | Pesanan bukan `Cancelled`/`Draft`, menurut waktu diminta — **sama** dengan tren bulanan Beranda (`AC-333`) |
| `examinationCount` | Pemeriksaan bukan batal/gugur pada pesanan bukan `Cancelled`, **ditambah** permintaan yang belum masuk wadah — **sama** dengan grafik per disiplin Beranda (`AC-334`, `AC-336`) |
| `cells[].discipline = null` | Kolom ***Belum terklasifikasi*** — pemeriksaan tanpa disiplin, tidak dibuang |
| `serviceUnitName` | Nama dari data induk apa adanya — *LABOR* tampil sebagai *Kamar Bersalin* (`LAB-DEC-243`) |
| Identitas pasien | **Tidak ada** pada respons maupun berkas (`AC-335`) |

**`LabCancellationReportPrintRequest` / `LabOrderStatisticsReportPrintRequest`** — ruas penyaring yang sama dengan
query masing-masing, **tanpa** paging. Divalidasi `VAL-147`..`VAL-149`.

**`LabReportPrintLogResponse`**

| Ruas | Tipe | Isi |
|---|---|---|
| `loggedAt` | tanggal-jam UTC | Saat cetak dicatat — layar baru membuka dialog cetak sesudah menerima jawaban ini |

**Berkas `.xlsx`** — satu lembar; baris 1 judul laporan, baris 2 periode (*1 Oktober 2026 – 31 Oktober 2026*), baris 3
judul kolom Bahasa Indonesia; angka disimpan sebagai angka; waktu dalam WIB. Nama berkas
`laporan-pembatalan_<awal>_<akhir>.xlsx` / `statistik-pesanan_<awal>_<akhir>.xlsx`.

### 44.5 Perubahan pada endpoint yang sudah ada

| Endpoint | Grup | Perubahan | Kode | Pesan |
|---|---|---|---|---|
| `POST /lab-examinations/{id}/cancel` | `Lab Examination` | Alasan kosong/spasi **ditolak** — diperiksa **sesudah** penjaga gugur, sudah batal, dan sudah dirilis (`VAL-155`) | `422` | *"Alasan pembatalan wajib diisi."* |
| `POST /lab-specimens/{id}/cancel` | `Lab Specimen` | Sama — sesudah penjaga *sampel sudah dibatalkan* (`VAL-155`) | `422` | Sama |
| `PUT /lab-orders/{id}/cancel` | `Lab Order` | **Tidak berubah** — sudah `VAL-74` | `422` | Sama |
| `GET /lab-orders/dashboard/yearly` | `Lab Order` | **Nol perubahan perilaku** — definisi hitungnya dipindah ke `LabOrderDemandQuery` dan dipakai bersama Statistik Pesanan (`INV-59`) | — | — |

### 44.6 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Dua grup endpoint baru | Aditif | Nol |
| Index `LabTransitionHistory (Action, OccurredAt)` | Aditif | Nol |
| Alasan wajib pada batal pemeriksaan/wadah | **Memperketat** | FE: **nol** — tidak ada pemanggil (`CAP-P30-04`). Pemanggil di luar FE yang mengirim alasan kosong mulai menerima `422` |
| Pemindahan definisi hitung Beranda | Nol perubahan perilaku | Beranda — wajib terbukti identik sebelum dan sesudah |

### 44.7 Traceability

| Yang dikontrakkan | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Daftar dan total Laporan Pembatalan | `LAB-DEC-238`, `LAB-DEC-240` | `INV-58` | `AC-329`, `AC-331`, `AC-332` |
| *Alasan tidak dicatat* | `LAB-DEC-237` | `INV-60` | `AC-328` |
| Statistik Pesanan | `LAB-DEC-242`..`246` | `INV-59` | `AC-333`..`AC-336` |
| Izin per laporan | `LAB-DEC-231`, `239`, `245` | A8.8 | `AC-330` |
| `.xlsx` dan pencatat cetak | `LAB-DEC-233`, `248` | A8.9 | `AC-332`, `AC-337` |
| Alasan wajib batal pemeriksaan/wadah | `LAB-DEC-237`, `247` | `INV-60` | `AC-326`, `AC-327` |

## 45. Amandemen `r50` — Penjadwalan ulang pemeriksaan (`S20-1`), 2026-11-25

> ### ✅ STATUS: `approved` — 2026-11-25
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / 2026-11-25 — *"setuju semua sesuai rekomendasi, lanjut plan-module-delivery"* — atas keempat kontrak `S20-1` dan keenam butir `02-backend-architecture.md` 33.10 |
> | `input_revision` | decisions **rev 143**; `LAB-RCG-001` **rev 14** bagian 0I; `LAB-DA-001` **rev 12** bagian A9; `02-backend-architecture.md` **rev 24** bagian 33; capability map **rev 10** |
> | Keputusan | `LAB-DEC-251`..`LAB-DEC-277` (tanpa `LAB-DEC-255`, superseded) |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A9.15) |
> | Sifat | **Aditif**: dua endpoint baru; ruas **opsional** baru pada dua permintaan pembuatan pesanan; ruas baru pada respons detail, daftar pantau, dan kiosk; satu nilai enum `LabDateCategory` baru; satu parameter query baru. **Nol** perubahan perilaku bagi pemanggil yang tidak mengirim ruas baru |
> | Migration | Satu — kolom `LabOrder.PlannedDate` dan tabel `LabOrderReschedule` (`02-backend-architecture.md` 33.7) |
> | Permission | Satu aksi baru — `LAB-PERM-v1` revision 18 |
> | Yang wajib disetujui tersendiri | Enam butir `02-backend-architecture.md` 33.10 |

### 45.1 Kenapa amandemen ini ada

Pemilik modul memutuskan penjadwalan ulang pemeriksaan Laboratorium pada amendment pass putaran 32 dan closure pass
putaran 33 (BR-157): pesanan memperoleh **tanggal rencana pemeriksaan**, dan petugas berwenang dapat **memindahkannya**
ke hari lain sebelum sampel diambil, beralasan, tanpa membatalkan pesanan (`LAB-DEC-252`). Daftar Pasien Lab menampilkan
rencana hari ini dan pesanan yang terlewat (`LAB-DEC-258`, `260`); kiosk menampilkan tanggalnya tanpa menolak
(`LAB-DEC-266`).

**Contoh alur.** Gula Darah Puasa `LAB-RSMMC-900031` (nomor samaran) direncanakan Senin 2 Desember 2026. Senin 07.40 WIB
Gilang memanggil `PUT /lab-orders/{id}/reschedule` dengan `{"plannedDate":"2026-12-03","reason":"pasien belum puasa","version":4}`
→ `200`; detail pesanan kini `plannedDate: "2026-12-03"`, `rescheduleCount: 1`; Daftar Pasien Lab Senin tidak lagi
memuatnya, daftar Selasa memuatnya.

### 45.2 `[Tags("Health Services / Laboratory Management / Lab Order")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-orders`
Contract version: `LAB-API-v1` `r50` — status `approved` 2026-11-25

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `PUT` | `/{id:guid}/reschedule` | Memindahkan tanggal rencana pesanan ke tanggal lain, beralasan; status pesanan tidak berubah | `LabOrder : Reschedule` | `RescheduleLabOrderRequest` | `ApiResponse<LabOrderDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/reschedules` | Riwayat jadwal ulang satu pesanan, terbaru di atas | `LabOrder : Read` | - | `ApiResponse<List<LabOrderRescheduleResponse>>` | **Rencana (belum tersedia)** |

**`RescheduleLabOrderRequest`** (jenis *Status*)

| Ruas | Tipe | Wajib | Batas / validasi | Contoh |
|---|---|:---:|---|---|
| `plannedDate` | `DateOnly` (`yyyy-MM-dd`) | Ya | ≥ hari ini WIB (`VAL-157`); ≠ tanggal rencana saat ini (`VAL-158`) | `"2026-12-03"` |
| `reason` | `string` | Ya (penjaga layanan, tanpa `[Required]` — pola `CancelLabOrderRequest`) | `[MaxLength(1000)]`; tidak boleh kosong atau hanya spasi (`VAL-159`); disimpan sesudah di-*trim* | `"pasien belum puasa"` |
| `version` | `int?` | Tidak | Bila dikirim dan ≠ `LabOrder.Version` → `409` (`VAL-165`) — disetujui 33.10 no. 2 | `4` |

**`LabOrderRescheduleResponse`** (jenis *Response*)

| Ruas | Tipe | Arti |
|---|---|---|
| `id` | `Guid` | Identitas peristiwa |
| `previousPlannedDate` | `DateOnly` | Tanggal sebelum dipindah |
| `newPlannedDate` | `DateOnly` | Tanggal sesudah dipindah |
| `reason` | `string` | Alasan apa adanya |
| `actorUserId` | `Guid` | Pelaku |
| `actorName` | `string?` | Nama pelaku — jalur nama pelaku `r48` |
| `occurredAt` | `DateTime` (UTC) | Waktu jadwal ulang |

**Kode status `PUT /{id}/reschedule`** — urutan penjaga: pesanan ada → izin → versi → kelayakan (urutan 33.4) → isi.

| Kode | Kapan | Yang dibaca pengguna |
|---|---|---|
| `200` | Tanggal berganti, satu peristiwa tertulis | Detail pesanan terbaru |
| `400` | Badan permintaan tidak terbaca, `plannedDate` tidak ada atau bukan tanggal, `reason` > 1000 karakter (`VAL-156`) | Pesan pengikatan bawaan |
| `403` | Tidak memegang `LabOrder : Reschedule` | *Akses ditolak* |
| `404` | Pesanan tidak ada atau terhapus | *Pesanan laboratorium tidak ditemukan.* |
| `409` | Versi berbeda (`VAL-165`); pesanan bertaut MCU (`VAL-164`); status tidak dalam jendela (`VAL-160`); sampel sudah diambil atau ditolak (`VAL-161`); kunjungan selesai (`VAL-162`); CITO aktif (`VAL-163`); balapan simpan | Pesan `BlockReason` yang sama dengan penanda layar (`INV-67`) |
| `422` | Tanggal lampau (`VAL-157`); tanggal sama (`VAL-158`); alasan kosong (`VAL-159`) | Pesan aturan |

**Contoh penolakan.** Kolesterol yang wadahnya `Collected` pukul 07.15 → `409` *"Sampel sudah diambil; batalkan wadah atau
ambil ulang lebih dulu."*; tanggal tetap, nol peristiwa. Gula Darah Puasa dipindah ke kemarin → `422` *"Tanggal rencana
tidak boleh sebelum hari ini."*

**Kode status `GET /{id}/reschedules`:** `200` (daftar, boleh kosong); `403`; `404`.

### 45.3 Perluasan respons detail pesanan

`GET /{id:guid}` → `LabOrderDetailResponse` memperoleh ruas baru (aditif):

| Ruas | Tipe | Arti | Contoh |
|---|---|---|---|
| `plannedDate` | `DateOnly` | Tanggal rencana pemeriksaan | `"2026-12-03"` |
| `rescheduleCount` | `int` | Jumlah peristiwa jadwal ulang | `1` |
| `isOverdue` | `bool` | Penanda *Terlewat* (`LAB-DC-069`) | `false` |
| `overdueDays` | `int` | Hari sejak tanggal rencana bila terlewat, selain itu `0` | `0` |
| `canReschedule` | `bool` | Kelayakan jadwal ulang (`LAB-DC-068`) — **bukan** izin | `true` |
| `rescheduleBlockReasonCode` | `string?` | `McuLinked`, `StatusNotEligible`, `SampleTaken`, `EncounterClosed`, `ActiveCito`; kosong bila layak | `null` |
| `rescheduleBlockReason` | `string?` | Pesan bagi pengguna, sama persis dengan pesan `409` | `null` |

### 45.4 Perluasan permintaan pembuatan pesanan

| Endpoint | DTO | Ruas baru | Aturan |
|---|---|---|---|
| `POST /` | `CreateLabOrderRequest` | `plannedDate` `DateOnly?` — opsional | Kosong → hari ini WIB; lampau → `422` (`VAL-166`) |
| `POST /by-examinations` | `CreateLabOrderByExaminationsRequest` | `plannedDate` `DateOnly?` — opsional; berlaku bagi **setiap** pesanan hasil pemecahan per disiplin | Sama |

**Pemanggil yang ada tidak berubah perilaku**: layar dokter poli, IGD, Rawat Inap, MCU, dan layar Lab sendiri tidak
mengirim ruas ini → pesanan lahir bertanggal rencana hari ini. Pemakaiannya di layar dokter = `S20-2` (`LAB-COORD-023`).

### 45.5 `[Tags("Health Services / Laboratory Management / Lab Monitoring")]` — perluasan

Base URL: `api/v1/health-services/laboratory-management/lab-monitoring`
Contract version: `LAB-API-v1` `r50` — status `approved` 2026-11-25

| Method | Path | Perubahan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/clinical-pathology`, `/anatomic-pathology`, `/microbiology` | Query dan baris diperluas (di bawah) | Tidak berubah | **Rencana (belum tersedia)** — perluasan |

**`LabMonitoringQuery`**

| Ruas | Perubahan | Aturan | Contoh |
|---|---|---|---|
| `dateCategory` | Nilai baru **`PlannedDate`** (= 4) — `startDate`/`endDate` dibandingkan dengan tanggal rencana | Kosong tetap `OrderDate` (`LAB-DEC-277`) | `PlannedDate` |
| `includeOverdue` | **Baru**, `bool`, bawaan `false` | Hanya berlaku bila `dateCategory=PlannedDate`: hasil = rencana dalam periode **ditambah** pesanan *Terlewat* dengan tanggal rencana sebelum `startDate`. Diabaikan pada kategori lain — disetujui 33.10 no. 6 | `true` |

**`LabMonitoringItemResponse`** memperoleh `plannedDate`, `isOverdue`, `overdueDays`, `canReschedule`,
`rescheduleBlockReasonCode`, `rescheduleBlockReason` — arti sama dengan 45.3.

**Contoh.** Rabu 4 Desember, layar daftar kerja memanggil `?dateCategory=PlannedDate&startDate=2026-12-04&endDate=2026-12-04&includeOverdue=true`
→ pesanan bertanggal rencana 4 Desember **ditambah** Profil Lipid bertanggal 2 Desember yang belum diambil sampelnya
(`isOverdue: true`, `overdueDays: 2`). Menu Hasil dan Riwayat memanggil tanpa `dateCategory` → perilaku `OrderDate` seperti
sebelumnya.

### 45.6 Perluasan kiosk

`GET /lab-orders/kiosk/pending-by-patient/{patientId}` (`KioskReadPolicy`, tidak berubah) → `LabKioskPendingOrderItemResponse`
memperoleh:

| Ruas | Tipe | Arti |
|---|---|---|
| `plannedDate` | `DateOnly` | Tanggal rencana pesanan |
| `isEarly` | `bool` | `plannedDate` > hari ini WIB |
| `isOverdue` | `bool` | Penanda *Terlewat* |

**Tidak** memuat alasan maupun riwayat. Kiosk tetap **nol tulis** dan **tidak menolak** (`LAB-DEC-266`).

### 45.7 Kompatibilitas

| Perubahan | Dampak pada pemanggil yang ada |
|---|---|
| Ruas respons baru (detail, daftar pantau, kiosk) | Nol — ruas tambahan diabaikan pemanggil lama |
| `plannedDate` opsional pada pembuatan pesanan | Nol — tidak dikirim = hari ini |
| Nilai enum `LabDateCategory.PlannedDate` | Nol bagi pemanggil yang tidak mengirimnya; nilai kosong tetap `OrderDate` |
| `includeOverdue` | Nol — bawaan `false` |
| Dua endpoint baru | Aditif |
| Kolom `PlannedDate` NOT NULL | Kode lama yang membuat pesanan **gagal** bila migration diterapkan tanpa kode baru — rilis bersama (`02-backend-architecture.md` 33.7) |

### 45.8 Traceability `r50`

| Butir | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| `PUT {id}/reschedule` | `LAB-DEC-252`, `254`, `256`, `257`, `261`, `264`, `270`..`272`, `275`, `276` | `INV-61`..`INV-66`, `INV-69` | `AC-338`, `AC-340`..`AC-343`, `AC-347`..`AC-350`, `AC-355` |
| `GET {id}/reschedules`, `rescheduleCount` | `LAB-DEC-268` | `LAB-DC-067` | `AC-349`, `AC-352` |
| `canReschedule` + alasan | `LAB-DEC-273` | `INV-67` | `AC-353` |
| `plannedDate` pada pembuatan | `LAB-DEC-253`, `263`, `269` | `INV-68` | `AC-339` |
| `dateCategory=PlannedDate`, `includeOverdue`, `isOverdue` | `LAB-DEC-258`, `260`, `277` | `LAB-DC-069` | `AC-344`, `AC-346`, `AC-356` |
| Kiosk | `LAB-DEC-266` | A9.11 | `AC-351` |

## 46. Amandemen `r51` — Penyerahan hasil Laboratorium kepada pasien (`S17-1`), 2026-11-27

> ### ✅ STATUS: `approved` — 2026-11-27
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-11-27** — *"Setujui semua (Recommended)"* atas pertanyaan persetujuan sesudah *"lanjutkan"* — keempat kontrak `S17-1`, kedua belas butir `02-backend-architecture.md` 34.10, dan butir frontend F-1 (a)/F-2 (a) |
> | `input_revision` | decisions **rev 147**; `LAB-RCG-001` **rev 16** bagian 0J; `LAB-DA-001` **rev 13** bagian A10; `02-backend-architecture.md` **rev 26** bagian 34; capability map **rev 11** |
> | Keputusan | `LAB-DEC-278`..`LAB-DEC-298`; `LAB-DEC-139`, `140`, `182`..`185` sebagaimana diamandemen |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A10.15) |
> | Sifat | **Aditif**: dua belas endpoint baru dalam dua grup baru; lima ruas baru pada baris daftar pantau. **Nol** perubahan perilaku bagi pemanggil yang ada. `PUT /lab-orders/{id}/complete` **tidak berubah bentuk** — ia memicu terbit versi 1 sesudah commit |
> | Migration | Satu — enam tabel baru (`02-backend-architecture.md` 34.7) |
> | Permission | Lima aksi baru — `LAB-PERM-v1` revision 19 |
> | Yang wajib disetujui tersendiri | Dua belas butir `02-backend-architecture.md` 34.10 |

### 46.1 Kenapa amandemen ini ada

Pemilik modul membuka penahan `BE-LAB-41` pada putaran 34–36: hasil final satu nomor order Patologi Klinik atau
Mikrobiologi diserahkan kepada pasien lewat **WhatsApp manual berbantu**, **cetak**, atau **unduh** — ketiganya lewat
**satu gerbang** (`LAB-DEC-139`); dokumennya PDF **berversi** ber-QR yang diarsip (`LAB-DEC-284`, `289`); setiap upaya
kirim dicatat *Terkirim* atau *Gagal* (`LAB-DEC-283`); gerbang terbuka hanya sesudah disiplin **diaktifkan** Kepala
Instalasi dan, bagi pemeriksaan sensitif, sesudah **persetujuan kedua** (`LAB-DEC-293`..`297`).

**Contoh alur.** Order `LAB-RSMMC-900040` (samaran) *Selesai* 10.05 → versi 1 terbit. Gilang membuka Hasil dan Riwayat:
baris memuat `patientDeliveryAvailable: true`, `patientResultSentCount: 0`. Ia memanggil
`GET …/by-order/{id}/whatsapp-preparation` → nomor `6281234567890` dan teks pesan; `GET …/versions/1/whatsapp-file` →
PDF bersandi; mengirim dari WhatsApp resmi; lalu `POST …/by-order/{id}/deliveries`
`{"versionNumber":1,"outcome":"Sent","clientRequestId":"7b0c…"}` → `201`. Baris kini `patientResultSentCount: 1`.

### 46.2 `[Tags("Health Services / Laboratory Management / Lab Patient Result")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-patient-results`
Contract version: `LAB-API-v1` `r51` — status `approved` 2026-11-27

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/by-order/{labOrderId:guid}` | Ringkasan dokumen hasil pasien satu order: versi, gerbang, angka terkirim, *Perlu kirim ulang*, riwayat kirim dan persetujuan. Menerbitkan versi 1 bila order *Selesai* dan belum ada | `LabExamination : Read` | - | `ApiResponse<LabPatientResultSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}/preview` | PDF *Preview* bertanda air *BELUM FINAL — bukan untuk pasien*, tanpa QR; tidak melewati gerbang | `LabExamination : Read` | - | `application/pdf` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/file` | PDF versi dari arsip — tanpa sandi, dikunci dari pengeditan — untuk cetak atau unduh | `LabPatientResult : Print` | Query `purpose` = `print` \| `download` (wajib) | `application/pdf` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}/whatsapp-preparation` | Nomor tujuan ternormalkan, teks pesan, nomor versi, dan nama berkas untuk membuka WhatsApp | `LabPatientResult : Send` | - | `ApiResponse<LabPatientResultWhatsAppPreparationResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/whatsapp-file` | Salinan PDF versi **bersandi** tanggal lahir `HHBBTTTT`; tidak disimpan | `LabPatientResult : Send` | - | `application/pdf` | **Rencana (belum tersedia)** |
| `POST` | `/by-order/{labOrderId:guid}/deliveries` | Mencatat hasil satu upaya kirim manual: *Terkirim* atau *Gagal* beralasan | `LabPatientResult : Send` | `RecordLabPatientResultDeliveryRequest` | `ApiResponse<LabPatientResultDeliveryResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/approvals` | Menyetujui atau menolak (beralasan) penyerahan versi yang memuat pemeriksaan sensitif | `LabPatientResult : Approve` | `DecideLabPatientResultApprovalRequest` | `ApiResponse<LabPatientResultApprovalResponse>` | **Rencana (belum tersedia)** |

**Kode status.**

| Endpoint | `200` | `201` | `403` | `404` | `409` | `422` |
|---|---|---|---|---|---|---|
| Ringkasan | Selalu, termasuk gerbang tertutup (alasan di respons) | — | Tanpa izin | Order tidak ada | — | — |
| *Preview* | PDF | — | Tanpa izin | Order tidak ada | `VAL-180` | — |
| Berkas versi | PDF | — | Tanpa izin | Order/versi tidak ada | `VAL-167`, `VAL-170` | `purpose` kosong/tidak dikenal |
| Persiapan WhatsApp | Data | — | Tanpa izin | Order tidak ada | `VAL-167`, `VAL-168`, `VAL-169` | — |
| Berkas WhatsApp | PDF | — | Tanpa izin | Order/versi tidak ada | `VAL-167`..`VAL-170` | — |
| Catat kirim | `clientRequestId` sama + isi sama (`VAL-172`) | Baris baru | Tanpa izin | Order tidak ada | `VAL-167`..`VAL-170`, `VAL-172` | `VAL-171`, `VAL-172` |
| Persetujuan | — | Baris baru | Tanpa izin | Order/versi tidak ada | `VAL-170`, `VAL-173`, `VAL-174`, `VAL-176`, `VAL-177` | `VAL-175` |

Respons `409` membawa `code` (kode gerbang 34.4 atau kode `VAL`) dan `message` berbahasa Indonesia.

**`LabPatientResultSummaryResponse`** (jenis *Response*)

| Ruas | Tipe | Isi | Contoh |
|---|---|---|---|
| `labOrderId` | `Guid` | — | — |
| `discipline` | `string` | `ClinicalPathology` / `Microbiology` / `AnatomicPathology` | `"ClinicalPathology"` |
| `currentVersion` | `LabPatientResultVersionResponse?` | Versi berlaku; `null` bila belum terbit | — |
| `versions` | `List<LabPatientResultVersionResponse>` | Seluruh versi, terbaru di atas | — |
| `gate` | `LabPatientDeliveryGateResponse` | `canDeliver`, `blockReasonCode`, `blockReason` (34.4) | `{"canDeliver":false,"blockReasonCode":"DeliveryNotActivated","blockReason":"Penyerahan hasil ke pasien belum diaktifkan untuk Patologi Klinik."}` |
| `requiresSensitiveApproval` | `bool` | Order memuat pemeriksaan sensitif tak-batal | `false` |
| `sentCount` | `int` | Jumlah catatan *Terkirim* seluruh versi (`INV-76`) | `1` |
| `needsResend` | `bool` | *Perlu kirim ulang* (`INV-76`) | `false` |
| `destinationMasked` | `string?` | Nomor ternormalkan tersamar (34.10 no. 10); `null` bila kosong/tidak valid | `"6281****7890"` |
| `deliveries` | `List<LabPatientResultDeliveryResponse>` | Terbaru di atas | — |
| `approvals` | `List<LabPatientResultApprovalResponse>` | Terbaru di atas | — |

**`LabPatientResultVersionResponse`**: `versionNumber` (`int`), `documentNumber` (`string`, mis. `"PK-26-000123-V1"`),
`status` (`Current`/`Superseded`), `issuedAt` (`DateTime`, UTC), `supersededAt` (`DateTime?`). **Token tidak pernah
dikirim** ke layar.

**`LabPatientResultWhatsAppPreparationResponse`**: `versionNumber` (`int`), `destination` (`string`, utuh,
`"6281234567890"`), `messageText` (`string`, teks 34.10 no. 9), `fileName` (`string`, `"PK-26-000123-V1.pdf"`).
Sandi **tidak** dikirim.

**`RecordLabPatientResultDeliveryRequest`** (jenis *Create*)

| Ruas | Tipe | Wajib | Batas / validasi | Contoh |
|---|---|:---:|---|---|
| `versionNumber` | `int` | Ya | Versi berlaku (`VAL-170`) | `1` |
| `outcome` | `string` enum `Sent` \| `Failed` | Ya | `VAL-171` | `"Sent"` |
| `failureReason` | `string?` enum `NotRegisteredOnWhatsApp` \| `PatientRefused` \| `Other` | Bila `Failed` | Wajib bila `Failed`, dilarang bila `Sent` (`VAL-171`) | `null` |
| `failureNote` | `string?` | Bila `Other` | `[MaxLength(500)]`, di-*trim*, tidak boleh kosong bila `Other` (`VAL-171`) | `null` |
| `clientRequestId` | `Guid` | Ya | Bukan `Guid.Empty`; unik (`VAL-172`) | `"7b0c2d4e-…"` |

**`LabPatientResultDeliveryResponse`**: `id`, `versionNumber`, `channel` (`WhatsAppManual`), `outcome`,
`failureReason`, `failureNote`, `destinationMasked` (snapshot **tersamar** bagi setiap pembaca — 34.10 no. 10),
`recordedByName`, `recordedAt`.

**`DecideLabPatientResultApprovalRequest`** (jenis *Status*)

| Ruas | Tipe | Wajib | Batas / validasi | Contoh |
|---|---|:---:|---|---|
| `decision` | `string` enum `Approved` \| `Rejected` | Ya | `VAL-177` | `"Approved"` |
| `reason` | `string?` | Bila `Rejected` | `[MaxLength(1000)]`, di-*trim*; wajib bila `Rejected` (`VAL-175`) | `null` |

**`LabPatientResultApprovalResponse`**: `id`, `versionNumber`, `decision`, `reason`, `decidedByName`, `decidedAt`.

### 46.3 `[Tags("Health Services / Laboratory Management / Lab Patient Delivery Setting")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-patient-delivery-settings`
Contract version: `LAB-API-v1` `r51` — status `approved` 2026-11-27

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Keadaan aktivasi PK dan Mikrobiologi (aktif/nonaktif, perubahan terakhir) dan daftar pemeriksaan sensitif | `LabPatientDeliverySetting : Read` | - | `ApiResponse<LabPatientDeliverySettingResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{discipline}/activation` | Mengaktifkan atau menonaktifkan penyerahan hasil ke pasien untuk satu disiplin, beralasan | `LabPatientDeliverySetting : Update` | `ChangeLabPatientDeliveryActivationRequest` | `ApiResponse<LabPatientDeliverySettingResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{discipline}/activation-history` | Jejak perubahan aktivasi satu disiplin, terbaru di atas | `LabPatientDeliverySetting : Read` | - | `ApiResponse<List<LabPatientDeliveryActivationResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/sensitive-procedures` | Menandai satu jenis pemeriksaan sebagai sensitif | `LabPatientDeliverySetting : Update` | `AddLabSensitiveProcedureRequest` | `ApiResponse<LabSensitiveProcedureResponse>` | **Rencana (belum tersedia)** |
| `DELETE` | `/sensitive-procedures/{id:guid}` | Mencabut penanda sensitif, beralasan | `LabPatientDeliverySetting : Update` | `RemoveLabSensitiveProcedureRequest` (body) | `ApiResponse<object>` | **Rencana (belum tersedia)** |

`{discipline}` = `ClinicalPathology` atau `Microbiology`; `AnatomicPathology` → `422` (`VAL-178`).

**`ChangeLabPatientDeliveryActivationRequest`** (jenis *Status*)

| Ruas | Tipe | Wajib | Batas / validasi | Contoh |
|---|---|:---:|---|---|
| `enabled` | `bool` | Ya | ≠ keadaan kini (`VAL-178`) | `true` |
| `reason` | `string` | Ya | `[MaxLength(500)]`, di-*trim*, tidak kosong (`VAL-178`) | `"Konfirmasi Kepala Instalasi LAB-SIGN-002 tanggal 1 Desember 2026"` |
| `sensitiveListConfirmed` | `bool` | Bila `enabled = true` | Harus `true` saat mengaktifkan — penegasan daftar sensitif sudah ditetapkan, termasuk bila kosong (`VAL-178`) | `true` |

**`LabPatientDeliverySettingResponse`**: `disciplines` (`List` berisi `discipline`, `enabled`, `changedAt`,
`changedByName`, `reason`), `sensitiveProcedures` (`List<LabSensitiveProcedureResponse>`),
`verificationBaseUrlConfigured` (`bool`).

**`AddLabSensitiveProcedureRequest`**: `procedureId` (`Guid`, wajib, `VAL-179`), `note` (`string?`, maks. 500).
**`RemoveLabSensitiveProcedureRequest`**: `reason` (`string`, wajib, maks. 500, `VAL-179`).
**`LabSensitiveProcedureResponse`**: `id`, `procedureId`, `procedureCode`, `procedureName`, `note`, `markedByName`,
`markedAt`.

**Kode status.** `GET` → `200`/`403`. `PUT` → `200`; `403`; `409` bila keadaan sama atau `VerificationBaseUrl` kosong
saat mengaktifkan; `422` alasan/penegasan/disiplin. `POST` → `201`; `403`; `404` jenis pemeriksaan tidak ada; `409`
sudah ditandai. `DELETE` → `200`; `403`; `404`; `422` alasan kosong.

### 46.4 `[Tags("Health Services / Laboratory Management / Lab Monitoring")]` — perluasan

Tiga endpoint daftar pantau (`clinical-pathology`, `microbiology`, `anatomic-pathology`) — **nol parameter baru**.
`LabMonitoringItemResponse` memperoleh:

| Ruas | Tipe | Isi | Contoh |
|---|---|---|---|
| `patientResultSentCount` | `int` | Jumlah catatan *Terkirim* (`INV-76`); `0` bila belum ada dokumen | `1` |
| `patientResultNeedsResend` | `bool` | *Perlu kirim ulang* | `false` |
| `patientDeliveryAvailable` | `bool` | Gerbang terbuka (34.4, syarat 1–5) — **tanpa** penjaga nomor/tanggal lahir | `true` |
| `patientDeliveryBlockReasonCode` | `string?` | Kode 34.4 | `null` |
| `patientDeliveryBlockReason` | `string?` | Pesan 34.4 | `null` |

Ruas diproyeksikan di dalam kueri daftar yang sama; daftar **tidak** menerbitkan versi (penerbitan hanya oleh
`complete` dan pembaca dokumen) — order *Selesai* tanpa versi tampil `DocumentNotReady` sampai dibuka.

### 46.5 Kompatibilitas

| Pemanggil | Dampak |
|---|---|
| FE Hasil dan Riwayat | Kolom *Terkirim ke Pasien* membaca `patientResultSentCount` menggantikan teks statis *Belum Terkirim*; aksi *Kirim Hasil ke Pasien* memakai ruas gerbang |
| FE halaman hasil | *Preview Hasil*/*Print Hasil* memakai `preview` dan `file?purpose=print` |
| `PUT /lab-orders/{id}/complete` | Bentuk dan kode status **tidak berubah**; terbit versi terjadi sesudah commit dan kegagalannya tidak memengaruhi respons |
| Ruas `deliveryBlockedReason` per pemeriksaan (`CAP-P34-06`) | **Tetap** apa adanya — alasan per pemeriksaan; gerbang per order ada di ruas baru. Tidak dihapus |
| Kiosk, pemanggil luar | Nol perubahan |

### 46.6 Traceability `r51`

| Butir kontrak | Keputusan | Arsitektur domain | AC |
|---|---|---|---|
| Ringkasan, versi, terbit | `LAB-DEC-284`, `289` | `INV-70`..`72` | `AC-366` |
| Gerbang dan alasannya | `LAB-DEC-139`, `287`, `288`, `293`..`297` | `INV-73` | `AC-357`, `AC-365`, `AC-370`, `AC-373` |
| *Preview* | `LAB-DEC-287` | `LAB-DC-082` | `AC-358` |
| Berkas cetak/unduh | `LAB-DEC-185`, `287` | `INV-78`, `INV-81` | `AC-367` |
| Persiapan dan berkas WhatsApp | `LAB-DEC-279`, `282`, `290`, `292` | `INV-77`, `INV-78` | `AC-359`, `AC-367`, `AC-369` |
| Catat kirim | `LAB-DEC-281`, `283` | `INV-75` | `AC-360`, `AC-361`, `AC-362` |
| Persetujuan | `LAB-DEC-182`, `297` | `INV-74` | `AC-373`..`AC-375` |
| Aktivasi, daftar sensitif | `LAB-DEC-294`..`296` | `INV-80` | `AC-370`..`AC-372` |
| Daftar pantau | `LAB-DEC-066`, `283`, `285`, `298` | `INV-76` | `AC-360`, `AC-363`, `AC-376` |
| Token, QR | `LAB-DEC-140`, `184`, `291` | `INV-79` | `AC-368` |

## 47. Amandemen `r52` — Validasi dan rilis Patologi Anatomi (`S4e`), 2026-12-10

> ### ✅ STATUS: `approved` — 2026-12-10
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-10** — *"Setujui semua (Recommended)"* atas kontrak `S4e` beserta sepuluh butir `02-backend-architecture.md` 36.10 dan butir `F22-1`..`F22-6`; 36.10 butir 7: tingkat temuan **tidak dicetak**; butir 8: tambah pemeriksaan sesudah rilis **ditolak** (`LAB-DEC-324`); migration boleh dibuat dan diterapkan ke devYoga |
> | `input_revision` | decisions **rev 153** (`LAB-DEC-318`..`323`, BR-160; `LAB-DEC-174`); `LAB-DA-001` **rev 14** A11; `02-backend-architecture.md` **rev 30** bagian 36; `03-frontend-architecture.md` rev 22 |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A11.14); pemakaian nyata tertahan `LAB-SIGN-002`, `LAB-REQ-027`, `LAB-REQ-028` |
> | Sifat | **Aditif**, dengan empat perubahan perilaku yang disengaja (47.8) |
> | Migration | Satu — `AddLabPathologyReportSignOff` (`02-backend-architecture.md` 36.6) |
> | Permission | **Nol aksi baru** — `LAB-PERM-v1` revision 21 hanya memetakan tiga aksi `LabExaminationResult` ke endpoint PA |
> | Yang wajib disetujui tersendiri | Sepuluh butir `02-backend-architecture.md` 36.10 dan enam butir `F22-*` frontend |

### 47.1 Kenapa amandemen ini ada

Laporan PA berhenti di Final sejak `r25`: patolog selesai menulis, tetapi tidak seorang pun dapat menyatakannya sah, dan
order PA tidak pernah dapat diselesaikan (`F40-3`). Pemilik modul membuka `S4e` pada putaran 40. Aturannya `LAB-DEC-174`
sebagaimana ditajamkan `LAB-DEC-319`: **penulis boleh memvalidasi**, **rilis oleh Sp.PA lain tanpa jalur pengecualian**,
analis tidak pernah.

**Contoh alur.** Laporan pesanan `LAB-RSMMC-900061` (samaran) Final 10.40 oleh Sp.PA A.
`POST …/lab-orders/{id}/pathology-report/validate` oleh A → `200`, `resultStatus: "Validated"`. `POST …/release` oleh A →
`422` `VAL-186`. `POST …/release` oleh Sp.PA B → `200`, `resultStatus: "Released"`; kedua pemeriksaan pesanan itu kini
`isReleased: true`; rekam medis bertambah satu dokumen `PathologyAnatomyResult`.

### 47.2 `[Tags("Health Services / Laboratory Management / Lab Pathology Report")]` — endpoint baru dan yang berubah

Base URL: `api/v1/health-services/laboratory-management/lab-orders`
Contract version: `LAB-API-v1` `r52` — status `approved` 2026-12-10

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{labOrderId:guid}/pathology-report/validate` | Menyatakan laporan PA yang sudah Final **benar** | `LabExaminationResult : Validate` | — (tanpa body) | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{labOrderId:guid}/pathology-report/release` | Merilis laporan tervalidasi; **sekaligus** menstempel rilis setiap pemeriksaan terhitung pesanan dan mendaftarkan satu dokumen rekam medis | `LabExaminationResult : Release` | — (tanpa body; body berisi alasan pengecualian ditolak `VAL-184`) | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{labOrderId:guid}/pathology-report/return` | Mengembalikan laporan tervalidasi yang **belum** dirilis kepada penulis; laporan kembali Draft | `LabExaminationResult : Return` | `LabResultReturnRequest` (`r34` 29.3) | `ApiResponse<LabPathologyReportResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{labOrderId:guid}/pathology-report` | Tetap — kini ditolak bila laporan *Tervalidasi* (`VAL-181`) atau *Dirilis* (`VAL-182`) | `LabExamination : Update` | Tetap | Tetap + ruas 47.3 | Sudah ada — **penjaga bertambah** |
| `POST` | `/{labOrderId:guid}/pathology-report/reopen` | Tetap — kini ditolak bila *Tervalidasi* (`VAL-181`) atau *Dirilis* (`VAL-182`) | `LabExamination : Update` | Tetap | Tetap + ruas 47.3 | Sudah ada — **penjaga bertambah** |
| `GET` | `/{labOrderId:guid}/pathology-report` | Tetap — ruas bertambah (47.3) | `LabExamination : Read` | — | Tetap + ruas 47.3 | Sudah ada — **diperbarui** |

**Kode status:**

| Kode | Kapan | Yang dibaca petugas |
|---|---|---|
| `200` | Berhasil | — |
| `403` | (a) Tanpa aksi jabatan. (b) Memegangnya tetapi **tidak ditunjuk** kode PA pada kredensial Human Resource (`VAL-128`, `VAL-138`) | Pesan menyebut sebab dan disiplin *Patologi Anatomi* |
| `404` | Pesanan atau alasan tidak ditemukan | Data tidak ditemukan |
| `409` | Sudah divalidasi (`VAL-125`); sudah dirilis (`VAL-133`, `VAL-182`); disunting/dibuka kembali sesudah validasi (`VAL-181`); bentrok `Version` | Pesan per aturan `LAB-VAL-v1` `r24` |
| `422` | Bukan PA (`VAL-92`); batal (`VAL-127`); belum Final (`VAL-183`); belum divalidasi saat rilis/kembalikan (`VAL-133`, `VAL-134`); body pengecualian (`VAL-184`); penulis tak tercatat (`VAL-185`); perilis merangkap (`VAL-186`); alasan tidak sah (`VAL-135`); pendaftaran rekam medis gagal (`VAL-137`) | Pesan per aturan |
| `503` | Data kewenangan Human Resource tidak terbaca | *"Data kewenangan klinis tidak dapat dibaca saat ini. Tindakan tidak dilakukan; coba lagi."* |

### 47.3 Ruas yang bertambah pada `LabPathologyReportResponse`

| Ruas | Tipe | Boleh kosong | Arti |
|---|---|:---:|---|
| `resultStatus` | string | Tidak | Turunan: `NotEntered`, `Draft`, `Final`, `Validated`, `Released` |
| `finalizedByName` | string | Ya | Nama penulis (yang memfinalkan) — baris *Ditulis oleh* |
| `isValidated` | bool | Tidak | `validatedAt` terisi |
| `validatedAt` | DateTime | Ya | — |
| `validatedByUserId` | Guid | Ya | — |
| `validatedByName` | string | Ya | — |
| `validatedByPositionName` | string | Ya | Jabatan saat itu |
| `isReleased` | bool | Tidak | `releasedAt` terisi |
| `releasedAt` | DateTime | Ya | — |
| `releasedByUserId` | Guid | Ya | — |
| `releasedByName` | string | Ya | — |
| `releasedByPositionName` | string | Ya | — |

**Nol** ruas penanda pengecualian — PA tidak punya jalur pengecualian. Contoh sesudah rilis (nama samaran):

```json
{
  "labOrderId": "5b1e0c7a-2d44-4c0e-9a1f-6e2d3c4b5a61",
  "resultStatus": "Released",
  "isFinalized": true,
  "finalizedByName": "dr. Contoh Penulis, Sp.PA",
  "isValidated": true,
  "validatedAt": "2026-12-11T04:00:00Z",
  "validatedByName": "dr. Contoh Penulis, Sp.PA",
  "validatedByPositionName": "Dokter Spesialis Patologi Anatomi",
  "isReleased": true,
  "releasedAt": "2026-12-11T06:00:00Z",
  "releasedByName": "dr. Contoh Perilis, Sp.PA",
  "releasedByPositionName": "Dokter Spesialis Patologi Anatomi"
}
```

### 47.4 `[Tags("Health Services / Laboratory Management / Lab Worklist")]` — antrean validasi

| Method | Path | Perubahan |
|---|---|---|
| `GET` | `/lab-worklists/validation-queue` | `discipline` kini menerima `AnatomicalPathology`; kosong = **ketiga** disiplin. Butir PA = **satu per laporan** |

**`LabValidationQueueItemResponse` — perubahan:**

| Ruas | Perubahan |
|---|---|
| `examinationId` | Kini **boleh kosong** — kosong pada butir PA |
| `pathologyReportId` | **Baru**, Guid, boleh kosong — terisi pada butir PA |
| `procedureName` | Butir PA: nama pemeriksaan terhitung pesanan, dipisah koma, urut pemesanan |
| `discipline` | `AnatomicalPathology` pada butir PA |
| `referenceFlag`, `resultQualifier` | Kosong pada butir PA |
| `finalizedAt`, `validatedAt`, `validatedByName`, `waitingSince` | Dari laporan |

Urutan tetap: cito lebih dulu (pesanan PA cito bila salah satu pemeriksaannya cito), lalu yang paling lama menunggu —
**di atas gabungan** kedua jenis butir.

### 47.5 Perubahan pada jalur yang sudah ada

| Endpoint | Perubahan |
|---|---|
| `POST /lab-examinations/{id}/result/validate`, `/release`, `/return` | Pemeriksaan PA tetap `422` `VAL-126`, bunyi baru: *"Hasil Patologi Anatomi divalidasi dan dirilis lewat laporan Patologi Anatomi."* |
| `GET /lab-examinations/by-order/{labOrderId}/results`, `GET /lab-orders/{id}` | Pemeriksaan PA yang laporannya dirilis bernilai `isReleased: true` beserta pemvalidasi/perilis laporan (stempel) |
| `PUT /lab-orders/{id}/complete` | Tidak berubah bentuk; order PA kini dapat diselesaikan sesudah laporan dirilis. Rincian `VAL-146` bagi baris PA membaca keadaan laporan termasuk *Tervalidasi* |
| `GET /lab-monitoring/anatomic-pathology` | `resultProgress` terisi bagi PA; ruas penyerahan (`patientDeliveryAvailable`, `patientResultSentCount`, …) terisi bagi PA |
| `GET /lab-reports/*` (jumlah, waktu penyelesaian) dan Beranda | PA dihitung; *"belum dapat dihitung"* hilang bagi PA |
| `lab-patient-results/*` (`r51` 46.2) | Order PA dilayani; `VAL-180` *DisciplineNotSupported* bagi PA dicabut |
| `lab-patient-delivery-settings` | Baris PA tampil, bawaan nonaktif; `VAL-178` tidak lagi menolak PA |
| Jalur yang menambah pemeriksaan pada pesanan | Pesanan PA dengan laporan terrilis → `409` `VAL-188` |

**Nilai kabel disiplin PA adalah `AnatomicalPathology`** (nama enum `LabDiscipline`). Tulisan `AnatomicPathology` pada
`r51` 46.2 adalah salah ketik dokumen; kode tidak pernah memakainya.

### 47.6 Akibat rilis di luar Laboratorium

Rilis menambah **satu** baris `MrcClinicalDocumentIntegrity` berjenis `PathologyAnatomyResult`, `DocumentId` = id laporan,
penanda tangan = perilis (`LAB-INT-v1` `r8` `INT-08`). Berkas rekam medis membaca laporan terrilis lewat pembaca Lab
(`INT-RM-10a`) — mengangkat `RM-DEC-058` (`LAB-COORD-025`). Nol pemberitahuan, nol fakta tagihan.

### 47.7 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Tiga endpoint dan ruas baru | Aditif | Nol |
| `examinationId` antrean boleh kosong | Perubahan tipe ruas | Layar Antrean Validasi — membuka per `labOrderId`; diperbarui `F22-3` |
| Simpan/buka kembali laporan ditolak sesudah validasi | Aturan baru | Nol — validasi PA belum pernah ada |
| Pemeriksaan PA `isReleased` bernilai sebenarnya | Perilaku berubah | Laporan, Beranda, Daftar Kerja — memang tujuan `LAB-DEC-322` |
| Disiplin PA di setelan dan dokumen hasil pasien | Perilaku berubah | Setelan Disiplin (`FE-LAB-60`) — menampilkan apa yang dikembalikan backend |

### 47.8 Traceability

| Yang dikontrakkan | Keputusan | Invariant | AC |
|---|---|---|---|
| Validasi laporan | `LAB-DEC-174`, `319` | `INV-82`, `INV-84` | `AC-392`, `AC-393` |
| Rilis laporan + stempel | `LAB-DEC-174`, `319`; BR-160 butir 6 | `INV-83`, `INV-87` | `AC-394`, `AC-396` |
| *Kembalikan* | `LAB-DEC-320` | `INV-85` | `AC-395` |
| Penjaga simpan/buka kembali | BR-160 butir 5 | `INV-85`, `INV-86` | `AC-396` |
| Rekam medis | `LAB-DEC-321` | `INV-87` | `AC-397`, `AC-398` |
| Laporan, Beranda, antrean | `LAB-DEC-322` | — | `AC-399` |
| Penyerahan ke pasien | `LAB-DEC-323` | `INV-70`..`INV-81` | `AC-400`, `AC-401` |
| Pemeriksaan baru sesudah rilis | `LAB-OPEN-058` (arah sementara) | `INV-88` | — |

## 48. Amandemen `r53` — Nilai kritis dan pelaporannya (`S5`), 2026-12-10

> ### ✅ STATUS: `approved` — 2026-12-10
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-10** — *"setujui semua, lanjut plan-module-delivery"* atas kontrak `S5` beserta dua belas butir `02-backend-architecture.md` 37.10 dan butir `F23-1`..`F23-10`; migration **belum** diizinkan (izin tersendiri saat eksekusi) |
> | `input_revision` | decisions **rev 156** (`LAB-DEC-326`..`338`, BR-161 + amandemen putaran 42, `AC-402`..`416`); capability map rev 13; `LAB-DA-001` **rev 15** A12; `02-backend-architecture.md` **rev 31** bagian 37; `03-frontend-architecture.md` rev 23 |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A12.14); go-live tertahan `LAB-OPEN-041`/`046`/`047`, `LAB-SIGN-002`; bagian lonceng `LAB-COORD-026` |
> | Sifat | **Aditif** untuk endpoint baru; **perubahan perilaku** pada empat jalur yang ada (48.8) |
> | Migration | Satu — `AddLabCriticalEventReporting` (`02-backend-architecture.md` 37.6) |
> | Permission | `LAB-PERM-v1` revision 22: tiga resource baru (`LabCriticalEvent`, `LabCriticalSla`, `LabPathologyCriticalCondition`); penyetuju = `LabCriticalBound : Approve` yang ada |
> | Yang wajib disetujui tersendiri | Dua belas butir `02-backend-architecture.md` 37.10 dan butir `F23-*` frontend |

### 48.1 Kenapa amandemen ini ada

Batas kritis PK sudah tersimpan sejak `r4`, tetapi hasil **tidak pernah dinilai** terhadapnya (`F41-1`); Mikrobiologi
menilai per baris tanpa akibat; PA hanya punya tingkat temuan manual. Tidak ada yang memastikan dokter tahu. `LAB-DEC-004`
menuntut pelaporan lima isian; pemilik modul membuka `S5` pada putaran 41 dan menutupnya pada putaran 42.

**Contoh alur (nama samaran).** Analis menyimpan Kalium 7,2 → `PUT …/lab-examinations/{id}/result` → respons
`isCritical: true`, `criticalSource: "ClinicalPathologyNumeric"`. Antrean Validasi menaruhnya teratas. Sp.PK merilis
23.44 → satu kejadian dibuka. Pekerja mengirim lonceng 23.45. Pukul 00.05 analis
`POST …/lab-critical-events/{id}/read-back-report` → `200`, `state: "Resolved"`. `PUT …/lab-orders/{id}/complete` kini
diterima.

### 48.2 `[Tags("Health Services / Laboratory Management / Lab Critical Event")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-critical-events`
Contract version: `LAB-API-v1` `r53` — status `approved` 2026-12-10

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan disiplin, keadaan, urutan, ukuran halaman, sarana pelaporan | `LabCriticalEvent : Read` | — | `ApiResponse<LabCriticalEventFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Hitungan per disiplin: belum tuntas, lewat batas waktu, tereskalasi, tanpa batas waktu, pemberitahuan *GaveUp* | `LabCriticalEvent : Read` | `discipline?` | `ApiResponse<LabCriticalEventSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | **Daftar pantau** berhalaman; bawaan hanya yang belum tuntas | `LabCriticalEvent : Read` | `LabCriticalEventPagedQuery` | `ApiResponse<PagedResult<LabCriticalEventListItemResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian kejadian: tingkat, percobaan, eskalasi, laporan, catatan tambahan | `LabCriticalEvent : Read` | — | `ApiResponse<LabCriticalEventDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}` | Seluruh kejadian satu pesanan (tuntas maupun belum) | `LabCriticalEvent : Read` | — | `ApiResponse<List<LabCriticalEventDetailResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/recipient-options` | Pilihan penerima: penerima utama kejadian, lalu dokter dari `LabConfirmingDoctorResolver`; masing-masing bernomor WhatsApp bila ada | `LabCriticalEvent : Report` | — | `ApiResponse<LabCriticalRecipientOptionsResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/read-back-report` | Mencatat laporan baca ulang; menuntaskan kejadian (dan kejadian sepesanan di `additionalEventIds`) | `LabCriticalEvent : Report` | `RecordLabCriticalReadBackRequest` | `ApiResponse<List<LabCriticalEventDetailResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/read-back-report/addenda` | Menambah catatan tambahan atas laporan | `LabCriticalEvent : Report` | `AddLabCriticalReadBackAddendumRequest` | `ApiResponse<LabCriticalEventDetailResponse>` (`201`) | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/whatsapp-preparation` | Nomor dan teks WhatsApp tanpa data klinis untuk satu dokter | `LabCriticalEvent : Report` | `doctorId` (query) | `ApiResponse<LabCriticalWhatsAppPreparationResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/whatsapp-attempts` | Mencatat hasil WhatsApp manual | `LabCriticalEvent : Report` | `RecordLabCriticalWhatsAppAttemptRequest` | `ApiResponse<LabCriticalEventDetailResponse>` (`201`) | **Rencana (belum tersedia)** |

**`LabCriticalEventPagedQuery`**

| Ruas | Tipe | Bawaan | Arti |
|---|---|---|---|
| `discipline` | `LabDiscipline?` | semua | `ClinicalPathology`, `Microbiology`, `AnatomicalPathology` |
| `state` | string? | `Unresolved` | `Unresolved` (= `Open` ∪ `Overdue` ∪ `Escalated`), `Open`, `Overdue`, `Escalated`, `Resolved`, `All` |
| `search` | string? | — | Nomor order, nomor RM, atau nama pasien |
| `openedFrom`, `openedTo` | DateTime? | — | Rentang saat dibuka |
| `page`, `pageSize`, `sortBy`, `sortDirection` | — | `1`, `20`, `openedAt`, `asc` | Bawaan: paling lama dibuka di atas |

**`LabCriticalEventListItemResponse`** — **tanpa** nilai kritis (daftar pantau dapat tampil di layar bersama)

| Ruas | Tipe | Arti |
|---|---|---|
| `id`, `labOrderId`, `orderNumber` | Guid / string | — |
| `patientName`, `medicalRecordNumber` | string | — |
| `discipline` | string | — |
| `procedureName` | string | Nama pemeriksaan; PA: *Laporan Patologi Anatomi* |
| `openedAt` | DateTime | = saat rilis |
| `minutesSinceOpened` | int | Dihitung saat dibaca |
| `state` | string | `Open`, `Overdue`, `Escalated`, `Resolved` (turunan) |
| `slaConfigured` | bool | `false` → layar menulis *Batas waktu belum disetel* |
| `nextDueAt` | DateTime? | Batas waktu tingkat berikutnya |
| `lastEscalationLevel` | int? | — |
| `notificationGaveUp` | bool | Ada percobaan `GaveUp` |
| `resolvedAt` | DateTime? | `recordedAt` laporan |

**`LabCriticalEventDetailResponse`** = ruas daftar **+**

| Ruas | Tipe | Arti |
|---|---|---|
| `labExaminationId`, `pathologyReportId` | Guid? | Tepat satu terisi |
| `criticalSummary` | string | Ringkasan beku, mis. *"Kalium 7,2 mmol/L — di atas batas kritis 6,5"* — **sensitif** |
| `levels[]` | `{ levelNumber, delayMinutes, dueAt, recipients[] { kind, name } }` | Salinan setelan saat rilis |
| `attempts[]` | `{ id, recipientRole, levelNumber?, recipientName, channel, outcome, attemptCount, lastAttemptAt?, isRead?, readAt?, recordedByName? }` | `isRead`/`readAt` dibaca dari pusat pemberitahuan HR |
| `escalations[]` | `{ levelNumber, dueAt, recordedAt, recipientNames[] }` | — |
| `readBackReport` | objek? | `reporterName`, `reporterPositionName`, `recipientName`, `recipientRole`, `recipientDoctorId?`, `reportedAt`, `recordedAt`, `channel`, `channelNote?`, `readBackConfirmed`, `readBackText` (**sensitif**), `recordingBatchId?` |
| `addenda[]` | `{ content, reason, actorName, recordedAt }` | Urut waktu |
| `canReport` | bool | Pengguna memegang `Report` dan kejadian belum tuntas |

**`RecordLabCriticalReadBackRequest`**

| Ruas | Tipe | Wajib | Ketentuan |
|---|---|:---:|---|
| `recipientDoctorId` | Guid? | Salah satu | Dari `recipient-options` |
| `recipientUserId` | Guid? | Salah satu | Penerima pengguna non-dokter (mis. penerima eskalasi) |
| `recipientName` | string? | Salah satu | Maks 200 — penerima **ketikan** di luar sistem |
| `recipientRole` | string | Ya | Maks 100 — *DPJP*, *Dokter jaga IGD*, *Perawat ruangan* |
| `reportedAt` | DateTime | Ya | ≥ `openedAt`, ≤ sekarang + 1 menit |
| `channel` | `LabCriticalReportChannel` | Ya | `Telephone`, `InPerson`, `Other` |
| `channelNote` | string? | Bila `Other` | Maks 200 |
| `readBackConfirmed` | bool | Ya | Harus `true` |
| `readBackText` | string | Ya | Maks 500 — yang dibacakan penerima |
| `additionalEventIds` | Guid[]? | Tidak | Kejadian lain **sepesanan** yang belum tuntas |

Ruas pelapor **tidak ada** — pelapor selalu akun yang login (`AC-408`). Contoh:

```json
{
  "recipientDoctorId": "0d6f1c2e-6a4b-4f53-9d7e-2c1b0a9e8f71",
  "recipientRole": "DPJP",
  "reportedAt": "2026-12-10T17:05:00Z",
  "channel": "Telephone",
  "readBackConfirmed": true,
  "readBackText": "K 7,2",
  "additionalEventIds": []
}
```

**`AddLabCriticalReadBackAddendumRequest`**: `content` (wajib, maks 1000, sensitif), `reason` (wajib, maks 500).

**`LabCriticalWhatsAppPreparationResponse`**: `doctorName`, `whatsAppNumber`, `messageText`, `whatsAppUrl`
(`https://wa.me/{nomor}?text=…`). **`RecordLabCriticalWhatsAppAttemptRequest`**: `doctorId` (wajib), `outcome`
(`Sent`/`Failed`), `note` (maks 200, tanpa data klinis).

**Kode status:**

| Kode | Kapan |
|---|---|
| `200`/`201` | Berhasil |
| `403` | Tanpa aksi jabatan |
| `404` | Kejadian, dokter, atau pengguna tidak ditemukan |
| `409` | Sudah tuntas (`VAL-191`); catatan tambahan sebelum tuntas (`VAL-197`); bentrok `Version` (`VAL-204`) |
| `422` | `VAL-192`..`VAL-196`, `VAL-197` (isi), `VAL-203` |

### 48.3 `[Tags("Health Services / Laboratory Management / Lab Critical Sla")]` — setelan batas waktu pelaporan kritis

Base URL: `api/v1/health-services/laboratory-management/lab-critical-sla-versions`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Disiplin, status pengajuan, jenis penerima, batas tingkat (1..5) dan menit (1..1440) | `LabCriticalSla : Read` | — | `ApiResponse<…FilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Per disiplin: versi berlaku, versi terjadwal, pengajuan terbuka | `LabCriticalSla : Read` | — | `ApiResponse<…SummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar versi berhalaman | `LabCriticalSla : Read` | `LabCriticalSlaPagedQuery` (`discipline`, `requestStatus`) | `ApiResponse<PagedResult<LabCriticalSlaVersionResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Satu versi beserta tingkat dan penerima | `LabCriticalSla : Read` | — | `ApiResponse<LabCriticalSlaVersionResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mengajukan versi baru satu disiplin (menggantikan seluruh tingkat) | `LabCriticalSla : Update` | `ProposeLabCriticalSlaVersionRequest` | `ApiResponse<LabCriticalSlaVersionResponse>` (`201`) | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | Menyetujui | `LabCriticalBound : Approve` | `DecideLabSafetyProposalRequest` | `ApiResponse<LabCriticalSlaVersionResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | Menolak | `LabCriticalBound : Approve` | `DecideLabSafetyProposalRequest` | idem | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/withdraw` | Menarik pengajuan sendiri | `LabCriticalSla : Update` | — | idem | **Rencana (belum tersedia)** |

**`ProposeLabCriticalSlaVersionRequest`**: `discipline`, `effectiveFrom?`, `proposalReason` (wajib, maks 500),
`retire` (bool — `true` = mengajukan **penghapusan** setelan disiplin, `levels` kosong), `levels[]` { `levelNumber`
1..5 berurutan, `delayMinutes` 1..1440, `recipients[]` { `kind`: `Position`|`User`, `departmentId?`, `positionId?`,
`userId?` } ≥ 1 }. Pilihan departemen, jabatan, dan pengguna memakai endpoint pilihan **admin** berizin yang sudah ada,
bukan `/options` kiosk. **Diganti `r54` bagian 49 (`LAB-DEC-339`):** pilihannya dari `GET /recipient-options` milik
Laboratorium.

**`LabCriticalSlaVersionResponse`**: `id`, `discipline`, `versionNumber`, `changeKind`, `requestStatus`, `effectiveFrom?`,
`effectiveAt?` (= `max(effectiveFrom, decidedAt)`), `effectiveUntil?`, `isInForce`, `isScheduled`, `proposalReason`,
`proposedByName`, `proposedAt`, `decidedByName?`, `decidedAt?`, `decisionNote?`, `levels[]` (dengan `name` penerima).

### 48.4 `[Tags("Health Services / Laboratory Management / Lab Microbiology Critical Rule")]` — tulis menjadi pengajuan

Base URL tetap `…/lab-microbiology-critical-rules`.

| Method | Path | Perubahan | Hak akses |
|---|---|---|---|
| `GET` | `/`, `/{id}` | + ruas pengajuan dan keberlakuan; penyaring `requestStatus`, `inForceOnly` | `LabMicrobiologyCriticalRule : Read` (tetap) |
| `POST` | `/` | Kini **mengajukan** aturan baru (`ChangeKind = Add`); `201` berisi pengajuan *Submitted* | `LabMicrobiologyCriticalRule : Create` (tetap) |
| `PUT` | `/{id}` | Kini **mengajukan penggantian** baris berlaku (`Replace`) | `LabMicrobiologyCriticalRule : Update` (tetap) |
| `DELETE` | `/{id}` | Kini **mengajukan pensiun** (`Retire`); `200` berisi pengajuan | `LabMicrobiologyCriticalRule : Delete` (tetap) |
| `POST` | `/{id}/approve`, `/{id}/reject` | **Baru** | `LabCriticalBound : Approve` |
| `POST` | `/{id}/withdraw` | **Baru** — hanya pengusul | `LabMicrobiologyCriticalRule : Create` |

`LabMicrobiologyCriticalRuleRequest` + `proposalReason` (wajib, maks 500), `effectiveFrom?`. Respons +`requestStatus`,
`changeKind`, `supersedesRuleId?`, `effectiveAt?`, `effectiveUntil?`, `isInForce`, `isScheduled`, `isOrganismOnly`
(antibiotik dan interpretasi kosong → menandai **isolat**, `LAB-DEC-336`), pengusul, pemutus.

### 48.5 `[Tags("Health Services / Laboratory Management / Lab Pathology Critical Condition")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-pathology-critical-conditions`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/filters/metadata`, `/summary` | Pilihan status; jumlah berlaku/terjadwal/terbuka | `LabPathologyCriticalCondition : Read` | **Rencana (belum tersedia)** |
| `GET` | `/` , `/{id:guid}` | Daftar berhalaman, satu baris | `LabPathologyCriticalCondition : Read` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Kondisi **berlaku sekarang** untuk formulir laporan PA | `LabExamination : Read` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mengajukan kondisi baru | `LabPathologyCriticalCondition : Create` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Mengajukan penggantian | `LabPathologyCriticalCondition : Update` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id:guid}` | Mengajukan pensiun | `LabPathologyCriticalCondition : Delete` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve`, `/{id:guid}/reject` | Memutus | `LabCriticalBound : Approve` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/withdraw` | Menarik | `LabPathologyCriticalCondition : Create` | **Rencana (belum tersedia)** |

**`ProposeLabPathologyCriticalConditionRequest`**: `conditionCode` (wajib, maks 30, unik di antara yang berlaku dan
diajukan), `name` (wajib, maks 200), `description?` (maks 500), `proposalReason` (wajib), `effectiveFrom?`.

### 48.6 Batas kritis PK — perubahan pada endpoint yang ada

| Endpoint | Perubahan |
|---|---|
| `POST /lab-value-bounds` | `criticalLow`/`criticalHigh` terisi atau pilihan ber-`isCritical: true` → `422` `VAL-189` |
| `GET /lab-value-bounds/{id}` | +`criticalApprovalState`: `None` (tanpa batas kritis), `Unapproved`, `Approved`, `Scheduled`; +`criticalEffectiveAt?`; +`scheduledChange?` |
| `GET /lab-value-bounds/critical-approval-backlog` | **Baru**, `LabCriticalBound : Read` — batas nilai yang nilai kritisnya *Unapproved*, untuk pengesahan sekali jalan (`LAB-DEC-334`). **Rencana (belum tersedia)** |
| `POST …/critical-change-requests` | `SubmitCriticalBoundChangeRequest` +`effectiveFrom?` (`VAL-190`). Nilai sama dengan yang tersimpan **diterima** bila nilai itu *Unapproved* (pengesahan) |
| `POST …/{requestId}/approve` | Nilai berlaku pada `max(effectiveFrom, now)`; respons +`effectiveAt`, `appliedAt?`, `isScheduled` |

### 48.7 Ruas penanda pada jalur hasil, antrean, laporan PA, dan order

| Endpoint | Ruas yang bertambah |
|---|---|
| `GET /lab-examinations/by-order/{labOrderId}/results`, respons simpan hasil PK | `isCritical`, `criticalSource`, `criticalEvaluatedAt?`, `criticalEvent?` { `id`, `state` } |
| Hasil Mikrobiologi (`GET`/`PUT`) | Per isolat +`isCritical`; per baris kepekaan `isCritical` kini dinilai pada `criticalEvaluatedAt`; pemeriksaan +ruas di atas |
| `GET`/`PUT /lab-orders/{id}/pathology-report` | Request PUT +`criticalConditionIds` (Guid[]; `VAL-201`); respons +`criticalConditions[]` { `id`, `code`, `name` }, `criticalEvent?` |
| `GET /lab-worklists/validation-queue` | Butir +`isCritical` (PA: tingkat temuan Kritis); urutan **kritis → cito → paling lama menunggu** |
| `GET /lab-orders/{id}` | +`criticalEvents[]` { `id`, `procedureName`, `state` } |
| `PUT /lab-orders/{id}/complete` | `409` `LAB_ORDER_COMPLETION_BLOCKED` kini juga oleh `VAL-202`; `details[]` +`kind` (`NotReleased` untuk butir lama, `CriticalEventUnreported` baru) dan `criticalEventId?`; butir kritis ber-`resultStatus: "Released"` dan `status` *Kritis belum dilaporkan*. Bila ada kedua jenis, `message` memakai bunyi `VAL-146` |

Contoh `409` (samaran; bentuk bagian 31.3):

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Order belum dapat diselesaikan karena masih ada hasil kritis yang belum dilaporkan.",
  "data": null,
  "errors": {
    "code": "LAB_ORDER_COMPLETION_BLOCKED",
    "details": [
      { "examinationId": "9a21…", "procedureName": "Kalium", "resultStatus": "Released", "status": "Kritis belum dilaporkan", "kind": "CriticalEventUnreported", "criticalEventId": "c41e…" }
    ]
  }
}
```

### 48.8 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Endpoint dan ruas baru | Aditif | Nol |
| `POST /lab-value-bounds` menolak batas kritis | Perilaku berubah | Formulir batas nilai — `F23-8` mencabut isian kritis |
| Tulis aturan MB menjadi pengajuan | Perilaku berubah | Nol layar (`CAP-P41-07`); data lama menjadi pengajuan (37.6) |
| Urutan antrean | Perilaku berubah | Antrean Validasi — memang tujuan `LAB-DEC-331` |
| Penjaga penyelesaian | Aturan baru | Tombol Selesai — `F23-9` |
| `isCritical` per baris MB tidak lagi mengikuti aturan saat dibaca | Perilaku berubah | Formulir MB — penanda tetap seperti saat simpan (`INV-101`) |

### 48.9 Traceability

| Yang dikontrakkan | Keputusan | Invariant | AC |
|---|---|---|---|
| Ruas penanda + antrean | `LAB-DEC-331`, `334`, `336` | `INV-98`, `INV-100`, `INV-101` | `AC-403`, `AC-412`, `AC-414` |
| Kejadian saat rilis | BR-161 butir 2 | `INV-89`..`INV-91` | `AC-404` |
| Daftar pantau, rincian | BR-161 butir 6, 10 | — | `AC-411`, `AC-415` |
| Laporan baca ulang | `LAB-DEC-177`, `332` | `INV-92`, `INV-93` | `AC-407`, `AC-408` |
| Catatan tambahan | `LAB-DEC-333` | `INV-93` | `AC-409` |
| WhatsApp manual | `LAB-DEC-137`, `328` | `INV-97` | `AC-405` |
| Setelan, aturan MB, kondisi PA, batas PK | `LAB-DEC-327`, `334`, `335` | `INV-99` | `AC-410`, `AC-412`, `AC-413` |
| Penjaga penyelesaian | `LAB-DEC-330` | `INV-95` | `AC-402` |

## 49. Amandemen `r54` — Pilihan penerima setelan batas waktu kritis (`F23-6`), 2026-12-14

> ### ✅ STATUS: `approved` — 2026-12-14
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-14** — *"Endpoint pilihan Lab (Recommended)"* atas pertanyaan penutupan celah pemilih penerima saat mengerjakan `FE-LAB-73` |
> | `input_revision` | decisions **rev 157** (`LAB-DEC-339`); `r53` 48.3 |
> | Sifat | **Aditif** — satu endpoint baca baru; nol perubahan perilaku pada endpoint yang ada |
> | Migration | Tidak ada |
> | Permission | `LAB-PERM-v1` revision 22 **tidak berubah** — memakai aksi `LabCriticalSla : Update` yang sudah ada |

### 49.1 Kenapa amandemen ini ada

`r53` 48.3 meminta pemilih departemen, jabatan, dan pengguna memakai *endpoint pilihan admin berizin yang sudah ada*.
Saat `FE-LAB-73` dikerjakan ternyata tidak ada endpoint seperti itu yang dapat dipakai pengusul setelan:

| Kebutuhan | Keadaan 2026-12-14 |
|---|---|
| Departemen dan jabatan | `GET /corporate/human-resource/master-data/organization/{departments,positions}/options` dijaga `Organization : Read`; di devYoga hanya dipegang Manajer HR dan Manajer Finance — bukan Kepala Instalasi Laboratorium |
| Pengguna | Tidak ada endpoint pilihan yang mengembalikan id akun (`AspNetUsers.Id`); pilihan karyawan dan dokter membawa id pegawai dan profil tenaga kerja, sedangkan penerima `User` wajib `userId` akun |

`LAB-DEC-339` menutup celah itu dengan endpoint pilihan milik Laboratorium, sehingga data HR tidak perlu dibuka ke jabatan Lab.

### 49.2 Endpoint baru pada `[Tags("Health Services / Laboratory Management / Lab Critical Sla")]`

Base URL: `api/v1/health-services/laboratory-management/lab-critical-sla-versions`
Contract version: `LAB-API-v1` `r54` — status `approved` 2026-12-14

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/recipient-options` | Pilihan penerima eskalasi: jabatan aktif atau pengguna aktif | `LabCriticalSla : Update` | `LabCriticalSlaRecipientOptionQuery` | `ApiResponse<PagedResult<LabCriticalSlaRecipientOptionResponse>>` | **Tersedia** — `r54`, `BE-LAB-121` (2026-12-14) |

**`LabCriticalSlaRecipientOptionQuery`**: `kind` (`Position`|`User`, wajib — kosong `422` *"Pilih jenis penerima."*),
`search?` (jabatan: nama departemen atau jabatan; pengguna: nama tampilan, nama pengguna, atau email; tanpa beda huruf
besar-kecil), `pageNumber` (bawaan 1), `pageSize` (bawaan 25; di luar 1..100 kembali ke 25).

**`LabCriticalSlaRecipientOptionResponse`**: `kind`, `departmentId?`, `positionId?`, `userId?`, `name`, `departmentName?`,
`positionName?`, `userName?`. `name` sama persis dengan nama yang disalin saat pengajuan (`Departemen — Jabatan`, atau nama
tampilan dengan cadangan nama pengguna). Urut menurut `name`.

| Aturan | Isi |
|---|---|
| Jabatan | Aktif dan tidak terhapus, departemennya aktif dan tidak terhapus — aturan yang sama dengan pemeriksaan keberadaan saat pengajuan (`VAL-198`), sehingga pilihan apa pun lolos pemeriksaan itu |
| Pengguna | Akun `IsActive` |
| Hak akses | `LabCriticalSla : Update` — hanya pengusul yang mengisi penerima; pembaca setelan melihat nama penerima dari respons versi |
| Kode validasi | Tidak ada `VAL-*` baru; `kind` kosong ditolak sebagai bentuk kueri |

**Contoh.** `GET …/recipient-options?kind=Position&search=lab` → `200`, butir
`{ "kind": "Position", "departmentId": "…", "positionId": "…", "name": "Penunjang Medis — Kepala Instalasi Laboratorium", … }`.

### 49.3 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| `GET /recipient-options` | Aditif | Nol — konsumen pertamanya `FE-LAB-73` |
| Kalimat pemilih pada 48.3 | Diganti bagian ini | `FE-LAB-73` |

### 49.4 Traceability

| Yang dikontrakkan | Keputusan | AC |
|---|---|---|
| Pilihan penerima setelan batas waktu | `LAB-DEC-339`, `LAB-DEC-327` | `AC-410` |


## 50. Amandemen `r55` — Koreksi ganti nilai sesudah rilis (`S6-1`), 2026-12-16

> ### ✅ STATUS: `approved` — 2026-12-16
>
> | Butir | Isi |
> |---|---|
> | Status | **`approved`** — boleh diturunkan ke roadmap |
> | Owner | Yoga Aji Pratama |
> | `approved_by` / `approved_at` | Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-16** — (*"saya setujui lanjutkan"*) atas kelima kontrak `S6-1`, keenam belas butir `02-backend-architecture.md` 38.10, dan butir `F24-1`..`F24-11`; migration **belum** diizinkan (izin tersendiri saat eksekusi) |
> | `input_revision` | decisions **rev 159** (`LAB-DEC-340`..`353`, BR-162 + amandemen putaran 44, `AC-417`..`430`); capability map **rev 14** (`CAP-P43-01`..`28`); `LAB-DA-001` **rev 16** A13; `02-backend-architecture.md` **rev 32** bagian 38; `03-frontend-architecture.md` rev 24 |
> | `input_hash` | sha256 (`tr -d '\r'`, 2026-12-16): `00-interview-decisions.md` rev 159 `d571feec245634526907b7dd2ec084c3f0405a18219e9ec83b4b564e1dffe743`; `01-existing-capability-map.md` rev 14 `55e11fe7e6d7191d967b76dab927e0d718645bfefe7b8b47366ed56c347fd316`; `03-domain-architecture.md` rev 16 `e3fa1fdd6ec9cb770dc7a6658d7705742a39f1704f728907862a48394f85e2ec` |
> | Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` (A13.14); go-live tertahan `RM-DEC` (`LAB-COORD-027`), `LAB-SIGN-002` bagi PK/MB, `LAB-OPEN-061`; bagian lonceng `LAB-COORD-026` |
> | Sifat | **Aditif** untuk endpoint baru; **perubahan perilaku** pada lima jalur yang ada (50.7) |
> | Migration | Satu — `AddLabResultCorrection` (`02-backend-architecture.md` 38.6) |
> | Permission | `LAB-PERM-v1` revision 23: resource baru `LabResultCorrection` (`Read`, `Submit`, `Approve`) dan `LabResultCorrectionSetting` (`Read`, `Update`) |
> | Yang wajib disetujui tersendiri | Enam belas butir `02-backend-architecture.md` 38.10 dan butir `F24-*` frontend |

### 50.1 Kenapa amandemen ini ada

Hasil yang sudah dirilis hari ini **tidak dapat diubah sama sekali** (`INV-49`, `INV-53`, `INV-86`); perbaikan dilakukan
di luar sistem (`LAB-DEC-315`). Putaran 43 dan 44 menetapkan jalur resminya: pengajuan berpenyetuju, versi bernomor,
hasil lama tetap terbaca, dokumen ditahan selama menunggu, dan kejadian kritis dinilai ulang.

**Contoh alur (nama samaran).** Kalium pasien *Rina Kartika* (order `LAB-RSMMC-000041`) dirilis 08.10 bernilai 7,2 —
kejadian kritis terbuka. Pukul 08.40 analis menyadari angka salah ketik (seharusnya 4,2):

1. Sp.PK pemegang `LAB-VAL-PK` → `POST …/lab-result-corrections` berisi `labExaminationId`, `expectedResultVersion`,
   `reasonId` *SALAH-KETIK*, `content.clinicalPathology.resultNumeric = 4.2` → `201`, `status: "Submitted"`.
2. Petugas penyerahan mencoba mencetak → `409` `CorrectionPending` *"Dokumen hasil order ini ditahan: Kalium sedang
   diajukan koreksi."* Penyelesaian order → `409` `LAB_ORDER_COMPLETION_BLOCKED` butir `CorrectionPending`.
3. Sp.PK kedua pemegang `LAB-REL-PK` → `POST …/{id}/approve` → `200`, `resultingVersionNumber: 2`. Kalium kini 4,2
   (tidak kritis); kejadian kritis 08.10 yang belum dilaporkan → `SupersededByCorrection`; dokter pemesan menerima lonceng
   *Hasil laboratorium dikoreksi*.
4. Order diselesaikan → dokumen versi 1 terbit memuat 4,2 dengan keterangan *Hasil revisi 16-12-2026 09.02*.

### 50.2 `[Tags("Health Services / Laboratory Management / Lab Result Correction")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-result-corrections`
Contract version: `LAB-API-v1` `r55` — status `approved` 2026-12-16

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan disiplin, status, urutan, ukuran halaman, **alasan koreksi aktif** (`reasonOptions[] { id, code, name, requiresNote }`) dan **alasan pengecualian empat mata aktif** (`exceptionReasonOptions[]`, bentuk sama) — agar pengaju dan penyetuju tidak butuh izin data induk `LabResultCorrectionReason : Read`/`LabFourEyesExceptionReason : Read` | `LabResultCorrection : Read` | — | `ApiResponse<LabResultCorrectionFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar **Koreksi Menunggu** berhalaman; bawaan `status = Submitted`, paling lama di atas | `LabResultCorrection : Read` | `LabResultCorrectionPagedQuery` | `ApiResponse<PagedResult<LabResultCorrectionListItemResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian: isi berlaku vs isi usulan, alasan, pengaju, keputusan, tombol yang boleh | `LabResultCorrection : Read` | — | `ApiResponse<LabResultCorrectionDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/by-order/{labOrderId:guid}` | Per hasil pesanan: versi berlaku, seluruh versi, seluruh pengajuan | `LabExamination : Read` | — | `ApiResponse<LabOrderResultCorrectionsResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | **Ajukan** koreksi atas satu hasil terrilis | `LabResultCorrection : Submit` | `SubmitLabResultCorrectionRequest` | `ApiResponse<LabResultCorrectionDetailResponse>` (`201`) | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | **Setujui** — versi baru berlaku | `LabResultCorrection : Approve` | `ApproveLabResultCorrectionRequest` | `ApiResponse<LabResultCorrectionDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | **Tolak** beralasan | `LabResultCorrection : Approve` | `RejectLabResultCorrectionRequest` | `ApiResponse<LabResultCorrectionDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/withdraw` | **Tarik** oleh pengaju | `LabResultCorrection : Submit` | `WithdrawLabResultCorrectionRequest` | `ApiResponse<LabResultCorrectionDetailResponse>` | **Rencana (belum tersedia)** |

**Kode status yang mungkin:** `200`/`201` berhasil; `401` tanpa login; `403` tanpa izin atau kode klinis (`VAL-211`,
`VAL-212`, `VAL-216`); `404` pengajuan/sasaran tidak ada; `409` keadaan (`VAL-205`, `206`, `207`, `213` PA, `214`, `216`,
`217`); `422` isi (`VAL-208`, `209`, `210`, `213` PK/MB, `215`, `222`); `503` data kewenangan klinis tidak terbaca.

### 50.3 `LabResultContent` — isi hasil skema 1

Dipakai pada request **ajukan**, pada respons (isi berlaku, isi usulan, isi setiap versi), dan disimpan sebagai JSON pada
`ProposedContentSnapshot`/`ContentSnapshot` (`{"schema": 1, …}`). **Tepat satu** dari tiga bagian terisi, sesuai
disiplin sasaran.

| Bagian | Ruas | Tipe | Wajib | Ketentuan |
|---|---|---|:---:|---|
| `clinicalPathology` | `resultNumeric` | decimal? | Salah satu | Batas nilai **sama** dengan hasil asli (`ResultValueBoundId` tidak berubah, 38.10 butir 4) |
| | `resultOptionId` | Guid? | Salah satu | Pilihan aktif milik batas nilai itu |
| | `resultQualifier` | `LabResultQualifier`? | Tidak | Seperti simpan hasil PK |
| | `resultOptionLabel`, `resultUnit` | string? | — | **Hanya respons**; diisi server |
| `microbiology` | `microbiologyFinding` | `LabMicrobiologyFinding` | Ya | Seperti `LabMicrobiologyResultRequest` |
| | `cultureType`, `susceptibilityMethod` | enum? | Menurut aturan simpan MB | — |
| | `isolates[]` | `{ labOrganismId, isSusceptibilityTested, note?, susceptibilities[] { labAntibioticId, concentration?, concentrationUnitId?, zoneDiameterMm?, result, isResultOverridden, resultOverrideReason?, note? } }` | Menurut temuan | **Pengganti utuh** himpunan isolat; respons menambah `organismName`, `antibioticName`, `isCritical` |
| `pathology` | `findingStatus` | `LabPathologyFindingStatus` | Ya | — |
| | `values[]` | `{ labPathologyParameterId, value }` | Menurut parameter wajib | Seperti `LabPathologyReportRequest` |
| | `criticalConditionIds[]` | Guid[] | Bila `findingStatus = Critical` dan daftar kondisi berlaku tidak kosong | `VAL-201` |

**Contoh request ajukan (PK, samaran):**

```json
{
  "labExaminationId": "7f1c…",
  "labPathologyReportId": null,
  "expectedResultVersion": 6,
  "reasonId": "a2b0…",
  "reasonNote": null,
  "content": {
    "clinicalPathology": { "resultNumeric": 4.2, "resultOptionId": null, "resultQualifier": null },
    "microbiology": null,
    "pathology": null
  }
}
```

### 50.4 DTO pengajuan

**`SubmitLabResultCorrectionRequest`**

| Ruas | Tipe | Wajib | Ketentuan |
|---|---|:---:|---|
| `labExaminationId` | Guid? | Salah satu | PK/MB |
| `labPathologyReportId` | Guid? | Salah satu | PA |
| `expectedResultVersion` | int | Ya | Token `version` pemeriksaan/laporan yang sedang dilihat (`VAL-217`) |
| `reasonId` | Guid | Ya | `LabResultCorrectionReason` aktif (`VAL-208`) |
| `reasonNote` | string? | Bila alasan `requiresNote` | Maks 500 |
| `content` | `LabResultContent` | Ya | 50.3; sah (`VAL-209`) dan berbeda dari isi berlaku (`VAL-210`) |

**`ApproveLabResultCorrectionRequest`** — `version` (int, wajib); `selfApprovalExceptionReasonId` (Guid?, wajib bila
penyetuju = pengaju pada PK/MB); `selfApprovalExceptionNote` (string?, maks 500, wajib bila alasan menuntut);
`decisionNote` (string?, maks 500).

**`RejectLabResultCorrectionRequest`** — `version` (int, wajib); `decisionNote` (string, wajib, maks 500).

**`WithdrawLabResultCorrectionRequest`** — `version` (int, wajib); `note` (string?, maks 500).

**`LabResultCorrectionPagedQuery`**

| Ruas | Tipe | Bawaan | Arti |
|---|---|---|---|
| `discipline` | `LabDiscipline?` | semua | — |
| `status` | string? | `Submitted` | `Submitted`, `Approved`, `Rejected`, `Withdrawn`, `All` |
| `search` | string? | — | Nomor order, nomor RM, atau nama pasien |
| `proposedFrom`, `proposedTo` | DateTime? | — | `proposedFrom ≤ proposedTo` (`VAL-222`) |
| `page`, `pageSize`, `sortBy`, `sortDirection` | — | `1`, `20`, `proposedAt`, `asc` | Paling lama menunggu di atas |

**`LabResultCorrectionListItemResponse`** — **tanpa** nilai (daftar dapat tampil di layar bersama)

| Ruas | Tipe | Arti |
|---|---|---|
| `id`, `labOrderId`, `orderNumber` | Guid / string | — |
| `patientName`, `medicalRecordNumber` | string | — |
| `discipline` | string | — |
| `targetName` | string | Nama pemeriksaan; PA: *Laporan Patologi Anatomi* |
| `status` | string | — |
| `reasonName` | string | — |
| `proposedByName`, `proposedAt` | string / DateTime | — |
| `waitingMinutes` | int | Dihitung saat dibaca; hanya `Submitted` |
| `baseVersionNumber`, `resultingVersionNumber` | int / int? | — |

**`LabResultCorrectionDetailResponse`** = ruas daftar **+**

| Ruas | Tipe | Arti |
|---|---|---|
| `labExaminationId`, `labPathologyReportId` | Guid? | Tepat satu terisi |
| `currentContent` | `LabResultContent` | Isi berlaku saat dibaca — **sensitif** |
| `proposedContent` | `LabResultContent` | Isi usulan — **sensitif** |
| `reasonCode`, `reasonNote` | string / string? | `reasonNote` **sensitif** |
| `proposedByPositionName` | string? | — |
| `decidedByName`, `decidedByPositionName`, `decidedAt`, `decisionNote` | — | `decisionNote` **sensitif** |
| `isSelfApproval`, `selfApprovalExceptionReasonName`, `selfApprovalExceptionNote` | — | — |
| `version` | int | Token |
| `allowedActions` | string[] | `Approve`, `Reject`, `Withdraw` — dihitung dari izin, kode klinis, aktivasi, dan peran pengaju |
| `approveBlockedReason` | string? | Mis. *"Pengaju tidak dapat menyetujui sendiri pada Patologi Anatomi."* |
| `selfApprovalRequiresReason` | bool | `true` bila pengguna = pengaju pada PK/MB aktif |

**`LabOrderResultCorrectionsResponse`**

| Ruas | Tipe | Arti |
|---|---|---|
| `labOrderId` | Guid | — |
| `results[]` | `{ labExaminationId?, labPathologyReportId?, targetName, discipline, currentVersionNumber, isCorrected, lastRevisedAt?, openCorrectionId?, versions[] { versionNumber, status, origin, effectiveAt, approvedByName, isCritical, reasonName?, proposedByName?, content }, corrections[] { id, status, proposedAt, decidedAt?, reasonName } }` | Hasil yang tidak pernah dikoreksi: `currentVersionNumber = 1`, `isCorrected = false`, `versions = []` |

### 50.5 `[Tags("Health Services / Laboratory Management / Lab Result Correction Setting")]` — endpoint baru

Base URL: `api/v1/health-services/laboratory-management/lab-result-correction-settings`
Contract version: `LAB-API-v1` `r55` — status `approved` 2026-12-16

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Keadaan aktivasi ketiga disiplin | `LabResultCorrectionSetting : Read` | — | `ApiResponse<LabResultCorrectionSettingResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{discipline}/activation` | Mengaktifkan/menonaktifkan koreksi satu disiplin | `LabResultCorrectionSetting : Update` | `ChangeLabResultCorrectionActivationRequest` | `ApiResponse<LabResultCorrectionSettingResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{discipline}/activation-history` | Riwayat perubahan | `LabResultCorrectionSetting : Read` | — | `ApiResponse<List<LabResultCorrectionActivationHistoryItem>>` | **Rencana (belum tersedia)** |

`ChangeLabResultCorrectionActivationRequest` — `enabled` (bool, wajib), `reason` (string, wajib, maks 500),
`clinicalSignOffConfirmed` (bool; wajib `true` untuk mengaktifkan PK/MB), `clinicalSignOffReference` (string?, maks
200, wajib bila dikonfirmasi). `LabResultCorrectionSettingResponse` — `disciplines[] { discipline, enabled, changedAt?,
changedByName?, requiresClinicalSignOff, openCorrectionCount }`. Riwayat — `{ enabled, reason, clinicalSignOffReference?,
changedByName, changedAt }`. Kode: `200`, `403`, `409` tanpa perubahan (`VAL-219`), `422` isian (`VAL-219`).

### 50.6 Ruas baru pada endpoint yang ada

| Endpoint | Perubahan |
|---|---|
| `GET /lab-examinations/{id}/result`, `GET /lab-examinations/by-order/{labOrderId}/results`, `GET /lab-examinations/{id}/result/microbiology`, `GET /lab-orders/{labOrderId}/pathology-report` | Respons +`correction` (`LabResultCorrectionSummary`): `currentVersionNumber`, `isCorrected`, `lastRevisedAt?`, `openCorrectionId?`, `openCorrectionProposedAt?`, `canSubmit` (izin `Submit` + kode `LAB-VAL-*` + disiplin aktif + hasil dirilis + nol pengajuan terbuka), `submitBlockedReason?` |
| `GET /lab-orders/dashboard/today` | +`awaitingCorrection` { `status` (`Available` \| `NoReleaseAuthority` \| `Unavailable`), `count` (int?), `disciplines` (string[]) } — 38.5 |
| `PUT /lab-orders/{id}/complete` | `409` `LAB_ORDER_COMPLETION_BLOCKED` dapat memuat butir `kind = "CorrectionPending"`, `status` *"Sedang diajukan koreksi"* (`VAL-220`) |
| `GET /lab-patient-results/by-order/{labOrderId}` dan seluruh tindakan cetak, unduh, salinan bersandi, catat kirim, persetujuan sensitif | Kode gerbang baru `CorrectionPending` + pesan yang menyebut nama pemeriksaan; `DocumentNotReady` juga saat versi dokumen lebih tua dari koreksi terakhir (`VAL-221`); ringkasan +`supersededDocumentNumber?` pada versi berlaku |
| `GET /lab-critical-events`, `/{id}`, `/by-order/{labOrderId}`, `/summary` | `state` +`SupersededByCorrection`; rincian +`resultVersionNumber`, `supersededAt?`, `supersededByCorrectionId?`; percobaan `outcome` +`Superseded`; `Unresolved` dan hitungan *belum tuntas* **mengecualikan** yang digantikan |
| `POST /lab-critical-events/{id}/read-back-report` | Kejadian digantikan → `409` `VAL-218` |
| PDF dokumen pasien (cetak, unduh, salinan bersandi) | Per hasil yang versinya ≥ 2: *Hasil revisi* + tanggal dan jam `EffectiveAt` versi berlaku; kepala dokumen: *Menggantikan dokumen {nomor}* bila ada versi dokumen sebelumnya; nilai lama **tidak** dicetak (`INV-113`) |
| Pembaca dokumen rekam medis `LaboratoryResult`/`PathologyAnatomyResult` | `IsCorrected = true` bila versi berlaku ≥ 2; isi = versi berlaku. Riwayat versi di berkas pasien — **menunggu `RM-DEC`** (`LAB-INT-v1` `r10` 14) |

### 50.7 Kompatibilitas

| Perubahan | Sifat | Konsumen terdampak |
|---|---|---|
| Endpoint dan ruas baru | Aditif | Nol |
| Gerbang `CorrectionPending` | Kode baru | Panel hasil pasien — kode tak dikenal sudah tampil *"Status penyerahan belum dapat dimuat."* (`lab-patient-result-rules.js:18`); `F24-8` menambah pesannya |
| Butir penahan `CorrectionPending` | Jenis baru | Dialog penyelesaian — `F24-9` |
| Keadaan kejadian `SupersededByCorrection`, hasil percobaan `Superseded` | Nilai baru | Panel dan daftar pantau kritis — `F24-10` |
| Index unik kejadian per (sumber, versi) | Perilaku berubah | Opener rilis — rilis ulang tetap nol kejadian kedua untuk versi 1 (`AC-404` tetap) |
| `ResolveFourEyesExceptionAsync` diangkat | Tanpa perubahan perilaku | Validasi dan rilis — uji `S4`/`S4d-1` yang ada wajib tetap lulus |

### 50.8 Traceability

| Yang dikontrakkan | Keputusan | Invariant | AC |
|---|---|---|---|
| Ajukan, alasan, isi usulan | `LAB-DEC-340`, `178`, `179`, `082` | `INV-102`..`INV-104` | `AC-425` |
| Aktivasi | `LAB-DEC-350` | `INV-105` | `AC-427` |
| Setujui/rangkap/tolak/tarik | `LAB-DEC-345`, `346` | `INV-104`, `INV-106`, `INV-111` | `AC-421`, `AC-422` |
| Versi dan riwayat | `LAB-DEC-349` | `INV-107`, `INV-108`, `INV-115` | `AC-425`, `AC-426` |
| Gerbang dan penjaga | `LAB-DEC-341`, `344`, `353` | `INV-109` | `AC-417`, `AC-420`, `AC-430` |
| Kejadian kritis | `LAB-DEC-342` | `INV-110` | `AC-418` |
| Lonceng | `LAB-DEC-343` | `INV-97`, `INV-106` | `AC-419` |
| Dokumen pasien | `LAB-DEC-347`, `351` | `INV-112`, `INV-113` | `AC-423`, `AC-428` |
| Kartu Beranda | `LAB-DEC-352` | — | `AC-429` |
| Data laporan kelak | `LAB-DEC-348` | — | `AC-424` |
