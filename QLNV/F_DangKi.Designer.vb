<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_DangKi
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
        Me.lb_manv = New System.Windows.Forms.Label()
        Me.lb_tennv = New System.Windows.Forms.Label()
        Me.txt_tennv = New System.Windows.Forms.TextBox()
        Me.txt_manv = New System.Windows.Forms.TextBox()
        Me.bt_dk = New System.Windows.Forms.Button()
        Me.bt_thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lb_manv
        '
        Me.lb_manv.AutoSize = True
        Me.lb_manv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_manv.ForeColor = System.Drawing.Color.Blue
        Me.lb_manv.Location = New System.Drawing.Point(73, 147)
        Me.lb_manv.Name = "lb_manv"
        Me.lb_manv.Size = New System.Drawing.Size(102, 16)
        Me.lb_manv.TabIndex = 0
        Me.lb_manv.Text = "Mã nhân viên:"
        '
        'lb_tennv
        '
        Me.lb_tennv.AutoSize = True
        Me.lb_tennv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_tennv.ForeColor = System.Drawing.Color.Blue
        Me.lb_tennv.Location = New System.Drawing.Point(71, 99)
        Me.lb_tennv.Name = "lb_tennv"
        Me.lb_tennv.Size = New System.Drawing.Size(102, 16)
        Me.lb_tennv.TabIndex = 1
        Me.lb_tennv.Text = "tên nhân viên:"
        '
        'txt_tennv
        '
        Me.txt_tennv.Location = New System.Drawing.Point(185, 99)
        Me.txt_tennv.Multiline = True
        Me.txt_tennv.Name = "txt_tennv"
        Me.txt_tennv.Size = New System.Drawing.Size(95, 23)
        Me.txt_tennv.TabIndex = 2
        '
        'txt_manv
        '
        Me.txt_manv.Location = New System.Drawing.Point(185, 146)
        Me.txt_manv.Multiline = True
        Me.txt_manv.Name = "txt_manv"
        Me.txt_manv.Size = New System.Drawing.Size(95, 23)
        Me.txt_manv.TabIndex = 3
        '
        'bt_dk
        '
        Me.bt_dk.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bt_dk.ForeColor = System.Drawing.Color.Blue
        Me.bt_dk.Location = New System.Drawing.Point(120, 272)
        Me.bt_dk.Name = "bt_dk"
        Me.bt_dk.Size = New System.Drawing.Size(75, 28)
        Me.bt_dk.TabIndex = 4
        Me.bt_dk.Text = "Đăng kí"
        Me.bt_dk.UseVisualStyleBackColor = True
        '
        'bt_thoat
        '
        Me.bt_thoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bt_thoat.ForeColor = System.Drawing.Color.Red
        Me.bt_thoat.Location = New System.Drawing.Point(288, 272)
        Me.bt_thoat.Name = "bt_thoat"
        Me.bt_thoat.Size = New System.Drawing.Size(75, 28)
        Me.bt_thoat.TabIndex = 5
        Me.bt_thoat.Text = "Thoát"
        Me.bt_thoat.UseVisualStyleBackColor = True
        '
        'F_DangKi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(731, 408)
        Me.Controls.Add(Me.bt_thoat)
        Me.Controls.Add(Me.bt_dk)
        Me.Controls.Add(Me.txt_manv)
        Me.Controls.Add(Me.txt_tennv)
        Me.Controls.Add(Me.lb_tennv)
        Me.Controls.Add(Me.lb_manv)
        Me.Name = "F_DangKi"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lb_manv As Label
    Friend WithEvents lb_tennv As Label
    Friend WithEvents txt_tennv As TextBox
    Friend WithEvents txt_manv As TextBox
    Friend WithEvents bt_dk As Button
    Friend WithEvents bt_thoat As Button
End Class
