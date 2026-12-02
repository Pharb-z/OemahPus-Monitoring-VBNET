' Verifikasi pembayaran berstatus Menunggu. Khusus StafOperasional.
' UI programatik, tanpa file Designer/.resx.
Public Class FormVerifikasiPembayaran
    Inherits Form

    Private ReadOnly dgv As New DataGridView()
    Private ReadOnly btnValid As New Button()
    Private ReadOnly btnTidakValid As New Button()
    Private ReadOnly btnRefresh As New Button()
    Private ReadOnly btnKembali As New Button()
    Private ReadOnly lblStatus As New Label()

    Private Sub FormVerifikasiPembayaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("verifikasiPembayaran", Me)
        If Not String.Equals(UserSession.CurrentRole, "StafOperasional", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Halaman ini hanya untuk Staf Operasional.", "Akses",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Navigator.Go(Me, "dashboard", Function() New FormDashboard())
            Return
        End If
        BangunUi()
        MuatData()
    End Sub

    Private Sub FormVerifikasiPembayaran_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Visible AndAlso Controls.Contains(dgv) Then MuatData()
    End Sub

    Private Sub BangunUi()
        If Controls.Contains(dgv) Then Return

        Text = "Verifikasi Pembayaran"
        ClientSize = New Size(1000, 600)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        BackColor = Color.Thistle

        Dim judul As New Label() With {
            .Text = "Verifikasi Pembayaran", .Font = New Font("Segoe UI", 20F, FontStyle.Bold),
            .ForeColor = Color.DarkOliveGreen, .AutoSize = True, .Location = New Point(20, 16)}

        With dgv
            .Location = New Point(20, 70)
            .Size = New Size(960, 400)
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .RowHeadersVisible = False
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .BackgroundColor = Color.White
        End With

        With lblStatus
            .AutoSize = False
            .Location = New Point(20, 486)
            .Size = New Size(960, 23)
            .ForeColor = Color.DarkOliveGreen
        End With

        GayaTombol(btnValid, "Valid", New Point(20, 520), New Size(200, 40), Color.MediumVioletRed)
        GayaTombol(btnTidakValid, "Tidak Valid", New Point(230, 520), New Size(150, 40), Color.IndianRed)
        GayaTombol(btnRefresh, "Muat Ulang", New Point(390, 520), New Size(130, 40), Color.LightGoldenrodYellow)
        GayaTombol(btnKembali, "Kembali", New Point(530, 520), New Size(140, 40), Color.LightGoldenrodYellow)

        btnValid.Enabled = False
        btnTidakValid.Enabled = False
        AddHandler dgv.SelectionChanged, Sub(s, e) PerbaruiTombol()
        AddHandler btnValid.Click, Sub(s, e) Verifikasi("Valid")
        AddHandler btnTidakValid.Click, Sub(s, e) Verifikasi("Tidak Valid")
        AddHandler btnRefresh.Click, Sub(s, e) MuatData()
        AddHandler btnKembali.Click, Sub(s, e) Navigator.Go(Me, "dashboard", Function() New FormDashboard())

        Controls.Add(judul)
        Controls.Add(dgv)
        Controls.Add(lblStatus)
        Controls.Add(btnValid)
        Controls.Add(btnTidakValid)
        Controls.Add(btnRefresh)
        Controls.Add(btnKembali)
    End Sub

    Private Sub GayaTombol(b As Button, teks As String, lokasi As Point, ukuran As Size, warna As Color)
        b.Text = teks
        b.Location = lokasi
        b.Size = ukuran
        b.BackColor = warna
        b.ForeColor = If(warna = Color.LightGoldenrodYellow, Color.DarkOliveGreen, Color.SeaShell)
        b.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        b.UseVisualStyleBackColor = False
    End Sub

    Private Sub MuatData()
        Try
            dgv.DataSource = GetTable(
                "SELECT p.payment_id, p.payment_no, r.reservation_no, cu.full_name AS pemilik, " &
                "p.method, p.amount, p.paid_at, p.status " &
                "FROM payments p " &
                "INNER JOIN reservations r ON p.reservation_id = r.reservation_id " &
                "INNER JOIN customers cu ON r.customer_id = cu.customer_id " &
                "WHERE p.status='Menunggu' ORDER BY p.paid_at")
            If dgv.Columns.Contains("payment_id") Then dgv.Columns("payment_id").Visible = False
            dgv.CurrentCell = Nothing
            PerbaruiTombol()
            GridEmptyState.TampilkanKosong(dgv, "Tidak ada pembayaran menunggu verifikasi.")
            lblStatus.Text = dgv.Rows.Count & " pembayaran menunggu verifikasi."
        Catch ex As Exception
            MessageBox.Show("Gagal memuat pembayaran: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PerbaruiTombol()
        Dim ada As Boolean = dgv.CurrentRow IsNot Nothing
        btnValid.Enabled = ada
        btnTidakValid.Enabled = ada
    End Sub

    Private Sub Verifikasi(status As String)
        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.Cells("payment_id").Value Is Nothing Then
            MessageBox.Show("Pilih pembayaran terlebih dahulu.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgv.CurrentRow.Cells("payment_id").Value)

        If MessageBox.Show("Tandai pembayaran sebagai " & status & "?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim affected As Integer = Exec(
                "UPDATE payments SET status=@s, verified_by=@uid, verified_at=NOW() " &
                "WHERE payment_id=@id AND status='Menunggu'",
                P("@s", status), P("@uid", UserSession.CurrentUserId), P("@id", id))
            If affected = 0 Then
                MessageBox.Show("Pembayaran sudah diproses.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            MuatData()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan verifikasi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class