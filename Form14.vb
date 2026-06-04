Imports System.Data.OleDb

Public Class frmRegistration

    Private Sub frmRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize database connection
            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            ' Test connection
            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            LoadGender()
            LoadRole()

            ' Set default dates
            dtpDate.Value = Date.Today.AddYears(-18) ' Default to 18 years old
            dtpDateCreated.Value = Date.Today

        Catch ex As Exception
            MessageBox.Show("Initialization failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadGender()
        cboGender.Items.Clear()
        cboGender.Items.Add("Female")
        cboGender.Items.Add("Male")
        cboGender.Items.Add("Other")
        cboGender.SelectedIndex = 0
    End Sub

    Private Sub LoadRole()
        cboRole.Items.Clear()
        cboRole.Items.Add("Client")
        cboRole.Items.Add("Employee")
        cboRole.Items.Add("Admin")
        cboRole.SelectedIndex = 0
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If Not ValidateForm() Then
            Exit Sub
        End If

        ' Check if username already exists
        If CheckUsernameExists(txtUName.Text.Trim()) Then
            MessageBox.Show("Username already exists. Please choose a different username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUName.Focus()
            Exit Sub
        End If

        ' Check if email already exists
        If CheckEmailExists(txtEmail.Text.Trim()) Then
            MessageBox.Show("Email address already registered. Please use a different email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Exit Sub
        End If

        ' Proceed with registration
        RegisterUser()
    End Sub

    Private Function ValidateForm() As Boolean
        ' Required field validation
        If Not ValidationHelper.IsRequired(txtFName.Text, 2) Then
            MessageBox.Show("First name is required and must be at least 2 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFName.Focus()
            Return False
        End If

        If Not ValidationHelper.IsRequired(txtLName.Text, 2) Then
            MessageBox.Show("Last name is required and must be at least 2 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLName.Focus()
            Return False
        End If

        If Not ValidationHelper.IsRequired(txtUName.Text, 3) Then
            MessageBox.Show("Username is required and must be at least 3 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUName.Focus()
            Return False
        End If

        If Not ValidationHelper.IsValidUsername(txtUName.Text.Trim()) Then
            MessageBox.Show("Username can only contain letters, numbers, underscores, and hyphens.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUName.Focus()
            Return False
        End If

        ' Email validation
        If Not ValidationHelper.IsEmail(txtEmail.Text.Trim()) Then
            MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        ' Phone validation
        If Not ValidationHelper.IsPhone(txtContact.Text.Trim()) Then
            MessageBox.Show("Please enter a valid phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContact.Focus()
            Return False
        End If

        ' Password validation
        If txtPass.Text.Length < 8 Then
            MessageBox.Show("Password must be at least 8 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPass.Focus()
            Return False
        End If

        If Not ValidationHelper.IsStrongPassword(txtPass.Text) Then
            Dim feedback = ValidationHelper.GetPasswordStrengthFeedback(txtPass.Text)
            MessageBox.Show($"Password is not strong enough. {feedback}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPass.Focus()
            Return False
        End If

        If txtPass.Text <> txtConPass.Text Then
            MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtConPass.Focus()
            Return False
        End If

        ' Age validation (must be at least 16 years old)
        Dim minAge = Date.Today.AddYears(-16)
        If dtpDate.Value > minAge Then
            MessageBox.Show("You must be at least 16 years old to register.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpDate.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function CheckUsernameExists(username As String) As Boolean
        Dim checkSql = "SELECT COUNT(*) FROM Persons WHERE Username = @username"
        Dim params As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@username", username, OleDbType.VarChar)
        }

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(checkSql, params, 0)
        Return count > 0
    End Function

    Private Function CheckEmailExists(email As String) As Boolean
        Dim checkSql = "SELECT COUNT(*) FROM Persons WHERE Email = @email"
        Dim params As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@email", email, OleDbType.VarChar)
        }

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(checkSql, params, 0)
        Return count > 0
    End Function

    Private Sub RegisterUser()
        Dim fname As String = txtFName.Text.Trim()
        Dim lname As String = txtLName.Text.Trim()
        Dim gender As String = If(cboGender.SelectedItem IsNot Nothing, cboGender.SelectedItem.ToString(), "")
        Dim dob As Date = dtpDate.Value.Date
        Dim contact As String = txtContact.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim homeAddress As String = txtHome.Text.Trim()
        Dim city As String = txtCity.Text.Trim()
        Dim postalCode As String = txtCode.Text.Trim()
        Dim username As String = txtUName.Text.Trim()
        Dim password As String = txtPass.Text
        Dim role As String = If(cboRole.SelectedItem IsNot Nothing, cboRole.SelectedItem.ToString(), "")
        Dim dateCreated As Date = dtpDateCreated.Value.Date

        ' Hash password using the secure PBKDF2 method
        Dim hashedPassword As String = SecurityHelper.ComputeHashPassword(password)

        ' Insert into database using parameterized query
        Dim insertSql As String =
            "INSERT INTO Persons ([FName], [LName], [Gender], [Date_of_Birth], [Cellphone], [Email], [Home_Address], [City], [Postal_Code], [Username], [Password], [Role], [Date_Created]) " &
            "VALUES (@FName, @LName, @Gender, @Date_of_Birth, @Cellphone, @Email, @Home_Address, @City, @Postal_Code, @Username, @Password, @Role, @Date_Created)"

        Dim params As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@FName", fname, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@LName", lname, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Gender", gender, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Date_of_Birth", dob, OleDbType.Date),
            DatabaseHelper.CreateParam("@Cellphone", contact, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Email", email, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Home_Address", homeAddress, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@City", city, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Postal_Code", postalCode, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Password", hashedPassword, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Role", role, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Date_Created", dateCreated, OleDbType.Date)
        }

        Try
            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(insertSql, params)
            If rowsAffected > 0 Then
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Log the registration activity
                LogRegistration(username, role)

                ClearForm()

                ' Optionally open login form
                frmLoginForm.Show()
                Me.Close()
            Else
                MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error during registration: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LogRegistration(username As String, role As String)
        Try
            Dim logSql = "INSERT INTO ActivityLog (Username, Activity, ActivityDate) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", $"User registration - Role: {role}", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", Date.Now, OleDbType.Date)
            }
            DatabaseHelper.ExecuteNonQuery(logSql, logParams)
        Catch
            ' Silent fail for logging - don't affect user experience
        End Try
    End Sub

    Private Sub ClearForm()
        ' Clear all input fields
        txtFName.Clear()
        txtLName.Clear()
        cboGender.SelectedIndex = 0
        dtpDate.Value = Date.Today.AddYears(-18)
        txtContact.Clear()
        txtEmail.Clear()
        txtHome.Clear()
        txtCity.Clear()
        txtCode.Clear()
        txtUName.Clear()
        txtPass.Clear()
        txtConPass.Clear()
        cboRole.SelectedIndex = 0
        dtpDateCreated.Value = Date.Today

        ' Set focus to first field
        txtFName.Focus()
    End Sub

    Private Sub txtPass_TextChanged(sender As Object, e As EventArgs) Handles txtPass.TextChanged
        ' Real-time password strength feedback
        UpdatePasswordStrengthIndicator()
    End Sub

    Private Sub UpdatePasswordStrengthIndicator()
        If String.IsNullOrEmpty(txtPass.Text) Then
            lblPasswordStrength.Text = ""
            lblPasswordStrength.ForeColor = Color.Gray
            Return
        End If

        If ValidationHelper.IsStrongPassword(txtPass.Text) Then
            lblPasswordStrength.Text = "Strong password ✓"
            lblPasswordStrength.ForeColor = Color.Green
        Else
            Dim feedback = ValidationHelper.GetPasswordStrengthFeedback(txtPass.Text)
            lblPasswordStrength.Text = feedback
            lblPasswordStrength.ForeColor = Color.OrangeRed
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim result = MessageBox.Show("Are you sure you want to cancel registration?", "Confirm Cancel",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Me.Hide()
            frmLoginForm.Show()
        End If
    End Sub

    ' Enter key navigation
    Private Sub Control_KeyDown(sender As Object, e As KeyEventArgs) Handles _
        txtFName.KeyDown, txtLName.KeyDown, txtContact.KeyDown, txtEmail.KeyDown,
        txtHome.KeyDown, txtCity.KeyDown, txtCode.KeyDown, txtUName.KeyDown,
        txtPass.KeyDown, txtConPass.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SelectNextControl(sender, True, True, True, True)
        End If
    End Sub
End Class