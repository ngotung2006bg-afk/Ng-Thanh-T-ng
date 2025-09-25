<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.btnSanPham = New System.Windows.Forms.Button()
        Me.btnDanhMuc = New System.Windows.Forms.Button()
        Me.btnKhachHang = New System.Windows.Forms.Button()
        Me.btnBanHang = New System.Windows.Forms.Button()
        Me.btnPhieuNhap = New System.Windows.Forms.Button()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnHoaDon = New System.Windows.Forms.Button()
        Me.btnDangXuat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnSanPham
        '
        Me.btnSanPham.BackColor = System.Drawing.Color.LightCyan
        Me.btnSanPham.Location = New System.Drawing.Point(81, 159)
        Me.btnSanPham.Name = "btnSanPham"
        Me.btnSanPham.Size = New System.Drawing.Size(138, 71)
        Me.btnSanPham.TabIndex = 0
        Me.btnSanPham.Text = "Sản Phẩm"
        Me.btnSanPham.UseVisualStyleBackColor = False
        '
        'btnDanhMuc
        '
        Me.btnDanhMuc.BackColor = System.Drawing.Color.Pink
        Me.btnDanhMuc.Location = New System.Drawing.Point(316, 159)
        Me.btnDanhMuc.Name = "btnDanhMuc"
        Me.btnDanhMuc.Size = New System.Drawing.Size(138, 71)
        Me.btnDanhMuc.TabIndex = 0
        Me.btnDanhMuc.Text = "Quản lý Danh mục"
        Me.btnDanhMuc.UseVisualStyleBackColor = False
        '
        'btnKhachHang
        '
        Me.btnKhachHang.BackColor = System.Drawing.Color.Aqua
        Me.btnKhachHang.Location = New System.Drawing.Point(81, 266)
        Me.btnKhachHang.Name = "btnKhachHang"
        Me.btnKhachHang.Size = New System.Drawing.Size(138, 71)
        Me.btnKhachHang.TabIndex = 0
        Me.btnKhachHang.Text = "Khách hàng"
        Me.btnKhachHang.UseVisualStyleBackColor = False
        '
        'btnBanHang
        '
        Me.btnBanHang.BackColor = System.Drawing.Color.PowderBlue
        Me.btnBanHang.Location = New System.Drawing.Point(81, 375)
        Me.btnBanHang.Name = "btnBanHang"
        Me.btnBanHang.Size = New System.Drawing.Size(138, 71)
        Me.btnBanHang.TabIndex = 0
        Me.btnBanHang.Text = "Bán hàng"
        Me.btnBanHang.UseVisualStyleBackColor = False
        '
        'btnPhieuNhap
        '
        Me.btnPhieuNhap.BackColor = System.Drawing.Color.LavenderBlush
        Me.btnPhieuNhap.Location = New System.Drawing.Point(316, 375)
        Me.btnPhieuNhap.Name = "btnPhieuNhap"
        Me.btnPhieuNhap.Size = New System.Drawing.Size(138, 71)
        Me.btnPhieuNhap.TabIndex = 0
        Me.btnPhieuNhap.Text = "Phiếu nhập"
        Me.btnPhieuNhap.UseVisualStyleBackColor = False
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font(".VnAvantH", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.Location = New System.Drawing.Point(145, 42)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(242, 56)
        Me.lblWelcome.TabIndex = 1
        Me.lblWelcome.Text = "Chào Bạn "
        '
        'btnHoaDon
        '
        Me.btnHoaDon.BackColor = System.Drawing.Color.LightPink
        Me.btnHoaDon.Location = New System.Drawing.Point(316, 266)
        Me.btnHoaDon.Name = "btnHoaDon"
        Me.btnHoaDon.Size = New System.Drawing.Size(138, 71)
        Me.btnHoaDon.TabIndex = 0
        Me.btnHoaDon.Text = "Hóa đơn"
        Me.btnHoaDon.UseVisualStyleBackColor = False
        '
        'btnDangXuat
        '
        Me.btnDangXuat.BackColor = System.Drawing.Color.LightCyan
        Me.btnDangXuat.Location = New System.Drawing.Point(81, 483)
        Me.btnDangXuat.Name = "btnDangXuat"
        Me.btnDangXuat.Size = New System.Drawing.Size(138, 71)
        Me.btnDangXuat.TabIndex = 0
        Me.btnDangXuat.Text = "Đăng xuất"
        Me.btnDangXuat.UseVisualStyleBackColor = False
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(683, 613)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.btnPhieuNhap)
        Me.Controls.Add(Me.btnDangXuat)
        Me.Controls.Add(Me.btnHoaDon)
        Me.Controls.Add(Me.btnBanHang)
        Me.Controls.Add(Me.btnKhachHang)
        Me.Controls.Add(Me.btnDanhMuc)
        Me.Controls.Add(Me.btnSanPham)
        Me.Name = "MainForm"
        Me.Text = "MainForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSanPham As Button
    Friend WithEvents btnDanhMuc As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnBanHang As Button
    Friend WithEvents btnPhieuNhap As Button
    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnHoaDon As Button
    Friend WithEvents btnDangXuat As Button
End Class
