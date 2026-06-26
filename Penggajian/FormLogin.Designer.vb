<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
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
        Label0 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        txtusername = New TextBox()
        txtpassword = New TextBox()
        btnlogin = New Button()
        btnexit = New Button()
        SuspendLayout()

        Label0.AutoSize = True
        Label0.Location = New Point(45, 15)
        Label0.Name = "Label0"
        Label0.Size = New Size(280, 20)
        Label0.TabIndex = 0
        Label0.Text = "Sistem Penggajian Karyawan"

        Label1.AutoSize = True
        Label1.Location = New Point(45, 64)
        Label1.Name = "Label1"
        Label1.Size = New Size(75, 20)
        Label1.TabIndex = 1
        Label1.Text = "Username"

        Label2.AutoSize = True
        Label2.Location = New Point(45, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 20)
        Label2.TabIndex = 2
        Label2.Text = "Password"

        txtusername.Location = New Point(158, 64)
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(125, 27)
        txtusername.TabIndex = 3

        txtpassword.Location = New Point(158, 117)
        txtpassword.Name = "txtpassword"
        txtpassword.PasswordChar = "*"c
        txtpassword.Size = New Size(125, 27)
        txtpassword.TabIndex = 4

        btnlogin.Location = New Point(45, 175)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(94, 29)
        btnlogin.TabIndex = 5
        btnlogin.Text = "Login"
        btnlogin.UseVisualStyleBackColor = True

        btnexit.Location = New Point(158, 175)
        btnexit.Name = "btnexit"
        btnexit.Size = New Size(94, 29)
        btnexit.TabIndex = 6
        btnexit.Text = "Exit"
        btnexit.UseVisualStyleBackColor = True

        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnexit)
        Controls.Add(btnlogin)
        Controls.Add(txtpassword)
        Controls.Add(txtusername)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Label0)
        Name = "FormLogin"
        Text = "Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label0 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtusername As TextBox
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents btnlogin As Button
    Friend WithEvents btnexit As Button
End Class
