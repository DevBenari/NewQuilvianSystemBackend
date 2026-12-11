# Laporan Live Testing — Cuti Saya

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/self-services/human-resource/leave`  
> Keputusan menu: **GAGAL P1**

## Ringkasan

Sesudah membuka Ajukan Cuti Baru, klik Cuti Saya dari panel kanan tetap mempertahankan ?form=baru dan judul Ajukan Cuti. Pengguna tidak kembali ke ringkasan Cuti Saya.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M10-Leave.png` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | FAIL | CUTI-REG-01 FAIL — bukti khusus 04-regresi-cuti-novi/CUTI-REG-01.png. |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Cuti Saya")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| GET | `/v1/self-services/human-resource/leave/balances/summary` | Membaca saldo cuti milik pengguna (`MyLeaveBalance:Read`) | Cookie/JWT akun pegawai | HTTP 200 |
| GET | `/v1/self-services/human-resource/leave/requests` | Membaca riwayat permohonan cuti milik pengguna (`MyLeaveRequest:Read`) | Cookie/JWT akun pegawai | HTTP 200 |

> Koreksi 7 Desember 2026: versi awal tabel ini mencantumkan `attendance/capture-status`. Endpoint itu dipanggil badge presensi pada panel profil di setiap halaman, bukan oleh layar Cuti Saya; endpoint layar yang benar adalah dua baris di atas (`employee-self-service.js` `getLeaveSummary` / `getLeaveRequests`).

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M10-Leave.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **GAGAL P1** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 7 Desember 2026 — regresi CUTI-REG-01

Defect navigasi (ESS-P1-001) diperbaiki pada frontend commit `c774051c1` (`resolveProfileMenuNavigation`: menu tanpa query di pathname yang sama memakai `router.replace`). Uji ulang dengan akun Novi pada dev server `:3000`:

| Kasus | Hasil | Bukti |
|---|---|---|
| CUTI-REG-01 (skrip asli, `slowMo` 450 ms) ×2 | PASS — URL `/self-services/human-resource/leave`, judul **Cuti Saya**, saldo 0 hari tampil | `test-with-agy/screenshots/ess-1207/01-regresi-cuti-ulang/` |
| Diagnosis riwayat URL | PASS — `replaceState /self-services/human-resource/leave` | `ess-1207-diag-cuti.mjs` |
| Klik secepat mungkin setelah membuka `?form=baru` (6 percobaan, sebagian sebelum halaman selesai dimuat) | 6/6 PASS | `ess-1207-diag-cuti-race.mjs` |

Keputusan menu diperbarui menjadi **LULUS TERBATAS**: navigasi lulus; transaksi cuti tetap menunggu data jenis/kebijakan/saldo cuti (lihat laporan Ajukan Cuti Baru). Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 10.

