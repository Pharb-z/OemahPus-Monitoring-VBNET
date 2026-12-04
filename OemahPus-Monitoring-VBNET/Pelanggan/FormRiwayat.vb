Imports System.Data

Public Class FormRiwayat

    Private ReadOnly btnBatalkan As New Button()
    Private ReadOnly btnBayar As New Button()

    Private Sub FormRiwayat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("riwayat", Me)
        PelangganNav.Wire(Me, btnMenuDashboard, btnMenuProfil, btnMenuTracking,
                          btnMenuReservasiPelanggan, btnMenuRiwayat, btnMenuAkun, btnLogout)
        ApplyMenuAccess(btnMenuDashboard, btnMenuProfil, btnMenuTracking,
                        btnMenuReservasiPelanggan, btnMenuRiwayat, btnMenuAkun)
        SiapkanTombolAksi()
        LoadData()
    End Sub

    Public Sub LoadData()
        Try
            dgvReservasi.DataSource = GetTable(
                "SELECT r.reservation_id, r.reservation_no, r.check_in_date, r.check_out_date, r.status, r.total_amount " &
                "FROM reservations r INNER JOIN customers c ON r.customer_id = c.customer_id " &
                "WHERE c.user_id=@uid ORDER BY r.reservation_date DESC",
                P("@uid", UserSession.CurrentUserId))
            If dgvReservasi.Columns.Contains("reservation_id") Then
                dgvReservasi.Columns("reservation_id").Visible = False
            End If
            dgvReservasi.CurrentCell = Nothing
            PerbaruiTombolBatalkan()
            PerbaruiTombolBayar()

            dgvPembayaran.DataSource = GetTable(
                "SELECT p.payment_no, r.reservation_no, p.method, p.amount, p.status, p.paid_at " &
                "FROM payments p INNER JOIN reservations r ON p.reservation_id = r.reservation_id " &
                "INNER JOIN customers c ON r.customer_id = c.customer_id " &
                "WHERE c.user_id=@uid ORDER BY p.paid_at DESC",
                P("@uid", UserSession.CurrentUserId))
            GridEmptyState.TampilkanKosong(dgvReservasi, "Belum ada reservasi.")
            GridEmptyState.TampilkanKosong(dgvPembayaran, "Belum ada pembayaran.")
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ColorStatus(grid As DataGridView, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse grid.Columns(e.ColumnIndex).Name <> "status" Then Return
        e.CellStyle.BackColor = ModuleStatus.BackColor(If(e.Value, "").ToString())
    End Sub

    Private Sub dgvReservasi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvReservasi.CellFormatting
        ColorStatus(dgvReservasi, e)
    End Sub

    Private Sub dgvPembayaran_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPembayaran.CellFormatting
        ColorStatus(dgvPembayaran, e)
    End Sub

    Private Sub SiapkanTombolAksi()
        If Panel2.Controls.Contains(btnBatalkan) Then Return
        btnBatalkan.Text = "Batalkan Reservasi"
        btnBatalkan.BackColor = Color.IndianRed
        btnBatalkan.ForeColor = Color.SeaShell
        btnBatalkan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnBatalkan.Location = New Point(700, 24)
        btnBatalkan.Size = New Size(170, 40)
        btnBatalkan.UseVisualStyleBackColor = False
        btnBatalkan.Enabled = False
        AddHandler dgvReservasi.SelectionChanged, Sub(s, e) PerbaruiTombolBatalkan()
        AddHandler btnBatalkan.Click, AddressOf btnBatalkan_Click
        Panel2.Controls.Add(btnBatalkan)

        ' Satu tombol untuk semua tahap: bayar DP, bayar ulang DP, atau pelunasan.
        btnBayar.Text = "Bayar"
        btnBayar.BackColor = Color.MediumSeaGreen
        btnBayar.ForeColor = Color.SeaShell
        btnBayar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnBayar.Location = New Point(520, 24)
        btnBayar.Size = New Size(170, 40)
        btnBayar.UseVisualStyleBackColor = False
        btnBayar.Enabled = False
        AddHandler dgvReservasi.SelectionChanged, Sub(s, e) PerbaruiTombolBayar()
        AddHandler btnBayar.Click, AddressOf btnBayar_Click
        Panel2.Controls.Add(btnBayar)
    End Sub

    Private Sub PerbaruiTombolBatalkan()
        If Not dgvReservasi.Columns.Contains("status") Then
            btnBatalkan.Enabled = False
            Return
        End If
        Dim row As DataGridViewRow = dgvReservasi.CurrentRow
        If row Is Nothing Then
            btnBatalkan.Enabled = False
            Return
        End If
        Dim status As String = Convert.ToString(row.Cells("status").Value)
        btnBatalkan.Enabled = (status = "Menunggu" OrElse status = "Dikonfirmasi")
    End Sub

    Private Sub btnBatalkan_Click(sender As Object, e As EventArgs)
        If dgvReservasi.CurrentRow Is Nothing OrElse
           dgvReservasi.CurrentRow.Cells("reservation_id").Value Is Nothing Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvReservasi.CurrentRow.Cells("reservation_id").Value)
        Dim status As String = Convert.ToString(dgvReservasi.CurrentRow.Cells("status").Value)
        If status <> "Menunggu" AndAlso status <> "Dikonfirmasi" Then
            MessageBox.Show("Reservasi berstatus " & status & " tidak bisa dibatalkan.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("Batalkan reservasi ini? Delivery terkait akan ikut dibatalkan.",
                           "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If
        Try
            Tx(Sub(conn, tran)
                   Dim affected As Integer = ExecIn(conn, tran,
                       "UPDATE reservations SET status='Dibatalkan' WHERE reservation_id=@id " &
                       "AND status IN ('Menunggu','Dikonfirmasi') AND customer_id IN " &
                       "(SELECT customer_id FROM customers WHERE user_id=@uid)",
                       P("@id", id), P("@uid", UserSession.CurrentUserId))
                   If affected = 0 Then Throw New InvalidOperationException("Reservasi tidak bisa dibatalkan.")
                   DeliveryService.CancelDeliveries(conn, tran, id)
               End Sub)
            MessageBox.Show("Reservasi dibatalkan.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Gagal membatalkan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- Pembayaran: DP, bayar ulang DP, dan pelunasan ---

    Private Function SisaTagihan(reservationId As Integer) As Decimal
        Dim o As Object = Scalar(
            "SELECT r.total_amount - COALESCE((SELECT SUM(amount) FROM payments " &
            "WHERE reservation_id=r.reservation_id AND status='Valid'),0) " &
            "FROM reservations r WHERE r.reservation_id=@id", P("@id", reservationId))
        If o Is Nothing OrElse o Is DBNull.Value Then Return 0
        Return Convert.ToDecimal(o)
    End Function

    Private Function DpSudahValid(reservationId As Integer) As Boolean
        Return Convert.ToInt32(Scalar(
            "SELECT COUNT(*) FROM payments WHERE reservation_id=@id AND payment_type='DP' AND status='Valid'",
            P("@id", reservationId))) > 0
    End Function

    Private Function AdaPembayaranMenunggu(reservationId As Integer) As Boolean
        Return Convert.ToInt32(Scalar(
            "SELECT COUNT(*) FROM payments WHERE reservation_id=@id AND status='Menunggu'",
            P("@id", reservationId))) > 0
    End Function

    Private Function AdaDpTidakValid(reservationId As Integer) As Boolean
        Return Convert.ToInt32(Scalar(
            "SELECT COUNT(*) FROM payments WHERE reservation_id=@id AND payment_type='DP' AND status='Tidak Valid'",
            P("@id", reservationId))) > 0
    End Function

    Private Function ReservasiTerpilih() As DataGridViewRow
        Dim row As DataGridViewRow = dgvReservasi.CurrentRow
        If row Is Nothing OrElse row.Cells("reservation_id").Value Is Nothing Then Return Nothing
        Return row
    End Function

    ' Tombol bayar mengikuti tahap pembayaran reservasi:
    ' belum ada DP -> Bayar DP; DP Tidak Valid -> Bayar Ulang DP;
    ' DP Valid & ada sisa -> Bayar Pelunasan; ada yang Menunggu -> tunggu verifikasi.
    Private Sub PerbaruiTombolBayar()
        btnBayar.Enabled = False
        btnBayar.Text = "Bayar"
        Dim row As DataGridViewRow = ReservasiTerpilih()
        If row Is Nothing Then Return
        Dim status As String = Convert.ToString(row.Cells("status").Value)
        If status = "Dibatalkan" OrElse status = "Ditolak" Then Return
        Dim id As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)

        If AdaPembayaranMenunggu(id) Then
            btnBayar.Text = "Menunggu Verifikasi"
            Return
        End If

        If Not DpSudahValid(id) Then
            btnBayar.Text = If(AdaDpTidakValid(id), "Bayar Ulang DP", "Bayar DP")
            btnBayar.Enabled = True
            Return
        End If

        If SisaTagihan(id) <= 0 Then
            btnBayar.Text = "Lunas"
            Return
        End If

        btnBayar.Text = "Bayar Pelunasan"
        btnBayar.Enabled = True
    End Sub

    Private Sub btnBayar_Click(sender As Object, e As EventArgs)
        Dim row As DataGridViewRow = ReservasiTerpilih()
        If row Is Nothing Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim status As String = Convert.ToString(row.Cells("status").Value)
        If status = "Dibatalkan" OrElse status = "Ditolak" Then
            MessageBox.Show("Reservasi berstatus " & status & " tidak bisa dibayar.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim id As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)
        If AdaPembayaranMenunggu(id) Then
            MessageBox.Show("Masih ada pembayaran menunggu verifikasi.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim target As New FormPembayaran()
        target.ReservationNo = Convert.ToString(row.Cells("reservation_no").Value)
        If DpSudahValid(id) Then
            Dim sisa As Decimal = SisaTagihan(id)
            If sisa <= 0 Then
                MessageBox.Show("Tidak ada sisa tagihan.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            target.PaymentType = "Pelunasan"
            target.Amount = sisa
        Else
            ' FormPembayaran membatasi DP ke ReservationDraft.DpAmount, jadi kirim total.
            target.PaymentType = "DP"
            target.Amount = Convert.ToDecimal(row.Cells("total_amount").Value)
        End If
        Navigator.GoWithInstance(Me, "pembayaran", target, String.Empty)
    End Sub

    Private Sub FormRiwayat_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then LoadData()
    End Sub
End Class
