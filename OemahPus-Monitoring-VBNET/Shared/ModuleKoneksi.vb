Imports MySql.Data.MySqlClient

Module ModuleKoneksi
    ' Kredensial bisa di-override lewat environment variable OEMAH_CONN.
    ' Fallback di bawah hanya untuk MySQL lokal default (dev).
    Public strKoneksi As String = KoneksiDariEnv()
    Public koneksi As MySqlConnection

    Private Function KoneksiDariEnv() As String
        Dim custom As String = Environment.GetEnvironmentVariable("OEMAH_CONN")
        If Not String.IsNullOrWhiteSpace(custom) Then Return custom
        Return "server=127.0.0.1;port=3306;user id=root;password=;database=OmiDB"
    End Function

    ' Sub untuk membuka koneksi ke database
    Public Sub BukaKoneksi()
        Try
            ' Mengecek apakah koneksi belum ada atau sedang tertutup
            If koneksi Is Nothing OrElse koneksi.State = ConnectionState.Closed Then
                koneksi = New MySqlConnection(strKoneksi)
                koneksi.Open()
            End If
        Catch ex As Exception
            ' Pesan ini akan muncul jika koneksi gagal (misalnya MySQL belum dinyalakan)
            MessageBox.Show("Gagal terhubung ke database: " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Sub untuk menutup koneksi database
    Public Sub TutupKoneksi()
        Try
            If koneksi IsNot Nothing AndAlso koneksi.State = ConnectionState.Open Then
                koneksi.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menutup koneksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module