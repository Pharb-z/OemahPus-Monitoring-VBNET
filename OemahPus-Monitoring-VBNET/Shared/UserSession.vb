Module UserSession
    Public CurrentUserId As Integer
    Public CurrentUsername As String
    Public CurrentFullName As String
    Public CurrentRole As String

    ' Reset sesi saat logout supaya data user lama tidak terbawa ke login berikutnya.
    Public Sub Clear()
        CurrentUserId = 0
        CurrentUsername = String.Empty
        CurrentFullName = String.Empty
        CurrentRole = String.Empty
    End Sub
End Module

' Penanda proses logout. Dipakai FormDashboard_FormClosing supaya
' penutupan form saat logout tidak memicu Application.Exit.
Module AppState
    Public LoggingOut As Boolean
End Module
