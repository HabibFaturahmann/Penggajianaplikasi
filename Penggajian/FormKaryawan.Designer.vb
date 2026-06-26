<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormKaryawan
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
        txtnik = New TextBox()
        txtnama = New TextBox()
        cbjk = New ComboBox()
        txtalamat = New TextBox()
        txttelp = New TextBox()
        cbjabatan = New ComboBox()
        txtcari = New TextBox()
        btnsimpan = New Button()
        btnedit = New Button()
        btnhapus = New Button()
        btnreset = New Button()
        btncari = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        Label1.AutoSize = True
        Label1.Location = New Point(42, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(35, 20)
        Label1.TabIndex = 0
        Label1.Text = "NIK"

        Label2.AutoSize = True
        Label2.Location = New Point(42, 61)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nama"

        Label3.AutoSize = True
        Label3.Location = New Point(42, 111)
        Label3.Name = "Label3"
        Label3.Size = New Size(103, 20)
        Label3.TabIndex = 2
        Label3.Text = "Jenis Kelamin"

        Label4.AutoSize = True
        Label4.Location = New Point(42, 161)
        Label4.Name = "Label4"
        Label4.Size = New Size(58, 20)
        Label4.TabIndex = 3
        Label4.Text = "Alamat"

        Label5.AutoSize = True
        Label5.Location = New Point(42, 211)
        Label5.Name = "Label5"
        Label5.Size = New Size(89, 20)
        Label5.TabIndex = 4
        Label5.Text = "No Telepon"

        Label6.AutoSize = True
        Label6.Location = New Point(42, 261)
        Label6.Name = "Label6"
        Label6.Size = New Size(63, 20)
        Label6.TabIndex = 5
        Label6.Text = "Jabatan"

        Label7.AutoSize = True
        Label7.Location = New Point(42, 355)
        Label7.Name = "Label7"
        Label7.Size = New Size(120, 20)
        Label7.TabIndex = 6
        Label7.Text = "Cari Nama / NIK"

        txtnik.Location = New Point(185, 12)
        txtnik.Name = "txtnik"
        txtnik.Size = New Size(200, 27)
        txtnik.TabIndex = 7

        txtnama.Location = New Point(185, 58)
        txtnama.Name = "txtnama"
        txtnama.Size = New Size(200, 27)
        txtnama.TabIndex = 8

        cbjk.FormattingEnabled = True
        cbjk.Location = New Point(185, 108)
        cbjk.Name = "cbjk"
        cbjk.Size = New Size(200, 28)
        cbjk.TabIndex = 9

        txtalamat.Location = New Point(185, 158)
        txtalamat.Name = "txtalamat"
        txtalamat.Size = New Size(200, 27)
        txtalamat.TabIndex = 10

        txttelp.Location = New Point(185, 208)
        txttelp.Name = "txttelp"
        txttelp.Size = New Size(200, 27)
        txttelp.TabIndex = 11

        cbjabatan.FormattingEnabled = True
        cbjabatan.Location = New Point(185, 258)
        cbjabatan.Name = "cbjabatan"
        cbjabatan.Size = New Size(200, 28)
        cbjabatan.TabIndex = 12

        txtcari.Location = New Point(185, 352)
        txtcari.Name = "txtcari"
        txtcari.Size = New Size(125, 27)
        txtcari.TabIndex = 13

        btnsimpan.Location = New Point(42, 305)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(94, 29)
        btnsimpan.TabIndex = 14
        btnsimpan.Text = "Simpan"
        btnsimpan.UseVisualStyleBackColor = True

        btnedit.Location = New Point(142, 305)
        btnedit.Name = "btnedit"
        btnedit.Size = New Size(94, 29)
        btnedit.TabIndex = 15
        btnedit.Text = "Edit"
        btnedit.UseVisualStyleBackColor = True

        btnhapus.Location = New Point(242, 305)
        btnhapus.Name = "btnhapus"
        btnhapus.Size = New Size(94, 29)
        btnhapus.TabIndex = 16
        btnhapus.Text = "Hapus"
        btnhapus.UseVisualStyleBackColor = True

        btnreset.Location = New Point(342, 305)
        btnreset.Name = "btnreset"
        btnreset.Size = New Size(94, 29)
        btnreset.TabIndex = 17
        btnreset.Text = "Reset"
        btnreset.UseVisualStyleBackColor = True

        btncari.Location = New Point(320, 350)
        btncari.Name = "btncari"
        btncari.Size = New Size(94, 29)
        btncari.TabIndex = 18
        btncari.Text = "Cari"
        btncari.UseVisualStyleBackColor = True

        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(450, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(330, 380)
        DataGridView1.TabIndex = 19

        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridView1)
        Controls.Add(btncari)
        Controls.Add(btnreset)
        Controls.Add(btnhapus)
        Controls.Add(btnedit)
        Controls.Add(btnsimpan)
        Controls.Add(txtcari)
        Controls.Add(cbjabatan)
        Controls.Add(txttelp)
        Controls.Add(txtalamat)
        Controls.Add(cbjk)
        Controls.Add(txtnama)
        Controls.Add(txtnik)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FormKaryawan"
        Text = "Master Karyawan"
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
    Friend WithEvents txtnik As TextBox
    Friend WithEvents txtnama As TextBox
    Friend WithEvents cbjk As ComboBox
    Friend WithEvents txtalamat As TextBox
    Friend WithEvents txttelp As TextBox
    Friend WithEvents cbjabatan As ComboBox
    Friend WithEvents txtcari As TextBox
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnhapus As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btncari As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
