<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_DN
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
        Me.lb_tennv = New System.Windows.Forms.Label()
        Me.lb_manv = New System.Windows.Forms.Label()
        Me.txttennv = New System.Windows.Forms.TextBox()
        Me.txtmanv = New System.Windows.Forms.TextBox()
        Me.btdn = New System.Windows.Forms.Button()
        Me.bt_thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lb_tennv
        '
        Me.lb_tennv.AutoSize = True
        Me.lb_tennv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_tennv.ForeColor = System.Drawing.Color.Blue
        Me.lb_tennv.Location = New System.Drawing.Point(81, 58)
        Me.lb_tennv.Name = "lb_tennv"
        Me.lb_tennv.Size = New System.Drawing.Size(113, 16)
        Me.lb_tennv.TabIndex = 0
        Me.lb_tennv.Text = "Tên nhân viên:"
        '
        'lb_manv
        '
        Me.lb_manv.AutoSize = True
        Me.lb_manv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_manv.ForeColor = System.Drawing.Color.Blue
        Me.lb_manv.Location = New System.Drawing.Point(86, 103)
        Me.lb_manv.Name = "lb_manv"
        Me.lb_manv.Size = New System.Drawing.Size(106, 16)
        Me.lb_manv.TabIndex = 1
        Me.lb_manv.Text = "Mã nhân viên:"
        '
        'txttennv
        '
        Me.txttennv.Location = New System.Drawing.Point(200, 57)
        Me.txttennv.Multiline = True
        Me.txttennv.Name = "txttennv"
        Me.txttennv.Size = New System.Drawing.Size(104, 27)
        Me.txttennv.TabIndex = 3
        '
        'txtmanv
        '
        Me.txtmanv.Location = New System.Drawing.Point(200, 102)
        Me.txtmanv.Multiline = True
        Me.txtmanv.Name = "txtmanv"
        Me.txtmanv.Size = New System.Drawing.Size(104, 27)
        Me.txtmanv.TabIndex = 4
        '
        'btdn
        '
        Me.btdn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btdn.ForeColor = System.Drawing.Color.Blue
        Me.btdn.Location = New System.Drawing.Point(134, 244)
        Me.btdn.Name = "btdn"
        Me.btdn.Size = New System.Drawing.Size(85, 28)
        Me.btdn.TabIndex = 5
        Me.btdn.Text = "Đăng nhập"
        Me.btdn.UseVisualStyleBackColor = True
        '
        'bt_thoat
        '
        Me.bt_thoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bt_thoat.ForeColor = System.Drawing.Color.Red
        Me.bt_thoat.Location = New System.Drawing.Point(304, 244)
        Me.bt_thoat.Name = "bt_thoat"
        Me.bt_thoat.Size = New System.Drawing.Size(85, 28)
        Me.bt_thoat.TabIndex = 6
        Me.bt_thoat.Text = "Thoát"
        Me.bt_thoat.UseVisualStyleBackColor = True
        '
        'F_DN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.bt_thoat)
        Me.Controls.Add(Me.btdn)
        Me.Controls.Add(Me.txtmanv)
        Me.Controls.Add(Me.txttennv)
        Me.Controls.Add(Me.lb_manv)
        Me.Controls.Add(Me.lb_tennv)
        Me.Name = "F_DN"
        Me.Text = "Đăng nhập"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lb_tennv As Label
    Friend WithEvents lb_manv As Label
    Friend WithEvents txttennv As TextBox
    Friend WithEvents txtmanv As TextBox
    Friend WithEvents btdn As Button
    Friend WithEvents bt_thoat As Button
End Class
