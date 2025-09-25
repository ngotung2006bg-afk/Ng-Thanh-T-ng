Imports System.Data.SqlClient

Public Class DanhMucForm
    Private Sub DanhMucForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDanhMuc()
    End Sub

    Private Sub LoadDanhMuc()
        dgvDanhMuc.DataSource = DBHelper.GetDataTable("SELECT MaDM, TenDM FROM DanhMucSP ORDER BY MaDM")
    End Sub

    Private Sub btnDM_Them_Click(sender As Object, e As EventArgs) Handles btnDM_Them.Click
        If String.IsNullOrWhiteSpace(txtTenDM.Text) Then Return
        DBHelper.ExecuteNonQuery("INSERT INTO DanhMucSP (TenDM) VALUES (@t)", New List(Of SqlParameter) From {
            New SqlParameter("@t", txtTenDM.Text.Trim())
        })
        LoadDanhMuc()
    End Sub

    Private Sub btnDM_Sua_Click(sender As Object, e As EventArgs) Handles btnDM_Sua.Click
        If dgvDanhMuc.CurrentRow Is Nothing Then Return
        Dim id = dgvDanhMuc.CurrentRow.Cells("MaDM").Value
        DBHelper.ExecuteNonQuery("UPDATE DanhMucSP SET TenDM=@t WHERE MaDM=@id", New List(Of SqlParameter) From {
            New SqlParameter("@t", txtTenDM.Text.Trim()),
            New SqlParameter("@id", id)
        })
        LoadDanhMuc()
    End Sub

    Private Sub btnDM_Xoa_Click(sender As Object, e As EventArgs) Handles btnDM_Xoa.Click
        If dgvDanhMuc.CurrentRow Is Nothing Then Return
        Dim id = dgvDanhMuc.CurrentRow.Cells("MaDM").Value
        If MessageBox.Show("Xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            DBHelper.ExecuteNonQuery("DELETE FROM DanhMucSP WHERE MaDM=@id", New List(Of SqlParameter) From {
                New SqlParameter("@id", id)
            })
            LoadDanhMuc()
        End If
    End Sub

    Private Sub dgvDanhMuc_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDanhMuc.CellClick
        If e.RowIndex < 0 Then Return
        txtTenDM.Text = dgvDanhMuc.Rows(e.RowIndex).Cells("TenDM").Value.ToString()
    End Sub
End Class
