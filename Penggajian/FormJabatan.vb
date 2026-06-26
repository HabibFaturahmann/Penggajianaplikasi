Imports MySql.Data.MySqlClient

Public Class FormJabatan

    Dim db As New Koneksi()
    Dim kode_pilih As String

    Sub tampil()
        db.buka()
        Dim da As New MySqlDataAdapter("select * from jabatan", db.conn)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub

    Private Sub FormJabatan_Load(sender As Object, e As EventArgs) Handles Me.Load
        tampil()
    End Sub

    Sub resetForm()
        txtkode.Clear()
        txtnama.Clear()
        txtgaji.Clear()
        txtcari.Clear()
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        Try
            db.buka()
            Dim sql As String = "insert into jabatan (kode_jabatan,nama_jabatan,gaji_pokok) " &
            "values (@kode,@nama,@gaji)"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@kode", txtkode.Text)
            cmd.Parameters.AddWithValue("@nama", txtnama.Text)
            cmd.Parameters.AddWithValue("@gaji", txtgaji.Text)

            cmd.ExecuteNonQuery()
            db.conn.Close()

            MessageBox.Show("Data Jabatan Berhasil Disimpan")
            resetForm()
            tampil()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            kode_pilih = DataGridView1.CurrentRow.Cells("kode_jabatan").Value.ToString()
            txtkode.Text = kode_pilih
            txtnama.Text = DataGridView1.CurrentRow.Cells("nama_jabatan").Value.ToString()
            txtgaji.Text = DataGridView1.CurrentRow.Cells("gaji_pokok").Value.ToString()
        End If
    End Sub

    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        Try
            db.buka()
            Dim sql As String = "update jabatan set nama_jabatan=@nama, gaji_pokok=@gaji where kode_jabatan=@kode"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@nama", txtnama.Text)
            cmd.Parameters.AddWithValue("@gaji", txtgaji.Text)
            cmd.Parameters.AddWithValue("@kode", txtkode.Text)

            cmd.ExecuteNonQuery()
            db.conn.Close()

            MessageBox.Show("Data Jabatan Berhasil Diupdate")
            resetForm()
            tampil()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnhapus_Click(sender As Object, e As EventArgs) Handles btnhapus.Click
        Try
            If MessageBox.Show("Hapus data jabatan ini?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                db.buka()
                Dim sql As String = "delete from jabatan where kode_jabatan=@kode"
                Dim cmd As New MySqlCommand(sql, db.conn)
                cmd.Parameters.AddWithValue("@kode", txtkode.Text)

                cmd.ExecuteNonQuery()
                db.conn.Close()

                MessageBox.Show("Data Jabatan Berhasil Dihapus")
                resetForm()
                tampil()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        resetForm()
        tampil()
    End Sub

    Private Sub btncari_Click(sender As Object, e As EventArgs) Handles btncari.Click
        db.buka()
        Dim sql As String = "select * from jabatan where nama_jabatan like @cari or kode_jabatan like @cari"
        Dim da As New MySqlDataAdapter(sql, db.conn)
        da.SelectCommand.Parameters.AddWithValue("@cari", "%" & txtcari.Text & "%")

        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub
End Class
