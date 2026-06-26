<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPenggajian
    Inherits System.Windows.Forms.Form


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


    Private components As System.ComponentModel.IContainer


    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        txtnoslip = New TextBox()
        dtptanggal = New DateTimePicker()
        cbnik = New ComboBox()
        txtnama = New TextBox()
        txtjabatan = New TextBox()
        txtgajipokok = New TextBox()
        txttransport = New TextBox()
        txtmakan = New TextBox()
        txtlembur = New TextBox()
        txtpotongan = New TextBox()
        txttotal = New TextBox()
        txtbersih = New TextBox()
        btnhitung = New Button()
        btnsimpan = New Button()
        btnreset = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        Label1.AutoSize = True
        Label1.Location = New Point(42, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(65, 20)
        Label1.TabIndex = 0
        Label1.Text = "No Slip"

        Label2.AutoSize = True
        Label2.Location = New Point(42, 58)
        Label2.Name = "Label2"
        Label2.Size = New Size(58, 20)
        Label2.TabIndex = 1
        Label2.Text = "Tanggal"

        Label3.AutoSize = True
        Label3.Location = New Point(42, 98)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 20)
        Label3.TabIndex = 2
        Label3.Text = "NIK Karyawan"

        Label4.AutoSize = True
        Label4.Location = New Point(42, 138)
        Label4.Name = "Label4"
        Label4.Size = New Size(50, 20)
        Label4.TabIndex = 3
        Label4.Text = "Nama"

        Label5.AutoSize = True
        Label5.Location = New Point(42, 178)
        Label5.Name = "Label5"
        Label5.Size = New Size(63, 20)
        Label5.TabIndex = 4
        Label5.Text = "Jabatan"

        Label6.AutoSize = True
        Label6.Location = New Point(42, 218)
        Label6.Name = "Label6"
        Label6.Size = New Size(80, 20)
        Label6.TabIndex = 5
        Label6.Text = "Gaji Pokok"

        Label7.AutoSize = True
        Label7.Location = New Point(420, 18)
        Label7.Name = "Label7"
        Label7.Size = New Size(135, 20)
        Label7.TabIndex = 6
        Label7.Text = "Tunjangan Transport"

        Label8.AutoSize = True
        Label8.Location = New Point(420, 58)
        Label8.Name = "Label8"
        Label8.Size = New Size(124, 20)
        Label8.TabIndex = 7
        Label8.Text = "Tunjangan Makan"

        Label9.AutoSize = True
        Label9.Location = New Point(420, 98)
        Label9.Name = "Label9"
        Label9.Size = New Size(52, 20)
        Label9.TabIndex = 8
        Label9.Text = "Lembur"

        Label10.AutoSize = True
        Label10.Location = New Point(420, 138)
        Label10.Name = "Label10"
        Label10.Size = New Size(106, 20)
        Label10.TabIndex = 9
        Label10.Text = "Potongan Alpha"

        Label11.AutoSize = True
        Label11.Location = New Point(420, 178)
        Label11.Name = "Label11"
        Label11.Size = New Size(122, 20)
        Label11.TabIndex = 10
        Label11.Text = "Total Pendapatan"

        Label12.AutoSize = True
        Label12.Location = New Point(420, 218)
        Label12.Name = "Label12"
        Label12.Size = New Size(86, 20)
        Label12.TabIndex = 11
        Label12.Text = "Gaji Bersih"

        txtnoslip.Location = New Point(185, 15)
        txtnoslip.Name = "txtnoslip"
        txtnoslip.ReadOnly = True
        txtnoslip.Size = New Size(160, 27)
        txtnoslip.TabIndex = 12

        dtptanggal.Format = DateTimePickerFormat.Short
        dtptanggal.Location = New Point(185, 55)
        dtptanggal.Name = "dtptanggal"
        dtptanggal.Size = New Size(160, 27)
        dtptanggal.TabIndex = 13

        cbnik.FormattingEnabled = True
        cbnik.Location = New Point(185, 95)
        cbnik.Name = "cbnik"
        cbnik.Size = New Size(220, 28)
        cbnik.TabIndex = 14

        txtnama.Location = New Point(185, 135)
        txtnama.Name = "txtnama"
        txtnama.ReadOnly = True
        txtnama.Size = New Size(220, 27)
        txtnama.TabIndex = 15

        txtjabatan.Location = New Point(185, 175)
        txtjabatan.Name = "txtjabatan"
        txtjabatan.ReadOnly = True
        txtjabatan.Size = New Size(220, 27)
        txtjabatan.TabIndex = 16

        txtgajipokok.Location = New Point(185, 215)
        txtgajipokok.Name = "txtgajipokok"
        txtgajipokok.ReadOnly = True
        txtgajipokok.Size = New Size(160, 27)
        txtgajipokok.TabIndex = 17

        txttransport.Location = New Point(580, 15)
        txttransport.Name = "txttransport"
        txttransport.Size = New Size(160, 27)
        txttransport.TabIndex = 18
        txttransport.Text = "0"

        txtmakan.Location = New Point(580, 55)
        txtmakan.Name = "txtmakan"
        txtmakan.Size = New Size(160, 27)
        txtmakan.TabIndex = 19
        txtmakan.Text = "0"

        txtlembur.Location = New Point(580, 95)
        txtlembur.Name = "txtlembur"
        txtlembur.Size = New Size(160, 27)
        txtlembur.TabIndex = 20
        txtlembur.Text = "0"

        txtpotongan.Location = New Point(580, 135)
        txtpotongan.Name = "txtpotongan"
        txtpotongan.Size = New Size(160, 27)
        txtpotongan.TabIndex = 21
        txtpotongan.Text = "0"

        txttotal.Location = New Point(580, 175)
        txttotal.Name = "txttotal"
        txttotal.ReadOnly = True
        txttotal.Size = New Size(160, 27)
        txttotal.TabIndex = 22

        txtbersih.Location = New Point(580, 215)
        txtbersih.Name = "txtbersih"
        txtbersih.ReadOnly = True
        txtbersih.Size = New Size(160, 27)
        txtbersih.TabIndex = 23

        btnhitung.Location = New Point(42, 263)
        btnhitung.Name = "btnhitung"
        btnhitung.Size = New Size(94, 29)
        btnhitung.TabIndex = 24
        btnhitung.Text = "Hitung"
        btnhitung.UseVisualStyleBackColor = True

        btnsimpan.Location = New Point(142, 263)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(94, 29)
        btnsimpan.TabIndex = 25
        btnsimpan.Text = "Simpan"
        btnsimpan.UseVisualStyleBackColor = True

        btnreset.Location = New Point(242, 263)
        btnreset.Name = "btnreset"
        btnreset.Size = New Size(94, 29)
        btnreset.TabIndex = 26
        btnreset.Text = "Reset"
        btnreset.UseVisualStyleBackColor = True

        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(42, 312)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(870, 250)
        DataGridView1.TabIndex = 27

        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(950, 600)
        Controls.Add(DataGridView1)
        Controls.Add(btnreset)
        Controls.Add(btnsimpan)
        Controls.Add(btnhitung)
        Controls.Add(txtbersih)
        Controls.Add(txttotal)
        Controls.Add(txtpotongan)
        Controls.Add(txtlembur)
        Controls.Add(txtmakan)
        Controls.Add(txttransport)
        Controls.Add(txtgajipokok)
        Controls.Add(txtjabatan)
        Controls.Add(txtnama)
        Controls.Add(cbnik)
        Controls.Add(dtptanggal)
        Controls.Add(txtnoslip)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FormPenggajian"
        Text = "Proses Penggajian"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtnoslip As TextBox
    Friend WithEvents dtptanggal As DateTimePicker
    Friend WithEvents cbnik As ComboBox
    Friend WithEvents txtnama As TextBox
    Friend WithEvents txtjabatan As TextBox
    Friend WithEvents txtgajipokok As TextBox
    Friend WithEvents txttransport As TextBox
    Friend WithEvents txtmakan As TextBox
    Friend WithEvents txtlembur As TextBox
    Friend WithEvents txtpotongan As TextBox
    Friend WithEvents txttotal As TextBox
    Friend WithEvents txtbersih As TextBox
    Friend WithEvents btnhitung As Button
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
