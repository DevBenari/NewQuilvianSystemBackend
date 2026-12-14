# MASTER PROMPT — REDESIGN BERANDA LAYANAN SAYA (ESS)

## Quilvian V2 | SDM | Employee Self Service Dashboard

```text
Repository Frontend : DevBenari/QuilvianSystemFrontendDev
Branch Frontend     : HamzahV2
Pinned FE SHA       : d21c0813f2e64e262106bd671375246ba84c1481

Repository Backend  : DevBenari/NewQuilvianSystemBackend
Branch Backend      : MHamzah
Pinned BE SHA       : 4a382c8f245713cfd8f412dd444e62fe6629ff36

Target Route        : /hrd/self-service
Task Scope          : Frontend UI/UX + integrasi read-only API existing
Approval            : Planning redesign lengkap disetujui user
```

> Dokumen ini adalah instruksi implementasi untuk AI Coding Agent, bukan laporan bahwa perubahan sudah diterapkan. SHA di atas adalah snapshot yang telah diperiksa pada tahap planning. Periksa kondisi branch/worktree aktual sebelum mengubah kode; jangan melakukan reset ke SHA lama atau menimpa pekerjaan developer lain.

---

## MODE EKSEKUSI — LANGSUNG IMPLEMENTASI (WAJIB)

- Planning sudah disetujui. Langsung lakukan implementasi pada source code frontend di worktree yang sah, tanpa menjalankan Skills, workflow Skills, atau sub-agent berbasis Skills. Gunakan dokumen ini sebagai instruksi implementasi mandiri.
- Jangan mengulang tahap planning, membuat prompter baru, atau meminta persetujuan ulang untuk scope yang sudah disetujui. Pemeriksaan source code dan kontrak API tetap wajib sebagai bagian dari implementasi langsung, bukan sebagai tahap approval terpisah.
- Kerjakan seluruh task frontend yang didukung source dan kontrak existing. Jika ada blocker nyata, dokumentasikan dan lanjutkan bagian independen yang aman. Jangan mengubah backend, melakukan backend build/test/migration, atau mengabaikan aturan keamanan workspace.
- Setelah coding, lakukan verifikasi frontend sesuai bagian 11 dan laporkan hasil aktual. Jangan berhenti hanya pada rekomendasi atau contoh kode.

---

## 1. ROLE DAN TUJUAN TASK

Bertindak sebagai Senior Frontend Engineer dan UI/UX Engineer untuk sistem informasi rumah sakit Quilvian V2. Implementasikan redesign halaman **Beranda Layanan Saya** agar menjadi dashboard personal pegawai yang modern, profesional, menarik, informatif, ringkas, responsif, dan mudah digunakan.

Ubah orientasi halaman dari kumpulan tombol pengajuan dan tabel panjang menjadi **Employee Self Service Dashboard** yang memprioritaskan informasi penting dan aktivitas harian pegawai.

Keputusan desain yang sudah disetujui dan wajib dipertahankan:

1. Personal Welcome Header.
2. Empat KPI Summary Cards dengan ikon.
3. Presensi Hari Ini dan Jadwal Hari Ini.
4. Grafik Statistik Kehadiran dan Saldo Cuti.
5. Grafik Status Permohonan Saya.
6. Permohonan Terakhir.
7. **Akses Cepat Layanan dalam Compact Accordion di bagian paling bawah dashboard.**

Jangan mengembalikan akses cepat ke area atas atau menggunakan kumpulan card vertikal besar yang memenuhi layar. Jangan mendesain ulang sidebar profil atau halaman transaksi layanan mandiri.

---

## 2. LANGKAH PERTAMA — WAJIB BACA SOURCE CODE

Sebelum coding:

- Baca source code terkait langsung dan ikuti arsitektur, convention, serta base component Quilvian. Jangan memanggil, menjalankan, atau mendelegasikan task melalui Skills maupun sub-agent berbasis Skills.
- Periksa branch, HEAD SHA, dan status worktree aktual. Bandingkan dengan snapshot di atas jika terdapat perubahan terbaru. Pertahankan perubahan existing yang tidak terkait task ini.
- Telusuri route, view, component, CSS, state, permission, API client, DTO, dan service terkait. Jangan melakukan perubahan hanya berdasarkan screenshot atau mockup.
- Backend merupakan referensi kontrak data. Jangan melakukan perubahan backend dalam task ini. Jika kontrak nyata tidak mendukung suatu visualisasi, laporkan dan gunakan representasi aman yang tersedia.

### 2.1 Frontend — file utama yang telah teridentifikasi

| File | Fokus pemeriksaan |
|---|---|
| `src/app/(dashboard)/hrd/self-service/page.jsx` | Route utama dan `UnifiedEssPortalView` |
| `src/app/(dashboard)/corporate/hrd/self-service/page.jsx` | Redirect existing ke route utama |
| `src/components/view/hr/approvals/unified-ess-portal-view.jsx` | View utama, QUICK_LINKS, KPI, data saldo, data permohonan, permission, layout |
| `src/components/view/settings/sidebar-profile/user-profile-sidebar.jsx` | Referensi identitas, status presensi, menu profil, mekanisme navigasi; jangan redesign sidebar |
| `src/lib/constants/self-services/self-service-profile-menu.js` | Struktur kategori layanan dan requiredPermission |
| `src/lib/constants/self-services/self-service-request-constants.js` | `SELF_SERVICE_ROUTES` |
| `src/lib/constants/hr/approvals/approval-constants.js` | `APPROVAL_PERMISSIONS`, `APPROVAL_ROUTES`, `REQUEST_TYPE`, `WORKFLOW_STATUS`, mapping label |
| `src/lib/services/hr/employee-self-service.js` | `EmployeeSelfService`, saldo cuti, jadwal, layanan mandiri |
| `src/lib/services/hr/unified-approval-service.js` | `UnifiedApprovalService.getMyRequests` |
| `src/lib/hooks/hr/use-hr-remote-data` | Pattern remote data, strict permission, paginasi, error, loading |
| `src/style/hr/workforce-core/workforce-core.module.css` | `toolbarGroup`, shared panel, token dan pola styling |
| `src/style/components/features/base-features/base-data-components.module.css` | Layout base page |
| `src/style/administrator/region/administrator-region-table.module.css` | Styling tabel existing |
| `src/style/administrator/region/administrator-region-tokens.module.css` | Design token existing |
| `package.json` | Dependency dan script testing/build |

Periksa juga implementasi `Hero`, `BaseButton`, `SummaryGrid`, `DataTable`, `InformationAlert`, `HrPanel`, `HrStatusBadge`, komponen accordion dan chart shared yang tersedia. Temukan melalui import aktual; jangan membuat path atau symbol seolah-olah sudah ada.

Telusuri hook/service presensi yang diimpor sidebar dan halaman Presensi Saya. Import `useAttendanceCapture` terlihat pada source sidebar, tetapi path file fisik hook belum berhasil diverifikasi pada tahap planning. Cari ekstensi/path sebenarnya di worktree, lalu reuse implementasi status presensi yang sah. Jangan menebak hook baru atau menduplikasi request capture.

Periksa komponen menu dan filter akses yang digunakan sidebar, termasuk mekanisme `useEffectivePermissions`, `useSystemFeatures`, `adaptPayrollMenuItems`, dan `filterMenuItemsByPermission` bila relevan. Jangan mengubah perilaku global helper tersebut hanya untuk dashboard.

### 2.2 Backend — referensi kontrak yang telah teridentifikasi

Di repository `DevBenari/NewQuilvianSystemBackend` branch `MHamzah`, baca sekurangnya:

```text
Areas/SelfServices/HumanResource/Controllers/LeaveBalanceSelfServiceController.cs
Areas/SelfServices/HumanResource/Controllers/AttendanceSelfServiceController.cs
Areas/SelfServices/HumanResource/Controllers/MyScheduleSelfServiceController.cs
Areas/Corporate/HumanResource/LeaveManagement/DTOs/LeaveEntitlementBalanceQueryDtos.cs
Areas/Corporate/HumanResource/LeaveManagement/Services/LeaveEntitlementBalanceQueryService.cs
Areas/Corporate/HumanResource/AttendanceManagement/DTOs/AttendanceDailyQueryDtos.cs
Areas/Corporate/HumanResource/AttendanceManagement/DTOs/AttendanceSelfServiceCaptureDtos.cs
Areas/Corporate/HumanResource/WorkflowManagement/Controllers/WorkflowInboxAndInstancesController.cs
Areas/Corporate/HumanResource/WorkflowManagement/Services/WorkflowInstanceCreationService.cs
```

Trace DTO dan service jadwal/presensi yang diperlukan dari controller tersebut. Gunakan identitas pegawai berdasarkan sesi, bukan parameter user/employee ID buatan client.

---

## 3. SOURCE FACT DAN ROOT CAUSE

Temuan berikut berdasarkan snapshot source yang diperiksa pada tahap planning. Konfirmasi kembali apabila HEAD aktual telah berubah.

### 3.1 Tampilan existing

- Route `/hrd/self-service` merender `UnifiedEssPortalView`.
- Route `/corporate/hrd/self-service` melakukan redirect ke `/hrd/self-service`; pertahankan redirect.
- View utama menggunakan `Hero`, `SummaryGrid`, `HrPanel`, `DataTable`, dan `InformationAlert`.
- `QUICK_LINKS` adalah array 10 tautan yang dirender sebagai `BaseButton` dalam `panelStyles.toolbarGroup`.
- `.toolbarGroup` menggunakan `display: flex`, `flex-wrap: wrap`, alignment center, dan gap; tidak ada pengelompokan kategori maupun ikon per layanan dalam area tersebut.
- Urutan existing: header, KPI, panel Ajukan Permohonan, tabel saldo cuti, tabel permohonan terakhir.
- Tidak terdapat chart dan panel ringkasan presensi/jadwal pada view utama yang diperiksa.
- Navigasi riwayat muncul di header dan panel permohonan terakhir. Rapikan menjadi navigasi kontekstual di panel permohonan, tanpa menghapus kemampuan pengguna mengakses riwayat.

### 3.2 Data existing

- Saldo cuti dimuat melalui `EmployeeSelfService.getLeaveSummary(signal)` dengan permission `MyLeaveBalance:Read`.
- Permohonan terakhir dimuat melalui `UnifiedApprovalService.getMyRequests({ pageNumber: 1, pageSize: 3 }, signal)` dengan permission `WorkflowInboxInstance:ViewOwn`.
- KPI Total Permohonan menggunakan `latest.data.totalData`, bukan panjang `items`.
- DTO saldo menyediakan `totalAvailableDays`, `totalPendingDays`, `totalUsedDays`, `totalRemainingDays`, `totalReservedDays`, `totalBalance`, dan `balanceCards`.
- Backend saldo menerima filter `year` opsional. Tanpa `year`, service menjumlahkan seluruh saldo aktif yang memenuhi scope pegawai, tidak otomatis terbatas tahun ini. FE existing belum mengirim `year`.
- Endpoint permohonan pribadi mendukung `status`, `requestType`, `startDate`, `endDate`, `pageNumber`, `pageSize`; filter status menggunakan kecocokan nilai status, sementara rentang waktu difilter berdasarkan `StartedAt`.
- Endpoint summary presensi dan jadwal pribadi tersedia pada backend. Belum digunakan untuk dashboard existing yang diperiksa.
- Kuota lembur bulan berjalan dan plafon benefit medis pribadi belum terverifikasi memiliki kontrak ringkasan ESS yang dapat dipakai. Existing view memang menyampaikan keterbatasan tersebut. Jangan mengarang nilai atau menyimpulkan kuota nol.
- `package.json` memuat `recharts` versi `^2.15.1`, `framer-motion` versi `^11.17.0`, serta library chart lain. Prioritaskan chart/base component existing; tidak perlu menambah dependency baru untuk kebutuhan ini.

### 3.3 Kesimpulan akar masalah

Permasalahan utama adalah information hierarchy, komposisi layout, dan presentasi akses cepat yang belum dikelompokkan. Ketersediaan data tambahan sudah terbukti pada level source untuk sebagian kebutuhan. Redesign bukan alasan mengubah proses bisnis, permission, atau database.

---

## 4. TARGET VISUAL — SKEMA FINAL YANG DISETUJUI

### 4.1 Desktop

```text
+--------------------------------------------------------------------------------+
| 01. PERSONAL WELCOME HEADER                                                    |
| [Avatar] Selamat siang, [Nama Pegawai]                     [Hari, Tanggal]      |
|          [Departemen] - [Jabatan]                                              |
|          Beranda Layanan Saya                                                 |
+--------------------------------------------------------------------------------+
| 02. KPI SUMMARY CARDS                                                          |
| [Sisa Cuti]      [Cuti Diproses]      [Cuti Terpakai]      [Total Permohonan]   |
+--------------------------------------------------------------------------------+
| 03. PRESENSI HARI INI                  | JADWAL HARI INI                       |
| Jam Masuk | Jam Pulang | Status         | Shift | Jam kerja | Lokasi/Unit       |
| [Buka Presensi Saya]                   | [Jadwal & Tukar Shift]                |
+--------------------------------------------------------------------------------+
| 04. STATISTIK KEHADIRAN                | SALDO CUTI SAYA                        |
| [Filter periode]                       | [Tahun]                              |
| Bar chart                              | Donut atau bar chart yang valid      |
| Hadir / Terlambat / Absen / Libur       | Tersedia / Diproses / Terpakai        |
| [Lihat Presensi]                       | [Detail saldo / Cuti Saya]            |
+--------------------------------------------------------------------------------+
| 05. STATUS PERMOHONAN SAYA                                                     |
| [Filter periode jika digunakan]                                                |
| Grafik distribusi status dan legend + jumlah                                  |
+--------------------------------------------------------------------------------+
| 06. PERMOHONAN TERAKHIR                                    [Lihat Semua ->]    |
| No. Tiket | Jenis | Diajukan | Tahap | Status                                  |
| Maksimum 3 permohonan terbaru; empty state apabila belum ada                    |
+--------------------------------------------------------------------------------+
| 07. AKSES CEPAT LAYANAN (COMPACT ACCORDION - PALING BAWAH)                      |
| [Ikon] Kehadiran & Jadwal          [n layanan] [v]                              |
| [Ikon] Cuti & Lembur              [n layanan] [v]                              |
| [Ikon] Keuangan & Administrasi    [n layanan] [v]                              |
|                    [Lihat Seluruh Layanan ->]                                  |
+--------------------------------------------------------------------------------+
```

Urutan section tidak boleh diacak tanpa persetujuan user. Pertahankan dashboard informatif, bukan katalog semua fitur ESS.

### 4.2 Arah visual

- Modern Healthcare Employee Dashboard, clean dan profesional.
- Pertahankan warna utama teal/turquoise, background netral terang, surface putih, typography, radius, dan spacing dari design token Quilvian.
- Palet referensi konsep: primary `#086774`, secondary `#0DABBA`, background `#F0F7F8`, surface `#FFFFFF`, text `#163644`. Ini referensi visual, bukan penggantian token global. Prioritaskan token aktual dan tema yang didukung aplikasi.
- Gunakan icon existing yang konsisten, border lembut, shadow ringan, hierarki heading jelas, card dengan ketinggian natural, dan whitespace proporsional.
- Gunakan grid responsif. Hindari fixed height besar, kolom kosong, hero terlalu tinggi, gradient berlebihan, animasi berat, dan decorative chart tanpa data.
- Bila tema gelap telah didukung aplikasi, jangan hardcode warna putih/teks gelap sehingga tema tersebut rusak.

---

## 5. TASK IMPLEMENTASI FRONTEND

### TASK 01 — Restrukturisasi view dan komponen

1. Refactor `UnifiedEssPortalView` menjadi susunan tujuh section yang disetujui.
2. Pertahankan route, authentication guard, dan app shell existing.
3. Gunakan kembali base component dan shared chart/accordion yang sesuai. Jika perlu komponen presentasional baru, tempatkan mengikuti konvensi folder ESS/HR existing, dengan tanggung jawab jelas. Nama komponen seperti `EssWelcomeHeader`, `EssTodayActivity`, `EssAttendanceChart`, `EssLeaveChart`, `EssRequestStatusChart`, dan `EssQuickAccessAccordion` hanya usulan, bukan klaim file existing.
4. Letakkan style khusus ESS dalam CSS Module yang terisolasi. Hindari perubahan pada shared CSS `.toolbarGroup`, `DataTable`, `HrPanel`, atau global theme yang berdampak ke menu lain.
5. Pertahankan `useHrRemoteData`, strict permission, existing Axios instance, dan utility formatter bila sesuai. Pisahkan presentation dari data loading dan mapping.
6. Jangan membuat halaman transaksi, workspace, atau modal baru untuk fitur yang sudah ada.

### TASK 02 — Personal Welcome Header

- Gunakan komponen `Hero` existing jika dapat diadaptasi tanpa regresi; bila perlu bungkus dalam komponen lokal.
- Tampilkan nama pegawai, foto/avatar yang sah atau fallback inisial/ikon, departemen, jabatan, hari dan tanggal lokal pegawai/site.
- Gunakan data profil/session existing, termasuk mekanisme fallback yang benar. Jangan hardcode nama Mira Safitri, jabatan, unit, foto, tanggal atau jam dari contoh desain.
- Greeting pagi/siang/sore/malam bersifat presentasional. Gunakan timezone/format tanggal existing yang konsisten; jangan menjadikan waktu browser sebagai sumber keputusan presensi.
- Header ringkas dan tidak menduplikasi tombol riwayat dari section 06.

### TASK 03 — Empat KPI Summary Cards

| KPI | Field server | Format |
|---|---|---|
| Sisa Cuti Tersedia | `totalAvailableDays` | Hari |
| Cuti Sedang Diproses | `totalPendingDays` | Hari |
| Cuti Terpakai | `totalUsedDays` | Hari |
| Total Permohonan Saya | `totalData` dari my-requests tanpa filter status | Jumlah permohonan dalam scope berlabel |

- Gunakan ikon kategori, nilai numerik yang terbaca, label singkat, dan penjelasan/unit kecil. Pertahankan presisi hari pecahan dari backend; gunakan formatter existing.
- Tiga KPI cuti hanya terlihat apabila `MyLeaveBalance:Read` diizinkan. KPI permohonan hanya apabila `WorkflowInboxInstance:ViewOwn` diizinkan. Jangan menampilkan angka nol untuk akses ditolak.
- Default saldo cuti menggunakan tahun berjalan berdasarkan konteks tanggal/timezone aplikasi; tampilkan tahun yang dipakai. Tambahkan dukungan query `year` pada service existing secara backward-compatible (pertahankan signature caller lama), atau reuse method/query yang sudah mendukungnya apabila worktree lebih baru.
- Gunakan satu respons saldo yang sama untuk KPI, chart dan detail saldo sehingga angka konsisten. Filter tahun tidak boleh sekadar mengganti label.
- Total permohonan default mengikuti cakupan existing (seluruh permohonan pribadi). Jika ditampilkan untuk periode tertentu, kirim filter yang benar dan labeli scope; jangan menyamakan otomatis dengan periode cuti atau kehadiran.
- Bedakan loading, error, unauthorized, belum memiliki saldo, dan nilai nol yang valid. Jangan gunakan `initialData` sebagai angka hasil sukses sebelum request selesai.

### TASK 04 — Presensi Hari Ini

- Tampilkan jam masuk, jam pulang, status hari ini, dan CTA **Buka Presensi Saya**.
- Sumber status: GET `/api/v1/self-services/human-resource/attendance/capture-status` melalui hook/service capture existing. Gunakan kontrak status, timezone, dan attendance day dari backend; jangan mengambil catatan hari sebelumnya sebagai status hari ini.
- Gunakan status dan formatter existing (misalnya `formatAttendanceTime` bila tersedia). Jangan invent status bisnis atau mengartikan error sebagai Belum Masuk.
- CTA menuju `SELF_SERVICE_ROUTES.attendance` (`/self-services/human-resource/attendance`).
- Dashboard hanya membaca status. Jangan menambah aksi check-in/check-out, GPS capture, fingerprint, atau bypass geofence. Transaksi tetap di halaman Presensi Saya.
- Pastikan core ESS access dan ownership mengikuti mekanisme existing; jangan mensyaratkan permission manual baru untuk presensi yang memang system-only.

### TASK 05 — Jadwal Hari Ini

- Tampilkan shift, jam kerja, dan unit/lokasi hanya jika field tersedia dari jadwal terbit yang sah. Dukung kondisi hari libur, tidak ada jadwal, shift lintas tengah malam, dan data tidak tersedia.
- Sumber data: GET `/api/v1/self-services/human-resource/my-schedule`, melalui service `EmployeeSelfService.getMySchedule` dan parameter tanggal yang sesuai DTO aktual.
- Data jadwal hanya dibaca apabila `MySchedule:Read` tersedia. Hak `MyShiftSwap:Read` dapat memberi akses ke halaman tukar shift existing tetapi tidak otomatis memberi izin membaca API jadwal.
- CTA **Jadwal & Tukar Shift** menggunakan `SELF_SERVICE_ROUTES.schedule` dan gate navigasi existing (verifikasi permission OR yang digunakan halaman terkait).
- Jangan gunakan unit roster sebagai pengganti jadwal pribadi atau mengirim ID pegawai lain untuk mengambil jadwal.

### TASK 06 — Grafik Statistik Kehadiran

- Buat bar chart menggunakan Recharts atau shared chart existing. Gunakan data GET `/api/v1/self-services/human-resource/attendance/summary` dengan `startDate`, `endDate` atau `customPeriod` sesuai contract yang sah.
- Default periode **Bulan Ini**. Sediakan filter periode yang ringkas (minimal bulan berjalan dan pemilihan bulan/rentang yang didukung). Pastikan perubahan filter memuat data yang tepat tanpa race condition atau menampilkan respons periode lama.
- Gunakan field summary `presentDay`, `lateDay`, `absentDay`, `holidayDay`; `restDay`, `earlyLeaveDay`, `missingPunchDay` dapat ditampilkan bila relevan dan tetap ringkas. Format hari dan tooltip dengan bahasa Indonesia.
- Kategori terlambat dapat merupakan bagian dari hari hadir; gunakan bar independen dan jangan menjumlahkan semua kategori menjadi total hari atau pie chart. Jangan menghitung ulang attendance rate jika server sudah menyediakan `attendanceRatePercentage`.
- Gunakan warna status konsisten: teal/hijau hadir, amber terlambat, merah absen, biru/netral libur. Label tetap tersedia sehingga makna tidak bergantung pada warna saja.
- Berikan legend/label/tooltip, skeleton, empty state, error state, serta CTA/detail ke halaman presensi existing.
- Jangan menampilkan absensi untuk tanggal yang belum berjalan hanya karena periode kalender mencakup tanggal tersebut. Ikuti scope summary backend.

### TASK 07 — Grafik Saldo Cuti Saya

- Gunakan data summary yang sama dengan KPI, termasuk filter `year` yang sama.
- Desain awal yang disetujui berupa donut chart dengan nilai sisa cuti di tengah dan legend tersedia, diproses, terpakai. Namun donut hanya boleh digunakan jika ketiga kategori benar-benar saling eksklusif, nonnegatif, dan memiliki denominator yang sah menurut perhitungan backend.
- Verifikasi hubungan `availableDays`, `remainingDays`, `reservedDays`, `pendingDays`, dan `usedDays` dari service/model. Jangan mengasumsikan bahwa jumlah tersedia + pending + used merupakan kuota tahunan resmi. Jika tidak dapat dibuktikan, gunakan grouped/horizontal bar chart atau tiga progress/metric rows independen dengan satuan hari; jangan membentuk persentase palsu.
- Jika data valid semuanya nol, tampilkan state nol yang jelas; jika `totalBalance == 0` atau `balanceCards` kosong, tampilkan pesan belum ada saldo untuk tahun terpilih, bukan donut penuh warna. Error dan izin tidak tersedia harus berbeda dari empty state.
- Pertahankan akses detail per jenis cuti, minimal jenis, tahun, tersedia, sisa, dan informasi pending/used bila relevan. Tampilkan tabel ringkas melalui disclosure/detail compact di dalam section saldo atau tautan Cuti Saya; jangan membuat tabel besar yang memenuhi dashboard. Data detail lama tidak boleh hilang tanpa jalur pengganti yang sah.
- CTA ke `SELF_SERVICE_ROUTES.leave` hanya jika permission `MyLeaveRequest:Read` diizinkan. Jika hanya memiliki `MyLeaveBalance:Read`, tetap sediakan detail saldo yang boleh dilihat pada dashboard tanpa memberi akses ke route yang tidak sah.

### TASK 08 — Grafik Status Permohonan Saya

- Sumber: GET `/api/v1/hrd/workflow/my-requests`, menggunakan `UnifiedApprovalService.getMyRequests` dengan `WorkflowInboxInstance:ViewOwn`.
- Buat grafik horizontal/stacked bar atau distribusi status compact. Default scope seluruh permohonan pribadi, sama dengan KPI total. Jika menambah filter periode, beri label yang jelas dan gunakan parameter `startDate`, `endDate` sesuai semantik `StartedAt` pada service backend. Jangan memberi label tanggal submit bila filter sebenarnya tanggal mulai workflow.
- Jangan menghitung distribusi dari `items` tiga permohonan terakhir. Gunakan agregasi existing jika benar-benar tersedia dalam scope pribadi; pada snapshot yang diperiksa, endpoint my-requests menyediakan paginasi dan filter status, bukan ringkasan distribusi khusus.
- Gunakan `totalData` dari query terfilter per status yang sah dengan page size kecil jika sesuai kontrak dan performa. Verifikasi enum/nilai status aktual backend terlebih dahulu, bukan hanya label UI. Hindari request massal/unbounded pagination, N+1, atau memuat seluruh riwayat pegawai pada setiap render. Reuse/cache query per scope bila pattern project mendukung, batasi concurrency, gunakan pembatalan request, dan jangan refetch tanpa kebutuhan.
- Alternatif jika agregasi tidak dapat dilakukan secara efisien/akurat: tampilkan ringkasan status yang terbukti dengan scope jelas dan empty/unavailable state untuk bagian yang belum dapat dihitung; laporkan batasannya. Jangan membuat endpoint baru atau mengarang jumlah.
- Gunakan `WORKFLOW_STATUS` dan mapping backend existing. Contoh pengelompokan visual (bukan perubahan status bisnis):

| Kelompok tampilan | Kandidat kode existing FE yang harus dicocokkan dengan backend |
|---|---|
| Draf | `Draft` |
| Menunggu/Diproses | `Submitted`, `Pending`, `InProgress`, `Active` |
| Perlu Revisi | `RevisionRequested`, `Returned`, `ReturnedForRevision` |
| Disetujui | `Approved` |
| Selesai | `Completed` |
| Ditolak | `Rejected` |
| Ditarik/Dibatalkan | `Withdrawn`, `Cancelled` |

- Kelompok harus saling eksklusif, tidak menghitung satu instance dua kali. Status lain/unknown tidak boleh hilang atau disamakan dengan status tertentu tanpa bukti. Gunakan kategori Lainnya hanya jika sisa dapat direkonsiliasi secara valid dengan total dalam scope/filter yang sama, dan tandai bila sebagian data gagal dimuat. Perubahan data selama beberapa request dapat menyebabkan selisih; jangan menyembunyikan mismatch atau mengklaim distribusi lengkap jika belum konsisten.
- Chart dengan seluruh nilai nol harus menampilkan empty state. Berikan jumlah, legend, tooltip, dan alternatif label tekstual yang dapat dibaca pengguna.

### TASK 09 — Permohonan Terakhir

- Pertahankan query existing `getMyRequests({ pageNumber: 1, pageSize: 3 }, signal)` untuk tiga permohonan paling baru sesuai sorting server. Jangan mengganti sorting atau membuat item contoh.
- Pertahankan informasi penting: nomor tiket, jenis, tanggal, tahap/progres dan status. Gunakan `REQUEST_TYPE`, `WORKFLOW_STATUS`, `resolveApprovalInfo`, `HrStatusBadge`, dan formatter existing.
- Pertahankan CTA **Lihat Semua** menuju `APPROVAL_ROUTES.myRequests` (`/hrd/self-service/my-requests`). Jangan duplikasi CTA riwayat pada header.
- Jika row memiliki akses detail yang sah dan route existing tersedia, reuse navigasi tersebut; jangan invent route detail atau melewati permission. Fitur revisi/persetujuan tetap di halaman existing.
- Jika belum ada permohonan, tampilkan pesan singkat dan arahkan pengguna ke Akses Cepat Layanan atau sidebar, tanpa membuat tombol yang membuka form tidak sah.
- Gunakan tabel compact di desktop; pada mobile, gunakan pola responsive table/list yang didukung existing. Jangan menyembunyikan status atau tahap penting.

### TASK 10 — Compact Accordion Akses Cepat Layanan (WAJIB PALING BAWAH)

Ganti panel kumpulan tombol `QUICK_LINKS` dengan **Akses Cepat Layanan** dalam Compact Accordion. Ini adalah perubahan inti yang secara khusus disetujui user.

#### 10.1 Struktur dan menu target

Presensi Saya serta Jadwal & Tukar Shift tetap menjadi CTA aktivitas utama di section 03. Jangan menduplikasi keduanya di accordion apabila CTA terkait sudah tersedia. Akses lengkap seluruh layanan tetap melalui sidebar profil existing.

| Kategori | Menu | Route existing (`SELF_SERVICE_ROUTES`) | Gate akses |
|---|---|---|---|
| Kehadiran & Jadwal | Koreksi Presensi | `attendanceCorrection` | `MyAttendanceCorrection:Read` |
| Kehadiran & Jadwal | Dispensasi Presensi | `attendanceDispensation` | `MyAttendanceDispensation:Read` |
| Kehadiran & Jadwal | Izin Pulang Cepat | `earlyLeave` | `MyEarlyLeavePermission:Read` |
| Kehadiran & Jadwal | Perubahan Jadwal | `scheduleChange` | `MyScheduleChange:Read` |
| Kehadiran & Jadwal | Dinas Luar | `officialDuty` | `MyOfficialDuty:Read` |
| Cuti & Lembur | Ajukan Cuti | `leaveRequest` | `MyLeaveRequest:Create` dan gate tambahan yang diwajibkan halaman tujuan |
| Cuti & Lembur | Cuti Saya | `leave` | `MyLeaveRequest:Read` |
| Cuti & Lembur | Rencana Lembur | `overtime` | OR permission existing untuk `OvertimePlan` (ViewSelf/Create) atau `OvertimeRealizationEss` (View/Create) |
| Keuangan & Administrasi | Slip Gaji Saya | `payslips` | `MyPayslip:Read` |
| Keuangan & Administrasi | Klaim Restitusi | `restitutionClaims` | OR `RestitutionClaim:ViewOwn` / `RestitutionClaim:Submit` |
| Keuangan & Administrasi | Surat & Layanan HR | `serviceRequests` | OR `HrServiceEss:ViewOwn` / `HrServiceEss:CreateRequest` |

Jumlah target sebelum filter permission adalah 5 + 3 + 3 layanan. Jumlah aktual harus dihitung dari item yang benar-benar boleh ditampilkan. Jangan hardcode angka jumlah.

**Catatan permission penting:** Source dashboard lama menggunakan `MyLeaveRequest:Create` untuk Ajukan Cuti, sedangkan menu sidebar memiliki definisi akses yang tidak identik. Pertahankan gate action Create untuk CTA pengajuan baru dan cocokkan route guard existing. Jangan menjadikan sekadar permission Read sebagai izin mengajukan transaksi. Untuk seluruh menu lainnya, pertahankan aturan OR/AND dan feature flags yang benar menurut source terkini. Tidak boleh memperluas permission hanya demi konsistensi visual.

Jangan menambah seluruh layanan dari sidebar ke accordion. Kelola Data Saya, Pengunduran Diri, Kinerja & Diklat, Praktik Klinis, Pengaduan & K3, dan layanan lain tetap tersedia melalui navigasi existing sesuai akses. Jumlah 11 pada daftar accordion tidak berarti jumlah total fitur ESS.

#### 10.2 Skema compact ketika tertutup dan terbuka

```text
AKSES CEPAT LAYANAN
Pilih kategori layanan sesuai kebutuhan Anda.

+------------------------------------------------------------------------+
| [calendar] Kehadiran & Jadwal                      5 layanan    [v]   |
|            Kelola kehadiran dan jadwal kerja                           |
+------------------------------------------------------------------------+
| [clock]    Cuti & Lembur                           3 layanan    [v]   |
|            Pengajuan cuti dan lembur pegawai                           |
+------------------------------------------------------------------------+
| [wallet]   Keuangan & Administrasi                3 layanan    [v]   |
|            Penghasilan, klaim dan administrasi HR                       |
+------------------------------------------------------------------------+
                     Lihat Seluruh Layanan ->
```

Contoh apabila kategori pertama dibuka (jumlah contoh sebelum permission filter):

```text
+------------------------------------------------------------------------+
| [calendar] Kehadiran & Jadwal                       5 layanan   [^]   |
| [icon] Koreksi Presensi        [>] | [icon] Dispensasi Presensi   [>]   |
| [icon] Izin Pulang Cepat       [>] | [icon] Perubahan Jadwal      [>]   |
| [icon] Dinas Luar              [>] |                                   |
+------------------------------------------------------------------------+
| [clock]    Cuti & Lembur                            3 layanan   [v]   |
+------------------------------------------------------------------------+
| [wallet]   Keuangan & Administrasi                 3 layanan   [v]   |
+------------------------------------------------------------------------+
```

#### 10.3 Interaksi dan visual wajib

- Semua kategori **tertutup saat initial render/kunjungan baru**. Hanya satu kategori terbuka dalam satu waktu. Klik kategori yang sedang terbuka menutupnya. Membuka kategori lain menutup kategori sebelumnya.
- Header kategori memiliki ikon, judul, deskripsi pendek, jumlah layanan yang diizinkan, dan chevron expand/collapse.
- Isi kategori menggunakan **horizontal clickable menu card/list item**: ikon kecil di kiri, label, chevron kanan. Seluruh permukaan item dapat diakses sebagai link/button navigasi yang sah. Jangan membuat card tinggi dengan ikon di tengah seperti konsep awal.
- Gunakan dua kolom untuk isi accordion desktop jika ruang cukup; gunakan satu kolom pada layar sempit. Grid harus mengikuti jumlah item dan tidak membuat placeholder card atau ruang kosong besar ketika permission mengurangi item.
- Gunakan animasi expand/collapse halus sekitar 200–300 ms, hover/focus ringan. Prioritaskan accordion/base component existing atau `framer-motion` yang sudah terpasang. Jangan menggabungkan animasi yang menyebabkan layout jump atau clipping menu.
- Klik item langsung membuka route existing. Khusus Ajukan Cuti pertahankan `?form=baru` melalui constant `leaveRequest`. Jangan membuat modal pengajuan baru, modal pemilih menu, atau route baru.
- Kategori tanpa item yang diizinkan tidak dirender. Saat permission belum selesai dimuat, jangan render item restricted sementara. Bila item/kategori aktif hilang akibat perubahan permission, tutup/bersihkan state yang terkait.
- Untuk **Lihat Seluruh Layanan**, gunakan mekanisme existing untuk membuka sidebar profil/Layanan Saya jika tersedia. Telusuri event/state/trigger yang sah; jangan membuat sidebar kedua atau tombol dekoratif yang tidak berfungsi. Jika belum tersedia mekanisme reusable, laporkan dan gunakan navigasi/trigger existing yang benar-benar berfungsi, atau hilangkan CTA sementara dengan alasan yang jelas (sidebar profil tetap dapat digunakan).
- Jaga state accordion lokal, tidak perlu menyimpan state di database atau menambah API. Hindari nested interactive elements, gunakan header button dengan `aria-expanded`, `aria-controls`, ID unik, dan fokus keyboard yang benar.

---

## 6. KONTRAK API DAN DATA OWNERSHIP

Gunakan Axios/service wrapper existing. URL di bawah adalah path HTTP lengkap (prefix `/api` dapat ditambahkan oleh Axios base URL; jangan menduplikasi prefix pada client).

| Kebutuhan | Method + endpoint existing | Akses/ketentuan |
|---|---|---|
| Status presensi hari ini | `GET /api/v1/self-services/human-resource/attendance/capture-status` | Core ESS authenticated user + workforce context + self ownership |
| Summary presensi | `GET /api/v1/self-services/human-resource/attendance/summary` | Core ESS; filter tanggal/periode existing |
| Jadwal pribadi | `GET /api/v1/self-services/human-resource/my-schedule` | `MySchedule:Read`, jadwal terbit milik sendiri |
| Summary saldo cuti | `GET /api/v1/self-services/human-resource/leave/balances/summary?year=YYYY` | `MyLeaveBalance:Read`; filter tahun sesuai UI |
| Permohonan pribadi | `GET /api/v1/hrd/workflow/my-requests` | `WorkflowInboxInstance:ViewOwn`; pagination dan filter existing |

- Tidak boleh memakai endpoint corporate/admin sebagai shortcut untuk membaca data ESS pribadi. Jangan gunakan inbox approval sebagai sumber status permohonan milik sendiri.
- Jangan mengubah API untuk menerima identitas pegawai dari client apabila backend menggunakan sesi.
- Jangan membuat kuota lembur atau plafon benefit medis dari angka dummy. Pertahankan pemberitahuan keterbatasan existing secara ringkas dan relevan bila informasi itu masih belum tersedia; jangan menyatakan ketersediaan server tanpa verifikasi.
- Jangan menambah endpoint, DTO, entity, migration, perubahan database, atau permission baru untuk pekerjaan ini. Bila ditemukan bug kontrak nyata, dokumentasikan lokasi, response dan dampak, lalu hentikan hanya bagian yang terblokir; lanjutkan bagian frontend yang independen.

---

## 7. LOADING, EMPTY, ERROR, DAN PERFORMANCE

1. Setiap panel mempunyai loading/error/empty state independen. Kegagalan API jadwal tidak boleh menghilangkan saldo cuti atau panel lain yang berhasil dimuat.
2. Gunakan skeleton yang mengikuti ukuran konten secara wajar. Hindari fullscreen blocking loader untuk setiap fetch kecil.
3. Data 0 valid berbeda dari data belum tersedia, response error, dan tidak memiliki permission. Tampilkan tanda `-`/pesan yang sesuai, bukan 0 palsu. Jangan menampilkan grafik dummy saat kosong atau error.
4. Untuk 401 gunakan alur autentikasi existing; untuk 403 jangan bypass permission; untuk 404/409/500 tampilkan state panel sesuai kontrak/utility error existing dan retry yang aman jika relevan. Jangan expose stack trace atau data sensitif.
5. Jangan memanggil API restricted sebelum permission siap dan disetujui. Jangan memicu fetch dari render atau setiap animasi accordion.
6. Gunakan AbortSignal, dependency dan cache existing secara tepat. Hindari request duplikat yang tidak diperlukan dengan sidebar/status presensi, refetch loop, data stale lintas akun, memory leak, dan race condition saat ganti filter.
7. Data chart harus berasal dari respons aktual atau agregasi deterministik yang dapat dijelaskan. Tidak boleh menanam angka, nama, tanggal, jadwal, atau permohonan contoh dalam production path. Fixture sintetis hanya untuk automated test terisolasi.
8. Lakukan memoization hanya pada transformasi yang bermanfaat; gunakan chart responsive dengan tinggi yang cukup, bukan tinggi tetap yang mendominasi layar.
9. Ketika logout atau akun berubah, jangan mempertahankan data personal/cache pengguna sebelumnya. Jaga isolasi data berdasarkan mekanisme autentikasi dan caching existing.

---

## 8. RESPONSIVE DAN ACCESSIBILITY

Gunakan breakpoint/token existing. Target acuan yang dapat diuji:

| Viewport | KPI | Aktivitas & chart | Isi accordion |
|---|---|---|---|
| Desktop, sekitar 1200 px ke atas | 4 kolom jika seluruh KPI diizinkan | Presensi/jadwal 2 kolom; chart kehadiran/saldo sekitar 60:40 | 2 kolom compact |
| Tablet, sekitar 768–1199 px | 2 kolom atau mengikuti ruang nyata | Dua kolom jika cukup, satu kolom jika tidak | 1–2 kolom |
| Mobile, di bawah 768 px | 2 kolom bila label/nilai muat; satu kolom pada layar sangat sempit | Satu kolom | Satu kolom horizontal list |

- Perhitungkan lebar content area setelah sidebar navigasi, bukan hanya viewport. Gunakan `min-width: 0`, wrapping teks, dan grid adaptif yang sesuai.
- KPI atau panel yang disembunyikan karena permission tidak boleh meninggalkan slot kosong yang membingungkan.
- Tidak ada horizontal overflow halaman pada 360, 390, 768, 1024, 1280, 1440 px. Jika tabel harus scroll horizontal, batasi pada container tabel tanpa mengganggu dashboard.
- Header, card, chart, legend, tooltip, menu label panjang, dan aksi harus terbaca dan tidak terpotong. Perhatikan fixed header/footer aplikasi.
- Gunakan semantic headings, link/button asli, focus visible, target interaksi cukup besar (sekitar 44 px bila memungkinkan), keyboard Tab/Enter/Space untuk accordion sesuai semantik, serta `aria-expanded` dan `aria-controls`.
- Sediakan label tekstual/summary chart agar data tidak hanya ditampilkan melalui warna. Pastikan kontras yang sesuai tema.
- Hormati `prefers-reduced-motion`; matikan/kurangi animasi accordion dan chart bila pengguna memilihnya. Tidak ada animasi yang menghambat fungsi utama.

---

## 9. BATASAN DAN LARANGAN IMPLEMENTASI

- Scope hanya dashboard Beranda Layanan Saya dan komponen/service frontend pendukung yang benar-benar dibutuhkan.
- Jangan ubah sidebar profil existing secara visual, menu lengkap ESS, route halaman lain, form transaksi, workflow persetujuan, aturan payroll, presensi, cuti, lembur, benefit, atau bisnis klinis.
- Jangan mengubah API contract, payload, DTO, mapping status bisnis, permission/authorization, validasi server, database atau migration.
- Jangan menghapus base component atau mengubah shared component secara global apabila cukup menggunakan wrapper/variant lokal. Jika perubahan shared benar-benar dibutuhkan, dokumentasikan semua caller dan uji regresi.
- Jangan membuat mock API, dummy production data, fallback statistik fiktif, atau menganggap screenshot desain sebagai sumber data.
- Jangan memasang dependency baru jika library yang ada mencukupi. Jangan upgrade React/Next.js/library chart sebagai bagian task ini.
- Jangan melakukan backend build, backend test, migration, seeding atau perubahan database. Backend hanya dibaca untuk referensi. Untuk validasi integrasi, gunakan environment UAT yang sudah tersedia dan akses sah.
- Jangan commit, push, merge, reset, checkout destruktif, atau mengubah konfigurasi deployment tanpa instruksi eksplisit pemilik project. Implementasi dilakukan pada worktree frontend yang sah; laporkan perubahan kepada pemilik.

---

## 10. ACCEPTANCE CRITERIA

| ID | Kriteria objektif |
|---|---|
| AC-01 | `/hrd/self-service` terbuka dan route alias corporate tetap redirect ke halaman yang benar. |
| AC-02 | Tujuh section mengikuti urutan final; Compact Accordion adalah section terakhir, kecuali section tidak relevan disembunyikan karena permission. |
| AC-03 | Welcome Header menampilkan identitas akun aktual, bukan data hardcode. |
| AC-04 | Empat KPI tersedia untuk akun yang memiliki seluruh izin terkait; nilai dan scope cocok dengan server. |
| AC-05 | Presensi Hari Ini menampilkan status/jam aktual sesuai attendance day dan CTA existing; tidak melakukan transaksi presensi dari dashboard. |
| AC-06 | Jadwal Hari Ini menampilkan data pribadi sesuai permission dan kondisi jadwal; tidak mengambil roster/admin sebagai pengganti. |
| AC-07 | Bar chart kehadiran menggunakan summary server, filter periode berfungsi, kategori overlap tidak dihitung sebagai total. |
| AC-08 | Saldo cuti mengikuti filter tahun yang benar; KPI, chart dan detail saldo konsisten. Donut hanya jika komposisi valid; fallback bar independen bila tidak. |
| AC-09 | Grafik status permohonan bersumber dari data seluruh permohonan dalam scope yang dipilih, bukan tiga item terakhir; status lain dan mismatch ditangani jujur. |
| AC-10 | Permohonan Terakhir mempertahankan maksimum tiga record, nomor tiket, jenis, tanggal, tahap, status, dan navigasi Lihat Semua. |
| AC-11 | Accordion initial state tertutup, hanya satu kategori dapat terbuka, klik ulang menutup, animasi ringan. |
| AC-12 | Accordion berisi tiga kategori target, horizontal menu list compact, dan count aktual; kategori kosong tidak muncul. |
| AC-13 | Semua item yang tampil mengarah ke route existing, termasuk Ajukan Cuti dengan `?form=baru`; tidak ada modal atau transaksi baru. |
| AC-14 | Menu dan API restricted tidak diakses ketika permission belum siap/ditolak; fitur presensi system-only tetap mengikuti gate existing. |
| AC-15 | Sidebar profil dan halaman layanan existing tetap bekerja, tanpa perubahan desain global. |
| AC-16 | Tidak ada data dummy; loading, empty, zero valid, unauthorized dan error dibedakan dengan benar pada setiap panel. |
| AC-17 | Kegagalan satu API tidak memblokir panel independen; perubahan filter dan pergantian akun tidak menyebabkan data stale/kebocoran. |
| AC-18 | Tidak ada overflow/overlap pada desktop, tablet dan mobile; label, chart dan menu tetap terbaca. |
| AC-19 | Keyboard, fokus, aria accordion, label chart, dan reduced motion berfungsi. |
| AC-20 | Tidak ada perubahan backend, contract, permission, business logic, migration, atau deployment. |
| AC-21 | Frontend lint, unit test relevan dan build lulus; jika ada blocker, bukti dan status kegagalan disampaikan tanpa menyatakan PASS palsu. |

---

## 11. TESTING WAJIB — FRONTEND DAN UAT LIVE BROWSER

### 11.1 Automated/static verification

- Periksa diff dan pastikan tidak ada perubahan tidak terkait.
- Jalankan ESLint pada file frontend yang berubah, menggunakan script/command sesuai repository.
- Jalankan unit test relevan dengan runner existing (`npm run test:unit` atau subset terisolasi yang sah). Tambahkan test untuk filtering permission dan count accordion, single-open behavior bila test infrastructure mendukung, mapping data chart, filter tahun/periode, empty/zero/error, status unknown dan agregasi yang tidak lengkap.
- Jalankan `npm run build` untuk frontend sesuai instruksi engineering workspace. Jangan mengubah build script atau menonaktifkan lint/test hanya untuk membuat hasil hijau.
- Jangan menjalankan build/test backend atau migration. Jangan menjalankan seed data hanya untuk mengisi dashboard.

### 11.2 Manual / Live Browser UAT

Gunakan environment frontend yang sah dengan backend existing yang sedang tersedia. Gunakan akun uji yang berwenang; jangan memakai akun/credential hardcode, jangan mengambil data pribadi pegawai lain, dan jangan melakukan transaksi presensi/cuti/payroll nyata untuk menguji dashboard. UAT read-only untuk dashboard ini.

| TC | Skenario | Expected result |
|---|---|---|
| UAT-01 | Buka Beranda Layanan Saya dari sidebar | Halaman terbuka, sidebar/navigasi bekerja, urutan section benar. |
| UAT-02 | Akun pegawai dengan data tersedia | Identitas, KPI, chart, presensi, jadwal, permohonan cocok dengan respons API. |
| UAT-03 | Akun tanpa saldo cuti/permohonan (bila tersedia akun uji) | Empty state wajar; tidak ada chart/angka dummy. |
| UAT-04 | Ubah tahun saldo cuti dan periode kehadiran | Query parameter dan visual berubah konsisten, tidak ada response lama menimpa filter baru. |
| UAT-05 | Periksa distribusi status | Cocokkan jumlah dengan scope API, bukan latest tiga item. |
| UAT-06 | Buka, ganti, tutup kategori accordion | Initial collapsed, satu kategori terbuka, animasi halus, count benar. |
| UAT-07 | Klik setiap item yang diizinkan | Menu menuju halaman existing yang benar; Ajukan Cuti membuka form existing. Jangan submit transaksi. |
| UAT-08 | Klik Presensi Saya, Jadwal & Tukar Shift, Lihat Semua | Route existing berfungsi; tidak ada perubahan workflow. |
| UAT-09 | Akun dengan permission terbatas | Item/panel restricted tersembunyi atau mengikuti state izin existing; tidak ada fetch data terlarang. |
| UAT-10 | Simulasikan satu request gagal secara terisolasi di test/dev yang sah | Panel lain tetap berfungsi, error tidak ditampilkan sebagai angka nol. |
| UAT-11 | Viewport desktop, tablet, mobile | Tidak overflow, accordion tetap compact dan terbaca, semua aksi dapat diakses. |
| UAT-12 | Keyboard dan reduced motion | Accordion dapat dibuka/ditutup melalui keyboard, fokus terlihat, animasi mengikuti preferensi. |
| UAT-13 | Refresh dan pindah akun melalui sesi uji yang sah | Data sesuai akun aktif, tidak ada cache bocor, accordion kembali tertutup saat kunjungan baru. |
| UAT-14 | Regression sidebar dan shared component terkait | Sidebar, navigasi, Hero, tabel, summary card dan halaman terkait yang menggunakan shared component tidak rusak. |

Catat hasil berdasarkan testing yang benar-benar dijalankan. Jika tidak tersedia akun, backend, browser atau permission, tandai `NOT RUN` / `BLOCKED` beserta alasan. Jangan menyatakan UAT PASS hanya berdasarkan pembacaan source code. Jangan membuka tiket bug atau mengubah ClickUp tanpa instruksi.

---

## 12. STOP CONDITIONS DAN OUTPUT LAPORAN AGENT

Selesaikan implementasi frontend berdasarkan planning ini tanpa memperluas scope. Berhenti pada bagian yang membutuhkan perubahan backend, keputusan bisnis baru, permission baru, atau akses yang tidak tersedia. Dokumentasikan blocker dan lanjutkan pekerjaan independen yang aman.

Setelah selesai, berikan satu laporan implementasi dengan struktur:

1. **Repository dan branch aktual**: SHA awal yang diperiksa, SHA HEAD/worktree aktual, serta perubahan relevan dari snapshot planning.
2. **Root cause**: kondisi source existing dan perbaikan yang dilakukan.
3. **Daftar file berubah**: path, perubahan dan alasan; pisahkan file baru dari file existing.
4. **Tampilan akhir**: screenshot desktop dan mobile jika browser tersedia, serta contoh accordion tertutup dan terbuka. Jangan membuat screenshot palsu.
5. **Integrasi API**: endpoint, parameter, permission, mapping field, handling loading/empty/error, dan sumber data tiap chart. Jelaskan apakah saldo memakai donut atau bar dan alasannya.
6. **Menu dan permission**: kategori, item dan route aktual, serta count berdasarkan akun uji. Laporkan gate yang tidak dapat diverifikasi.
7. **Perilaku responsive/accessibility**: breakpoint, keyboard, reduced motion dan overflow.
8. **Verifikasi business logic**: konfirmasi bahwa backend, permission, transaksi, route existing dan sidebar tidak diubah; bila ada perubahan yang tidak dapat dihindari, jelaskan dan jangan sembunyikan.
9. **Hasil testing**: command ESLint, unit test, build dan manual UAT; sertakan hasil aktual atau alasan tidak dijalankan.
10. **Acceptance criteria**: tabel AC-01 sampai AC-21 dengan status `PASS`, `FAIL`, `BLOCKED`, atau `NOT RUN` dan evidence singkat.
11. **Sisa masalah dan keterbatasan**: chart yang belum dapat dihitung, API error, data tidak tersedia, perbedaan branch, dan tindakan selanjutnya bila ada.

Jangan menyatakan task selesai sempurna apabila ada AC yang belum terverifikasi. Jangan melakukan commit/push otomatis.

---

## 13. HASIL AKHIR YANG DIHARAPKAN

Halaman Beranda Layanan Saya terlihat seperti dashboard ESS profesional: identitas personal, KPI ringkas, status kerja hari ini, grafik dengan data aktual, riwayat permohonan yang mudah dipahami, dan akses layanan terorganisasi dalam **Compact Accordion di bagian paling bawah**. Pegawai dapat melakukan navigasi dengan cepat tanpa harus melihat seluruh daftar menu secara terus-menerus. Desain, keamanan dan proses bisnis Quilvian V2 tetap konsisten.

**Mulai sekarang: baca source code secara langsung, edit file frontend, dan selesaikan implementasi sesuai urutan task di atas tanpa menggunakan Skills atau meminta approval ulang. Jangan berhenti pada planning atau rekomendasi. Jangan mendesain ulang planning yang telah disetujui tanpa alasan teknis yang dibuktikan dan dilaporkan.**
