Public Class frmAdminHome
    ' Store reference to currently displayed form
    Private currentChildForm As Form = Nothing

    Private Sub linkCancel_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkCancel.LinkClicked
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Confirm Exit",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Me.Hide()
            frmLoginForm.Show()
        End If
    End Sub

    Private Sub btnEmployees_Click(sender As Object, e As EventArgs) Handles btnEmployees.Click
        OpenChildForm(New frmEmployeeManagement())
    End Sub

    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        OpenChildForm(New frmAppointmentBookings(SessionManager.IsLoggedIn))
    End Sub

    Private Sub btnPayments_Click(sender As Object, e As EventArgs) Handles btnPayments.Click
        OpenChildForm(New frmPaymentProcessing(SessionManager.IsLoggedIn))
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        OpenChildForm(New frmServiceManagement())
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        OpenChildForm(New frmInventoryManagement())
    End Sub

    Private Sub OpenChildForm(childForm As Form)
        ' Close current child form if exists
        If currentChildForm IsNot Nothing Then
            currentChildForm.Close()
        End If

        ' Set up the new child form
        currentChildForm = childForm
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill

        ' Add to main panel and show
        pnlMainContent.Controls.Add(childForm)
        pnlMainContent.Tag = childForm
        childForm.BringToFront()
        childForm.Show()
    End Sub

    Private Sub frmAdminHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optional: Open a default form when admin home loads
        ' OpenChildForm(New frmDashboardOverview()) ' Create this form if needed
    End Sub

    Private Sub pnlMainContent_Paint(sender As Object, e As PaintEventArgs) Handles pnlMainContent.Paint
        ' Optional: Add custom painting if needed
    End Sub

    Private Sub frmAdminHome_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Clean up child forms
        If currentChildForm IsNot Nothing Then
            currentChildForm.Close()
        End If
    End Sub
End Class