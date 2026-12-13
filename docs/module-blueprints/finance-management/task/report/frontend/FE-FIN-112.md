# Laporan Perubahan Frontend — `FE-FIN-112`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-FIN-112` |
| Judul | Petugas pajak mencatat, membatalkan, dan memantau setoran pajak per jenis dan masa, serta melihat ringkasan masa dan pembanding PPN |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/02-frontend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FR-FIN-295`, `296`, `297`, `298`, `299`, `302`; `FIN-DES-153`, `154`, `156`, `159`; `FIN-DEC-295`, `306`; `AC-PJK-02`, `AC-PJK-14`; `03-frontend-architecture.md` §29.1–29.3; `SP-UAT-01`..`07`, `09`, `10` |
| Contract version | `FIN-API-1.15` (`contracts/api-contract.md` bagian Y), sebagaimana dibangun `BE-FIN-159` dan `BE-FIN-160` tahap 1 |
| Wewenang UI | Isi layar, sumber data, dan penjaga mengikuti §29.2–29.3; route, menu, dan izin ditetapkan blueprint Revisi 25 (`FIN-DES-159`); rupa dan penempatan `DEV_DISCRETION` |
| Dependency | `BE-FIN-159` 🟡 [BE] (API register ada di source, build lulus, runtime `NOT RUN`); `BE-FIN-160` 🟡 [BE] (tahap 1; total, status setor, dan PPN masih `null` sampai `BE-FIN-156` dan Lampiran A) |
| Klasifikasi | `HIGH` — layar baru untuk catatan setoran pajak yang tidak dapat diubah atau dihapus; 1 route, 1 view, 3 modal, 4 hook, 1 util, 1 service, 1 berkas konstanta, 1 butir menu |
| Task mode | `FRONTEND` (perintah pemilik: "Kerjakan FE-FIN-112") |
| Target tulis | `QuilvianSystemFrontendDev`, branch `yasmina`; laporan dan penandaan roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `0faba1dfa` + working tree (belum di-commit) |
| Commit backend yang dijadikan rujukan | `0fd66f63` (branch `Yasmina`) + working tree `BE-FIN-157`..`160` yang belum di-commit |
| Tanggal | 9 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; kriteria 1–11 terpetakan ke source; `eslint` 0 error (2 peringatan pola yang sama dengan hook acuan); test baru 30/30; pemeriksa CSS 13 berkas 0 temuan. **Belum:** (a) uji di layar `SP-UAT-01`..`07`, `09`, `10` (`VISUAL CHECK: NOT FEASIBLE`, `MANUAL TEST: NOT FEASIBLE`); (b) API register belum pernah dijalankan (backend `NOT RUN`); (c) angka total pajak, status setor, dan kartu PPN **belum dapat ditunjukkan berisi angka** karena `BE-FIN-156` dan Lampiran A belum ada — layar sudah menampilkan keadaan "kosong beralasan", bukan angkanya (kriteria 2 dan 5, `AC-PJK-14`). `npm run build` `NOT RUN` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Temuan |
| --- | --- |
| Frontend | Tidak ada route `/finance/tax-deposits`, view, hook, service, konstanta, maupun butir menu **Pajak** |
| Backend | `FinanceTaxDepositsController` (`BE-FIN-159`) dan `GET /period-summary` (`BE-FIN-160` tahap 1) sudah ada di source dan ter-build; migration `AddFinTaxDeposit` sudah diterapkan pemilik (9 Desember 2026); runtime belum diuji |
| Ringkasan masa | Selama `BE-FIN-156` dan Lampiran A belum ada, `totalTaxAmount`, `depositStatus`, dan seluruh angka PPN Keluaran/Masukan/selisih bernilai `null` disertai alasan baku; `sources[]` kosong |
| Galat backend | 400/404/409/422 hanya berupa satu pesan (`ApiResponse.message`); tidak ada `errors` per field |

## 2. Proses bisnis dari sisi pengguna

**Contoh:** Rina (petugas pajak) menyetor PPh 21 masa Juli 2027 sebesar Rp 25.000.000 pada 5 Agustus 2027 dan menerima NTPN `ABCD1234EFGH5678`.

| Langkah | Petugas | Sistem |
| ---: | --- | --- |
| 1 | Membuka **Finance › Pajak › Setoran Pajak** | Butir menu hanya tampil bagi pemegang `FinanceTaxDeposit : Read`. Masa bawaan = bulan lalu (WIB) → ringkasan masa dan daftar setoran masa itu dimuat |
| 2 | Membaca ringkasan | Tabel PPh 21/23/4(2)/26: total pajak, jumlah disetor, lencana status setor, setoran terakhir. Total atau status yang kosong tampil "—" **beserta alasannya**, bukan "Belum disetor" atau Rp 0 |
| 3 | Menekan **+ Catat Setoran** (hanya pemegang `Create`) | Modal: jenis pajak, masa (bawaan = masa terpilih), tanggal setor, NTPN, nominal, rekening bank sumber, keterangan |
| 4 | Mengetik NTPN `abcd1234efgh5678` | Tampil berkelompok empat huruf besar `ABCD 1234 EFGH 5678`; dikirim tanpa spasi |
| 5 | Memilih jenis **PPh 21** | Pembanding masa tampil (informasi saja, tidak menahan Simpan) |
| 6 | Menekan **Simpan Setoran** | Tombol terkunci selama permintaan berjalan; setoran tercatat dengan nomor `SPJ…`; layar berpindah ke masa setoran bila berbeda; daftar dan ringkasan dimuat ulang |
| 7 | Salah ketik NTPN → membuka detail → **Batalkan Setoran** (hanya `Cancel`) | Modal meminta alasan 10–500 karakter; sistem mengirim `expectedRowVersion` dari detail |
| 8 | Setelah batal | Baris **tetap tampil**, dicoret dan berlencana **Dibatalkan**, tanpa tombol Batalkan; ringkasan dimuat ulang. Petugas mencatat ulang setoran yang benar |

| Keadaan | Hasil di layar |
| --- | --- |
| Tanggal setor lebih dari hari ini atau sebelum awal masa | Galat di bawah isian tanggal (pesan sama dengan backend) |
| NTPN sama untuk jenis dan masa yang sama (`409`) | Pesan backend di bawah isian NTPN |
| Pesan backend lain yang tidak dikenal, atau `409` pada pembatalan | Alert merah di atas form apa adanya; pada pembatalan, rincian dimuat ulang |
| Tidak ada rekening bank aktif | "Belum ada rekening bank aktif. Tambahkan di Master Data › Rekening Bank." dan **Simpan Setoran** nonaktif |
| Rekening aktif tepat satu | Terpilih otomatis |
| Setoran sudah dibatalkan, dibuka dari sesi lain | Modal Batalkan menampilkan "Setoran ini sudah dibatalkan." dan tombol nonaktif |
| Akun tanpa `Create` / `Cancel` | Tombol **+ Catat Setoran** / **Batalkan** tidak tampil |

Layar **tidak menghitung** total pajak, status setor, maupun selisih PPN: seluruhnya dari `period-summary`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `roadmap/02-frontend-roadmap.md` REV-26; `03-frontend-architecture.md` §29; `contracts/api-contract.md` bagian Y | Kriteria, skema layar, kontrak |
| `FinanceTaxDepositsController.cs`, `FinanceTaxDepositDtos.cs`, `FinanceTaxPeriodSummaryDtos.cs`, `FinanceTaxDepositService.cs`, `FinTaxDeposit.cs` | Alamat, hak akses, bentuk DTO, pesan galat baku, kode dan label jenis pajak |
| Laporan `BE-FIN-159.md`, `BE-FIN-160.md` | Perilaku tahap 1 (`null` + alasan) |
| `medical-service-payable-view.jsx`, `payment-tax-correction-modal.jsx`, `medical-service-payment-modal.jsx`, hook dan service acuannya | Pola layar, modal, hook, penjaga klik ganda |
| `confirm-modal.jsx`, `base-form-control.jsx`, `summary-grid.jsx`, `access-denied-gate.jsx` | Kontrak komponen (`confirmProps.disabled`, `field.formatDisplayValue`/`normalizeValue`, `field.min`/`max`) |

### 3.2 Berkas yang berubah (frontend)

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/lib/constants/finance/tax/tax-deposit-constants.jsx` | **Baru** | Endpoint, resource, aksi, jenis dan label, status, lencana, pesan, awalan pesan galat → field |
| `src/lib/services/finance/tax-deposit-service.js` | **Baru** | `getList`, `getDetail`, `getPeriodSummary`, `getSourceBankAccountOptions`, `create`, `cancel` |
| `src/utils/finance/tax/tax-deposit-utils.jsx` | **Baru** | Fungsi murni: masa dan tanggal WIB, NTPN berkelompok, sanitasi nominal, validasi, isi request, pembaca respons yang mempertahankan `null`, model tampilan ringkasan, pembanding, pemetaan galat |
| `src/lib/hooks/finance/tax/use-tax-deposit-list.jsx` | **Baru** | Saringan, daftar dan ringkasan dimuat terpisah, izin Create/Cancel, state modal, toast, muat ulang setelah catat/batal |
| `src/lib/hooks/finance/tax/use-tax-deposit-form.jsx` | **Baru** | Isian, rekening, pembanding per masa (cache), pra-validasi, galat server per field, penjaga klik ganda |
| `src/lib/hooks/finance/tax/use-tax-deposit-detail.jsx` | **Baru** | Pemuatan detail tanpa `setState` sinkron di efek |
| `src/lib/hooks/finance/tax/use-tax-deposit-cancel.jsx` | **Baru** | Validasi alasan, `expectedRowVersion`, `409` → pesan + muat ulang, penjaga klik ganda |
| `src/components/view/finance/tax/tax-deposit-view.jsx` | **Baru** | Layar: Hero, saringan, tiga bagian ringkasan, daftar, tiga modal |
| `src/components/view/finance/tax/tax-deposit-table-columns.jsx` | **Baru** | Kolom daftar; setoran batal dicoret (`<del>`); aksi Lihat/Batalkan |
| `src/components/view/finance/tax/tax-deposit-summary-columns.jsx` | **Baru** | Kolom dua tabel ringkasan |
| `src/components/view/finance/tax/tax-deposit-create-modal.jsx` | **Baru** | Modal Catat Setoran Pajak |
| `src/components/view/finance/tax/tax-deposit-detail-modal.jsx` | **Baru** | Modal Detail Setoran |
| `src/components/view/finance/tax/tax-deposit-cancel-modal.jsx` | **Baru** | Modal Batalkan Setoran |
| `src/components/view/finance/tax/tax-deposit-info-rows.jsx` | **Baru** | Baris label–nilai bersama (kelas `medical-service-payment.module.css` yang sudah ada) |
| `src/app/finance/tax-deposits/page.jsx` | **Baru** | Route tipis (`metadata` + view) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+18) | Grup **Pajak** (`financeTax`) › **Setoran Pajak** (`financeTaxDeposit`, `/finance/tax-deposits`, `FinanceTaxDeposit : Read`), di antara Transaksi A/P dan Cutover & Subledger |
| `tests/unit/finance-tax-deposit.test.mjs` | **Baru** | 30 test (bagian 6) |

Tidak ada CSS Module baru. Tidak ada registrasi resource lain di frontend: izin dibaca dari hak efektif backend lewat `usePermission`, dan satu-satunya tempat menyebut resource/route selain konstanta adalah `menu-items.jsx`. Akhir baris berkas frontend CRLF mengikuti repositori.

### 3.3 Kepatuhan arsitektur frontend

Alur `route tipis → view → hook → service → InstanceAxios`; `utils` murni tanpa React/Axios; `constants` tanpa logika. Modal hanya dipasang saat dibuka sehingga setiap pembukaan mulai dari state bersih. Alamat, resource, aksi, kode jenis pajak, label, dan nama field request **dicocokkan dengan sumber backend oleh test**, bukan dengan service FE sendiri. Daftar dan ringkasan memakai `AbortController` dan hasil yang membawa kuncinya sendiri, sehingga hasil usang tidak pernah tampil.

### 3.4 Gerbang tampilan

**Modul referensi visual:** Daftar Utang Jasa Medis (`FE-FIN-108`) dan modal Bayar Jasa Tenaga Medis / Koreksi Pajak (`FE-FIN-110`/`111`).

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Judul, breadcrumb, tombol **+ Catat Setoran** | `Hero`, `FinanceBreadcrumb`, `BaseButton` | `REUSE` | — |
| Saringan masa, jenis, status, jumlah baris, cari | `DataFilter` + `FilterSelect` | `REUSE` | — |
| Bagian Pajak Dipotong / Dibayar Sendiri / PPN / Daftar | `BaseDetailSection` | `REUSE` | — |
| Tabel ringkasan (dua) dan tabel setoran | `DataTable` (hanya `column.render`) + `StatusBadge` (`status` + `label`) + `Pagination` | `REUSE` | Kunci lencana yang sah: `warning`, `info`, `active`, `inactive` |
| Kartu PPN | `SummaryGrid` `layout="stacked"` | `REUSE` | Nilai teks non-angka ("—", "Rp …") ditampilkan apa adanya |
| Catatan jendela baca, galat, peringatan | `InformationAlert` | `REUSE` | — |
| Modal Catat, Detail, Batalkan | `ConfirmModal` (`confirmProps.disabled` untuk syarat simpan, `loading` untuk sibuk, `requireReason` untuk alasan) | `REUSE` | — |
| Isian modal (jenis, masa, rekening, tanggal, NTPN, nominal, keterangan) | `BaseNativeSelectField`, `BaseDateField` (`min`/`max`), `BaseTextField` (`formatDisplayValue`/`normalizeValue`), `BaseTextAreaField` | `REUSE` | — |
| Toast hasil | `ToastStack` | `REUSE` | — |
| Setoran batal dicoret | Elemen semantik `<del>` di dalam `column.render` | `COMPOSE` | Tanpa CSS baru |
| Baris label–nilai di modal Detail/Batalkan | Kelas `summaryList`/`summaryRow` pada `medical-service-payment.module.css` | `COMPOSE` | CSS Module domain Finance yang sudah ada |
| Dua tombol aksi per baris | `BaseButton` + utilitas Bootstrap `d-flex gap-2` | `COMPOSE` | Utilitas ada di `bootstrap.min.css` |

`UI GATE: PASS — 14 elemen: REUSE 11, COMPOSE 3, EXTEND 0, WRAP 0, NEW 0`

Tidak ada elemen `NEW` atau `EXTEND`, sehingga tidak ada keputusan yang menunggu pemilik. **Delta dari roadmap:** roadmap menyebut "kartu ringkasan per jenis"; `SummaryGrid` tidak dapat memuat lencana status per jenis, sehingga ringkasan per jenis dibuat sebagai **tabel** per kelompok (dipotong/dipungut, dibayar sendiri) — rupa `DEV_DISCRETION`; isi dan sumber datanya sama dengan kriteria. Rekening sumber memakai `BaseNativeSelectField` (daftar pendek, pola sama dengan `FE-FIN-110`), bukan `ResourceFilterSelect` seperti tertulis di kolom Reuse roadmap.

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <7 berkas view/modal/kolom>
OK — 7 berkas diperiksa, 0 temuan.
$ ... <4 hook, util, route>
OK — 6 berkas diperiksa, 0 temuan.
$ (sebelum perbaikan) tax-deposit-view.jsx:79 CLASS-TIDAK-ADA "finance-tax-deposit-page" → dihapus; kelas pembungkus diganti administrator-region-page
$ grep <button|<table|<input|<select|<textarea, pola Tailwind, variant="outline", UUID, warna heks, style inline pada src/components/view/finance/tax
0 temuan
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/finance/tax-deposits` (daftar + ringkasan), modal Catat, Detail, Batalkan | — | — |

`VISUAL CHECK: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent (larangan menjalankan otomatis tanpa permintaan pemilik). Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat daftar / ringkasan | Teks memuat pada tabel / alert info pada bagian ringkasan; keduanya dimuat terpisah |
| Daftar kosong | "Belum ada setoran untuk masa ini." + arahan ubah masa/saringan atau catat setoran |
| Gagal memuat daftar | `InformationAlert` merah dengan pesan backend; ringkasan tidak terpengaruh |
| Gagal memuat ringkasan | Alert merah + **Coba Lagi**; angka masa sebelumnya dibuang, tidak ditampilkan di bawah masa baru |
| `403` (tanpa `Read`) | `AccessDeniedGate` |
| Total/status/PPN `null` (tahap 1) | "—" beserta alasan dari backend; lencana kosong; bukan "Belum disetor" atau Rp 0 |
| Modul sumber tidak tersedia | Baris kecil "{modul}: tidak tersedia ({alasan})" di bawah total |
| Menyimpan / membatalkan | Isian dan tombol nonaktif, tombol terkunci; klik kedua ditahan penjaga ref |
| Galat 400 per field | Di bawah isian yang bersangkutan (awalan pesan baku dipetakan ke field) |
| Galat 409/422/lain | Alert di atas form apa adanya; pada pembatalan 409 rincian dimuat ulang dan induk memuat ulang daftar + ringkasan |
| Berhasil | Toast sukses; modal menutup; daftar dan ringkasan dimuat ulang |

## 5. Endpoint yang dikonsumsi

#### Corporate / Finance Management / Tax Deposit

Base URL: `/api/v1/corporate/finance-management/tax-deposits` (`FinanceTaxDepositsController`; di frontend `/v1/corporate/finance-management/tax-deposits` karena `InstanceAxios` sudah berprefiks `/api`)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar setoran (`periodCode`, `depositTaxType`, `status`, `search`, `pageNumber`, `pageSize`) | `FinanceTaxDeposit : Read` |
| `GET` | `/{id}` | Detail setoran beserta `rowVersion`, alasan, dan pelaku pembatalan | `FinanceTaxDeposit : Read` |
| `GET` | `/period-summary` | Ringkasan masa (`periodCode`): setoran per jenis, `readWindow`, status, PPN | `FinanceTaxDeposit : Read` |
| `GET` | `/source-bank-account-options` | Pilihan rekening bank aktif (nilai ID tidak ditampilkan) | `FinanceTaxDeposit : Create` |
| `POST` | `/` | Catat setoran (`201`) | `FinanceTaxDeposit : Create` |
| `POST` | `/{id}/cancel` | Batalkan setoran: `{ reason, expectedRowVersion }` | `FinanceTaxDeposit : Cancel` |

Tidak ada endpoint baru; tidak ada perubahan backend.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada konstanta, service, util, hook, view, route, dan test baru | `0 errors`, `2 warning` (`react-hooks/set-state-in-effect` pada `useEffect(() => { fetchList(); })` dan `fetchSummary()` di `use-tax-deposit-list.jsx`) | `PASS` | Pola yang sama dan jumlah peringatan yang sama dengan hook acuan `use-medical-service-payable-list.jsx` (2 peringatan) |
| `npx eslint src/utils/menu-sidebar/menu-items.jsx` | Bersih | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/finance-tax-deposit.test.mjs` | 30/30: kecocokan route/resource/aksi/sub-alamat dengan controller backend; delapan kode dan label dengan `FinTaxDepositTypes`; field request dengan DTO backend; pesan yang sama dengan service backend; masa bawaan WIB (31 Des 20:00 UTC = 1 Jan WIB); label masa dan tanggal tanpa pergeseran zona; NTPN berkelompok/tanpa spasi; nominal tanpa sen; validasi dan batas alasan; pemetaan galat; pembaca daftar dan ringkasan; tahap 1 `null` beralasan; kartu PPN; status setor; baris dibayar sendiri; catatan jendela baca; pembanding; parameter daftar; penjagaan menu, izin, klik ganda, muat ulang, elemen mentah | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | 13 berkas, 0 temuan (satu temuan awal diperbaiki) | `PASS` | Bagian 3.4 |
| Grep anti-regresi | 0 temuan | `PASS` | Bagian 3.4 |
| 66 berkas test yang menyebut `menu-items`/`menu-sidebar` | 840 test: 799 lulus, 41 gagal. Himpunan 41 kegagalan **identik** dengan dan tanpa entri menu baru (satu-satunya selisih: test menu `FE-FIN-112` sendiri) → bukan akibat task ini (modul lain: HRD, Payroll, RWI, Lab, Master Data, Logistik, Hemodialisa, dsb.) | `PASS` untuk non-regresi | Perbandingan dua kali jalan; berkas menu dipulihkan dan diverifikasi `cmp` |
| Suite penuh `npm run test:unit` | Tidak dijalankan | `NOT RUN` | Hanya berkas terkait yang dijalankan |
| `npm run build` | Tidak dijalankan | `NOT RUN` | Tidak diminta pemilik |
| API register terhadap backend nyata | Tidak dijalankan | `NOT RUN` | Backend `BE-FIN-159`/`160` belum dijalankan |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/finance-tax-deposit.test.mjs — PASS (30/30)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent; backend belum pernah dijalankan terhadap register. Panduan uji manual (prasyarat: backend `BE-FIN-157`..`160` ter-build dan berjalan; migration `AddFinTaxDeposit` sudah diterapkan; akun dengan `FinanceTaxDeposit` Read, Create, Cancel lewat Pengaturan → Manajemen Role → Akses Role; sedikitnya satu rekening bank aktif di Master Data › Rekening Bank; satu akun lain hanya `Read`):

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka sidebar sebagai akun `Read` | Grup **Pajak** › **Setoran Pajak** tampil; akun tanpa `Read` tidak melihatnya (`SP-UAT-09`) |
| M2 | Buka `/finance/tax-deposits` | Masa terpilih = bulan lalu; ringkasan memuat; PPh 21/23/4(2)/26 berstatus kosong **beralasan** (tahap 1), bukan "Belum disetor"; kartu PPN "—" dengan alasan (`SP-UAT-06`, `07`) |
| M3 | Tabel Dibayar Sendiri | PPh 25, PPh 29, Pajak Lainnya: "Belum ada setoran" bila kosong |
| M4 | Tekan **+ Catat Setoran** pada akun `Read` saja | Tombol tidak tampil |
| M5 | Akun `Create`: buka modal, ketik NTPN `abcd1234efgh5678` | Tampil `ABCD 1234 EFGH 5678`; rekening tanpa ID; masa bawaan = masa terpilih |
| M6 | Pilih tanggal setor besok, lalu kosongkan NTPN, lalu nominal 0 | Galat di bawah masing-masing isian tanpa permintaan jaringan (`SP-UAT-04`) |
| M7 | Simpan setoran sah (contoh PPh 21 masa lalu Rp 25.000.000) | Toast sukses; daftar memuat setoran bernomor `SPJ…`; "Sudah Disetor" pada ringkasan PPh 21 naik; klik ganda cepat pada Simpan hanya menghasilkan satu setoran |
| M8 | Catat setoran dengan jenis, masa, dan NTPN yang sama | Pesan backend "NTPN ini sudah tercatat…" di bawah isian NTPN (`SP-UAT-05`) |
| M9 | Hapus semua rekening aktif lalu buka modal Catat | Pesan arahan dan **Simpan Setoran** nonaktif; pulihkan rekening setelahnya |
| M10 | Buka detail setoran | Semua baris terisi; rekening berupa nama bank + empat digit |
| M11 | Akun `Cancel`: batalkan dengan alasan 5 karakter | Galat alasan; tidak ada permintaan jaringan |
| M12 | Batalkan dengan alasan sah (`SP-UAT-03`) | Baris tetap tampil, dicoret, lencana **Dibatalkan**; tombol Batalkan hilang; jumlah disetor pada ringkasan turun |
| M13 | Dari sesi lain batalkan setoran yang sama lebih dulu, lalu batalkan dari sesi ini (`SP-UAT-10`) | Pesan backend 409 + "Data dimuat ulang."; rincian menunjukkan sudah dibatalkan; daftar dan ringkasan dimuat ulang |
| M14 | Catat setoran bermasa lain dari masa terpilih | Layar berpindah ke masa itu dan setoran langsung terlihat |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Menu dan tombol dijaga `Read`/`Create`/`Cancel`; tanpa nama peran | Terpenuhi di source | `menu-items.jsx` (`requiredPermission`); `usePermission(resource, actions.create/cancel)`; `canCancelRow`; test penjagaan sumber |
| (2) Masa bawaan bulan lalu; ringkasan per jenis dipotong/dipungut dengan total, rincian modul, disetor, lencana, setoran terakhir | **Sebagian** | Bentuk layar dan pembaca terpenuhi dan diuji; **angka total, rincian modul, dan lencana belum berisi** karena `BE-FIN-160` tahap 1 mengirim `null` (menunggu `BE-FIN-156` + Lampiran A) |
| (3) Status kosong beralasan bukan "Belum disetor" | Terpenuhi di source | `describeTaxPeriodStatus`, `buildWithheldSummaryRows`; test tahap 1 |
| (4) PPh 25, 29, Pajak Lainnya hanya jumlah disetor; kosong "Belum ada setoran" | Terpenuhi di source | `buildSelfPaidSummaryRows`; test |
| (5) Kartu PPN tanpa lencana; "—" + `emptyReason` bila sumber tak tersedia | **Sebagian** | Kartu, "—", dan alasan terpenuhi dan diuji; **angka Keluaran/Masukan/selisih** (`AC-PJK-14`: 40.000.000 − 25.000.000 = 15.000.000) belum dapat ditunjukkan sebelum Lampiran A |
| (6) Catatan jendela baca dari `readWindow` | Terpenuhi di source | `buildReadWindowNote`; test |
| (7) Tabel setoran, saringan jenis/status/cari, setoran batal bertanda dan tak dapat dibatalkan ulang | Terpenuhi di source | Kolom daftar, `<del>`, `canCancelRow`; test |
| (8) Modal Catat: delapan jenis, NTPN berkelompok dan tanpa spasi, rekening tanpa ID, pesan tanpa rekening, pembanding tak menahan simpan, 400 per field, 409/422 di atas form, tidak dapat ditekan dua kali | Terpenuhi di source | `tax-deposit-create-modal.jsx`, `use-tax-deposit-form.jsx`; test |
| (9) Modal Batalkan: ringkasan setoran, alasan 10–500, `expectedRowVersion`, 409 → pesan + muat ulang | Terpenuhi di source | `tax-deposit-cancel-modal.jsx`, `use-tax-deposit-cancel.jsx`; test |
| (10) Sesudah catat/batal, tabel dan ringkasan dimuat ulang | Terpenuhi di source | `handleCreated`, `handleCancelled` → `refreshAll`; test |
| (11) Keadaan memuat, kosong, gagal, tanpa hak akses | Terpenuhi di source | Bagian 4; `AccessDeniedGate` |
| DoD: `SP-UAT-01`..`07`, `09`, `10` terbukti di layar | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M14 |
| DoD: laporan task dengan bagian 3.4 lengkap | Terpenuhi | Dokumen ini |

## 8. Delta, risiko, dan catatan penutup

| Hal | Isi |
| --- | --- |
| **Delta terhadap roadmap** | (a) Ringkasan per jenis berupa tabel, bukan kartu (bagian 3.4); (b) rekening sumber memakai `BaseNativeSelectField`, bukan `ResourceFilterSelect`; (c) "registrasi resource pada pemeriksa akses frontend" tidak diperlukan karena tidak ada registri terpisah — izin dibaca dari hak efektif backend |
| **Tahap 1 backend** | Total, status setor, dan PPN `null` sampai `BE-FIN-156`/Lampiran A. Layar sudah benar untuk kedua tahap; tidak ada perubahan frontend yang dibutuhkan saat tahap 2 tiba, tetapi uji ulang `SP-UAT-01`, `02`, `07` dan kriteria (2), (5) wajib dilakukan saat itu |
| **Pemetaan galat per field** | Backend tidak mengirim galat per field; layar memetakan awalan pesan baku (`NTPN…`, `Tanggal setor…`, dst.) ke isian. Bila pesan backend berubah, galatnya jatuh ke alert di atas form (aman, hanya kurang presisi). Tiga pesan "wajib dipilih" (jenis, masa, rekening) hanya sisi layar |
| **Aturan hanya sisi layar** | Rentang tanggal setor (awal masa sampai hari ini WIB) memakai `BaseDateField` `min`/`max` (opt-in). Backend tetap pemutus akhir dan memakai tanggal server |
| **Masa tidak valid** | `FilterSelect` tidak punya opsi kosong, sehingga masa selalu terisi (tombol Atur Ulang mengembalikan bulan lalu). Cabang "Pilih masa pajak untuk melihat ringkasan." hanyalah penjaga defensif; tidak dapat dicapai lewat pemilih dan tidak diuji di layar |
| **Peringatan lint** | Dua peringatan `set-state-in-effect` pola pemuatan awal yang sama dengan hook acuan; bukan galat |
| **Kegagalan test lain** | 41 test gagal di modul lain, identik dengan dan tanpa entri menu baru; bukan bagian task ini dan tidak diperbaiki |
| **Grup menu** | Grup **Pajak** hanya memuat satu butir dan mengikuti pola penyaringan menu yang ada; tampil bagi pemegang `FinanceTaxDeposit : Read` (diverifikasi lewat M1) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Frontend: `M` `menu-items.jsx`; `??` berkas baru (konstanta, service, util, hook, view, route, test). Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik: jalankan build backend dan frontend, uji manual M1–M14, lalu laporkan hasilnya. (2) `BE-FIN-156` dan tahap 2 `BE-FIN-160` menunggu Lampiran A (Accounting); sesudahnya uji ulang kriteria (2), (5) |
| **Pembaruan 10 Desember 2026** | `BE-FIN-156` dan tahap 2 `BE-FIN-160` selesai di source backend (build **PASS**, 11 Desember 2026), tanpa perubahan bentuk respons, sehingga frontend tidak diubah. Sesudah backend dijalankan, uji ulang kriteria (2), (5): angka PPh 23 dan 4(2) serta PPN Masukan semestinya terisi; total PPh 21/26 dan PPN Keluaran/selisih tetap kosong beralasan sampai Payroll dan Billing menyediakan antarmuka |
