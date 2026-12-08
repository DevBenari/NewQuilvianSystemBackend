# Laporan Live Testing — Ajukan Cuti Baru

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/self-services/human-resource/leave?form=baru`  
> Keputusan menu: **TIDAK SIAP OPERASIONAL (P1 data)**

## Ringkasan

Endpoint nyata mengembalikan 0 pilihan saldo/jenis cuti sehingga pegawai tidak dapat menyelesaikan pengajuan. Kontrak payload lulus hanya setelah data saldo disuntik melalui mock browser; tidak ada POST nyata.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M09-LeaveRequest.png` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | PASS/TERBATAS | F17 PASS untuk form kosong; P1 payload mock PASS. |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Ajukan Cuti Baru")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| GET | `/v1/self-services/human-resource/leave/requests/balances/options` | Membaca data Ajukan Cuti Baru milik pengguna | Cookie/JWT akun pegawai | HTTP 200 |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M09-LeaveRequest.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **TIDAK SIAP OPERASIONAL (P1 data)** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 7 Desember 2026 — penyebab 0 pilihan cuti

Penelusuran `LeaveRequestService.GetBalanceOptionsAsync` dan pembacaan baca-saja DB `QuilvianNewDevHamzah` memastikan ini **bukan defect source**: pilihan berasal dari `WfpLeaveBalance` milik pegawai ditambah jenis cuti tanpa potong saldo yang punya kebijakan. Di DB dev saat ini:

| Data | Isi |
|---|---|
| `MstLeaveType` | 1 baris placeholder `LEG_DEFAULT` "Legacy Leave Default" |
| `MstLeavePolicy` | 0 baris |
| `WfpLeaveBalance` | 0 baris untuk **seluruh** pegawai |

Akibatnya tidak ada pegawai mana pun yang dapat mengajukan cuti. Langkah Bagian SDM (keputusan `K-03`, tidak boleh dikarang agent): isi jenis cuti (mis. Cuti Tahunan, Sakit, Melahirkan), kebijakan + periode hak 2026, lalu jalankan alokasi/akrual saldo resmi; setelah itu ulangi submit nyata → riwayat → batal. Status menu tetap **TIDAK SIAP OPERASIONAL (P1 data)**. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 10.

## Pembaruan 7 Desember 2026 — putaran 3

Penyebab 0 pilihan ternyata **dua**: data kosong *dan* fitur yang hilang — aplikasi tidak pernah punya cara membuat periode hak cuti dan saldo awal. Fitur *Buka Periode Hak Cuti* (`POST .../leave/entitlement-periods/open`) dibuat, 8 jenis cuti standar UU diisi, dan periode 2026 dibuka. Uji ulang akun Novi: dropdown Jenis Cuti berisi 8 pilihan, Cuti Tahunan saldo 12 hari (PASS). Kalkulasi hari untuk 14–15 Des masih ditolak "Jadwal tanggal … belum dapat diselesaikan" karena Novi belum punya roster dinas Desember — prasyarat operasional berikutnya. Status menu: **LULUS TERBATAS (menunggu roster)**. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 11.

## Pembaruan 8 Desember 2026 — putaran 4

Jadwal default non-shift (Senin–Jumat 08.00–17.00) diterbitkan lewat roster. Akun Yudha Hermawan (Human Resource): kalkulasi Cuti Tahunan 14–18 Des = 5 hari dan 18–21 Des = 2 hari (Sabtu–Minggu dikecualikan), tanpa galat (PASS). Status menu: **LULUS TERBATAS** — siap untuk pegawai non-shift; pegawai shift (mis. Novi) menunggu roster dari Kepala Ruangan; hari libur nasional belum diisi di Kalender Kerja. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 12.
