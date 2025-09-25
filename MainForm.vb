Public Class MainForm
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Chào: " & Session.CurrentUserName
    End Sub

    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        Using f As New SanPhamForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnDanhMuc_Click(sender As Object, e As EventArgs) Handles btnDanhMuc.Click
        Using f As New DanhMucForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Using f As New KhachHangForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnPhieuNhap_Click(sender As Object, e As EventArgs) Handles btnPhieuNhap.Click
        Using f As New PhieuNhapForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnBanHang_Click(sender As Object, e As EventArgs) Handles btnBanHang.Click
        Using f As New HoaDonForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Using f As New HoaDonListForm()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub btnDangXuat_Click(sender As Object, e As EventArgs) Handles btnDangXuat.Click
        Session.CurrentUserId = 0
        Session.CurrentUserName = ""
        Me.Hide()
        LoginForm.Show()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub
End Class
