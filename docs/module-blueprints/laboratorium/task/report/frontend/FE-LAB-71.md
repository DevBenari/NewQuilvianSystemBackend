# Laporan Perubahan Frontend — `FE-LAB-71`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-71` |
| Judul | Penyelesaian order: butir *Kritis belum dilaporkan* |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-71` |
| Trace | `F23-9`; `FR-25.10`; `AC-402` (sisi layar) |
| Contract version | `LAB-API-v1` **`r53`** 48.7; `VAL-202`, `VAL-146` |
| Dependency | `BE-LAB-118` (*Selesai — batas verifikasi* 2026-12-11); tautan panel dari `FE-LAB-69`/`FE-LAB-70` |
| Wewenang UI | `F23-9` `approved` 2026-12-10; tata letak di dalam dialog yang ada `DEV_DISCRETION` (`LAB-DEC-010`) |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `e822eaef3` + working tree (belum di-commit; bersama `FE-LAB-70`) |
| Tanggal | 2026-12-15 |
| Status | ✅ **Selesai** — unit 5/5 baru (+1 uji lama diperbarui), E2E 3/3 API tiruan, empat kontrol mutasi tertangkap, regresi E2E Lab 32/32, lint nol galat, build lulus. UAT layar devYoga lulus 2026-12-15 (`409` *Kritis belum dilaporkan* → laporan → `200`) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `lab-order-process-rules.js` | `readCompletionBlockers` + `kind` (kosong = `NotReleased`, bentuk sebelum `r53`) dan `criticalEventId`; **baru** `LAB_COMPLETION_BLOCKER_KIND`, `groupCompletionBlockers` (urutan backend dipertahankan per kelompok); cadangan pesan `409` tanpa kalimat server mengikuti aturan backend (`VAL-202` hanya bila seluruh butir kritis, selain itu `VAL-146`) |
| `use-lab-monitoring.jsx` | `completeNotReleasedBlockers`, `completeCriticalBlockers`, `completeCriticalPanelAvailable`, `openCompleteCriticalPanel` — token pesanan sama dengan halaman hasil lain; dialog ditutup sebelum berpindah |
| `lab-monitoring-view.jsx` | Dialog *Selesaikan Pesanan*: bagian *Pemeriksaan yang belum dirilis* dan bagian *Kritis belum dilaporkan* (nama pemeriksaan, petunjuk *Laporkan ke dokter lewat panel Kejadian Kritis…*, tombol **Buka Panel Kejadian Kritis**) terpisah; kalimat pengantar menyebut hasil kritis |
| `lab-critical-watchlist-rules.js` | **Baru** `resolveCriticalPanelHrefForMonitoring(kunciDaftar, token)` — kunci Daftar Pasien Lab → halaman hasil + `#lab-critical-events` |
| `tests/unit/lab-order-complete-critical-fe71-rules.test.mjs` | **Baru** — 5 uji |
| `tests/unit/lab-order-complete-rules.test.mjs` | Harapan contoh 31.3 ditambah `kind: "NotReleased"`, `criticalEventId: ""` (bentuk keluaran bertambah; kompatibilitas dinyatakan) |
| `tests/e2e/lab-order-complete-critical.spec.mjs` | **Baru** — 3 uji |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-order-complete-critical-fe71-rules` | **5/5**. `details[]` campuran (`kind`, `criticalEventId`, urutan); PascalCase, `kind` kosong = belum dirilis, `kind` asing tidak dianggap kritis; pengelompokan; pesan server apa adanya + cadangan `VAL-202`/`VAL-146`; tautan panel per kunci daftar (PK, MB, PA; kunci asing → tanpa tautan) |
| E2E `lab-order-complete-critical.spec.mjs` (dev 3711, API tiruan) | **3/3**. (1) `409` campuran: pesan `VAL-146`, *Glukosa Puasa — Tervalidasi* hanya di bagian belum dirilis, *Kalium* hanya di bagian kritis; *Buka Panel Kejadian Kritis* → halaman hasil PK `…/{token}#lab-critical-events` tanpa GUID pesanan, panel termuat dan terlihat. (2) `409` hanya kritis: pesan `VAL-202`, nol bagian belum dirilis; *Selesaikan* lagi → `200`, dialog tertutup. (3) Bentuk lama tanpa `kind`: hanya bagian belum dirilis, nol bagian/tombol kritis |
| Kontrol mutasi (HMR, satu per satu, dipulihkan) | M1 `kind` diabaikan → (1) gagal; M2 tombol tidak bernavigasi → (1) gagal; M3 `kind` kosong dianggap kritis → (3) gagal; M4 dialog tidak tertutup sesudah `200` → (2) gagal. `git diff --stat` sama sebelum dan sesudah |
| Regresi E2E Lab | **32/32**: `FE-LAB-71` 3, `FE-LAB-70` 5, `FE-LAB-69` 7, Daftar Pasien Lab (`lab-reschedule-worklist`, `lab-monitoring-r18-filters`, `lab-monitoring-gender-icon`) 17 |
| Tangkapan layar (1280 px) | Dialog `409` campuran — dua bagian terpisah, tombol merah di bagian kritis; diperiksa visual. Temuan: bagian kritis semula menulis *Kalium — Kritis belum dilaporkan* di bawah judul yang sama — diringkas menjadi nama pemeriksaan |
| Regresi unit seluruh frontend | 6.452 uji, **162 gagal — sama dengan baseline**, seluruhnya modul lain |
| Lint berkas berubah | Nol galat, nol peringatan |
| Build `next build` | Lulus (exit 0). Server dev uji dimatikan lebih dulu |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| Kontrak vs source | Tidak ada delta: `LabOrderCompletionBlockedItem` (`Kind`, `CriticalEventId`) dan pesan `VAL-146`/`VAL-202` di source `BE-LAB-118` sama dengan `r53` 48.7 |
| Pesan pada `409` campuran | Backend memakai kalimat `VAL-146` bila ada butir belum dirilis (48.7), sehingga kalimat atas tidak menyebut kritis; bagian *Kritis belum dilaporkan* di bawahnya yang memberi tahu. Tidak diubah di layar — kalimat server dipakai apa adanya |
| Disiplin | *Selesaikan* hanya terpasang di Daftar Pasien PK dan Mikrobiologi (`LAB-DEC-190`); tautan PA tetap ditangani aturan, tidak terjangkau dari dialog ini |
| Butir PA | Backend menunjuk pemeriksaan pertama pesanan sebagai `examinationId` butir kritis PA; kunci baris dialog memakai `criticalEventId` sehingga tidak bentrok |

## 4. Di luar cakupan

- Lonceng navbar — `LAB-COORD-026` (`F23-10`).

## 5. UAT layar devYoga

Dijalankan 2026-12-15 di devYoga lewat FE dev 3000 dan backend lokal 7184 (build 14 Des 12.00 yang memuat S5; `Runtime__Role=Web` supaya worker SDM tidak menulis ke database, `Seeders__ContinueOnFailure=true` karena migration Pengadaan `20261204…ProcurementContract` belum diterapkan di devYoga), dengan akun asli: Gilang Mahendra (Analis Laboratorium) dan dr. Bima Prasetya, Sp.PK (Kepala Instalasi, satu-satunya pemegang `LAB-VAL-PK`/`LAB-REL-PK`). Data: pesanan **LAB-RSMMC-000002** (PK, pasien RM 00-00-00-13, satu pemeriksaan Kalium), batas kritis Kalium 2,5/6,5 mmol/L disetujui dan berlaku 15 Des 07.00, setelan batas waktu PK v1 (tingkat 1 30 menit ke Kepala Instalasi, tingkat 2 30 menit ke dr. Bima). Hasil akhir dicocokkan dengan kueri baca-saja.

| Langkah | Hasil |
| --- | --- |
| Gilang: Daftar Pasien PK (Tanggal Mulai 9 Sep, No. RM 00-00-00-13) → *Aksi pesanan* → *Selesaikan* | Dialog menyebut hasil kritis belum dilaporkan pada kalimat pembuka |
| *Selesaikan* (kejadian belum dilaporkan) | `PUT …/complete` `409` `LAB_ORDER_COMPLETION_BLOCKED`, satu butir `kind: CriticalEventUnreported` + `criticalEventId`, pesan `VAL-202` *Order belum dapat diselesaikan karena masih ada hasil kritis yang belum dilaporkan.*; dialog menampilkan hanya bagian **Kritis belum dilaporkan — Kalium**, petunjuk, dan *Buka Panel Kejadian Kritis*; bagian *belum dirilis* tidak ada |
| *Buka Panel Kejadian Kritis* | Dialog tertutup; halaman hasil PK `#lab-critical-events` dengan panel di viewport |
| Laporan baca ulang (lihat `FE-LAB-69`) lalu *Selesaikan* lagi | `PUT …/complete` `200` *Order laboratorium selesai dikerjakan.*; dialog tertutup; baris 000002 **Selesai**; kueri baca-saja: `OrderStatus = Completed` |
