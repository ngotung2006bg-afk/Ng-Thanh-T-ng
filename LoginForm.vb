Imports System.Data.SqlClient

Public Class LoginForm
    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        If String.IsNullOrWhiteSpace(txtTaiKhoan.Text) Or String.IsNullOrWhiteSpace(txtMatKhau.Text) Then
            MessageBox.Show("Nhập tài khoản và mật khẩu.")
            Return
        End If

        Dim sql = "SELECT MaNV, TenNV FROM NhanVien WHERE TaiKhoan=@tk AND MatKhau=@mk"
        Dim ps As New List(Of SqlParameter) From {
            New SqlParameter("@tk", txtTaiKhoan.Text.Trim()),
            New SqlParameter("@mk", txtMatKhau.Text.Trim())
        }
        Dim dt = DBHelper.GetDataTable(sql, ps)
        If dt.Rows.Count > 0 Then
            Session.CurrentUserId = Convert.ToInt32(dt.Rows(0)("MaNV"))
            Session.CurrentUserName = dt.Rows(0)("TenNV").ToString()
            MessageBox.Show("Đăng nhập thành công. Chào " & Session.CurrentUserName)
            Me.Hide()
            Dim f As New MainForm()
            f.Show()
        Else
            MessageBox.Show("Sai tài khoản hoặc mật khẩu.")
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub
End Class
