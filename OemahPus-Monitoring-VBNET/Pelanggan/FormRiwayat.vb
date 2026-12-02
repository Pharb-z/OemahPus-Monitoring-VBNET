Imports System.Data

Public Class FormRiwayat

    Private ReadOnly btnBatalkan As New Button()
    Private ReadOnly btnPelunasan As New Button()

    Private Sub FormRiwayat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("riwayat", Me)
        PelangganNav.Wire(Me, btnMenuDashboard, btnMenuProfil, btnMenuTracking,
                          btnMenuReservasiPelanggan, btnMenuRiwayat, btnMenuAkun, btnLogout)
        ApplyMenuAccess(btnMenuDashboard, btnMenuProfil, btnMenuTracking,
                        btnMenuReservasiPelanggan, btnMenuRiwayat, btnMenuAkun)
        SiapkanTombolBatalkan()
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
            PerbaruiTombolPelunasan()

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

    Private Sub SiapkanTombolBatalkan()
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

        btnPelunasan.Text = "Bayar Pelunasan"
        btnPelunasan.BackColor = Color.MediumSeaGreen
        btnPelunasan.ForeColor = Color.SeaShell
        btnPelunasan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnPelunasan.Location = New Point(520, 24)
        btnPelunasan.Size = New Size(170, 40)
        btnPelunasan.UseVisualStyleBackColor = False
        btnPelunasan.Enabled = False
        AddHandler dgvReservasi.SelectionChanged, Sub(s, e) PerbaruiTombolPelunasan()
        AddHandler btnPelunasan.Click, AddressOf btnPelunasan_Click
        Panel2.Controls.Add(btnPelunasan)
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

    ' --- Pelunasan (sisa setelah DP divalidasi) ---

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

    Private Function ReservasiTerpilih() As DataGridViewRow
        Dim row As DataGridViewRow = dgvReservasi.CurrentRow
        If row Is Nothing OrElse row.Cells("reservation_id").Value Is Nothing Then Return Nothing
        Return row
    End Function

    Private Sub PerbaruiTombolPelunasan()
        btnPelunasan.Enabled = False
        Dim row As DataGridViewRow = ReservasiTerpilih()
        If row Is Nothing Then Return
        Dim status As String = Convert.ToString(row.Cells("status").Value)
        If status = "Dibatalkan" OrElse status = "Ditolak" Then Return
        Dim id As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)
        ' Pelunasan hanya setelah DP Valid dan tidak ada pembayaran menunggu verifikasi.
        If Not DpSudahValid(id) Then Return
        If AdaPembayaranMenunggu(id) Then Return
        If SisaTagihan(id) <= 0 Then Return
        btnPelunasan.Enabled = True
    End Sub

    Private Sub btnPelunasan_Click(sender As Object, e As EventArgs)
        Dim row As DataGridViewRow = ReservasiTerpilih()
        If row Is Nothing Then
            MessageBox.Show("Pilih reservasi terlebih dahulu.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim id As Integer = Convert.ToInt32(row.Cells("reservation_id").Value)
        Dim sisa As Decimal = SisaTagihan(id)
        If sisa <= 0 Then
            MessageBox.Show("Tidak ada sisa tagihan.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If AdaPembayaranMenunggu(id) Then
            MessageBox.Show("Masih ada pembayaran menunggu verifikasi.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim target As New FormPembayaran()
        target.ReservationNo = Convert.ToString(row.Cells("reservation_no").Value)
        target.Amount = sisa
        target.PaymentType = "Pelunasan"
        Navigator.GoWithInstance(Me, "pembayaran", target, String.Empty)
    End Sub

    Private Sub FormRiwayat_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then LoadData()
    End Sub
End Class
