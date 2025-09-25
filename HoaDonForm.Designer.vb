<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HoaDonForm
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
        Me.dgvProductsSale = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSale_MaSP = New System.Windows.Forms.TextBox()
        Me.txtSale_SoLuong = New System.Windows.Forms.TextBox()
        Me.btnSale_Add = New System.Windows.Forms.Button()
        Me.dgvSale_Cart = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblSale_Total = New System.Windows.Forms.Label()
        Me.cboKH = New System.Windows.Forms.ComboBox()
        Me.btnSale_Checkout = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.dgvProductsSale, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvSale_Cart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvProductsSale
        '
        Me.dgvProductsSale.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvProductsSale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductsSale.Location = New System.Drawing.Point(50, 60)
        Me.dgvProductsSale.Name = "dgvProductsSale"
        Me.dgvProductsSale.RowHeadersWidth = 62
        Me.dgvProductsSale.RowTemplate.Height = 28
        Me.dgvProductsSale.Size = New System.Drawing.Size(1008, 150)
        Me.dgvProductsSale.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(81, 259)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "│Mã SP:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(81, 305)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "│Số lượng:"
        '
        'txtSale_MaSP
        '
        Me.txtSale_MaSP.BackColor = System.Drawing.SystemColors.Control
        Me.txtSale_MaSP.Location = New System.Drawing.Point(223, 253)
        Me.txtSale_MaSP.Name = "txtSale_MaSP"
        Me.txtSale_MaSP.Size = New System.Drawing.Size(197, 26)
        Me.txtSale_MaSP.TabIndex = 2
        '
        'txtSale_SoLuong
        '
        Me.txtSale_SoLuong.BackColor = System.Drawing.SystemColors.Control
        Me.txtSale_SoLuong.Location = New System.Drawing.Point(223, 299)
        Me.txtSale_SoLuong.Name = "txtSale_SoLuong"
        Me.txtSale_SoLuong.Size = New System.Drawing.Size(197, 26)
        Me.txtSale_SoLuong.TabIndex = 2
        '
        'btnSale_Add
        '
        Me.btnSale_Add.BackColor = System.Drawing.Color.LightGreen
        Me.btnSale_Add.Location = New System.Drawing.Point(85, 357)
        Me.btnSale_Add.Name = "btnSale_Add"
        Me.btnSale_Add.Size = New System.Drawing.Size(113, 33)
        Me.btnSale_Add.TabIndex = 3
        Me.btnSale_Add.Text = "thêm vào giỏ"
        Me.btnSale_Add.UseVisualStyleBackColor = False
        '
        'dgvSale_Cart
        '
        Me.dgvSale_Cart.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvSale_Cart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSale_Cart.Location = New System.Drawing.Point(694, 228)
        Me.dgvSale_Cart.Name = "dgvSale_Cart"
        Me.dgvSale_Cart.RowHeadersWidth = 62
        Me.dgvSale_Cart.RowTemplate.Height = 28
        Me.dgvSale_Cart.Size = New System.Drawing.Size(364, 180)
        Me.dgvSale_Cart.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(709, 445)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 20)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "│ KH:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(709, 493)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 20)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "│ Tổng:"
        '
        'lblSale_Total
        '
        Me.lblSale_Total.AutoSize = True
        Me.lblSale_Total.Location = New System.Drawing.Point(803, 493)
        Me.lblSale_Total.Name = "lblSale_Total"
        Me.lblSale_Total.Size = New System.Drawing.Size(57, 20)
        Me.lblSale_Total.TabIndex = 1
        Me.lblSale_Total.Text = "Label1"
        '
        'cboKH
        '
        Me.cboKH.BackColor = System.Drawing.SystemColors.Control
        Me.cboKH.Location = New System.Drawing.Point(790, 442)
        Me.cboKH.Name = "cboKH"
        Me.cboKH.Size = New System.Drawing.Size(226, 28)
        Me.cboKH.TabIndex = 4
        '
        'btnSale_Checkout
        '
        Me.btnSale_Checkout.BackColor = System.Drawing.Color.PaleGreen
        Me.btnSale_Checkout.Location = New System.Drawing.Point(713, 549)
        Me.btnSale_Checkout.Name = "btnSale_Checkout"
        Me.btnSale_Checkout.Size = New System.Drawing.Size(113, 33)
        Me.btnSale_Checkout.TabIndex = 3
        Me.btnSale_Checkout.Text = "Thanh toán"
        Me.btnSale_Checkout.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(456, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(186, 46)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Hóa Đơn"
        '
        'HoaDonForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(1114, 621)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cboKH)
        Me.Controls.Add(Me.btnSale_Checkout)
        Me.Controls.Add(Me.btnSale_Add)
        Me.Controls.Add(Me.txtSale_SoLuong)
        Me.Controls.Add(Me.txtSale_MaSP)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblSale_Total)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvSale_Cart)
        Me.Controls.Add(Me.dgvProductsSale)
        Me.Name = "HoaDonForm"
        Me.Text = "HoaDonForm"
        CType(Me.dgvProductsSale, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvSale_Cart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvProductsSale As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSale_MaSP As TextBox
    Friend WithEvents txtSale_SoLuong As TextBox
    Friend WithEvents btnSale_Add As Button
    Friend WithEvents dgvSale_Cart As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblSale_Total As Label
    Friend WithEvents cboKH As ComboBox
    Friend WithEvents btnSale_Checkout As Button
    Friend WithEvents Label5 As Label
End Class
