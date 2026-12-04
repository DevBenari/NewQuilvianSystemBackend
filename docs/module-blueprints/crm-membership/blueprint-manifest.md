# Blueprint Manifest — CRM Membership

| Field | Nilai |
|---|---|
| `blueprint_id` | `crm-membership` |
| `revision` | `1` |
| `status` | `approved` |
| Revisi amandemen | **`1b`, status `approved`** oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`). Rekap Iuran Membership (`S6`) dan sisi CRM dari `S2a`/`S2b`/`S2c`. Keputusan `CRM-DEC-034` s.d. `053`. Revision 1 tetap `approved` untuk `MVP-0` s.d. `MVP-2` |
| `owners` | Product/domain: Yoga Aji Pratama untuk PDF poin 1 (menu CRM, siklus hidup, iuran, aktivasi: `EPIC CRM-01` s.d. `CRM-08`). **Sukma Giri** untuk PDF poin 2A–2K beserta `BE-CRM-022`, `AG-03`, dan pertanyaan 5 `DEC-CRM-001` (handover `CRM-DEC-031`, 2026-10-16). API: belum ditunjuk (usulan: pemilik arsitektur backend). Security: belum ditunjuk. Frontend authority: Yoga Aji Pratama untuk `CRM-FE-001`/`002`/`004`/`005`, sisanya `DEV_DISCRETION` |
| `approved_by` | Yoga Aji Pratama (product/domain owner) |
| `approved_at` | 2026-10-13 (`CRM-DEC-030`) |
| `backend_commit_sha` | Discovery `36422a4d`, impact scan dan desain `1aecf642` (branch `yoga`). Revisi 1b: impact scan dan desain `06e5707c` (branch `yoga`) |
| `frontend_commit_sha` | Discovery `9aba9929d`, impact scan dan desain `f1e5e273a`. Revisi 1b: `f1e568ec1` |
| Kesiapan requirement | `PARTIALLY_READY`. Revisi 1b: `S6`, `S2a` siap; sisi CRM `S2b`/`S2c` siap (termasuk dua kasus tepi, `DEC-CRM-008` ditutup pass 5b); sisi Billing/Finance `S2b`/`S2c` dan `S2d` terblokir (`DEC-CRM-006`, `007`, `009`, `010`) |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_PARTIAL` (revisi 1b). Slice siap dan independen: `S6`, sisi CRM `S2a`/`S2b`/`S2c` |
| Development lock | **Terbatas** pada `MVP-0` s.d. `MVP-2` (`CRM-DEC-030`). `EPIC CRM-08` diakui sudah dibangun (`CRM-DEC-045`). `MVP-3`/`MVP-4` (revisi 1b) **terbuka** untuk `/plan-module-delivery` sejak persetujuan `CRM-DEC-053`. `EPIC CRM-09` dan `EPIC CRM-13` tetap terkunci |

## `contract_versions`

| Kontrak | Versi | Status |
|---|---|---|
| API (`contracts/api-contract.md`) | `v2` (as-is `v1`) | `approved` |
| State (`contracts/state-transition-matrix.md`) | `v1` | `approved` |
| Validasi (`contracts/validation-matrix.md`) | `v1` | `approved` |
| Integrasi (`contracts/integration-contract.md`) | `v1` | `approved` |
| Izin dan audit (`contracts/permission-audit-matrix.md`) | `v1` | `approved` |
| API (revisi 1b) | `v3` | `approved` |
| State (revisi 1b) | `v2` | `approved` |
| Validasi (revisi 1b) | `v2` | `approved` |
| Integrasi (revisi 1b) | `v2` | `approved` |
| Izin dan audit (revisi 1b) | `v2` | `approved` |

## `input_revisions` dan `input_hashes`

| Dokumen hulu | Revisi | SHA-256 (12 karakter awal) |
|---|---|---|
| `00-interview-decisions.md` | rev 1, pass 4a (`CRM-DEC-001` s.d. `032`). Hash sebelum pass 4: `6fcb19ef373c` | `8a39795539af` |
| `01-existing-capability-map.md` | rev 1 + impact scan | `4c2dbff681d3` |
| `02-requirement-completeness-assessment.md` | rev 1a | `c73e34e56e9a` |
| `03-domain-architecture.md` | rev 1 | `439733109233` |
| `approval-requests/bkc-amendment-tagihan-iuran-membership.md` | `draft` | `826454369947` |
| `00-interview-decisions.md` (revisi 1b) | pass 5, 5a, 5b (`CRM-DEC-034` s.d. `053`) | `b1b7142cdfb8` |
| `01-existing-capability-map.md` (revisi 1b) | impact scan 2026-12-03 (`CRM-CAP-017` s.d. `033`) | `39dd6cffa6d7` |
| `02-requirement-completeness-assessment.md` (revisi 1b) | rev 1b + pembaruan pass 5b (`DEC-CRM-008` `CLOSED`) | `a2429782834b` |
| `03-domain-architecture.md` (revisi 1b) | rev 1b (`AG-09` ditambahkan; pass 5b: `1b-F` dipertajam, `1b-G` kasus tepi dan turunan, `DSN-CRM-05`) | `95abe961a51f` |
| `approval-requests/bkc-amendment-tagihan-iuran-membership.md` (revisi 1b) | `draft`, pertanyaan 1–4 digantikan `CRM-DECREQ-002` | `650ce9c758cc` |
| `approval-requests/2026-12-03-bkc-ratifikasi-dan-amendment-iuran-membership.md` | `CRM-DECREQ-002`, `draft`, belum dikirim (butir F ditambahkan saat desain) | `89194b8a08b2` |
| `approval-requests/2026-12-03-fin-penerimaan-dan-refund-iuran-membership.md` | `CRM-DECREQ-003`, `draft`, belum dikirim | `1519a6407ae8` |

## `artifact_hashes`

| Artefak | SHA-256 (12 karakter awal) |
|---|---|
| `02-backend-architecture.md` | `c7c17bc91e97` |
| `03-frontend-architecture.md` | `5d1571541619` |
| `04-prd-to-mvp.md` | `891004cf1d5c` |
| `erd/00-context-erd.md` | `de3e057faa24` |
| `erd/patient-membership.md` | `7d060aa928c0` |
| `erd/data-dictionary.md` | `90b630d7ce50` |
| `contracts/api-contract.md` | `251494fd5f96` |
| `contracts/state-transition-matrix.md` | `e0f58f4faad4` |
| `contracts/validation-matrix.md` | `80e269b2654d` |
| `contracts/integration-contract.md` | `1d7d144f89ea` |
| `contracts/permission-audit-matrix.md` | `d75dc0066fd1` |
| `testing/acceptance-test-matrix.md` | `a6a768d6c5aa` |

Revisi 1b (2026-12-03, `approved` `CRM-DEC-053`, termasuk penerapan pass 5b). Setiap berkas berisi revision 1 ditambah bagian revisi 1b di akhir:

| Artefak | SHA-256 (12 karakter awal) |
|---|---|
| `02-backend-architecture.md` | `e0152e796b17` |
| `03-frontend-architecture.md` | `ae07d9848a33` |
| `04-prd-to-mvp.md` | `094c74af79d8` |
| `erd/00-context-erd.md` | `52696b25a693` |
| `erd/patient-membership.md` | `1b57d8669b35` |
| `erd/data-dictionary.md` | `1d05f880fcf1` |
| `contracts/api-contract.md` | `b4f6f26ca000` |
| `contracts/state-transition-matrix.md` | `f0c1d7404ebe` |
| `contracts/validation-matrix.md` | `4d99b57e360c` |
| `contracts/integration-contract.md` | `729da905955e` |
| `contracts/permission-audit-matrix.md` | `f79497a88821` |
| `testing/acceptance-test-matrix.md` | `cd8b315b7f87` |

## Prasyarat sebelum implementasi

1. Owner menyetujui blueprint revision 1 (atau meminta revisi).
2. ✅ Pemilik registry (Muhammad Hamzah) menyetujui baris folder `HealthServices / PatientManagement / Membership` (prefix `Pat`). Tercatat 2026-10-13.
3. Owner billing-kasir menjawab `DEC-CRM-001` untuk `EPIC CRM-08`/`09`, atau owner secara eksplisit mengizinkan perencanaan terbatas `MVP-0` s.d. `MVP-2`.
4. Owner Registration menyetujui `AG-01`, dan owner rawat-jalan menyetujui `AG-03`. Sejak `CRM-DEC-031`, kedua sisi `AG-03` dipegang Sukma Giri.
5. **Revisi 1b:** ~~owner menyetujui revisi 1b~~ (terpenuhi 2026-12-03, `CRM-DEC-053`). Aksi `PatientMembership : ReadFeeRecap` dipasang di Role Access setelah endpoint dibangun. `CRM-DECREQ-002` dikirim ke owner billing (butir F hanya pemberitahuan). `EPIC CRM-13` menunggu `DEC-CRM-006`, `009`, `010`. Roadmap revisi 1b (`BE-CRM-030` s.d. `041`, `FE-CRM-010` s.d. `014`) disusun dan disetujui Yoga Aji Pratama 2026-12-03. Butir F `CRM-DECREQ-002` wajib terkirim sebelum `BE-CRM-030`.

## Riwayat

| Revisi | Tanggal | Ringkasan |
|---|---|---|
| 1 | 2026-10-13 | Blueprint pertama. Disetujui owner pada hari yang sama (`CRM-DEC-029`, `CRM-DEC-030`) |
| 1 (metadata) | 2026-10-16 | Handover owner `CRM-DEC-031`: PDF poin 2 ke Sukma Giri. Hanya owner dan hash masukan yang berubah. Arsitektur, kontrak, dan roadmap tidak berubah, sehingga revision tidak dinaikkan |
| 1b (draft) | 2026-12-03 | Amendment `draft`: Rekap Iuran Membership dan sisi CRM tagihan iuran (`CRM-DEC-034` s.d. `050`). Desain tanpa migration: port Billing menambah kueri baca yang digabung di CRM (`AG-05`), izin `PatientMembership : ReadFeeRecap`, batal berdana, penerima kabar pembalikan. API `v3`, kontrak lain `v2`, semuanya `draft`. Epic baru `CRM-10` s.d. `CRM-13`, gelombang `MVP-3`/`MVP-4`. Belum disetujui |
| 1b | 2026-12-03 | Grill-me pass 5b menutup `DEC-CRM-008` (`CRM-ASM-003`, `004` `approved`, `CRM-DEC-052`) dan `DSN-CRM-01` (`CRM-DEC-051`: pendaftaran turunan ikut batal, kategori baru `SupersededByReversal = 5`, tanpa migration). **Revisi 1b disetujui** Yoga Aji Pratama (`CRM-DEC-053`), termasuk penajaman aturan Perlu Refund (`DSN-CRM-02`). Seluruh kontrak revisi 1b `approved`. `AT-63` diganti kasus `DSN-CRM-05`, `AT-67` s.d. `AT-70` ditambahkan, `FR-CRM-125` s.d. `127` ditambahkan. `MVP-3`/`MVP-4` terbuka ke `/plan-module-delivery`. `EPIC CRM-13` tetap terkunci `DEC-CRM-006`, `009`, `010` |
| 1b (roadmap) | 2026-12-03 | `/plan-module-delivery`: roadmap backend, frontend, dan traceability revisi 1b, disetujui Yoga Aji Pratama di hari yang sama. `FE-CRM-010` dimulai lebih dulu karena `BE-CRM-030` menunggu butir F. `MVP-3`: `BE-CRM-030` s.d. `033`, `035`, `FE-CRM-010` s.d. `013`. `MVP-4`: `BE-CRM-040`, `041`, `FE-CRM-014`. Tanpa migration. SHA BE `06e5707c`/FE `f1e568ec1` tidak berubah sejak desain. Coverage gap `GAP-09` s.d. `GAP-12` |
