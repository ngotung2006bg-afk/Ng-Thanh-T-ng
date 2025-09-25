<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.txtTaiKhoan = New System.Windows.Forms.TextBox()
        Me.txtMatKhau = New System.Windows.Forms.TextBox()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.btnDangNhap = New System.Windows.Forms.Button()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New System.Drawing.Point(336, 25)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(192, 20)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG"
        '
        'lblPass
        '
        Me.lblPass.AutoSize = True
        Me.lblPass.Location = New System.Drawing.Point(108, 195)
        Me.lblPass.Name = "lblPass"
        Me.lblPass.Size = New System.Drawing.Size(77, 20)
        Me.lblPass.TabIndex = 0
        Me.lblPass.Text = "Mật Khẩu"
        '
        'txtTaiKhoan
        '
        Me.txtTaiKhoan.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.txtTaiKhoan.Location = New System.Drawing.Point(252, 116)
        Me.txtTaiKhoan.Name = "txtTaiKhoan"
        Me.txtTaiKhoan.Size = New System.Drawing.Size(379, 26)
        Me.txtTaiKhoan.TabIndex = 1
        '
        'txtMatKhau
        '
        Me.txtMatKhau.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.txtMatKhau.Location = New System.Drawing.Point(252, 189)
        Me.txtMatKhau.Name = "txtMatKhau"
        Me.txtMatKhau.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtMatKhau.Size = New System.Drawing.Size(379, 26)
        Me.txtMatKhau.TabIndex = 1
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.Salmon
        Me.btnThoat.Location = New System.Drawing.Point(479, 272)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(133, 40)
        Me.btnThoat.TabIndex = 2
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'btnDangNhap
        '
        Me.btnDangNhap.BackColor = System.Drawing.Color.Aqua
        Me.btnDangNhap.Location = New System.Drawing.Point(265, 272)
        Me.btnDangNhap.Name = "btnDangNhap"
        Me.btnDangNhap.Size = New System.Drawing.Size(133, 40)
        Me.btnDangNhap.TabIndex = 2
        Me.btnDangNhap.Text = "Đăng Nhập"
        Me.btnDangNhap.UseVisualStyleBackColor = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(108, 116)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(80, 20)
        Me.lblUser.TabIndex = 0
        Me.lblUser.Text = "Tài Khoản"
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGreen
        Me.ClientSize = New System.Drawing.Size(902, 495)
        Me.Controls.Add(Me.btnDangNhap)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.txtMatKhau)
        Me.Controls.Add(Me.txtTaiKhoan)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.lblPass)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "LoginForm"
        Me.Text = "LoginForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblPass As Label
    Friend WithEvents txtTaiKhoan As TextBox
    Friend WithEvents txtMatKhau As TextBox
    Friend WithEvents btnThoat As Button
    Friend WithEvents btnDangNhap As Button
    Friend WithEvents lblUser As Label
End Class
