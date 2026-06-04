Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeForm()
    End Sub

    '==================== HEADER PANEL ====================
    Private Sub AddHeader()
        Dim headerPanel As New Panel()
        headerPanel.Size = New Size(Me.Width, 80)
        headerPanel.Location = New Point(0, 0)
        headerPanel.BackColor = Color.FromArgb(103, 58, 183)

        Dim titleLabel As New Label()
        titleLabel.Text = "WELCOME TO GOD'S GRACE"
        titleLabel.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        titleLabel.ForeColor = Color.White
        titleLabel.AutoSize = True
        titleLabel.Location = New Point(20, 25)

        Dim subtitleLabel As New Label()
        subtitleLabel.Text = "God's Grace Salon"
        subtitleLabel.Font = New Font("Segoe UI", 10, FontStyle.Italic)
        subtitleLabel.ForeColor = Color.White
        subtitleLabel.AutoSize = True
        subtitleLabel.Location = New Point(22, 50)

        headerPanel.Controls.Add(titleLabel)
        headerPanel.Controls.Add(subtitleLabel)
        Me.Controls.Add(headerPanel)
    End Sub

    '==================== FOOTER PANEL ====================
    Private Sub AddFooter()
        Dim footerPanel As New Panel()
        footerPanel.Size = New Size(Me.Width, 100)
        footerPanel.Location = New Point(0, Me.Height - 140)
        footerPanel.BackColor = Color.FromArgb(103, 58, 183)
        footerPanel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        ' About Us label
        Dim aboutLabel As New Label()
        aboutLabel.Text = "About Us: At God's Grace Salon, we value beauty, wellness, and confidence. " &
                          "Visit us for professional hair and beauty treatments designed to make you look and feel amazing!"
        aboutLabel.Font = New Font("Segoe UI", 9, FontStyle.Regular)
        aboutLabel.ForeColor = Color.White
        aboutLabel.AutoSize = False
        aboutLabel.Size = New Size(800, 40)
        aboutLabel.Location = New Point(20, 10)

        ' Contact label
        Dim contactLabel As New Label()
        contactLabel.Text = "📞 Contact: 078 442 1365"
        contactLabel.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        contactLabel.ForeColor = Color.White
        contactLabel.AutoSize = True
        contactLabel.Location = New Point(20, 55)

        ' Address label
        Dim addressLabel As New Label()
        addressLabel.Text = "📍 Address: Mdantsane Mall, NU 6, East London, Eastern Cape"
        addressLabel.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        addressLabel.ForeColor = Color.White
        addressLabel.AutoSize = True
        addressLabel.Location = New Point(250, 55)

        footerPanel.Controls.Add(aboutLabel)
        footerPanel.Controls.Add(contactLabel)
        footerPanel.Controls.Add(addressLabel)

        Me.Controls.Add(footerPanel)
    End Sub

    '==================== FORM INITIALIZATION ====================
    Private Sub InitializeForm()
        ' Configure form appearance
        Me.BackColor = Color.FromArgb(249, 245, 255) ' Light purple background
        Me.Font = New Font("Segoe UI", 9)
        Me.Size = New Size(1000, 650)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Set form title
        Me.Text = "WELCOME! - God's Grace Salon"

        ' Add header and footer
        AddHeader()
        AddFooter()
    End Sub

    '==================== MENU ITEM HANDLERS ====================
    Private Sub SignInToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SignInToolStripMenuItem1.Click
        Me.Hide()
        frmLoginForm.Show()
    End Sub

    Private Sub SignUpToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SignUpToolStripMenuItem1.Click
        Me.Hide()
        frmRegistration.Show()
    End Sub

    Private Sub BookNowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BookNowToolStripMenuItem.Click
        Me.Hide()
        frmBookAppointment.Show()
    End Sub

    Private Sub ServicesOfferedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ServicesOfferedToolStripMenuItem.Click
        Me.Hide()
        frmOurServices.Show()
    End Sub

    Private Sub btnBook_Click(sender As Object, e As EventArgs) Handles btnBook.Click
        Me.Hide()
        frmBookAppointment.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Me.Hide()
        frmBookAppointment.Show()
    End Sub

    Private Sub AboutUsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutUsToolStripMenuItem.Click
        MessageBox.Show("At God's Grace Salon, we provide top-quality hair, beauty, and wellness services " &
                        "to help you look and feel your best. Visit us at Mdantsane Mall, NU 6, East London.",
                        "About Us", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ContactUsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ContactUsToolStripMenuItem.Click
        Me.Hide()
        frmContactUs.Show()
    End Sub
End Class
