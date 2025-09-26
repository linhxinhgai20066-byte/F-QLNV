Imports System.Data.SqlClient
Public Class F_DangKi
    Dim Ket_Noi As SqlConnection

    Private Sub F_DangKi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=DESKTOP-DFFU8CL;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False")
        Ket_Noi.Open()
    End Sub

    Private Sub bt_dk_Click(sender As Object, e As EventArgs) Handles bt_dk.Click

        If txt_tennv.Text.Trim() = "" Then
            MsgBox("Tên đăng nhập không được để trống!")
            Exit Sub
        End If

        If txt_manv.Text.Trim() = "" Then
            MsgBox("Mật khẩu không được để trống!")
            Exit Sub
        End If

        If txt_manv.Text.Length < 6 Then
            MsgBox("Mật khẩu phải có ít nhất 6 ký tự!")
            Exit Sub
        End If

        Dim SQL_KiemTra As New SqlDataAdapter("SELECT * FROM Nhanvien WHERE hoten=@hoten", Ket_Noi)
        SQL_KiemTra.SelectCommand.Parameters.AddWithValue("@hoten", txt_tennv.Text.Trim())

        Dim Db_Check As New DataTable
        SQL_KiemTra.Fill(Db_Check)

        If Db_Check.Rows.Count > 0 Then
            MsgBox("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!")
            Exit Sub
        End If

        Dim SQL_DangKy As New SqlCommand("INSERT INTO Nhanvien (hoten, manv) VALUES (@hoten, @manv)", Ket_Noi)
        SQL_DangKy.Parameters.AddWithValue("@hoten", txt_tennv.Text.Trim())
        SQL_DangKy.Parameters.AddWithValue("@manv", txt_manv.Text)

        Try
            SQL_DangKy.ExecuteNonQuery()
            MsgBox("Đăng ký thành công!")

            Dim SQL_QLNV As New SqlCommand("INSERT INTO QLSV (manv) VALUES (@manv)", Ket_Noi)
            SQL_QLNV.Parameters.AddWithValue("@manv", txt_manv.Text)

            Try
                SQL_QLNV.ExecuteNonQuery()
            Catch ex2 As Exception
                MsgBox("thêm vào bảng QLSV thanh cong : " & ex2.Message)
            End Try

            Dim formQLNV As New QLNV()
            formQLNV.Show()

            Me.Hide()

        Catch ex As Exception
            MsgBox("Có lỗi xảy ra khi đăng ký: " & ex.Message)
        End Try

    End Sub

    Private Sub bt_thoat_Click(sender As Object, e As EventArgs) Handles bt_thoat.Click
        Close()
    End Sub
End Class
