<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormKandang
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
        btnMenuLaporan = New Button()
        btnMenuReservasi = New Button()
        btnMenuPemeriksaanKucing = New Button()
        btnMenuCustomer = New Button()
        btnMenuLayanan = New Button()
        btnMenuDashboard = New Button()
        Label1 = New Label()
        Panel2 = New Panel()
        Label2 = New Label()
        Panel3 = New Panel()
        btnHapus = New Button()
        btnUbah = New Button()
        btnTambah = New Button()
        dgvKandang = New DataGridView()
        txtCari = New TextBox()
        Label8 = New Label()
        pnlCard = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvKandang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SeaShell
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnMenuAkun)
        Panel1.Controls.Add(btnMenuLaporan)
        Panel1.Controls.Add(btnMenuReservasi)
        Panel1.Controls.Add(btnMenuPemeriksaanKucing)
        Panel1.Controls.Add(btnMenuCustomer)
        Panel1.Controls.Add(btnMenuLayanan)
        Panel1.Controls.Add(btnMenuDashboard)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(10, 10)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(246, 638)
        Panel1.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Plum
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.SeaShell
        btnLogout.Location = New Point(38, 580)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(165, 37)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnMenuAkun
        ' 
        btnMenuAkun.BackColor = Color.Plum
        btnMenuAkun.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuAkun.ForeColor = Color.SeaShell
        btnMenuAkun.Location = New Point(38, 520)
        btnMenuAkun.Name = "btnMenuAkun"
        btnMenuAkun.Size = New Size(165, 37)
        btnMenuAkun.TabIndex = 8
        btnMenuAkun.Text = "Akun Saya"
        btnMenuAkun.UseVisualStyleBackColor = False
        ' 
        ' btnMenuLaporan
        ' 
        btnMenuLaporan.BackColor = Color.Plum
        btnMenuLaporan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuLaporan.ForeColor = Color.SeaShell
        btnMenuLaporan.Location = New Point(38, 460)
        btnMenuLaporan.Name = "btnMenuLaporan"
        btnMenuLaporan.Size = New Size(165, 37)
        btnMenuLaporan.TabIndex = 7
        btnMenuLaporan.Text = "Laporan"
        btnMenuLaporan.UseVisualStyleBackColor = False
        ' 
        ' btnMenuReservasi
        ' 
        btnMenuReservasi.BackColor = Color.Plum
        btnMenuReservasi.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuReservasi.ForeColor = Color.SeaShell
        btnMenuReservasi.Location = New Point(38, 400)
        btnMenuReservasi.Name = "btnMenuReservasi"
        btnMenuReservasi.Size = New Size(165, 37)
        btnMenuReservasi.TabIndex = 6
        btnMenuReservasi.Text = "Reservasi"
        btnMenuReservasi.UseVisualStyleBackColor = False
        ' 
        ' btnMenuPemeriksaanKucing
        ' 
        btnMenuPemeriksaanKucing.BackColor = Color.Plum
        btnMenuPemeriksaanKucing.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuPemeriksaanKucing.ForeColor = Color.SeaShell
        btnMenuPemeriksaanKucing.Location = New Point(38, 340)
        btnMenuPemeriksaanKucing.Name = "btnMenuPemeriksaanKucing"
        btnMenuPemeriksaanKucing.Size = New Size(165, 37)
        btnMenuPemeriksaanKucing.TabIndex = 5
        btnMenuPemeriksaanKucing.Text = "Riwayat"
        btnMenuPemeriksaanKucing.UseVisualStyleBackColor = False
        ' 
        ' btnMenuCustomer
        ' 
        btnMenuCustomer.BackColor = Color.Plum
        btnMenuCustomer.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuCustomer.ForeColor = Color.DarkOliveGreen
        btnMenuCustomer.Location = New Point(38, 280)
        btnMenuCustomer.Name = "btnMenuCustomer"
        btnMenuCustomer.Size = New Size(165, 37)
        btnMenuCustomer.TabIndex = 4
        btnMenuCustomer.Text = "Kandang"
        btnMenuCustomer.UseVisualStyleBackColor = False
        ' 
        ' btnMenuLayanan
        ' 
        btnMenuLayanan.BackColor = Color.Plum
        btnMenuLayanan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuLayanan.ForeColor = Color.SeaShell
        btnMenuLayanan.Location = New Point(38, 220)
        btnMenuLayanan.Name = "btnMenuLayanan"
        btnMenuLayanan.Size = New Size(165, 37)
        btnMenuLayanan.TabIndex = 3
        btnMenuLayanan.Text = "Paket Layanan"
        btnMenuLayanan.UseVisualStyleBackColor = False
        ' 
        ' btnMenuDashboard
        ' 
        btnMenuDashboard.BackColor = Color.Plum
        btnMenuDashboard.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuDashboard.ForeColor = Color.SeaShell
        btnMenuDashboard.Location = New Point(38, 160)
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
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(890, 84)
        Panel2.TabIndex = 10
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DarkOliveGreen
        Label2.Location = New Point(16, 16)
        Label2.Name = "Label2"
        Label2.Size = New Size(245, 46)
        Label2.TabIndex = 11
        Label2.Text = "Data Kandang"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Thistle
        Panel3.Controls.Add(btnHapus)
        Panel3.Controls.Add(btnUbah)
        Panel3.Controls.Add(btnTambah)
        Panel3.Controls.Add(dgvKandang)
        Panel3.Controls.Add(txtCari)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(pnlCard)
        Panel3.Location = New Point(256, 94)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(890, 554)
        Panel3.TabIndex = 12
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.LightGoldenrodYellow
        btnHapus.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHapus.ForeColor = Color.DarkOliveGreen
        btnHapus.Location = New Point(764, 18)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(100, 34)
        btnHapus.TabIndex = 19
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnUbah
        ' 
        btnUbah.BackColor = Color.LightGoldenrodYellow
        btnUbah.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUbah.ForeColor = Color.DarkOliveGreen
        btnUbah.Location = New Point(654, 18)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(100, 34)
        btnUbah.TabIndex = 18
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = False
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.MediumVioletRed
        btnTambah.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambah.ForeColor = Color.SeaShell
        btnTambah.Location = New Point(544, 18)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(100, 34)
        btnTambah.TabIndex = 17
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' dgvKandang
        ' 
        dgvKandang.AllowUserToAddRows = False
        dgvKandang.AllowUserToDeleteRows = False
        dgvKandang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvKandang.BackgroundColor = Color.Thistle
        dgvKandang.ColumnHeadersHeight = 29
        dgvKandang.Location = New Point(24, 70)
        dgvKandang.Name = "dgvKandang"
        dgvKandang.ReadOnly = True
        dgvKandang.RowHeadersVisible = False
        dgvKandang.RowHeadersWidth = 51
        dgvKandang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKandang.Size = New Size(842, 460)
        dgvKandang.TabIndex = 14
        ' 
        ' txtCari
        ' 
        txtCari.BackColor = Color.White
        txtCari.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCari.ForeColor = Color.DarkOliveGreen
        txtCari.Location = New Point(157, 20)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(300, 30)
        txtCari.TabIndex = 15
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.DarkOliveGreen
        Label8.Location = New Point(24, 20)
        Label8.Name = "Label8"
        Label8.Size = New Size(129, 28)
        Label8.TabIndex = 16
        Label8.Text = "Cari Kandang"
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.White
        pnlCard.BorderStyle = BorderStyle.FixedSingle
        pnlCard.Location = New Point(16, 16)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(858, 522)
        pnlCard.TabIndex = 13
        ' 
        ' FormKandang
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1156, 658)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormKandang"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Kandang"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvKandang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnMenuDashboard As Button
    Friend WithEvents btnMenuLayanan As Button
    Friend WithEvents btnMenuCustomer As Button
    Friend WithEvents btnMenuPemeriksaanKucing As Button
    Friend WithEvents btnMenuReservasi As Button
    Friend WithEvents btnMenuLaporan As Button
    Friend WithEvents btnMenuAkun As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvKandang As DataGridView
    Friend WithEvents txtCari As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnHapus As Button
End Class
