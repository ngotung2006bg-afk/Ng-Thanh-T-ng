<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DanhMucForm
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
        Me.dgvDanhMuc = New System.Windows.Forms.DataGridView()
        Me.btnDM_Them = New System.Windows.Forms.Button()
        Me.btnDM_Sua = New System.Windows.Forms.Button()
        Me.btnDM_Xoa = New System.Windows.Forms.Button()
        Me.btnDM_LamMoi = New System.Windows.Forms.Button()
        Me.txtTenDM = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.dgvDanhMuc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvDanhMuc
        '
        Me.dgvDanhMuc.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvDanhMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDanhMuc.GridColor = System.Drawing.SystemColors.Control
        Me.dgvDanhMuc.Location = New System.Drawing.Point(262, 270)
        Me.dgvDanhMuc.Name = "dgvDanhMuc"
        Me.dgvDanhMuc.RowHeadersWidth = 62
        Me.dgvDanhMuc.RowTemplate.Height = 28
        Me.dgvDanhMuc.Size = New System.Drawing.Size(466, 150)
        Me.dgvDanhMuc.TabIndex = 0
        '
        'btnDM_Them
        '
        Me.btnDM_Them.BackColor = System.Drawing.Color.LightGreen
        Me.btnDM_Them.Location = New System.Drawing.Point(283, 451)
        Me.btnDM_Them.Name = "btnDM_Them"
        Me.btnDM_Them.Size = New System.Drawing.Size(75, 70)
        Me.btnDM_Them.TabIndex = 1
        Me.btnDM_Them.Text = "Thêm"
        Me.btnDM_Them.UseVisualStyleBackColor = False
        '
        'btnDM_Sua
        '
        Me.btnDM_Sua.BackColor = System.Drawing.Color.GreenYellow
        Me.btnDM_Sua.Location = New System.Drawing.Point(411, 451)
        Me.btnDM_Sua.Name = "btnDM_Sua"
        Me.btnDM_Sua.Size = New System.Drawing.Size(75, 70)
        Me.btnDM_Sua.TabIndex = 1
        Me.btnDM_Sua.Text = "Sửa "
        Me.btnDM_Sua.UseVisualStyleBackColor = False
        '
        'btnDM_Xoa
        '
        Me.btnDM_Xoa.BackColor = System.Drawing.Color.MistyRose
        Me.btnDM_Xoa.Location = New System.Drawing.Point(514, 451)
        Me.btnDM_Xoa.Name = "btnDM_Xoa"
        Me.btnDM_Xoa.Size = New System.Drawing.Size(75, 70)
        Me.btnDM_Xoa.TabIndex = 1
        Me.btnDM_Xoa.Text = "Xóa"
        Me.btnDM_Xoa.UseVisualStyleBackColor = False
        '
        'btnDM_LamMoi
        '
        Me.btnDM_LamMoi.BackColor = System.Drawing.Color.Salmon
        Me.btnDM_LamMoi.Location = New System.Drawing.Point(640, 451)
        Me.btnDM_LamMoi.Name = "btnDM_LamMoi"
        Me.btnDM_LamMoi.Size = New System.Drawing.Size(75, 70)
        Me.btnDM_LamMoi.TabIndex = 1
        Me.btnDM_LamMoi.Text = "Làm Mới"
        Me.btnDM_LamMoi.UseVisualStyleBackColor = False
        '
        'txtTenDM
        '
        Me.txtTenDM.BackColor = System.Drawing.SystemColors.Control
        Me.txtTenDM.Location = New System.Drawing.Point(275, 178)
        Me.txtTenDM.Name = "txtTenDM"
        Me.txtTenDM.Size = New System.Drawing.Size(440, 26)
        Me.txtTenDM.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(379, 55)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(222, 46)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Danh Mục "
        '
        'DanhMucForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.ClientSize = New System.Drawing.Size(962, 613)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTenDM)
        Me.Controls.Add(Me.btnDM_LamMoi)
        Me.Controls.Add(Me.btnDM_Xoa)
        Me.Controls.Add(Me.btnDM_Sua)
        Me.Controls.Add(Me.btnDM_Them)
        Me.Controls.Add(Me.dgvDanhMuc)
        Me.Name = "DanhMucForm"
        Me.Text = "DanhMucForm"
        CType(Me.dgvDanhMuc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvDanhMuc As DataGridView
    Friend WithEvents btnDM_Them As Button
    Friend WithEvents btnDM_Sua As Button
    Friend WithEvents btnDM_Xoa As Button
    Friend WithEvents btnDM_LamMoi As Button
    Friend WithEvents txtTenDM As TextBox
    Friend WithEvents Label1 As Label
End Class
