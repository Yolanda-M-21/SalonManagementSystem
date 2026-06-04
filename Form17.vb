Public Class frmContactUs
    Private Sub frmContactUs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Contact Us - God's Grace Salon"
        Me.BackColor = Color.FromArgb(249, 245, 255)
        Me.Size = New Size(600, 400)
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim header As New Label()
        header.Text = "Get in Touch with Us"
        header.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        header.ForeColor = Color.FromArgb(103, 58, 183)
        header.AutoSize = True
        header.Location = New Point(25, 30)

        Dim details As New Label()
        details.Text = "📞 078 442 1365" & vbCrLf &
                       "📍 Mdantsane Mall, NU 6, East London, Eastern Cape" & vbCrLf &
                       "We’re open Monday to Saturday, 8 AM – 6 PM."
        details.Font = New Font("Segoe UI", 11)
        details.ForeColor = Color.Black
        details.AutoSize = True
        details.Location = New Point(25, 80)

        Dim btnBack As New Button()
        btnBack.Text = "← Back to Home"
        btnBack.Size = New Size(150, 40)
        btnBack.Location = New Point(25, 300)
        AddHandler btnBack.Click, Sub() Me.Hide()
        Form3.Show()

        Me.Controls.Add(header)
        Me.Controls.Add(details)
        Me.Controls.Add(btnBack)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Hide()
        Form3.Show()
    End Sub
End Class
