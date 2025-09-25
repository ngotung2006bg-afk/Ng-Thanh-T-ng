Imports System.Data.SqlClient

Public Class HoaDonListForm
    Private Sub HoaDonListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHoaDon()
    End Sub

    Private Sub LoadHoaDon(Optional fromDate As DateTime? = Nothing, Optional toDate As DateTime? = Nothing)
        Dim sql = "SELECT MaHD, NgayLap, MaKH, MaNV, TongTien FROM HoaDon"
        Dim ps As New List(Of SqlParameter)
        If fromDate.HasValue And toDate.HasValue Then
            sql &= " WHERE NgayLap BETWEEN @from AND @to"
            ps.Add(New SqlParameter("@from", fromDate.Value.Date))
            ps.Add(New SqlParameter("@to", toDate.Value.Date.AddDays(1).AddSeconds(-1)))
        End If
        sql &= " ORDER BY NgayLap DESC"
        dgvHoaDonList.DataSource = DBHelper.GetDataTable(sql, If(ps.Count > 0, ps, Nothing))
    End Sub

    Private Sub dgvHoaDonList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHoaDonList.CellClick
        If e.RowIndex < 0 Then Return
        Dim id = dgvHoaDonList.Rows(e.RowIndex).Cells("MaHD").Value
        dgvChiTietHD.DataSource = DBHelper.GetDataTable("SELECT MaSP, SoLuong, DonGia, ThanhTien FROM ChiTietHD WHERE MaHD=@id", New List(Of SqlParameter) From {New SqlParameter("@id", id)})
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        LoadHoaDon(dtpFrom.Value, dtpTo.Value)
    End Sub
End Class
