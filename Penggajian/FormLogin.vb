Imports MySql.Data.MySqlClient

Public Class FormLogin

    Dim db As New Koneksi

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Try
            db.buka()
            Dim sql As String = "SELECT * FROM user " &
            "WHERE username=@username and password=@password"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@username", txtusername.Text)
            cmd.Parameters.AddWithValue("@password", txtpassword.Text)

            Dim rd As MySqlDataReader
            rd = cmd.ExecuteReader()

            If rd.HasRows Then
                rd.Read()
                Dim role As String = rd("role").ToString()
                Dim username As String = rd("username").ToString()
                rd.Close()

                MessageBox.Show("Login Berhasil")

                Dim menu As New FormMenuUtama(username, role)
                menu.Show()
                Me.Hide()
            Else
                rd.Close()
                MessageBox.Show("Username dan Password Salah", "Login Gagal")
            End If

            db.conn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        End
    End Sub
End Class
