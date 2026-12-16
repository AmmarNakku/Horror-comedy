# Ketahuan! — Tutup Toko

## Isian halaman itch.io

| Kolom | Isian |
| --- | --- |
| Title | Ketahuan! — Tutup Toko |
| Project URL | ketahuan-tutup-toko |
| Short description | Horor komedi orang pertama. Selesaikan shift malam di Toko Senja, cari kunci, dan gembok toko. Si Tudung belum pulang. |
| Classification | Games |
| Kind of project | HTML Game |
| Release status | Prototype untuk rilis awal |
| Genre | Adventure |
| Tags | Horror, Comedy, First-Person, 3D, Singleplayer, Short, Atmospheric, Multiple Endings |
| Input | Keyboard dan mouse |
| Bahasa | Indonesia |
| Platform file | WebGL untuk browser desktop, Windows x64 sebagai unduhan |
| Harga usulan | Gratis. Aktifkan donasi opsional jika memang ingin menerima donasi. |
| Visibility | Draft saat merapikan halaman dan mengecek unduhan. Public saat siap rilis. |

## Deskripsi siap tempel

**Toko Senja sudah mau tutup. Si Tudung belum pulang.**

Kamu jaga shift malam di sebuah toko kelontong. Hitung stok, rapikan kulkas, sapu lantai, dan cek CCTV. Semuanya mestinya beres sebelum pulang. Lalu kunci toko hilang, bel kasir berbunyi, dan hantu bertopi merah mulai ikut campur.

Cari kuncinya dan gembok toko dari luar. Kalau sempat, sisihkan satu minuman buat Si Tudung.

- Horor komedi orang pertama di toko kelontong Indonesia.
- Urutan tugas berganti setiap shift.
- Mainkan radio, potret dengan kamera instan, atau sembunyi di balik dus.
- Tiga ending. Cara kamu menghadapi Si Tudung bisa mengubah akhir shift.

**Browser desktop dan Windows 64-bit · Single-player · Bahasa Indonesia**

**Catatan konten**  
Suasana gelap, suara mendadak, dan kedipan lampu. Kedipan lampu dan gerakan kamera bisa dimatikan di Pengaturan. Teks arah suara juga tersedia.

## Cara bermain di browser

Klik **Run game** di halaman itch.io, tunggu loading, lalu klik di area game untuk mengaktifkan keyboard dan mouse. Gunakan browser desktop. Jika Esc pertama melepas tangkapan mouse, tekan Esc lagi untuk membuka jeda.

## Instruksi unduh Windows

1. Unduh ZIP Windows dan ekstrak semua isinya ke satu folder.
2. Buka `Ketahuan.exe` dari folder hasil ekstrak.
3. Di menu utama, pilih **Cara bermain** untuk melihat kontrol lengkap.

| Kontrol | Fungsi |
| --- | --- |
| W / A / S / D dan mouse | Jalan dan lihat sekitar |
| E | Interaksi, ambil, atau taruh barang |
| Tahan E | Menyapu |
| Klik kiri | Pakai barang yang dipegang |
| G | Lepas barang |
| F | Nyalakan atau matikan senter |
| A / D saat melihat CCTV | Ganti kamera |
| Esc | Jeda atau keluar dari CCTV |

Kalau menemukan bug, tulis di komentar halaman dan sebutkan bagian shift yang sedang kamu mainkan.

## Visual halaman

- **Cover.** Versi siap pakai berukuran **1260 × 1000 px**. Si Tudung dan papan merah Toko Senja diambil dari render Unity. Berkas ada di folder `Rilis Itch.io/Visual`. [Panduan itch.io](https://itch.io/docs/creators/getting-started)
- **Screenshot.** Empat tangkapan Play Mode siap pakai ada di `Rilis Itch.io/Visual/Screenshot`. Urutannya adalah awal shift, Si Tudung di kasir, CCTV, lalu lorong gelap.
- **Banner.** Versi siap pakai berukuran **1800 × 600 px**. Gunakan `02 Banner - Ketahuan.png` dari folder Visual. [Panduan tema itch.io](https://itch.io/docs/creators/design)
- **Trailer opsional.** Sekitar 30–45 detik. Buka dengan tugas kasir, lanjutkan ke CCTV, desir kain, dan satu kejadian lucu, lalu tutup dengan judul.
- **Palet usulan.** Latar `#131F1D`, teks `#F0E2BE`, tautan dan tombol `#EAB458`, aksen merah `#AE3F28`.

## Pengaturan embed WebGL

1. Pada **Kind of project**, pilih **HTML Game**.
2. Upload `Ketahuan-Tutup-Toko-Si-Tudung-WebGL.zip` dan tandai **This file will be played in the browser**.
3. Pilih **Embed in page**, masukkan **960 × 540**, biarkan **Click to play** aktif, dan aktifkan tombol fullscreen itch.io.
4. Upload ZIP Windows secara terpisah sebagai file **Windows** yang dapat diunduh.

Sebelum publikasi, buka pratinjau Draft untuk mengecek loading, fokus mouse, dan suara. [Panduan HTML5 itch.io](https://itch.io/docs/creators/html5)

## Checklist paket rilis

- [x] Build Windows x64 dari scene `Assets/TutupToko/Scenes/TutupToko.unity` sudah berhasil.
- [x] ZIP siap pakai ada di `Rilis Itch.io/Ketahuan-Tutup-Toko-Si-Tudung-Windows-x64.zip`. Isinya runtime Unity, instruksi, kredit model, dan lisensi font.
- [x] ZIP WebGL ada di `Rilis Itch.io/Ketahuan-Tutup-Toko-Si-Tudung-WebGL.zip`. `index.html` berada di root ZIP. Arsip yang diekstrak lolos uji startup, mulai shift, gerakan keyboard, dan tangkapan mouse di iframe Chrome lokal.
- [ ] Pakai nama ZIP dan nama unduhan yang mencantumkan versi rilis, misalnya `Ketahuan-Tutup-Toko-Windows-x64-v0.1.0.zip` dan **Windows 64-bit · v0.1.0**.
- [ ] Ekstrak ZIP ke folder baru, jalankan exe, lalu cek Mulai Shift, Pengaturan, gameplay, dan Keluar. Tambahkan spesifikasi minimum kalau sudah diuji pada perangkat sasaran.
- [ ] Isi nama developer atau studio yang akan tampil, kontak dukungan, serta kredit dan file lisensi yang wajib disertakan bersama aset dan font. Kredit model Si Tudung adalah Little Ghost Lowpoly (FREE) oleh SR Studios Kerala. Cocokkan judul produk Unity dengan branding halaman.
- [ ] Isi **Generative AI disclosure** sesuai materi yang disertakan. Proyek ini menggunakan bantuan AI untuk kode. Jika gambar AI ikut dipakai di halaman atau build, ungkapkan juga penggunaan tersebut sesuai kategori yang berlaku. [Panduan kualitas itch.io](https://itch.io/docs/creators/quality-guidelines#ai-disclosure)
- [ ] Tambahkan ZIP sebagai file **Windows**, cover, dan screenshot. Cek pratinjau Draft di desktop dan ponsel, lalu ubah visibilitas ke Public saat siap. [Panduan visibilitas itch.io](https://itch.io/docs/creators/access-control)
