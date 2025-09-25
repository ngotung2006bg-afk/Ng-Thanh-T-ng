Imports System.Data.SqlClient

Public Class SanPhamForm
    Private Sub SanPhamForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDanhMuc()
        LoadSanPham()
    End Sub

    Private Sub LoadDanhMuc()
        cboDM.DataSource = DBHelper.GetDataTable("SELECT MaDM, TenDM FROM DanhMucSP")
        cboDM.DisplayMember = "TenDM"
        cboDM.ValueMember = "MaDM"
    End Sub

    Private Sub LoadSanPham()
        Dim sql = "SELECT MaSP, TenSP, DonGia, SoLuong, DonVi, MoTa, MaDM FROM SanPham ORDER BY MaSP"
        dgvSanPham.DataSource = DBHelper.GetDataTable(sql)
        ' cấu hình DGV nếu cần
    End Sub

    Private Sub btnSP_Them_Click(sender As Object, e As EventArgs) Handles btnSP_Them.Click
        If String.IsNullOrWhiteSpace(txtTenSP.Text) Then
            MessageBox.Show("Nhập tên sản phẩm.")
            Return
        End If
        Dim ps As New List(Of SqlParameter) From {
            New SqlParameter("@Ten", txtTenSP.Text.Trim()),
            New SqlParameter("@DonGia", If(String.IsNullOrWhiteSpace(txtDonGia.Text), 0, Decimal.Parse(txtDonGia.Text))),
            New SqlParameter("@SoLuong", If(String.IsNullOrWhiteSpace(txtSoLuong.Text), 0, Integer.Parse(txtSoLuong.Text))),
            New SqlParameter("@DonVi", txtDonVi.Text.Trim()),
            New SqlParameter("@MoTa", txtMoTa.Text.Trim()),
            New SqlParameter("@MaDM", If(cboDM.SelectedValue, DBNull.Value))
        }
        DBHelper.ExecuteNonQuery("INSERT INTO SanPham (TenSP, DonGia, SoLuong, DonVi, MoTa, MaDM) VALUES (@Ten,@DonGia,@SoLuong,@DonVi,@MoTa,@MaDM)", ps)
        LoadSanPham()
    End Sub

    Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellClick
        If e.RowIndex < 0 Then Return
        Dim r = dgvSanPham.Rows(e.RowIndex)
        txtMaSP.Text = r.Cells("MaSP").Value.ToString()
        txtTenSP.Text = r.Cells("TenSP").Value.ToString()
        txtDonGia.Text = r.Cells("DonGia").Value.ToString()
        txtSoLuong.Text = r.Cells("SoLuong").Value.ToString()
        txtDonVi.Text = If(r.Cells("DonVi").Value IsNot Nothing, r.Cells("DonVi").Value.ToString(), "")
        txtMoTa.Text = If(r.Cells("MoTa").Value IsNot Nothing, r.Cells("MoTa").Value.ToString(), "")
        If r.Cells("MaDM").Value IsNot Nothing Then
            cboDM.SelectedValue = r.Cells("MaDM").Value
        End If
    End Sub

    Private Sub btnSP_Sua_Click(sender As Object, e As EventArgs) Handles btnSP_Sua.Click
        If String.IsNullOrWhiteSpace(txtMaSP.Text) Then Return
        Dim ps As New List(Of SqlParameter) From {
            New SqlParameter("@MaSP", Integer.Parse(txtMaSP.Text)),
            New SqlParameter("@Ten", txtTenSP.Text.Trim()),
            New SqlParameter("@DonGia", Decimal.Parse(If(String.IsNullOrWhiteSpace(txtDonGia.Text), "0", txtDonGia.Text))),
            New SqlParameter("@SoLuong", Integer.Parse(If(String.IsNullOrWhiteSpace(txtSoLuong.Text), "0", txtSoLuong.Text))),
            New SqlParameter("@DonVi", txtDonVi.Text.Trim()),
            New SqlParameter("@MoTa", txtMoTa.Text.Trim()),
            New SqlParameter("@MaDM", If(cboDM.SelectedValue, DBNull.Value))
        }
        DBHelper.ExecuteNonQuery("UPDATE SanPham SET TenSP=@Ten, DonGia=@DonGia, SoLuong=@SoLuong, DonVi=@DonVi, MoTa=@MoTa, MaDM=@MaDM WHERE MaSP=@MaSP", ps)
        LoadSanPham()
    End Sub

    Private Sub btnSP_Xoa_Click(sender As Object, e As EventArgs) Handles btnSP_Xoa.Click
        If String.IsNullOrWhiteSpace(txtMaSP.Text) Then Return
        If MessageBox.Show("Xóa sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            DBHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSP=@id", New List(Of SqlParameter) From {New SqlParameter("@id", Integer.Parse(txtMaSP.Text))})
            LoadSanPham()
        End If
    End Sub

    Private Sub btnSP_LamMoi_Click(sender As Object, e As EventArgs) Handles btnSP_LamMoi.Click
        txtMaSP.Clear() : txtTenSP.Clear() : txtDonGia.Clear() : txtSoLuong.Clear() : txtDonVi.Clear() : txtMoTa.Clear()
        LoadSanPham()
    End Sub

    Private Sub btnSP_Search_Click(sender As Object, e As EventArgs) Handles btnSP_Search.Click
        Dim k = txtSP_Search.Text.Trim()
        Dim sql = "SELECT MaSP, TenSP, DonGia, SoLuong, DonVi, MoTa, MaDM FROM SanPham WHERE TenSP LIKE @k OR MaSP LIKE @k"
        dgvSanPham.DataSource = DBHelper.GetDataTable(sql, New List(Of SqlParameter) From {New SqlParameter("@k", "%" & k & "%")})
    End Sub
End Class
