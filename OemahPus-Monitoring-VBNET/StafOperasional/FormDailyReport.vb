Imports System.Data

Public Class FormDailyReport
    Private selectedStayId As Integer
    Private selectedCat As String = String.Empty

    Private Sub FormDailyReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("dailyReport", Me)
        StandardNav.Wire(Me, btnMenuDashboard, btnMenuLayanan, btnMenuCustomer,
                         btnMenuPemeriksaanKucing, btnMenuReservasi, btnMenuLaporan,
                         btnMenuAkun, btnLogout)
        StandardNav.ApplyMenu(btnMenuDashboard, btnMenuLayanan, btnMenuCustomer,
                        btnMenuPemeriksaanKucing, btnMenuReservasi, btnMenuLaporan, btnMenuAkun)
        dtpTanggal.Value = Today
        LoadData()
        btnBuatLaporan.Enabled = False
    End Sub

    Private Sub LoadData()
        Try
            dgvAktif.DataSource = GetTable(
                "SELECT s.stay_id, r.reservation_no, c.cat_name, cu.full_name AS pemilik, " &
                "s.checkin_at, s.weight_kg, s.temperature_c, s.health_notes " &
                "FROM stay_records s " &
                "INNER JOIN reservations r ON s.reservation_id = r.reservation_id " &
                "INNER JOIN cats c ON r.cat_id = c.cat_id " &
                "INNER JOIN customers cu ON r.customer_id = cu.customer_id " &
                "WHERE s.checkout_at IS NULL AND DATE(s.checkin_at)=@d " &
                "ORDER BY s.checkin_at",
                P("@d", dtpTanggal.Value.Date))
            dgvAktif.CurrentCell = Nothing
            GridEmptyState.TampilkanKosong(dgvAktif, "Tidak ada kucing dititipkan pada tanggal ini.")
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtpTanggal_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggal.ValueChanged
        LoadData()
    End Sub

    Private Sub FormDailyReport_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Visible Then LoadData()
    End Sub

    Private Sub dgvAktif_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAktif.SelectionChanged
        Dim row As DataGridViewRow = dgvAktif.CurrentRow
        If row Is Nothing OrElse Not dgvAktif.Columns.Contains("stay_id") OrElse
           row.Cells("stay_id").Value Is Nothing OrElse row.Cells("stay_id").Value Is DBNull.Value Then
            selectedStayId = 0
            selectedCat = String.Empty
            btnBuatLaporan.Enabled = False
            Return
        End If
        selectedStayId = Convert.ToInt32(row.Cells("stay_id").Value)
        selectedCat = Convert.ToString(row.Cells("cat_name").Value)
        btnBuatLaporan.Enabled = True
    End Sub

    Private Sub btnBuatLaporan_Click(sender As Object, e As EventArgs) Handles btnBuatLaporan.Click
        If selectedStayId = 0 Then
            MessageBox.Show("Pilih kucing yang dititipkan.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim target As New FormBuatLaporan()
        target.StayId = selectedStayId
        target.CatName = selectedCat
        Navigator.GoWithInstance(Me, "buatLaporan", target, String.Empty)
    End Sub

    Private Sub btnCheckInOut_Click(sender As Object, e As EventArgs) Handles btnCheckInOut.Click
        Navigator.Go(Me, "checkInOut", Function() New FormCheckInOut())
    End Sub

    Private Sub btnRiwayat_Click(sender As Object, e As EventArgs) Handles btnRiwayat.Click
        Navigator.Go(Me, "riwayatLayanan", Function() New FormRiwayatLayanan())
    End Sub
End Class
