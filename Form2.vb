Imports System.Data.OleDb
Imports System.Threading

Public Class frmLoginForm
    Private _failedAttempts As Integer = 0
    Private ReadOnly _maxAttempts As Integer = 5
    Private _lockoutUntil As DateTime? = Nothing
    Private ReadOnly _lockoutDuration As TimeSpan = TimeSpan.FromMinutes(15)

    Private Sub frmLoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            ' Initialize the database connection
            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            ' Test connection
            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file and try again.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Return
            End If

            ' Clear any existing session
            SessionManager.ClearSession()

            ' Configure UI
            '  ConfigureBackButton()
            UpdateLockoutStatus()

            ' Set focus to username field
            txtUsername.Focus()

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Private Sub ConfigureBackButton()
    '     btnBack.Text = "Back"
    ' btnBack.Image = My.Resources.back_arrow ' Uncomment if you have resources
    '     btnBack.ImageAlign = ContentAlignment.MiddleLeft
    '     btnBack.TextAlign = ContentAlignment.MiddleRight
    ' End Sub

    Private Sub LoginBtn_Click(sender As Object, e As EventArgs) Handles LoginBtn.Click
        ' Check if account is locked out
        If IsAccountLockedOut() Then
            ShowLockoutMessage()
            Return
        End If

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Validation
        If Not ValidateInput(username, password) Then
            Return
        End If

        ' Attempt login
        AttemptLogin(username, password)
    End Sub

    Private Function IsAccountLockedOut() As Boolean
        If _lockoutUntil.HasValue AndAlso DateTime.Now < _lockoutUntil.Value Then
            Return True
        ElseIf _lockoutUntil.HasValue Then
            ' Lockout period has expired
            _lockoutUntil = Nothing
            _failedAttempts = 0
            UpdateLockoutStatus()
        End If
        Return False
    End Function

    Private Sub ShowLockoutMessage()
        If _lockoutUntil.HasValue Then
            Dim remainingTime = _lockoutUntil.Value - DateTime.Now
            MessageBox.Show($"Too many failed login attempts. Account locked for {remainingTime.Minutes} minutes and {remainingTime.Seconds} seconds.",
                          "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Function ValidateInput(username As String, password As String) As Boolean
        If Not ValidationHelper.IsRequired(username) Then
            MessageBox.Show("Please enter your username.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        If Not ValidationHelper.IsRequired(password) Then
            MessageBox.Show("Please enter your password.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If

        If Not ValidationHelper.IsValidUsername(username) Then
            MessageBox.Show("Invalid username format.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub AttemptLogin(username As String, password As String)
        Try
            ' Show loading state
            LoginBtn.Enabled = False
            LoginBtn.Text = "Signing In..."

            ' Fetch user from database using parameterized query
            Dim query As String = "SELECT PersonID, Username, Role, Password, FName, LName, Email FROM Persons WHERE Username = @Username"
            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar)
            }

            Dim dt As DataTable = DatabaseHelper.GetDataTable(query, parameters)

            ' Check if user exists
            If dt.Rows.Count = 0 Then
                HandleFailedLogin("Invalid username or password.")
                Return
            End If

            ' Verify password using the secure method
            Dim storedHash As String = dt.Rows(0)("Password").ToString()
            If Not SecurityHelper.VerifyPassword(password, storedHash) Then
                HandleFailedLogin("Invalid username or password.")
                Return
            End If

            ' Login successful - reset failed attempts
            _failedAttempts = 0
            _lockoutUntil = Nothing

            ' Get user data
            Dim userId As Integer = Convert.ToInt32(dt.Rows(0)("PersonID"))
            Dim role As String = dt.Rows(0)("Role").ToString()

            ' Build display name from first and last name
            Dim firstName As String = If(dt.Rows(0)("FName") IsNot DBNull.Value, dt.Rows(0)("FName").ToString(), "")
            Dim lastName As String = If(dt.Rows(0)("LName") IsNot DBNull.Value, dt.Rows(0)("LName").ToString(), "")
            Dim displayName As String = $"{firstName} {lastName}".Trim()
            If String.IsNullOrEmpty(displayName) Then displayName = username

            Dim email As String = If(dt.Rows(0)("Email") IsNot DBNull.Value, dt.Rows(0)("Email").ToString(), "")

            ' Create session
            SessionManager.CreateSession(userId, username, role, displayName, email)

            ' Log successful login
            LogLoginActivity(username, True)

            ' Redirect based on role
            OpenRoleDashboard(role)

            Me.Hide()

        Catch ex As Exception
            MessageBox.Show($"Login error: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            LogLoginActivity(username, False, ex.Message)
        Finally
            ' Reset UI
            LoginBtn.Enabled = True
            LoginBtn.Text = "Login"
        End Try
    End Sub

    Private Sub HandleFailedLogin(message As String)
        _failedAttempts += 1

        If _failedAttempts >= _maxAttempts Then
            _lockoutUntil = DateTime.Now.Add(_lockoutDuration)
            ShowLockoutMessage()
        Else
            Dim remainingAttempts = _maxAttempts - _failedAttempts
            MessageBox.Show($"{message}{vbCrLf}Remaining attempts: {remainingAttempts}",
                          "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        ' Clear password and refocus
        txtPassword.Clear()
        txtPassword.Focus()

        ' Update UI to show lockout status
        UpdateLockoutStatus()

        ' Log failed attempt
        LogLoginActivity(txtUsername.Text.Trim(), False, message)
    End Sub

    Private Sub UpdateLockoutStatus()
        If _lockoutUntil.HasValue Then
            Dim remainingTime = _lockoutUntil.Value - DateTime.Now
            If remainingTime > TimeSpan.Zero Then
                lblStatus.Text = $"Account locked: {remainingTime:mm\:ss}"
                lblStatus.Visible = True
                LoginBtn.Enabled = False
                Return
            End If
        End If

        lblStatus.Visible = False
        LoginBtn.Enabled = True
    End Sub

    Private Sub OpenRoleDashboard(role As String)
        Select Case role.ToLower()
            Case "admin"
                Dim adminDash As New frmAdminHome()
                adminDash.Show()
            Case "employee"
                Dim employeeDash As New frmEmpDashboard()
                employeeDash.Show()
            Case "client"
                ' Get the actual logged-in client ID from SessionManager
                Dim clientID As Integer = SessionManager.CurrentSession.PersonId
                Dim clientDash As New frmClientDashboard(clientID)
                clientDash.Show()
            Case Else
                MessageBox.Show("Unknown user role. Please contact system administrator.",
                          "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionManager.ClearSession()
        End Select
    End Sub

    Private Sub LogLoginActivity(username As String, success As Boolean, Optional errorMessage As String = "")
        Try
            Dim activity As String = If(success, "Successful login", $"Failed login: {errorMessage}")
            Dim logSql As String = "INSERT INTO ActivityLog (Username, Activity, ActivityDate, Success) VALUES (@Username, @Activity, @ActivityDate, @Success)"

            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", activity, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date),
                DatabaseHelper.CreateParam("@Success", success, OleDbType.Boolean)
            }

            DatabaseHelper.ExecuteNonQuery(logSql, logParams)
        Catch
            ' Silent fail for logging - don't affect user experience
        End Try
    End Sub

    ' Enter key functionality
    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtPassword.Focus()
        End If
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoginBtn.PerformClick()
        End If
    End Sub

    ' Real-time validation feedback
    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        UpdateLoginButtonState()
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        UpdateLoginButtonState()
    End Sub

    Private Sub UpdateLoginButtonState()
        Dim usernameValid = ValidationHelper.IsRequired(txtUsername.Text.Trim())
        Dim passwordValid = ValidationHelper.IsRequired(txtPassword.Text)
        LoginBtn.Enabled = usernameValid AndAlso passwordValid AndAlso Not IsAccountLockedOut()
    End Sub

    ' Form closing event
    Private Sub frmLoginForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Clear sensitive data from memory
        txtPassword.Clear()
        txtUsername.Clear()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        frmRegistration.Show()
        Me.Hide()
    End Sub

    Private Sub Back_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles Back.LinkClicked
        Form3.Show()
        Me.Hide()
    End Sub
End Class
