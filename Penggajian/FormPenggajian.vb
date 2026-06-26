Imports MySql.Data.MySqlClient

Public Class FormPenggajian

    Dim db As New Koneksi()

    Sub tampil()
        db.buka()
        Dim sql As String = "select p.no_slip, p.tanggal, k.nama, p.tunjangan_transport, " &
            "p.tunjangan_makan, p.lembur, p.potongan_alpha, p.total_pendapatan, p.gaji_bersih " &
            "from penggajian p join karyawan k on p.nik = k.nik " &
            "order by p.tanggal desc, p.no_slip desc"
        Dim da As New MySqlDataAdapter(sql, db.conn)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub

    Sub muatKaryawan()
        db.buka()
        Dim da As New MySqlDataAdapter(
            "select nik, concat(nik,' - ',nama) as tampilan from karyawan", db.conn)
        Dim dt As New DataTable
        da.Fill(dt)
        db.conn.Close()

        cbnik.DataSource = dt
        cbnik.DisplayMember = "tampilan"
        cbnik.ValueMember = "nik"
        cbnik.SelectedIndex = -1
    End Sub

    Function noSlipBaru() As String
        db.buka()
        Dim cmd As New MySqlCommand(
            "select no_slip from penggajian order by no_slip desc limit 1", db.conn)
        Dim hasil = cmd.ExecuteScalar()
        db.conn.Close()

        If hasil Is Nothing Then
            Return "GJ001"
        Else
            Dim nomor As Integer = CInt(hasil.ToString().Substring(2)) + 1
            Return "GJ" & nomor.ToString("000")
        End If
    End Function

    Private Sub FormPenggajian_Load(sender As Object, e As EventArgs) Handles Me.Load
        dtptanggal.Value = DateTime.Now
        muatKaryawan()
        txtnoslip.Text = noSlipBaru()
        tampil()
    End Sub

    Private Sub cbnik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbnik.SelectedIndexChanged
        If cbnik.SelectedIndex = -1 Then Exit Sub

        db.buka()
        Dim sql As String = "select k.nama, j.nama_jabatan, j.gaji_pokok " &
            "from karyawan k join jabatan j on k.kode_jabatan = j.kode_jabatan " &
            "where k.nik = @nik"
        Dim cmd As New MySqlCommand(sql, db.conn)
        cmd.Parameters.AddWithValue("@nik", cbnik.SelectedValue)

        Dim rd As MySqlDataReader = cmd.ExecuteReader()
        If rd.HasRows Then
            rd.Read()
            txtnama.Text = rd("nama").ToString()
            txtjabatan.Text = rd("nama_jabatan").ToString()
            txtgajipokok.Text = rd("gaji_pokok").ToString()
        End If
        rd.Close()
        db.conn.Close()

        txttotal.Clear()
        txtbersih.Clear()
    End Sub

    Sub resetForm()
        cbnik.SelectedIndex = -1
        txtnama.Clear()
        txtjabatan.Clear()
        txtgajipokok.Clear()
        txttransport.Text = "0"
        txtmakan.Text = "0"
        txtlembur.Text = "0"
        txtpotongan.Text = "0"
        txttotal.Clear()
        txtbersih.Clear()
        txtnoslip.Text = noSlipBaru()
        dtptanggal.Value = DateTime.Now
    End Sub

    Private Sub btnhitung_Click(sender As Object, e As EventArgs) Handles btnhitung.Click
        If txtgajipokok.Text = "" Then
            MessageBox.Show("Pilih NIK Karyawan terlebih dahulu")
            Exit Sub
        End If

        Dim gajipokok As Integer = CInt(txtgajipokok.Text)
        Dim transport As Integer = CInt(IIf(txttransport.Text = "", "0", txttransport.Text))
        Dim makan As Integer = CInt(IIf(txtmakan.Text = "", "0", txtmakan.Text))
        Dim lembur As Integer = CInt(IIf(txtlembur.Text = "", "0", txtlembur.Text))
        Dim potongan As Integer = CInt(IIf(txtpotongan.Text = "", "0", txtpotongan.Text))

        Dim totalPendapatan As Integer = gajipokok + transport + makan + lembur
        Dim gajiBersih As Integer = totalPendapatan - potongan

        txttotal.Text = totalPendapatan.ToString()
        txtbersih.Text = gajiBersih.ToString()
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        Try
            If cbnik.SelectedIndex = -1 Or txttotal.Text = "" Then
                MessageBox.Show("Pilih Karyawan dan klik Hitung terlebih dahulu")
                Exit Sub
            End If

            db.buka()
            Dim sql As String = "insert into penggajian " &
                "(no_slip,tanggal,nik,tunjangan_transport,tunjangan_makan,lembur,potongan_alpha,total_pendapatan,gaji_bersih) " &
                "values (@noslip,@tanggal,@nik,@transport,@makan,@lembur,@potongan,@total,@bersih)"
            Dim cmd As New MySqlCommand(sql, db.conn)

            cmd.Parameters.AddWithValue("@noslip", txtnoslip.Text)
            cmd.Parameters.AddWithValue("@tanggal", dtptanggal.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@nik", cbnik.SelectedValue)
            cmd.Parameters.AddWithValue("@transport", txttransport.Text)
            cmd.Parameters.AddWithValue("@makan", txtmakan.Text)
            cmd.Parameters.AddWithValue("@lembur", txtlembur.Text)
            cmd.Parameters.AddWithValue("@potongan", txtpotongan.Text)
            cmd.Parameters.AddWithValue("@total", txttotal.Text)
            cmd.Parameters.AddWithValue("@bersih", txtbersih.Text)

            cmd.ExecuteNonQuery()
            db.conn.Close()

            MessageBox.Show("Data Penggajian Berhasil Disimpan, No Slip : " & txtnoslip.Text)
            resetForm()
            tampil()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        resetForm()
    End Sub
End Class
