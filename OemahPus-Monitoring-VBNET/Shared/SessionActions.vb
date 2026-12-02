Imports System.Windows.Forms

' Rutin logout bersama untuk semua sidebar (staff, kurir, owner, pelanggan).
' Flag AppState.LoggingOut harus di-set SEBELUM Navigator.Clear, karena Clear
' menutup FormDashboard dan FormClosing-nya akan memanggil Application.Exit.
Module SessionActions
    Public Sub Logout(f As Form)
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        AppState.LoggingOut = True
        Navigator.Clear()
        UserSession.Clear()
        FormLogin.Show()
        FormLogin.Activate()
        If f IsNot Nothing AndAlso Not f.IsDisposed Then f.Close()
    End Sub
End Module