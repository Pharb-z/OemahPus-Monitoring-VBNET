<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAkunSaya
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
        lblInfo = New Label()
        btnSimpan = New Button()
        txtAlamat = New TextBox()
        lblAlamat = New Label()
        txtEmail = New TextBox()
        lblEmail = New Label()
        txtTelepon = New TextBox()
        lblTelepon = New Label()
        txtKonfirmasi = New TextBox()
        Label7 = New Label()
        txtPassBaru = New TextBox()
        Label6 = New Label()
        txtPassLama = New TextBox()
        Label5 = New Label()
        txtUsername = New TextBox()
        Label4 = New Label()
        txtNama = New TextBox()
        Label3 = New Label()
        pnlCard = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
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
        btnMenuAkun.ForeColor = Color.DarkOliveGreen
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
        btnMenuReservasiPelanggan.ForeColor = Color.SeaShell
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
        Label2.Size = New Size(187, 46)
        Label2.TabIndex = 10
        Label2.Text = "Akun Saya"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Thistle
        Panel3.Controls.Add(lblInfo)
        Panel3.Controls.Add(btnSimpan)
        Panel3.Controls.Add(txtAlamat)
        Panel3.Controls.Add(lblAlamat)
        Panel3.Controls.Add(txtEmail)
        Panel3.Controls.Add(lblEmail)
        Panel3.Controls.Add(txtTelepon)
        Panel3.Controls.Add(lblTelepon)
        Panel3.Controls.Add(txtKonfirmasi)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(txtPassBaru)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(txtPassLama)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(txtUsername)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(txtNama)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(pnlCard)
        Panel3.Location = New Point(256, 94)
        Panel3.Margin = New Padding(2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(890, 554)
        Panel3.TabIndex = 11
        ' 
        ' lblInfo
        ' 
        lblInfo.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblInfo.ForeColor = Color.DarkOliveGreen
        lblInfo.Location = New Point(280, 440)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(560, 37)
        lblInfo.TabIndex = 24
        lblInfo.Text = "Isi kolom password untuk mengubah password."
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.MediumVioletRed
        btnSimpan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = Color.SeaShell
        btnSimpan.Location = New Point(24, 440)
        btnSimpan.Margin = New Padding(2)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(220, 40)
        btnSimpan.TabIndex = 23
        btnSimpan.Text = "Simpan Perubahan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' txtAlamat
        ' 
        txtAlamat.BackColor = Color.White
        txtAlamat.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAlamat.ForeColor = Color.DarkOliveGreen
        txtAlamat.Location = New Point(450, 234)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(400, 90)
        txtAlamat.TabIndex = 30
        ' 
        ' lblAlamat
        ' 
        lblAlamat.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAlamat.ForeColor = Color.DarkOliveGreen
        lblAlamat.Location = New Point(450, 206)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(250, 23)
        lblAlamat.TabIndex = 29
        lblAlamat.Text = "Alamat"
        ' 
        ' txtEmail
        ' 
        txtEmail.BackColor = Color.White
        txtEmail.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmail.ForeColor = Color.DarkOliveGreen
        txtEmail.Location = New Point(450, 154)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(400, 30)
        txtEmail.TabIndex = 28
        ' 
        ' lblEmail
        ' 
        lblEmail.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblEmail.ForeColor = Color.DarkOliveGreen
        lblEmail.Location = New Point(450, 126)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(250, 23)
        lblEmail.TabIndex = 27
        lblEmail.Text = "Email"
        ' 
        ' txtTelepon
        ' 
        txtTelepon.BackColor = Color.White
        txtTelepon.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTelepon.ForeColor = Color.DarkOliveGreen
        txtTelepon.Location = New Point(450, 86)
        txtTelepon.Name = "txtTelepon"
        txtTelepon.Size = New Size(400, 30)
        txtTelepon.TabIndex = 26
        ' 
        ' lblTelepon
        ' 
        lblTelepon.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTelepon.ForeColor = Color.DarkOliveGreen
        lblTelepon.Location = New Point(450, 58)
        lblTelepon.Name = "lblTelepon"
        lblTelepon.Size = New Size(250, 23)
        lblTelepon.TabIndex = 25
        lblTelepon.Text = "Telepon"
        ' 
        ' txtKonfirmasi
        ' 
        txtKonfirmasi.BackColor = Color.White
        txtKonfirmasi.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtKonfirmasi.ForeColor = Color.DarkOliveGreen
        txtKonfirmasi.Location = New Point(24, 370)
        txtKonfirmasi.Name = "txtKonfirmasi"
        txtKonfirmasi.Size = New Size(300, 30)
        txtKonfirmasi.TabIndex = 22
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.DarkOliveGreen
        Label7.Location = New Point(24, 342)
        Label7.Name = "Label7"
        Label7.Size = New Size(250, 23)
        Label7.TabIndex = 21
        Label7.Text = "Konfirmasi Password"
        ' 
        ' txtPassBaru
        ' 
        txtPassBaru.BackColor = Color.White
        txtPassBaru.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassBaru.ForeColor = Color.DarkOliveGreen
        txtPassBaru.Location = New Point(24, 302)
        txtPassBaru.Name = "txtPassBaru"
        txtPassBaru.Size = New Size(300, 30)
        txtPassBaru.TabIndex = 20
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.DarkOliveGreen
        Label6.Location = New Point(24, 274)
        Label6.Name = "Label6"
        Label6.Size = New Size(250, 23)
        Label6.TabIndex = 19
        Label6.Text = "Password Baru"
        ' 
        ' txtPassLama
        ' 
        txtPassLama.BackColor = Color.White
        txtPassLama.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassLama.ForeColor = Color.DarkOliveGreen
        txtPassLama.Location = New Point(24, 234)
        txtPassLama.Name = "txtPassLama"
        txtPassLama.Size = New Size(300, 30)
        txtPassLama.TabIndex = 18
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.DarkOliveGreen
        Label5.Location = New Point(24, 206)
        Label5.Name = "Label5"
        Label5.Size = New Size(250, 23)
        Label5.TabIndex = 17
        Label5.Text = "Password Lama"
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = Color.White
        txtUsername.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.ForeColor = Color.DarkOliveGreen
        txtUsername.Location = New Point(24, 154)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(400, 30)
        txtUsername.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.DarkOliveGreen
        Label4.Location = New Point(24, 126)
        Label4.Name = "Label4"
        Label4.Size = New Size(250, 23)
        Label4.TabIndex = 15
        Label4.Text = "Username"
        ' 
        ' txtNama
        ' 
        txtNama.BackColor = Color.White
        txtNama.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNama.ForeColor = Color.DarkOliveGreen
        txtNama.Location = New Point(24, 86)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(400, 30)
        txtNama.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.DarkOliveGreen
        Label3.Location = New Point(24, 58)
        Label3.Name = "Label3"
        Label3.Size = New Size(250, 23)
        Label3.TabIndex = 13
        Label3.Text = "Nama Lengkap"
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.White
        pnlCard.BorderStyle = BorderStyle.FixedSingle
        pnlCard.Location = New Point(16, 16)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(858, 522)
        pnlCard.TabIndex = 12
        ' 
        ' FormAkunSaya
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
        Name = "FormAkunSaya"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Akun Saya"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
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
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPassLama As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPassBaru As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtKonfirmasi As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents lblInfo As Label
    Friend WithEvents lblTelepon As Label
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents txtAlamat As TextBox
End Class
