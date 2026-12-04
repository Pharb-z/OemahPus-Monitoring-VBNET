Imports System.Data

' Konfirmasi/tolak reservasi berstatus Menunggu. Khusus StafOperasional.
' UI dibuat programatik supaya tidak menambah file Designer/.resx.
Public Class FormKonfirmasiReservasi
    Inherits Form

    Private ReadOnly dgv As New DataGridView()
    Private ReadOnly cmbKurir As New ComboBox()
    Private ReadOnly btnKonfirmasi As New Button()
    Private ReadOnly btnTolak As New Button()
    Private ReadOnly btnRefresh As New Button()
    Private ReadOnly btnKembali As New Button()
    Private ReadOnly lblStatus As New Label()

    Private Sub FormKonfirmasiReservasi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("konfirmasiReservasi", Me)
        If Not String.Equals(UserSession.CurrentRole, "StafOperasional", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Halaman ini hanya untuk Staf Operasional.", "Akses",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Navigator.Go(Me, "dashboard", Function() New FormDashboard())
            Return
        End If
        BangunUi()
        MuatKurir()
        MuatData()
    End Sub

    Private Sub FormKonfirmasiReservasi_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Visible AndAlso Controls.Contains(dgv) Then MuatData()
    End Sub

    Private Sub BangunUi()
        If Controls.Contains(dgv) Then Return

        Text = "Konfirmasi Reservasi"
        ClientSize = New Size(1000, 600)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        BackColor = Color.Thistle

        Dim judul As New Label() With {
            .Text = "Konfirmasi Reservasi", .Font = New Font("Segoe UI", 20F, FontStyle.Bold),
            .ForeColor = Color.DarkOliveGreen, .AutoSize = True, .Location = New Point(20, 16)}

        With dgv
            .Location = New Point(20, 70)
            .Size = New Size(960, 360)
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .RowHeadersVisible = False
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .BackgroundColor = Color.White
        End With

        Dim lblKurir As New Label() With {
            .Text = "Kurir:", .AutoSize = True, .ForeColor = Color.DarkOliveGreen,
            .Font = New Font("Segoe UI", 9F, FontStyle.Bold), .Location = New Point(20, 446)}

        With cmbKurir
            .Location = New Point(90, 442)
            .Size = New Size(300, 30)
            .DropDownStyle = ComboBoxStyle.DropDownList
        End With

        With lblStatus
            .AutoSize = False
            .Location = New Point(420, 446)
            .Size = New Size(560, 23)
            .ForeColor = Color.DarkOliveGreen
        End With

        GayaTombol(btnKonfirmasi, "Konfirmasi", New Point(20, 520), New Size(200, 40), Color.MediumVioletRed)
        GayaTombol(btnTolak, "Tolak", New Point(230, 520), New Size(150, 40), Color.IndianRed)
        GayaTombol(btnRefresh, "Muat Ulang", New Point(390, 520), New Size(130, 40), Color.LightGoldenrodYellow)
        GayaTombol(btnKembali, "Kembali", New Point(530, 520), New Size(140, 40), Color.LightGoldenrodYellow)

        btnKonfirmasi.Enabled = False
        btnTolak.Enabled = False
        AddHandler dgv.SelectionChanged, Sub(s, e) PerbaruiTombol()
        AddHandler btnKonfirmasi.Click, AddressOf btnKonfirmasi_Click
        AddHandler btnTolak.Click, AddressOf btnTolak_Click
        AddHandler btnRefresh.Click, Sub(s, e) MuatData()
        AddHandler btnKembali.Click, Sub(s, e) Navigator.Go(Me, "dashboard", Function() New FormDashboard())

        Controls.Add(judul)
        Controls.Add(dgv)
        Controls.Add(lblKurir)
        Controls.Add(cmbKurir)
        Controls.Add(lblStatus)
        Controls.Add(btnKonfirmasi)
        Controls.Add(btnTolak)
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

    Private Sub MuatKurir()
        Dim dt As New DataTable()
        dt.Columns.Add("user_id", GetType(Integer))
        dt.Columns.Add("nama", GetType(String))
        dt.Rows.Add(0, "(Belum ditugaskan)")
        For Each r As DataRow In GetTable(
                "SELECT user_id, full_name FROM users WHERE role='StafAntarJemput' AND is_active=1 ORDER BY full_name").Rows
            dt.Rows.Add(Convert.ToInt32(r("user_id")), Convert.ToString(r("full_name")))
        Next
        cmbKurir.DataSource = dt
        cmbKurir.DisplayMember = "nama"
        cmbKurir.ValueMember = "user_id"
    End Sub

    Private Sub MuatData()
        Try
            dgv.DataSource = GetTable(
                "SELECT r.reservation_id, r.reservation_no, cu.full_name AS pemilik, c.cat_name, " &
                "r.check_in_date, r.check_out_date, r.need_pickup, r.dp_amount, r.total_amount, cu.address " &
                "FROM reservations r " &
                "INNER JOIN customers cu ON r.customer_id = cu.customer_id " &
                "INNER JOIN cats c ON r.cat_id = c.cat_id " &
                "WHERE r.status='Menunggu' ORDER BY r.check_in_date")
            If dgv.Columns.Contains("reservation_id") Then dgv.Columns("reservation_id").Visible = False
            If dgv.Columns.Contains("address") Then dgv.Columns("address").Visible = False
            dgv.CurrentCell = Nothing
            PerbaruiTombol()
            GridEmptyState.TampilkanKosong(dgv, "Tidak ada reservasi menunggu konfirmasi.")
            lblStatus.Text = dgv.Rows.Count & " reservasi menunggu konfirmasi."
        Catch ex As Exception
            MessageBox.Show("Gagal memuat reservasi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PerbaruiTombol()
        Dim ada As Boolean = dgv.CurrentRow IsNot Nothing
        btnKonfirmasi.Enabled = ada
        btnTolak.Enabled = ada
        PerbaruiKurir()
    End Sub

    ' Kurir hanya relevan kalau reservasi minta antar jemput.
    Private Sub PerbaruiKurir()
        If Not dgv.Columns.Contains("need_pickup") OrElse dgv.CurrentRow Is Nothing Then
            cmbKurir.Enabled = False
            cmbKurir.SelectedValue = 0
            Return
        End If
        Dim perluPickup As Boolean = Convert.ToInt32(dgv.CurrentRow.Cells("need_pickup").Value) = 1
        cmbKurir.Enabled = perluPickup
        ' Reset pilihan supaya kurir baris sebelumnya tidak terbawa.
        cmbKurir.SelectedValue = 0
    End Sub

    Private Function BarisAktif() As DataGridViewRow
        If dgv.CurrentRow Is Nothing OrElse dgv.CurrentRow.Cells("reservation_id").Value Is Nothing Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        Return dgv.CurrentRow
    End Function

    Private Sub btnKonfirmasi_Click(sender As Object, e As EventArgs)
        Dim row As DataGridViewRow = BarisAktif()
        If row Is Nothing Then Return

        Dim reservationId As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)
        Dim perluPickup As Boolean = Convert.ToInt32(row.Cells("need_pickup").Value) = 1
        Dim checkOut As Date = Convert.ToDateTime(row.Cells("check_out_date").Value)
        Dim alamat As String = Convert.ToString(row.Cells("address").Value)
        Dim kurir As Object = If(perluPickup, cmbKurir.SelectedValue, 0)

        Dim dpValid As Integer = Convert.ToInt32(Scalar(
            "SELECT COUNT(*) FROM payments WHERE reservation_id=@id AND payment_type='DP' AND status='Valid'",
            P("@id", reservationId)))
        If dpValid = 0 Then
            If MessageBox.Show("DP reservasi ini belum berstatus Valid. Lanjutkan konfirmasi?",
                               "DP Belum Valid", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If
        End If
        If perluPickup AndAlso (kurir Is Nothing OrElse Convert.ToInt32(kurir) = 0) Then
            If MessageBox.Show("Kurir belum dipilih; delivery tidak akan tampil di jadwal kurir. Lanjutkan?",
                               "Kurir Kosong", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If
        End If

        Try
            Tx(Sub(conn, tran)
                   Dim affected As Integer = ExecIn(conn, tran,
                       "UPDATE reservations SET status='Dikonfirmasi' WHERE reservation_id=@id AND status='Menunggu'",
                       P("@id", reservationId))
                   If affected = 0 Then Throw New InvalidOperationException("Reservasi sudah diproses.")
                   If perluPickup Then
                       DeliveryService.CreateDelivery(conn, tran, reservationId, "Antar",
                           checkOut.Date.AddHours(8), alamat, kurir)
                   End If
                   DeliveryService.AssignCourier(conn, tran, reservationId, kurir)
               End Sub)
            MessageBox.Show("Reservasi dikonfirmasi.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            MuatData()
        Catch ex As Exception
            MessageBox.Show("Gagal mengonfirmasi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnTolak_Click(sender As Object, e As EventArgs)
        Dim row As DataGridViewRow = BarisAktif()
        If row Is Nothing Then Return
        Dim reservationId As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)

        If MessageBox.Show("Tolak reservasi ini? Semua delivery terkait akan dibatalkan.",
                           "Konfirmasi Tolak", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Tx(Sub(conn, tran)
                   Dim affected As Integer = ExecIn(conn, tran,
                       "UPDATE reservations SET status='Ditolak' WHERE reservation_id=@id AND status='Menunggu'",
                       P("@id", reservationId))
                   If affected = 0 Then Throw New InvalidOperationException("Reservasi sudah diproses.")
                   DeliveryService.CancelDeliveries(conn, tran, reservationId)
               End Sub)
            MessageBox.Show("Reservasi ditolak.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            MuatData()
        Catch ex As Exception
            MessageBox.Show("Gagal menolak: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class