<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HoaDonListForm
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
        Me.dgvHoaDonList = New System.Windows.Forms.DataGridView()
        Me.dgvChiTietHD = New System.Windows.Forms.DataGridView()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.btnFilter = New System.Windows.Forms.Button()
        CType(Me.dgvHoaDonList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvChiTietHD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvHoaDonList
        '
        Me.dgvHoaDonList.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvHoaDonList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHoaDonList.Location = New System.Drawing.Point(34, 136)
        Me.dgvHoaDonList.Name = "dgvHoaDonList"
        Me.dgvHoaDonList.RowHeadersWidth = 62
        Me.dgvHoaDonList.RowTemplate.Height = 28
        Me.dgvHoaDonList.Size = New System.Drawing.Size(1088, 170)
        Me.dgvHoaDonList.TabIndex = 0
        '
        'dgvChiTietHD
        '
        Me.dgvChiTietHD.BackgroundColor = System.Drawing.SystemColors.ControlLight
        Me.dgvChiTietHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChiTietHD.Location = New System.Drawing.Point(34, 331)
        Me.dgvChiTietHD.Name = "dgvChiTietHD"
        Me.dgvChiTietHD.RowHeadersWidth = 62
        Me.dgvChiTietHD.RowTemplate.Height = 28
        Me.dgvChiTietHD.Size = New System.Drawing.Size(1088, 178)
        Me.dgvChiTietHD.TabIndex = 1
        '
        'dtpFrom
        '
        Me.dtpFrom.CalendarFont = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFrom.Location = New System.Drawing.Point(200, 65)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(221, 26)
        Me.dtpFrom.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(128, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 20)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Từ:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(565, 72)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 20)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Đến:"
        '
        'dtpTo
        '
        Me.dtpTo.CalendarFont = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpTo.Location = New System.Drawing.Point(645, 65)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(219, 26)
        Me.dtpTo.TabIndex = 4
        '
        'btnFilter
        '
        Me.btnFilter.BackColor = System.Drawing.Color.PaleGreen
        Me.btnFilter.Location = New System.Drawing.Point(951, 44)
        Me.btnFilter.Name = "btnFilter"
        Me.btnFilter.Size = New System.Drawing.Size(135, 60)
        Me.btnFilter.TabIndex = 5
        Me.btnFilter.Text = "Button1"
        Me.btnFilter.UseVisualStyleBackColor = False
        '
        'HoaDonListForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(1134, 661)
        Me.Controls.Add(Me.btnFilter)
        Me.Controls.Add(Me.dtpTo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpFrom)
        Me.Controls.Add(Me.dgvChiTietHD)
        Me.Controls.Add(Me.dgvHoaDonList)
        Me.Name = "HoaDonListForm"
        Me.Text = "HoaDonListForm"
        CType(Me.dgvHoaDonList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvChiTietHD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvHoaDonList As DataGridView
    Friend WithEvents dgvChiTietHD As DataGridView
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents btnFilter As Button
End Class
