<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormJabatan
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
        txtkode = New TextBox()
        txtnama = New TextBox()
        txtgaji = New TextBox()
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
        Label1.Size = New Size(94, 20)
        Label1.TabIndex = 0
        Label1.Text = "Kode Jabatan"

        Label2.AutoSize = True
        Label2.Location = New Point(42, 61)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nama Jabatan"

        Label3.AutoSize = True
        Label3.Location = New Point(42, 111)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 20)
        Label3.TabIndex = 2
        Label3.Text = "Gaji Pokok"

        Label4.AutoSize = True
        Label4.Location = New Point(42, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(133, 20)
        Label4.TabIndex = 3
        Label4.Text = "Cari Nama Jabatan"

        txtkode.Location = New Point(185, 12)
        txtkode.Name = "txtkode"
        txtkode.Size = New Size(125, 27)
        txtkode.TabIndex = 4

        txtnama.Location = New Point(185, 58)
        txtnama.Name = "txtnama"
        txtnama.Size = New Size(125, 27)
        txtnama.TabIndex = 5

        txtgaji.Location = New Point(185, 108)
        txtgaji.Name = "txtgaji"
        txtgaji.Size = New Size(125, 27)
        txtgaji.TabIndex = 6

        txtcari.Location = New Point(185, 210)
        txtcari.Name = "txtcari"
        txtcari.Size = New Size(125, 27)
        txtcari.TabIndex = 7

        btnsimpan.Location = New Point(42, 160)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(94, 29)
        btnsimpan.TabIndex = 8
        btnsimpan.Text = "Simpan"
        btnsimpan.UseVisualStyleBackColor = True

        btnedit.Location = New Point(142, 160)
        btnedit.Name = "btnedit"
        btnedit.Size = New Size(94, 29)
        btnedit.TabIndex = 9
        btnedit.Text = "Edit"
        btnedit.UseVisualStyleBackColor = True

        btnhapus.Location = New Point(242, 160)
        btnhapus.Name = "btnhapus"
        btnhapus.Size = New Size(94, 29)
        btnhapus.TabIndex = 10
        btnhapus.Text = "Hapus"
        btnhapus.UseVisualStyleBackColor = True

        btnreset.Location = New Point(342, 160)
        btnreset.Name = "btnreset"
        btnreset.Size = New Size(94, 29)
        btnreset.TabIndex = 11
        btnreset.Text = "Reset"
        btnreset.UseVisualStyleBackColor = True

        btncari.Location = New Point(320, 207)
        btncari.Name = "btncari"
        btncari.Size = New Size(94, 29)
        btncari.TabIndex = 12
        btncari.Text = "Cari"
        btncari.UseVisualStyleBackColor = True

        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(450, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(330, 380)
        DataGridView1.TabIndex = 13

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
        Controls.Add(txtgaji)
        Controls.Add(txtnama)
        Controls.Add(txtkode)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FormJabatan"
        Text = "Master Jabatan"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtkode As TextBox
    Friend WithEvents txtnama As TextBox
    Friend WithEvents txtgaji As TextBox
    Friend WithEvents txtcari As TextBox
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnhapus As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btncari As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
