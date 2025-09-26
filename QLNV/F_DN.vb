Imports System.Data.SqlClient
Public Class F_DN
    Dim Ket_Noi As SqlConnection
    Private Sub F_DN_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ket_Noi = New SqlConnection("Data Source=DESKTOP-DFFU8CL;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False")
        Ket_Noi.Open()

    End Sub

    Private Sub btdn_Click(sender As Object, e As EventArgs) Handles btdn.Click
        If txttennv.Text.Trim() = "" Or txtmanv.Text.Trim() = "" Then
            MsgBox("Tên đăng nhập và Mã NV không được để trống!", vbExclamation, "Thông báo")
            Exit Sub
        End If

        Try

            Dim sqlQuery As String = "SELECT * FROM Nhanvien WHERE hoten = @hoten AND manv = @manv"

            Dim adapter As New SqlDataAdapter(sqlQuery, Ket_Noi)


            adapter.SelectCommand.Parameters.Add("@hoten", SqlDbType.NVarChar, 200).Value = txttennv.Text.Trim()


            Dim manvInt As Integer
            If Integer.TryParse(txtmanv.Text.Trim(), manvInt) Then
                adapter.SelectCommand.Parameters.Add("@manv", SqlDbType.Int).Value = manvInt
            Else
                adapter.SelectCommand.Parameters.Add("@manv", SqlDbType.NVarChar, 50).Value = txtmanv.Text.Trim()
            End If

            Dim Db As New DataTable()
            adapter.Fill(Db)

            If Db.Rows.Count > 0 Then
                MsgBox("Đăng nhập thành công!", vbInformation, "Thông báo")

                Dim formF_DangKi As New F_DangKi()
                formF_DangKi.Show()

                ' Ẩn hoặc đóng form đăng ký
                Me.Hide()
            Else
                MsgBox("Sai User hoặc Pass!", vbExclamation, "Thông báo")
            End If

        Catch ex As Exception
            MsgBox("Lỗi SQL: " & ex.Message, vbCritical, "Thông báo lỗi")
        End Try
    End Sub
    Private Sub bt_thoat_Click(sender As Object, e As EventArgs) Handles bt_thoat.Click
        Close()
    End Sub
End Class