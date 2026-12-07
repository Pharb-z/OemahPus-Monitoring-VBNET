<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPetTracking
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
        dgvLaporan = New DataGridView()
        Label4 = New Label()
        dgvPenitipan = New DataGridView()
        Label3 = New Label()
        pnlCard = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvLaporan, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvPenitipan, ComponentModel.ISupportInitialize).BeginInit()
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
        btnMenuTracking.ForeColor = Color.DarkOliveGreen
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
        Label2.Size = New Size(216, 46)
        Label2.TabIndex = 10
        Label2.Text = "Pet Tracking"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Thistle
        Panel3.Controls.Add(dgvLaporan)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(dgvPenitipan)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(pnlCard)
        Panel3.Location = New Point(256, 94)
        Panel3.Margin = New Padding(2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(890, 554)
        Panel3.TabIndex = 11
        ' 
        ' dgvLaporan
        ' 
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.AllowUserToDeleteRows = False
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLaporan.BackgroundColor = Color.Thistle
        dgvLaporan.ColumnHeadersHeight = 29
        dgvLaporan.Location = New Point(24, 310)
        dgvLaporan.Name = "dgvLaporan"
        dgvLaporan.ReadOnly = True
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.RowHeadersWidth = 51
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.Size = New Size(842, 220)
        dgvLaporan.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.DarkOliveGreen
        Label4.Location = New Point(24, 282)
        Label4.Name = "Label4"
        Label4.Size = New Size(400, 23)
        Label4.TabIndex = 15
        Label4.Text = "Laporan Harian Terbaru"
        ' 
        ' dgvPenitipan
        ' 
        dgvPenitipan.AllowUserToAddRows = False
        dgvPenitipan.AllowUserToDeleteRows = False
        dgvPenitipan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPenitipan.BackgroundColor = Color.Thistle
        dgvPenitipan.ColumnHeadersHeight = 29
        dgvPenitipan.Location = New Point(24, 46)
        dgvPenitipan.Name = "dgvPenitipan"
        dgvPenitipan.ReadOnly = True
        dgvPenitipan.RowHeadersVisible = False
        dgvPenitipan.RowHeadersWidth = 51
        dgvPenitipan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPenitipan.Size = New Size(842, 220)
        dgvPenitipan.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.DarkOliveGreen
        Label3.Location = New Point(24, 18)
        Label3.Name = "Label3"
        Label3.Size = New Size(400, 23)
        Label3.TabIndex = 13
        Label3.Text = "Penitipan Aktif"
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
        ' FormPetTracking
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
        Name = "FormPetTracking"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Pet Tracking"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        CType(dgvLaporan, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvPenitipan, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents dgvPenitipan As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents dgvLaporan As DataGridView
End Class
