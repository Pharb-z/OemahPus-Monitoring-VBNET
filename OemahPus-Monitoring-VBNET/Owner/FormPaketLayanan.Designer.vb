<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataPaketLayanan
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
        Label9 = New Label()
        Panel2 = New Panel()
        Label1 = New Label()
        Panel3 = New Panel()
        btnHapus = New Button()
        btnEdit = New Button()
        btnTambah = New Button()
        dgvLayanan = New DataGridView()
        ID = New DataGridViewTextBoxColumn()
        Nama = New DataGridViewTextBoxColumn()
        Status = New DataGridViewTextBoxColumn()
        Jenis = New DataGridViewTextBoxColumn()
        Harga = New DataGridViewTextBoxColumn()
        Satuan = New DataGridViewTextBoxColumn()
        txtCari = New TextBox()
        Label8 = New Label()
        pnlCard = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvLayanan, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Controls.Add(Label9)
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
        btnLogout.Location = New Point(38, 580)
        btnLogout.Margin = New Padding(2)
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
        btnMenuAkun.Margin = New Padding(2)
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
        btnMenuLaporan.Margin = New Padding(2)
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
        btnMenuReservasi.Margin = New Padding(2)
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
        btnMenuPemeriksaanKucing.Margin = New Padding(2)
        btnMenuPemeriksaanKucing.Name = "btnMenuPemeriksaanKucing"
        btnMenuPemeriksaanKucing.Size = New Size(165, 37)
        btnMenuPemeriksaanKucing.TabIndex = 5
        btnMenuPemeriksaanKucing.Text = "Pemeriksaan Kucing"
        btnMenuPemeriksaanKucing.UseVisualStyleBackColor = False
        ' 
        ' btnMenuCustomer
        ' 
        btnMenuCustomer.BackColor = Color.Plum
        btnMenuCustomer.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuCustomer.ForeColor = Color.SeaShell
        btnMenuCustomer.Location = New Point(38, 280)
        btnMenuCustomer.Margin = New Padding(2)
        btnMenuCustomer.Name = "btnMenuCustomer"
        btnMenuCustomer.Size = New Size(165, 37)
        btnMenuCustomer.TabIndex = 4
        btnMenuCustomer.Text = "Customer"
        btnMenuCustomer.UseVisualStyleBackColor = False
        ' 
        ' btnMenuLayanan
        ' 
        btnMenuLayanan.BackColor = Color.Plum
        btnMenuLayanan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuLayanan.ForeColor = Color.DarkOliveGreen
        btnMenuLayanan.Location = New Point(38, 220)
        btnMenuLayanan.Margin = New Padding(2)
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
        btnMenuDashboard.Margin = New Padding(2)
        btnMenuDashboard.Name = "btnMenuDashboard"
        btnMenuDashboard.Size = New Size(165, 37)
        btnMenuDashboard.TabIndex = 2
        btnMenuDashboard.Text = "Dashboard"
        btnMenuDashboard.UseVisualStyleBackColor = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Snap ITC", 36F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Plum
        Label9.Location = New Point(29, 50)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(181, 77)
        Label9.TabIndex = 1
        Label9.Text = "OMI"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightGoldenrodYellow
        Panel2.Controls.Add(Label1)
        Panel2.Location = New Point(256, 10)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(890, 84)
        Panel2.TabIndex = 10
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.DarkOliveGreen
        Label1.Location = New Point(16, 16)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(331, 46)
        Label1.TabIndex = 11
        Label1.Text = "Data Paket Layanan"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Thistle
        Panel3.Controls.Add(btnHapus)
        Panel3.Controls.Add(btnEdit)
        Panel3.Controls.Add(btnTambah)
        Panel3.Controls.Add(dgvLayanan)
        Panel3.Controls.Add(txtCari)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(pnlCard)
        Panel3.Location = New Point(256, 94)
        Panel3.Margin = New Padding(2)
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
        btnHapus.Margin = New Padding(2)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(100, 34)
        btnHapus.TabIndex = 19
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.LightGoldenrodYellow
        btnEdit.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEdit.ForeColor = Color.DarkOliveGreen
        btnEdit.Location = New Point(654, 18)
        btnEdit.Margin = New Padding(2)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(100, 34)
        btnEdit.TabIndex = 18
        btnEdit.Text = "Ubah"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.MediumVioletRed
        btnTambah.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambah.ForeColor = Color.SeaShell
        btnTambah.Location = New Point(544, 18)
        btnTambah.Margin = New Padding(2)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(100, 34)
        btnTambah.TabIndex = 17
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' dgvLayanan
        ' 
        dgvLayanan.AllowUserToAddRows = False
        dgvLayanan.AllowUserToDeleteRows = False
        dgvLayanan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLayanan.BackgroundColor = Color.Thistle
        dgvLayanan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLayanan.Columns.AddRange(New DataGridViewColumn() {ID, Nama, Status, Jenis, Harga, Satuan})
        dgvLayanan.Location = New Point(24, 70)
        dgvLayanan.Margin = New Padding(2)
        dgvLayanan.MultiSelect = False
        dgvLayanan.Name = "dgvLayanan"
        dgvLayanan.ReadOnly = True
        dgvLayanan.RowHeadersVisible = False
        dgvLayanan.RowHeadersWidth = 62
        dgvLayanan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLayanan.Size = New Size(842, 460)
        dgvLayanan.TabIndex = 14
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.MinimumWidth = 8
        ID.Name = "ID"
        ID.ReadOnly = True
        ' 
        ' Nama
        ' 
        Nama.HeaderText = "Nama Layanan"
        Nama.MinimumWidth = 8
        Nama.Name = "Nama"
        Nama.ReadOnly = True
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.MinimumWidth = 8
        Status.Name = "Status"
        Status.ReadOnly = True
        ' 
        ' Jenis
        ' 
        Jenis.HeaderText = "Jenis Layanan"
        Jenis.MinimumWidth = 8
        Jenis.Name = "Jenis"
        Jenis.ReadOnly = True
        ' 
        ' Harga
        ' 
        Harga.HeaderText = "Harga"
        Harga.MinimumWidth = 8
        Harga.Name = "Harga"
        Harga.ReadOnly = True
        ' 
        ' Satuan
        ' 
        Satuan.HeaderText = "Satuan"
        Satuan.MinimumWidth = 8
        Satuan.Name = "Satuan"
        Satuan.ReadOnly = True
        ' 
        ' txtCari
        ' 
        txtCari.BackColor = Color.White
        txtCari.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCari.ForeColor = Color.DarkOliveGreen
        txtCari.Location = New Point(157, 20)
        txtCari.Margin = New Padding(2)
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
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(122, 28)
        Label8.TabIndex = 16
        Label8.Text = "Cari Layanan"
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
        ' FormDataPaketLayanan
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
        Name = "FormDataPaketLayanan"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Paket Layanan"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvLayanan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents btnMenuDashboard As Button
    Friend WithEvents btnMenuLayanan As Button
    Friend WithEvents btnMenuCustomer As Button
    Friend WithEvents btnMenuPemeriksaanKucing As Button
    Friend WithEvents btnMenuReservasi As Button
    Friend WithEvents btnMenuLaporan As Button
    Friend WithEvents btnMenuAkun As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvLayanan As DataGridView
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Nama As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Jenis As DataGridViewTextBoxColumn
    Friend WithEvents Harga As DataGridViewTextBoxColumn
    Friend WithEvents Satuan As DataGridViewTextBoxColumn
    Friend WithEvents txtCari As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
End Class