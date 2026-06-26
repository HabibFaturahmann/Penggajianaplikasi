Public Class FormMenuUtama

    Dim currentUser As String
    Dim currentRole As String

    Public Sub New(username As String, role As String)
        InitializeComponent()
        currentUser = username
        currentRole = role
    End Sub

    Private Sub FormMenuUtama_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolStripStatusLabel3.Text = "User : " & currentUser & " (" & currentRole & ")"

        ' HRD hanya dapat mengelola data karyawan dan penggajian
        If currentRole <> "Admin" Then
            MasterJabatanToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ToolStripStatusLabel1.Text = "Tanggal : " &
            DateTime.Now.ToString("dd/MM/yyyy")

        ToolStripStatusLabel2.Text = "Jam : " &
            DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub MasterJabatanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MasterJabatanToolStripMenuItem.Click
        Dim f As New FormJabatan()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub MasterKaryawanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MasterKaryawanToolStripMenuItem.Click
        Dim f As New FormKaryawan()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub PenggajianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PenggajianToolStripMenuItem.Click
        Dim f As New FormPenggajian()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub LaporanPenggajianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanPenggajianToolStripMenuItem.Click
        Dim f As New FormLaporanPenggajian()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        Dim login As New FormLogin()
        login.Show()
        Me.Close()
    End Sub
End Class
