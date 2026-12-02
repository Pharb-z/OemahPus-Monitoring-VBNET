Imports System.Windows.Forms
Imports System.Collections.Generic

' Rutin logout bersama untuk semua sidebar (staff, kurir, owner, pelanggan).
' Flag AppState.LoggingOut harus di-set SEBELUM Navigator.Clear, karena Clear
' menutup FormDashboard dan FormClosing-nya akan memanggil Application.Exit.
Module SessionActions
    Public Sub Logout(f As Form)
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        AppState.LoggingOut = True
        ' Tutup form asal dulu selagi LoggingOut=True (guard FormCloseGuard mengizinkan).
        If f IsNot Nothing AndAlso Not f.IsDisposed Then f.Close()
        Navigator.Clear()
        UserSession.Clear()
        FormLogin.Show()
        FormLogin.Activate()
    End Sub
End Module

' X di form sekunder tidak boleh meninggalkan aplikasi tanpa window (FormLogin &
' dashboard ter-Hide). Ubah jadi "kembali ke dashboard". FormDashboard dikecualikan
' (punya handler FormClosing sendiri yang menutup aplikasi). Dipasang dari Navigator.Register.
Module FormCloseGuard
    Private ReadOnly terpasang As New HashSet(Of Form)()

    Public Sub Pasang(f As Form)
        If f Is Nothing OrElse TypeOf f Is FormDashboard Then Return
        If Not terpasang.Add(f) Then Return

        AddHandler f.FormClosing, Sub(s, e)
                                      If e.CloseReason <> CloseReason.UserClosing Then Return
                                      If AppState.LoggingOut Then Return
                                      e.Cancel = True
                                      Navigator.Go(f, "dashboard", Function() New FormDashboard())
                                  End Sub
        AddHandler f.FormClosed, Sub(s, e) terpasang.Remove(f)
        AddHandler f.Disposed, Sub(s, e) terpasang.Remove(f)
    End Sub
End Module