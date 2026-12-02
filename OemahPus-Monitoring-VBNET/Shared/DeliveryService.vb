Imports MySql.Data.MySqlClient

' Pembuatan & pembatalan baris deliveries. Dipakai wizard reservasi (Jemput)
' dan konfirmasi StafOperasional (Antar). Selalu berjalan di dalam transaksi.
Module DeliveryService

    Public Function CreateDelivery(connection As MySqlConnection, transaction As MySqlTransaction,
                                   reservationId As Integer, deliveryType As String,
                                   scheduleAt As Date, address As String,
                                   assignedTo As Object) As Integer
        Dim kurir As Object = DBNull.Value
        If assignedTo IsNot Nothing AndAlso Not TypeOf assignedTo Is DBNull AndAlso
           Convert.ToInt32(assignedTo) > 0 Then
            kurir = assignedTo
        End If
        Return InsertIn(connection, transaction,
            "INSERT INTO deliveries (delivery_no, reservation_id, assigned_to, delivery_type, schedule_at, address, status) " &
            "VALUES (@no, @rid, @kurir, @tipe, @jadwal, @alamat, 'Dijadwalkan')",
            P("@no", DocNumber.NextNo("DLV")), P("@rid", reservationId),
            P("@kurir", kurir), P("@tipe", deliveryType), P("@jadwal", scheduleAt),
            P("@alamat", If(String.IsNullOrWhiteSpace(address), "-", address)))
    End Function

    ' Tetapkan kurir ke semua delivery reservasi yang belum dibatalkan.
    Public Sub AssignCourier(connection As MySqlConnection, transaction As MySqlTransaction,
                             reservationId As Integer, courierId As Object)
        If courierId Is Nothing OrElse TypeOf courierId Is DBNull OrElse
           Convert.ToInt32(courierId) <= 0 Then Return
        ExecIn(connection, transaction,
            "UPDATE deliveries SET assigned_to=@uid WHERE reservation_id=@rid AND status<>'Dibatalkan'",
            P("@uid", courierId), P("@rid", reservationId))
    End Sub

    ' Batalkan semua delivery reservasi yang belum selesai (tolak/batal).
    Public Sub CancelDeliveries(connection As MySqlConnection, transaction As MySqlTransaction,
                                reservationId As Integer)
        ExecIn(connection, transaction,
            "UPDATE deliveries SET status='Dibatalkan' WHERE reservation_id=@rid AND status<>'Selesai'",
            P("@rid", reservationId))
    End Sub
End Module