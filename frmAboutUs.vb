Public Class frmAboutUs
    Private Sub frmAboutUs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "About Us - God's Grace Salon"
        Me.BackColor = Color.FromArgb(249, 245, 255)
        Me.Size = New Size(600, 400)
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim lbl As New Label()
        lbl.Text = "At God's Grace Salon, beauty meets care." & vbCrLf &
                   "We specialize in professional hair styling, braiding, and grooming." & vbCrLf &
                   "Our mission is to help every client feel confident, radiant, and renewed."
        lbl.Font = New Font("Segoe UI", 11)
        lbl.ForeColor = Color.Black
        lbl.AutoSize = False
        lbl.Size = New Size(550, 200)
        lbl.Location = New Point(25, 80)

        Dim btnBack As New Button()
        btnBack.Text = "← Back to Home"
        btnBack.Size = New Size(150, 40)
        btnBack.Location = New Point(25, 20)
        '  AddHandler btnBack.Click, Sub() Me.Hide() : Form3.Show()

        Me.Controls.Add(btnBack)
        Me.Controls.Add(lbl)
    End Sub
End Class
