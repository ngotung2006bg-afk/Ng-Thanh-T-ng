<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SanPhamForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvSanPham = New System.Windows.Forms.DataGridView()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.txtDonVi = New System.Windows.Forms.TextBox()
        Me.txtMoTa = New System.Windows.Forms.TextBox()
        Me.cboDM = New System.Windows.Forms.ComboBox()
        Me.btnSP_Them = New System.Windows.Forms.Button()
        Me.btnSP_Sua = New System.Windows.Forms.Button()
        Me.btnSP_Xoa = New System.Windows.Forms.Button()
        Me.btnSP_LamMoi = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtSP_Search = New System.Windows.Forms.TextBox()
        Me.btnSP_Search = New System.Windows.Forms.Button()
        CType(Me.dgvSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvSanPham
        '
        Me.dgvSanPham.AllowUserToAddRows = False
        Me.dgvSanPham.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSanPham.Location = New System.Drawing.Point(552, 109)
        Me.dgvSanPham.Name = "dgvSanPham"
        Me.dgvSanPham.ReadOnly = True
        Me.dgvSanPham.RowHeadersWidth = 62
        Me.dgvSanPham.RowTemplate.Height = 28
        Me.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSanPham.Size = New System.Drawing.Size(532, 360)
        Me.dgvSanPham.TabIndex = 0
        '
        'txtTenSP
        '
        Me.txtTenSP.Location = New System.Drawing.Point(159, 157)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(264, 26)
        Me.txtTenSP.TabIndex = 1
        '
        'txtDonGia
        '
        Me.txtDonGia.Location = New System.Drawing.Point(159, 205)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(173, 26)
        Me.txtDonGia.TabIndex = 1
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(159, 248)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(173, 26)
        Me.txtSoLuong.TabIndex = 1
        '
        'txtDonVi
        '
        Me.txtDonVi.Location = New System.Drawing.Point(159, 316)
        Me.txtDonVi.Name = "txtDonVi"
        Me.txtDonVi.Size = New System.Drawing.Size(173, 26)
        Me.txtDonVi.TabIndex = 1
        '
        'txtMoTa
        '
        Me.txtMoTa.Location = New System.Drawing.Point(159, 372)
        Me.txtMoTa.Name = "txtMoTa"
        Me.txtMoTa.Size = New System.Drawing.Size(226, 26)
        Me.txtMoTa.TabIndex = 1
        '
        'cboDM
        '
        Me.cboDM.FormattingEnabled = True
        Me.cboDM.Location = New System.Drawing.Point(132, 441)
        Me.cboDM.Name = "cboDM"
        Me.cboDM.Size = New System.Drawing.Size(298, 28)
        Me.cboDM.TabIndex = 2
        '
        'btnSP_Them
        '
        Me.btnSP_Them.BackColor = System.Drawing.SystemColors.Info
        Me.btnSP_Them.Location = New System.Drawing.Point(32, 539)
        Me.btnSP_Them.Name = "btnSP_Them"
        Me.btnSP_Them.Size = New System.Drawing.Size(102, 40)
        Me.btnSP_Them.TabIndex = 3
        Me.btnSP_Them.Text = "Thêm "
        Me.btnSP_Them.UseVisualStyleBackColor = False
        '
        'btnSP_Sua
        '
        Me.btnSP_Sua.BackColor = System.Drawing.SystemColors.Info
        Me.btnSP_Sua.Location = New System.Drawing.Point(169, 539)
        Me.btnSP_Sua.Name = "btnSP_Sua"
        Me.btnSP_Sua.Size = New System.Drawing.Size(102, 40)
        Me.btnSP_Sua.TabIndex = 3
        Me.btnSP_Sua.Text = "Sửa"
        Me.btnSP_Sua.UseVisualStyleBackColor = False
        '
        'btnSP_Xoa
        '
        Me.btnSP_Xoa.BackColor = System.Drawing.SystemColors.Info
        Me.btnSP_Xoa.Location = New System.Drawing.Point(311, 539)
        Me.btnSP_Xoa.Name = "btnSP_Xoa"
        Me.btnSP_Xoa.Size = New System.Drawing.Size(102, 40)
        Me.btnSP_Xoa.TabIndex = 3
        Me.btnSP_Xoa.Text = "Xóa"
        Me.btnSP_Xoa.UseVisualStyleBackColor = False
        '
        'btnSP_LamMoi
        '
        Me.btnSP_LamMoi.BackColor = System.Drawing.SystemColors.Info
        Me.btnSP_LamMoi.Location = New System.Drawing.Point(436, 539)
        Me.btnSP_LamMoi.Name = "btnSP_LamMoi"
        Me.btnSP_LamMoi.Size = New System.Drawing.Size(102, 40)
        Me.btnSP_LamMoi.TabIndex = 3
        Me.btnSP_LamMoi.Text = "Làm Mới"
        Me.btnSP_LamMoi.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 163)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(114, 20)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Tên Sản Phẩm"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(54, 205)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 20)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Đơn Giá "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(44, 254)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(82, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Số Lượng "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(69, 322)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Đơn Vị"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(73, 378)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Mô Tả"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(40, 449)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Danh Mục "
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(159, 109)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(226, 26)
        Me.txtMaSP.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(24, 15)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(416, 46)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "QUẢN LÝ SẢN PHẨM"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(17, 115)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(109, 20)
        Me.Label8.TabIndex = 4
        Me.Label8.Text = "Mã Sản Phẩm"
        '
        'txtSP_Search
        '
        Me.txtSP_Search.Location = New System.Drawing.Point(732, 49)
        Me.txtSP_Search.Name = "txtSP_Search"
        Me.txtSP_Search.Size = New System.Drawing.Size(309, 26)
        Me.txtSP_Search.TabIndex = 1
        '
        'btnSP_Search
        '
        Me.btnSP_Search.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.btnSP_Search.Location = New System.Drawing.Point(611, 32)
        Me.btnSP_Search.Name = "btnSP_Search"
        Me.btnSP_Search.Size = New System.Drawing.Size(103, 61)
        Me.btnSP_Search.TabIndex = 3
        Me.btnSP_Search.Text = "tìm kiếm theo tên/ID"
        Me.btnSP_Search.UseVisualStyleBackColor = False
        '
        'SanPhamForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1130, 665)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnSP_LamMoi)
        Me.Controls.Add(Me.btnSP_Xoa)
        Me.Controls.Add(Me.btnSP_Sua)
        Me.Controls.Add(Me.btnSP_Search)
        Me.Controls.Add(Me.btnSP_Them)
        Me.Controls.Add(Me.cboDM)
        Me.Controls.Add(Me.txtSP_Search)
        Me.Controls.Add(Me.txtMaSP)
        Me.Controls.Add(Me.txtMoTa)
        Me.Controls.Add(Me.txtDonVi)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.txtTenSP)
        Me.Controls.Add(Me.dgvSanPham)
        Me.Name = "SanPhamForm"
        Me.Text = "SanPhamForm"
        CType(Me.dgvSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvSanPham As DataGridView
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtDonVi As TextBox
    Friend WithEvents txtMoTa As TextBox
    Friend WithEvents cboDM As ComboBox
    Friend WithEvents btnSP_Them As Button
    Friend WithEvents btnSP_Sua As Button
    Friend WithEvents btnSP_Xoa As Button
    Friend WithEvents btnSP_LamMoi As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtSP_Search As TextBox
    Friend WithEvents btnSP_Search As Button
End Class
