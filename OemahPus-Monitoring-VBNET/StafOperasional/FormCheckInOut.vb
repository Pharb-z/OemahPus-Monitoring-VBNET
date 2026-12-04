Imports System.Data

Public Class FormCheckInOut
    Private Sub FormCheckInOut_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Navigator.Register("checkInOut", Me)
        StandardNav.Wire(Me, btnMenuDashboard, btnMenuLayanan, btnMenuCustomer,
                         btnMenuPemeriksaanKucing, btnMenuReservasi, btnMenuLaporan,
                         btnMenuAkun, btnLogout)
        StandardNav.ApplyMenu(btnMenuDashboard, btnMenuLayanan, btnMenuCustomer,
                        btnMenuPemeriksaanKucing, btnMenuReservasi, btnMenuLaporan, btnMenuAkun)

        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMode.Items.Clear()
        cmbMode.Items.Add("Check In")
        cmbMode.Items.Add("Check Out")
        cmbMode.SelectedIndex = 0
        cmbReservasi.DropDownStyle = ComboBoxStyle.DropDownList
        btnProses.Text = "Proses Check In"
        LoadReservations()
    End Sub

    Private Sub LoadReservations()
        Try
            Dim table As DataTable
            If cmbMode.Text = "Check Out" Then
                table = GetTable(
                    "SELECT s.stay_id AS id, CONCAT(r.reservation_no, ' - ', c.cat_name) AS display " &
                    "FROM stay_records s INNER JOIN reservations r ON s.reservation_id=r.reservation_id " &
                    "INNER JOIN cats c ON r.cat_id=c.cat_id WHERE s.checkout_at IS NULL " &
                    "ORDER BY s.checkin_at")
                lblInfo.Text = "Check Out: pilih kucing yang masih menginap."
            Else
                table = GetTable(
                    "SELECT r.reservation_id AS id, CONCAT(r.reservation_no, ' - ', c.cat_name) AS display " &
                    "FROM reservations r INNER JOIN cats c ON r.cat_id=c.cat_id " &
                    "WHERE r.status='Dikonfirmasi' AND NOT EXISTS " &
                    "(SELECT 1 FROM stay_records s WHERE s.reservation_id=r.reservation_id) " &
                    "ORDER BY r.check_in_date")
                lblInfo.Text = "Check In: reservasi Dikonfirmasi belum punya catatan menginap."
            End If
            cmbReservasi.DisplayMember = "display"
            cmbReservasi.ValueMember = "id"
            cmbReservasi.DataSource = table
            If table.Rows.Count = 0 Then
                lblInfo.Text &= " (tidak ada data)"
            End If
            MuatInfoKesehatan()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat reservasi: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMode.SelectedIndexChanged
        If cmbMode.SelectedIndex < 0 Then Return
        btnProses.Text = If(cmbMode.Text = "Check Out", "Proses Check Out", "Proses Check In")
        KosongkanInfoKesehatan()
        LoadReservations()
    End Sub

    Private Sub cmbReservasi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbReservasi.SelectedIndexChanged
        MuatInfoKesehatan()
    End Sub

    Private Sub KosongkanInfoKesehatan()
        lblNamaKucing.Text = "-"
        lblTanggalPemeriksaan.Text = "-"
        txtBerat.Clear()
        txtSuhu.Clear()
        chkParasit.Checked = False
        chkParasit.Text = "Temuan parasit: -"
        txtCatatan.Clear()
    End Sub

    ' Data kesehatan hanya tampilan; sumbernya pemeriksaan medis terakhir untuk kucing ini.
    Private Sub MuatInfoKesehatan()
        KosongkanInfoKesehatan()
        If cmbReservasi.SelectedValue Is Nothing Then
            btnProses.Enabled = False
            Return
        End If
        Try
            Dim selectedId As Integer = Convert.ToInt32(cmbReservasi.SelectedValue)
            Dim reservationId As Integer = selectedId
            If cmbMode.Text = "Check Out" Then
                Dim rid As Object = Scalar(
                    "SELECT reservation_id FROM stay_records WHERE stay_id=@id", P("@id", selectedId))
                If rid Is Nothing OrElse rid Is DBNull.Value Then
                    btnProses.Enabled = False
                    Return
                End If
                reservationId = Convert.ToInt32(rid)
            End If

            Dim exam As DataTable = GetTable(
                "SELECT c.cat_name, ce.examination_date, ce.weight, ce.body_temperature, " &
                "ce.parasite_finding, ce.health_notes " &
                "FROM cat_examinations ce INNER JOIN cats c ON ce.cat_id=c.cat_id " &
                "WHERE ce.cat_id=(SELECT cat_id FROM reservations WHERE reservation_id=@rid) " &
                "ORDER BY ce.examination_date DESC, ce.examination_id DESC LIMIT 1",
                P("@rid", reservationId))
            If exam.Rows.Count = 0 Then
                lblInfo.Text = "Belum ada pemeriksaan medis untuk kucing ini. Input dulu di menu Pemeriksaan Kucing."
                btnProses.Enabled = (cmbMode.Text = "Check Out")
                Return
            End If

            Dim r As DataRow = exam.Rows(0)
            lblNamaKucing.Text = Convert.ToString(r("cat_name"))
            lblTanggalPemeriksaan.Text = Convert.ToDateTime(r("examination_date")).ToString("dd-MM-yyyy HH:mm")
            txtBerat.Text = Convert.ToDecimal(r("weight")).ToString("N2") & " kg"
            txtSuhu.Text = Convert.ToDecimal(r("body_temperature")).ToString("N2") & " °C"
            Dim parasit As String = Convert.ToString(r("parasite_finding"))
            chkParasit.Text = "Temuan parasit: " & parasit
            chkParasit.Checked = String.Equals(parasit.Trim(), "Ditemukan", StringComparison.OrdinalIgnoreCase)
            txtCatatan.Text = Convert.ToString(r("health_notes"))
            lblInfo.Text = If(cmbMode.Text = "Check Out",
                              "Check Out: data kesehatan dari pemeriksaan terakhir (hanya tampilan).",
                              "Check In: data kesehatan diambil dari pemeriksaan terakhir.")
            btnProses.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data kesehatan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            btnProses.Enabled = False
        End Try
    End Sub

    Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnProses.Click
        If cmbReservasi.SelectedValue Is Nothing Then
            MessageBox.Show("Pilih reservasi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim id As Integer = Convert.ToInt32(cmbReservasi.SelectedValue)

        If cmbMode.Text = "Check Out" Then
            If MessageBox.Show("Proses Check Out untuk reservasi ini?", "Konfirmasi",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If
        End If

        Try
            btnProses.Enabled = False
            Dim ok As Boolean
            If cmbMode.Text = "Check In" Then
                ok = ProcessCheckIn(id)
            Else
                ok = ProcessCheckOut(id)
            End If
            If ok Then
                LoadReservations()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memproses: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            MuatInfoKesehatan()
        End Try
    End Sub

    Private Function ProcessCheckIn(stayReservationId As Integer) As Boolean
        Tx(Sub(conn, tran)
               ' Ambil pemeriksaan medis terakhir kucing ini; check-in tanpa data medis ditolak.
               Dim exam As Object = ScalarIn(conn, tran,
                   "SELECT ce.examination_id FROM cat_examinations ce " &
                   "INNER JOIN reservations r ON r.cat_id=ce.cat_id " &
                   "WHERE r.reservation_id=@rid " &
                   "ORDER BY ce.examination_date DESC, ce.examination_id DESC LIMIT 1",
                   P("@rid", stayReservationId))
               If exam Is Nothing OrElse exam Is DBNull.Value Then
                   Throw New InvalidOperationException("Belum ada pemeriksaan medis untuk kucing ini.")
               End If

               ExecIn(conn, tran,
                   "INSERT INTO stay_records (reservation_id, checked_in_by, weight_kg, temperature_c, " &
                   "parasite_found, health_notes) " &
                   "SELECT @rid, @by, ce.weight, ce.body_temperature, " &
                   "CASE WHEN ce.parasite_finding='Ditemukan' THEN 1 ELSE 0 END, " &
                   "LEFT(ce.health_notes, 255) " &
                   "FROM cat_examinations ce WHERE ce.examination_id=@examId",
                   P("@rid", stayReservationId), P("@by", UserSession.CurrentUserId),
                   P("@examId", Convert.ToInt32(exam)))
               ExecIn(conn, tran, "UPDATE reservations SET status='CheckIn' WHERE reservation_id=@id",
                      P("@id", stayReservationId))

               ' Wajib ada kandang kosong; kalau habis, seluruh check-in di-rollback.
               ' FOR UPDATE mengunci baris supaya dua check-in paralel tidak ambil kandang sama.
               Dim cage As Object = ScalarIn(conn, tran,
                   "SELECT cage_id FROM cages WHERE status='Tersedia' ORDER BY cage_id LIMIT 1 FOR UPDATE")
               If cage Is Nothing OrElse cage Is DBNull.Value Then
                   Throw New InvalidOperationException("Tidak ada kandang tersedia. Check-in dibatalkan.")
               End If
               Dim cageId As Integer = Convert.ToInt32(cage)
               ExecIn(conn, tran, "UPDATE cages SET status='Terisi' WHERE cage_id=@id", P("@id", cageId))
               ExecIn(conn, tran, "UPDATE reservations SET cage_id=@cid WHERE reservation_id=@id",
                      P("@cid", cageId), P("@id", stayReservationId))
           End Sub)
        MessageBox.Show("Check In berhasil.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Return True
    End Function

    Private Function ProcessCheckOut(stayId As Integer) As Boolean
        Tx(Sub(conn, tran)
               ' Baca kandang di dalam tx yang sama, kunci barisnya selama proses.
               Dim cage As Object = ScalarIn(conn, tran,
                   "SELECT r.cage_id FROM reservations r " &
                   "INNER JOIN stay_records s ON r.reservation_id=s.reservation_id " &
                   "WHERE s.stay_id=@sid FOR UPDATE",
                   P("@sid", stayId))
               Dim affected As Integer = ExecIn(conn, tran,
                   "UPDATE stay_records SET checkout_at=NOW(), checked_out_by=@by " &
                   "WHERE stay_id=@sid AND checkout_at IS NULL",
                   P("@by", UserSession.CurrentUserId), P("@sid", stayId))
               If affected = 0 Then Throw New InvalidOperationException("Kucing ini sudah check-out.")
               ExecIn(conn, tran, "UPDATE reservations SET status='Selesai' WHERE reservation_id=" &
                   "(SELECT reservation_id FROM stay_records WHERE stay_id=@sid)", P("@sid", stayId))
               If cage IsNot Nothing AndAlso cage IsNot DBNull.Value Then
                   ExecIn(conn, tran, "UPDATE cages SET status='Tersedia' WHERE cage_id=@id",
                          P("@id", Convert.ToInt32(cage)))
               End If
           End Sub)
        MessageBox.Show("Check Out berhasil.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Return True
    End Function
End Class
