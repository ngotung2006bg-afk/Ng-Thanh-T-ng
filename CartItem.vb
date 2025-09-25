Public Class CartItem
    Public Property MaSP As Integer
    Public Property TenSP As String
    Public Property DonGia As Decimal
    Public Property SoLuong As Integer
    Public ReadOnly Property ThanhTien As Decimal
        Get
            Return DonGia * SoLuong
        End Get
    End Property
End Class
