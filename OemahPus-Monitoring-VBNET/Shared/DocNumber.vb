Imports MySql.Data.MySqlClient

' Nomor dokumen harian dari number_sequences.
' Satu koneksi + transaksi supaya increment dan pembacaan atomik (tidak kembar).
Module DocNumber
    Public Function NextNo(prefix As String) As String
        Dim key As String = Today.ToString("yyyyMMdd")
        Dim hari As Date = Today

        Using conn As New MySqlConnection(ModuleKoneksi.strKoneksi)
            conn.Open()
            Using tran As MySqlTransaction = conn.BeginTransaction()
                ' INSERT ... ON DUPLICATE KEY UPDATE mengunci baris sampai commit,
                ' jadi pemanggil lain menunggu dan tidak membaca nomor yang sama.
                Using cmd As New MySqlCommand(
                    "INSERT INTO number_sequences (prefix, seq_date, last_number) VALUES (@p, @d, 1) " &
                    "ON DUPLICATE KEY UPDATE last_number = last_number + 1", conn, tran)
                    cmd.Parameters.AddWithValue("@p", prefix)
                    cmd.Parameters.AddWithValue("@d", hari)
                    cmd.ExecuteNonQuery()
                End Using

                Dim n As Integer
                Using cmd As New MySqlCommand(
                    "SELECT last_number FROM number_sequences WHERE prefix=@p AND seq_date=@d FOR UPDATE",
                    conn, tran)
                    cmd.Parameters.AddWithValue("@p", prefix)
                    cmd.Parameters.AddWithValue("@d", hari)
                    n = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                tran.Commit()
                Return prefix & key & n.ToString("D4")
            End Using
        End Using
    End Function
End Module