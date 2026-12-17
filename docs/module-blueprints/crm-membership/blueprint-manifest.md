# Blueprint Manifest — CRM Membership

| Field | Nilai |
|---|---|
| `blueprint_id` | `crm-membership` |
| `revision` | `2` (**`approved`** Yoga Aji Pratama 2026-12-15, `CRM-DEC-080`): perluasan modul CRM 10 menu di Perusahaan (`S7`–`S14`). Revisi `1` dan `1b` tetap `approved` untuk `MVP-0` s.d. `MVP-4` |
| `status` | `approved` (revisi 1, 1b, dan 2) |
| Revisi amandemen | **`1b`, status `approved`** oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`). Rekap Iuran Membership (`S6`) dan sisi CRM dari `S2a`/`S2b`/`S2c`. Keputusan `CRM-DEC-034` s.d. `053`. Revision 1 tetap `approved` untuk `MVP-0` s.d. `MVP-2` |
| `owners` | Product/domain: Yoga Aji Pratama untuk PDF poin 1 (menu CRM, siklus hidup, iuran, aktivasi: `EPIC CRM-01` s.d. `CRM-08`). **Sukma Giri** untuk PDF poin 2A–2K beserta `BE-CRM-022`, `AG-03`, dan pertanyaan 5 `DEC-CRM-001` (handover `CRM-DEC-031`, 2026-10-16). API: belum ditunjuk (usulan: pemilik arsitektur backend). Security: belum ditunjuk. Frontend authority: Yoga Aji Pratama untuk `CRM-FE-001`/`002`/`004`/`005`, sisanya `DEV_DISCRETION`. **Revisi 2:** product/domain dan frontend authority Yoga Aji Pratama (`CRM-DEC-054` s.d. `077`, `CRM-FE-007`; `CRM-FE-008` `DEV_DISCRETION`). Registry prefix `Crm`: Muhammad Hamzah (`CRM-OQ-016`) |
| `approved_by` | Yoga Aji Pratama (product/domain owner) |
| `approved_at` | 2026-10-13 (`CRM-DEC-030`) |
| `backend_commit_sha` | Discovery `36422a4d`, impact scan dan desain `1aecf642` (branch `yoga`). Revisi 1b: impact scan dan desain `06e5707c` (branch `yoga`). Revisi 2: impact scan dan desain `120cceed` (branch `yoga`) |
| `frontend_commit_sha` | Discovery `9aba9929d`, impact scan dan desain `f1e5e273a`. Revisi 1b: `f1e568ec1`. Revisi 2: `e822eaef3` (branch `YogaV2`) |
| Kesiapan requirement | `PARTIALLY_READY`. Revisi 1b: `S6`, `S2a` siap; sisi CRM `S2b`/`S2c` siap (termasuk dua kasus tepi, `DEC-CRM-008` ditutup pass 5b); sisi Billing/Finance `S2b`/`S2c` dan `S2d` terblokir (`DEC-CRM-006`, `007`, `009`, `010`). Revisi 2: `S7`–`S14` `READY_FOR_DOMAIN_DESIGN` setelah closure 6d (`DEC-CRM-011` s.d. `013` ditutup `CRM-DEC-075` s.d. `077`); `G-03` s.d. `G-10` tetap `PROPOSED` |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_PARTIAL` (revisi 1b). Slice siap dan independen: `S6`, sisi CRM `S2a`/`S2b`/`S2c`. Revisi 2: `DOMAIN_ARCHITECTURE_READY` untuk `S7`–`S14` (`BC-CRM`, `DSN-CRM-06` s.d. `13` `PROPOSED`) |
| Development lock | **Terbatas** pada `MVP-0` s.d. `MVP-2` (`CRM-DEC-030`). `EPIC CRM-08` diakui sudah dibangun (`CRM-DEC-045`). `MVP-3`/`MVP-4` (revisi 1b) **terbuka** untuk `/plan-module-delivery` sejak persetujuan `CRM-DEC-053`. `EPIC CRM-09` dan `EPIC CRM-13` tetap terkunci. Revisi 2 (`MVP-5` s.d. `MVP-8`) **terbuka untuk delivery** sejak persetujuan `CRM-DEC-080` dan roadmap revisi 2 `approved` (2026-12-16). Setiap task tetap disetujui satu per satu. Implementasi `MVP-5` menunggu `CRM-OQ-016` (`BE-CRM-100`) |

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
| API (revisi 2, base `api/v1/corporate/customer-relationship-management`) | `v4` | `approved` |
| State (revisi 2) | `v3` | `approved` |
| Validasi (revisi 2) | `v3` | `approved` |
| Integrasi (revisi 2) | `v3` | `approved` |
| Izin dan audit (revisi 2) | `v3` | `approved` |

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
| `00-interview-decisions.md` (revisi 2) | pass 6, 6a–6k (`CRM-DEC-054` s.d. `080`, `CRM-ASM-005` s.d. `007`, `AC-P6-01` s.d. `23`, `CRM-FE-007`/`008`), termasuk baris Riwayat Pass 6k | `9b431321be95` |
| `01-existing-capability-map.md` (revisi 2) | impact scan 2026-12-15 (`CRM-CAP-034` s.d. `061`) | `02b77895ac8a` |
| `02-requirement-completeness-assessment.md` (revisi 2) | R2 setelah closure 6d (`G-03` s.d. `G-10` `PROPOSED`) | `dcbf0dee8b99` |
| `03-domain-architecture.md` (revisi 2) | revisi 2, `DOMAIN_ARCHITECTURE_READY` `S7`–`S14`, `approved` `CRM-DEC-080` | `8b450d3e2fe7` |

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

Revisi 2 (2026-12-15, **`approved`** `CRM-DEC-080`). Setiap berkas berisi revisi 1 dan 1b ditambah bagian revisi 2 di akhir, kecuali `erd/customer-relationship.md` yang baru dan `erd/patient-membership.md` yang tidak berubah:

| Artefak | SHA-256 (12 karakter awal) |
|---|---|
| `02-backend-architecture.md` | `392d366aad17` |
| `03-frontend-architecture.md` | `84c2f68e12d1` |
| `04-prd-to-mvp.md` | `b141c7d2002b` |
| `erd/00-context-erd.md` | `25378c3c7377` |
| `erd/customer-relationship.md` | `a820e85c785b` |
| `erd/patient-membership.md` | `1b57d8669b35` |
| `erd/data-dictionary.md` | `0dfffd273c9d` |
| `contracts/api-contract.md` | `42efcf6144e0` |
| `contracts/state-transition-matrix.md` | `cb18d87f9a7a` |
| `contracts/validation-matrix.md` | `9acfbae8960d` |
| `contracts/integration-contract.md` | `79df09bd86a9` |
| `contracts/permission-audit-matrix.md` | `ed1e8028a47c` |
| `testing/acceptance-test-matrix.md` | `d965fb38917f` |

## Prasyarat sebelum implementasi

1. Owner menyetujui blueprint revision 1 (atau meminta revisi).
2. ✅ Pemilik registry (Muhammad Hamzah) menyetujui baris folder `HealthServices / PatientManagement / Membership` (prefix `Pat`). Tercatat 2026-10-13.
3. Owner billing-kasir menjawab `DEC-CRM-001` untuk `EPIC CRM-08`/`09`, atau owner secara eksplisit mengizinkan perencanaan terbatas `MVP-0` s.d. `MVP-2`.
4. Owner Registration menyetujui `AG-01`, dan owner rawat-jalan menyetujui `AG-03`. Sejak `CRM-DEC-031`, kedua sisi `AG-03` dipegang Sukma Giri.
5. **Revisi 1b:** ~~owner menyetujui revisi 1b~~ (terpenuhi 2026-12-03, `CRM-DEC-053`). Aksi `PatientMembership : ReadFeeRecap` dipasang di Role Access setelah endpoint dibangun. `CRM-DECREQ-002` dikirim ke owner billing (butir F hanya pemberitahuan). `EPIC CRM-13` menunggu `DEC-CRM-006`, `009`, `010`. Roadmap revisi 1b (`BE-CRM-030` s.d. `041`, `FE-CRM-010` s.d. `014`) disusun dan disetujui Yoga Aji Pratama 2026-12-03. Butir F `CRM-DECREQ-002` wajib terkirim sebelum `BE-CRM-030`.
6. **Revisi 2:** ~~owner menyetujui revisi 2 atau meminta revisi~~ (terpenuhi 2026-12-15, `CRM-DEC-080`), termasuk usulan `G-03` s.d. `G-10` dan `DSN-CRM-06` s.d. `20`. ~~`DSN-CRM-16` diputuskan sebelum perencanaan `MVP-5`~~ (terpenuhi 2026-12-15, `CRM-DEC-078`, `079`). Muhammad Hamzah menambah baris registry `Corporate | CustomerRelationshipManagement` dengan prefix `Crm` sebelum model pertama (`CRM-OQ-016`). Jabatan penerima Diduga IKP (`CRM-OQ-021`) dipasang di Role Access sebelum `MVP-5` dipakai, dan jabatan penyetuju kampanye (`CRM-OQ-019`) sebelum `MVP-7` dipakai.

## Riwayat

| Revisi | Tanggal | Ringkasan |
|---|---|---|
| 1 | 2026-10-13 | Blueprint pertama. Disetujui owner pada hari yang sama (`CRM-DEC-029`, `CRM-DEC-030`) |
| 1 (metadata) | 2026-10-16 | Handover owner `CRM-DEC-031`: PDF poin 2 ke Sukma Giri. Hanya owner dan hash masukan yang berubah. Arsitektur, kontrak, dan roadmap tidak berubah, sehingga revision tidak dinaikkan |
| 1b (draft) | 2026-12-03 | Amendment `draft`: Rekap Iuran Membership dan sisi CRM tagihan iuran (`CRM-DEC-034` s.d. `050`). Desain tanpa migration: port Billing menambah kueri baca yang digabung di CRM (`AG-05`), izin `PatientMembership : ReadFeeRecap`, batal berdana, penerima kabar pembalikan. API `v3`, kontrak lain `v2`, semuanya `draft`. Epic baru `CRM-10` s.d. `CRM-13`, gelombang `MVP-3`/`MVP-4`. Belum disetujui |
| 1b | 2026-12-03 | Grill-me pass 5b menutup `DEC-CRM-008` (`CRM-ASM-003`, `004` `approved`, `CRM-DEC-052`) dan `DSN-CRM-01` (`CRM-DEC-051`: pendaftaran turunan ikut batal, kategori baru `SupersededByReversal = 5`, tanpa migration). **Revisi 1b disetujui** Yoga Aji Pratama (`CRM-DEC-053`), termasuk penajaman aturan Perlu Refund (`DSN-CRM-02`). Seluruh kontrak revisi 1b `approved`. `AT-63` diganti kasus `DSN-CRM-05`, `AT-67` s.d. `AT-70` ditambahkan, `FR-CRM-125` s.d. `127` ditambahkan. `MVP-3`/`MVP-4` terbuka ke `/plan-module-delivery`. `EPIC CRM-13` tetap terkunci `DEC-CRM-006`, `009`, `010` |
| 1b (roadmap) | 2026-12-03 | `/plan-module-delivery`: roadmap backend, frontend, dan traceability revisi 1b, disetujui Yoga Aji Pratama di hari yang sama. `FE-CRM-010` dimulai lebih dulu karena `BE-CRM-030` menunggu butir F. `MVP-3`: `BE-CRM-030` s.d. `033`, `035`, `FE-CRM-010` s.d. `013`. `MVP-4`: `BE-CRM-040`, `041`, `FE-CRM-014`. Tanpa migration. SHA BE `06e5707c`/FE `f1e568ec1` tidak berubah sejak desain. Coverage gap `GAP-09` s.d. `GAP-12` |
| 2 (draft) | 2026-12-15 | Amendment pass 6 s.d. 6f: modul CRM diperluas menjadi 10 menu di Perusahaan (`CRM-DEC-054` s.d. `077`). Desain `/design-business-module`: bounded context `BC-CRM` di `Areas/Corporate/CustomerRelationshipManagement`, 26 tabel baru dalam tiga migration usulan (`AddCrmFoundationComplaintSurvey`, `AddCrmLeadAndProfile`, `AddCrmCampaign`), tanpa mengubah tabel modul lain. ERD baru `erd/customer-relationship.md`. API `v4`, kontrak lain `v3`, semuanya `draft`. Epic `CRM-14` s.d. `CRM-23`, gelombang `MVP-5` s.d. `MVP-8`, `AT-71` s.d. `AT-133`. Usulan `DSN-CRM-14` s.d. `20` `PROPOSED`. SHA BE `120cceed`/FE `e822eaef3`. Belum disetujui |
| 2 (draft, pass 6h) | 2026-12-15 | Closure pass 6g menyetujui `DSN-CRM-16` sebagai `CRM-DEC-078` (menu Pengingat dan Jangan dihubungi ikut `MVP-5`) dan `CRM-DEC-079` (Jangan dihubungi dari detail pengingat, rincian jawaban survei, dan detail pengaduan, tanpa menu Profil). Pass desain kecil menerapkannya: `02-backend-architecture.md` 26.6, `CrmContactFlagsResponse`/`CrmContactFlagSummary` di API `v4` (tetap `draft`, tanpa endpoint baru), `FR-CRM-207`, `UAT-56` s.d. `58`, `AT-133` ditulis ulang, `AT-134` s.d. `136`. Tanpa tabel atau migration baru. Hash revisi 2 diperbarui. Belum disetujui |
| 2 | 2026-12-15 | Pass 6i: **revisi 2 disetujui** Yoga Aji Pratama (`CRM-DEC-080`), termasuk `G-03` s.d. `G-10`, `DSN-CRM-06` s.d. `20`, dan tiga turunan desain pass 6h. API `v4` dan kontrak lain `v3` menjadi `approved`. Status revisi 2 di artefak desain, ERD, kontrak, dan matriks uji diubah ke `approved`, lalu hash revisi 2 dihitung ulang. `MVP-5` s.d. `MVP-8` terbuka untuk `/plan-module-delivery`. Implementasi `MVP-5` menunggu `CRM-OQ-016` |
| 2 (roadmap, draft) | 2026-12-15 | Pass 6j `/plan-module-delivery`: roadmap backend (`BE-CRM-100` s.d. `162`), frontend (`FE-CRM-100` s.d. `161`), dan traceability revisi 2 dengan coverage gap `GAP-13` s.d. `20`. Seluruh `FR-CRM`, `AT-71` s.d. `136`, dan `UAT-28` s.d. `58` revisi 2 terpetakan. `BE-CRM-100` (registry `CRM-OQ-016`) menahan seluruh implementasi `MVP-5`. SHA BE `120cceed`/FE `e822eaef3` tidak berubah sejak desain. Hash roadmap: backend `c9f8102c67b5`, frontend `d432ca09db1a`, traceability `7e4eaeb97a9d`. Menunggu persetujuan roadmap |
| 2 (roadmap) | 2026-12-16 | Pass 6k: roadmap revisi 2 **disetujui** Yoga Aji Pratama (`BE-CRM-100` s.d. `162`, `FE-CRM-100` s.d. `161`, `GAP-13` s.d. `20`). Status roadmap diubah ke `approved`. Hash roadmap: backend `ec7870162215`, frontend `3db0a0567d7c`, traceability `3746cd28bc74`. SHA BE `120cceed`/FE `e822eaef3`. Delivery dimulai dari `BE-CRM-100` (registry `CRM-OQ-016`) |
