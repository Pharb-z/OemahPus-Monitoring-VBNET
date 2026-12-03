Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions
Public Class FormLogin
    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        AcceptButton = btnLogin
        KeyPreview = True

        ' Tombol keluar aplikasi di pojok kanan atas form login.
        Dim btnKeluar As New Button() With {
            .Text = "Keluar",
            .Location = New Point(1010, 30),
            .Size = New Size(120, 40),
            .BackColor = Color.IndianRed,
            .ForeColor = Color.SeaShell,
            .Font = New Font("Segoe UI", 9F, FontStyle.Bold),
            .UseVisualStyleBackColor = False
        }
        AddHandler btnKeluar.Click, Sub(sender2, args) KeluarAplikasi()
        Controls.Add(btnKeluar)
        btnKeluar.BringToFront()
    End Sub

    ' Trigger tombol Esc untuk keluar aplikasi dari form login.
    Private Sub FormLogin_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            e.Handled = True
            KeluarAplikasi()
        End If
    End Sub

    Private Sub KeluarAplikasi()
        If MessageBox.Show("Keluar dari aplikasi?", "Konfirmasi Keluar",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' Flag logout harus di-reset begitu login tampil lagi, supaya menutup
    ' dashboard berikutnya kembali memicu Application.Exit.
    Private Sub FormLogin_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Visible Then AppState.LoggingOut = False
    End Sub

    ' Menampilkan atau menyembunyikan password
    Private Sub chkShowPassword_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles chkShowPassword.CheckedChanged

        txtPassword.UseSystemPasswordChar =
            Not chkShowPassword.Checked

    End Sub

    ' Proses Login
    Private Sub btnLogin_Click(sender As Object,
                               e As EventArgs) Handles btnLogin.Click

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Validasi input kosong
        If username = "" OrElse password = "" Then

            MessageBox.Show(
                "Username dan password wajib diisi.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return
        End If

        btnLogin.Enabled = False
        Try

            ' Mengambil data akun dari database
            Dim dt As DataTable = GetTable(
                "SELECT user_id, username, password_hash, " &
                "full_name, role, is_active " &
                "FROM users WHERE username = @username",
                P("@username", username)
            )

            ' Memeriksa keberadaan akun
            If dt.Rows.Count = 0 Then

                MessageBox.Show(
                    "Username atau password salah.",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                txtPassword.Clear()

                Return
            End If

            Dim user As DataRow = dt.Rows(0)

            Dim passwordHash As String =
                user("password_hash").ToString()

            Dim isActive As Boolean =
                Convert.ToBoolean(user("is_active"))

            ' Memeriksa password menggunakan BCrypt
            If Not BCrypt.Net.BCrypt.Verify(
                password,
                passwordHash
            ) Then

                MessageBox.Show(
                    "Username atau password salah.",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                txtPassword.Clear()

                Return
            End If

            ' Memeriksa status akun
            If Not isActive Then

                MessageBox.Show(
                    "Akun kamu sedang tidak aktif.",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                txtPassword.Clear()

                Return
            End If

            ' Menyimpan informasi pengguna ke UserSession
            UserSession.CurrentUserId =
            Convert.ToInt32(user("user_id"))

            UserSession.CurrentUsername =
            user("username").ToString()

            UserSession.CurrentRole =
            user("role").ToString()

            UserSession.CurrentFullName =
            user("full_name").ToString()

            ' BCrypt dipakai sebagai pengganti SHA-256 modul Week 13 (lebih kuat, salted).
            ' Semua role aktif masuk ke FormDashboard; RBAC mengatur menu yang terlihat.
            txtPassword.Clear()
            Navigator.Go(Me, "dashboard", Function() New FormDashboard())

        Catch ex As MySqlException

            ShowDatabaseError(ex)

        Catch ex As Exception

            ShowGeneralError(ex)

        Finally
            btnLogin.Enabled = True
        End Try



    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Using reg As New FormRegister()
            If reg.ShowDialog(Me) <> DialogResult.OK Then Return
            UserSession.CurrentUserId = reg.NewUserId
            UserSession.CurrentUsername = reg.NewUsername
            UserSession.CurrentFullName = reg.NewFullName
            UserSession.CurrentRole = "Pelanggan"
            txtPassword.Clear()
            Navigator.Go(Me, "dashboard", Function() New FormDashboard())
        End Using
    End Sub

    ' Menampilkan pesan kesalahan database
    Private Sub ShowDatabaseError(ex As MySqlException)

        MessageBox.Show(
            "Kesalahan database (" & ex.Number & "): " &
            ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

    End Sub

    ' Menampilkan pesan kesalahan umum
    Private Sub ShowGeneralError(ex As Exception)

        MessageBox.Show(
            "Terjadi kesalahan: " & ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
    End Sub


End Class