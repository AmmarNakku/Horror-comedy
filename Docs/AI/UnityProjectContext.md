# Ketahuan! — Tutup Toko

Unity 6000.3.14f1 · Universal Render Pipeline 17.3 · Input System 1.19 · uGUI · Windows x64. Proyek ini memakai Unity Pipeline 1.1 untuk berkomunikasi dengan editor. Skrip game ada di Assembly-CSharp.

Buka `Assets/TutupToko/Scenes/TutupToko.unity`. Scene ini berada di urutan pertama Build Settings. Semua objek, pencahayaan, dan UI sudah tersimpan di scene. Aset pendukung ada di `Assets/TutupToko`.

## Panduan edit

| Hierarchy | Pengaturan |
| --- | --- |
| Shift malam | Referensi antarobjek, petunjuk suara, durasi tunggu bel dan jarak turun pintu. |
| Penjaga / Mata | CharacterController, kecepatan, sensitivitas, jarak interaksi dan FOV. Arahkan titik tengah ke collider milik Benda. |
| Toko Senja, Kasir, Rak dan stok, Gudang, Teras dan jalan | Tata ruang, objek interaktif dan titik penempatan kunci. Edit prefab Rak dua sisi untuk mengubah seluruh rak sekaligus. |
| Si Tudung | Prefab Si Tudung menggunakan varian keempat Little Ghost Lowpoly (FREE) dari SR Studios Kerala. Boneka.cs menghitung rute, gerak melayang dan pandangan. Jelajah.cs mengatur perilaku bebas, reaksi pada benda serta pilihan persembunyian. Titik benda melayang membawa kunci dan kaleng. |
| Rute Si Tudung | Tujuan adegan dari bel menuju gudang. Boneka berjalan mengikuti jalur NavMesh antartujuan. Atur posisi Balik rak dan Intip agar Si Tudung tersembunyi dari kamera awal. |
| Navigasi Si Tudung | NavMeshSurface menggunakan aset Jalur toko dan sembilan titik persembunyian. Tempat sembunyi dipilih menurut jarak, jalur yang bisa dilalui serta garis pandang kamera. Setelah menggeser penghalang besar, perbarui NavMesh dan uji ulang titik tujuan. Bake awal menggunakan radius 0,243 m, tinggi 1,82 m, voxel 0,058 m dan collider statis. |
| Barang fisik | Delapan barang dengan Rigidbody dan BoxCollider. Setiap barang bisa diedit melalui prefab. Meja piket dan meja obral terpisah dari barang yang dapat dibawa. |
| Penjaga / Mata | Tangan.cs pada Penjaga mengatur senter, posisi tangan, kamera instan dan interaksi barang. CahayaDebu.shader mengatur berkas senter dan lampu meja. |
| Suasana | Suasana.cs mengatur starter neon, guntur, kipas, detik jam, adegan gudang, dan penutup. Dua lampu lorong ikut padam saat sakelar gudang ditekan. |
| Pernak-pernik | Jam, kalender, kipas, kresek, kabel dan tiga kamera CCTV. Kamera yang aktif ditentukan oleh Pekerjaan.cs. |
| Pekerjaan shift | Susunan jalur dari balik rak ke tiap tugas, minuman, sampah, sapu, monitor, pintu kulkas dan tatakan kuning. Urutan tugas diacak tiap ronde. |
| Antarmuka / Dalam permainan | StatusShift menampilkan agenda enam langkah, bidikan, interaksi, komentar dan arah suara. Warna kemajuan dan bunyi tugas selesai dapat diganti di Inspector. |
| Antarmuka / Jeda / Komposisi | Pilihan, pengaturan dan struk progres. Pekerjaan mengisi struk sesuai urutan tugas di ronde aktif. |
| Antarmuka / Menu utama dan ending | Judul, pilihan dan panduan. Panggung menu menyimpan kamera, pose dan lampu untuk tiap ending. |
| Sutradara horor komedi | Titik suara, sumber audio 3D dan kaleng lepas. Jeda Min dan Jeda Max mengatur detik antaradegan suasana, Tatapan mengatur durasi tatapan saat Si Tudung bebas bergerak. Interaksi cerita mengambil prioritas. |
| Penjaga | Penjaga mengatur gerak kamera dan klip langkah berdasarkan posisi Z. Tangan menggerakkan senter, tangan kanan dan barang mengikuti langkah serta gerakan mouse. |

Arah visual memakai hijau pudar pada rak dan dinding, kuning hangat pada benda penting, serta merah pada petunjuk arah dan lampu darurat. Kesan seram berasal dari desir kain dan pandangan yang terhalang. Komedi muncul ketika Si Tudung berhenti lalu memiringkan kepala.

## Uji ulang di Play Mode

Gunakan F untuk senter saat berjalan. Dekati meja piket di sisi pintu depan. Tekan E untuk mengambil benda, arahkan ke permukaan datar lalu tekan E untuk menaruhnya. G melepas benda ke depan. Klik kiri menyalakan radio, memotret atau memakai dus sebagai tempat sembunyi. Klik lagi untuk keluar dari dus. Foto muncul sementara di HUD. Si Tudung dapat menyelidiki benda yang dilepas saat ia bebas bergerak. Ketika menjalankan adegan khusus, ia mendahulukan tujuan adegan.

1. Tekan E, baca catatan di meja kasir, berjalan ke baki STOK dan tekan E sekali per kaleng. Ketiga baki berisi 3, 4, dan 5 kaleng.
2. Selesaikan tugas sesuai petunjuk. Kumpulkan tiga kaleng di dekat gudang dan kembalikan ke kulkas. Ambil sapu dekat pintu depan lalu tahan E pada tumpukan kertas. Periksa monitor di ujung meja kasir, ganti kamera dengan A/D dan perhatikan Si Tudung hingga kamera kembali otomatis. Esc menutup CCTV.
3. Setelah Si Tudung membawa kunci, bunyikan bel dari depan meja lalu hadap pintu keluar. Menoleh saat langkah mendekat membuat Si Tudung kabur. Ulangi dan tunggu benturan kunci. Ambil kunci dari meja untuk ending Kasir Baru.
4. Ikuti Si Tudung ke gudang dan ambil kunci di lantai untuk ending Ketinggalan. Tekan E pada tatakan kuning dekat bel untuk menyisihkan minuman jika menginginkan ending Teman Shift. Pilihan ini berlaku untuk kedua cara mendapatkan kunci.
5. Tekan sakelar di dinding belakang gudang, kembali ke teras, hadap bagian bawah rolling door lalu tekan E. Bidik gembok dan tekan E. Setelah adegan akhir, tekan R untuk mengulang.
6. Esc membuka jeda. Gunakan W/S atau panah, lalu E atau Enter untuk memilih. R dan Q membuka konfirmasi ulang atau keluar saat jeda. Pengaturan tersedia dari jeda dan menu utama. Ubah volume, sensitivitas, teks suara, kedipan dan gerak kamera dengan A/D, panah atau klik. Esc kembali. PlayerPrefs menyimpan preferensi lokal dengan awalan Ketahuan.v1.

Tes otomatis selama pengembangan menggunakan input keyboard virtual dan pemindahan kamera di Play Mode. Durasi 9–15 menit merupakan sasaran desain yang perlu diukur bersama pemain baru.
