<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenuUtama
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
        components = New ComponentModel.Container()
        MenuStrip1 = New MenuStrip()
        MasterJabatanToolStripMenuItem = New ToolStripMenuItem()
        MasterKaryawanToolStripMenuItem = New ToolStripMenuItem()
        PenggajianToolStripMenuItem = New ToolStripMenuItem()
        LaporanToolStripMenuItem = New ToolStripMenuItem()
        LaporanPenggajianToolStripMenuItem = New ToolStripMenuItem()
        LogoutToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip1 = New StatusStrip()
        ToolStripStatusLabel1 = New ToolStripStatusLabel()
        ToolStripStatusLabel2 = New ToolStripStatusLabel()
        ToolStripStatusLabel3 = New ToolStripStatusLabel()
        Timer1 = New Timer(components)
        MenuStrip1.SuspendLayout()
        StatusStrip1.SuspendLayout()
        SuspendLayout()

        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {MasterJabatanToolStripMenuItem, MasterKaryawanToolStripMenuItem, PenggajianToolStripMenuItem, LaporanToolStripMenuItem, LogoutToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"

        MasterJabatanToolStripMenuItem.Name = "MasterJabatanToolStripMenuItem"
        MasterJabatanToolStripMenuItem.Size = New Size(113, 24)
        MasterJabatanToolStripMenuItem.Text = "Master Jabatan"

        MasterKaryawanToolStripMenuItem.Name = "MasterKaryawanToolStripMenuItem"
        MasterKaryawanToolStripMenuItem.Size = New Size(120, 24)
        MasterKaryawanToolStripMenuItem.Text = "Master Karyawan"

        PenggajianToolStripMenuItem.Name = "PenggajianToolStripMenuItem"
        PenggajianToolStripMenuItem.Size = New Size(91, 24)
        PenggajianToolStripMenuItem.Text = "Penggajian"

        LaporanToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {LaporanPenggajianToolStripMenuItem})
        LaporanToolStripMenuItem.Name = "LaporanToolStripMenuItem"
        LaporanToolStripMenuItem.Size = New Size(77, 24)
        LaporanToolStripMenuItem.Text = "Laporan"

        LaporanPenggajianToolStripMenuItem.Name = "LaporanPenggajianToolStripMenuItem"
        LaporanPenggajianToolStripMenuItem.Size = New Size(224, 26)
        LaporanPenggajianToolStripMenuItem.Text = "Laporan Penggajian"

        LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        LogoutToolStripMenuItem.Size = New Size(70, 24)
        LogoutToolStripMenuItem.Text = "Logout"

        StatusStrip1.ImageScalingSize = New Size(20, 20)
        StatusStrip1.Items.AddRange(New ToolStripItem() {ToolStripStatusLabel1, ToolStripStatusLabel2, ToolStripStatusLabel3})
        StatusStrip1.Location = New Point(0, 424)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Size = New Size(800, 26)
        StatusStrip1.TabIndex = 1
        StatusStrip1.Text = "StatusStrip1"

        ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        ToolStripStatusLabel1.Size = New Size(153, 20)
        ToolStripStatusLabel1.Text = "ToolStripStatusLabel1"

        ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        ToolStripStatusLabel2.Size = New Size(153, 20)
        ToolStripStatusLabel2.Text = "ToolStripStatusLabel2"

        ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        ToolStripStatusLabel3.Size = New Size(153, 20)
        ToolStripStatusLabel3.Text = "ToolStripStatusLabel3"

        Timer1.Enabled = True
        Timer1.Interval = 1000

        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(StatusStrip1)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        Name = "FormMenuUtama"
        Text = "Sistem Penggajian Karyawan - PT Sejahtera Abadi"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MasterJabatanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MasterKaryawanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PenggajianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanPenggajianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
End Class
