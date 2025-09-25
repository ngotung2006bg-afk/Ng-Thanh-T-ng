<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class KhachHangForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvKhachHang = New System.Windows.Forms.DataGridView()
        Me.txtTenKH = New System.Windows.Forms.TextBox()
        Me.txtSDT = New System.Windows.Forms.TextBox()
        Me.txtDiaChi = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnKH_Them = New System.Windows.Forms.Button()
        Me.btnKH_Sua = New System.Windows.Forms.Button()
        Me.btnKH_Xoa = New System.Windows.Forms.Button()
        Me.txtMaKH = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnKH_LamMoi = New System.Windows.Forms.Button()
        CType(Me.dgvKhachHang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvKhachHang
        '
        Me.dgvKhachHang.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKhachHang.Location = New System.Drawing.Point(508, 111)
        Me.dgvKhachHang.Name = "dgvKhachHang"
        Me.dgvKhachHang.RowHeadersWidth = 62
        Me.dgvKhachHang.RowTemplate.Height = 28
        Me.dgvKhachHang.Size = New System.Drawing.Size(503, 333)
        Me.dgvKhachHang.TabIndex = 0
        '
        'txtTenKH
        '
        Me.txtTenKH.BackColor = System.Drawing.SystemColors.Control
        Me.txtTenKH.Location = New System.Drawing.Point(174, 211)
        Me.txtTenKH.Name = "txtTenKH"
        Me.txtTenKH.Size = New System.Drawing.Size(247, 26)
        Me.txtTenKH.TabIndex = 1
        '
        'txtSDT
        '
        Me.txtSDT.BackColor = System.Drawing.SystemColors.Control
        Me.txtSDT.Location = New System.Drawing.Point(174, 273)
        Me.txtSDT.Name = "txtSDT"
        Me.txtSDT.Size = New System.Drawing.Size(247, 26)
        Me.txtSDT.TabIndex = 1
        '
        'txtDiaChi
        '
        Me.txtDiaChi.BackColor = System.Drawing.SystemColors.Control
        Me.txtDiaChi.Location = New System.Drawing.Point(174, 335)
        Me.txtDiaChi.Name = "txtDiaChi"
        Me.txtDiaChi.Size = New System.Drawing.Size(247, 26)
        Me.txtDiaChi.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(36, 211)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Tên Khách Hàng "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(36, 279)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(113, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Số Điện Thoại "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(74, 341)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Địa Chỉ"
        '
        'btnKH_Them
        '
        Me.btnKH_Them.BackColor = System.Drawing.SystemColors.Info
        Me.btnKH_Them.Location = New System.Drawing.Point(12, 403)
        Me.btnKH_Them.Name = "btnKH_Them"
        Me.btnKH_Them.Size = New System.Drawing.Size(113, 41)
        Me.btnKH_Them.TabIndex = 3
        Me.btnKH_Them.Text = "Thêm "
        Me.btnKH_Them.UseVisualStyleBackColor = False
        '
        'btnKH_Sua
        '
        Me.btnKH_Sua.BackColor = System.Drawing.SystemColors.Info
        Me.btnKH_Sua.Location = New System.Drawing.Point(131, 403)
        Me.btnKH_Sua.Name = "btnKH_Sua"
        Me.btnKH_Sua.Size = New System.Drawing.Size(126, 41)
        Me.btnKH_Sua.TabIndex = 3
        Me.btnKH_Sua.Text = "Sửa"
        Me.btnKH_Sua.UseVisualStyleBackColor = False
        '
        'btnKH_Xoa
        '
        Me.btnKH_Xoa.BackColor = System.Drawing.Color.Salmon
        Me.btnKH_Xoa.Location = New System.Drawing.Point(263, 403)
        Me.btnKH_Xoa.Name = "btnKH_Xoa"
        Me.btnKH_Xoa.Size = New System.Drawing.Size(109, 41)
        Me.btnKH_Xoa.TabIndex = 3
        Me.btnKH_Xoa.Text = "Xóa"
        Me.btnKH_Xoa.UseVisualStyleBackColor = False
        '
        'txtMaKH
        '
        Me.txtMaKH.BackColor = System.Drawing.SystemColors.ControlLight
        Me.txtMaKH.Location = New System.Drawing.Point(174, 150)
        Me.txtMaKH.Name = "txtMaKH"
        Me.txtMaKH.ReadOnly = True
        Me.txtMaKH.Size = New System.Drawing.Size(247, 26)
        Me.txtMaKH.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(36, 156)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(123, 20)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Mã Khách Hàng"
        '
        'btnKH_LamMoi
        '
        Me.btnKH_LamMoi.BackColor = System.Drawing.Color.Chartreuse
        Me.btnKH_LamMoi.Location = New System.Drawing.Point(378, 403)
        Me.btnKH_LamMoi.Name = "btnKH_LamMoi"
        Me.btnKH_LamMoi.Size = New System.Drawing.Size(109, 41)
        Me.btnKH_LamMoi.TabIndex = 3
        Me.btnKH_LamMoi.Text = "Làm Mới"
        Me.btnKH_LamMoi.UseVisualStyleBackColor = False
        '
        'KhachHangForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1034, 556)
        Me.Controls.Add(Me.btnKH_LamMoi)
        Me.Controls.Add(Me.btnKH_Xoa)
        Me.Controls.Add(Me.btnKH_Sua)
        Me.Controls.Add(Me.btnKH_Them)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtDiaChi)
        Me.Controls.Add(Me.txtSDT)
        Me.Controls.Add(Me.txtMaKH)
        Me.Controls.Add(Me.txtTenKH)
        Me.Controls.Add(Me.dgvKhachHang)
        Me.Name = "KhachHangForm"
        Me.Text = "KhachHangForm"
        CType(Me.dgvKhachHang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvKhachHang As DataGridView
    Friend WithEvents txtTenKH As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnKH_Them As Button
    Friend WithEvents btnKH_Sua As Button
    Friend WithEvents btnKH_Xoa As Button
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnKH_LamMoi As Button
End Class
