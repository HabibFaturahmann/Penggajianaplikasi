Imports MySql.Data.MySqlClient

Public Class FormKaryawan

    Dim db As New Koneksi()

    Sub tampil()
        db.buka()
        Dim sql As String = "select k.nik, k.nama, k.jenis_kelamin, k.alamat, k.no_telepon, " &
            "k.kode_jabatan, j.nama_jabatan " &
            "from karyawan k left join jabatan j on k.kode_jabatan = j.kode_jabatan"
        Dim da As New MySqlDataAdapter(sql, db.conn)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub

    Sub muatJabatan()
        db.buka()
        Dim da As New MySqlDataAdapter("select kode_jabatan, nama_jabatan from jabatan", db.conn)
        Dim dt As New DataTable
        da.Fill(dt)
        db.conn.Close()

        cbjabatan.DataSource = dt
        cbjabatan.DisplayMember = "nama_jabatan"
        cbjabatan.ValueMember = "kode_jabatan"
        cbjabatan.SelectedIndex = -1
    End Sub

    Private Sub FormKaryawan_Load(sender As Object, e As EventArgs) Handles Me.Load
        cbjk.Items.Clear()
        cbjk.Items.Add("Laki-laki")
        cbjk.Items.Add("Perempuan")

        muatJabatan()
        tampil()
    End Sub

    Sub resetForm()
        txtnik.Clear()
        txtnama.Clear()
        cbjk.SelectedIndex = -1
        txtalamat.Clear()
        txttelp.Clear()
        cbjabatan.SelectedIndex = -1
        txtcari.Clear()
        txtnik.Enabled = True
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        Try
            db.buka()
            Dim sql As String = "insert into karyawan (nik,nama,jenis_kelamin,alamat,no_telepon,kode_jabatan) " &
            "values (@nik,@nama,@jk,@alamat,@telp,@kode)"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@nik", txtnik.Text)
            cmd.Parameters.AddWithValue("@nama", txtnama.Text)
            cmd.Parameters.AddWithValue("@jk", cbjk.Text)
            cmd.Parameters.AddWithValue("@alamat", txtalamat.Text)
            cmd.Parameters.AddWithValue("@telp", txttelp.Text)
            cmd.Parameters.AddWithValue("@kode", cbjabatan.SelectedValue)

            cmd.ExecuteNonQuery()
            db.conn.Close()

            MessageBox.Show("Data Karyawan Berhasil Disimpan")
            resetForm()
            tampil()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            txtnik.Text = DataGridView1.CurrentRow.Cells("nik").Value.ToString()
            txtnik.Enabled = False
            txtnama.Text = DataGridView1.CurrentRow.Cells("nama").Value.ToString()
            cbjk.Text = DataGridView1.CurrentRow.Cells("jenis_kelamin").Value.ToString()
            txtalamat.Text = DataGridView1.CurrentRow.Cells("alamat").Value.ToString()
            txttelp.Text = DataGridView1.CurrentRow.Cells("no_telepon").Value.ToString()
            cbjabatan.SelectedValue = DataGridView1.CurrentRow.Cells("kode_jabatan").Value.ToString()
        End If
    End Sub

    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        Try
            db.buka()
            Dim sql As String = "update karyawan set nama=@nama, jenis_kelamin=@jk, alamat=@alamat, " &
            "no_telepon=@telp, kode_jabatan=@kode where nik=@nik"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@nama", txtnama.Text)
            cmd.Parameters.AddWithValue("@jk", cbjk.Text)
            cmd.Parameters.AddWithValue("@alamat", txtalamat.Text)
            cmd.Parameters.AddWithValue("@telp", txttelp.Text)
            cmd.Parameters.AddWithValue("@kode", cbjabatan.SelectedValue)
            cmd.Parameters.AddWithValue("@nik", txtnik.Text)

            cmd.ExecuteNonQuery()
            db.conn.Close()

            MessageBox.Show("Data Karyawan Berhasil Diupdate")
            resetForm()
            tampil()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnhapus_Click(sender As Object, e As EventArgs) Handles btnhapus.Click
        Try
            If MessageBox.Show("Hapus data karyawan ini?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                db.buka()
                Dim sql As String = "delete from karyawan where nik=@nik"
                Dim cmd As New MySqlCommand(sql, db.conn)
                cmd.Parameters.AddWithValue("@nik", txtnik.Text)

                cmd.ExecuteNonQuery()
                db.conn.Close()

                MessageBox.Show("Data Karyawan Berhasil Dihapus")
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
        Dim sql As String = "select k.nik, k.nama, k.jenis_kelamin, k.alamat, k.no_telepon, " &
            "k.kode_jabatan, j.nama_jabatan " &
            "from karyawan k left join jabatan j on k.kode_jabatan = j.kode_jabatan " &
            "where k.nama like @cari or k.nik like @cari"
        Dim da As New MySqlDataAdapter(sql, db.conn)
        da.SelectCommand.Parameters.AddWithValue("@cari", "%" & txtcari.Text & "%")

        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub
End Class
