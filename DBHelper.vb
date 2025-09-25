Imports System.Data.SqlClient

Public Module DBHelper
    ' Thay connection string cho phù hợp máy bạn nếu cần
    Public ConnectionString As String = "Data Source=DESKTOP-3QNL0KN\SQLEXPRESS;Initial Catalog=QLBanHang;Integrated Security=True"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function

    Public Function GetDataTable(sql As String, Optional params As List(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using cn = GetConnection()
            Using cmd As New SqlCommand(sql, cn)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(sql As String, Optional params As List(Of SqlParameter) = Nothing) As Integer
        Using cn = GetConnection()
            cn.Open()
            Using cmd As New SqlCommand(sql, cn)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuteScalar(sql As String, Optional params As List(Of SqlParameter) = Nothing) As Object
        Using cn = GetConnection()
            cn.Open()
            Using cmd As New SqlCommand(sql, cn)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params.ToArray())
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function
End Module
