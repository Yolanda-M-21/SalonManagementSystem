Imports System.Data.OleDb

Public Class frmEmployeeManagement

    Private Sub frmEmployeeManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            dtpHireDate.Value = DateTime.Now
            dtpDOB.Value = DateTime.Now.AddYears(-25)
            LoadGenderComboBox()
            LoadRoleComboBox()
            LoadEmployees()

            ConfigureDataGridView()

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadGenderComboBox()
        cboGender.Items.Clear()
        cboGender.Items.AddRange(New String() {"Male", "Female", "Other"})
    End Sub

    Private Sub LoadRoleComboBox()
        cboRole.Items.Clear()
        cboRole.Items.AddRange(New String() {"Employee", "Admin"})
    End Sub

    Private Sub ConfigureDataGridView()
        dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmployees.MultiSelect = False
        dgvEmployees.ReadOnly = True
        dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub


    Private Sub LoadEmployees(Optional nameSearch As String = "")
        Try
            Dim sql As String = "SELECT p.PersonID, p.FName, p.LName, p.Gender, p.Date_Of_Birth, p.Cellphone, p.Email,
                                p.Home_Address, p.City, p.Postal_Code, p.Username, p.Password, p.Role, p.Date_Created,
                               e.HireDate, e.Speciality " &
                               "FROM Persons p " &
                               "INNER JOIN Employee e ON p.PersonID = e.PersonID " &
                               "WHERE p.Role IN ('Employee', 'Admin')"

            Dim parameters As New List(Of OleDbParameter)

            If Not String.IsNullOrWhiteSpace(nameSearch) Then
                sql &= " AND (p.FName LIKE @nameSearch OR p.LName LIKE @nameSearch OR p.FName & ' ' & p.LName LIKE @nameSearch)"
                parameters.Add(DatabaseHelper.CreateParam("@nameSearch", "%" & nameSearch & "%", OleDbType.VarChar))
            End If

            sql &= " ORDER BY p.FName, p.LName"

            Dim dt As DataTable = DatabaseHelper.GetDataTable(sql, parameters)
            dgvEmployees.DataSource = dt

            lblStatus.Text = $"Found {dt.Rows.Count} employee(s)"
        Catch ex As Exception
            MessageBox.Show($"Error loading employees: {ex.Message}", "Database Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInputs() As Boolean
        If Not ValidationHelper.IsRequired(txtFName.Text, 2) Then
            MessageBox.Show("First name is required and must be at least 2 characters long.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFName.Focus()
            Return False
        End If

        If Not ValidationHelper.IsRequired(txtLName.Text, 2) Then
            MessageBox.Show("Last name is required and must be at least 2 characters long.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLName.Focus()
            Return False
        End If

        If cboGender.SelectedIndex = -1 Then
            MessageBox.Show("Please select gender.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboGender.Focus()
            Return False
        End If

        If Not ValidationHelper.IsRequired(txtUsername.Text, 3) Then
            MessageBox.Show("Username is required and must be at least 3 characters long.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        If Not ValidationHelper.IsValidUsername(txtUsername.Text.Trim()) Then
            MessageBox.Show("Username can only contain letters, numbers, underscores, and hyphens.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtEmail.Text) AndAlso Not ValidationHelper.IsEmail(txtEmail.Text.Trim()) Then
            MessageBox.Show("Please enter a valid email address.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtContact.Text) AndAlso Not ValidationHelper.IsPhone(txtContact.Text.Trim()) Then
            MessageBox.Show("Please enter a valid phone number.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContact.Focus()
            Return False
        End If

        If Not String.IsNullOrEmpty(txtPassword.Text) Then
            If txtPassword.Text.Length < 8 Then
                MessageBox.Show("Password must be at least 8 characters long.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return False
            End If

            If Not ValidationHelper.IsStrongPassword(txtPassword.Text) Then
                Dim feedback = ValidationHelper.GetPasswordStrengthFeedback(txtPassword.Text)
                MessageBox.Show($"Password is not strong enough. {feedback}", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return False
            End If

            If txtPassword.Text <> txtConfirmPassword.Text Then
                MessageBox.Show("Passwords do not match.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtConfirmPassword.Focus()
                Return False
            End If
        End If

        If cboRole.SelectedIndex = -1 Then
            MessageBox.Show("Please select role.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboRole.Focus()
            Return False
        End If

        Dim minAge = Date.Today.AddYears(-18)
        If dtpDOB.Value > minAge Then
            MessageBox.Show("Employee must be at least 18 years old.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpDOB.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
        dgvEmployees.ClearSelection()
        lblStatus.Text = "Ready"
    End Sub

    Private Sub ClearForm()
        txtFName.Clear()
        txtLName.Clear()
        cboGender.SelectedIndex = -1
        dtpDOB.Value = DateTime.Now.AddYears(-25)
        txtContact.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtCity.Clear()
        txtPostalCode.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        txtConfirmPassword.Clear()
        cboRole.SelectedIndex = -1
        dtpHireDate.Value = DateTime.Now
        txtSpeciality.Clear()

        txtFName.Focus()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Exit Sub

        If CheckUsernameExists(txtUsername.Text.Trim()) Then
            MessageBox.Show("Username already exists. Please choose a different username.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

        AddNewEmployee()
    End Sub

    Private Function CheckUsernameExists(username As String, Optional excludePersonId As Integer = -1) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM Persons WHERE Username = @Username"
        If excludePersonId > 0 Then
            sql &= " AND PersonID <> @PersonID"
        End If

        Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar)
        }

        If excludePersonId > 0 Then
            parameters.Add(DatabaseHelper.CreateParam("@PersonID", excludePersonId, OleDbType.Integer))
        End If

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(sql, parameters, 0)
        Return count > 0
    End Function

    Private Sub AddNewEmployee()
        Dim hashedPassword As String = If(Not String.IsNullOrEmpty(txtPassword.Text),
                                        SecurityHelper.ComputeHashPassword(txtPassword.Text),
                                        String.Empty)
        Dim commands As New List(Of Tuple(Of String, List(Of OleDbParameter)))

        Dim insertPersonSql As String = "INSERT INTO Persons ([FName], [LName], [Gender], [Date_Of_Birth], [Cellphone], [Email],
                                       [Home_Address], [City], [Postal_Code], [Username], [Password], [Role], [Date_Created]) " &
                                       "VALUES (@FName, @LName, @Gender, @DOB, @Cellphone, @Email, @Address, @City,
                                       @PostalCode, @Username, @Password, @Role, @DateCreated)"

        Dim personParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@FName", txtFName.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@LName", txtLName.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Gender", cboGender.SelectedItem.ToString(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@DOB", dtpDOB.Value.Date, OleDbType.Date),
            DatabaseHelper.CreateParam("@Cellphone", If(String.IsNullOrWhiteSpace(txtContact.Text), DBNull.Value, txtContact.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Email", If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@City", If(String.IsNullOrWhiteSpace(txtCity.Text), DBNull.Value, txtCity.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@PostalCode", If(String.IsNullOrWhiteSpace(txtPostalCode.Text), DBNull.Value, txtPostalCode.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Username", txtUsername.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Password", hashedPassword, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Role", cboRole.SelectedItem.ToString(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@DateCreated", Date.Now, OleDbType.Date)
        }

        commands.Add(Tuple.Create(insertPersonSql, personParams))

        Dim insertEmployeeSql As String = "INSERT INTO Employee ([PersonID], [HireDate], [Speciality]) " &
                                         "VALUES (@@IDENTITY, @HireDate, @Speciality)"

        Dim employeeParams As New List(Of OleDbParameter) From {
         DatabaseHelper.CreateParam("@HireDate", dtpHireDate.Value.Date, OleDbType.Date),
            DatabaseHelper.CreateParam("@Speciality", If(String.IsNullOrWhiteSpace(txtSpeciality.Text), DBNull.Value, txtSpeciality.Text.Trim()), OleDbType.VarChar)
        }

        commands.Add(Tuple.Create(insertEmployeeSql, employeeParams))

        If DatabaseHelper.ExecuteTransaction(commands) Then
            MessageBox.Show("Employee added successfully!", "Success",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            LogActivity($"Added employee: {txtFName.Text} {txtLName.Text} ({txtUsername.Text})")
            LoadEmployees()
            ClearForm()
        Else
            MessageBox.Show("Failed to add employee. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvEmployees.CurrentRow Is Nothing Then
            MessageBox.Show("Please select an employee to update.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateInputs() Then Exit Sub

        Dim personID As Integer = CInt(dgvEmployees.CurrentRow.Cells("PersonID").Value)

        If CheckUsernameExists(txtUsername.Text.Trim(), personID) Then
            MessageBox.Show("Username already exists. Please choose a different username.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

        UpdateEmployee(personID)
    End Sub

    Private Sub UpdateEmployee(personID As Integer)
        Dim passwordToUse As String
        If String.IsNullOrEmpty(txtPassword.Text) Then
            passwordToUse = dgvEmployees.CurrentRow.Cells("Password").Value.ToString()
        Else
            passwordToUse = SecurityHelper.ComputeHashPassword(txtPassword.Text)
        End If

        Dim commands As New List(Of Tuple(Of String, List(Of OleDbParameter)))

        Dim updatePersonSql As String = "UPDATE Persons SET FName=@FName, LName=@LName, Gender=@Gender,
                                       Date_Of_Birth=@DOB, Cellphone=@Cellphone, Email=@Email,Home_Address=@Address, City=@City, Postal_Code=@PostalCode, 
                                       Username=@Username, Password=@Password, Role=@Role " &
                                      "WHERE PersonID=@PersonID"

        Dim personParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@FName", txtFName.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@LName", txtLName.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Gender", cboGender.SelectedItem.ToString(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@DOB", dtpDOB.Value.Date, OleDbType.Date),
            DatabaseHelper.CreateParam("@Cellphone", If(String.IsNullOrWhiteSpace(txtContact.Text), DBNull.Value, txtContact.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Email", If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Address", If(String.IsNullOrWhiteSpace(txtAddress.Text), DBNull.Value, txtAddress.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@City", If(String.IsNullOrWhiteSpace(txtCity.Text), DBNull.Value, txtCity.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@PostalCode", If(String.IsNullOrWhiteSpace(txtPostalCode.Text), DBNull.Value, txtPostalCode.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Username", txtUsername.Text.Trim(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Password", passwordToUse, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Role", cboRole.SelectedItem.ToString(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@PersonID", personID, OleDbType.Integer)
        }

        commands.Add(Tuple.Create(updatePersonSql, personParams))

        Dim updateEmployeeSql As String = "UPDATE Employee SET HireDate=@HireDate, Speciality=@Speciality " &
                                         "WHERE PersonID=@PersonID"

        Dim employeeParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@HireDate", dtpHireDate.Value.Date, OleDbType.Date),
            DatabaseHelper.CreateParam("@Speciality", If(String.IsNullOrWhiteSpace(txtSpeciality.Text), DBNull.Value, txtSpeciality.Text.Trim()), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@PersonID", personID, OleDbType.Integer)
        }

        commands.Add(Tuple.Create(updateEmployeeSql, employeeParams))
        If DatabaseHelper.ExecuteTransaction(commands) Then
            MessageBox.Show("Employee updated successfully!", "Success",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            LogActivity($"Updated employee: {txtFName.Text} {txtLName.Text} ({txtUsername.Text})")
            LoadEmployees()
            ClearForm()
        Else
            MessageBox.Show("Failed to update employee. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvEmployees.CurrentRow Is Nothing Then
            MessageBox.Show("Please select an employee to delete.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim personID As Integer = CInt(dgvEmployees.CurrentRow.Cells("PersonID").Value)
        Dim employeeName = $"{dgvEmployees.CurrentRow.Cells("FName").Value} {dgvEmployees.CurrentRow.Cells("LName").Value}"

        If MessageBox.Show($"Are you sure you want to delete employee {employeeName}? This action cannot be undone.",
                         "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

            DeleteEmployee(personID, employeeName)
        End If
    End Sub

    Private Sub DeleteEmployee(personID As Integer, employeeName As String)
        Dim commands As New List(Of Tuple(Of String, List(Of OleDbParameter)))
        Dim deleteEmployeeSql As String = "DELETE FROM Employee WHERE PersonID=@PersonID"
        Dim employeeParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@PersonID", personID, OleDbType.Integer)
        }
        commands.Add(Tuple.Create(deleteEmployeeSql, employeeParams))
        Dim deletePersonSql As String = "DELETE FROM Persons WHERE PersonID=@PersonID"
        Dim personParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@PersonID", personID, OleDbType.Integer)
        }
        commands.Add(Tuple.Create(deletePersonSql, personParams))

        If DatabaseHelper.ExecuteTransaction(commands) Then
            MessageBox.Show("Employee deleted successfully.", "Deleted",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
            LogActivity($"Deleted employee: {employeeName}")
            LoadEmployees()
            ClearForm()
        Else
            MessageBox.Show("Failed to delete employee. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub dgvEmployees_SelectionChanged(sender As Object, e As EventArgs) Handles dgvEmployees.SelectionChanged
        If dgvEmployees.CurrentRow IsNot Nothing AndAlso dgvEmployees.CurrentRow.Index >= 0 Then
            Dim row As DataGridViewRow = dgvEmployees.CurrentRow
            txtFName.Text = SafeToString(row.Cells("FName").Value)
            txtLName.Text = SafeToString(row.Cells("LName").Value)
            cboGender.SelectedItem = SafeToString(row.Cells("Gender").Value)

            If IsDate(row.Cells("Date_Of_Birth").Value) Then
                dtpDOB.Value = Convert.ToDateTime(row.Cells("Date_Of_Birth").Value)
            End If

            txtContact.Text = SafeToString(row.Cells("Cellphone").Value)
            txtEmail.Text = SafeToString(row.Cells("Email").Value)
            txtAddress.Text = SafeToString(row.Cells("Home_Address").Value)
            txtCity.Text = SafeToString(row.Cells("City").Value)
            txtPostalCode.Text = SafeToString(row.Cells("Postal_Code").Value)
            txtUsername.Text = SafeToString(row.Cells("Username").Value)

            txtPassword.Clear()
            txtConfirmPassword.Clear()

            cboRole.SelectedItem = SafeToString(row.Cells("Role").Value)

            If IsDate(row.Cells("HireDate").Value) Then
                dtpHireDate.Value = Convert.ToDateTime(row.Cells("HireDate").Value)
            End If

            txtSpeciality.Text = SafeToString(row.Cells("Speciality").Value)
        End If
    End Sub

    Private Function SafeToString(value As Object) As String
        Return If(value Is Nothing OrElse Convert.IsDBNull(value), String.Empty, value.ToString())
    End Function

    Private Function IsDate(value As Object) As Boolean
        Return value IsNot Nothing AndAlso Not Convert.IsDBNull(value) AndAlso TypeOf value Is DateTime
    End Function

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadEmployees(txtSearch.Text.Trim())
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub LogActivity(activity As String)
        Try
            Dim currentUser = If(SessionManager.CurrentSession IsNot Nothing,
                               SessionManager.CurrentSession.Username, "System")
            Dim logSql = "INSERT INTO ActivityLog ([Username],[ Activity], [ActivityDate]) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", currentUser, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", $"Employee Management: {activity}", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date)
            }
            DatabaseHelper.ExecuteNonQuery(logSql, logParams)
        Catch
            ' Silent fail for logging
        End Try
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        UpdatePasswordStrengthIndicator()
    End Sub

    Private Sub UpdatePasswordStrengthIndicator()
        If String.IsNullOrEmpty(txtPassword.Text) Then
            lblPasswordStrength.Text = "Leave empty to keep current password"
            lblPasswordStrength.ForeColor = Color.Gray
            Return
        End If

        If ValidationHelper.IsStrongPassword(txtPassword.Text) Then
            lblPasswordStrength.Text = "Strong password ✓"
            lblPasswordStrength.ForeColor = Color.Green
        Else
            Dim feedback = ValidationHelper.GetPasswordStrengthFeedback(txtPassword.Text)
            lblPasswordStrength.Text = feedback
            lblPasswordStrength.ForeColor = Color.OrangeRed
        End If
    End Sub


End Class