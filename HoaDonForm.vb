Imports System.Data.SqlClient

Public Class HoaDonForm
    Private Cart As New List(Of CartItem)

    Private Sub HoaDonForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts()
        LoadKhachHang()
        RefreshCart()
    End Sub

    Private Sub LoadProducts()
        dgvProductsSale.DataSource = DBHelper.GetDataTable("SELECT MaSP, TenSP, DonGia, SoLuong FROM SanPham")
    End Sub

    Private Sub LoadKhachHang()
        Dim dt = DBHelper.GetDataTable("SELECT MaKH, TenKH FROM KhachHang")
        Dim dt2 As New DataTable
        dt2.Columns.Add("MaKH")
        dt2.Columns.Add("TenKH")
        dt2.Rows.Add(DBNull.Value, "Khách lẻ")
        For Each r As DataRow In dt.Rows
            dt2.Rows.Add(r("MaKH"), r("TenKH"))
        Next
        cboKH.DataSource = dt2
        cboKH.DisplayMember = "TenKH"
        cboKH.ValueMember = "MaKH"
    End Sub

    Private Sub btnSale_Add_Click(sender As Object, e As EventArgs) Handles btnSale_Add.Click
        Dim maSP As Integer
        If Not Integer.TryParse(txtSale_MaSP.Text, maSP) Then
            MessageBox.Show("Nhập MaSP hợp lệ.")
            Return
        End If
        Dim so As Integer
        If Not Integer.TryParse(txtSale_SoLuong.Text, so) Or so <= 0 Then MessageBox.Show("Số lượng > 0") : Return

        Dim dt = DBHelper.GetDataTable("SELECT TenSP, DonGia, SoLuong FROM SanPham WHERE MaSP=@id", New List(Of SqlParameter) From {New SqlParameter("@id", maSP)})
        If dt.Rows.Count = 0 Then MessageBox.Show("SP không tồn tại") : Return
        Dim avail = Convert.ToInt32(dt.Rows(0)("SoLuong"))
        If so > avail Then MessageBox.Show("Không đủ tồn kho. Tồn: " & avail) : Return

        Dim ten = dt.Rows(0)("TenSP").ToString()
        Dim dg = Convert.ToDecimal(dt.Rows(0)("DonGia"))
        Dim exItem = Cart.FirstOrDefault(Function(x) x.MaSP = maSP)
        If exItem IsNot Nothing Then
            If exItem.SoLuong + so > avail Then MessageBox.Show("Vượt tồn kho khi cộng") : Return
            exItem.SoLuong += so
        Else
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
        dgvSale_Cart.DataSource = dt
        lblSale_Total.Text = Cart.Sum(Function(x) x.ThanhTien).ToString("N0")
    End Sub

    Private Sub btnSale_Checkout_Click(sender As Object, e As EventArgs) Handles btnSale_Checkout.Click
        If Cart.Count = 0 Then MessageBox.Show("Giỏ hàng trống") : Return

        Using cn = DBHelper.GetConnection()
            cn.Open()
            Dim tran = cn.BeginTransaction()
            Try
                ' Insert HoaDon
                Dim cmdIns As New SqlCommand("INSERT INTO HoaDon (MaKH, MaNV, TongTien) VALUES (@MaKH, @MaNV, @TongTien); SELECT SCOPE_IDENTITY()", cn, tran)
                Dim maKHParam As Object = If(cboKH.SelectedValue Is Nothing OrElse String.IsNullOrEmpty(cboKH.SelectedValue.ToString()), DBNull.Value, cboKH.SelectedValue)
                cmdIns.Parameters.AddWithValue("@MaKH", If(maKHParam Is DBNull.Value, DBNull.Value, maKHParam))
                cmdIns.Parameters.AddWithValue("@MaNV", Session.CurrentUserId)
                cmdIns.Parameters.AddWithValue("@TongTien", Cart.Sum(Function(x) x.ThanhTien))
                Dim obj = cmdIns.ExecuteScalar()
                Dim maHD = Convert.ToInt32(obj)

                ' Insert ChiTietHD and update stock (atomic)
                For Each it In Cart
                    ' Insert chi tiết
                    Dim cmdDet As New SqlCommand("INSERT INTO ChiTietHD (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, @MaSP, @SoLuong, @DonGia)", cn, tran)
                    cmdDet.Parameters.AddWithValue("@MaHD", maHD)
                    cmdDet.Parameters.AddWithValue("@MaSP", it.MaSP)
                    cmdDet.Parameters.AddWithValue("@SoLuong", it.SoLuong)
                    cmdDet.Parameters.AddWithValue("@DonGia", it.DonGia)
                    cmdDet.ExecuteNonQuery()

                    ' Cập nhật tồn: đảm bảo không âm
                    Dim cmdUp As New SqlCommand("UPDATE SanPham SET SoLuong = SoLuong - @q WHERE MaSP=@id AND SoLuong >= @q", cn, tran)
                    cmdUp.Parameters.AddWithValue("@q", it.SoLuong)
                    cmdUp.Parameters.AddWithValue("@id", it.MaSP)
                    Dim aff = cmdUp.ExecuteNonQuery()
                    If aff = 0 Then
                        Throw New Exception("Không đủ tồn kho cho SP: " & it.TenSP)
                    End If
                Next

                tran.Commit()
                MessageBox.Show("Thanh toán thành công. Mã Hóa đơn: " & maHD.ToString())
                Cart.Clear()
                RefreshCart()
                LoadProducts()
            Catch ex As Exception
                tran.Rollback()
                MessageBox.Show("Lỗi khi tạo hóa đơn: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub dgvProductsSale_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductsSale.CellDoubleClick
        If e.RowIndex < 0 Then Return
        txtSale_MaSP.Text = dgvProductsSale.Rows(e.RowIndex).Cells("MaSP").Value.ToString()
        txtSale_SoLuong.Text = "1"
    End Sub
End Class
