# Laporan Perubahan Frontend — `FE-CRM-013`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-CRM-013` |
| Judul | Batal berdana dan label pembalikan di detail membership |
| Slice | `MVP-3`, `EPIC CRM-11` Batal berdana |
| Roadmap | `roadmap/frontend-roadmap.md` bagian "Revisi 1b — `MVP-3` dan `MVP-4`", rincian `FE-CRM-013` |
| Trace | `FR-CRM-111`, `FR-CRM-113`; `CRM-ASM-001`, `CRM-DEC-042`, `CRM-DEC-046`; `03-frontend-architecture.md` revisi 1b bagian 1b.1 |
| Contract version | API `v3` (perubahan perilaku `POST /admin/{id}/cancel`; ruas `hasReversal` pada ringkasan tagihan), `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Wewenang UI | `CRM-FE-006` (`approved`): bentuk dialog dan warna label `DEV_DISCRETION`. Kalimat peringatan diambil apa adanya dari `03-frontend-architecture.md` 1b.1 |
| Dependency | Uji nyata: `BE-CRM-030` (`HasReversal` di ringkasan tagihan) dan `BE-CRM-033` (batal berdana) **belum dibangun** |
| Klasifikasi | `LIGHT`: satu util, satu ruas normalisasi, satu label, wiring hook + uji |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev`. Lintas repository hanya laporan ini, roadmap, dan `requirement-traceability.md` modul `crm-membership` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `0869e2551` (branch `YogaV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `75091952` |
| Tanggal | 2026-12-04 |
| Status | Layar selesai dan terbukti dengan API tiruan. 2026-12-04 peringatan batal berdana, penolakan tanpa alasan, dan batal berdana terbukti di layar terhadap backend lokal dengan akun asli. Label "Pembayaran Dibalik" pada data asli **terhalang**: Billing belum punya jalur pembalikan tender (lihat pembaruan terakhir) |

---

## 1. Keadaan yang ditemukan di awal

- Dialog batal (`patient-membership-action-dialog.jsx`) sudah menerima `cancelHint` dan
  menampilkannya sebagai peringatan kuning. Untuk Menunggu Pembayaran isinya selalu "Tagihan iuran
  pendaftaran ini ikut diminta untuk dibatalkan.", tanpa membedakan tagihan yang sudah menerima dana.
- Ringkasan tagihan di detail (`feeCharge`) dinormalkan oleh `normalizeFeeChargeSummary`. Ruas
  `hasReversal` belum dibaca, sehingga tidak ada cara menampilkan "Pembayaran Dibalik".
- Pesan backend sudah tampil apa adanya: sukses lewat toast (`response.message`), 400/409 di atas
  isian dialog (`getErrorMessage`). Bagian ini tidak perlu diubah.
- Source backend saat ini (`PatientMembershipService.cs`) masih menolak batal berdana dengan 409
  "Iuran sudah diterima di Kasir…". Perilaku 200 baru ada setelah `BE-CRM-033`.

---

## 2. Proses bisnis dari sisi pengguna

| Keadaan membership | Status tagihan | Yang dilihat petugas di dialog Batalkan |
| --- | --- | --- |
| Menunggu Pembayaran | Dibayar Sebagian Rp 1.000.000 | "Dana Rp 1.000.000 sudah diterima. Setelah dibatalkan, dana tercatat Perlu Refund dan dikembalikan lewat Kasir." |
| Menunggu Pembayaran | Belum Dibayar | Keterangan lama: "Tagihan iuran pendaftaran ini ikut diminta untuk dibatalkan." |
| Menunggu Pembayaran | Lunas (aktivasi tertunda) | Keterangan lama. Backend menolak 409 "Iuran sudah lunas dan aktivasi sedang disinkronkan…", tampil apa adanya |
| Aktif / Terjadwal | apa pun | Keterangan lama per status, tanpa peringatan dana |

Contoh: Gold Rp 2.400.000 baru dibayar Rp 1.000.000. Petugas membuka Batalkan, membaca peringatan
dana, memilih "Permintaan pasien", menulis alasan, lalu menyimpan. Toast menampilkan pesan backend
"Membership dibatalkan. Dana Rp 1.000.000 yang sudah diterima tercatat Perlu Refund di Kasir."

Bila tagihan pernah mengalami pembalikan pembayaran di Kasir, bagian **Informasi Tagihan &
Pembayaran Membership** menampilkan label merah "Pembayaran Dibalik" di bawah status tagihan.

Peringatan dana **menggantikan** keterangan umum Menunggu Pembayaran, karena keterangan umum
("tagihan ikut diminta dibatalkan") tidak menyebut bahwa dana tetap tercatat sebagai Perlu Refund.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `.../patient-memberships/detail/patient-membership-action-dialog.jsx` | Tempat peringatan tampil (`cancelHint`) |
| `.../patient-memberships/detail/patient-membership-fee-charge-section.jsx` | Bagian tagihan di detail |
| `src/lib/hooks/.../use-master-data-patient-membership-detail.jsx` | Sumber `cancelHint`, `feeCharge`, penanganan pesan 200/409 |
| `src/utils/health-services/billing-management/membership-fee-charge-utils.js` | `normalizeFeeChargeSummary`, `MEMBERSHIP_FEE_STATUS`, `getChargeSyncState` |
| `contracts/api-contract.md` bagian "Perubahan `POST /admin/{id}/cancel`", `02-backend-architecture.md` bagian 15.5 | Kontrak target |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/utils/.../patient-membership/patient-membership-action-utils.jsx` | Diperbarui | `getPatientMembershipFundedCancelWarning(item, feeCharge)`: kalimat peringatan hanya bila status membership Menunggu Pembayaran, status tagihan `PARTIALLY_PAID`, dan dana > 0. Nominal dari `feeCharge.paidAmount`, format `formatCurrency` modul CRM. Akhir baris CRLF dipertahankan |
| `src/utils/health-services/billing-management/membership-fee-charge-utils.js` | Diperbarui | `normalizeFeeChargeSummary` menambah `hasReversal` (bawaan `false` bila ruas tidak dikirim) |
| `src/lib/hooks/.../use-master-data-patient-membership-detail.jsx` | Diperbarui | `cancelHint` dibentuk sesudah `feeCharge`: peringatan dana bila berlaku, selain itu keterangan lama |
| `.../detail/patient-membership-fee-charge-section.jsx` | Diperbarui | `StatusBadge` "Pembayaran Dibalik" (`danger`, teks) bila `feeCharge.hasReversal` |
| `tests/unit/crm-membership-funded-cancel.test.mjs` | Baru | 5 uji (`FE-CRM-013` dan `FE-CRM-014`) termasuk kontrol negatif |
| `tests/e2e/crm-membership-detail-screen.spec.mjs` | Diperbarui | 3 skenario layar dengan API tiruan |

Dialog batal sendiri tidak berubah: ia sudah menampilkan `cancelHint` sebagai peringatan.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Ringkasan tagihan belum dimuat (`feeCharge` kosong) | Keterangan lama, tanpa peringatan dana |
| Dibayar Sebagian, dana > 0 | Peringatan dana dengan nominal |
| Dibayar Sebagian tetapi dana 0 (data janggal) | Keterangan lama |
| Batal tanpa alasan atau kategori | Ditolak di layar, tanpa permintaan ke backend (`UAT-24`) |
| 200 | Toast berisi pesan backend apa adanya, detail dimuat ulang |
| 409 | Pesan backend apa adanya di atas isian dialog |
| `hasReversal` tidak dikirim / `false` | Tanpa label |

---

## 5. Endpoint yang dikonsumsi

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/{id}` (sudah ada) | Detail + ringkasan `feeCharge` (ruas baru `hasReversal`, API `v3`) | `PatientMembership : Read` |
| `POST` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/{id}/cancel` (sudah ada) | Batal. Body tetap `{ category, reason, expectedRowVersion }` | `PatientMembership : Cancel` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/crm-membership-funded-cancel.test.mjs tests/unit/crm-membership-detail.test.mjs tests/unit/membership-fee-charge-utils.test.mjs tests/unit/crm-membership-registration.test.mjs` | 55 dari 55 lulus (5 baru) | `PASS` | Keluaran perintah |
| Kontrol negatif (mutasi sementara): syarat `PARTIALLY_PAID` dilepas, `hasReversal` dipaksa `false`, label kategori 5 dihapus | 3 uji gagal sesuai mutasi; setelah dipulihkan 5/5 lulus | `PASS` | Keluaran perintah |
| `npx eslint` pada berkas yang berubah + uji baru | Tanpa error dan peringatan | `PASS` | Keluaran perintah |
| E2E `tests/e2e/crm-membership-detail-screen.spec.mjs` (`next dev` `localhost:3711`, API tiruan) | 14 dari 14 lulus (11 lama sebagai regresi + 3 baru) | `PASS` | Keluaran Playwright, tangkapan layar di scratchpad |
| Pemeriksaan visual tangkapan layar | Peringatan dana terbaca utuh di dialog; label "Pembayaran Dibalik" tampil di bawah "Dibayar Sebagian" tanpa terpotong | `PASS` | `fe-crm-013-peringatan.png`, `fe-crm-013-014-label.png` |
| `node --import ./tests/helpers/register.mjs --test tests/unit/` | 6.138 uji, 5.980 lulus, **158 gagal**, sama dengan baseline (6.133 + 5 baru). Tidak ada kegagalan CRM | `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |
| `npm run build` | Tidak dijalankan. Perubahan kecil, halaman dikompilasi `next dev` dan diuji E2E | `NOT RUN` | — |

Skenario E2E (seluruhnya API tiruan):

| Skenario | Yang dibuktikan |
| --- | --- |
| `UAT-24`, `AT-49` lewat UI | Dibayar Sebagian Rp 1.000.000: peringatan dana tampil, keterangan umum tidak; simpan tanpa alasan ditolak tanpa permintaan `/cancel`; dengan alasan → satu `POST /cancel` dengan body `{ category: 1, reason, expectedRowVersion }`; toast memuat pesan 200 backend apa adanya; status Dibatalkan; label "Pembayaran Dibalik" tidak tampil karena `hasReversal` kosong |
| Kontrol negatif | Belum Dibayar: keterangan umum tampil, tidak ada kalimat "sudah diterima"; 409 VAL-27 tampil apa adanya di dialog |
| Label | `hasReversal: true` → "Pembayaran Dibalik" tampil (dipakai bersama `FE-CRM-014`) |

AUTOMATED TEST: npm run test:unit — FAIL (158 gagal di luar task ini, sama dengan baseline; uji CRM lulus)

Uji manual: dilakukan lewat Playwright pada `next dev` dengan API tiruan (dialog batal dibuka,
validasi alasan, simpan, pesan 200/409). **Uji terhadap backend lokal: `NOT FEASIBLE`**, karena
backend saat ini masih menolak batal berdana (409) dan belum mengirim `hasReversal` sampai
`BE-CRM-030`/`BE-CRM-033` dibangun.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Peringatan hanya untuk Dibayar Sebagian, tidak untuk Belum Dibayar | Terpenuhi | Uji unit + E2E kontrol negatif |
| Nominal dari `feeCharge` di detail | Terpenuhi | Uji unit (Rp 1.000.000 dan Rp 500.000) |
| Label "Pembayaran Dibalik" bila `feeCharge.hasReversal` | Terpenuhi dengan API tiruan | Uji unit + E2E |
| Pesan 200 dan 409 backend tampil apa adanya | Terpenuhi dengan API tiruan | E2E |
| `UAT-24` (batal tanpa alasan ditolak) | Terpenuhi sisi layar | E2E |
| `AT-49` lewat UI terhadap backend lokal | **Belum** | Menunggu `BE-CRM-030`, `BE-CRM-033` |
| DoD: kriteria terbukti, laporan tertulis | **Belum penuh** | Bukti backend lokal menyusul |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Jangan rilis layar ini mendahului `BE-CRM-033`. Selama backend lama berjalan, petugas akan membaca peringatan "setelah dibatalkan, dana tercatat Perlu Refund", lalu menerima 409 "Iuran sudah diterima di Kasir…". Tidak ada data rusak, tetapi pesannya bertentangan |
| Masalah yang diketahui | Bagian tagihan memakai `getChargeSyncState` lama. Untuk membership **Dibatalkan** yang tagihannya masih Dibayar Sebagian, kotak status menampilkan "Dibayar Sebagian — Membership belum aktif sebelum iuran lunas." (terlihat di tangkapan label). Keadaan ini menjadi nyata setelah `BE-CRM-033` bila Billing mempertahankan status Dibayar Sebagian (`AT-47`). Di luar cakupan task (dua komponen), dicatat tanpa kartu task baru |
| Delta kontrak | `NONE`. Body perintah batal tidak berubah; `hasReversal` dibaca sesuai API `v3` |
| Dependency backend | `BE-CRM-030` (`HasReversal`), `BE-CRM-033` (batal berdana 200 dan pesannya) |
| Perubahan sampingan | `NONE`. Mutasi uji dipulihkan dan diuji ulang. Hasil Playwright di scratchpad, bukan `test-results/`. Server dev 3711 dimatikan sesudah uji |
| Interupsi | `NONE` |
| Status Git | `M` lima berkas source + spec E2E detail; `??` `tests/unit/crm-membership-funded-cancel.test.mjs`. Tidak di-commit |
| Langkah berikutnya | Uji terhadap backend lokal selesai 2026-12-04 (pembaruan di bawah). Tersisa label "Pembayaran Dibalik" pada data asli, menunggu jalur pembalikan tender di Billing |

## Pembaruan 2026-12-04 — uji terhadap backend lokal dengan akun asli

Frontend `next dev` di `http://localhost:3000` (`.env.local` → backend lokal `https://localhost:7184`, devYoga, build berisi `BE-CRM-031` s.d. `041`). Login lewat layar dengan akun asli; penjaga tulis Playwright memblokir setiap permintaan API selain `GET` dan login (tercatat: nol diblokir). Skrip `scratchpad\uatfe035.mjs`, tangkapan layar `scratchpad\uatfe035\`, hasil 16 dari 16 lulus.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Detail MBR-000004 (Dibatalkan karena tidak dibayar, tanpa tagihan) dibuka dari tautan rekap | `citra.amelia` | Detail tampil dengan kategori "Tidak dibayar", bagian tagihan "Tidak ada tagihan iuran untuk membership ini…", riwayat status. Tidak ada tanda palsu "Pembayaran Dibalik" atau "Perlu Refund" (kontrol negatif pada data asli) |

| Kriteria | Status baru |
| --- | --- |
| Peringatan batal berdana dan label "Pembayaran Dibalik" pada data asli | **Belum**: butuh membership berdana sebagian dan tender dibalik lewat Kasir (`UAT-25`), yang menulis data devYoga dan belum diizinkan |

## Pembaruan 2026-12-04 (lanjutan) — batal berdana di layar dengan data asli

Penulisan data devYoga lewat aplikasi diizinkan Yoga Aji Pratama. `MBR-000006` (Silver, pasien Indra
Gunawan) dibayar Rp 100.000 dari Rp 500.000 di Kasir (rincian di laporan backend `BE-CRM-033`
bagian 8), lalu dibatalkan dari layar ini. Skrip `C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\uatfe033.mjs`,
tangkapan layar di folder `uatfe033\` di sebelahnya, 9 dari 9 lulus. Penjaga tulis meloloskan tepat satu
permintaan tulis: `POST /admin/{MBR-000006}/cancel` dengan `{"category":1,"reason":"Pasien membatalkan pendaftaran Silver (UAT FE-CRM-013).","expectedRowVersion":…}`.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Buka detail `MBR-000006` dari tautan rekap | `citra.amelia` | Detail tampil; tanpa label "Pembayaran Dibalik" |
| Klik "Batalkan" | `citra.amelia` | Dialog menampilkan "Dana Rp 100.000 sudah diterima. Setelah dibatalkan, dana tercatat Perlu Refund dan dikembalikan lewat Kasir." menggantikan keterangan umum |
| `UAT-24`: "Ya, Batalkan" tanpa alasan | `citra.amelia` | Ditolak di layar: "Tulis alasan pembatalan minimal 10 karakter."; tidak ada permintaan ke backend |
| `AT-49` lewat layar: pilih "Permintaan pasien", isi keterangan, "Ya, Batalkan" | `citra.amelia` | `200`; toast "Membership dibatalkan. Dana Rp 100.000 yang sudah diterima tercatat Perlu Refund di Kasir." (pesan backend apa adanya); detail dimuat ulang berstatus Dibatalkan, tombol Batalkan hilang |
| Pemeriksaan backend sesudahnya (GET) | `citra.amelia`, superadmin | Kategori Permintaan pasien, riwayat `CANCELLED` + `REFUND_REQUESTED` (merujuk tagihan), tagihan `MFC-000002` tetap `PARTIALLY_PAID` Rp 100.000 |

| Kriteria | Status baru |
| --- | --- |
| Peringatan batal berdana pada data asli, `UAT-24`, `AT-49` lewat UI | **Terpenuhi** |
| Label "Pembayaran Dibalik" pada data asli | **Terhalang**: butuh tender `REVERSED`, sedangkan Billing belum punya jalur pembalikan (laporan `BE-CRM-031`). Label tetap terbukti dengan API tiruan. Dicatat sebagai temuan tanpa kartu task |

Temuan yang kini terlihat pada data asli (sudah dicatat di bagian 8, tetap tanpa kartu task): sesudah
`MBR-000006` Dibatalkan, bagian tagihan masih menampilkan kotak "Dibayar Sebagian — Membership belum
aktif sebelum iuran lunas." dan "Sisa Rp 400.000", padahal sisa itu tidak dapat dibayar lagi di Kasir.
Riwayat status di bawahnya sudah benar ("Refund diminta"). Tangkapan layar `uatfe033\citra-detail-sesudah.png`.
