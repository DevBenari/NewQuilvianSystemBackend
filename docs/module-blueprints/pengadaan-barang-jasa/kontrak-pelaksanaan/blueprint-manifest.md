# Kontrak & Pelaksanaan — Manifest Sub-modul

```yaml
submodule_slug: kontrak-pelaksanaan
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-KP
entity_prefix: Prc                 # PBJ-DEC-035; submodule ProcurementManagement / Contract ACTIVE (PBJ-DEC-141, 2026-12-03)
status: approved                   # PBJ-DEC-140; usulan PBJ-DEC-132..139
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  pemilihan_penyedia: Pengguna sesi — menyetujui amandemen PBJ-PS-INT 1.1 → 1.2 (PBJ-DEC-140; GetOrderedAsync, ListOrderedAsync, Preview/ReallocateCommitmentAsync)
  workflow_engine: Pengguna sesi (PBJ-DEC-026)
  api: Pengguna sesi
  security: belum ditetapkan — sama dengan sub-modul lain
  frontend_authority: PBJ-FE-001 (menu 7 dan 9 nama SOURCE; menu 8 label final PBJ-DEC-114), PBJ-FE-004 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi
approved_at: 2026-12-03
backend_commit_sha: b6e8a7affde304f0648d9e723c2ac2953400b02a   # branch sukmagp; desain approved belum di-commit
frontend_commit_sha: 9e5b174e2451628056847ad412ec1df263cbee2c  # branch sukmagpV2, bersih
last_verified_at: null
readiness: null                    # belum dibangun
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 8 bagian 13 (S-K1..S-K9)
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 12.6
contract_versions:
  set: "1.0"
  api-contract: PBJ-KP-API 1.0 (approved)
  state-transition-matrix: PBJ-KP-STATE 1.0 (approved)
  validation-matrix: PBJ-KP-VAL 1.0 (approved; PBJ-VAL-160..179)
  integration-contract: PBJ-KP-INT 1.0 (approved) — bersama amandemen PBJ-PS-INT 1.1 → 1.2 (approved, PBJ-DEC-140)
  permission-audit-matrix: PBJ-KP-PERM 1.0 (approved)
  acceptance-test-matrix: PBJ-KP-TEST 1.0 (approved; AT-KP-01..64)
  prd-to-mvp: PBJ-KP-MVP 1.0 (approved)
input_revisions:
  00-interview-decisions.md: decision_revision 26 (PBJ-DEC-001..141; sub-modul ini 109..141)
  01-existing-capability-map.md: rev 3 (impact scan kontrak-pelaksanaan, bagian 8)
  02-requirement-completeness-assessment.md: rev 8 (bagian 12–13)
  02-module-map.md: rev 2 (bagian kontrak-pelaksanaan approved 2026-12-03)
input_hashes:            # SHA256 dipotong 16 karakter, 3 Desember 2026
  00-interview-decisions.md: 3d1972b73e4cfbc3
  01-existing-capability-map.md: 3de4f5d6607a4b06
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6
  02-module-map.md: f08c8e5d9633bd33
artifact_hashes:
  02-backend-architecture.md: e9cc2f26b1d8b8ff
  03-frontend-architecture.md: 50a335271637a948
  04-prd-to-mvp.md: 75ca1cde133810d1
  data/data-dictionary.md: 67951b93f7aecb7d
  contracts/api-contract.md: 34cfe89a98e71fd9
  contracts/state-transition-matrix.md: 3cdac11ad9e35f18
  contracts/validation-matrix.md: 5b67a104974c9da2
  contracts/integration-contract.md: 9dec9906ee3e1138
  contracts/permission-audit-matrix.md: 182fe596c18e4432
  testing/acceptance-test-matrix.md: 2fc347c9b19ba202
  flowcharts/00-alur-utama.md: b520528b442dd58f
  flowcharts/kontrak-dan-addendum.md: f72b7ccd794dc1c2
  flowcharts/pemeriksaan-dan-penyelesaian.md: 32ba9c2c1213a87b
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 1, draft, 2026-12-03; 11 task BE, 8 task FE; 0/19 ✅; prasyarat BE-PBJ-PS-017 di roadmap pemilihan-penyedia rev 3)
dependencies:
  - pemilihan-penyedia: PrcPackage, PrcPackageItem, PrcPackageAward (baca, FK); amandemen PBJ-PS-INT 1.2 (empat metode)
  - perencanaan-permintaan: ProcurementBudgetCommitmentService dan ProcurementBudgetService.GetRemainingByCategoryAsync (lewat pemilihan-penyedia); Common (gateway Wfl, lampiran, riwayat, cakupan, linimasa)
  - Administrator Master Data: MstSupplier (FK baca)
  - Finance: nomor PO/GR hanya teks; status bayar dan pencocokan GR POST-MVP (PBJ-CAP-014, 016, 039)
  - Registry: baris ProcurementManagement / Contract (Prc) ACTIVE (PBJ-DEC-141)
approval_scope: >
  Approval desain saja. Tidak memberi wewenang migration, kode, maupun database. Baris registry submodule Contract
  hanya memberi wewenang penamaan dan kepemilikan.
compatibility_impact: >
  Seluruh endpoint dan tabel kontrak baru. Perubahan pada sub-modul lain: empat metode server baru di pemilihan-penyedia
  (PBJ-PS-INT 1.2), empat jenis dokumen persetujuan dan tiga jenis dokumen lampiran baru di Common, layar Persetujuan Paket
  mengenal tugas kontrak. Status paket tidak berubah (ORDERED tetap akhir pemilihan-penyedia, D-KP-01).
open_items:
  - Usulan desain D-KP-01..05, G-K04..G-K06, G-K09, G-K10, G-K12, G-K13, G-K16, bundel peran — DITUTUP PBJ-DEC-132..139 (2026-12-03)
  - Roadmap rev 1 (draft 2026-12-03) 0/19 ✅; empat metode PBJ-PS-INT 1.2 = BE-PBJ-PS-017 (roadmap pemilihan-penyedia rev 3)
  - Coverage gap: FR-KP-062 dan NFR-KP-001, 003..005 tanpa AT-KP (roadmap/requirement-traceability.md bagian 6)
  - PBJ-OQ-042 nilai aturan SPK/Kontrak, PBJ-OQ-019 penyetuju — konfigurasi awal sebelum pemakaian nyata
  - PBJ-OQ-015 SLA, notifikasi aktif, retensi arsip — POST-MVP
```
