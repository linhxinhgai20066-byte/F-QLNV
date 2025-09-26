<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class QLNV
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
        Me.lb_manv = New System.Windows.Forms.Label()
        Me.lbns = New System.Windows.Forms.Label()
        Me.lbcv = New System.Windows.Forms.Label()
        Me.lbluong = New System.Windows.Forms.Label()
        Me.lbhonv = New System.Windows.Forms.Label()
        Me.txt_manv = New System.Windows.Forms.TextBox()
        Me.txthotennv = New System.Windows.Forms.TextBox()
        Me.txt_luong = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Cb_cv = New System.Windows.Forms.ComboBox()
        Me.btthem = New System.Windows.Forms.Button()
        Me.haitrai = New System.Windows.Forms.Button()
        Me.btsua = New System.Windows.Forms.Button()
        Me.btluu = New System.Windows.Forms.Button()
        Me.btxoa = New System.Windows.Forms.Button()
        Me.motphai = New System.Windows.Forms.Button()
        Me.haiphai = New System.Windows.Forms.Button()
        Me.btthoat = New System.Windows.Forms.Button()
        Me.mottrai = New System.Windows.Forms.Button()
        Me.lbngay = New System.Windows.Forms.Label()
        Me.lb_ngay = New System.Windows.Forms.Label()
        Me.lbgio = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lb_gio = New System.Windows.Forms.Label()
        Me.List_DS = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lb_sdt = New System.Windows.Forms.Label()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        Me.txtemail = New System.Windows.Forms.TextBox()
        CType(Me.List_DS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lb_manv
        '
        Me.lb_manv.AutoSize = True
        Me.lb_manv.BackColor = System.Drawing.Color.Lavender
        Me.lb_manv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_manv.ForeColor = System.Drawing.Color.Blue
        Me.lb_manv.Location = New System.Drawing.Point(77, 233)
        Me.lb_manv.Name = "lb_manv"
        Me.lb_manv.Size = New System.Drawing.Size(102, 16)
        Me.lb_manv.TabIndex = 1
        Me.lb_manv.Text = "Mã nhân viên:"
        '
        'lbns
        '
        Me.lbns.AutoSize = True
        Me.lbns.BackColor = System.Drawing.Color.Lavender
        Me.lbns.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbns.ForeColor = System.Drawing.Color.Blue
        Me.lbns.Location = New System.Drawing.Point(445, 233)
        Me.lbns.Name = "lbns"
        Me.lbns.Size = New System.Drawing.Size(80, 16)
        Me.lbns.TabIndex = 2
        Me.lbns.Text = "Ngày sinh:"
        '
        'lbcv
        '
        Me.lbcv.AutoSize = True
        Me.lbcv.BackColor = System.Drawing.Color.Lavender
        Me.lbcv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbcv.ForeColor = System.Drawing.Color.Blue
        Me.lbcv.Location = New System.Drawing.Point(445, 275)
        Me.lbcv.Name = "lbcv"
        Me.lbcv.Size = New System.Drawing.Size(65, 16)
        Me.lbcv.TabIndex = 3
        Me.lbcv.Text = "Chức vụ:"
        '
        'lbluong
        '
        Me.lbluong.AutoSize = True
        Me.lbluong.BackColor = System.Drawing.Color.Lavender
        Me.lbluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbluong.ForeColor = System.Drawing.Color.Blue
        Me.lbluong.Location = New System.Drawing.Point(445, 321)
        Me.lbluong.Name = "lbluong"
        Me.lbluong.Size = New System.Drawing.Size(53, 16)
        Me.lbluong.TabIndex = 4
        Me.lbluong.Text = "Lương;"
        '
        'lbhonv
        '
        Me.lbhonv.AutoSize = True
        Me.lbhonv.BackColor = System.Drawing.Color.Lavender
        Me.lbhonv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbhonv.ForeColor = System.Drawing.Color.Blue
        Me.lbhonv.Location = New System.Drawing.Point(77, 275)
        Me.lbhonv.Name = "lbhonv"
        Me.lbhonv.Size = New System.Drawing.Size(126, 16)
        Me.lbhonv.TabIndex = 5
        Me.lbhonv.Text = "Họ tên nhân viên:"
        '
        'txt_manv
        '
        Me.txt_manv.Location = New System.Drawing.Point(194, 232)
        Me.txt_manv.Multiline = True
        Me.txt_manv.Name = "txt_manv"
        Me.txt_manv.Size = New System.Drawing.Size(91, 27)
        Me.txt_manv.TabIndex = 7
        '
        'txthotennv
        '
        Me.txthotennv.Location = New System.Drawing.Point(209, 274)
        Me.txthotennv.Multiline = True
        Me.txthotennv.Name = "txthotennv"
        Me.txthotennv.Size = New System.Drawing.Size(91, 27)
        Me.txthotennv.TabIndex = 8
        '
        'txt_luong
        '
        Me.txt_luong.Location = New System.Drawing.Point(504, 320)
        Me.txt_luong.Multiline = True
        Me.txt_luong.Name = "txt_luong"
        Me.txt_luong.Size = New System.Drawing.Size(91, 27)
        Me.txt_luong.TabIndex = 10
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(531, 233)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(200, 20)
        Me.DateTimePicker1.TabIndex = 11
        '
        'Cb_cv
        '
        Me.Cb_cv.FormattingEnabled = True
        Me.Cb_cv.Items.AddRange(New Object() {"Giam doc", "truong phong", "Nhan vien"})
        Me.Cb_cv.Location = New System.Drawing.Point(516, 275)
        Me.Cb_cv.Name = "Cb_cv"
        Me.Cb_cv.Size = New System.Drawing.Size(93, 21)
        Me.Cb_cv.TabIndex = 12
        '
        'btthem
        '
        Me.btthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btthem.ForeColor = System.Drawing.Color.Blue
        Me.btthem.Location = New System.Drawing.Point(80, 432)
        Me.btthem.Name = "btthem"
        Me.btthem.Size = New System.Drawing.Size(56, 26)
        Me.btthem.TabIndex = 13
        Me.btthem.Text = "Thêm"
        Me.btthem.UseVisualStyleBackColor = True
        '
        'haitrai
        '
        Me.haitrai.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.haitrai.ForeColor = System.Drawing.Color.Blue
        Me.haitrai.Location = New System.Drawing.Point(80, 485)
        Me.haitrai.Name = "haitrai"
        Me.haitrai.Size = New System.Drawing.Size(56, 26)
        Me.haitrai.TabIndex = 14
        Me.haitrai.Text = "<<"
        Me.haitrai.UseVisualStyleBackColor = True
        '
        'btsua
        '
        Me.btsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btsua.ForeColor = System.Drawing.Color.Blue
        Me.btsua.Location = New System.Drawing.Point(180, 432)
        Me.btsua.Name = "btsua"
        Me.btsua.Size = New System.Drawing.Size(56, 26)
        Me.btsua.TabIndex = 15
        Me.btsua.Text = "Sửa"
        Me.btsua.UseVisualStyleBackColor = True
        '
        'btluu
        '
        Me.btluu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btluu.ForeColor = System.Drawing.Color.Blue
        Me.btluu.Location = New System.Drawing.Point(539, 432)
        Me.btluu.Name = "btluu"
        Me.btluu.Size = New System.Drawing.Size(56, 26)
        Me.btluu.TabIndex = 16
        Me.btluu.Text = "Lưu"
        Me.btluu.UseVisualStyleBackColor = True
        '
        'btxoa
        '
        Me.btxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btxoa.ForeColor = System.Drawing.Color.Red
        Me.btxoa.Location = New System.Drawing.Point(646, 432)
        Me.btxoa.Name = "btxoa"
        Me.btxoa.Size = New System.Drawing.Size(56, 26)
        Me.btxoa.TabIndex = 17
        Me.btxoa.Text = "Xóa"
        Me.btxoa.UseVisualStyleBackColor = True
        '
        'motphai
        '
        Me.motphai.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.motphai.ForeColor = System.Drawing.Color.Blue
        Me.motphai.Location = New System.Drawing.Point(539, 485)
        Me.motphai.Name = "motphai"
        Me.motphai.Size = New System.Drawing.Size(56, 26)
        Me.motphai.TabIndex = 18
        Me.motphai.Text = ">"
        Me.motphai.UseVisualStyleBackColor = True
        '
        'haiphai
        '
        Me.haiphai.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.haiphai.ForeColor = System.Drawing.Color.Blue
        Me.haiphai.Location = New System.Drawing.Point(646, 485)
        Me.haiphai.Name = "haiphai"
        Me.haiphai.Size = New System.Drawing.Size(56, 26)
        Me.haiphai.TabIndex = 19
        Me.haiphai.Text = ">>"
        Me.haiphai.UseVisualStyleBackColor = True
        '
        'btthoat
        '
        Me.btthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btthoat.ForeColor = System.Drawing.Color.Red
        Me.btthoat.Location = New System.Drawing.Point(717, 146)
        Me.btthoat.Name = "btthoat"
        Me.btthoat.Size = New System.Drawing.Size(56, 26)
        Me.btthoat.TabIndex = 20
        Me.btthoat.Text = "Thoát"
        Me.btthoat.UseVisualStyleBackColor = True
        '
        'mottrai
        '
        Me.mottrai.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mottrai.ForeColor = System.Drawing.Color.Blue
        Me.mottrai.Location = New System.Drawing.Point(180, 485)
        Me.mottrai.Name = "mottrai"
        Me.mottrai.Size = New System.Drawing.Size(56, 26)
        Me.mottrai.TabIndex = 21
        Me.mottrai.Text = "<"
        Me.mottrai.UseVisualStyleBackColor = True
        '
        'lbngay
        '
        Me.lbngay.AutoSize = True
        Me.lbngay.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbngay.Location = New System.Drawing.Point(692, 50)
        Me.lbngay.Name = "lbngay"
        Me.lbngay.Size = New System.Drawing.Size(35, 13)
        Me.lbngay.TabIndex = 22
        Me.lbngay.Text = "Ngày:"
        '
        'lb_ngay
        '
        Me.lb_ngay.AutoSize = True
        Me.lb_ngay.Location = New System.Drawing.Point(741, 50)
        Me.lb_ngay.Name = "lb_ngay"
        Me.lb_ngay.Size = New System.Drawing.Size(13, 13)
        Me.lb_ngay.TabIndex = 23
        Me.lb_ngay.Text = "0"
        '
        'lbgio
        '
        Me.lbgio.AutoSize = True
        Me.lbgio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbgio.Location = New System.Drawing.Point(692, 79)
        Me.lbgio.Name = "lbgio"
        Me.lbgio.Size = New System.Drawing.Size(26, 13)
        Me.lbgio.TabIndex = 24
        Me.lbgio.Text = "Giờ:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(371, 456)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(30, 13)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "1/20"
        '
        'lb_gio
        '
        Me.lb_gio.AutoSize = True
        Me.lb_gio.Location = New System.Drawing.Point(741, 79)
        Me.lb_gio.Name = "lb_gio"
        Me.lb_gio.Size = New System.Drawing.Size(13, 13)
        Me.lb_gio.TabIndex = 26
        Me.lb_gio.Text = "0"
        '
        'List_DS
        '
        Me.List_DS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.List_DS.Location = New System.Drawing.Point(73, 27)
        Me.List_DS.Name = "List_DS"
        Me.List_DS.Size = New System.Drawing.Size(556, 161)
        Me.List_DS.TabIndex = 27
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Lavender
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(77, 320)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Email:"
        '
        'lb_sdt
        '
        Me.lb_sdt.AutoSize = True
        Me.lb_sdt.BackColor = System.Drawing.Color.Lavender
        Me.lb_sdt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_sdt.ForeColor = System.Drawing.Color.Blue
        Me.lb_sdt.Location = New System.Drawing.Point(445, 369)
        Me.lb_sdt.Name = "lb_sdt"
        Me.lb_sdt.Size = New System.Drawing.Size(98, 16)
        Me.lb_sdt.TabIndex = 29
        Me.lb_sdt.Text = "Số điệnthoại:"
        '
        'txtsdt
        '
        Me.txtsdt.Location = New System.Drawing.Point(549, 368)
        Me.txtsdt.Multiline = True
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(68, 26)
        Me.txtsdt.TabIndex = 30
        '
        'txtemail
        '
        Me.txtemail.Location = New System.Drawing.Point(135, 319)
        Me.txtemail.Multiline = True
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(68, 26)
        Me.txtemail.TabIndex = 31
        '
        'QLNV
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 540)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.lb_sdt)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.List_DS)
        Me.Controls.Add(Me.lb_gio)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lbgio)
        Me.Controls.Add(Me.lb_ngay)
        Me.Controls.Add(Me.lbngay)
        Me.Controls.Add(Me.mottrai)
        Me.Controls.Add(Me.btthoat)
        Me.Controls.Add(Me.haiphai)
        Me.Controls.Add(Me.motphai)
        Me.Controls.Add(Me.btxoa)
        Me.Controls.Add(Me.btluu)
        Me.Controls.Add(Me.btsua)
        Me.Controls.Add(Me.haitrai)
        Me.Controls.Add(Me.btthem)
        Me.Controls.Add(Me.Cb_cv)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.txt_luong)
        Me.Controls.Add(Me.txthotennv)
        Me.Controls.Add(Me.txt_manv)
        Me.Controls.Add(Me.lbhonv)
        Me.Controls.Add(Me.lbluong)
        Me.Controls.Add(Me.lbcv)
        Me.Controls.Add(Me.lbns)
        Me.Controls.Add(Me.lb_manv)
        Me.Name = "QLNV"
        Me.Text = "Quản lý nhân viên"
        CType(Me.List_DS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lb_manv As Label
    Friend WithEvents lbns As Label
    Friend WithEvents lbcv As Label
    Friend WithEvents lbluong As Label
    Friend WithEvents lbhonv As Label
    Friend WithEvents txt_manv As TextBox
    Friend WithEvents txthotennv As TextBox
    Friend WithEvents txt_luong As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Cb_cv As ComboBox
    Friend WithEvents btthem As Button
    Friend WithEvents haitrai As Button
    Friend WithEvents btsua As Button
    Friend WithEvents btluu As Button
    Friend WithEvents btxoa As Button
    Friend WithEvents motphai As Button
    Friend WithEvents haiphai As Button
    Friend WithEvents btthoat As Button
    Friend WithEvents mottrai As Button
    Friend WithEvents lbngay As Label
    Friend WithEvents lb_ngay As Label
    Friend WithEvents lbgio As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lb_gio As Label
    Friend WithEvents List_DS As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents lb_sdt As Label
    Friend WithEvents txtsdt As TextBox
    Friend WithEvents txtemail As TextBox
End Class
