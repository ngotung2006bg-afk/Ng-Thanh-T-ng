<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PhieuNhapForm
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvProductsPN = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnPN_AddToCart = New System.Windows.Forms.Button()
        Me.dgvPN_Cart = New System.Windows.Forms.DataGridView()
        Me.lblPN_Total = New System.Windows.Forms.Label()
        Me.btnPN_Save = New System.Windows.Forms.Button()
        Me.txtPN_MaSP = New System.Windows.Forms.TextBox()
        Me.txtPN_SoLuong = New System.Windows.Forms.TextBox()
        Me.txtPN_DonGia = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.dgvProductsPN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPN_Cart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(392, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(392, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PHIẾU NHẬP HÀNG"
        '
        'dgvProductsPN
        '
        Me.dgvProductsPN.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.dgvProductsPN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductsPN.Location = New System.Drawing.Point(54, 98)
        Me.dgvProductsPN.Name = "dgvProductsPN"
        Me.dgvProductsPN.RowHeadersWidth = 62
        Me.dgvProductsPN.RowTemplate.Height = 28
        Me.dgvProductsPN.Size = New System.Drawing.Size(1044, 151)
        Me.dgvProductsPN.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(111, 349)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "│Mã SP:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(111, 398)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "│Số lượng"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(111, 441)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 20)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "│Đơn giá:"
        '
        'btnPN_AddToCart
        '
        Me.btnPN_AddToCart.BackColor = System.Drawing.SystemColors.Info
        Me.btnPN_AddToCart.Location = New System.Drawing.Point(98, 499)
        Me.btnPN_AddToCart.Name = "btnPN_AddToCart"
        Me.btnPN_AddToCart.Size = New System.Drawing.Size(154, 47)
        Me.btnPN_AddToCart.TabIndex = 3
        Me.btnPN_AddToCart.Text = "Thêm Vào Giỏ"
        Me.btnPN_AddToCart.UseVisualStyleBackColor = False
        '
        'dgvPN_Cart
        '
        Me.dgvPN_Cart.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.dgvPN_Cart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPN_Cart.Location = New System.Drawing.Point(846, 269)
        Me.dgvPN_Cart.Name = "dgvPN_Cart"
        Me.dgvPN_Cart.RowHeadersWidth = 62
        Me.dgvPN_Cart.RowTemplate.Height = 28
        Me.dgvPN_Cart.Size = New System.Drawing.Size(291, 208)
        Me.dgvPN_Cart.TabIndex = 4
        '
        'lblPN_Total
        '
        Me.lblPN_Total.AutoSize = True
        Me.lblPN_Total.Location = New System.Drawing.Point(972, 512)
        Me.lblPN_Total.Name = "lblPN_Total"
        Me.lblPN_Total.Size = New System.Drawing.Size(57, 20)
        Me.lblPN_Total.TabIndex = 2
        Me.lblPN_Total.Text = "Label2"
        '
        'btnPN_Save
        '
        Me.btnPN_Save.BackColor = System.Drawing.SystemColors.Info
        Me.btnPN_Save.Location = New System.Drawing.Point(886, 550)
        Me.btnPN_Save.Name = "btnPN_Save"
        Me.btnPN_Save.Size = New System.Drawing.Size(130, 47)
        Me.btnPN_Save.TabIndex = 3
        Me.btnPN_Save.Text = "Lưu Phiếu Nhập"
        Me.btnPN_Save.UseVisualStyleBackColor = False
        '
        'txtPN_MaSP
        '
        Me.txtPN_MaSP.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.txtPN_MaSP.Location = New System.Drawing.Point(204, 349)
        Me.txtPN_MaSP.Name = "txtPN_MaSP"
        Me.txtPN_MaSP.Size = New System.Drawing.Size(280, 26)
        Me.txtPN_MaSP.TabIndex = 5
        '
        'txtPN_SoLuong
        '
        Me.txtPN_SoLuong.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.txtPN_SoLuong.Location = New System.Drawing.Point(204, 392)
        Me.txtPN_SoLuong.Name = "txtPN_SoLuong"
        Me.txtPN_SoLuong.Size = New System.Drawing.Size(280, 26)
        Me.txtPN_SoLuong.TabIndex = 5
        '
        'txtPN_DonGia
        '
        Me.txtPN_DonGia.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.txtPN_DonGia.Location = New System.Drawing.Point(204, 435)
        Me.txtPN_DonGia.Name = "txtPN_DonGia"
        Me.txtPN_DonGia.Size = New System.Drawing.Size(280, 26)
        Me.txtPN_DonGia.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(882, 512)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 20)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Tổng:"
        '
        'PhieuNhapForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1149, 666)
        Me.Controls.Add(Me.txtPN_DonGia)
        Me.Controls.Add(Me.txtPN_SoLuong)
        Me.Controls.Add(Me.txtPN_MaSP)
        Me.Controls.Add(Me.dgvPN_Cart)
        Me.Controls.Add(Me.btnPN_Save)
        Me.Controls.Add(Me.btnPN_AddToCart)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblPN_Total)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvProductsPN)
        Me.Controls.Add(Me.Label1)
        Me.Name = "PhieuNhapForm"
        Me.Text = "PhieuNhapForm"
        CType(Me.dgvProductsPN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPN_Cart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvProductsPN As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnPN_AddToCart As Button
    Friend WithEvents dgvPN_Cart As DataGridView
    Friend WithEvents lblPN_Total As Label
    Friend WithEvents btnPN_Save As Button
    Friend WithEvents txtPN_MaSP As TextBox
    Friend WithEvents txtPN_SoLuong As TextBox
    Friend WithEvents txtPN_DonGia As TextBox
    Friend WithEvents Label5 As Label
End Class
