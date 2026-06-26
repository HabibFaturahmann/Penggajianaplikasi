<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLaporanPenggajian
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        dtpdari = New DateTimePicker()
        dtpsampai = New DateTimePicker()
        btnproses = New Button()
        DataGridView1 = New DataGridView()
        btncetak = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(86, 20)
        Label1.TabIndex = 0
        Label1.Text = "Dari Tanggal"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(330, 26)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 20)
        Label2.TabIndex = 1
        Label2.Text = "S/D Tanggal"
        ' 
        ' dtpdari
        ' 
        dtpdari.Format = DateTimePickerFormat.Short
        dtpdari.Location = New Point(110, 23)
        dtpdari.Name = "dtpdari"
        dtpdari.Size = New Size(160, 27)
        dtpdari.TabIndex = 2
        ' 
        ' dtpsampai
        ' 
        dtpsampai.Format = DateTimePickerFormat.Short
        dtpsampai.Location = New Point(425, 23)
        dtpsampai.Name = "dtpsampai"
        dtpsampai.Size = New Size(160, 27)
        dtpsampai.TabIndex = 3
        ' 
        ' btnproses
        ' 
        btnproses.Location = New Point(600, 21)
        btnproses.Name = "btnproses"
        btnproses.Size = New Size(94, 29)
        btnproses.TabIndex = 4
        btnproses.Text = "Proses"
        btnproses.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 70)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(760, 300)
        DataGridView1.TabIndex = 5
        ' 
        ' btncetak
        ' 
        btncetak.Location = New Point(12, 385)
        btncetak.Name = "btncetak"
        btncetak.Size = New Size(110, 29)
        btncetak.TabIndex = 6
        btncetak.Text = "Cetak PDF"
        btncetak.UseVisualStyleBackColor = True
        ' 
        ' FormLaporanPenggajian
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btncetak)
        Controls.Add(DataGridView1)
        Controls.Add(btnproses)
        Controls.Add(dtpsampai)
        Controls.Add(dtpdari)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FormLaporanPenggajian"
        Text = "Laporan Penggajian"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpdari As DateTimePicker
    Friend WithEvents dtpsampai As DateTimePicker
    Friend WithEvents btnproses As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btncetak As Button
End Class
