# Laporan Perubahan Frontend — `FE-FIN-110`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-FIN-110` |
| Judul | Petugas membayar jasa tenaga medis dengan PPh 21 terhitung sistem |
| Slice | `MVP-J4` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/02-frontend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-289`..`291`; `FIN-DEC-300`, `304`; `FIN-DES-146`, `147`; `FIN-VAL-317`..`320`; `03-frontend-architecture.md` §28.2 "Form Pembayaran A/P — jenis Jasa Tenaga Medis"; `JM-UAT-04`..`06` |
| Contract version | `FIN-API-1.14` Payment (`POST /payments`, `PUT /payments/{id}`, `POST /payments/medical-service-tax-preview`) sebagaimana dibangun `BE-FIN-152` dan `BE-FIN-154` |
| Wewenang UI | Isi layar, sumber data, dan penjaga mengikuti §28.2; rupa dan penempatan `DEV_DISCRETION`. Keputusan desain yang saya ambil sendiri dicatat di bagian 8 |
| Dependency | `FE-FIN-109` 🟡 (build dilaporkan lulus); `BE-FIN-154` 🟡 [BE] (source ada; build dan migration `BE-FIN-149` menunggu pemilik) |
| Klasifikasi | `HIGH` — uang keluar; 1 modal baru dengan 4 komponen, 1 hook, 1 service, 1 util, 1 CSS Module, perluasan konstanta, 1 view diubah |
| Task mode | `FRONTEND` (perintah pemilik: "udah saya build, lanjutkan FE-FIN-110 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, branch `yasmina`; laporan dan penandaan roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `9c4e693df` + working tree `FE-FIN-109` yang belum di-commit |
| Commit backend yang dijadikan rujukan | `c61afe3e` (branch `Yasmina`) |
| Tanggal | 7 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; kriteria 1–6 terpetakan ke source; lint 0 error dan 0 warning pada berkas baru; test baru 15/15; 17 berkas test Finance dan ambang pembayaran langsung 206/206; pemeriksa CSS 0 temuan pada berkas baru. **Belum:** uji manual di layar (`VISUAL CHECK: NOT FEASIBLE`; butuh `BE-FIN-154` ter-build dan `BE-FIN-149` diterapkan) dan `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026) |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Pembayaran jenis `MEDICAL_SERVICE` dari layar | Tidak ada. Satu-satunya layar pembayaran (`/finance/payment-ap`) hanya membayar utang supplier |
| Utang jasa medis di frontend | Hanya daftar dan detail baca-saja (`FE-FIN-108`); tidak ada layanan atau layar yang membuat pembayaran untuknya |
| Daftar penerima | Tidak ada opsi penerima untuk pembayaran. Pilihan dokter dari master dipakai `FE-FIN-108` hanya sebagai filter dan hanya bagi pemegang `ReadPayeeIdentity` |
| Backend | `BE-FIN-152` (pratinjau) dan `BE-FIN-154` (cabang jasa medis pada `POST/PUT /payments`, hitung ulang saat ajukan dan setujui) sudah ada di source |

## 2. Proses bisnis dari sisi pengguna

**Contoh `JM-UAT-04`:** dr. Budi punya utang periode Juli 2027 Rp 20.000.000. Pada 5 Agustus 2027 petugas membayar sebagian.

| Langkah | Petugas | Sistem |
| ---: | --- | --- |
| 1 | Di **Pembayaran Supplier** menekan **Bayar Jasa Tenaga Medis** | Modal terbuka; penerima yang masih punya utang jasa terbuka dimuat |
| 2 | Memilih **dr. Budi** | Tabel hanya memuat utang milik dr. Budi (sisa terbuka) |
| 3 | Menekan **Pilih** pada utang Juli 2027, mengubah nominal menjadi `12000000` | Pratinjau PPh 21 dipanggil setelah nominal berhenti berubah (0,6 detik) |
| 4 | Menambah **Potongan Lain**: Kasbon Rp 1.000.000 | Tidak memengaruhi DPP |
| 5 | Memilih rekening bank dan metode, menekan **Simpan Draf** | Draf tersimpan; ringkasan berganti ke angka resmi: total Rp 12.000.000, PPh 21 (dihitung sistem) Rp 300.000 dengan DPP, tarif, dan versi kebijakan, kasbon Rp 1.000.000, **transfer bersih Rp 10.700.000** |
| 6 | Menekan **Ajukan Pembayaran** | Toast "Pembayaran jasa tenaga medis PAY-… berhasil diajukan. Transfer bersih Rp 10.700.000." |

| Keadaan | Hasil di layar |
| --- | --- |
| Data NPWP penerima belum dicatat (`JM-UAT-05`, `422 FIN_PAYEE_TAX_PROFILE_MISSING`) | Pesan backend tampil di Ringkasan; **Simpan Draf nonaktif** |
| Kebijakan PPh belum lengkap (`422 FIN_TAX_POLICY_INCOMPLETE`) atau mesin menahan hitungan (`issues`) | Pesan atau daftar masalah tampil; Simpan nonaktif |
| Nominal melebihi sisa utang | Galat di isian nominal; tidak ada permintaan ke backend (`X.T5` sisi layar) |
| Hanya utang penerima terpilih yang tampil | Alokasi ke utang orang lain tidak dapat dipilih (`JM-UAT-06` sisi layar); backend tetap memeriksa |
| Nominal, potongan, rekening, metode, atau catatan diubah setelah draf tersimpan | Peringatan "ada perubahan…"; tombol berganti **Perbarui Draf**; **Ajukan** dikunci sampai disimpan ulang |
| Penerima setelah draf tersimpan | Terkunci (ganti penerima = batalkan lalu mulai lagi) |
| Menutup modal sebelum diajukan | Draf dibatalkan (`POST /{id}/cancel`), sama seperti modal pembayaran supplier |
| Backend menolak (`400`, `409`, `422`) | Pesan backend tampil apa adanya di bagian atas modal |
| Akun tanpa `FinancePayment : Create` dan `Submit` | Tombol **Bayar Jasa Tenaga Medis** tidak tampil |

PPh 21 **tidak** dihitung layar, tidak dapat diketik, diubah, atau dihapus: baris itu tidak pernah ada di isian, tidak dikirim ke backend,
dan hanya tampil di Ringkasan sebagai baris sistem. Angka sebelum draf disimpan diberi label **perkiraan**; nilai resmi hanya dari respons simpan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `roadmap/02-frontend-roadmap.md` REV-25, `03-frontend-architecture.md` §28.2–28.3 | Kriteria dan skema layar |
| Laporan `BE-FIN-152`, `BE-FIN-153`, `BE-FIN-154` | Kontrak pratinjau, aturan alokasi, hitung ulang, kode galat |
| `FinancePaymentDtos.cs`, `FinancePaymentsController.cs`, `FinancePaymentService.cs` (`BuildDeduction`, `UpdateDraftAsync`), `FinanceMedicalServicePayableDtos.cs`, `FinanceMedicalServicePayableService.cs` | Bentuk request/respons, batas halaman (100), penyamaran nama, aturan potongan |
| `medical-service-payable-service.js`, `-utils.jsx`, `-constants.jsx`, `use-medical-service-payable-list.jsx` | Layanan dan normalisasi utang jasa medis yang dipakai ulang |
| `finance-payment-ap-view.jsx`, `payment-tax-deduction-section.jsx` (`FE-FIN-109`), `medical-fee-handoff-reroute-modal.jsx` | Letak tombol, pola modal `ConfirmModal`, pola alur draf |

### 3.2 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/lib/constants/finance/payable/payment-constants.jsx` | Diperbarui (+68) | `MEDICAL_SERVICE_PAYMENT`, jenis potongan lain, metode, pesan |
| `src/lib/services/finance/finance-payment-service.js` | **Baru** | `previewMedicalServiceTax`, `createDraft`, `updateDraft`, `getDetail`, `submit`, `cancel` |
| `src/utils/finance/payable/medical-service-payment-utils.jsx` | **Baru** | Fungsi murni: opsi penerima, gabungan utang, validasi alokasi, potongan lain, penyusun request, tanda tangan isian, perkiraan, normalisasi pratinjau dan rincian |
| `src/lib/hooks/finance/payable/use-medical-service-payment.jsx` | **Baru** | Penerima, utang, alokasi, pratinjau tertunda tanpa `setState` sinkron di efek, simpan/perbarui, ajukan, tutup membuang draf, penjaga klik ganda |
| `src/components/view/finance/payable/payment/medical-service-payment-modal.jsx` | **Baru** | Modal `ConfirmModal` ukuran `xl` |
| `src/components/view/finance/payable/payment/medical-service-payment-columns.jsx` | **Baru** | Kolom tabel utang lewat `column.render` |
| `src/components/view/finance/payable/payment/medical-service-payment-other-deductions.jsx` | **Baru** | Bagian Potongan Lain |
| `src/components/view/finance/payable/payment/medical-service-payment-summary.jsx` | **Baru** | Ringkasan: perkiraan, lalu angka resmi |
| `src/style/finance/payable/medical-service-payment.module.css` | **Baru** | Tata letak berbasis token, responsif (3 tata letak) |
| `src/components/view/finance/payable/payment/finance-payment-ap-view.jsx` | Diperbarui | Tombol **Bayar Jasa Tenaga Medis** di `Hero` (dijaga `Create` dan `Submit`), modal dipasang hanya saat dibuka, daftar dimuat ulang sesudah diajukan |
| `tests/unit/finance-medical-service-payment.test.mjs` | **Baru** | 15 test (bagian 6) |

Akhir baris: berkas source baru CRLF; `payment-constants.jsx` tetap LF; `finance-payment-ap-view.jsx` tetap CRLF; berkas test baru LF.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → service` dan `utils` murni mengikuti `FE-FIN-108` dan `FE-FIN-109`. Utang jasa medis memakai kembali
`MedicalServicePayableService` dan normalizernya. `PAYMENT_ENDPOINT_BASE` dan alamat pratinjau dicocokkan dengan `[Route]` controller oleh test.
Modal hanya dipasang saat dibuka, sehingga setiap pembukaan mulai dari state bersih. Jalur pembayaran supplier dan modal lamanya tidak diubah.

### 3.4 Gerbang tampilan

**Modul referensi visual:** modal "Alihkan Jasa Pegawai ke Payroll" (`FE-MDF-008`) untuk bentuk `ConfirmModal` `xl`; section Potongan Pajak (`FE-FIN-109`) untuk kartu isian berulang.

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Tombol Bayar Jasa Tenaga Medis | `Hero` `actions` + `BaseButton` | `REUSE` | — |
| Modal | `ConfirmModal` `size="xl"`, `confirmProps.disabled` untuk syarat simpan | `REUSE` | `loading` mengunci Batal saat sibuk |
| Pilih Penerima | `BaseSelectField` (`menuPortal`) | `REUSE` | Opsi pendek dari data yang sudah dimuat |
| Tabel utang penerima | `DataTable` (`column.render`, tanpa paginasi) | `REUSE` | — |
| Tombol Pilih dan nominal per baris | `BaseButton`, `BaseTextField` | `REUSE` | Tanpa elemen mentah |
| Potongan Lain | `BaseNativeSelectField`, `BaseTextField`, `BaseButton`; wadah kartu | `REUSE` + wadah `COMPOSE` | Wadah memakai CSS Module domain berbasis token |
| Sumber dana | `BaseNativeSelectField`, `BaseTextAreaField` | `REUSE` | — |
| Ringkasan | Daftar label–nilai di CSS Module domain | `COMPOSE` | Belum ada base untuk daftar ringkasan keuangan |
| Peringatan dan galat | `InformationAlert` | `REUSE` | — |

`UI GATE: PASS — 9 elemen: REUSE 7, COMPOSE 2 (wadah Potongan Lain dan Ringkasan), EXTEND 0, WRAP 0, NEW 0`

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <modal> <columns> <other-deductions> <summary> finance-payment-ap-view.jsx
berkas baru: 0 temuan
finance-payment-ap-view.jsx: "bg-" dan "finance-payment-ap-page" tidak didefinisikan di CSS global (2 temuan; identik dengan HEAD dan dengan laporan FE-FIN-109, baris tidak diubah)
$ grep pola Tailwind, warna/px literal, !important, style inline, elemen mentah, console/localStorage, UUID pada baris tambahan
0 temuan untuk setiap pola
$ grep literal pada medical-service-payment.module.css
hanya border 1px dan dua batas media query (preseden: exit-clearance.module.css, payroll-run.module.css); tanpa hex, rgb, !important, dark mode
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/finance/payment-ap`, modal Bayar Jasa Tenaga Medis | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik menjalankan build dan uji tampilan sendiri; dev server dan peramban tidak dinyalakan agent. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat penerima | Pilihan penerima berstatus memuat |
| Gagal memuat penerima atau utang | `InformationAlert` merah dengan pesan backend |
| Tidak ada penerima | "Tidak ada penerima dengan utang jasa medis yang masih terbuka." |
| Penerima tanpa utang terbuka | "Penerima ini tidak memiliki utang jasa medis yang masih terbuka." |
| Daftar penerima terpotong (100 utang terbaru per status) | Peringatan info dengan arahan ke halaman Utang Jasa Medis |
| Nama penerima tersamar (tanpa `ReadPayeeIdentity`) | Keterangan bahwa penerima dibedakan lewat jenis, jumlah utang, dan sisa |
| Menghitung PPh 21 | "Menghitung PPh 21..." |
| Pratinjau gagal (`422`) atau ditahan mesin | Pesan backend; Simpan nonaktif |
| Menyimpan atau mengajukan | Seluruh isian dan tombol nonaktif, klik ganda ditahan |
| Draf tersimpan | Alert sukses + angka resmi |
| Ada perubahan setelah simpan | Peringatan + Ajukan terkunci |

## 5. Endpoint yang dikonsumsi

#### Corporate / Finance Management / Payment

Base URL: `/api/v1/corporate/finance-management/payments` (`FinancePaymentsController`)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/medical-service-tax-preview` | Pratinjau PPh 21 saat nominal berhenti berubah (tidak menyimpan) | `FinancePayment : Create` |
| `POST` | `/` | Membuat draf `MEDICAL_SERVICE` (alokasi + potongan lain; PPh 21 dibuat backend) | `FinancePayment : Create` |
| `PUT` | `/{id}` | Memperbarui draf (alokasi dikirim ulang) | `FinancePayment : Update` |
| `GET` | `/{id}` | Rincian resmi draf, termasuk baris PPh 21 sistem | `FinancePayment : Read` |
| `POST` | `/{id}/submit` | Mengajukan draf | `FinancePayment : Submit` |
| `POST` | `/{id}/cancel` | Membuang draf saat modal ditutup | `FinancePayment : Cancel` |

#### Corporate / Finance Management / Medical Service Payable (sudah ada, `FE-FIN-108`)

Base URL: `/api/v1/corporate/finance-management/medical-service-payables`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar penerima dan utang terbuka (`status` `OUTSTANDING` dan `PARTIAL`, `payeeReferenceId`, 100 per halaman) | `FinanceMedicalServicePayable : Read` |

Tidak ada endpoint baru.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 9 berkas baru/diubah | `0 errors`, `0 warning` | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/finance-medical-service-payment.test.mjs` | 15/15: opsi penerima, gabungan utang, nominal ≤ sisa, alokasi, potongan lain, PPh 21 tak pernah di payload, isi request, tanda tangan isian, `JM-UAT-04` 10.700.000, pratinjau dan galat 422 berkode, rincian resmi, kecocokan jenis/field/alamat dengan Backend, penjagaan sumber | `PASS` | Keluaran perintah |
| `tests/unit/finance-*.test.mjs` dan `direct-payment-threshold-workflow.test.mjs` (17 berkas) | 206/206 (termasuk `FE-FIN-108` dan `FE-FIN-109`) | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | Berkas baru 0 temuan; view 2 temuan lama sama dengan HEAD | `PASS` | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| Suite penuh `npm run test:unit` | Tidak dijalankan | `NOT RUN` | Hanya berkas terkait yang dijalankan |
| `npm run build` | Dijalankan pemilik dan dilaporkan lulus ("udah saya build", 7 Desember 2026); keluaran perintah tidak saya lihat | `PASS` (dilaporkan pemilik) | Pernyataan pemilik |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/finance-medical-service-payment.test.mjs — PASS (15/15)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent; `BE-FIN-154` belum di-build dan migration `BE-FIN-149` belum diterapkan. Panduan uji manual (prasyarat: intake `BE-FIN-150` sudah menghasilkan utang dr. Budi, Kebijakan PPh berisi formula bukan pegawai, `PrlTax` dr. Budi ada):

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka `/finance/payment-ap`, tekan **Bayar Jasa Tenaga Medis** | Modal terbuka; daftar penerima terisi; tombol hanya tampil bagi pemegang `Create` dan `Submit` |
| M2 | Pilih dr. Budi | Tabel hanya memuat utang dr. Budi |
| M3 | **Pilih** utang Rp 20.000.000, ubah nominal menjadi `12000000` | Nominal terisi otomatis lebih dulu Rp 20.000.000; sesudah diubah dan berhenti mengetik 0,6 detik, PPh 21 dihitung; ringkasan memuat DPP, tarif efektif, versi kebijakan |
| M4 | Isi nominal melebihi sisa | Galat "Nominal tidak boleh melebihi sisa utang."; pratinjau tidak dipanggil |
| M5 | Tambah Potongan Lain Kasbon `1000000` | Perkiraan transfer bersih berkurang Rp 1.000.000; PPh 21 tidak berubah |
| M6 | **Simpan Draf** | Alert sukses; ringkasan berganti ke angka resmi (`JM-UAT-04`: PPh 21 Rp 300.000 bila tarif contoh 5%, transfer bersih Rp 10.700.000); penerima terkunci |
| M7 | Ubah nominal setelah simpan | Peringatan perubahan; tombol **Perbarui Draf**; **Ajukan** terkunci; simpan ulang membuka kunci |
| M8 | **Ajukan Pembayaran** | Toast sukses; modal tertutup; pembayaran berstatus `SUBMITTED` |
| M9 | Penerima tanpa data NPWP (`JM-UAT-05`) | Pesan "Data NPWP penerima belum dicatat…" dan Simpan nonaktif |
| M10 | Tutup modal setelah draf tersimpan, sebelum diajukan | Pembayaran dibatalkan (`CANCELLED`) |
| M11 | Pilih Kas sebagai metode lalu simpan | Backend memutuskan; pesan backend tampil bila ditolak |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Jenis Jasa Tenaga Medis | Terpenuhi di source | Tombol dan modal; request `paymentType = MEDICAL_SERVICE`; test |
| (2) Hanya utang milik penerima terpilih; nominal ≤ sisa | Terpenuhi di source | Daftar utang dimuat dengan `payeeReferenceId`; `validateAllocationAmount`; backend tetap memeriksa |
| (3) Pratinjau dipanggil sesudah nominal berhenti berubah; nilai resmi dari respons simpan | Terpenuhi di source | Penundaan 600 ms dengan `AbortController`; ringkasan resmi dari `GET /payments/{id}` sesudah simpan |
| (4) Baris PPh 21 tidak dapat diubah/dihapus | Terpenuhi di source | Tidak ada di isian; hanya baris Ringkasan; tidak pernah dikirim; test |
| (5) 422 data NPWP → pesan dan Simpan nonaktif | Terpenuhi di source | `isPreviewBlocking` + `canSave`; pesan dari `response.data.message` |
| (6) Contoh `JM-UAT-04` tampil benar | Terpenuhi di source menurut test angka | `summarizeEstimate` 12.000.000 − 300.000 − 1.000.000 = 10.700.000; nilai resmi dari backend |
| DoD: `JM-UAT-04`..`06` lulus di layar | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M11 |

## 8. Keputusan desain saya, risiko, dan catatan penutup

| Hal | Isi |
| --- | --- |
| **Penerima dipilih dari utang terbuka, bukan dari master dokter** | Menjangkau dokter, perawat, dan tenaga lain; nama yang tersamar tidak dapat ditebak lewat pilihan master (keputusan pemilik 4 Desember 2026). Konsekuensi: daftar dibatasi 100 utang terbaru per status (peringatan tampil bila terpotong), dan nama tersamar yang sama dibedakan lewat jenis, jumlah utang, dan sisa |
| **Dua langkah: Simpan Draf lalu Ajukan** | Supaya angka resmi (termasuk PPh 21) terlihat sebelum diajukan. Menutup modal membatalkan draf; tidak ada layar daftar draf |
| **Potongan Lain ikut dibangun** | Skema §28.2 memuatnya dan `JM-UAT-04` memakai kasbon. Jenis: Kasbon, Utang Pasien, Sitting Fee, KSO, Iuran, Lain-lain (alasan wajib). Hanya arah potongan; tidak ada tambahan |
| Perkiraan transfer bersih | Selisih angka isian dan PPh 21 pratinjau backend; diberi label perkiraan |
| Metode Giro dan Tunai | Ditawarkan seperti modal supplier; aturannya diputuskan backend |
| Rekening bank | Memakai daftar rekening halaman. Halaman lama menyuntik satu rekening contoh berUUID palsu bila pemuatan gagal; bila itu terjadi simpan ditolak backend (temuan lama, tidak diubah) |
| Persetujuan dan tandai dibayar | Pembayaran yang diajukan berhenti di `SUBMITTED` dari sisi frontend; `approve`, `reject`, `mark-paid` belum punya layar (sama dengan `FE-FIN-109`) |
| `FE-FIN-111` | Masih memerlukan layar detail pembayaran yang belum ada; keputusan pemilik terbuka |
| Go-live | Menunggu `FIN-OQ-152` (cara hitung PIC Pajak); dua pembayaran bersamaan untuk orang yang sama dapat salah kumulatif (risiko `BE-FIN-154`) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` view dan `payment-constants.jsx`; `??` 7 berkas source baru, CSS Module, test. Pekerjaan `FE-FIN-109` masih belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik: terapkan `BE-FIN-149`, uji manual M1–M11 (dan M1–M9 `FE-FIN-109`); build sudah dilaporkan lulus. (2) Keputusan layar detail pembayaran sebelum `FE-FIN-111` |
