Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports System.Collections.Generic

Public Class FormDM
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Private grid As New TableLayoutPanel()
    Private bar As New FlowLayoutPanel()
    Private cTulis As ComboBox
    Private bBJ, bPGA As Button
    Private menuLain As New ContextMenuStrip()
    Private cbBentuk, cbObat, cbSendok, cbSatuan, cbRumus As ComboBox
    Private cbBahan As ComboBox
    Private tMinyak, tPlus, tFaktor, tAir As TextBox
    Private tSir, tDm1, tDmH, tJml, tNo, tKali, tPakai, tIsi, tBJ, tThn, tBln, tBB As TextBox
    Private tOut As RichTextBox
    Private chkDtd As New CheckBox()
    Private data As New Dictionary(Of String, String())
    Private gab1, gabH, p1, pH As Double
    Private nGab As Integer
    Private siap As Boolean
    Private WithEvents tmr As New Timer()
    Private laporan As String = ""
    Private antre() As String
    Private idx As Integer

    Public Sub New()
        Text = "Ommerdd DM Solver"
        ClientSize = New Size(1180, 720)
        MinimumSize = New Size(1000, 640)
        StartPosition = FormStartPosition.CenterScreen
        Font = New Font("Segoe UI", 9.5F)
        grid.Dock = DockStyle.Left : grid.Width = 400 : grid.ColumnCount = 2
        grid.AutoScroll = True : grid.Padding = New Padding(8)

        cbBentuk = Pilih("Bentuk sediaan", "Puyer/Kapsul/Tablet", "Sirup/Potio", "Emulsi", "Suspensi")
        cbObat = Pilih("Nama obat")
        cbObat.DropDownStyle = ComboBoxStyle.DropDown
        grid.SetColumnSpan(cbObat, 2)
        cbObat.Width = 360 : cbObat.DropDownWidth = 360
        tDm1 = Isian("DM 1x dewasa (mg)")
        tDmH = Isian("DM 1 hari dewasa (mg)")
        tJml = Isian("Jumlah obat di R/ (mg)")
        cTulis = Pilih("Ditulis di R/ sebagai", "mg per botol", "mg/cth (5 ml)", "mg/cp (8 ml)", "mg/C (15 ml)")
        tNo = Isian("Numero (No.)")
        chkDtd.Text = "Ada d.t.d" : Baris("", chkDtd)
        tKali = Isian("Signa: kali sehari")
        tPakai = Isian("Sekali minum (bungkus/sendok)")
        tIsi = Isian("Sirup: isi per botol")
        cbSatuan = Pilih("Satuan isi", "ml", "gram")
        tSir = Isian("Sirup simpleks di R/ (g)")
        tBJ = Isian("BJ manual (jika sirup kosong)")
        cbSendok = Pilih("Sendok yang diminum", "cth = 5 ml", "cp = 8 ml", "C = 15 ml")
        cbBahan = Pilih("Emulgator/pensuspensi", "PGA - minyak lemak", "PGA - oleum ricini", "PGA - minyak atsiri", "PGA - lemak padat", "PGA - parafin liquid", "PGA - balsam", "PGS - obat keras", "PGS - obat tidak keras", "Tragakan", "CMC-Na")
        cbBahan.DropDownWidth = 230
        tMinyak = Isian("Emulsi: berat minyak (g)")
        tPlus = Isian("Emulsi: atsiri/padat tambahan (g)")
        tFaktor = Isian("PGA x minyak / % pensuspensi")
        tAir = Isian("Air korpus (x berat)")
        AddHandler cbBahan.SelectedIndexChanged, AddressOf PilihBahan
        PilihBahan(Nothing, Nothing)
        tThn = Isian("Usia: tahun")
        tBln = Isian("Usia: bulan")
        tBB = Isian("Berat badan (kg)")
        cbRumus = Pilih("Rumus", "Otomatis (usia)", "Young", "Dilling", "Fried", "Clark (BB)", "Dewasa")
        bBJ = Tombol("HITUNG BJ saja", AddressOf HitungBJ)
        bPGA = Tombol("HITUNG PGA/PGS saja", AddressOf HitungKorpus)
        TombolMenu("Latihan Soal", AddressOf BukaLatihan)
        menuLain.Items.Add("Saturasi && Effervescent", Nothing, AddressOf BukaSaturasi)
        menuLain.Items.Add("Isotonis && HLB", Nothing, AddressOf BukaIsoHlb)
        menuLain.Items.Add("Elektrolit (mEq)", Nothing, AddressOf BukaMeq)
        menuLain.Items.Add("Farmakokinetik / Biofarmasi", Nothing, AddressOf BukaPK)
        menuLain.Items.Add("Regresi semilog (grafik)", Nothing, AddressOf BukaSemilog)
        menuLain.Items.Add("Kloramfenikol", Nothing, AddressOf BukaKloram)
        TombolMenu("Solver lain...", Sub(x As Object, y As EventArgs) menuLain.Show(DirectCast(x, Control), 0, DirectCast(x, Control).Height))
        Tombol("Tambah ke DM gabungan", AddressOf Gabung)
        Tombol("Reset gabungan", AddressOf ResetGab)
        TombolMenu("Simpan laporan", AddressOf Simpan)
        tPakai.Text = "1" : tBJ.Text = "1" : tBln.Text = "0"

        tOut = New RichTextBox()
        tOut.ReadOnly = True : tOut.ScrollBars = RichTextBoxScrollBars.Both
        tOut.WordWrap = False : tOut.Dock = DockStyle.Fill
        tOut.Font = New Font("Consolas", 12.0F)
        tOut.BackColor = Tema.Papan : tOut.ForeColor = Color.FromArgb(236, 253, 245)
        tmr.Interval = 250
        AddHandler tOut.DoubleClick, AddressOf Selesai
        tOut.BorderStyle = BorderStyle.None
        Dim papan As New Panel()
        papan.Dock = DockStyle.Fill : papan.Padding = New Padding(18)
        papan.BackColor = Tema.Papan
        papan.Controls.Add(tOut)
        grid.BackColor = Color.White
        bar.Dock = DockStyle.Top : bar.AutoSize = True : bar.Padding = New Padding(10, 6, 10, 6)
        bar.BackColor = Color.White
        Dim kepala As New HeaderEmo()
        Controls.Add(papan)
        Dim kiri As New Panel()
        kiri.Dock = DockStyle.Left : kiri.Width = 400 : kiri.BackColor = Color.White
        Dim bHitung As New Button()
        bHitung.Text = "HITUNG" : bHitung.Dock = DockStyle.Bottom : bHitung.Height = 48
        AddHandler bHitung.Click, AddressOf Hitung
        AcceptButton = bHitung
        grid.Dock = DockStyle.Fill
        kiri.Controls.Add(grid)
        kiri.Controls.Add(bHitung)
        Controls.Add(kiri)
        Controls.Add(bar)
        Controls.Add(kepala)
        tOut.Text = "Halo! Isi data resep di kiri, lalu klik HITUNG."

        MuatData()
        AddHandler cbObat.SelectedIndexChanged, AddressOf PilihObat
        AddHandler cbBentuk.SelectedIndexChanged, AddressOf GantiBentuk
        AddHandler cTulis.SelectedIndexChanged, AddressOf Atur
        AddHandler cbSatuan.SelectedIndexChanged, AddressOf Atur
        AddHandler cbRumus.SelectedIndexChanged, AddressOf Atur
        GantiBentuk(Nothing, Nothing)
    End Sub

    Private Sub Baris(label As String, c As Control)
        Dim l As New Label()
        l.Text = label : l.AutoSize = True : l.Margin = New Padding(3, 7, 3, 3)
        c.Width = 170 : c.Tag = l
        grid.Controls.Add(l) : grid.Controls.Add(c)
    End Sub
    Private Function Isian(label As String) As TextBox
        Dim t As New TextBox()
        Baris(label, t)
        Return t
    End Function
    Private Function Pilih(label As String, ParamArray isi() As String) As ComboBox
        Dim c As New ComboBox()
        c.DropDownStyle = ComboBoxStyle.DropDownList
        For Each s As String In isi
            c.Items.Add(s)
        Next
        If c.Items.Count > 0 Then c.SelectedIndex = 0
        Baris(label, c)
        Return c
    End Function
    Private Function Tombol(teks As String, aksi As EventHandler) As Button
        Dim b As New Button()
        b.Text = teks : b.Width = 340 : b.Height = 30
        AddHandler b.Click, aksi
        grid.Controls.Add(b)
        grid.SetColumnSpan(b, 2)
        Return b
    End Function

    Private Sub TombolMenu(teks As String, aksi As EventHandler)
        Dim b As New Button()
        b.Text = teks : b.AutoSize = True : b.Height = 36 : b.Padding = New Padding(10, 3, 10, 3)
        AddHandler b.Click, aksi
        bar.Controls.Add(b)
    End Sub

    Private Sub MuatData()
        Dim f As String = Path.Combine(Application.StartupPath, "dm_fi3.csv")
        If Not File.Exists(f) Then Return
        For Each brs As String In File.ReadAllLines(f)
            Dim k() As String = brs.Split(";"c)
            If k.Length >= 4 AndAlso k(0) <> "Nama" Then
                Dim nama As String = k(0) & " (" & k(1) & ")"
                data(nama) = k
                cbObat.Items.Add(nama)
            End If
        Next
    End Sub
    Private Sub PilihObat(s As Object, e As EventArgs)
        If data.ContainsKey(cbObat.Text) Then
            tDm1.Text = data(cbObat.Text)(2)
            tDmH.Text = data(cbObat.Text)(3)
        End If
    End Sub
    Private Sub GantiBentuk(s As Object, e As EventArgs)
        If cbBentuk.SelectedIndex = 2 Then cbBahan.SelectedIndex = 0
        If cbBentuk.SelectedIndex = 3 Then cbBahan.SelectedIndex = 6
        Atur(Nothing, Nothing)
    End Sub

    Private Sub Tampilkan(ada As Boolean, ParamArray daftar() As Control)
        For Each c As Control In daftar
            c.Visible = ada
            If TypeOf c.Tag Is Label Then DirectCast(c.Tag, Label).Visible = ada
        Next
    End Sub

    Private Sub Atur(s As Object, e As EventArgs)
        Dim cair As Boolean = (cbBentuk.SelectedIndex >= 1)
        Dim emulsi As Boolean = (cbBentuk.SelectedIndex = 2)
        Dim susp As Boolean = (cbBentuk.SelectedIndex = 3)
        Dim botol As Boolean = cair AndAlso cTulis.SelectedIndex = 0
        Dim gram As Boolean = botol AndAlso cbSatuan.Text = "gram"
        grid.SuspendLayout()
        Tampilkan(cair, cTulis, cbSendok)
        Tampilkan(Not cair OrElse botol, tNo, chkDtd)
        Tampilkan(botol OrElse susp, tIsi)
        Tampilkan(botol, cbSatuan)
        Tampilkan(gram, tSir, tBJ, bBJ)
        Tampilkan(emulsi OrElse susp, cbBahan, tFaktor, tAir, bPGA)
        Tampilkan(emulsi, tMinyak, tPlus)
        Tampilkan(cbRumus.Text.StartsWith("Clark"), tBB)
        grid.ResumeLayout()
    End Sub

    Private Function Angka(t As TextBox, nama As String, bolehKosong As Boolean) As Double
        Dim s As String = t.Text.Trim().Replace(",", ".")
        If s = "" AndAlso bolehKosong Then Return 0
        Dim v As Double
        If Not Double.TryParse(s, Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) Then
            Throw New ApplicationException(nama & " harus berupa angka.")
        End If
        If v <= 0 AndAlso Not bolehKosong Then Throw New ApplicationException(nama & " harus lebih dari 0.")
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.####")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        siap = False
        Try
            Dim sirup As Boolean = (cbBentuk.SelectedIndex >= 1)
            Dim dm1 As Double = Angka(tDm1, "DM 1x", True)
            Dim dmH As Double = Angka(tDmH, "DM 1 hari", True)
            If dm1 = 0 AndAlso dmH = 0 Then Throw New ApplicationException("Isi minimal salah satu DM.")
            Dim jml As Double = Angka(tJml, "Jumlah obat", False)
            Dim perTakar As Boolean = sirup AndAlso cTulis.SelectedIndex > 0
            Dim nomor As Double = 1
            If Not perTakar Then nomor = Angka(tNo, "Numero", False)
            Dim kali As Double = Angka(tKali, "Kali sehari", False)
            Dim thn As Double = Angka(tThn, "Usia tahun", True)
            Dim bln As Double = Angka(tBln, "Usia bulan", True)
            Dim bb As Double = Angka(tBB, "Berat badan", True)
            Dim totBln As Double = thn * 12 + bln
            Dim umur As Double = totBln / 12

            Dim r As String = cbRumus.Text
            If cbRumus.SelectedIndex = 0 Then
                If totBln <= 0 Then Throw New ApplicationException("Isi usia pasien.")
                If totBln < 12 Then
                    r = "Fried"
                ElseIf umur < 8 Then
                    r = "Young"
                ElseIf umur < 20 Then
                    r = "Dilling"
                Else
                    r = "Dewasa"
                End If
            End If
            Dim faktor As Double = 1
            Dim rumus As String = "Dosis dewasa (tanpa konversi)"
            If r = "Fried" Then
                If totBln <= 0 Then Throw New ApplicationException("Isi usia pasien.")
                faktor = totBln / 150
                rumus = "Fried: (n bulan / 150) x DM = (" & F(totBln) & " / 150) x DM"
            ElseIf r = "Young" Then
                If umur <= 0 Then Throw New ApplicationException("Isi usia pasien.")
                faktor = umur / (umur + 12)
                rumus = "Young: (n / (n+12)) x DM = (" & F(umur) & " / (" & F(umur) & "+12)) x DM"
            ElseIf r = "Dilling" Then
                If umur <= 0 Then Throw New ApplicationException("Isi usia pasien.")
                faktor = umur / 20
                rumus = "Dilling: (n / 20) x DM = (" & F(umur) & " / 20) x DM"
            ElseIf r.StartsWith("Clark") Then
                If bb <= 0 Then Throw New ApplicationException("Isi berat badan.")
                faktor = bb / 70
                rumus = "Clark: (BB / 70) x DM = (" & F(bb) & " / 70) x DM"
            End If
            faktor = Math.Min(faktor, 1)

            Dim o As New StringBuilder()
            o.AppendLine("========== OMMERDD DM SOLVER ==========")
            o.AppendLine("Nama: ....................  Kelas: ........")
            o.AppendLine("Tanggal: " & DateTime.Now.ToString("dd-MM-yyyy"))
            o.AppendLine()
            o.AppendLine("Ayo anak-anak, kita kerjakan pelan-pelan.")
            o.AppendLine()
            o.AppendLine("LANGKAH 1 - DIKETAHUI (baca resepnya)")
            o.AppendLine("   Obat    : " & cbObat.Text)
            If perTakar Then
                o.AppendLine("   Di R/   : " & F(jml) & " " & cTulis.Text)
            Else
                o.AppendLine("   Di R/   : " & F(jml) & " mg, No. " & F(nomor) & If(chkDtd.Checked, ", d.t.d", ", tanpa d.t.d"))
            End If
            o.AppendLine("   Signa   : " & F(kali) & " x sehari")
            o.AppendLine("   Pasien  : " & F(thn) & " th " & F(bln) & " bln, BB " & If(bb > 0, F(bb) & " kg", "-"))
            o.AppendLine("   DM dewasa 1x     : " & If(dm1 > 0, F(dm1) & " mg", "-"))
            o.AppendLine("   DM dewasa sehari : " & If(dmH > 0, F(dmH) & " mg", "-"))
            o.AppendLine("DITANYA: apakah dosisnya melebihi DM?")
            o.AppendLine()

            o.AppendLine("LANGKAH 2 - PILIH RUMUS")
            Dim atas As String = "", bawah As String = ""
            If r = "Fried" Then
                atas = F(totBln) : bawah = "150"
                o.AppendLine("   Rumus FRIED = n/150 x DM  (n = usia dalam BULAN)")
            ElseIf r = "Young" Then
                atas = F(umur) : bawah = F(umur) & " + 12"
                o.AppendLine("   Rumus YOUNG = n/(n+12) x DM  (n = usia dalam TAHUN)")
            ElseIf r = "Dilling" Then
                atas = F(umur) : bawah = "20"
                o.AppendLine("   Rumus DILLING = n/20 x DM  (n = usia dalam TAHUN)")
            ElseIf r.StartsWith("Clark") Then
                atas = F(bb) : bawah = "70"
                o.AppendLine("   Rumus CLARK = BB/70 x DM")
            Else
                o.AppendLine("   Pasien dewasa: DM dipakai langsung, tanpa rumus.")
            End If
            If cbRumus.SelectedIndex > 0 Then
                o.AppendLine("   (rumus ini dipilih sendiri)")
            Else
                o.AppendLine("   Kenapa? Karena usia pasien " & F(thn) & " th " & F(bln) & " bln.")
            End If
            o.AppendLine()

            o.AppendLine("LANGKAH 3 - HITUNG DM UNTUK PASIEN")
            If atas <> "" Then
                If dm1 > 0 Then Pecahan(o, "DM 1x     = ", atas, bawah, " x " & F(dm1) & " mg")
                If dmH > 0 Then Pecahan(o, "DM sehari = ", atas, bawah, " x " & F(dmH) & " mg")
            End If
            If dm1 > 0 Then o.AppendLine("   Jadi DM 1x     = " & F(faktor * dm1) & " mg")
            If dmH > 0 Then o.AppendLine("   Jadi DM sehari = " & F(faktor * dmH) & " mg")
            o.AppendLine()

            Dim unit As Double = jml
            Dim wadah As String = If(sirup, "botol", "bungkus")
            If perTakar Then
                o.AppendLine("LANGKAH 4 - KEKUATAN OBAT")
                o.AppendLine("   Sudah tertulis " & F(jml) & " " & cTulis.Text & ",")
                o.AppendLine("   jadi tidak perlu No., d.t.d, atau volume botol.")
            Else
                o.AppendLine("LANGKAH 4 - OBAT DALAM 1 " & wadah.ToUpper())
                If chkDtd.Checked Then
                    o.AppendLine("   Ada d.t.d, artinya jumlah di R/ SUDAH untuk 1 " & wadah & ".")
                    o.AppendLine("   Jadi tidak perlu dibagi: " & F(unit) & " mg")
                Else
                    unit = jml / nomor
                    o.AppendLine("   Tanpa d.t.d, jumlah di R/ untuk SEMUA, jadi dibagi No.")
                    Pecahan(o, "1 " & wadah & " = ", F(jml), F(nomor), " = " & F(unit) & " mg")
                End If
                o.AppendLine()
            End If
            o.AppendLine()

            Dim sekali As Double
            o.AppendLine("LANGKAH 5 - DOSIS YANG DIMINUM PASIEN")
            If perTakar Then
                Dim minum As Double = (New Double() {5, 8, 15})(cbSendok.SelectedIndex)
                Dim acuan As Double = (New Double() {5, 8, 15})(cTulis.SelectedIndex - 1)
                Dim banyak As Double = Angka(tPakai, "Sekali minum", False)
                sekali = banyak * minum / acuan * jml
                o.AppendLine("   Sekali minum " & F(banyak) & " sendok x " & F(minum) & " ml = " & F(banyak * minum) & " ml")
                Pecahan(o, "Sekali = ", F(banyak * minum), F(acuan), " x " & F(jml) & " mg = " & F(sekali) & " mg")
            ElseIf sirup Then
                Dim isi As Double = Angka(tIsi, "Isi botol", False)
                Dim vol As Double = isi
                If cbSatuan.Text = "gram" Then
                    Dim bj As Double = CariBJ(o, isi)
                    vol = isi / bj
                    o.AppendLine("   Isi ditulis dalam gram, jadi ubah ke ml: berat / BJ.")
                    Pecahan(o, "Volume = ", F(isi), F(bj), " = " & F(vol) & " ml")
                End If
                Dim sdk As Double = (New Double() {5, 8, 15})(cbSendok.SelectedIndex)
                Dim banyak As Double = Angka(tPakai, "Sekali minum", False)
                If banyak * sdk > vol Then Throw New ApplicationException("Volume sendok melebihi isi botol.")
                sekali = banyak * sdk / vol * unit
                o.AppendLine("   Sekali minum " & F(banyak * sdk) & " ml, isi botol " & F(vol) & " ml")
                Pecahan(o, "Sekali = ", F(banyak * sdk), F(vol), " x " & F(unit) & " mg = " & F(sekali) & " mg")
            Else
                Dim pakai As Double = Angka(tPakai, "Sekali minum", False)
                sekali = pakai * unit
                o.AppendLine("   Sekali = " & F(pakai) & " bungkus x " & F(unit) & " mg = " & F(sekali) & " mg")
            End If
            Dim hari As Double = sekali * kali
            o.AppendLine("   Sehari = " & F(kali) & " x " & F(sekali) & " mg = " & F(hari) & " mg")
            o.AppendLine()

            o.AppendLine("LANGKAH 6 - BANDINGKAN (dosis resep / DM pasien)")
            p1 = 0 : pH = 0
            If dm1 > 0 Then p1 = Persen(o, "% 1x     = ", sekali, faktor * dm1)
            If dmH > 0 Then pH = Persen(o, "% sehari = ", hari, faktor * dmH)
            o.AppendLine()
            o.AppendLine("LANGKAH 7 - KESIMPULAN")
            If p1 > 100 OrElse pH > 100 Then
                o.AppendLine("   >> MELEBIHI DM! (lebih dari 100%)")
                o.AppendLine("   Konfirmasi ke dokter. Boleh diracik hanya jika resep")
                o.AppendLine("   diberi tanda seru (!) dan paraf dokter.")
            Else
                o.AppendLine("   >> AMAN, tidak melebihi DM (tidak lebih dari 100%).")
            End If
            o.AppendLine()
            If (cbBentuk.SelectedIndex = 3 AndAlso tIsi.Text.Trim() <> "") OrElse (cbBentuk.SelectedIndex = 2 AndAlso tMinyak.Text.Trim() <> "") Then
                o.AppendLine()
                Korpus(o)
                o.AppendLine()
            End If
            o.AppendLine("Catatan: untuk latihan. Cek DM di buku FI III asli.")
            laporan = o.ToString()
            Tampil()
            siap = True
        Catch ex As ApplicationException
            tmr.Stop() : laporan = "" : tOut.Clear()
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub

    Private Sub Tampil()
        antre = laporan.Split(New String() {Environment.NewLine}, StringSplitOptions.None)
        idx = 0 : tOut.Clear() : tmr.Start()
    End Sub

    Private Function CariBJ(o As StringBuilder, isi As Double) As Double
        If tSir.Text.Trim() = "" Then
            Dim manual As Double = Angka(tBJ, "BJ", False)
            o.AppendLine("   BJ diisi manual = " & F(manual))
            Return manual
        End If
        Dim sir As Double = Angka(tSir, "Sirup simpleks", True)
        If sir > isi Then Throw New ApplicationException("Sirup melebihi berat total.")
        o.AppendLine("   Cek kadar sirup simpleks dalam obat minum:")
        Pecahan(o, "Kadar = ", F(sir), F(isi), " x 100% = " & (sir / isi * 100).ToString("0.##") & "%")
        o.AppendLine("   Batasnya 1/6 bagian (16,67%) = " & F(isi / 6) & " g")
        If sir * 6 > isi Then
            o.AppendLine("   Sirup LEBIH dari 1/6 bagian, jadi BJ = 1,3")
            Return 1.3
        End If
        o.AppendLine("   Sirup TIDAK lebih dari 1/6 bagian, jadi BJ = 1")
        Return 1
    End Function

    Private Sub HitungBJ(s As Object, e As EventArgs)
        Try
            If cbBentuk.SelectedIndex < 1 OrElse cbSatuan.Text <> "gram" Then
                Throw New ApplicationException("Pilih Sirup/Potio dan satuan isi: gram.")
            End If
            Dim isi As Double = Angka(tIsi, "Berat total", False)
            Dim o As New StringBuilder()
            o.AppendLine("========== OMMERDD BJ SOLVER ==========")
            o.AppendLine("Diketahui berat total obat minum = " & F(isi) & " g")
            o.AppendLine()
            Dim bj As Double = CariBJ(o, isi)
            o.AppendLine()
            o.AppendLine("Volume = berat / BJ")
            Pecahan(o, "Volume = ", F(isi), F(bj), " = " & F(isi / bj) & " ml")
            laporan = o.ToString()
            siap = False
            Tampil()
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub

    Private Sub PilihBahan(s As Object, e As EventArgs)
        If tFaktor Is Nothing OrElse tAir Is Nothing Then Return
        Dim i As Integer = cbBahan.SelectedIndex
        tFaktor.Text = (New String() {"1/2", "1/3", "1", "1", "1", "2", "2", "1", "2", "1"})(i)
        tAir.Text = If(i < 6, "1,5", If(i < 8, "7", "20"))
    End Sub

    Private Function Faktor1(t As TextBox) As Double
        Dim k() As String = t.Text.Split("/"c)
        If k.Length <> 2 Then Return Angka(t, "Faktor", False)
        Dim a, b As Double
        If Double.TryParse(k(0), a) AndAlso Double.TryParse(k(1), b) AndAlso a > 0 AndAlso b > 0 Then Return a / b
        Throw New ApplicationException("Faktor pecahan tidak valid.")
    End Function

    Private Sub Korpus(o As StringBuilder)
        Dim emulsi As Boolean = (cbBentuk.SelectedIndex = 2)
        If emulsi <> (cbBahan.SelectedIndex < 6) Then Throw New ApplicationException("Bahan tidak cocok dengan bentuk sediaan.")
        Dim kali As Double = Faktor1(tFaktor)
        Dim air As Double = Angka(tAir, "Air korpus", False)
        Dim zat As String = If(emulsi, "PGA", If(cbBahan.SelectedIndex < 8, "PGS", cbBahan.Text))
        Dim berat As Double
        If emulsi Then
            Dim minyak As Double = Angka(tMinyak, "Berat minyak", False)
            Dim plus As Double = Angka(tPlus, "Bahan tambahan", True)
            berat = kali * minyak + plus
            o.AppendLine("========== SOLVER EMULSI ==========")
            o.AppendLine("Jenis: " & cbBahan.Text)
            o.AppendLine("Langkah A - Hitung PGA (emulgator)")
            o.AppendLine("   PGA = " & tFaktor.Text & " x " & F(minyak) & " g" & If(plus > 0, " + " & F(plus) & " g", "") & " = " & F(berat) & " g")
        Else
            Dim total As Double = Angka(tIsi, "Isi botol", False)
            berat = kali / 100 * total
            o.AppendLine("========== SOLVER SUSPENSI ==========")
            o.AppendLine("Jenis: " & cbBahan.Text)
            o.AppendLine("Langkah A - Hitung " & zat & " (pensuspensi)")
            o.AppendLine("   " & zat & " = " & F(kali) & "% x " & F(total) & " = " & F(berat) & " g")
        End If
        o.AppendLine()
        o.AppendLine("Langkah B - Hitung air korpus")
        o.AppendLine("   Air = " & F(air) & " x " & F(berat) & " = " & F(air * berat) & " ml")
        o.AppendLine()
        o.AppendLine("Langkah C - Cara kerja")
        If emulsi Then
            o.AppendLine("   1. Masukkan minyak ke mortir kering, tambah PGA, aduk rata.")
            o.AppendLine("   2. Tambah air korpus SEKALIGUS, gerus cepat dan kuat")
            o.AppendLine("      sampai jadi korpus emulsi (putih, kental).")
            o.AppendLine("      Lemak padat: lebur dulu dan pakai air panas.")
        Else
            o.AppendLine("   1. Taburkan/gerus " & zat & " dengan air korpus sampai jadi mucilago.")
            o.AppendLine("      CMC-Na: tabur di atas air panas, tunggu mengembang.")
            o.AppendLine("   2. Gerus zat yang tidak larut bersama mucilago.")
        End If
        o.AppendLine("   3. Encerkan sedikit demi sedikit, masukkan botol, ad.")
    End Sub

    Private Sub HitungKorpus(s As Object, e As EventArgs)
        Try
            If cbBentuk.SelectedIndex < 2 Then Throw New ApplicationException("Pilih bentuk Emulsi atau Suspensi.")
            Dim o As New StringBuilder()
            Korpus(o)
            laporan = o.ToString()
            siap = False
            Tampil()
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub

    Private Sub BukaSaturasi(s As Object, e As EventArgs)
        Using d As New FormSaturasi()
            If d.ShowDialog(Me) = DialogResult.OK Then
                laporan = d.Hasil
                siap = False
                Tampil()
            End If
        End Using
    End Sub

    Private Sub BukaIsoHlb(s As Object, e As EventArgs)
        Using d As New FormIsoHlb()
            If d.ShowDialog(Me) = DialogResult.OK Then
                laporan = d.Hasil
                siap = False
                Tampil()
            End If
        End Using
    End Sub

    Private Sub BukaMeq(s As Object, e As EventArgs)
        Using d As New FormMeq()
            If d.ShowDialog(Me) = DialogResult.OK Then
                laporan = d.Hasil
                siap = False
                Tampil()
            End If
        End Using
    End Sub

    Private Sub BukaKloram(s As Object, e As EventArgs)
        Using d As New FormKloram()
            If d.ShowDialog(Me) = DialogResult.OK Then
                laporan = d.Hasil
                siap = False
                Tampil()
            End If
        End Using
    End Sub

    Private Sub BukaLatihan(s As Object, e As EventArgs)
        Using d As New FormLatihan()
            d.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BukaPK(s As Object, e As EventArgs)
        Using d As New FormPK()
            If d.ShowDialog(Me) = DialogResult.OK Then
                laporan = d.Hasil
                siap = False
                Tampil()
            End If
        End Using
    End Sub

    Private Sub BukaSemilog(s As Object, e As EventArgs)
        Using d As New FormSemilog()
            d.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Tulis(s As Object, e As EventArgs) Handles tmr.Tick
        If idx < antre.Length Then
            Tema.TulisRumus(tOut, antre(idx) & Environment.NewLine)
            idx += 1
        Else
            tmr.Stop()
        End If
    End Sub
    Private Sub Selesai(s As Object, e As EventArgs)
        tmr.Stop()
        Tema.SetRumus(tOut, laporan)
    End Sub

    Private Function Tengah(teks As String, w As Integer) As String
        Return New String(" "c, (w - teks.Length) \ 2) & teks
    End Function
    Private Sub Pecahan(o As StringBuilder, kiri As String, atas As String, bawah As String, kanan As String)
        Tema.Pecahan(o, kiri, atas, bawah, kanan)
    End Sub
    Private Function Persen(o As StringBuilder, label As String, dosis As Double, maks As Double) As Double
        Dim p As Double = dosis / maks * 100
        Pecahan(o, label, F(dosis), F(maks), " x 100% = " & p.ToString("0.##") & "%")
        Return p
    End Function

    Private Sub Gabung(s As Object, e As EventArgs)
        If Not siap Then
            MessageBox.Show("Klik HITUNG dulu (satu kali tambah per obat).")
            Return
        End If
        gab1 += p1 : gabH += pH : nGab += 1 : siap = False
        laporan &= (Environment.NewLine & "DM GABUNGAN (" & nGab & " obat sinergis)" & Environment.NewLine &
            "   1x = " & gab1.ToString("0.##") & "% ; 1 hari = " & gabH.ToString("0.##") & "%" & Environment.NewLine &
            "   " & If(gab1 > 100 OrElse gabH > 100, "MELEBIHI 100%", "Tidak melebihi 100%") & Environment.NewLine)
        Selesai(Nothing, Nothing)
    End Sub
    Private Sub ResetGab(s As Object, e As EventArgs)
        gab1 = 0 : gabH = 0 : nGab = 0
        MessageBox.Show("DM gabungan direset.")
    End Sub
    Private Sub Simpan(s As Object, e As EventArgs)
        If laporan = "" Then Return
        Using d As New SaveFileDialog()
            d.Filter = "Teks (*.txt)|*.txt"
            d.FileName = "Laporan_Ommerdd.txt"
            If d.ShowDialog() = DialogResult.OK Then File.WriteAllText(d.FileName, Tema.TeksPolos(laporan), Encoding.UTF8)
        End Using
    End Sub
End Class

Public Class FormSaturasi
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Public Hasil As String = ""
    Private panel As New TableLayoutPanel()
    Private cJenis, cAsam, cBasa, cTahu As ComboBox
    Private tBerat, tAir As TextBox

    Public Sub New()
        Text = "Solver Saturasi - Netralisasi - Effervescent"
        ClientSize = New Size(440, 270)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        panel.Dock = DockStyle.Fill : panel.ColumnCount = 2 : panel.Padding = New Padding(10)
        Controls.Add(panel)
        cJenis = Pilih("Jenis", "Netralisasi", "Saturasi", "Potio effervescent")
        cAsam = Pilih("Asam", "Asam sitrat", "Asam tartrat", "Asam salisilat", "Asam asetat encer", "Asam amigdalat")
        cBasa = Pilih("Basa", "Natrium bikarbonat", "Natrium karbonat", "Kalium karbonat", "Amonia")
        cTahu = Pilih("Yang diketahui di resep", "Berat asam", "Berat basa")
        tBerat = New TextBox() : Baris("Beratnya (gram)", tBerat)
        tAir = New TextBox() : Baris("Total air tersedia (ml)", tAir)
        Dim b As New Button()
        b.Text = "HITUNG" : b.Width = 390 : b.Height = 32
        AddHandler b.Click, AddressOf Hitung
        panel.Controls.Add(b) : panel.SetColumnSpan(b, 2)
    End Sub
    Private Sub Baris(label As String, c As Control)
        Dim l As New Label()
        l.Text = label : l.AutoSize = True : l.Margin = New Padding(3, 7, 3, 3)
        c.Width = 210
        panel.Controls.Add(l) : panel.Controls.Add(c)
    End Sub
    Private Function Pilih(label As String, ParamArray isi() As String) As ComboBox
        Dim c As New ComboBox()
        c.DropDownStyle = ComboBoxStyle.DropDownList
        For Each x As String In isi
            c.Items.Add(x)
        Next
        c.SelectedIndex = 0
        Baris(label, c)
        Return c
    End Function
    Private Function Baca(t As TextBox, ByRef v As Double) As Boolean
        Return Double.TryParse(t.Text.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) AndAlso v > 0
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Dim berat, air As Double
        If Not Baca(tBerat, berat) OrElse Not Baca(tAir, air) Then
            MessageBox.Show("Berat dan air harus angka lebih dari 0.")
            Return
        End If
        ' Tabel Farmakope Belanda V, 0 = tidak ada data
        Dim asamPer10Basa As Double()() = {
            New Double() {8.3, 8.9, 16.4, 119, 18.1},
            New Double() {4.9, 5.2, 9.7, 69.9, 0},
            New Double() {10.1, 10.9, 20, 144.7, 0},
            New Double() {4.1, 4.41, 8.1, 58.8, 8.9}}
        Dim basaPer10Asam As Double()() = {
            New Double() {12, 20.4, 9.9, 24},
            New Double() {11.2, 19.1, 9.2, 22.7},
            New Double() {6.1, 10.4, 5, 12.3},
            New Double() {0.84, 1.43, 0.7, 1.7},
            New Double() {5.5, 0, 0, 11.2}}
        Dim dariAsam As Boolean = (cTahu.SelectedIndex = 0)
        Dim angkaTabel As Double = If(dariAsam, basaPer10Asam(cAsam.SelectedIndex)(cBasa.SelectedIndex), asamPer10Basa(cBasa.SelectedIndex)(cAsam.SelectedIndex))
        If angkaTabel = 0 Then
            MessageBox.Show("Pasangan asam-basa ini tidak ada di tabel.")
            Return
        End If
        Dim cari As Double = angkaTabel / 10 * berat
        Dim tahu As String = If(dariAsam, cAsam.Text, cBasa.Text)
        Dim lain As String = If(dariAsam, cBasa.Text, cAsam.Text)

        Dim o As New StringBuilder()
        o.AppendLine("========== SOLVER " & cJenis.Text.ToUpper() & " ==========")
        o.AppendLine("LANGKAH 1 - DIKETAHUI")
        o.AppendLine("   " & tahu & " = " & berat.ToString("0.###") & " g, air = " & air.ToString("0.###") & " ml")
        o.AppendLine("DITANYA: berat " & lain)
        o.AppendLine()
        o.AppendLine("LANGKAH 2 - LIHAT TABEL (Farmakope Belanda V)")
        o.AppendLine("   10 bagian " & tahu & " setara " & angkaTabel.ToString("0.##") & " bagian " & lain)
        o.AppendLine()
        o.AppendLine("LANGKAH 3 - HITUNG")
        o.AppendLine("   " & lain & " = (" & angkaTabel.ToString("0.##") & " / 10) x " & berat.ToString("0.###") & " = " & cari.ToString("0.###") & " g")
        o.AppendLine()
        o.AppendLine("LANGKAH 4 - CARA KERJA")
        If cJenis.SelectedIndex = 0 Then
            o.AppendLine("   1. Larutkan asam dan basa dalam air.")
            o.AppendLine("   2. Reaksikan SELURUH asam dengan seluruh basa.")
            o.AppendLine("   3. Buang semua gas CO2 (bila perlu dipanaskan).")
            o.AppendLine("   4. Masukkan ke botol biasa.")
        Else
            o.AppendLine("   1. Basa dilarutkan dalam 2/3 air = " & (air * 2 / 3).ToString("0.##") & " ml, masuk botol.")
            o.AppendLine("   2. Asam dilarutkan dalam 1/3 air = " & (air / 3).ToString("0.##") & " ml.")
            If cJenis.SelectedIndex = 1 Then
                o.AppendLine("   3. Masukkan 2/3 larutan asam ke basa, buang gasnya.")
                o.AppendLine("      Tuang sisa 1/3 asam hati-hati lewat tepi botol.")
            Else
                o.AppendLine("   3. Masukkan SELURUH larutan asam ke basa hati-hati.")
            End If
            o.AppendLine("   4. Segera tutup rapat dengan sampagne knop. JANGAN dikocok.")
            o.AppendLine("   Pakai botol yang kuat, terisi kira-kira 9/10 bagian.")
            If cAsam.SelectedIndex = 1 AndAlso cBasa.SelectedIndex >= 2 Then
                o.AppendLine("   Perhatian: asam tartrat + garam kalium/amonium, garamnya")
                o.AppendLine("   masukkan ke bagian basa agar tidak mengendap.")
            End If
        End If
        Hasil = o.ToString()
        DialogResult = DialogResult.OK
    End Sub
End Class

Public Class FormIsoHlb
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Public Hasil As String = ""
    Private panel As New TableLayoutPanel()
    Private cMode, cA, cB As ComboBox
    Private tVol, tZat, tIso, tButuh, tTotal, tHA, tHB As TextBox
    Private nilaiHlb As Double() = {16.7, 14.9, 15, 8.6, 4.7, 4.3}

    Public Sub New()
        Text = "Solver Isotonis dan HLB"
        ClientSize = New Size(500, 520)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        panel.Dock = DockStyle.Fill : panel.ColumnCount = 2 : panel.Padding = New Padding(10)
        panel.AutoScroll = True
        Controls.Add(panel)
        cMode = Pilih("Hitungan", "Isotonis - PTB", "Isotonis - Ekuivalen NaCl", "HLB")
        tVol = Isian("Isotonis: volume (ml)")
        tZat = Isian("Zat aktif, 1 baris per zat:" & Environment.NewLine & "nama; kadar %; PTB atau E")
        tZat.Multiline = True : tZat.Height = 80 : tZat.ScrollBars = ScrollBars.Vertical
        tIso = Isian("PTB 1% / E zat pengisotonis")
        tButuh = Isian("HLB: nilai HLB butuh")
        tTotal = Isian("HLB: total emulgator (g)")
        cA = Pilih("Surfaktan A", "Tween 20", "Tween 60", "Tween 80", "Span 20", "Span 60", "Span 80")
        tHA = Isian("HLB A")
        cB = Pilih("Surfaktan B", "Tween 20", "Tween 60", "Tween 80", "Span 20", "Span 60", "Span 80")
        tHB = Isian("HLB B")
        AddHandler cA.SelectedIndexChanged, Sub() tHA.Text = nilaiHlb(cA.SelectedIndex).ToString()
        AddHandler cB.SelectedIndexChanged, Sub() tHB.Text = nilaiHlb(cB.SelectedIndex).ToString()
        AddHandler cMode.SelectedIndexChanged, AddressOf GantiMode
        cA.SelectedIndex = 2 : cB.SelectedIndex = 5
        tHA.Text = "15" : tHB.Text = (4.3).ToString()
        GantiMode(Nothing, Nothing)
        Dim b As New Button()
        b.Text = "HITUNG" : b.Width = 450 : b.Height = 32
        AddHandler b.Click, AddressOf Hitung
        panel.Controls.Add(b) : panel.SetColumnSpan(b, 2)
    End Sub
    Private Sub Baris(label As String, c As Control)
        Dim l As New Label()
        l.Text = label : l.AutoSize = True : l.Margin = New Padding(3, 7, 3, 3)
        c.Width = 240
        panel.Controls.Add(l) : panel.Controls.Add(c)
    End Sub
    Private Function Isian(label As String) As TextBox
        Dim t As New TextBox()
        Baris(label, t)
        Return t
    End Function
    Private Function Pilih(label As String, ParamArray isi() As String) As ComboBox
        Dim c As New ComboBox()
        c.DropDownStyle = ComboBoxStyle.DropDownList
        For Each x As String In isi
            c.Items.Add(x)
        Next
        c.SelectedIndex = 0
        Baris(label, c)
        Return c
    End Function
    Private Sub GantiMode(s As Object, e As EventArgs)
        Dim hlb As Boolean = (cMode.SelectedIndex = 2)
        tVol.Enabled = Not hlb : tZat.Enabled = Not hlb : tIso.Enabled = Not hlb
        tButuh.Enabled = hlb : tTotal.Enabled = hlb : cA.Enabled = hlb : cB.Enabled = hlb
        tHA.Enabled = hlb : tHB.Enabled = hlb
        tIso.Text = If(cMode.SelectedIndex = 1, "1", "0,576")
    End Sub
    Private Function Num(teks As String, nama As String) As Double
        Dim v As Double
        If Not Double.TryParse(teks.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) Then
            Throw New ApplicationException(nama & " harus berupa angka.")
        End If
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.####")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Try
            Dim o As New StringBuilder()
            o.AppendLine("========== SOLVER " & cMode.Text.ToUpper() & " ==========")
            If cMode.SelectedIndex = 2 Then
                Hlb(o)
            Else
                Isotonis(o, cMode.SelectedIndex = 0)
            End If
            Hasil = o.ToString()
            DialogResult = DialogResult.OK
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub

    Private Sub Isotonis(o As StringBuilder, ptb As Boolean)
        Dim vol As Double = Num(tVol.Text, "Volume")
        Dim iso As Double = Num(tIso.Text, "Nilai pengisotonis")
        If vol <= 0 OrElse iso <= 0 Then Throw New ApplicationException("Volume dan nilai pengisotonis harus lebih dari 0.")
        Dim jumlah As Double = 0
        Dim n As Integer = 0
        o.AppendLine("LANGKAH 1 - DIKETAHUI, volume = " & F(vol) & " ml")
        For Each brs As String In tZat.Lines
            If brs.Trim() = "" Then Continue For
            Dim k() As String = brs.Split(";"c)
            If k.Length <> 3 Then Throw New ApplicationException("Format zat: nama; kadar %; nilai")
            Dim kadar As Double = Num(k(1), "Kadar")
            Dim nilai As Double = Num(k(2), "PTB/E")
            n += 1
            If ptb Then
                jumlah += kadar * nilai
                o.AppendLine("   " & k(0).Trim() & ": b x C = " & F(nilai) & " x " & F(kadar) & " = " & F(kadar * nilai))
            Else
                Dim gram As Double = kadar * vol / 100
                jumlah += gram * nilai
                o.AppendLine("   " & k(0).Trim() & ": berat = " & F(kadar) & "% x " & F(vol) & " = " & F(gram) & " g")
                o.AppendLine("      setara NaCl = " & F(gram) & " x " & F(nilai) & " = " & F(gram * nilai) & " g")
            End If
        Next
        If n = 0 Then Throw New ApplicationException("Isi minimal satu zat aktif.")
        o.AppendLine()
        Dim hasilG As Double
        If ptb Then
            o.AppendLine("LANGKAH 2 - RUMUS  W = (0,52 - b.C) / b'")
            Dim w As Double = (0.52 - jumlah) / iso
            o.AppendLine("   W = (0,52 - " & F(jumlah) & ") / " & F(iso) & " = " & F(w) & " %")
            hasilG = w * vol / 100
            o.AppendLine("LANGKAH 3 - UNTUK " & F(vol) & " ml")
            o.AppendLine("   Berat = " & F(w) & " / 100 x " & F(vol) & " = " & F(hasilG) & " g")
        Else
            Dim nacl As Double = 0.009 * vol
            o.AppendLine("LANGKAH 2 - NaCl agar isotonis = 0,9% x " & F(vol) & " = " & F(nacl) & " g")
            o.AppendLine("LANGKAH 3 - KURANGI dengan kesetaraan zat aktif")
            o.AppendLine("   " & F(nacl) & " - " & F(jumlah) & " = " & F(nacl - jumlah) & " g NaCl")
            hasilG = (nacl - jumlah) / iso
            o.AppendLine("   Zat pengisotonis = " & F(nacl - jumlah) & " / " & F(iso) & " = " & F(hasilG) & " g")
        End If
        o.AppendLine()
        If hasilG > 0.00001 Then
            o.AppendLine("KESIMPULAN: tambahkan " & F(hasilG) & " g zat pengisotonis.")
        ElseIf hasilG > -0.00001 Then
            o.AppendLine("KESIMPULAN: sudah isotonis, tidak perlu ditambah.")
        Else
            o.AppendLine("KESIMPULAN: larutan HIPERTONIS, jangan tambah pengisotonis.")
        End If
    End Sub

    Private Sub Hlb(o As StringBuilder)
        Dim butuh As Double = Num(tButuh.Text, "HLB butuh")
        Dim total As Double = Num(tTotal.Text, "Total emulgator")
        Dim ha As Double = Num(tHA.Text, "HLB A")
        Dim hb As Double = Num(tHB.Text, "HLB B")
        If ha = hb Then Throw New ApplicationException("HLB A dan B tidak boleh sama.")
        If butuh < Math.Min(ha, hb) OrElse butuh > Math.Max(ha, hb) Then Throw New ApplicationException("HLB butuh harus di antara HLB A dan B.")
        Dim bagian As Double = (butuh - hb) / (ha - hb)
        o.AppendLine("LANGKAH 1 - DIKETAHUI")
        o.AppendLine("   " & cA.Text & " (A) = " & F(ha) & ", " & cB.Text & " (B) = " & F(hb))
        o.AppendLine("   HLB butuh = " & F(butuh) & ", total emulgator = " & F(total) & " g")
        o.AppendLine("LANGKAH 2 - % A = (HLB butuh - HLB B) / (HLB A - HLB B) x 100%")
        o.AppendLine("   = (" & F(butuh) & " - " & F(hb) & ") / (" & F(ha) & " - " & F(hb) & ") x 100% = " & F(bagian * 100) & "%")
        o.AppendLine("LANGKAH 3 - BERAT MASING-MASING")
        o.AppendLine("   " & cA.Text & " = " & F(bagian * 100) & "% x " & F(total) & " = " & F(bagian * total) & " g")
        o.AppendLine("   " & cB.Text & " = " & F(total) & " - " & F(bagian * total) & " = " & F(total - bagian * total) & " g")
        o.AppendLine("CEK: (" & F(bagian * total) & " x " & F(ha) & " + " & F(total - bagian * total) & " x " & F(hb) & ") / " & F(total) & " = " & F(butuh))
    End Sub
End Class

Public Class FormMeq
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Public Hasil As String = ""
    Private panel As New TableLayoutPanel()
    Private cZat, cCara As ComboBox
    Private tBM, tVal, tIon, tBerat, tKadar, tMl, tMeq As TextBox

    Public Sub New()
        Text = "Solver Elektrolit"
        ClientSize = New Size(460, 400)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        panel.Dock = DockStyle.Fill : panel.ColumnCount = 2 : panel.Padding = New Padding(10)
        panel.AutoScroll = True
        Controls.Add(panel)
        cZat = Pilih("Zat", "MgSO4.7H2O", "KCl", "NaCl", "CaCl2.2H2O", "Ca glukonat.H2O", "NaHCO3", "Na laktat")
        tBM = Isian("BM")
        tVal = Isian("Valensi")
        tIon = Isian("Jumlah ion (untuk mOsm)")
        cCara = Pilih("Cara hitung", "Dari berat (g)", "Dari larutan (% dan ml)", "Cari g dan ml dari mEq")
        tBerat = Isian("Berat (g)")
        tKadar = Isian("Kadar larutan (% b/v)")
        tMl = Isian("Volume (ml)")
        tMeq = Isian("mEq yang diminta")
        AddHandler cZat.SelectedIndexChanged, AddressOf GantiZat
        AddHandler cCara.SelectedIndexChanged, AddressOf GantiCara
        GantiZat(Nothing, Nothing)
        GantiCara(Nothing, Nothing)
        Dim b As New Button()
        b.Text = "HITUNG" : b.Width = 410 : b.Height = 32
        AddHandler b.Click, AddressOf Hitung
        panel.Controls.Add(b) : panel.SetColumnSpan(b, 2)
    End Sub
    Private Sub Baris(label As String, c As Control)
        Dim l As New Label()
        l.Text = label : l.AutoSize = True : l.Margin = New Padding(3, 7, 3, 3)
        c.Width = 210
        panel.Controls.Add(l) : panel.Controls.Add(c)
    End Sub
    Private Function Isian(label As String) As TextBox
        Dim t As New TextBox()
        Baris(label, t)
        Return t
    End Function
    Private Function Pilih(label As String, ParamArray isi() As String) As ComboBox
        Dim c As New ComboBox()
        c.DropDownStyle = ComboBoxStyle.DropDownList
        For Each x As String In isi
            c.Items.Add(x)
        Next
        c.SelectedIndex = 0
        Baris(label, c)
        Return c
    End Function
    Private Sub GantiZat(s As Object, e As EventArgs)
        Dim i As Integer = cZat.SelectedIndex
        tBM.Text = (New String() {"246.47", "74.55", "58.44", "147.01", "448.39", "84.01", "112.06"})(i)
        tVal.Text = (New String() {"2", "1", "1", "2", "2", "1", "1"})(i)
        tIon.Text = (New String() {"2", "2", "2", "3", "3", "2", "2"})(i)
    End Sub
    Private Sub GantiCara(s As Object, e As EventArgs)
        Dim i As Integer = cCara.SelectedIndex
        tBerat.Enabled = (i = 0)
        tKadar.Enabled = (i > 0)
        tMl.Enabled = (i < 2)
        tMeq.Enabled = (i = 2)
    End Sub
    Private Function Num(t As TextBox, nama As String) As Double
        Dim v As Double
        If Not Double.TryParse(t.Text.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) OrElse v <= 0 Then
            Throw New ApplicationException(nama & " harus angka lebih dari 0.")
        End If
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.###")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Try
            Dim bm As Double = Num(tBM, "BM")
            Dim valensi As Double = Num(tVal, "Valensi")
            Dim ion As Double = Num(tIon, "Jumlah ion")
            Dim o As New StringBuilder()
            o.AppendLine("========== SOLVER ELEKTROLIT ==========")
            o.AppendLine("Zat: " & cZat.Text & ", BM = " & F(bm) & ", valensi = " & F(valensi))
            o.AppendLine("Ingat: BM harus termasuk air kristalnya.")
            o.AppendLine()
            Dim gram, ml As Double
            If cCara.SelectedIndex = 2 Then
                Dim minta As Double = Num(tMeq, "mEq")
                Dim kadar As Double = Num(tKadar, "Kadar")
                gram = minta * bm / valensi / 1000
                ml = gram / kadar * 100
                o.AppendLine("LANGKAH 1 - mg = mEq x BM / valensi")
                o.AppendLine("   = " & F(minta) & " x " & F(bm) & " / " & F(valensi) & " = " & F(gram * 1000) & " mg = " & F(gram) & " g")
                o.AppendLine("LANGKAH 2 - Volume larutan " & F(kadar) & "%")
                o.AppendLine("   = (" & F(gram) & " / " & F(kadar) & ") x 100 = " & F(ml) & " ml")
            Else
                If cCara.SelectedIndex = 0 Then
                    gram = Num(tBerat, "Berat")
                    If tMl.Text.Trim() <> "" Then ml = Num(tMl, "Volume")
                    o.AppendLine("LANGKAH 1 - Berat = " & F(gram) & " g = " & F(gram * 1000) & " mg")
                Else
                    Dim kadar As Double = Num(tKadar, "Kadar")
                    ml = Num(tMl, "Volume")
                    gram = kadar / 100 * ml
                    o.AppendLine("LANGKAH 1 - Berat = " & F(kadar) & "% x " & F(ml) & " ml = " & F(gram) & " g")
                End If
                Dim mmol As Double = gram * 1000 / bm
                o.AppendLine("LANGKAH 2 - mmol = mg / BM")
                o.AppendLine("   = " & F(gram * 1000) & " / " & F(bm) & " = " & F(mmol) & " mmol")
                o.AppendLine("LANGKAH 3 - mEq = mmol x valensi")
                o.AppendLine("   = " & F(mmol) & " x " & F(valensi) & " = " & F(mmol * valensi) & " mEq")
                o.AppendLine("LANGKAH 4 - mOsm = mmol x jumlah ion (teoritis)")
                o.AppendLine("   = " & F(mmol) & " x " & F(ion) & " = " & F(mmol * ion) & " mOsm")
                If ml > 0 Then o.AppendLine("   mOsm/L = " & F(mmol * ion) & " / " & F(ml) & " x 1000 = " & F(mmol * ion / ml * 1000))
            End If
            Hasil = o.ToString()
            DialogResult = DialogResult.OK
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub
End Class

Public Class FormKloram
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Public Hasil As String = ""
    Private panel As New TableLayoutPanel()
    Private cArah As New ComboBox()
    Private tFaktor, tMg, tTakar, tBotol As TextBox

    Public Sub New()
        Text = "Kloramfenikol basa - palmitat"
        ClientSize = New Size(470, 260)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        panel.Dock = DockStyle.Fill : panel.ColumnCount = 2 : panel.Padding = New Padding(10)
        Controls.Add(panel)
        cArah.DropDownStyle = ComboBoxStyle.DropDownList
        cArah.Items.Add("Basa ke palmitat")
        cArah.Items.Add("Palmitat ke basa")
        cArah.SelectedIndex = 0
        Baris("Arah konversi", cArah)
        tFaktor = Isian("Faktor kesetaraan")
        tMg = Isian("Jumlah (mg) per takaran")
        tTakar = Isian("Volume takaran (ml), opsional")
        tBotol = Isian("Volume botol (ml), opsional")
        tFaktor.Text = "1,74"
        Dim b As New Button()
        b.Text = "HITUNG" : b.Width = 420 : b.Height = 32
        AddHandler b.Click, AddressOf Hitung
        panel.Controls.Add(b) : panel.SetColumnSpan(b, 2)
    End Sub
    Private Sub Baris(label As String, c As Control)
        Dim l As New Label()
        l.Text = label : l.AutoSize = True : l.Margin = New Padding(3, 7, 3, 3)
        c.Width = 220
        panel.Controls.Add(l) : panel.Controls.Add(c)
    End Sub
    Private Function Isian(label As String) As TextBox
        Dim t As New TextBox()
        Baris(label, t)
        Return t
    End Function
    Private Function Num(t As TextBox, nama As String) As Double
        Dim v As Double
        If Not Double.TryParse(t.Text.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) OrElse v <= 0 Then
            Throw New ApplicationException(nama & " harus angka lebih dari 0.")
        End If
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.##")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Try
            Dim faktor As Double = Num(tFaktor, "Faktor")
            Dim mg As Double = Num(tMg, "Jumlah")
            Dim kePalmitat As Boolean = (cArah.SelectedIndex = 0)
            Dim hasilMg As Double = If(kePalmitat, mg * faktor, mg / faktor)
            Dim asal As String = If(kePalmitat, "basa", "palmitat")
            Dim tuju As String = If(kePalmitat, "palmitat", "basa")
            Dim o As New StringBuilder()
            o.AppendLine("========== KLORAMFENIKOL BASA vs PALMITAT ==========")
            o.AppendLine("Basa      : BM 323,13 ; sangat pahit")
            o.AppendLine("Palmitat  : BM 561,54 ; hampir tidak berasa, untuk suspensi anak")
            o.AppendLine("Faktor    : 561,54 / 323,13 = 1,74")
            o.AppendLine("Jadi 1,74 g palmitat setara 1 g basa.")
            o.AppendLine()
            o.AppendLine("LANGKAH 1 - Diketahui " & asal & " = " & F(mg) & " mg")
            o.AppendLine("LANGKAH 2 - " & tuju & " = " & F(mg) & If(kePalmitat, " x ", " / ") & F(faktor) & " = " & F(hasilMg) & " mg")
            If tTakar.Text.Trim() <> "" AndAlso tBotol.Text.Trim() <> "" Then
                Dim takar As Double = Num(tTakar, "Takaran")
                Dim botol As Double = Num(tBotol, "Botol")
                o.AppendLine("LANGKAH 3 - Kebutuhan 1 botol")
                o.AppendLine("   = (" & F(botol) & " / " & F(takar) & ") x " & F(hasilMg) & " = " & F(botol / takar * hasilMg) & " mg " & tuju)
            End If
            o.AppendLine()
            o.AppendLine("INGAT: untuk cek DM, pakai jumlah dalam bentuk BASA.")
            Hasil = o.ToString()
            DialogResult = DialogResult.OK
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub
End Class

Public Module Tema
    Public ReadOnly Utama As Color = Color.FromArgb(13, 148, 136)
    Public ReadOnly Aksen As Color = Color.FromArgb(234, 88, 12)
    Public ReadOnly Latar As Color = Color.FromArgb(240, 253, 250)
    Public ReadOnly Papan As Color = Color.FromArgb(19, 56, 52)

    Public Sub Terapkan(f As Form)
        Try
            f.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
        Catch
        End Try
        f.BackColor = Latar
        Gaya(f)
    End Sub
    Public Sub SetRumus(rtb As RichTextBox, teks As String)
        rtb.Clear()
        TulisRumus(rtb, teks)
    End Sub
    Public Sub TulisRumus(rtb As RichTextBox, teks As String)
        Dim fNormal As Font = rtb.Font
        Dim fKecil As New Font(fNormal.FontFamily, Math.Max(7.0F, fNormal.Size * 0.72F), fNormal.Style)
        Dim naik As Integer = Math.Max(3, CInt(Math.Round(fNormal.Size * 0.42)))
        Dim turun As Integer = -Math.Max(2, CInt(Math.Round(fNormal.Size * 0.25)))
        Dim i As Integer = 0
        While i < teks.Length
            Dim pSup As Integer = teks.IndexOf("^{", i)
            Dim pSub As Integer = teks.IndexOf("_{", i)
            Dim p As Integer = -1
            Dim mode As Integer = 0
            If pSup >= 0 AndAlso (pSub < 0 OrElse pSup < pSub) Then
                p = pSup : mode = 1
            ElseIf pSub >= 0 Then
                p = pSub : mode = -1
            End If
            If p < 0 Then
                TambahSegmen(rtb, teks.Substring(i), fNormal, 0)
                Exit While
            End If
            If p > i Then TambahSegmen(rtb, teks.Substring(i, p - i), fNormal, 0)
            Dim tutup As Integer = teks.IndexOf("}"c, p + 2)
            If tutup < 0 Then
                TambahSegmen(rtb, teks.Substring(p), fNormal, 0)
                Exit While
            End If
            Dim isi As String = teks.Substring(p + 2, tutup - (p + 2))
            TambahSegmen(rtb, isi, fKecil, If(mode = 1, naik, turun))
            i = tutup + 1
        End While
        rtb.SelectionCharOffset = 0
        rtb.SelectionFont = fNormal
        fKecil.Dispose()
    End Sub
    Private Sub TambahSegmen(rtb As RichTextBox, teks As String, f As Font, offset As Integer)
        rtb.SelectionStart = rtb.TextLength
        rtb.SelectionLength = 0
        rtb.SelectionCharOffset = offset
        rtb.SelectionFont = f
        rtb.AppendText(teks)
    End Sub
    Public Function TeksPolos(teks As String) As String
        Return teks.Replace("^{", "^(").Replace("_{", "_(").Replace("}", ")")
    End Function
    Private Function LebarTampil(teks As String) As Integer
        Return teks.Replace("^{", "").Replace("_{", "").Replace("}", "").Length
    End Function
    Public Sub Pecahan(o As StringBuilder, kiri As String, atas As String, bawah As String, kanan As String)
        Dim w As Integer = Math.Max(LebarTampil(atas), LebarTampil(bawah)) + 2
        Dim geser As String = New String(" "c, LebarTampil(kiri))
        Dim padAtas As Integer = Math.Max(0, (w - LebarTampil(atas)) \ 2)
        Dim padBawah As Integer = Math.Max(0, (w - LebarTampil(bawah)) \ 2)
        o.AppendLine("   " & geser & New String(" "c, padAtas) & atas)
        o.AppendLine("   " & kiri & New String(ChrW(&H2500), w) & kanan)
        o.AppendLine("   " & geser & New String(" "c, padBawah) & bawah)
    End Sub
    Private Sub Gaya(induk As Control)
        For Each c As Control In induk.Controls
            If TypeOf c Is Button Then
                Dim b As Button = DirectCast(c, Button)
                b.UseMnemonic = False
                b.FlatStyle = FlatStyle.Flat : b.FlatAppearance.BorderSize = 0
                b.BackColor = If(b.Text = "HITUNG", Aksen, Utama)
                b.ForeColor = Color.White : b.Cursor = Cursors.Hand
                b.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
                b.Height = Math.Max(b.Height, 36)
            ElseIf TypeOf c Is TextBox Then
                Dim t As TextBox = DirectCast(c, TextBox)
                If Not t.ReadOnly Then t.BorderStyle = BorderStyle.FixedSingle
            ElseIf TypeOf c Is ComboBox Then
                DirectCast(c, ComboBox).FlatStyle = FlatStyle.Flat
                c.BackColor = Color.White
            ElseIf TypeOf c Is Label AndAlso TypeOf induk Is TableLayoutPanel Then
                c.ForeColor = Color.FromArgb(19, 78, 74)
            End If
            Gaya(c)
        Next
    End Sub
End Module

Public Class HeaderEmo
    Inherits Panel

    Public Sub New()
        Dock = DockStyle.Top : Height = 136
        BackColor = Color.FromArgb(14, 10, 20)
        DoubleBuffered = True : ResizeRedraw = True
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim pink As Color = Color.FromArgb(255, 20, 147)
        Dim lime As Color = Color.FromArgb(173, 255, 47)

        ' garis-garis miring dan papan catur
        Using garis As New Pen(Color.FromArgb(38, 255, 20, 147), 7)
            For i As Integer = -140 To Width Step 26
                g.DrawLine(garis, i, Height, i + Height, 0)
            Next
        End Using
        For i As Integer = 0 To Width \ 10
            g.FillRectangle(If(i Mod 2 = 0, Brushes.White, Brushes.Black), i * 10, Height - 10, 10, 10)
        Next

        Dim huruf As String = "OmmerDD"
        Dim sudut() As Single = {-14, 9, -7, 11, -9, 13, -11}
        Dim jatuh() As Single = {4, -4, 10, -2, 12, -3, 7}
        Dim x As Single = 22
        Using impact As New FontFamily("Impact")
            For i As Integer = 0 To huruf.Length - 1
                Using p As New GraphicsPath()
                    p.AddString(huruf(i).ToString(), impact, 0, 78.0F, New PointF(0, 0), StringFormat.GenericTypographic)
                    Dim r As RectangleF = p.GetBounds()
                    Using m As New Matrix()
                        m.Translate(x + r.Width / 2, 60 + jatuh(i))
                        m.Rotate(sudut(i))
                        m.Translate(-(r.X + r.Width / 2), -(r.Y + r.Height / 2))
                        p.Transform(m)
                    End Using
                    x += r.Width + 8
                    Dim kotak As RectangleF = p.GetBounds()
                    ' cat meleleh
                    Dim dx As Single = kotak.X + kotak.Width * 0.3F
                    Using tetes As New Pen(pink, 4)
                        Dim ujung As Single = kotak.Bottom + 6 + (i Mod 3) * 5
                        g.DrawLine(tetes, dx, kotak.Bottom - 8, dx, ujung)
                        g.FillEllipse(Brushes.DeepPink, dx - 3.5F, ujung - 3, 7, 8)
                    End Using
                    ' efek 3D
                    For d As Integer = 10 To 1 Step -1
                        Using bayang As GraphicsPath = DirectCast(p.Clone(), GraphicsPath)
                            Using geser As New Matrix()
                                geser.Translate(d, d)
                                bayang.Transform(geser)
                            End Using
                            Using kuas As New SolidBrush(Color.FromArgb(75 + d * 4, 0, 130))
                                g.FillPath(kuas, bayang)
                            End Using
                        End Using
                    Next
                    Using luar As New Pen(Color.White, 9), dalam As New Pen(Color.Black, 4)
                        luar.LineJoin = LineJoin.Round : dalam.LineJoin = LineJoin.Round
                        g.DrawPath(luar, p)
                        g.DrawPath(dalam, p)
                    End Using
                    Using isi As New LinearGradientBrush(kotak, Color.Yellow, pink, 90.0F)
                        g.FillPath(isi, p)
                    End Using
                End Using
            Next

            Bintang(g, 14, 20, 11, Brushes.Yellow)
            Bintang(g, x + 8, 100, 9, Brushes.DeepPink)
            Bintang(g, x + 250, 28, 14, Brushes.Cyan)

            Dim keadaan As GraphicsState = g.Save()
            g.TranslateTransform(x + 30, 46)
            g.RotateTransform(-5)
            Using p As New GraphicsPath(), tepi As New Pen(Color.Black, 6), isi As New SolidBrush(lime)
                p.AddString("DM SOLVER", impact, 0, 40.0F, New PointF(0, -12), StringFormat.GenericDefault)
                tepi.LineJoin = LineJoin.Round
                g.DrawPath(tepi, p)
                g.FillPath(isi, p)
            End Using
            Using font As New Font("Comic Sans MS", 10.0F, FontStyle.Bold Or FontStyle.Italic)
                g.DrawString("xX_ilmu resep never dies_Xx  \m/  rawr XD", font, Brushes.White, 6, 46)
            End Using
            g.Restore(keadaan)
        End Using
    End Sub

    Private Sub Bintang(g As Graphics, cx As Single, cy As Single, jari As Single, kuas As Brush)
        Dim titik(9) As PointF
        For i As Integer = 0 To 9
            Dim rad As Single = If(i Mod 2 = 0, jari, jari * 0.45F)
            Dim a As Double = Math.PI * i / 5 - Math.PI / 2
            titik(i) = New PointF(cx + CSng(Math.Cos(a)) * rad, cy + CSng(Math.Sin(a)) * rad)
        Next
        g.FillPolygon(kuas, titik)
    End Sub
End Class

Public Class FormLatihan
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub

    Private cJenis As New ComboBox()
    Private tResep, tBahas As TextBox
    Private tabel As New TableLayoutPanel()
    Private lSkor As New Label()
    Private acak As New Random()
    Private isian As New List(Of Control)
    Private kunci As New List(Of String)
    Private bahasan As String = ""
    Private benar, total As Integer
    Private dinilai As Boolean

    Public Sub New()
        Text = "Latihan Soal Ilmu Resep"
        ClientSize = New Size(1100, 680)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent

        Dim kiri As New Panel()
        kiri.Dock = DockStyle.Left : kiri.Width = 480 : kiri.Padding = New Padding(10)
        tResep = New TextBox()
        tResep.Multiline = True : tResep.ReadOnly = True : tResep.Dock = DockStyle.Top
        tResep.Height = 230 : tResep.BackColor = Color.White : tResep.Font = New Font("Consolas", 11.5F)
        tabel.Dock = DockStyle.Fill : tabel.ColumnCount = 2 : tabel.AutoScroll = True

        Dim menu As New FlowLayoutPanel()
        menu.Dock = DockStyle.Bottom : menu.AutoSize = True
        cJenis.DropDownStyle = ComboBoxStyle.DropDownList : cJenis.Width = 200
        cJenis.Items.AddRange(New Object() {"Acak", "Puyer (DM)", "Sirup (DM)", "Emulsi (PGA)", "Suspensi (PGS)"})
        cJenis.SelectedIndex = 0
        menu.Controls.Add(cJenis)
        Tombol(menu, "Soal Baru", AddressOf BuatSoal)
        Tombol(menu, "Cek Jawaban", AddressOf Periksa)
        Tombol(menu, "Pembahasan", AddressOf Bahas)
        lSkor.AutoSize = True : lSkor.Margin = New Padding(6, 10, 3, 3)
        menu.Controls.Add(lSkor)

        kiri.Controls.Add(tabel)
        kiri.Controls.Add(tResep)
        kiri.Controls.Add(menu)
        tBahas = New TextBox()
        tBahas.Multiline = True : tBahas.ReadOnly = True : tBahas.Dock = DockStyle.Fill
        tBahas.ScrollBars = ScrollBars.Both : tBahas.WordWrap = False
        tBahas.BackColor = Tema.Papan : tBahas.ForeColor = Color.White
        tBahas.Font = New Font("Consolas", 11.5F)
        Controls.Add(tBahas)
        Controls.Add(kiri)
        BuatSoal(Nothing, Nothing)
    End Sub

    Private Sub Tombol(wadah As Control, teks As String, aksi As EventHandler)
        Dim b As New Button()
        b.Text = teks : b.AutoSize = True : b.Height = 36
        AddHandler b.Click, aksi
        wadah.Controls.Add(b)
    End Sub
    Private Function F(v As Double) As String
        Return v.ToString("0.##")
    End Function

    Private Sub Tanya(soal As String, jawab As String)
        Dim l As New Label()
        l.Text = (kunci.Count + 1).ToString() & ". " & soal : l.AutoSize = True
        l.Margin = New Padding(3, 7, 3, 3)
        Dim c As Control
        If jawab = "YA" OrElse jawab = "TIDAK" Then
            Dim cb As New ComboBox()
            cb.DropDownStyle = ComboBoxStyle.DropDownList
            cb.Items.AddRange(New Object() {"YA", "TIDAK"})
            c = cb
        Else
            c = New TextBox()
        End If
        c.Width = 120
        tabel.Controls.Add(l) : tabel.Controls.Add(c)
        isian.Add(c) : kunci.Add(jawab)
    End Sub

    Private Sub BuatSoal(s As Object, e As EventArgs)
        tabel.Controls.Clear() : isian.Clear() : kunci.Clear()
        tBahas.Text = "Kerjakan dulu di buku, isi jawabanmu, lalu klik Cek Jawaban."
        dinilai = False
        Dim jenis As Integer = cJenis.SelectedIndex
        If jenis = 0 Then jenis = acak.Next(1, 5)
        Dim nama As String = (New String() {"Budi", "Sari", "Dimas", "Ayu", "Rizky", "Nisa"})(acak.Next(6))
        Dim o As New StringBuilder()
        Dim r As New StringBuilder()
        r.AppendLine("RESEP LATIHAN (fiktif)")
        r.AppendLine()
        o.AppendLine("PEMBAHASAN")
        o.AppendLine()
        If jenis <= 2 Then
            SoalDM(jenis = 2, nama, r, o)
        ElseIf jenis = 3 Then
            Dim i As Integer = acak.Next(3)
            Dim minyak As String = (New String() {"Ol. Iecoris Aselli", "Ol. Ricini", "Paraffin. Liq."})(i)
            Dim rasio As String = (New String() {"1/2", "1/3", "1"})(i)
            Dim berat As Double = acak.Next(3, 11) * 6
            Dim pga As Double = berat * (New Double() {0.5, 1.0 / 3.0, 1.0})(i)
            r.AppendLine("R/ " & minyak & "   " & F(berat) & " g")
            r.AppendLine("   Gummi Arabic.     q.s")
            r.AppendLine("   Aqua ad           200 ml")
            r.AppendLine("   m.f. emulsi")
            r.AppendLine("   S.t.d.d. C I")
            Tanya("PGA yang ditimbang (g)", F(pga))
            Tanya("Air korpus emulsi (ml)", F(pga * 1.5))
            o.AppendLine("1. PGA = " & rasio & " x berat minyak")
            o.AppendLine("       = " & rasio & " x " & F(berat) & " = " & F(pga) & " g")
            o.AppendLine("2. Air korpus = 1,5 x PGA")
            o.AppendLine("       = 1,5 x " & F(pga) & " = " & F(pga * 1.5) & " ml")
        Else
            Dim vol As Double = (New Double() {60, 100, 150, 200})(acak.Next(4))
            Dim pgs As Double = 0.02 * vol
            r.AppendLine("R/ Sulfadiazini      " & F(vol * 0.05) & " g")
            r.AppendLine("   PGS               q.s")
            r.AppendLine("   Aqua ad           " & F(vol) & " ml")
            r.AppendLine("   m.f. suspensi")
            r.AppendLine("   S.t.d.d. cth I")
            Tanya("PGS yang ditimbang (g)", F(pgs))
            Tanya("Air korpus (ml)", F(pgs * 7))
            o.AppendLine("1. Sulfadiazin obat keras, jadi PGS = 2% x volume")
            o.AppendLine("       = 2% x " & F(vol) & " = " & F(pgs) & " g")
            o.AppendLine("2. Air korpus = 7 x PGS")
            o.AppendLine("       = 7 x " & F(pgs) & " = " & F(pgs * 7) & " ml")
        End If
        tResep.Text = r.ToString()
        bahasan = o.ToString()
    End Sub

    Private Sub SoalDM(sirup As Boolean, nama As String, r As StringBuilder, o As StringBuilder)
        Dim k As Integer = acak.Next(5)
        Dim obat As String = (New String() {"Ephedrini HCl", "Aminophyllin.", "Diphenhydram. HCl", "Coffeini", "Papaverini HCl"})(k)
        Dim dm1 As Double = (New Double() {50, 500, 100, 500, 200})(k)
        Dim dmH As Double = (New Double() {150, 1500, 250, 1500, 600})(k)
        Dim umur As Integer = acak.Next(3, 16)
        Dim kali As Integer = acak.Next(2, 4)
        Dim faktor As Double = If(umur < 8, umur / (umur + 12), umur / 20)
        Dim maks1 As Double = faktor * dm1
        Dim maksH As Double = faktor * dmH
        Dim dosis, p1, pH As Double
        Do
            dosis = Math.Max(1, Math.Round(Math.Min(maks1, maksH / kali) * acak.Next(35, 121) / 100))
            p1 = dosis / maks1 * 100
            pH = dosis * kali / maksH * 100
        Loop While Math.Abs(p1 - 100) < 3 OrElse Math.Abs(pH - 100) < 3
        Dim signa As String = If(kali = 2, "S.b.d.d. ", "S.t.d.d. ")

        If sirup Then
            Dim vol As Double = (New Double() {60, 90, 120})(acak.Next(3))
            Dim sdk As Double = If(acak.Next(2) = 0, 5, 15)
            Dim perSendok As Boolean = (acak.Next(2) = 0)
            Dim jml As Double = If(perSendok, dosis, dosis * vol / sdk)
            r.AppendLine("R/ " & obat & "   " & F(jml) & " mg" & If(perSendok, If(sdk = 5, "/cth", "/C"), ""))
            r.AppendLine("   Sir. simplex      10 ml")
            r.AppendLine("   Aqua ad           " & F(vol) & " ml")
            r.AppendLine("   m.f. potio")
            r.AppendLine("   " & signa & If(sdk = 5, "cth I", "C I"))
            If perSendok Then
                o.AppendLine("Sudah tertulis per sendok, jadi dosis sekali = " & F(dosis) & " mg")
            Else
                o.AppendLine("Dosis sekali = (sendok / volume) x jumlah obat")
                o.AppendLine("   = (" & F(sdk) & " / " & F(vol) & ") x " & F(jml) & " = " & F(dosis) & " mg")
            End If
        Else
            Dim nomor As Integer = (New Integer() {6, 10, 12, 15})(acak.Next(4))
            Dim dtd As Boolean = (acak.Next(2) = 0)
            Dim jml As Double = If(dtd, dosis, dosis * nomor)
            Dim romawi As String = If(nomor = 6, "VI", If(nomor = 10, "X", If(nomor = 12, "XII", "XV")))
            r.AppendLine("R/ " & obat & "   " & F(jml) & " mg")
            r.AppendLine("   Sacch. Lactis     q.s")
            r.AppendLine("   m.f. pulv. " & If(dtd, "d.t.d. ", "") & "No. " & romawi)
            r.AppendLine("   " & signa & "pulv. I")
            If dtd Then
                o.AppendLine("Ada d.t.d, jadi 1 bungkus = " & F(dosis) & " mg (tidak dibagi)")
            Else
                o.AppendLine("Tanpa d.t.d, 1 bungkus = " & F(jml) & " / " & nomor.ToString() & " = " & F(dosis) & " mg")
            End If
        End If
        r.AppendLine()
        r.AppendLine("Pro : An. " & nama & " (" & umur.ToString() & " tahun)")
        r.AppendLine("DM dewasa: " & F(dm1) & " mg / " & F(dmH) & " mg")

        Dim rumus As String = If(umur < 8, "Young: n/(n+12) = " & umur.ToString() & "/" & (umur + 12).ToString(), "Dilling: n/20 = " & umur.ToString() & "/20")
        o.AppendLine("Dosis sehari = " & kali.ToString() & " x " & F(dosis) & " = " & F(dosis * kali) & " mg")
        o.AppendLine()
        o.AppendLine("Rumus " & rumus)
        o.AppendLine("DM 1x pasien     = " & F(faktor) & " x " & F(dm1) & " = " & F(maks1) & " mg")
        o.AppendLine("DM sehari pasien = " & F(faktor) & " x " & F(dmH) & " = " & F(maksH) & " mg")
        o.AppendLine()
        o.AppendLine("% 1x     = " & F(dosis) & " / " & F(maks1) & " x 100% = " & F(p1) & "%")
        o.AppendLine("% sehari = " & F(dosis * kali) & " / " & F(maksH) & " x 100% = " & F(pH) & "%")
        o.AppendLine()
        Dim lebih As Boolean = (p1 > 100 OrElse pH > 100)
        o.AppendLine(If(lebih, "KESIMPULAN: MELEBIHI DM, konfirmasi ke dokter.", "KESIMPULAN: tidak melebihi DM."))

        Tanya("DM 1x pasien (mg)", F(maks1))
        Tanya("DM sehari pasien (mg)", F(maksH))
        Tanya("Dosis sekali minum (mg)", F(dosis))
        Tanya("Dosis sehari (mg)", F(dosis * kali))
        Tanya("Persentase 1x (%)", F(p1))
        Tanya("Persentase sehari (%)", F(pH))
        Tanya("Melebihi DM?", If(lebih, "YA", "TIDAK"))
    End Sub

    Private Function Angka(teks As String, ByRef v As Double) As Boolean
        Return Double.TryParse(teks.Replace("%", "").Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v)
    End Function

    Private Sub Periksa(s As Object, e As EventArgs)
        Dim betul As Integer = 0
        For i As Integer = 0 To kunci.Count - 1
            Dim ok As Boolean = False
            Dim jwb, kc As Double
            If TypeOf isian(i) Is ComboBox Then
                ok = (isian(i).Text = kunci(i))
            ElseIf Angka(isian(i).Text, jwb) AndAlso Angka(kunci(i), kc) Then
                ok = Math.Abs(jwb - kc) <= Math.Max(0.05, kc * 0.02)
            End If
            isian(i).BackColor = If(ok, Color.FromArgb(187, 247, 208), Color.FromArgb(254, 202, 202))
            If ok Then betul += 1
        Next
        If Not dinilai Then
            benar += betul : total += kunci.Count : dinilai = True
            lSkor.Text = "Skor: " & benar.ToString() & " / " & total.ToString()
        End If
        tBahas.Text = "Benar " & betul.ToString() & " dari " & kunci.Count.ToString() & "." & Environment.NewLine &
            "Hijau = benar, merah = coba lagi. Klik Pembahasan untuk caranya."
    End Sub

    Private Sub Bahas(s As Object, e As EventArgs)
        dinilai = True
        tBahas.Text = bahasan
    End Sub
End Class

Public Class FormPK
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Public Hasil As String = ""
    Private panel As New TableLayoutPanel()
    Private cSoal As New ComboBox()
    Private kotak(4) As TextBox
    Private label(4) As Label
    Private tData As New TextBox()
    Private lData As New Label()

    Private isian As String()() = {
        New String() {"Dosis (mg)", "Vd (L)", "t1/2 (jam)", "Waktu t (jam)"},
        New String() {"Dosis IV (mg)", "Waktu t1 (jam)", "Kadar C1 (mg/L)", "Waktu t2 (jam)", "Kadar C2 (mg/L)"},
        New String() {"Dosis IV (mg), opsional"},
        New String() {"AUC oral", "Dosis oral (mg)", "AUC IV", "Dosis IV (mg)"},
        New String() {"Dosis (mg)", "F (0 sampai 1)", "Vd (L)", "ka (per jam)", "k (per jam)"},
        New String() {"Laju infus (mg/jam)", "k (per jam)", "Vd (L)", "Waktu t (jam), opsional"},
        New String() {"Dosis (mg)", "Vd (L)", "t1/2 (jam)", "Interval (jam)"},
        New String() {"pKa", "pH"},
        New String() {"pKa", "pH"}}

    Public Sub New()
        Text = "Farmakokinetik dan Biofarmasi (1 kompartemen)"
        ClientSize = New Size(480, 430)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        panel.Dock = DockStyle.Fill : panel.ColumnCount = 2 : panel.Padding = New Padding(10)
        Controls.Add(panel)
        cSoal.DropDownStyle = ComboBoxStyle.DropDownList : cSoal.Width = 440
        cSoal.Items.AddRange(New Object() {"IV bolus: kadar pada waktu t", "Dari 2 titik kadar: k, t1/2, Vd, Cl", "AUC cara trapesium", "Bioavailabilitas absolut (F)", "Oral: tmax dan Cmax", "Infus: Css dan dosis muatan", "Dosis berulang IV bolus (steady state)", "Ionisasi asam lemah", "Ionisasi basa lemah"})
        panel.Controls.Add(cSoal) : panel.SetColumnSpan(cSoal, 2)
        For i As Integer = 0 To 4
            label(i) = New Label() : label(i).AutoSize = True : label(i).Margin = New Padding(3, 7, 3, 3)
            kotak(i) = New TextBox() : kotak(i).Width = 200
            panel.Controls.Add(label(i)) : panel.Controls.Add(kotak(i))
        Next
        lData.Text = "Data: waktu; kadar" & Environment.NewLine & "(1 baris per titik)" : lData.AutoSize = True
        tData.Multiline = True : tData.Width = 200 : tData.Height = 120 : tData.ScrollBars = ScrollBars.Vertical
        panel.Controls.Add(lData) : panel.Controls.Add(tData)
        Dim b As New Button()
        b.Text = "HITUNG" : b.Width = 440 : b.Height = 36
        AddHandler b.Click, AddressOf Hitung
        panel.Controls.Add(b) : panel.SetColumnSpan(b, 2)
        AddHandler cSoal.SelectedIndexChanged, AddressOf Ganti
        cSoal.SelectedIndex = 0
    End Sub

    Private Sub Ganti(s As Object, e As EventArgs)
        Dim nama As String() = isian(cSoal.SelectedIndex)
        For i As Integer = 0 To 4
            Dim ada As Boolean = (i < nama.Length)
            label(i).Visible = ada : kotak(i).Visible = ada : kotak(i).Text = ""
            If ada Then label(i).Text = nama(i)
        Next
        lData.Visible = (cSoal.SelectedIndex = 2) : tData.Visible = lData.Visible
    End Sub

    Private Function Num(teks As String, nama As String) As Double
        Dim v As Double
        If Not Double.TryParse(teks.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) Then
            Throw New ApplicationException(nama & " harus berupa angka.")
        End If
        If v = 0 AndAlso Not (nama.StartsWith("Waktu") OrElse nama = "Kadar") Then Throw New ApplicationException(nama & " tidak boleh 0.")
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.####")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Try
            Dim m As Integer = cSoal.SelectedIndex
            Dim x(4) As Double
            For i As Integer = 0 To isian(m).Length - 1
                If kotak(i).Text.Trim() = "" AndAlso isian(m)(i).EndsWith("opsional") Then Continue For
                x(i) = Num(kotak(i).Text, isian(m)(i))
            Next
            Dim o As New StringBuilder()
            o.AppendLine("== " & cSoal.Text.ToUpper() & " ==")
            o.AppendLine("DIKETAHUI")
            For i As Integer = 0 To isian(m).Length - 1
                If kotak(i).Text <> "" Then o.AppendLine("   " & isian(m)(i) & " = " & kotak(i).Text)
            Next
            o.AppendLine()
            o.AppendLine("JAWAB")
            Select Case m
                Case 0
                    Dim k As Double = 0.693 / x(2)
                    Dim c0 As Double = x(0) / x(1)
                    Tema.Pecahan(o, "1. k = ", "0,693", "t_{1/2}", " = " & F(k) & " per jam")
                    Tema.Pecahan(o, "2. C_{0} = ", "Dosis", "V_{d}", " = " & F(c0) & " mg/L")
                    o.AppendLine("   3. C_{t} = C_{0} " & ChrW(&HD7) & " e^{" & ChrW(&H2212) & "k" & ChrW(&HB7) & "t} = " & F(c0 * Math.Exp(-k * x(3))) & " mg/L")
                    o.AppendLine("   4. Cl = k " & ChrW(&HD7) & " V_{d} = " & F(k * x(1)) & " L/jam")
                Case 1
                    If x(3) <= x(1) OrElse x(4) <= 0 OrElse x(4) >= x(2) Then Throw New ApplicationException("Syarat: t2 > t1 dan C2 di antara 0 dan C1.")
                    Dim k As Double = Math.Log(x(2) / x(4)) / (x(3) - x(1))
                    Dim c0 As Double = x(2) * Math.Exp(k * x(1))
                    Tema.Pecahan(o, "1. k = ", "ln(C_{1}) " & ChrW(&H2212) & " ln(C_{2})", "t_{2} " & ChrW(&H2212) & " t_{1}", " = " & F(k) & " per jam")
                    Tema.Pecahan(o, "2. t_{1/2} = ", "0,693", "k", " = " & F(0.693 / k) & " jam")
                    o.AppendLine("   3. C_{0} = C_{1} " & ChrW(&HD7) & " e^{k" & ChrW(&HB7) & "t_{1}} = " & F(c0) & " mg/L")
                    Tema.Pecahan(o, "4. V_{d} = ", "Dosis", "C_{0}", " = " & F(x(0) / c0) & " L")
                    o.AppendLine("   5. Cl = k " & ChrW(&HD7) & " V_{d} = " & F(k * x(0) / c0) & " L/jam")
                Case 2
                    Dim t0, c0, auc As Double
                    Dim n As Integer = 0
                    For Each brs As String In tData.Lines
                        If brs.Trim() = "" Then Continue For
                        Dim d() As String = brs.Split(";"c)
                        If d.Length <> 2 Then Throw New ApplicationException("Format data: waktu; kadar")
                        Dim t As Double = Num(d(0), "Waktu")
                        Dim c As Double = Num(d(1), "Kadar")
                        If n > 0 Then
                            If t <= t0 Then Throw New ApplicationException("Waktu harus berurutan naik.")
                            Dim luas As Double = (c0 + c) / 2 * (t - t0)
                            auc += luas
                            o.AppendLine("   (" & F(c0) & " + " & F(c) & ")/2 x (" & F(t) & " - " & F(t0) & ") = " & F(luas))
                        End If
                        t0 = t : c0 = c : n += 1
                    Next
                    If n < 2 Then Throw New ApplicationException("Isi minimal 2 titik.")
                    o.AppendLine("AUC sampai titik terakhir = " & F(auc) & " mg.jam/L")
                    o.AppendLine("(belum termasuk ekstrapolasi Clast/k)")
                    If x(0) > 0 AndAlso auc > 0 Then Tema.Pecahan(o, "Cl = ", "Dosis", "AUC", " = " & F(x(0) / auc) & " L/jam")
                Case 3
                    Dim fa As Double = (x(0) / x(1)) / (x(2) / x(3))
                    Tema.Pecahan(o, "F = ", "AUC_{oral} " & ChrW(&HD7) & " Dosis_{IV}", "AUC_{IV} " & ChrW(&HD7) & " Dosis_{oral}", " = " & F(fa) & " = " & F(fa * 100) & "%")
                Case 4
                    If x(1) > 1 OrElse x(3) = x(4) Then Throw New ApplicationException("F maksimal 1, dan ka tidak boleh sama dengan k.")
                    Dim tm As Double = Math.Log(x(3) / x(4)) / (x(3) - x(4))
                    Dim cm As Double = x(1) * x(0) * x(3) / (x(2) * (x(3) - x(4))) * (Math.Exp(-x(4) * tm) - Math.Exp(-x(3) * tm))
                    Tema.Pecahan(o, "1. t_{max} = ", "ln(k_{a}) " & ChrW(&H2212) & " ln(k)", "k_{a} " & ChrW(&H2212) & " k", " = " & F(tm) & " jam")
                    Tema.Pecahan(o, "2. C_{max} = ", "F" & ChrW(&HB7) & "D" & ChrW(&HB7) & "k_{a}", "V_{d}(k_{a} " & ChrW(&H2212) & " k)", " " & ChrW(&HD7) & " (e^{" & ChrW(&H2212) & "k" & ChrW(&HB7) & "t_{max}} " & ChrW(&H2212) & " e^{" & ChrW(&H2212) & "k_{a}" & ChrW(&HB7) & "t_{max}}) = " & F(cm) & " mg/L")
                Case 5
                    Dim css As Double = x(0) / (x(1) * x(2))
                    Tema.Pecahan(o, "1. C_{ss} = ", "R", "k " & ChrW(&HD7) & " V_{d}", " = " & F(css) & " mg/L")
                    o.AppendLine("   2. Dosis muatan = C_{ss} " & ChrW(&HD7) & " V_{d} = " & F(css * x(2)) & " mg")
                    If x(3) > 0 Then o.AppendLine("   3. C_{t} (tanpa muatan) = C_{ss}(1 " & ChrW(&H2212) & " e^{" & ChrW(&H2212) & "k" & ChrW(&HB7) & "t}) = " & F(css * (1 - Math.Exp(-x(1) * x(3)))) & " mg/L")
                Case 6
                    Dim k As Double = 0.693 / x(2)
                    Dim akum As Double = 1 / (1 - Math.Exp(-k * x(3)))
                    Dim cmax As Double = x(0) / x(1) * akum
                    Tema.Pecahan(o, "1. k = ", "0,693", "t_{1/2}", " = " & F(k) & " per jam")
                    Tema.Pecahan(o, "2. R = ", "1", "1 " & ChrW(&H2212) & " e^{" & ChrW(&H2212) & "k" & ChrW(&HB7) & ChrW(&H3C4) & "}", " = " & F(akum) & "  (faktor akumulasi)")
                    Tema.Pecahan(o, "3. C_{max,ss} = ", "D", "V_{d}", " " & ChrW(&HD7) & " R = " & F(cmax) & " mg/L")
                    o.AppendLine("   4. C_{min,ss} = C_{max,ss} " & ChrW(&HD7) & " e^{" & ChrW(&H2212) & "k" & ChrW(&HB7) & ChrW(&H3C4) & "} = " & F(cmax * Math.Exp(-k * x(3))) & " mg/L")
                    Tema.Pecahan(o, "5. C_{av,ss}  = ", "D", "V_{d}" & ChrW(&HB7) & "k" & ChrW(&HB7) & ChrW(&H3C4), " = " & F(x(0) / (x(1) * k * x(3))) & " mg/L")
                Case Else
                    Dim pangkat As Double = If(m = 7, x(0) - x(1), x(1) - x(0))
                    Dim ion As Double = 100 / (1 + Math.Pow(10, pangkat))
                    Tema.Pecahan(o, "% ion = ", "100", "1 + 10^{" & If(m = 7, "pK_{a} " & ChrW(&H2212) & " pH", "pH " & ChrW(&H2212) & " pK_{a}") & "}", " = " & F(ion) & "%")
                    o.AppendLine("   % tak terion = " & F(100 - ion) & "% (bentuk yang mudah menembus membran)")
            End Select
            Hasil = o.ToString()
            DialogResult = DialogResult.OK
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub
End Class

Public Class GrafikSemilog
    Inherits Panel
    Public T As New List(Of Double)
    Public C As New List(Of Double)
    Public A, B As Double

    Public Sub New()
        BackColor = Color.White : DoubleBuffered = True : ResizeRedraw = True
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If T.Count < 2 Then Return
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim xMax As Double = 0, lo As Double = Double.MaxValue, hi As Double = Double.MinValue
        For i As Integer = 0 To T.Count - 1
            xMax = Math.Max(xMax, T(i))
            lo = Math.Min(lo, Math.Log10(C(i)))
            hi = Math.Max(hi, Math.Log10(C(i)))
        Next
        xMax *= 1.05
        lo = Math.Floor(Math.Min(lo, A + B * xMax))
        hi = Math.Ceiling(Math.Max(hi, A))
        If hi <= lo Then hi = lo + 1
        Dim w As Double = Width - 80, h As Double = Height - 70
        Dim px As Func(Of Double, Single) = Function(v) CSng(60 + v / xMax * w)
        Dim py As Func(Of Double, Single) = Function(v) CSng(20 + (hi - v) / (hi - lo) * h)

        For dek As Integer = CInt(lo) To CInt(hi)
            For Each m As Integer In New Integer() {1, 2, 5}
                Dim y As Double = dek + Math.Log10(m)
                If y > hi Then Continue For
                g.DrawLine(Pens.Gainsboro, px(0), py(y), px(xMax), py(y))
                g.DrawString((m * Math.Pow(10, dek)).ToString("0.####"), Font, Brushes.Black, 8, py(y) - 8)
            Next
        Next
        For i As Integer = 0 To 5
            Dim v As Double = xMax * i / 5
            g.DrawLine(Pens.Gainsboro, px(v), py(hi), px(v), py(lo))
            g.DrawString(v.ToString("0.#"), Font, Brushes.Black, px(v) - 8, py(lo) + 4)
        Next
        g.DrawRectangle(Pens.Black, px(0), py(hi), CSng(w), CSng(h))
        Using pena As New Pen(Tema.Utama, 2.5F)
            g.DrawLine(pena, px(0), py(A), px(xMax), py(A + B * xMax))
        End Using
        For i As Integer = 0 To T.Count - 1
            g.FillEllipse(Brushes.DeepPink, px(T(i)) - 5, py(Math.Log10(C(i))) - 5, 10, 10)
        Next
        g.DrawString("Kadar (skala log)  vs  waktu (jam)", Font, Brushes.Black, 60, Height - 24)
    End Sub
End Class

Public Class FormSemilog
    Inherits Form
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Tema.Terapkan(Me)
    End Sub
    Private tData, tDosis As TextBox
    Private tHasil As RichTextBox
    Private grafik As New GrafikSemilog()

    Public Sub New()
        Text = "Regresi semilog"
        ClientSize = New Size(1050, 620)
        Font = New Font("Segoe UI", 9.5F)
        StartPosition = FormStartPosition.CenterParent
        Dim kiri As New Panel()
        kiri.Dock = DockStyle.Left : kiri.Width = 430 : kiri.Padding = New Padding(10)
        tData = New TextBox()
        tData.Multiline = True : tData.Height = 120 : tData.Dock = DockStyle.Top : tData.ScrollBars = ScrollBars.Vertical
        tData.Text = "1; 8" & Environment.NewLine & "3; 5,66" & Environment.NewLine & "5; 4"
        tDosis = New TextBox() : tDosis.Dock = DockStyle.Top
        Dim b As New Button()
        b.Text = "HITUNG" : b.Dock = DockStyle.Top : b.Height = 40
        AddHandler b.Click, AddressOf Hitung
        tHasil = New RichTextBox()
        tHasil.ReadOnly = True : tHasil.Dock = DockStyle.Fill
        tHasil.ScrollBars = RichTextBoxScrollBars.Both : tHasil.WordWrap = False
        tHasil.BorderStyle = BorderStyle.None
        tHasil.Font = New Font("Consolas", 10.5F)
        tHasil.BackColor = Tema.Papan : tHasil.ForeColor = Color.White
        kiri.Controls.Add(tHasil)
        kiri.Controls.Add(b)
        kiri.Controls.Add(tDosis)
        kiri.Controls.Add(Judul("Dosis IV (mg), opsional"))
        kiri.Controls.Add(tData)
        kiri.Controls.Add(Judul("Data: waktu (jam); kadar (mg/L)"))
        grafik.Dock = DockStyle.Fill
        Controls.Add(grafik)
        Controls.Add(kiri)
    End Sub
    Private Function Judul(teks As String) As Label
        Dim l As New Label()
        l.Text = teks : l.Dock = DockStyle.Top : l.Height = 22
        Return l
    End Function
    Private Function Num(teks As String) As Double
        Dim v As Double
        If Not Double.TryParse(teks.Trim().Replace(",", "."), Globalization.NumberStyles.AllowDecimalPoint, Globalization.CultureInfo.InvariantCulture, v) Then
            Throw New ApplicationException("Ada angka yang tidak valid: " & teks)
        End If
        Return v
    End Function
    Private Function F(v As Double) As String
        Return v.ToString("0.####")
    End Function

    Private Sub Hitung(s As Object, e As EventArgs)
        Try
            Dim waktu As New List(Of Double)
            Dim kadar As New List(Of Double)
            Dim sx, sy, sxy, sxx, syy As Double
            Dim o As New StringBuilder()
            o.AppendLine("LANGKAH 1 - ubah kadar ke log")
            o.AppendLine("       t        C    log C")
            For Each brs As String In tData.Lines
                If brs.Trim() = "" Then Continue For
                Dim d() As String = brs.Split(";"c)
                If d.Length <> 2 Then Throw New ApplicationException("Format data: waktu; kadar")
                Dim x As Double = Num(d(0))
                Dim k0 As Double = Num(d(1))
                If k0 <= 0 Then Throw New ApplicationException("Kadar harus lebih dari 0.")
                Dim y As Double = Math.Log10(k0)
                waktu.Add(x) : kadar.Add(k0)
                sx += x : sy += y : sxy += x * y : sxx += x * x : syy += y * y
                o.AppendLine(String.Format("{0,8} {1,8} {2,8}", F(x), F(k0), F(y)))
            Next
            Dim n As Integer = waktu.Count
            Dim penyebut As Double = n * sxx - sx * sx
            If n < 2 OrElse penyebut <= 0.000000001 Then Throw New ApplicationException("Isi minimal 2 titik dengan waktu berbeda.")
            Dim b As Double = (n * sxy - sx * sy) / penyebut
            If b >= 0 Then Throw New ApplicationException("Kadar harus cenderung turun (fase eliminasi).")
            Dim a As Double = (sy - b * sx) / n
            Dim k As Double = -2.303 * b
            Dim r2 As Double = Math.Pow(n * sxy - sx * sy, 2) / (penyebut * (n * syy - sy * sy))
            Dim c0 As Double = Math.Pow(10, a)

            o.AppendLine()
            o.AppendLine("LANGKAH 2 - jumlahkan (n = " & n.ToString() & ")")
            o.AppendLine("   " & ChrW(&H2211) & "x = " & F(sx) & "   " & ChrW(&H2211) & "y = " & F(sy))
            o.AppendLine("   " & ChrW(&H2211) & "xy = " & F(sxy) & "  " & ChrW(&H2211) & "x^{2} = " & F(sxx))
            o.AppendLine("LANGKAH 3 - gradien")
            Tema.Pecahan(o, "b = ", "n" & ChrW(&HB7) & ChrW(&H2211) & "xy " & ChrW(&H2212) & " " & ChrW(&H2211) & "x" & ChrW(&HB7) & ChrW(&H2211) & "y", "n" & ChrW(&HB7) & ChrW(&H2211) & "x^{2} " & ChrW(&H2212) & " (" & ChrW(&H2211) & "x)^{2}", " = " & F(b))
            Tema.Pecahan(o, "a = ", ChrW(&H2211) & "y " & ChrW(&H2212) & " b" & ChrW(&HB7) & ChrW(&H2211) & "x", "n", " = " & F(a))
            o.AppendLine("   r^{2} = " & F(r2))
            o.AppendLine("LANGKAH 4 - parameter")
            o.AppendLine("   k    = " & ChrW(&H2212) & "2,303 " & ChrW(&HD7) & " b = " & F(k) & " per jam")
            Tema.Pecahan(o, "t_{1/2} = ", "0,693", "k", " = " & F(0.693 / k) & " jam")
            o.AppendLine("   C_{0}   = antilog a = " & F(c0) & " mg/L")
            If tDosis.Text.Trim() <> "" Then
                Dim vd As Double = Num(tDosis.Text) / c0
                Tema.Pecahan(o, "V_{d}   = ", "Dosis", "C_{0}", " = " & F(vd) & " L")
                o.AppendLine("   Cl   = k " & ChrW(&HD7) & " V_{d} = " & F(k * vd) & " L/jam")
            End If
            Tema.SetRumus(tHasil, o.ToString())
            grafik.T = waktu : grafik.C = kadar : grafik.A = a : grafik.B = b
            grafik.Invalidate()
        Catch ex As ApplicationException
            MessageBox.Show(ex.Message, "Periksa input")
        End Try
    End Sub
End Class

Module Program
    <STAThread()>
    Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New FormDM())
    End Sub
End Module
