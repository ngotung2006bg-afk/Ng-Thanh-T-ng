Imports System.Data.SqlClient

Public Class KhachHangForm
    Private Sub KhachHangForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadKH()
    End Sub

    Private Sub LoadKH()
        dgvKhachHang.DataSource = DBHelper.GetDataTable("SELECT MaKH, TenKH, SDT, DiaChi FROM KhachHang")
    End Sub

    Private Sub btnKH_Them_Click(sender As Object, e As EventArgs) Handles btnKH_Them.Click
        Dim ps = New List(Of SqlParameter) From {
            New SqlParameter("@Ten", txtTenKH.Text.Trim()),
            New SqlParameter("@SDT", txtSDT.Text.Trim()),
            New SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
        }
        DBHelper.ExecuteNonQuery("INSERT INTO KhachHang (TenKH, SDT, DiaChi) VALUES (@Ten, @SDT, @DiaChi)", ps)
        LoadKH()
    End Sub

    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex < 0 Then Return
        Dim r = dgvKhachHang.Rows(e.RowIndex)
        txtMaKH.Text = r.Cells("MaKH").Value.ToString()
        txtTenKH.Text = r.Cells("TenKH").Value.ToString()
        txtSDT.Text = If(r.Cells("SDT").Value IsNot Nothing, r.Cells("SDT").Value.ToString(), "")
        txtDiaChi.Text = If(r.Cells("DiaChi").Value IsNot Nothing, r.Cells("DiaChi").Value.ToString(), "")
    End Sub

    Private Sub btnKH_Sua_Click(sender As Object, e As EventArgs) Handles btnKH_Sua.Click
        If String.IsNullOrWhiteSpace(txtMaKH.Text) Then Return
        Dim ps = New List(Of SqlParameter) From {
            New SqlParameter("@MaKH", Integer.Parse(txtMaKH.Text)),
            New SqlParameter("@Ten", txtTenKH.Text.Trim()),
            New SqlParameter("@SDT", txtSDT.Text.Trim()),
            New SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
        }
        DBHelper.ExecuteNonQuery("UPDATE KhachHang SET TenKH=@Ten, SDT=@SDT, DiaChi=@DiaChi WHERE MaKH=@MaKH", ps)
        LoadKH()
    End Sub

    Private Sub btnKH_Xoa_Click(sender As Object, e As EventArgs) Handles btnKH_Xoa.Click
        If String.IsNullOrWhiteSpace(txtMaKH.Text) Then Return
        If MessageBox.Show("Xóa khách hàng?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            DBHelper.ExecuteNonQuery("DELETE FROM KhachHang WHERE MaKH=@id", New List(Of SqlParameter) From {New SqlParameter("@id", Integer.Parse(txtMaKH.Text))})
            LoadKH()
        End If
    End Sub
End Class
