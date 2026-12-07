<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormReservasiWizard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        btnLogout = New Button()
        btnMenuAkun = New Button()
        btnMenuRiwayat = New Button()
        btnMenuReservasiPelanggan = New Button()
        btnMenuProfil = New Button()
        btnMenuTracking = New Button()
        btnMenuDashboard = New Button()
        Label1 = New Label()
        Panel2 = New Panel()
        Label2 = New Label()
        Panel3 = New Panel()
        txtRingkasan = New TextBox()
        Label10 = New Label()
        dtpCheckOut = New DateTimePicker()
        Label9 = New Label()
        dtpCheckIn = New DateTimePicker()
        Label8 = New Label()
        lblStep3 = New Label()
        lblTotal2 = New Label()
        dgvLayanan = New DataGridView()
        lblStep2 = New Label()
        btnNext1 = New Button()
        chkPickup = New CheckBox()
        cmbKucing = New ComboBox()
        Label7 = New Label()
        txtCatatan = New TextBox()
        Label6 = New Label()
        txtAlamat = New TextBox()
        Label5 = New Label()
        txtTelepon = New TextBox()
        Label4 = New Label()
        txtNamaPemesan = New TextBox()
        Label3 = New Label()
        lblStep1 = New Label()
        pnlCard = New Panel()
        btnAjukan = New Button()
        btnBack3 = New Button()
        btnBack2 = New Button()
        btnNext2 = New Button()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvLayanan, ComponentModel.ISupportInitialize).BeginInit()
        pnlCard.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SeaShell
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnMenuAkun)
        Panel1.Controls.Add(btnMenuRiwayat)
        Panel1.Controls.Add(btnMenuReservasiPelanggan)
        Panel1.Controls.Add(btnMenuProfil)
        Panel1.Controls.Add(btnMenuTracking)
        Panel1.Controls.Add(btnMenuDashboard)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(10, 10)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(246, 638)
        Panel1.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Plum
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.SeaShell
        btnLogout.Location = New Point(38, 520)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(165, 37)
        btnLogout.TabIndex = 8
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnMenuAkun
        ' 
        btnMenuAkun.BackColor = Color.Plum
        btnMenuAkun.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuAkun.ForeColor = Color.SeaShell
        btnMenuAkun.Location = New Point(38, 460)
        btnMenuAkun.Margin = New Padding(2)
        btnMenuAkun.Name = "btnMenuAkun"
        btnMenuAkun.Size = New Size(165, 37)
        btnMenuAkun.TabIndex = 7
        btnMenuAkun.Text = "Akun Saya"
        btnMenuAkun.UseVisualStyleBackColor = False
        ' 
        ' btnMenuRiwayat
        ' 
        btnMenuRiwayat.BackColor = Color.Plum
        btnMenuRiwayat.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuRiwayat.ForeColor = Color.SeaShell
        btnMenuRiwayat.Location = New Point(38, 400)
        btnMenuRiwayat.Margin = New Padding(2)
        btnMenuRiwayat.Name = "btnMenuRiwayat"
        btnMenuRiwayat.Size = New Size(165, 37)
        btnMenuRiwayat.TabIndex = 6
        btnMenuRiwayat.Text = "Riwayat"
        btnMenuRiwayat.UseVisualStyleBackColor = False
        ' 
        ' btnMenuReservasiPelanggan
        ' 
        btnMenuReservasiPelanggan.BackColor = Color.Plum
        btnMenuReservasiPelanggan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuReservasiPelanggan.ForeColor = Color.DarkOliveGreen
        btnMenuReservasiPelanggan.Location = New Point(38, 340)
        btnMenuReservasiPelanggan.Margin = New Padding(2)
        btnMenuReservasiPelanggan.Name = "btnMenuReservasiPelanggan"
        btnMenuReservasiPelanggan.Size = New Size(165, 37)
        btnMenuReservasiPelanggan.TabIndex = 5
        btnMenuReservasiPelanggan.Text = "Reservasi"
        btnMenuReservasiPelanggan.UseVisualStyleBackColor = False
        ' 
        ' btnMenuProfil
        ' 
        btnMenuProfil.BackColor = Color.Plum
        btnMenuProfil.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuProfil.ForeColor = Color.SeaShell
        btnMenuProfil.Location = New Point(38, 220)
        btnMenuProfil.Margin = New Padding(2)
        btnMenuProfil.Name = "btnMenuProfil"
        btnMenuProfil.Size = New Size(165, 37)
        btnMenuProfil.TabIndex = 3
        btnMenuProfil.Text = "Profil Kucing"
        btnMenuProfil.UseVisualStyleBackColor = False
        ' 
        ' btnMenuTracking
        ' 
        btnMenuTracking.BackColor = Color.Plum
        btnMenuTracking.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuTracking.ForeColor = Color.SeaShell
        btnMenuTracking.Location = New Point(38, 280)
        btnMenuTracking.Margin = New Padding(2)
        btnMenuTracking.Name = "btnMenuTracking"
        btnMenuTracking.Size = New Size(165, 37)
        btnMenuTracking.TabIndex = 4
        btnMenuTracking.Text = "Pet Tracking"
        btnMenuTracking.UseVisualStyleBackColor = False
        ' 
        ' btnMenuDashboard
        ' 
        btnMenuDashboard.BackColor = Color.Plum
        btnMenuDashboard.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuDashboard.ForeColor = Color.SeaShell
        btnMenuDashboard.Location = New Point(38, 160)
        btnMenuDashboard.Margin = New Padding(2)
        btnMenuDashboard.Name = "btnMenuDashboard"
        btnMenuDashboard.Size = New Size(165, 37)
        btnMenuDashboard.TabIndex = 2
        btnMenuDashboard.Text = "Dashboard"
        btnMenuDashboard.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Snap ITC", 36F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Plum
        Label1.Location = New Point(29, 50)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(181, 77)
        Label1.TabIndex = 1
        Label1.Text = "OMI"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightGoldenrodYellow
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(256, 10)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(890, 84)
        Panel2.TabIndex = 9
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DarkOliveGreen
        Label2.Location = New Point(16, 16)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(167, 46)
        Label2.TabIndex = 10
        Label2.Text = "Reservasi"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Thistle
        Panel3.Controls.Add(txtRingkasan)
        Panel3.Controls.Add(Label10)
        Panel3.Controls.Add(dtpCheckOut)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(dtpCheckIn)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(lblStep3)
        Panel3.Controls.Add(lblTotal2)
        Panel3.Controls.Add(dgvLayanan)
        Panel3.Controls.Add(lblStep2)
        Panel3.Controls.Add(btnNext1)
        Panel3.Controls.Add(chkPickup)
        Panel3.Controls.Add(cmbKucing)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(txtCatatan)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(txtAlamat)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(txtTelepon)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(txtNamaPemesan)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(lblStep1)
        Panel3.Controls.Add(pnlCard)
        Panel3.Location = New Point(256, 94)
        Panel3.Margin = New Padding(2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(890, 554)
        Panel3.TabIndex = 11
        ' 
        ' txtRingkasan
        ' 
        txtRingkasan.BackColor = Color.White
        txtRingkasan.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtRingkasan.ForeColor = Color.DarkOliveGreen
        txtRingkasan.Location = New Point(320, 88)
        txtRingkasan.Name = "txtRingkasan"
        txtRingkasan.Size = New Size(540, 30)
        txtRingkasan.TabIndex = 37
        ' 
        ' Label10
        ' 
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.DarkOliveGreen
        Label10.Location = New Point(320, 60)
        Label10.Name = "Label10"
        Label10.Size = New Size(200, 23)
        Label10.TabIndex = 36
        Label10.Text = "Ringkasan"
        ' 
        ' dtpCheckOut
        ' 
        dtpCheckOut.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpCheckOut.Location = New Point(24, 158)
        dtpCheckOut.Name = "dtpCheckOut"
        dtpCheckOut.Size = New Size(260, 30)
        dtpCheckOut.TabIndex = 35
        ' 
        ' Label9
        ' 
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.DarkOliveGreen
        Label9.Location = New Point(24, 130)
        Label9.Name = "Label9"
        Label9.Size = New Size(200, 23)
        Label9.TabIndex = 34
        Label9.Text = "Check Out"
        ' 
        ' dtpCheckIn
        ' 
        dtpCheckIn.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpCheckIn.Location = New Point(24, 88)
        dtpCheckIn.Name = "dtpCheckIn"
        dtpCheckIn.Size = New Size(260, 30)
        dtpCheckIn.TabIndex = 33
        ' 
        ' Label8
        ' 
        Label8.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.DarkOliveGreen
        Label8.Location = New Point(24, 60)
        Label8.Name = "Label8"
        Label8.Size = New Size(200, 23)
        Label8.TabIndex = 32
        Label8.Text = "Check In"
        ' 
        ' lblStep3
        ' 
        lblStep3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStep3.ForeColor = Color.DarkOliveGreen
        lblStep3.Location = New Point(24, 18)
        lblStep3.Name = "lblStep3"
        lblStep3.Size = New Size(500, 23)
        lblStep3.TabIndex = 31
        lblStep3.Text = "Langkah 3 / 3 - Konfirmasi"
        ' 
        ' lblTotal2
        ' 
        lblTotal2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal2.ForeColor = Color.DarkOliveGreen
        lblTotal2.Location = New Point(590, 70)
        lblTotal2.Name = "lblTotal2"
        lblTotal2.Size = New Size(270, 30)
        lblTotal2.TabIndex = 28
        lblTotal2.Text = "Total: Rp 0"
        ' 
        ' dgvLayanan
        ' 
        dgvLayanan.AllowUserToAddRows = False
        dgvLayanan.AllowUserToDeleteRows = False
        dgvLayanan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLayanan.BackgroundColor = Color.Thistle
        dgvLayanan.ColumnHeadersHeight = 29
        dgvLayanan.Location = New Point(24, 58)
        dgvLayanan.Name = "dgvLayanan"
        dgvLayanan.ReadOnly = True
        dgvLayanan.RowHeadersVisible = False
        dgvLayanan.RowHeadersWidth = 51
        dgvLayanan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLayanan.Size = New Size(540, 380)
        dgvLayanan.TabIndex = 27
        ' 
        ' lblStep2
        ' 
        lblStep2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStep2.ForeColor = Color.DarkOliveGreen
        lblStep2.Location = New Point(24, 18)
        lblStep2.Name = "lblStep2"
        lblStep2.Size = New Size(500, 23)
        lblStep2.TabIndex = 26
        lblStep2.Text = "Langkah 2 / 3 - Paket Layanan"
        ' 
        ' btnNext1
        ' 
        btnNext1.BackColor = Color.LightGoldenrodYellow
        btnNext1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNext1.ForeColor = Color.DarkOliveGreen
        btnNext1.Location = New Point(700, 480)
        btnNext1.Margin = New Padding(2)
        btnNext1.Name = "btnNext1"
        btnNext1.Size = New Size(160, 40)
        btnNext1.TabIndex = 25
        btnNext1.Text = "Selanjutnya"
        btnNext1.UseVisualStyleBackColor = False
        ' 
        ' chkPickup
        ' 
        chkPickup.AutoSize = True
        chkPickup.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkPickup.ForeColor = Color.DarkOliveGreen
        chkPickup.Location = New Point(600, 130)
        chkPickup.Name = "chkPickup"
        chkPickup.Size = New Size(175, 24)
        chkPickup.TabIndex = 24
        chkPickup.Text = "Butuh Antar Jemput"
        chkPickup.UseVisualStyleBackColor = True
        ' 
        ' cmbKucing
        ' 
        cmbKucing.BackColor = Color.White
        cmbKucing.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbKucing.ForeColor = Color.DarkOliveGreen
        cmbKucing.Location = New Point(600, 86)
        cmbKucing.Name = "cmbKucing"
        cmbKucing.Size = New Size(260, 31)
        cmbKucing.TabIndex = 23
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.DarkOliveGreen
        Label7.Location = New Point(600, 58)
        Label7.Name = "Label7"
        Label7.Size = New Size(250, 23)
        Label7.TabIndex = 22
        Label7.Text = "Pilih Kucing"
        ' 
        ' txtCatatan
        ' 
        txtCatatan.BackColor = Color.White
        txtCatatan.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCatatan.ForeColor = Color.DarkOliveGreen
        txtCatatan.Location = New Point(24, 320)
        txtCatatan.Name = "txtCatatan"
        txtCatatan.Size = New Size(540, 30)
        txtCatatan.TabIndex = 21
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.DarkOliveGreen
        Label6.Location = New Point(24, 292)
        Label6.Name = "Label6"
        Label6.Size = New Size(250, 23)
        Label6.TabIndex = 20
        Label6.Text = "Catatan Kesehatan"
        ' 
        ' txtAlamat
        ' 
        txtAlamat.BackColor = Color.White
        txtAlamat.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAlamat.ForeColor = Color.DarkOliveGreen
        txtAlamat.Location = New Point(24, 222)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(540, 30)
        txtAlamat.TabIndex = 19
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.DarkOliveGreen
        Label5.Location = New Point(24, 194)
        Label5.Name = "Label5"
        Label5.Size = New Size(250, 23)
        Label5.TabIndex = 18
        Label5.Text = "Alamat"
        ' 
        ' txtTelepon
        ' 
        txtTelepon.BackColor = Color.White
        txtTelepon.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTelepon.ForeColor = Color.DarkOliveGreen
        txtTelepon.Location = New Point(24, 154)
        txtTelepon.Name = "txtTelepon"
        txtTelepon.Size = New Size(250, 30)
        txtTelepon.TabIndex = 17
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.DarkOliveGreen
        Label4.Location = New Point(24, 126)
        Label4.Name = "Label4"
        Label4.Size = New Size(250, 23)
        Label4.TabIndex = 16
        Label4.Text = "No. Telepon"
        ' 
        ' txtNamaPemesan
        ' 
        txtNamaPemesan.BackColor = Color.White
        txtNamaPemesan.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNamaPemesan.ForeColor = Color.DarkOliveGreen
        txtNamaPemesan.Location = New Point(24, 86)
        txtNamaPemesan.Name = "txtNamaPemesan"
        txtNamaPemesan.Size = New Size(400, 30)
        txtNamaPemesan.TabIndex = 15
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.DarkOliveGreen
        Label3.Location = New Point(24, 58)
        Label3.Name = "Label3"
        Label3.Size = New Size(250, 23)
        Label3.TabIndex = 14
        Label3.Text = "Nama Pemesan"
        ' 
        ' lblStep1
        ' 
        lblStep1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStep1.ForeColor = Color.DarkOliveGreen
        lblStep1.Location = New Point(24, 18)
        lblStep1.Name = "lblStep1"
        lblStep1.Size = New Size(500, 23)
        lblStep1.TabIndex = 13
        lblStep1.Text = "Langkah 1 / 3 - Data Pemesan"
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.White
        pnlCard.BorderStyle = BorderStyle.FixedSingle
        pnlCard.Controls.Add(btnAjukan)
        pnlCard.Controls.Add(btnBack3)
        pnlCard.Controls.Add(btnBack2)
        pnlCard.Controls.Add(btnNext2)
        pnlCard.Location = New Point(16, 16)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(858, 522)
        pnlCard.TabIndex = 12
        ' 
        ' btnAjukan
        ' 
        btnAjukan.BackColor = Color.MediumVioletRed
        btnAjukan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjukan.ForeColor = Color.SeaShell
        btnAjukan.Location = New Point(683, 463)
        btnAjukan.Margin = New Padding(2)
        btnAjukan.Name = "btnAjukan"
        btnAjukan.Size = New Size(160, 40)
        btnAjukan.TabIndex = 39
        btnAjukan.Text = "Ajukan Reservasi"
        btnAjukan.UseVisualStyleBackColor = False
        ' 
        ' btnBack3
        ' 
        btnBack3.BackColor = Color.LightGoldenrodYellow
        btnBack3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack3.ForeColor = Color.DarkOliveGreen
        btnBack3.Location = New Point(507, 463)
        btnBack3.Margin = New Padding(2)
        btnBack3.Name = "btnBack3"
        btnBack3.Size = New Size(160, 40)
        btnBack3.TabIndex = 38
        btnBack3.Text = "Kembali"
        btnBack3.UseVisualStyleBackColor = False
        ' 
        ' btnBack2
        ' 
        btnBack2.BackColor = Color.LightGoldenrodYellow
        btnBack2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack2.ForeColor = Color.DarkOliveGreen
        btnBack2.Location = New Point(507, 463)
        btnBack2.Margin = New Padding(2)
        btnBack2.Name = "btnBack2"
        btnBack2.Size = New Size(160, 40)
        btnBack2.TabIndex = 29
        btnBack2.Text = "Kembali"
        btnBack2.UseVisualStyleBackColor = False
        ' 
        ' btnNext2
        ' 
        btnNext2.BackColor = Color.LightGoldenrodYellow
        btnNext2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNext2.ForeColor = Color.DarkOliveGreen
        btnNext2.Location = New Point(683, 463)
        btnNext2.Margin = New Padding(2)
        btnNext2.Name = "btnNext2"
        btnNext2.Size = New Size(160, 40)
        btnNext2.TabIndex = 30
        btnNext2.Text = "Selanjutnya"
        btnNext2.UseVisualStyleBackColor = False
        ' 
        ' FormReservasiWizard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1156, 658)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormReservasiWizard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Reservasi"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvLayanan, ComponentModel.ISupportInitialize).EndInit()
        pnlCard.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnMenuDashboard As Button
    Friend WithEvents btnMenuProfil As Button
    Friend WithEvents btnMenuTracking As Button
    Friend WithEvents btnMenuReservasiPelanggan As Button
    Friend WithEvents btnMenuRiwayat As Button
    Friend WithEvents btnMenuAkun As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblStep1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNamaPemesan As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCatatan As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbKucing As ComboBox
    Friend WithEvents chkPickup As CheckBox
    Friend WithEvents btnNext1 As Button
    Friend WithEvents lblStep2 As Label
    Friend WithEvents dgvLayanan As DataGridView
    Friend WithEvents lblTotal2 As Label
    Friend WithEvents btnBack2 As Button
    Friend WithEvents btnNext2 As Button
    Friend WithEvents lblStep3 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpCheckIn As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents dtpCheckOut As DateTimePicker
    Friend WithEvents Label10 As Label
    Friend WithEvents txtRingkasan As TextBox
    Friend WithEvents btnBack3 As Button
    Friend WithEvents btnAjukan As Button
End Class
