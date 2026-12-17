# Ommerdd DM Solver

Aplikasi desktop Windows (VB.NET / WinForms) untuk membantu perhitungan **Dosis Maksimum (DM)** dan perhitungan dasar ilmu resep / farmasetika.

## Tujuan

Ditujukan untuk **pendidikan ilmu resep SMK Farmasi** dan **farmasetika dasar S1 Farmasi**.

## Showcase Aplikasi

### Perhitungan Dosis Maksimum (DM)
![Ommerdd DM Solver](showcase.png)

### Farmakokinetik & Biofarmasi (Dosis Berulang IV Bolus Steady State)
![Farmakokinetik dan Biofarmasi](showcase_farmakokinetik.png)

### Regresi Semilog (Grafik)
![Regresi Semilog](showcase_semilog.png)

## Fitur Utama

- **Latihan Soal**: resep acak, isian jawaban, penilaian, dan pembahasan.
- **Perhitungan Dosis Maksimum (DM)**:
  - Mendukung sediaan *Puyer/Kapsul/Tablet*, *Sirup/Potio*, *Emulsi*, dan *Suspensi* (dengan dukungan *d.t.d.* dan DM gabungan).
  - Rumus dosis anak/dewasa: Otomatis berdasarkan usia, *Young*, *Dilling*, *Fried*, *Clark* (berat badan), dan Dewasa.
  - Database DM obat dari Farmakope Indonesia edisi III (`dm_fi3.csv`).
- **Perhitungan Sediaan, Farmasetika & Farmakokinetik**:
  - Perhitungan Berat Jenis (BJ) sirup dan volume sendok (`cth`, `cp`, `C`).
  - Perhitungan emulgator / pensuspensi (PGA, PGS, Tragakan, CMC-Na) serta air korpus.
  - Kalkulator **Saturasi & Effervescent**, **Isotonis & HLB**, **Elektrolit (mEq)**, dan **Kloramfenikol**.
  - **Farmakokinetik / Biofarmasi (1 kompartemen)**: IV bolus, 2 titik kadar, AUC trapesium, bioavailabilitas absolut ($F$), oral ($t_{\max}, C_{\max}$), infus ($C_{ss}$), dosis berulang *steady state* ($R, C_{\max,ss}, C_{\min,ss}, C_{av,ss}$), dan ionisasi asam/basa lemah.
  - **Regresi Semilog (Grafik)**: konversi $\log C$, regresi linear ($a, b, r^2$), serta parameter $k$, $t_{1/2}$, $C_0$, $V_d$, dan $Cl$ beserta plot skala semi-logaritmik.
- **Laporan**: Menyimpan hasil perhitungan ke dalam laporan teks.

## Cara Menjalankan & Build

- Jalankan langsung `OmmerddDMSolver.exe` (membutuhkan .NET Framework 4.x di Windows dan file `dm_fi3.csv` berada pada folder yang sama).
- Untuk mengompilasi ulang dari sumber (`OmmerddDMSolver.vb`), jalankan `build.bat` yang menggunakan `vbc.exe` dari .NET Framework 4.0.

## Atribusi & Ucapan Terima Kasih

- **Ditulis kembali oleh**: Tri Setyo Pamungkas
- **Versi asli (VB6)**: Lucky Andriansyah

Terima kasih kepada:
- **Allah SWT**
- **Maulana Faisal**
- **Muhammad Subqi**
- **Bapak Antonius Padua Ratu**
- **Semua civitas SMK Farmasi Galenium angkatan 2013**

## Lisensi

Proyek ini dilisensikan di bawah [MIT License](LICENSE).
