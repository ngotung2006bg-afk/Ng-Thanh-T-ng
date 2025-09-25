Imports System.Data.SqlClient

Public Class PhieuNhapForm
    Private Cart As New List(Of CartItem)

    Private Sub PhieuNhapForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts()
        RefreshCart()
    End Sub

    Private Sub LoadProducts()
        dgvProductsPN.DataSource = DBHelper.GetDataTable("SELECT MaSP, TenSP, DonGia, SoLuong FROM SanPham")
    End Sub

    Private Sub btnPN_AddToCart_Click(sender As Object, e As EventArgs) Handles btnPN_AddToCart.Click
        Dim maSP As Integer
        If Not Integer.TryParse(txtPN_MaSP.Text, maSP) Then
            MessageBox.Show("Nhập MaSP hợp lệ (hoặc double click sản phẩm).")
            Return
        End If
        Dim so As Integer
        If Not Integer.TryParse(txtPN_SoLuong.Text, so) Or so <= 0 Then MessageBox.Show("Số lượng > 0") : Return
        Dim dg As Decimal
        If Not Decimal.TryParse(txtPN_DonGia.Text, dg) Then MessageBox.Show("Đơn giá không hợp lệ") : Return

        Dim r = Cart.FirstOrDefault(Function(x) x.MaSP = maSP)
        If r IsNot Nothing Then
            r.SoLuong += so
            r.DonGia = dg
        Else
            ' Lấy tên sản phẩm
            Dim dt = DBHelper.GetDataTable("SELECT TenSP FROM SanPham WHERE MaSP=@id", New List(Of SqlParameter) From {New SqlParameter("@id", maSP)})
            Dim ten = If(dt.Rows.Count > 0, dt.Rows(0)("TenSP").ToString(), "SP" & maSP)
            Cart.Add(New CartItem With {.MaSP = maSP, .TenSP = ten, .DonGia = dg, .SoLuong = so})
        End If
        RefreshCart()
    End Sub

    Private Sub RefreshCart()
        Dim dt As New DataTable
        dt.Columns.Add("MaSP", GetType(Integer))
        dt.Columns.Add("TenSP")
        dt.Columns.Add("DonGia", GetType(Decimal))
        dt.Columns.Add("SoLuong", GetType(Integer))
        dt.Columns.Add("ThanhTien", GetType(Decimal))
        For Each it In Cart
            dt.Rows.Add(it.MaSP, it.TenSP, it.DonGia, it.SoLuong, it.ThanhTien)
        Next
        dgvPN_Cart.DataSource = dt
        lblPN_Total.Text = Cart.Sum(Function(x) x.ThanhTien).ToString("N0")
    End Sub

    Private Sub btnPN_Save_Click(sender As Object, e As EventArgs) Handles btnPN_Save.Click
        If Cart.Count = 0 Then MessageBox.Show("Giỏ rỗng") : Return

        Using cn = DBHelper.GetConnection()
            cn.Open()
            Dim tran = cn.BeginTransaction()
            Try
                ' Insert PhieuNhap
                Dim cmdIns As New SqlCommand("INSERT INTO PhieuNhap (MaNV) VALUES (@MaNV); SELECT SCOPE_IDENTITY()", cn, tran)
                cmdIns.Parameters.AddWithValue("@MaNV", Session.CurrentUserId)
                Dim obj = cmdIns.ExecuteScalar()
                Dim maPN = Convert.ToInt32(obj)

                ' Insert ChiTietPN và cập nhật SanPham
                For Each it In Cart
                    Dim cmd1 As New SqlCommand("INSERT INTO ChiTietPN (MaPN, MaSP, SoLuong, DonGiaNhap) VALUES (@MaPN, @MaSP, @SoLuong, @DG)", cn, tran)
                    cmd1.Parameters.AddWithValue("@MaPN", maPN)
                    cmd1.Parameters.AddWithValue("@MaSP", it.MaSP)
                    cmd1.Parameters.AddWithValue("@SoLuong", it.SoLuong)
                    cmd1.Parameters.AddWithValue("@DG", it.DonGia)
                    cmd1.ExecuteNonQuery()

                    Dim cmdUp As New SqlCommand("UPDATE SanPham SET SoLuong = SoLuong + @q WHERE MaSP=@id", cn, tran)
                    cmdUp.Parameters.AddWithValue("@q", it.SoLuong)
                    cmdUp.Parameters.AddWithValue("@id", it.MaSP)
                    cmdUp.ExecuteNonQuery()
                Next

                tran.Commit()
                MessageBox.Show("Lưu phiếu nhập thành công. Mã PN: " & maPN.ToString())
                Cart.Clear()
                RefreshCart()
                LoadProducts()
            Catch ex As Exception
                tran.Rollback()
                MessageBox.Show("Lỗi khi lưu phiếu nhập: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub dgvProductsPN_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductsPN.CellDoubleClick
        If e.RowIndex < 0 Then Return
        txtPN_MaSP.Text = dgvProductsPN.Rows(e.RowIndex).Cells("MaSP").Value.ToString()
        txtPN_DonGia.Text = dgvProductsPN.Rows(e.RowIndex).Cells("DonGia").Value.ToString()
        txtPN_SoLuong.Text = "1"
    End Sub
End Class
