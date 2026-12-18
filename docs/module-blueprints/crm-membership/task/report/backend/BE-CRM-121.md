# Laporan Perubahan Backend — `BE-CRM-121`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-121` |
| Judul | Undangan survei |
| Slice | `MVP-5`, `EPIC CRM-16` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-121` |
| Trace | `FR-CRM-170` s.d. `172`; `CRM-DEC-062`, `070`, `071`, `072`; `G-05`; `AT-112` s.d. `115`, `AT-129`, bagian `AT-116` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): integrasi `v3` (`INT-12`, `INT-15`); state `v3` undangan survei; kamus data `CrmSurveyInvitation`; `02-backend-architecture.md` 26.1 dan 26.6 |
| Dependency | `BE-CRM-120` ✅ (versi Aktif per jenis kedatangan), `BE-CRM-104` ✅ (scheduler, checkpoint) |
| Klasifikasi | `MEDIUM`: pembaca, service, dan langkah scheduler baru di submodul `Survey`, tanpa endpoint dan tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/Survey/` (Options, Services, Workers), registrasi DI modul CRM, `appsettings.json` (kunci konfigurasi baru), `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + perubahan yang belum di-commit (`BE-CRM-112`, `113`, `120`, dan task ini) |
| Tanggal | 2026-12-17 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-121" (2026-12-17) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `Survey` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` (opsi, jadwal, pembaca kedatangan, service undangan, langkah scheduler). Entity dan konfigurasi `BE-CRM-101`, `CrmEmailDispatcher` dan `CrmContactEligibilityService` (`BE-CRM-102`), runner `BE-CRM-104` dipakai apa adanya |
| QBE ID yang berlaku | `QBE-SVC-001` (logika di service, langkah scheduler tipis), `QBE-DTO-001` (tidak ada entity yang keluar ke API; tidak ada endpoint), `QBE-LOG-001` (log tanpa data pasien maupun token), `QBE-TXN-001` (setiap tahap menyimpan pekerjaannya sendiri, idempoten); larangan generic repository |
| QBE ID tidak berlaku | `QBE-API-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-PAGE-001` (tidak ada endpoint); entity, configuration, migration (tidak berubah) |
| Drift SHA | HEAD `ba0e9b75`. Area `Survey` berisi model `BE-CRM-101` dan kuesioner `BE-CRM-120`. Perubahan Laboratorium dan berkas bersama di working tree milik sesi lain dan tidak bersinggungan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tabel `CrmSurveyInvitation`, CHECK satu kedatangan, index unik tersaring `EncounterId`/`InpatientEpisodeId`, index unik `TokenHash`, dan index `(Status, ScheduledSendAt)` sudah ada di `AddCrmFoundationComplaintSurvey`). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Kuesioner per jenis kedatangan sudah bisa diatur (`BE-CRM-120`), tetapi belum ada yang mengundang pasien mengisinya. `CRM-DEC-062` meminta survei **tertaut ke kunjungan dan dikirim otomatis setelah kunjungan selesai**, satu kunjungan satu kali. Selama gerbang WA belum ada, tautan dikirim lewat email otomatis (`CRM-DEC-070`).

Aturan yang harus dijaga:

- **Hanya kedatangan yang benar-benar selesai** (`CRM-DEC-071`). Risiko utama task ini: salah membaca "selesai" sehingga survei terkirim ke pasien yang masih dirawat. Karena itu IGD yang berlanjut rawat inap tidak diundang, dan rawat inap baru diundang sesudah pasien keluar fisik.
- **Keluarga pasien meninggal tidak dihubungi** (`CRM-DEC-072`). Kelayakan kontak dinilai saat undangan dibentuk dan dinilai ulang tepat sebelum email dikirim. Rawat inap dengan cara pulang `Unknown` tidak diundang.
- **Jadwal kirim** (`G-05`): paling cepat 60 menit sesudah selesai, hanya pukul 08.00–20.00 WIB, tautan berlaku 7 hari.
- **Satu kedatangan satu undangan** walau scheduler berjalan ulang atau putarannya gagal (`INT-12`).

Contoh: Ibu Sari selesai di Poli Anak Senin 19.30. Undangan terbentuk pada putaran berikutnya dengan jadwal kirim Selasa 08.00 (20.30 sudah di luar jendela) dan berlaku sampai Senin berikutnya 19.30. Selasa 08.00 email berisi tautan terkirim. Bila Rabu petugas memasang tanda Jangan dihubungi untuk Ibu Sari, undangannya menjadi Dibatalkan pada putaran berikutnya.

## 2. Proses bisnis

Satu langkah scheduler `crm-survey-invitations` (urutan 20, sesudah langkah pengaduan) menjalankan empat tahap setiap putaran (bawaan 5 menit):

1. **Bentuk.** `CrmArrivalReader` membaca kedatangan selesai sejak `LastProcessedAt − 10 menit` (`INT-12`):

   | Jenis | Sumber | Syarat | Dikecualikan |
   | --- | --- | --- | --- |
   | Rawat jalan | `RegPatientEncounter` `Outpatient` | `Completed` dan `CompletedAt` di jendela | — |
   | IGD | `Emergency` | Sama, dinilai **sesudah jadwal kirimnya lewat** | Ada kunjungan lain dengan `SourceEncounterId` = IGD itu |
   | Rawat inap | `InpEpisode` | `PhysicallyLeftAt` di jendela; cara pulang `DoctorApproved`, `AgainstMedicalAdvice`, atau `Referred` | Episode Batal; cara pulang `Unknown` |
   | MCU | `MedicalCheckup` | `Completed` | — |
   | Telemedicine, Batal, Tidak Hadir | — | — | Selalu |

   Kedatangan yang sudah punya undangan dilewati. Subjek dinilai `CrmContactEligibilityService` (pesan layanan, saluran email): pasien meninggal, bertanda Jangan dihubungi, dianonimkan, atau tidak tersedia (nonaktif, dihapus, digabung) tidak diundang. Pasien **tanpa email tetap diundang**, karena undangan masih bisa diisi lewat tablet. Undangan memakai versi kuesioner Aktif jenis kedatangannya, jadwal kirim, dan masa berlaku `G-05`.
2. **Batalkan.** Undangan Menunggu/Terkirim yang subjeknya kini meninggal, bertanda Jangan dihubungi, atau dianonimkan menjadi Dibatalkan beserta alasannya (26.6 butir 6).
3. **Kedaluwarsa.** Menunggu/Terkirim yang lewat `ExpiresAt`.
4. **Kirim** (`INT-15`), hanya saat putaran berada di jendela kirim: undangan Menunggu yang jadwalnya lewat, belum gagal tiga kali, dan belum pernah ditolak karena email dimatikan. Kelayakan kontak dinilai ulang. Setiap percobaan membuat token baru; yang disimpan hanya hash SHA-256-nya (`DSN-CRM-19`), token utuh hanya ada di tautan email. `CrmEmailDispatcher` mencatat satu `CrmEmailAttempt` per percobaan.

Jalur tidak normal:

| Keadaan | Hasil |
| --- | --- |
| Email ditolak server atau tidak terjangkau | Tetap Menunggu, percobaan Gagal tercatat; dicoba lagi putaran berikutnya, paling banyak 3 kali |
| Pasien tanpa email | Tetap Menunggu (bisa diisi lewat tablet); percobaan Gagal `NoAddress`, paling banyak 3 kali |
| `Email:Smtp` dimatikan | Satu percobaan `EmailDisabled`, tidak dicoba ulang |
| Alamat halaman survei belum diatur | Email tidak dikirim dan **tidak** menghabiskan jatah percobaan; ringkasan langkah "alamat halaman survei belum diatur", log peringatan |
| Jadwal lewat tetapi putaran di luar 08.00–20.00 | Tidak dikirim; dikirim putaran pertama sesudah 08.00 |
| Undangan berubah di tempat lain saat dikirim (diisi lewat tablet, kirim ulang petugas) | Tidak ditimpa (`RowVersion`); ringkasan "bentrok 1", dinilai lagi putaran berikutnya |
| Jenis kedatangan tanpa versi Aktif | Undangan tidak dibentuk; ringkasan "tanpa kuesioner aktif n", log peringatan per jenis |
| Penyimpanan putaran gagal | Checkpoint tidak maju; putaran berikutnya membaca ulang jendela yang sama |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Integrasi `v3` `INT-12`, `INT-15`; `state-transition-matrix.md` undangan; kamus data `CrmSurveyInvitation`, `MstCrmSetting`; `02-backend-architecture.md` 26.1, 26.6; `00-interview-decisions.md` `CRM-DEC-062`, `070`, `071`, `072`; matriks uji `AT-112` s.d. `116`, `AT-129`; kartu `BE-CRM-122`, `131`, `FE-CRM-123`.
- Kode `BE-CRM-101` (model dan konfigurasi undangan), `BE-CRM-102` (`CrmEmailDispatcher`, `CrmContactEligibilityService`, `CrmPatientReadService`, `CrmTime`), `BE-CRM-103` (seeder kuesioner dan pengaturan), `BE-CRM-104` (`CrmSchedulerRunner`, `ICrmSchedulerStep`), `BE-CRM-113` (pola `CrmServiceComplaintAlertStep`), `SmtpEmailSender`, `RegPatientEncounter`, `InpEpisode`, enum `EncounterType`, `EncounterStatus`, `InpDischargeType`, `InpEpisodeStatus`, pola token `OutpatientPriorityReservationService`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Survey/Options/CrmSurveyOptions.cs` (baru) | `CustomerRelationshipManagement:Survey`: `PublicSurveyBaseUrl` (bawaan kosong), `MaxEmailsPerRound` (1–500, bawaan 50) |
| `Survey/Services/CrmSurveySchedule.cs` (baru) | Jadwal kirim, masa berlaku, dan jendela kirim WIB dari `MstCrmSetting`; aturan murni |
| `Survey/Services/CrmArrivalReader.cs` (baru) | Pembaca kedatangan selesai, baca-saja (26.1) |
| `Survey/Services/CrmSurveyInvitationService.cs` (baru) | Empat tahap putaran, token dan hash, isi email |
| `Survey/Workers/CrmSurveyInvitationStep.cs` (baru) | `ICrmSchedulerStep` `crm-survey-invitations`, urutan 20 |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | Opsi, `CrmArrivalReader`, `CrmSurveyInvitationService`, langkah scheduler |
| `appsettings.json` | Bagian `CustomerRelationshipManagement:Survey` dengan `PublicSurveyBaseUrl` kosong |
| `Tests/QuilvianSystemBackend.CrmTests/Be121SurveyInvitationTests.cs` (baru) | 16 uji |
| `Tests/QuilvianSystemBackend.CrmTests/Be113IncidentEscalationTests.cs` | Host scheduler mendaftarkan `SmtpEmailSender` seperti `Program.cs`; ringkasan langkah dicari per `JobName` karena kini ada dua langkah |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-121` ✅ |
| `task/report/backend/BE-CRM-121.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tidak ada endpoint baru. `CrmSurveyInvitationService.HashToken` disiapkan untuk halaman survei publik `BE-CRM-122` |
| Database | Tidak ada perubahan skema. Langkah ini menulis `CrmSurveyInvitation` dan `CrmEmailAttempt`, dan membaca `RegPatientEncounter`, `InpEpisode`, `MstPatient`, `CrmContactProfile`, `MstServiceUnit` (baca saja). Memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`), yang **belum diterapkan** ke database mana pun; sebelum itu runner melewati putaran (`TablesMissing`) |
| Keamanan/privasi | Token 256-bit acak, base64url. Basis data hanya menyimpan hash SHA-256; token tidak ditulis ke log. Email tanpa nama pasien, No. RM, atau isi klinis: hanya nama unit, tanggal kedatangan, tautan, dan batas berlaku. Alamat tujuan tidak disimpan (`NFR-017`, pola `CrmEmailDispatcher`) |
| Audit | Pekerjaan sistem: tidak ada audit `LoggerService` (matriks audit tidak memintanya). Ringkasan angka per putaran di `CrmJobCheckpoint.LastRunSummary` dan log, tanpa data pasien |
| Konfigurasi | `CustomerRelationshipManagement:Survey:PublicSurveyBaseUrl` harus diisi alamat halaman survei publik frontend (`FE-CRM-123`) sebelum email dikirim. Selama kosong, undangan tetap terbentuk dan dapat diisi lewat tablet |

## 4. Dokumentasi endpoint

Tidak ada endpoint pada task ini. Pekerjaan berjalan di scheduler CRM (`CrmSchedulerHostedService`, `Runtime:Role` yang menjalankan worker).

Ringkasan langkah di `CrmJobCheckpoint` (`JobName = crm-survey-invitations`), contoh:

```text
dibentuk 12, tidak layak 1, tanpa kuesioner aktif 0, cara pulang belum diisi 1, IGD lanjut rawat inap 2,
dibatalkan 0, kedaluwarsa 3, terkirim 9, gagal 1, email dimatikan 0
```

Isi email (subjek "Survei kepuasan pasien"):

```text
Terima kasih telah berkunjung ke {unit} pada {tanggal}.

Kami ingin mendengar pengalaman Anda. Mohon luangkan waktu sekitar 3 menit untuk mengisi survei kepuasan melalui tautan berikut:
{PublicSurveyBaseUrl}/{token}

Tautan berlaku sampai {tanggal pukul jam} WIB dan hanya dapat dipakai sekali.
Email ini dikirim otomatis, mohon tidak dibalas.
```

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False -p:UseSharedCompilation=false` | Berhasil, 0 error, tanpa warning di berkas CRM | `PASS` | Keluaran perintah |
| `dotnet test --filter "Be121\|Be113"` | **31/31** (16 `Be121`, 15 `Be113`) | `PASS` | Keluaran perintah |
| Kontrol negatif, 17 mutasi dalam tiga putaran build | Setiap mutasi menggagalkan uji yang tepat; uji lain di putaran itu tetap lulus | `PASS` | Rincian di bawah. DLL uji bertanggal sesudah setiap pemasangan mutasi |
| `dotnet test` seluruh `CrmTests` sesudah mutasi dipulihkan dan dibangun ulang (DLL 15.22.08) | **163/163** (147 sebelumnya + 16 `Be121`), 10 menit 42 detik | `PASS` | Keluaran perintah |
| QBE checker Strict (6 berkas source) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`, `Final result: PASS` | `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path …` |
| Putaran scheduler di PostgreSQL devYoga, email ke kotak masuk sungguhan | Belum: migration `AddCrmFoundationComplaintSurvey` belum diterapkan; `PublicSurveyBaseUrl` belum ditetapkan | `NOT RUN` | — |

Lingkungan uji:

- `CrmSchedulerRunner` dan registrasi DI asli (`AddCustomerRelationshipManagement`), dengan jam tetap per putaran. Putaran pertama Senin 14 Des 2026 07.00 WIB membuat checkpoint.
- Data awal seeder `BE-CRM-103` asli: pengaturan `DEFAULT` (jeda 60 menit, jendela 08.00–20.00, tautan 7 hari) dan versi Aktif keempat jenis kedatangan.
- Email dikirim `SmtpEmailSender` asli ke server SMTP tiruan di 127.0.0.1 (port acak) yang mencatat penerima dan isi pesan, dan dapat diatur menolak `DATA`.
- Kelayakan kontak dinilai `CrmContactEligibilityService` dan `CrmPatientReadService` asli dari `MstPatient` dan `CrmContactProfile`.
- Index unik tersaring `EncounterId`/`InpatientEpisodeId` dilepas harness SQLite, lalu **dipasang lagi** dengan definisi migration.

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| `AT-112` | IGD A dan B selesai 09.00. Putaran 09.05: belum dinilai (jadwal 10.00). Kunjungan rawat inap dengan `SourceEncounterId` = A terbentuk 09.10. Putaran 10.05: undangan hanya untuk B (kuesioner IGD), ringkasan "IGD lanjut rawat inap 1"; B terbaca walau jendela baca biasa sudah mulai 09.05. Pasien A pulang dari bangsal Rabu 11.00 (`DoctorApproved`) → undangan rawat inap: `InpatientEpisodeId` terisi, `EncounterId` kosong, unit bangsal, cara pulang 1, kuesioner rawat inap, jadwal 12.00, berlaku sampai 23 Des 11.00. Tidak pernah ada undangan untuk A | ✅ |
| `AT-113` | Telemedicine selesai, RJ Batal, RJ Tidak Hadir, RJ "Konsultasi Selesai", RJ `Completed` tanpa `CompletedAt`, dan kunjungan berjenis rawat inap `Completed` → **nol undangan** | ✅ |
| `AT-114` | MCU selesai 10.10 → satu undangan `MedicalCheckup` dengan kuesioner MCU Aktif | ✅ |
| `AT-115` | Lima pasien RJ selesai: meninggal, Jangan dihubungi, dianonimkan, digabung, tanpa email → hanya pasien tanpa email yang diundang (Menunggu); ringkasan "dibentuk 1, tidak layak 4" | ✅ |
| Bagian `AT-116` | Lima episode: `Unknown`, Batal (cara pulang jelas), belum pulang, APS, dirujuk → undangan hanya APS dan dirujuk; ringkasan "cara pulang belum diisi 1" | ✅ |
| `AT-129` | Unit: 19.30 → 08.00 esok, berlaku sampai +7 hari; 10.00 → 11.00; 19.00 → 20.00 (batas akhir termasuk); 19.01 → 08.00 esok; 05.00 → 08.00 hari itu; 23.30 → 08.00 esok; pengaturan lain diikuti; jendela tidak sah jatuh ke bawaan. Integrasi: RJ selesai Senin 19.30 → undangan jadwal Selasa 08.00, berlaku sampai Senin 21 Des 19.30, dokter dan unit tersalin; putaran 23.00 dan 07.55 tidak mengirim; putaran 08.00 mengirim | ✅ |
| Satu kedatangan satu undangan | Putaran 09.00 digagalkan saat menyimpan → langkah Gagal, checkpoint tetap 08.00. Putaran 10.00 membaca sejak 08.00 dan membentuk undangan kunjungan 08.30 (bila checkpoint maju, 08.30 terlewat). Dua putaran 10.05 dan dua pemanggilan ulang jendela yang sama → tetap satu. Sisipan langsung baris kedua untuk kunjungan yang sama ditolak index unik | ✅ |

Uji tambahan:

- **Email terkirim.** Undangan jadwal 11.00: putaran 10.30 tidak mengirim, 11.05 mengirim satu email ke alamat pasien, 11.10 tidak mengirim lagi. Isi memuat nama unit dan tautan `https://rs.test/survei/{token 43 karakter}`, tanpa nama pasien dan No. RM. `TokenHash` = SHA-256 token di email, berbeda dari hash saat dibentuk; `RowVersion` berganti; token tidak ada di log. Satu `CrmEmailAttempt` `Sent` untuk undangan itu.
- **Jendela kirim.** Jadwal 19.55, putaran 20.10 → tidak dikirim dan tanpa percobaan; putaran Selasa 08.00 → terkirim.
- **Coba ulang.** Server menolak: pasien beremail 3 percobaan `SendFailed`, pasien tanpa email 3 percobaan `NoAddress`, keduanya tetap Menunggu; putaran keempat dan kelima tanpa percobaan; server menerima tepat 3 perintah `DATA`.
- **Email dimatikan dan alamat halaman kosong.** Alamat halaman berisi spasi → tidak ada percobaan, ringkasan "alamat halaman survei belum diatur". `Email:Smtp:Enabled = false` → satu percobaan `EmailDisabled`, tidak dicoba lagi di dua putaran berikutnya; undangan tetap Menunggu.
- **Batal.** Undangan Terkirim dan Menunggu pasien yang diberi tanda Jangan dihubungi → Dibatalkan, alasan `DoNotContact`; undangan pasien yang kemudian meninggal → Dibatalkan, alasan `Deceased`; undangan Diisi tidak berubah; ringkasan "dibatalkan 3"; yang dibatalkan tidak pernah dikirim.
- **Kedaluwarsa.** Putaran 21 Des 07.55 tidak mengubah apa pun; 08.00 (tepat `ExpiresAt`) → Terkirim dan Menunggu menjadi Kedaluwarsa, Diisi tetap.
- **Bentrok.** Tepat sebelum percobaan kirim disimpan, undangan diisi "lewat tablet" oleh konteks lain → tidak ditimpa (tetap Diisi, `SentAt` kosong), percobaan tidak tersimpan, ringkasan "bentrok 1", langkah tetap berhasil.
- **Tanpa kuesioner Aktif.** Versi RJ dijadikan Digantikan → kunjungan RJ tidak diundang, MCU tetap; ringkasan "tanpa kuesioner aktif 1" dan log peringatan.
- **Registrasi.** Langkah `crm-survey-invitations` terdaftar lewat DI asli, urutan sesudah langkah pengaduan; putaran pertama membuat checkpoint keduanya, putaran kedua keduanya berhasil.

Kontrol negatif. Setiap putaran memasang beberapa mutasi yang ujinya tidak saling bersinggungan; sesudahnya berkas dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru), tanpa sisa mutasi, lalu dibangun ulang.

| Mutasi | Putaran | Uji yang gagal |
| --- | --- | --- |
| M1 IGD lanjut rawat inap tidak dikecualikan | A | `AT-112` (dua undangan IGD) |
| M4 cara pulang tidak disaring | A | `AT-116` (3 undangan) |
| M5 kelayakan kontak diabaikan saat dibentuk | A | `AT-115` (5 undangan) |
| M8 batas 3 percobaan dicabut | A | Coba ulang (10 percobaan) |
| M9 `EmailDisabled` dicoba ulang | A | Email dimatikan (3 percobaan) |
| M10 hash token tidak diganti saat kirim | A | Email terkirim (hash ≠ token di email) |
| M12 kedaluwarsa tidak berjalan | A | Kedaluwarsa |
| M15 bentrok tidak ditangani | A | Bentrok (langkah Gagal `DbUpdateConcurrencyException`) |
| M17 status kunjungan tidak disaring | A | `AT-113` (3 undangan) |
| M2 IGD dinilai sebelum jadwal kirim | B | `AT-112` (IGD transfer diundang 09.05) |
| M7 kirim di luar jendela | B | Jendela kirim |
| M11 pembatalan tidak berjalan | B | Batal |
| M13 jadwal tidak dimundurkan ke 08.00 | B | Kedua uji `AT-129` |
| M14 kirim walau alamat halaman kosong | B | Email dimatikan dan alamat kosong |
| M19 episode Batal ikut dibaca | B | `AT-116` (3 undangan) |
| M6 undangan yang sudah ada tidak dilewati | C | Satu kedatangan satu undangan (`UNIQUE constraint failed: CrmSurveyInvitation.EncounterId`), `AT-129` integrasi |
| M3 IGD tidak dibaca mundur | C | `AT-112` (IGD pulang tidak terbaca 10.05) |

Selama pengerjaan, uji menemukan satu masalah perangkat uji, bukan kode: episode rawat inap tanpa kunjungan tidak terbaca karena relasi `InpEpisode.Encounter` wajib (INNER JOIN). Uji diperbaiki agar setiap episode punya kunjungan rawat inap, seperti dijamin FK di PostgreSQL.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-112` | Terpenuhi | § 5 |
| `AT-113` | Terpenuhi | § 5 |
| `AT-114` | Terpenuhi | § 5 |
| `AT-115` | Terpenuhi | § 5 (bagian undangan; pengingat milik `BE-CRM-131`, penerima kampanye milik `BE-CRM-152`) |
| Rawat inap `Unknown` tidak diundang (bagian `AT-116`) | Terpenuhi | § 5 (tugas `CheckDischargeType` milik `BE-CRM-131`) |
| `AT-129` | Terpenuhi | § 5 |
| Satu kedatangan satu undangan walau scheduler berjalan ulang | Terpenuhi | § 5 |
| Verifikasi: uji integrasi worker dengan jam tetap; SMTP tiruan | Terpenuhi | Runner dan DI asli, jam per putaran; `SmtpEmailSender` asli ke server SMTP tiruan 127.0.0.1 |
| DoD: AT tercantum lulus | Terpenuhi | 16/16 `Be121`, seluruh suite 163/163, 17 mutasi tertangkap |

## 7. Risiko yang tersisa

1. **Belum diuji dengan PostgreSQL dan data devYoga.** Menunggu migration `AddCrmFoundationComplaintSurvey` diterapkan. Pembacaan kunjungan dan episode baru terbukti di SQLite; di PostgreSQL relasi `InpEpisode.Encounter` dijamin FK, sehingga dokter rawat inap terbaca dari kunjungannya.
2. **Email sungguhan belum sampai ke kotak masuk** (`GAP-16`). Uji memakai SMTP tiruan. Uji asap SMTP lingkungan uji perlu otorisasi tersendiri, dan `PublicSurveyBaseUrl` perlu diisi lebih dulu.
3. **Alamat halaman survei publik belum ditetapkan blueprint.** Kunci konfigurasi disediakan kosong; nilainya mengikuti rute `FE-CRM-123`. Halaman yang menerima token adalah `BE-CRM-122`, jadi tautan yang terkirim sebelum `BE-CRM-122` selesai akan mati. Karena itu bawaannya kosong.
4. **Rawat inap `Unknown` yang kemudian dikoreksi.** Episode dibaca sekali menurut `PhysicallyLeftAt`. Bila cara pulang dikoreksi sesudah jendela baca lewat, undangan tidak terbentuk otomatis. Jalurnya ada di keputusan "lanjutkan" tugas "Periksa cara pulang" (`BE-CRM-131`); perlu dipastikan di task itu apakah "lanjutkan" membentuk undangan.
5. **Jenis kedatangan tanpa versi Aktif** dilewati dan tidak dibaca ulang sesudah checkpoint maju. Seeder `BE-CRM-103` menyiapkan versi Aktif untuk keempat jenis, dan `BE-CRM-120` tidak menyediakan cara menonaktifkan tanpa pengganti, jadi keadaan ini hanya terjadi bila data diubah langsung di basis data.
6. **Email bisa terkirim tanpa tercatat** bila undangan berubah di tempat lain tepat di antara kirim dan simpan (uji bentrok): percobaan tidak tersimpan, tetapi email sudah keluar. Tautannya mati karena hash baru ikut batal. Jendelanya sempit (satu pengiriman SMTP).
7. **Pasien yang digabung atau dinonaktifkan sesudah undangan dibentuk** tidak dikirimi email dan tidak dibatalkan; undangannya menunggu sampai kedaluwarsa. State matrix hanya membatalkan untuk Jangan dihubungi, meninggal, dan anonimisasi.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **Konfigurasi baru** `CustomerRelationshipManagement:Survey` (`PublicSurveyBaseUrl`, `MaxEmailsPerRound`). Blueprint belum menyebut alamat tautan maupun batas email per putaran.
2. **Token saat dibentuk.** `TokenHash` wajib dan unik, tetapi token baru diperlukan saat email dikirim. Saat dibentuk, undangan diberi hash dari token acak yang tidak pernah dikirim; setiap percobaan kirim membuat token baru dan menimpa hash-nya. Akibatnya tautan dari percobaan yang gagal tetapi ternyata terkirim ikut mati; ini searah dengan `DSN-CRM-19` (kirim ulang mematikan tautan lama).
3. **Pembacaan IGD** mundur sejauh jeda kirim + 1 hari dari awal jendela baca, agar IGD yang jadwal kirimnya jatuh sesudah beberapa putaran tetap terbaca. `INT-12` hanya menyebut "dinilai sesudah `ScheduledSendAt`".
4. **Kunjungan lanjutan IGD** = kunjungan lain yang tidak dihapus dengan `SourceEncounterId` = IGD itu, apa pun statusnya (termasuk yang kemudian dibatalkan). Dipilih yang aman: lebih baik tidak mengundang daripada mengundang pasien yang mungkin masih dirawat.
5. **Episode rawat inap Batal** tidak dibaca walau `PhysicallyLeftAt` terisi.
6. **Subjek tidak tersedia** (nonaktif, dihapus, digabung) tidak diundang, sama seperti meninggal/Jangan dihubungi/anonimisasi. 26.1 hanya menyebut meninggal dan Jangan dihubungi.
7. **Kirim hanya saat putaran di dalam jendela** 08.00–20.00 WIB, bukan hanya jadwal yang di dalam jendela.
8. **`EmailDisabled` tidak dicoba ulang selamanya** untuk undangan itu (`INT-15`). Bila SMTP dinyalakan kemudian, undangan lama tidak dikirim otomatis; kirim ulang manual milik `BE-CRM-124`.
9. **Alasan batal** memakai `CrmContactBlockReason` (`Deceased`, `DoNotContact`, `Anonymized`) sesuai kamus data.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Build memunculkan peringatan `NU1902`/`NU1903` paket `SixLabors.ImageSharp` 3.1.11 dan `CS1570` di modul lain yang sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | Tidak ada pada scope task ini |
| Risiko tersisa | § 7 |
| Perubahan sampingan | `Be113IncidentEscalationTests.cs` disesuaikan karena langkah scheduler kedua kini terdaftar (lihat § 3.2). Mutasi kontrol negatif dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru) dan dibangun ulang |
| Interupsi | Yoga menegur build yang berebut dengan sesi lain: `dotnet test` sesi lain mulai 12 detik sebelum build putaran B saya, di sela pemeriksaan antrean. Build dan compiler saya dihentikan (proses sesi lain tidak disentuh), mutasi putaran B segera dipulihkan, lalu putaran B, C, build akhir, dan suite penuh diantrekan ulang dengan pemeriksaan yang memulai build langsung sesudah pemeriksaan bersih terakhir. Di putaran C, build sesi lain sempat mengompilasi proyek utama saat mutasi C terpasang (DLL 15.00.37); hasil uji putaran C tetap sah untuk mutasi itu, dan build akhir mengompilasi ulang source yang sudah pulih (DLL 15.22.08) sebelum suite penuh |
| Status Git | Berkas task ini: `??` `Survey/Options/`, `Survey/Workers/`, `Survey/Services/CrmArrivalReader.cs`, `CrmSurveySchedule.cs`, `CrmSurveyInvitationService.cs`, laporan ini; ` M` `CustomerRelationshipManagementServiceCollectionExtensions.cs`, `appsettings.json`, `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md`. `??` `Tests/QuilvianSystemBackend.CrmTests/Be121SurveyInvitationTests.cs` dan `Be113IncidentEscalationTests.cs` (folder uji CRM tidak diabaikan `.gitignore`). Berkas `BE-CRM-112`/`113`/`120` yang belum di-commit tetap ada. Tidak ada stage, commit, push, migration, atau eksekusi database |
| Langkah berikutnya | `BE-CRM-122` (halaman survei publik bertoken, memakai `HashToken`); setelah itu isi `PublicSurveyBaseUrl` dengan rute `FE-CRM-123`. Uji dengan PostgreSQL dan data devYoga setelah migration `BE-CRM-101` diterapkan |
