Imports MySql.Data.MySqlClient
Imports QuestPDF.Fluent
Imports QuestPDF.Infrastructure
Imports System.IO

Public Class FormLaporanPenggajian

    Dim db As New Koneksi()

    Private Sub FormLaporanPenggajian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpdari.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        dtpsampai.Value = DateTime.Now
    End Sub

    Private Sub btnproses_Click(sender As Object, e As EventArgs) Handles btnproses.Click
        db.buka()
        Dim sql As String = "select p.no_slip, p.tanggal, k.nama, j.nama_jabatan, p.gaji_bersih " &
            "from penggajian p " &
            "join karyawan k on p.nik = k.nik " &
            "join jabatan j on k.kode_jabatan = j.kode_jabatan " &
            "where p.tanggal between @dari and @sampai " &
            "order by p.tanggal"

        Dim da As New MySqlDataAdapter(sql, db.conn)
        da.SelectCommand.Parameters.AddWithValue("@dari", dtpdari.Value.ToString("yyyy-MM-dd"))
        da.SelectCommand.Parameters.AddWithValue("@sampai", dtpsampai.Value.ToString("yyyy-MM-dd"))

        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        db.conn.Close()
    End Sub

    Private Sub btncetak_Click(sender As Object, e As EventArgs) Handles btncetak.Click
        Try
            If DataGridView1.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data, klik Proses terlebih dahulu")
                Exit Sub
            End If

            QuestPDF.Settings.License = LicenseType.Community

            Dim filepdf As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "Laporan_Penggajian.pdf")

            QuestPDF.Fluent.Document.Create(
            Sub(container)

                container.Page(
                Sub(page)

                    page.Margin(20)

                    page.Header().Column(
                    Sub(col)

                        col.Item().Text("LAPORAN PENGGAJIAN KARYAWAN").
                            FontSize(18).
                            Bold()

                        col.Item().Text(
                            "Periode : " &
                            dtpdari.Value.ToString("dd/MM/yyyy") &
                            " s/d " &
                            dtpsampai.Value.ToString("dd/MM/yyyy"))

                    End Sub)

                    page.Content().PaddingVertical(10).Table(
                    Sub(table)

                        table.ColumnsDefinition(
                        Sub(columns)

                            columns.RelativeColumn(2)
                            columns.RelativeColumn(2)
                            columns.RelativeColumn(3)
                            columns.RelativeColumn(2)
                            columns.RelativeColumn(2)

                        End Sub)

                        table.Header(
                        Sub(header)

                            header.Cell().Border(1).Padding(5).Text("No Slip").Bold()
                            header.Cell().Border(1).Padding(5).Text("Tanggal").Bold()
                            header.Cell().Border(1).Padding(5).Text("Nama").Bold()
                            header.Cell().Border(1).Padding(5).Text("Jabatan").Bold()
                            header.Cell().Border(1).Padding(5).Text("Gaji Bersih").Bold()

                        End Sub)

                        For Each row As DataGridViewRow In DataGridView1.Rows

                            If Not row.IsNewRow Then

                                table.Cell().Border(1).Padding(3).
                                    Text(row.Cells("no_slip").Value.ToString())

                                table.Cell().Border(1).Padding(3).
                                    Text(Convert.ToDateTime(row.Cells("tanggal").Value).ToString("dd/MM/yyyy"))

                                table.Cell().Border(1).Padding(3).
                                    Text(row.Cells("nama").Value.ToString())

                                table.Cell().Border(1).Padding(3).
                                    Text(row.Cells("nama_jabatan").Value.ToString())

                                table.Cell().Border(1).Padding(3).
                                    Text(row.Cells("gaji_bersih").Value.ToString())

                            End If

                        Next

                    End Sub)

                    page.Footer().AlignCenter().Text(
                    Sub(txt)
                        txt.Span("Halaman ")
                        txt.CurrentPageNumber()
                        txt.Span(" dari ")
                        txt.TotalPages()
                    End Sub)

                End Sub)

            End Sub).GeneratePdf(filepdf)

            MessageBox.Show("PDF berhasil dibuat !" & vbCrLf & filepdf)

            Process.Start(New ProcessStartInfo(filepdf) With {
                .UseShellExecute = True
            })

        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "Error")
        End Try
    End Sub
End Class
