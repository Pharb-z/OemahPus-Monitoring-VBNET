Imports System.Drawing
Imports System.Windows.Forms

' Sidebar 6-slot standar, dipakai form StafOperasional / StafAntarJemput / Owner.
' Target tiap slot bergantung role supaya tombol lama tetap relevan di form baru.
Module StandardNav
    ' RBAC asli tetap ModuleAccess; ini cuma membuka 2 slot tambahan untuk
    ' StafOperasional dan mengganti caption sesuai form tujuan per role.
    Public Sub ApplyMenu(ParamArray buttons As Button())
        ApplyMenuAccess(buttons)
        For Each b In buttons
            If b Is Nothing Then Continue For
            Select Case b.Name
                Case "btnMenuLayanan"
                    If UserSession.CurrentRole = "StafOperasional" Then
                        b.Visible = True
                        b.Text = "Riwayat Layanan"
                    ElseIf UserSession.CurrentRole = "StafAntarJemput" Then
                        b.Visible = True
                        b.Text = "Detail Pesanan"
                    End If
                Case "btnMenuLaporan"
                    If UserSession.CurrentRole = "StafOperasional" Then
                        b.Visible = True
                        b.Text = "Laporan Harian"
                    End If
                Case "btnMenuReservasi"
                    If UserSession.CurrentRole = "StafAntarJemput" Then
                        b.Visible = True
                        b.Text = "Jadwal Antar Jemput"
                    ElseIf UserSession.CurrentRole = "StafOperasional" Then
                        b.Visible = True
                        b.Text = "Check In & Out"
                    End If
                Case "btnMenuCustomer"
                    If UserSession.CurrentRole = "Owner" Then b.Text = "Kandang"
                Case "btnMenuPemeriksaanKucing"
                    If UserSession.CurrentRole = "Owner" Then b.Text = "Riwayat"
            End Select
        Next

        ' Rapatkan slot yang tersisa setelah menu disembunyikan RBAC.
        If buttons.Length > 0 AndAlso buttons(0) IsNot Nothing Then
            NavLayout.Reflow(buttons(0).Parent)
        End If
    End Sub

    ' Form tanpa tombol Logout cukup pakai versi menu saja.
    Public Sub WireMenu(f As Form, dash As Button, layanan As Button, customer As Button,
                        medis As Button, reservasi As Button, laporan As Button, akun As Button)
        AddHandler dash.Click, Sub(s As Object, e As EventArgs)
                                   Navigator.Go(f, "dashboard", Function() New FormDashboard())
                               End Sub
        AddHandler layanan.Click, Sub(s As Object, e As EventArgs) GoLayanan(f)
        AddHandler customer.Click, Sub(s As Object, e As EventArgs) GoCustomer(f)
        AddHandler medis.Click, Sub(s As Object, e As EventArgs) GoMedis(f)
        AddHandler reservasi.Click, Sub(s As Object, e As EventArgs) GoReservasi(f)
        AddHandler laporan.Click, Sub(s As Object, e As EventArgs) GoLaporan(f)
        AddHandler akun.Click, Sub(s As Object, e As EventArgs)
                                   Navigator.Go(f, "akun", Function() New FormAkunSaya())
                               End Sub
    End Sub

    Public Sub Wire(f As Form, dash As Button, layanan As Button, customer As Button,
                    medis As Button, reservasi As Button, laporan As Button,
                    akun As Button, logout As Button)
        WireMenu(f, dash, layanan, customer, medis, reservasi, laporan, akun)
        AddHandler logout.Click, Sub(s As Object, e As EventArgs) SessionActions.Logout(f)
    End Sub

    Public Sub GoLayanan(f As Form)
        If UserSession.CurrentRole = "StafOperasional" Then
            Navigator.Go(f, "riwayatLayanan", Function() New FormRiwayatLayanan())
        ElseIf UserSession.CurrentRole = "StafAntarJemput" Then
            GoDetailPesanan(f)
        Else
            Navigator.Go(f, "layanan", Function() New FormDataPaketLayanan())
        End If
    End Sub

    Public Sub GoCustomer(f As Form)
        If UserSession.CurrentRole = "Owner" Then
            Navigator.Go(f, "kandang", Function() New FormKandang())
        Else
            Navigator.Go(f, "customer", Function() New FormCustomer())
        End If
    End Sub

    Public Sub GoMedis(f As Form)
        If UserSession.CurrentRole = "Owner" Then
            Navigator.Go(f, "riwayatOwner", Function() New FormRiwayatOwner())
        Else
            Navigator.Go(f, "medis", Function() New FormMedisKucing())
        End If
    End Sub

    Public Sub GoReservasi(f As Form)
        If UserSession.CurrentRole = "StafOperasional" Then
            Navigator.Go(f, "checkInOut", Function() New FormCheckInOut())
        Else
            Navigator.Go(f, "jadwal", Function() New FormJadwalAntarJemput())
        End If
    End Sub

    Public Sub GoLaporan(f As Form)
        If UserSession.CurrentRole = "StafOperasional" Then
            Navigator.Go(f, "dailyReport", Function() New FormDailyReport())
        Else
            Navigator.Go(f, "laporan", Function() New FormReport())
        End If
    End Sub

    ' Slot "Detail Pesanan" kurir butuh id pengiriman; pakai tugas terdekat yang belum selesai,
    ' kalau kosong arahkan ke Jadwal (mengikuti perilaku prototipe yang mengalihkan tanpa ?id).
    Private Sub GoDetailPesanan(f As Form)
        Try
            Dim id As Object = Scalar(
                "SELECT delivery_id FROM deliveries WHERE assigned_to=@uid " &
                "ORDER BY (status='Selesai'), schedule_at LIMIT 1",
                P("@uid", UserSession.CurrentUserId))
            If id Is Nothing OrElse id Is DBNull.Value Then
                MessageBox.Show("Belum ada tugas antar jemput. Membuka menu Jadwal.",
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Navigator.Go(f, "jadwal", Function() New FormJadwalAntarJemput())
                Return
            End If
            Dim target As New FormDetailAntarJemput()
            target.DeliveryId = Convert.ToInt32(id)
            Navigator.GoWithInstance(f, "detailAntarJemput", target, String.Empty)
        Catch ex As Exception
            MessageBox.Show("Gagal membuka detail pesanan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module

' Grid tampilan: kunci edit/resize/urutan kolom & baris, tapi teks panjang
' dibungkus dan tinggi baris menyesuaikan supaya tetap terbaca.
' Grid input (FormReservasiWizard.dgvLayanan) menimpa ReadOnly setelah Register.
Module GridBaca
    Public Sub Pasang(form As Form)
        If form Is Nothing Then Return
        For Each grid As DataGridView In SemuaGrid(form)
            Atur(grid)
        Next
        ' Grid yang dibuat programatik setelah Register (mis. form konfirmasi).
        AddHandler form.ControlAdded, Sub(s, e)
                                          Dim grid As DataGridView = TryCast(e.Control, DataGridView)
                                          If grid IsNot Nothing Then Atur(grid)
                                      End Sub
    End Sub

    Private Sub Atur(grid As DataGridView)
        If grid Is Nothing Then Return
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeColumns = False
        grid.AllowUserToResizeRows = False
        grid.AllowUserToOrderColumns = False
        grid.RowHeadersVisible = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
        grid.RowTemplate.MinimumHeight = 24
        AturKolom(grid)
        ' Kolom dari DataSource baru muncul setelah binding.
        RemoveHandler grid.DataBindingComplete, AddressOf SelesaiBind
        AddHandler grid.DataBindingComplete, AddressOf SelesaiBind
    End Sub

    Private Sub AturKolom(grid As DataGridView)
        For Each kolom As DataGridViewColumn In grid.Columns
            kolom.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub SelesaiBind(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        Dim grid As DataGridView = TryCast(sender, DataGridView)
        If grid IsNot Nothing Then AturKolom(grid)
    End Sub

    Private Iterator Function SemuaGrid(parent As Control) As System.Collections.Generic.IEnumerable(Of DataGridView)
        For Each anak As Control In parent.Controls
            Dim grid As DataGridView = TryCast(anak, DataGridView)
            If grid IsNot Nothing Then Yield grid
            For Each sub_ As DataGridView In SemuaGrid(anak)
                Yield sub_
            Next
        Next
    End Function
End Module

' Overlay "Tidak ada data" di atas grid kosong. Label dibuat sekali per grid,
' lalu tinggal di-toggle. Dipanggil setelah DataSource di-set.
Module GridEmptyState
    Public Sub TampilkanKosong(grid As DataGridView, pesan As String)
        If grid Is Nothing OrElse grid.Parent Is Nothing Then Return

        Dim nama As String = "lblEmpty_" & grid.Name
        Dim lbl As Label = grid.Parent.Controls.OfType(Of Label)().
            FirstOrDefault(Function(x) x.Name = nama)

        If lbl Is Nothing Then
            lbl = New Label() With {
                .Name = nama,
                .TextAlign = ContentAlignment.MiddleCenter,
                .BackColor = Color.White,
                .ForeColor = Color.Gray,
                .Font = New Font("Segoe UI", 10F, FontStyle.Italic),
                .Visible = False
            }
            grid.Parent.Controls.Add(lbl)
        End If

        lbl.Bounds = grid.Bounds
        lbl.Text = pesan
        lbl.Visible = grid.Rows.Count = 0
        If lbl.Visible Then lbl.BringToFront()
    End Sub
End Module

' Rapikan posisi tombol sidebar yang terlihat supaya tidak menyisakan slot
' bolong ketika sebagian menu disembunyikan RBAC. Dipanggil setelah visibilitas final.
Module NavLayout
    Private Const StartLeft As Integer = 38
    Private Const StartTop As Integer = 160
    Private Const Gap As Integer = 60

    Public Sub Reflow(sidebar As Control)
        If sidebar Is Nothing Then Return
        Dim f = sidebar.FindForm()
        ' Saat Load, form belum tampil sehingga Control.Visible masih False
        ' (getter ikut parent). Tunda reflow ke Shown agar visibilitas terdeteksi.
        If f IsNot Nothing AndAlso f.Visible Then
            DoReflow(sidebar)
        ElseIf f IsNot Nothing Then
            AddHandler f.Shown, Sub(s, e) DoReflow(sidebar)
        Else
            DoReflow(sidebar)
        End If
    End Sub

    Private Sub DoReflow(sidebar As Control)
        Dim items As List(Of Button) = sidebar.Controls.OfType(Of Button)().
            Where(Function(b) b.Visible AndAlso
                              (b.Name.StartsWith("btnMenu", StringComparison.Ordinal) OrElse
                               b.Name = "btnLogout")).
            OrderBy(Function(b) b.Top).
            ThenBy(Function(b) b.Left).
            ToList()

        Dim y As Integer = StartTop
        For Each b As Button In items
            b.Left = StartLeft
            b.Top = y
            y += Gap
        Next
    End Sub
End Module
