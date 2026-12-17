# Laporan Perubahan Backend — `BE-LAB-120`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-120` |
| Judul | Pekerja latar: kirim pemberitahuan, eskalasi, terapkan batas kritis terjadwal |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20e` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.8 |
| Trace | `FR-25.5`, `FR-25.6`, `FR-25.11` (bagian terjadwal); `LAB-DEC-328`, `329`, `337`; `02-backend-architecture.md` 37.1, 37.4, 37.5 *Pekerja*, 37.10 butir 8, 9, 11, 12 |
| Contract version | `LAB-INT-v1` `r9` 13.1 (`INT-12`); `LAB-STATE-v1` `r15` 17.2–17.3 — seluruhnya `approved` 2026-12-10 |
| Dependency | `BE-LAB-114` (pengajuan batas kritis ber-`EffectiveFrom`, riwayat bertanggal berlaku, `AppliedAt` kosong selama terjadwal); `BE-LAB-118` (kejadian, tingkat, percobaan *Pending*/*NoAccount* saat rilis); `BE-LAB-119` (daftar pantau membaca *GaveUp* dan eskalasi) |
| Klasifikasi | `HEAVY` — logika konkurensi (klaim, token `Version`, index unik tingkat), integrasi lintas modul (`INT-12`), keselamatan pasien (pemberitahuan senyap) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`: dua berkas baru di `Areas/HealthServices/LaboratoryManagement/Services/`, tiga baris `Program.cs`, dokumen blueprint `laboratorium` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `e0f4ee63` (branch `yoga`) |
| Tanggal | 2026-12-14 |
| Status | ✅ **Selesai** 2026-12-15 — UAT devYoga 2026-12-15 dengan pekerja hidup (`Runtime__Role=All`): LAB-RSMMC-000038/000039 (Kalium 7,5/7,6) → tingkat 1 tercatat 14.38.14 (jatuh tempo 14.37.4x) ke pemegang jabatan Kepala Instalasi Laboratorium (dr. Bima), pemberitahuan *Sent* 14.39.14; 000038 dilaporkan 14.39 → tanpa tingkat 2 (`INV-94`); 000039 tingkat 2 15.08.14 → *Sent* 15.09.14 → dilaporkan; pengesahan Kalium terjadwal diterapkan 14.07.14; pemberitahuan tertunda 000002 terkirim saat start (5.1). Sebelumnya 2026-12-14 *Selesai — batas verifikasi*: build lulus (0 error), harness 18/18, tiga mutasi kontrol negatif tertangkap, regresi `BE-LAB-114`..`119` lulus |

---

## 1. Masalah yang diperbaiki

Sampai `BE-LAB-119`, rilis hasil kritis sudah membuka kejadian dan menulis percobaan pemberitahuan
*Pending*, tetapi **tidak ada yang mengirimnya**. Dokter tidak menerima apa pun, tingkat eskalasi tidak pernah
berjalan walau batas waktunya lewat, dan batas kritis yang disetujui untuk berlaku kelak tidak pernah tersalin ke
kolom tampilan. Task ini menutup ketiganya dengan satu pekerja latar.

## 2. Proses bisnis

Setiap satu menit, bila peran runtime `All` atau `Worker`:

1. **Kirim.** Percobaan aplikasi *Pending*/*Failed* yang jatuh tempo (paling banyak 50) dikirim ke pusat
   pemberitahuan SDM, **satu pemberitahuan per (pesanan, penerima)** (37.10 butir 5a). Berhasil → seluruh anggota
   kelompok *Sent* dengan `HrdNotificationId` yang sama. Gagal → *Failed*, dicoba lagi 1, 2, 4, 8 menit kemudian;
   percobaan ke-5 yang gagal → *GaveUp* (tampil di daftar pantau dan log audit).
2. **Eskalasi.** Kejadian belum tuntas yang tingkatnya jatuh tempo: setiap tingkat dicatat **sekali**, berurutan;
   beberapa tingkat yang sama-sama lewat dicatat pada putaran yang sama. Penerima diurai saat itu: pengguna → akun
   aktif; jabatan → pemegang aktif; jabatan tanpa pemegang → satu percobaan *NoAccount* bernama jabatan. Percobaan
   eskalasi dikirim pada putaran berikutnya (jeda ≤ 1 menit).
3. **Terapkan batas terjadwal.** Pengajuan batas kritis *Approved* yang `EffectiveFrom`-nya sudah tiba disalin ke
   kolom batas, lalu `AppliedAt` diisi.

Isi pemberitahuan (37.10 butir 9, `INV-97`): judul *Hasil laboratorium kritis*; isi *"Ada hasil laboratorium kritis
untuk pasien Anda (No. order {nomor}). Mohon segera hubungi Laboratorium."* — tanpa nama pasien, nama pemeriksaan,
nilai, atau diagnosis. Kategori `LAB_CRITICAL`, prioritas `Critical`, aktor sistem.

| Keadaan | Hasil |
| --- | --- |
| Pusat pemberitahuan gagal | Percobaan *Failed*, dicoba lagi; rilis dan kejadian tidak terpengaruh |
| Lima kali gagal | *GaveUp*, berhenti dicoba, log audit `LabCriticalEvent.NotificationGaveUp` |
| Penerima tanpa akun (perujuk luar, jabatan kosong) | *NoAccount*, tidak pernah dikirim; petugas melapor lewat telepon/WhatsApp |
| Pekerja mati sesudah mengirim, sebelum menandai | Putaran berikutnya memakai `DedupKey` yang sama → SDM menahan duplikat; pemberitahuan pertama ditemukan dan percobaan menjadi *Sent* |
| Pekerja mati sesudah mengklaim, sebelum mengirim | Baris tersewa 5 menit, lalu diambil ulang |
| Laporan baca ulang tercatat bersamaan dengan eskalasi | Salah satu kalah token `Version`; pekerja membaca ulang, kejadian sudah tuntas → **tidak** mencatat eskalasi |
| Dua pekerja mencatat tingkat yang sama | Index unik `(LabCriticalEventId, LevelNumber)` menolak yang kedua; pekerja membaca ulang → tingkat sudah tercatat |
| Kejadian tanpa setelan batas waktu | Nol tingkat → nol eskalasi (`INV-91`) |
| Batas kritis yang disetujui sebelum `S5` (`EffectiveFrom` kosong) | Tidak disentuh — sudah diterapkan seketika saat itu |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`LabCriticalEvent`, `LabCriticalEventLevel`, `LabCriticalEscalation`, `LabCriticalNotificationAttempt`,
`LabCriticalSlaRecipient` beserta configuration-nya; `LabCriticalEventOpener`, `LabCriticalRecipientResolver`,
`LabCriticalEventService` (templat pesan, pola pemegang jabatan), `LabCriticalBoundApprovalService`,
`LabCriticalBoundApprovalReader`, `LabSafetyProposalRules`; `IHrdNotificationService`, `HrdNotificationService`,
`HrdNotificationRequest`, `HrdNotification`; `CliTransfusionReactionNoticeWorker`, `OvertimeSchedulerService`
(pola `FOR UPDATE SKIP LOCKED`); `Program.cs` (blok `runBackgroundJobs`); frontend
`medical-record-route-constants.js` dan halaman `medical-records/[slug]` (rute tautan).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalNotificationDispatcher.cs` | **Baru.** `RunOnceAsync(now)` dan tiga langkahnya: `SendDueAsync`, `EscalateDueAsync`, `ApplyScheduledBoundsAsync`; `LabCriticalDispatchRoundResult` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventWorker.cs` | **Baru.** `BackgroundService`, `PeriodicTimer` 1 menit, cakupan DI baru tiap putaran, log putaran hanya hitungan |
| `Program.cs` | +`AddScoped<LabCriticalNotificationDispatcher>()`; +`AddHostedService<LabCriticalEventWorker>()` di dalam blok `runBackgroundJobs`. Berkas tetap CRLF |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-120.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.8 dan ringkasan bagian 0 |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20e`, `FR-25.5`, `FR-25.6`, `FR-25.11`, gap rute tautan |

### 3.3 Aturan yang dikodekan

- **`IHrdNotificationService` tidak pernah berbagi unit kerja dengan Laboratorium** (`INV-96`). Layanan SDM memanggil
  `SaveChangesAsync` pada `ApplicationDbContext` yang sama, sehingga setiap panggilannya diapit
  `ChangeTracker.Clear()`. Dengan begitu tidak ada perubahan Lab yang ikut tersimpan oleh SDM, dan baris SDM yang gagal
  tersimpan tidak terbawa ke penyimpanan Lab berikutnya.
- **Klaim pendek, bukan kunci panjang.** Percobaan diambil dengan `FOR UPDATE SKIP LOCKED` (PostgreSQL) di dalam
  transaksi pendek, `NextAttemptAt` digeser 5 menit sebagai sewa, lalu transaksi ditutup **sebelum** SDM dipanggil.
  Penyedia lain (harness SQLite) memakai kueri LINQ dengan urutan yang sama tanpa kunci baris.
- **`HrdNotificationId` dibaca balik lewat kunci yang disimpan SDM** (`{DedupKey}|{userId:N}`). `NotifyUserAsync`
  hanya mengembalikan jumlah, dan mengembalikan 0 bila duplikat ditahan; pembacaan lewat kunci menutup kasus pekerja
  yang mati di tengah jalan. Bentuk kunci itu disalin dari `HrdNotificationService.BuildDedupKey` (privat). Harness
  memakai layanan SDM **asli**, sehingga perubahan bentuk di SDM langsung menggagalkan uji.
- **Akun nonaktif**: SDM tidak membuat apa pun → percobaan *Failed* `NotificationNotCreated`, lalu dicoba ulang sampai
  *GaveUp*. Kegagalan tetap terlihat, tidak senyap.
- **Eskalasi satu unit kerja per kejadian**: semua tingkat yang jatuh tempo + percobaannya + `Version`+1 dalam satu
  `SaveChanges`. Bentrok apa pun (`DbUpdateException`, termasuk token `Version` dan index unik tingkat) → baca ulang
  sekali; kejadian tuntas atau tingkat yang sudah tercatat dilewati (`INV-94`).
- **Tingkat berurutan**: tingkat *n* dicatat hanya bila tingkat sebelumnya sudah tercatat atau ikut tercatat pada
  putaran yang sama. Tingkat yang belum jatuh tempo memutus urutan.
- **Pemegang jabatan**: penempatan `ApplicationUserOrganization` aktif, tidak batal, dalam masa berlaku pada saat
  eskalasi, dan akunnya aktif — syarat yang sama dengan `ReporterPositionAsync` (`BE-LAB-119`). Akun yang sama tidak
  diulang dalam satu tingkat.
- **`DedupKey` percobaan eskalasi** `{eventId:N}:3:{level}:{userId:N}` (bentuk yang dinyatakan pada model) —
  dilindungi index unik tersaring yang sudah ada dari `BE-LAB-113`.
- **Batas terjadwal disalin dari riwayat yang berlaku sekarang** (`LoadInForceAsync`), bukan dari usulan mentah.
  Riwayat itu juga yang dipakai penilai hasil (`BE-LAB-117`), sehingga kolom tampilan tidak dapat menyimpang darinya,
  termasuk bila dua perubahan terjadwal tiba pada putaran yang sama.
- **Pelaku sistem**: `CreateBy`/`UpdateBy` = `Guid.Empty`; `HrdNotificationRequest.ActorUserId` kosong (`INT-12`).

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Tidak ada.** Nol endpoint baru atau berubah |
| Database | **Tanpa perubahan schema dan tanpa migration.** Menulis `LabCriticalNotificationAttempt` (hasil kirim, percobaan eskalasi), `LabCriticalEscalation`, `LabCriticalEvent.Version`, `LabValueBound`/`LabValueOption` (kolom kritis), `LabValueBoundChangeRequest.AppliedAt`; `HrdNotification` lewat `IHrdNotificationService` |
| Keamanan/Auth | Tidak ada jalur HTTP. Pekerja berjalan sebagai sistem |
| Privasi | Isi pemberitahuan hanya nomor order (`INV-97`). `FailureCode` = nama jenis galat saja, tanpa pesan. Ringkasan kritis dan nama penerima tidak masuk log |
| Log | Audit `LabCriticalEvent.Escalate` (id kejadian, id pesanan, tingkat, jumlah penerima berakun dan tanpa akun), `LabCriticalEvent.NotificationGaveUp` (id kejadian, id percobaan, tingkat, kode); info `LabCriticalBound.ApplyScheduled`; log putaran `ILogger` hanya hitungan |
| Runtime | Pekerja hanya terdaftar bila `runBackgroundJobs` (peran `All`/`Worker`). Dispatcher terdaftar di semua peran (tanpa efek bila tidak dipanggil) |

### 3.5 Delta terhadap rancangan

| Butir | Rancangan | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Penguncian kirim | Baris dikunci `FOR UPDATE SKIP LOCKED` | Kunci hanya selama **klaim** + sewa 5 menit lewat `NextAttemptAt`; SDM dipanggil di luar transaksi | Memanggil SDM di dalam transaksi berkunci membuat galat SDM (mis. `23505` saat duplikat) membatalkan seluruh transaksi PostgreSQL, sehingga hasil percobaan lain tidak dapat dicatat. Klaim + `DedupKey` memberi jaminan yang sama tanpa itu |
| Pembacaan `HrdNotificationId` | "`HrdNotificationId` disalin" | Dibaca dari `HrdNotification` lewat kunci tersimpan | `NotifyUserAsync` hanya mengembalikan jumlah |
| Kunci eskalasi | "per kejadian: kunci" | Token `Version` + index unik tingkat + baca ulang | Keduanya sudah menjamin satu pemenang; kunci baris tambahan tidak menambah jaminan |
| Rute tautan (37.10 butir 11) | Dibaca dari frontend saat task ini | `/health-services/medical-record-management/medical-records/{patientId}` (`MEDICAL_RECORD_LIST_ROUTE` + id pasien, tanpa penanda `kunjungan`) | Tanpa penanda, halaman memperlakukan kunjungan sebagai *tidak diketahui* dan tetap meminta keperluan akses bila server mewajibkannya — server tetap menilai ulang. Pasien tak terbaca → rute daftar |

---

## 4. Dokumentasi endpoint

Tidak ada endpoint. Pekerja tidak punya jalur HTTP.

---

## 5. Verifikasi

**Lingkungan uji.** Harness `S120Harness`: xUnit, SQLite in-memory di scratchpad sesi, fixture disalin dari
`S119Harness` (kejadian dibuka lewat **rilis sungguhan** `LabResultValidationService.ReleaseAsync`). Pusat
pemberitahuan = **`HrdNotificationService` asli** dengan hub SignalR tiruan, dibungkus penghitung yang dapat dipaksa
gagal atau dibatalkan. Jam tiruan: setiap putaran diberi `now` sendiri. Batas terjadwal dibuat lewat
`LabCriticalBoundApprovalService.SubmitAsync` + `ApproveAsync` sungguhan (dua akun berbeda). Index unik tersaring
tingkat eskalasi ditegakkan ulang (`TegakkanKunciEskalasi`) karena SQLite mencabutnya. Data samaran; nol sentuhan
DB bersama.

**Bangun dan regresi**

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 642 warning; nol warning dari kedua berkas baru (selisih +8 dari baseline 634 berasal dari merge `e0f4ee63`, bukan dari berkas task ini) | `PASS` | Build 2026-12-14 |
| Harness `S120Harness` | **18/18 lulus** | `PASS` | `dotnet test` 2026-12-14, sebelum mutasi dan sesudah pemulihan |
| Regresi `BE-LAB-114`..`119` | S114 **17/17**, S115 **34/34**, S116 **26/26**, S117 **29/29**, S118 **24/24**, S119 **32/32** | `PASS` | Dijalankan sesudah pemulihan |

**Kirim — `INT-12`, `AC-405`, `AC-415`, `AC-416`**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Dua penerima utama (pemesan + DPJP kunjungan) → dua *Sent*, `HrdNotificationId` terisi; isi = templat 37.10 butir 9 dengan nomor order; kategori, prioritas, modul, `ReferenceType`/`ReferenceId`, `RequestedChannel`, aktor sistem; tautan `/…/medical-records/{patientId}`; `DedupKey` `LAB-CRIT:{percobaan}\|{akun}`; tanpa nama pasien/pemeriksaan/nilai/satuan; putaran kedua nol | Lulus | `PASS` | `AC405_Kirim_DuaPenerima_…` |
| Gagal dua kali → *Failed* (`InvalidOperationException`, berikut +1 menit), belum jatuh tempo tidak dicoba, *Failed* (+2 menit), lalu *Sent*; tiga panggilan, satu pemberitahuan | Lulus | `PASS` | `INT12_GagalDuaKali_…` |
| Lima kali gagal → jeda 1, 2, 4, 8 menit, percobaan ke-5 *GaveUp*, sesudahnya tidak dicoba lagi (5 panggilan), nol pemberitahuan | Lulus | `PASS` | `INT12_LimaKaliGagal_…` |
| Dua kejadian sepesanan, penerima sama → **satu** pemberitahuan; `ReferenceId` = kejadian percobaan pertama; kedua percobaan *Sent* dengan id sama | Lulus | `PASS` | `ARCH31_DuaKejadianSepesanan_…` |
| Pemberitahuan sudah ada dengan kunci sama (pekerja mati sesudah kirim) → nol pemberitahuan baru, percobaan *Sent* dengan id yang sudah ada | Lulus | `PASS` | `INV96_DedupKey_…` |
| Pekerja dihentikan saat memanggil SDM → percobaan tetap *Pending*, tersewa 5 menit; pekerja lain selama sewa nol panggilan; sesudah sewa terkirim | Lulus | `PASS` | `Klaim_MatiSesudahKlaim_…` |
| Perujuk luar *NoAccount* → tidak pernah dikirim, nol panggilan | Lulus | `PASS` | `AC416_PercobaanNoAccount_…` |

**Eskalasi — `INV-94`, `AC-406`, `INV-91`**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Menit 14 → nol; menit 15+ → tingkat 1 (`DueAt`, `RecordedAt`, penerima tersalin, `Version` 1), percobaan eskalasi *Pending* ber-`DedupKey`; putaran kedua nol (tetap satu baris, satu percobaan); putaran kirim berikutnya mengirimnya | Lulus | `PASS` | `AC406_Tingkat1JatuhTempo_…` |
| Menit 46 sekaligus → tingkat 1 lalu 2 pada satu putaran, satu kenaikan `Version`; jabatan tanpa pemegang → `RecipientCount` 0 + *NoAccount* bernama jabatan | Lulus | `PASS` | `AC406_DuaTingkatSekaligus_…` |
| Pemegang jabatan: dua akun aktif terpilih; penempatan ganda tidak menggandakan; akun nonaktif, penempatan berakhir, penempatan nonaktif, departemen lain tidak terpilih | Lulus | `PASS` | `Eskalasi_PemegangJabatanAktifSaja_…` |
| **Kejadian sudah tuntas → nol eskalasi** (nol baris, nol percobaan, `Version` tetap) | Lulus | `PASS` | `INV94_KejadianTuntas_…` |
| **Laporan baca ulang tersisip tepat sebelum eskalasi tersimpan** → bentrok `Version`, baca ulang, tuntas → nol eskalasi; `Version` hanya naik karena laporan | Lulus | `PASS` | `INV94_LaporanTercatatSaatEskalasiDisimpan_…` |
| Pekerja lain mencatat tingkat 1 lebih dulu, index unik ditegakkan → tetap satu baris, nol percobaan tambahan | Lulus | `PASS` | `INV94_KunciUnikTingkat_…` |
| MB tanpa setelan berlaku → nol tingkat → nol eskalasi | Lulus | `PASS` | `INV91_TanpaSetelan_…` |

**Terapkan batas terjadwal — `AC-413`**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Disetujui untuk +1 jam → kolom tetap 6,5; semenit sebelum → nol; sesudah waktunya → 7,0, `AppliedAt` = saat itu, `Version` + 1; putaran kedua nol | Lulus | `PASS` | `AC413_Terjadwal_…` |
| Dua perubahan terjadwal (7,0 lalu 8,0) tiba sekaligus → keduanya `AppliedAt`, kolom = nilai riwayat terakhir 8,0 | Lulus | `PASS` | `AC413_DuaTerjadwal_…` |
| Persetujuan sebelum `S5` (`EffectiveFrom` kosong, `AppliedAt` kosong) → tidak disentuh | Lulus | `PASS` | `AC413_PersetujuanSebelumS5_…` |
| Satu putaran `RunOnceAsync` → hitungan `(1 terkirim, 0, 0, 1 eskalasi, 1 batas)`; percobaan eskalasi menunggu putaran berikutnya | Lulus | `PASS` | `RunOnce_…` |

**Kontrol negatif** — tiga mutasi pada `LabCriticalNotificationDispatcher.cs`, satu build, lalu berkas dipulihkan
dengan `writeFileSync` (mtime baru), dibangun ulang, dan diuji ulang 18/18:

| Mutasi | Uji yang wajib gagal | Hasil |
| --- | --- | --- |
| **M1 (wajib)** — cek tuntas dicabut dari kueri calon **dan** dari baca ulang per kejadian | `INV94_KejadianTuntas_…`, `INV94_LaporanTercatatSaatEskalasiDisimpan_…` | Keduanya gagal — **tertangkap** |
| M2 — *GaveUp* sesudah lebih dari 5 (bukan ke-5) | `INT12_LimaKaliGagal_…` | Gagal — **tertangkap** |
| M3 — sewa klaim dicabut | `Klaim_MatiSesudahKlaim_…` | Gagal — **tertangkap** |

Uji lain tetap lulus di bawah mutasi (14/18), sehingga setiap mutasi tertangkap oleh ujinya sendiri.

**Batas verifikasi** saat dikerjakan 2026-12-14 (`BLOCKED_BY_ENVIRONMENT`, bukan cacat kode). Dua butir pertama **tertutup 2026-12-15** (5.1); butir ketiga tetap `POST-MVP`:

| Butir | Kenapa belum | Yang dibutuhkan |
| --- | --- | --- |
| Startup backend dengan pekerja hidup terhadap devYoga | Pekerja **menulis** ke devYoga: mengirim pemberitahuan untuk percobaan *Pending* yang ada, mencatat eskalasi, menerapkan batas terjadwal. Belum ada izin tulis DB untuk itu | Izin tersendiri dari pemilik modul; sebaiknya bersama UAT `MVP-20g` (`T-S5-06`, `11`, `17`) |
| HTTP devYoga: rilis kritis → lonceng dokter, eskalasi tingkat | Butuh setelan batas waktu disetujui, batas kritis disetujui, dua akun (pengusul ≠ penyetuju) — isi klinis `LAB-OPEN-047` belum ada | Isi uji `UJI-S5` atas izin tulis, atau isi klinis asli |
| Pembacaan lonceng oleh dokter | `HrdNotification : ViewOwn` dipegang nol jabatan | `LAB-COORD-026` (`POST-MVP`); selama itu *Sent* = *terkirim ke kotak pemberitahuan* (`AC-415`) |

### 5.1 Bukti devYoga dengan pekerja hidup (2026-12-15)

Atas instruksi Yoga ("uji eskalasi kejadian kritis dengan worker"). Backend lokal 7184 dari build 14 Des yang memuat
S5, `Runtime__Role=All` (pekerja hidup), `Seeders__ContinueOnFailure=true` (migration Pengadaan tertunda); FE dev 3000.
Setelan batas waktu PK yang berlaku: tingkat 1 30 menit → jabatan *Penunjang Medis — Kepala Instalasi Laboratorium*,
tingkat 2 30 menit → pengguna dr. Bima. Dua pesanan baru di ENC-RSMMC-00168 lewat API (wadah, layak, konfirmasi,
mulai, hasil, selesai — Gilang; validasi + rilis dr. Bima dengan alasan SHIFT-TUNGGAL).

| Langkah | Hasil | Status |
| --- | --- | --- |
| Putaran pertama sesudah start (14.07.15) | `1 terkirim, 1 batas terjadwal diterapkan`: pemberitahuan *Pending* LAB-RSMMC-000002 (dr. Rendy) terkirim; pengesahan Kalium `547840ee…` (2,5/6,5, `EffectiveFrom` 15 Des 00.00 UTC) `AppliedAt` 07:07:14Z | `PASS` |
| Rilis LAB-RSMMC-000038 (Kalium 7,5) 14.07.39 dan 000039 (7,6) 14.07.44 | Kejadian terbuka, tingkat 1 jatuh tempo 14.37.39/44, tingkat 2 15.07.39/44 (penundaan berjenjang 30 + 30) | `PASS` |
| Tingkat 1 | Kedua kejadian tercatat 14.38.14 (putaran pertama sesudah jatuh tempo); penerima terurai dari jabatan → dr. Bima (`RecipientCount` 1); percobaan *Pending* → *Sent* 14.39.14 (`HrdNotificationId` terisi, prioritas *Critical*, kategori `LAB_CRITICAL`) | `PASS` |
| Layar sesudah tingkat 1 (dr. Bima) | Kartu *Tereskalasi* 2; daftar pantau *Tereskalasi 1*, *Eskalasi Terakhir* "Tingkat 1"; panel "Eskalasi Tingkat 1 — dicatat 14.38: dr. Bima" | `PASS` |
| 000038 dilaporkan 14.39 (Gilang, layar) | Laporan `200`, tuntas, pesanan `PUT complete` `200`; dialog menawarkan "dr. Bima — Penerima eskalasi tingkat 1" di urutan teratas | `PASS` |
| Sesudah 15.07.39 | 000038 **tanpa** tingkat 2 — eskalasi berhenti saat tuntas (`INV-94`) | `PASS` |
| Tingkat 2 000039 | Tercatat 15.08.14 → *Sent* 15.09.14; layar: *Tereskalasi 2*, "Seluruh tingkat batas waktu sudah lewat", dua baris eskalasi di panel | `PASS` |
| 000039 dilaporkan 15.09 | Laporan `200`, pesanan selesai `200`; nol kejadian belum tuntas di devYoga; putaran sesudahnya tanpa eskalasi baru | `PASS` |

Pekerja modul lain ikut hidup selama ±63 menit; lognya hanya mencatat putaran tanpa perubahan (MCU 0 *Tidak Hadir*,
scheduler kepegawaian 0 entitas, kursi 0, radar lisensi 0 tindakan).

Temuan (dicatat, tanpa task baru):

- Isi pemberitahuan eskalasi sama dengan pemberitahuan dokter pemesan — "Ada hasil laboratorium kritis untuk **pasien
  Anda** …" — dan tautannya ke berkas rekam medis, padahal penerima tingkat adalah Kepala Instalasi.
- Kotak pemberitahuan tetap tak terbaca: `GET /self-service/hr/notifications` `403` untuk dr. Bima (butir ketiga di
  atas, `LAB-COORD-026`).
- Membuka halaman hasil sebagai dr. Bima memanggil `lab-specimens/by-order` → `403` (jabatan tanpa izin baca wadah);
  halaman tetap tampil.
- Pesanan yang dibuat superadmin lewat API tanpa dokter pemesan berakun → nol percobaan penerima utama (data uji, bukan
  cacat).

---

## 6. Risiko dan catatan untuk task berikutnya

- **Penyalinan bentuk kunci SDM.** `StoredDedupKey` meniru `HrdNotificationService.BuildDedupKey`. Bila SDM membuka
  metode yang mengembalikan id pemberitahuan, dispatcher sebaiknya beralih ke sana. Sampai itu, harness `S120` yang
  memakai layanan asli menjaga kecocokannya.
- **Pekerja ganda (blue-green `All`).** Aman: klaim `SKIP LOCKED`, `DedupKey` SDM, token `Version`, dan index unik
  tingkat masing-masing menahan duplikat.
- **Percobaan yang terkirim sesudah kejadian tuntas.** Percobaan *Pending* tetap dikirim walau laporan baca ulang
  tercatat lebih dulu (kontrak tidak memintanya berhenti). Dokter dapat menerima pemberitahuan atas hasil yang sudah
  dilaporkan lisan. Bila ini tidak diinginkan, perlu keputusan pemilik modul, bukan task baru.
- **`FE-LAB-69`/`FE-LAB-70`** dapat membaca hasil kirim (`Sent`/`Failed`/`GaveUp`), `LastAttemptAt`, dan eskalasi
  lewat endpoint `BE-LAB-119` yang sudah ada.

## 7. Handoff

| Field | Nilai |
| --- | --- |
| Status task | **Selesai** (2026-12-15, sesudah bukti devYoga 5.1) |
| Migration | Tidak ada |
| Langkah rilis | `MVP-20g` no. 6 — peran runtime `Worker` atau `All` di lingkungan tujuan |
| Task terbuka berikutnya | `FE-LAB-68`..`FE-LAB-74` (`MVP-20f`) — seluruh task backend `MVP-20` kini selesai pada kode |
