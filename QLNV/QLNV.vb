Imports System.Data.SqlClient
Public Class QLNV
    Dim Ket_Noi As SqlConnection
    Dim viTriHienTai As Integer = 0
    Private Sub QNV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=DESKTOP-DFFU8CL;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False")
        Ket_Noi.Open()

        Dim Adapter As New SqlDataAdapter("Select * From Nhanvien", Ket_Noi)
        Dim DataSet As New DataSet()
        Adapter.Fill(DataSet, "Nhanvien")
        List_DS.DataSource = DataSet.Tables("Nhanvien")


        viTriHienTai = 0
        CapNhatDataGridView()

    End Sub
    Private Sub Load_dulieu()
        Dim dt As New DataTable()
        Dim da As New SqlDataAdapter("Select * From Nhanvien", Ket_Noi)
        da.Fill(dt)
        List_DS.DataSource = dt
    End Sub
    Private Sub CapNhatDataGridView()
        If List_DS.Rows.Count > 0 AndAlso viTriHienTai >= 0 AndAlso viTriHienTai < List_DS.Rows.Count Then
            List_DS.Rows(viTriHienTai).Selected = True
            List_DS.CurrentCell = List_DS.Rows(viTriHienTai).Cells(0) ' Chuyển con trỏ đến cột đầu tiên của dòng mới
        End If
    End Sub
    Private Sub btthem_Click(sender As Object, e As EventArgs) Handles btthem.Click
        If txt_manv.Text.Trim() = "" Then
            MsgBox("Mã nhân viên không được để trống!", vbExclamation, "Thông báo")
            txt_manv.Focus()
            Exit Sub
        End If

        Dim sqlCheck As New SqlDataAdapter("SELECT * FROM Nhanvien WHERE manv=@manv", Ket_Noi)
        sqlCheck.SelectCommand.Parameters.AddWithValue("@manv", txt_manv.Text.Trim())
        Dim dt As New DataTable
        sqlCheck.Fill(dt)
        If dt.Rows.Count > 0 Then
            MsgBox("Mã nhân viên đã tồn tại!", vbExclamation, "Lỗi")
            Exit Sub
        End If

        Dim sql As String =
    "INSERT INTO Nhanvien (manv, hoten, email, ngaysinh, chucvu, luong, sodienthoai) " &
    "VALUES (@manv, @hoten,@email, @ngaysinh, @chucvu, @luong, @sodienthoai)"

        Using cmd As New SqlCommand(sql, Ket_Noi)
            cmd.Parameters.AddWithValue("@manv", txt_manv.Text.Trim())
            cmd.Parameters.AddWithValue("@hoten", txthotennv.Text.Trim())
            cmd.Parameters.AddWithValue("@email", txtemail.Text.Trim())
            cmd.Parameters.AddWithValue("@ngaysinh", DateTimePicker1.Value)
            cmd.Parameters.AddWithValue("@chucvu", Cb_cv.Text)
            cmd.Parameters.AddWithValue("@luong", txt_luong.Text.Trim())
            cmd.Parameters.AddWithValue("@sodienthoai", txtsdt.Text.Trim())
            Try

                If Ket_Noi.State = ConnectionState.Closed Then Ket_Noi.Open()

                cmd.ExecuteNonQuery()

                MsgBox("Thêm thành công!", vbInformation, "Thông báo")

                Load_dulieu()
            Catch ex As Exception
                MsgBox("Lỗi SQL: " & ex.Message, vbCritical, "Thông báo lỗi")
            Finally

                If Ket_Noi.State = ConnectionState.Open Then Ket_Noi.Close()
            End Try
        End Using
    End Sub

    Private Sub btsua_Click(sender As Object, e As EventArgs) Handles btsua.Click
        If txt_manv.Text.Trim() = "" Then
            MsgBox("Chưa chọn nhân viên để sửa!", vbExclamation, "Thông báo")
            Exit Sub
        End If

        Dim sql As String = "UPDATE Nhanvien 
                         SET hoten=@hoten, email=@email, ngaysinh=@ngaysinh, chucvu=@chucvu, luong=@luong,sodienthoai=@sodienthoai 
                         WHERE manv=@manv"
        Using cmd As New SqlCommand(sql, Ket_Noi)
            cmd.Parameters.AddWithValue("@manv", txt_manv.Text.Trim())
            cmd.Parameters.AddWithValue("@hoten", txthotennv.Text.Trim())
            cmd.Parameters.AddWithValue("@email", txtemail.Text.Trim())
            cmd.Parameters.AddWithValue("@ngaysinh", DateTimePicker1.Value)
            cmd.Parameters.AddWithValue("@chucvu", Cb_cv.Text)
            cmd.Parameters.AddWithValue("@luong", txt_luong.Text.Trim())
            cmd.Parameters.AddWithValue("@sodienthoai", txtsdt.Text.Trim())

            If Ket_Noi.State = ConnectionState.Closed Then Ket_Noi.Open()
            Dim result As Integer = cmd.ExecuteNonQuery()
            Ket_Noi.Close()

            If result > 0 Then
                MsgBox("Cập nhật thành công!", vbInformation, "Thông báo")
                Load_dulieu()
            Else
                MsgBox("Không tìm thấy mã nhân viên để sửa!", vbExclamation, "Lỗi")
            End If
        End Using
    End Sub

    Private Sub btluu_Click(sender As Object, e As EventArgs) Handles btluu.Click
        btsua_Click(sender, e)
    End Sub

    Private Sub btxoa_Click(sender As Object, e As EventArgs) Handles btxoa.Click
        If txt_manv.Text.Trim() = "" Then
            MsgBox("Chưa chọn nhân viên để xóa!", vbExclamation, "Thông báo")
            Exit Sub
        End If

        If MsgBox("Bạn có chắc muốn xóa nhân viên này?", vbYesNo + vbQuestion, "Xác nhận") = vbYes Then
            Dim sql As String = "DELETE FROM Nhanvien WHERE manv=@manv"
            Using cmd As New SqlCommand(sql, Ket_Noi)
                cmd.Parameters.AddWithValue("@manv", txt_manv.Text.Trim())

                If Ket_Noi.State = ConnectionState.Closed Then Ket_Noi.Open()
                Dim result As Integer = cmd.ExecuteNonQuery()
                Ket_Noi.Close()

                If result > 0 Then
                    MsgBox("Xóa thành công!", vbInformation, "Thông báo")
                    Load_dulieu()
                Else
                    MsgBox("Không tìm thấy mã nhân viên để xóa!", vbExclamation, "Lỗi")
                End If
            End Using
        End If
    End Sub

    Private Sub haitrai_Click(sender As Object, e As EventArgs) Handles haitrai.Click
        viTriHienTai = 0
        CapNhatDataGridView()
    End Sub

    Private Sub mottrai_Click(sender As Object, e As EventArgs) Handles mottrai.Click
        If viTriHienTai > 0 Then
            viTriHienTai -= 1
            CapNhatDataGridView()
        End If
    End Sub

    Private Sub motphai_Click(sender As Object, e As EventArgs) Handles motphai.Click
        If viTriHienTai < List_DS.Rows.Count - 1 Then
            viTriHienTai += 1
            CapNhatDataGridView()
        End If
    End Sub

    Private Sub haiphai_Click(sender As Object, e As EventArgs) Handles haiphai.Click
        viTriHienTai = List_DS.Rows.Count - 1
        CapNhatDataGridView()
    End Sub

    Private Sub btthoat_Click(sender As Object, e As EventArgs) Handles btthoat.Click
        Close()
    End Sub

    Private Sub lb_ngay_Click(sender As Object, e As EventArgs) Handles lb_ngay.Click
        lb_ngay.Text = DateTime.Now.ToString("MM/dd/yyyy")
    End Sub

    Private Sub giolb__Click(sender As Object, e As EventArgs) Handles lb_gio.Click
        lb_gio.Text = DateTime.Now.ToString("HH:mm:ss")
    End Sub
End Class
