Imports System.Data.OleDb

Public Class frmServiceManagement

    Private Sub frmServiceManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize database connection
            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Check if user is logged in and has appropriate permissions
            If Not SessionManager.IsLoggedIn() Then
                MessageBox.Show("Please log in to manage services.", "Authentication Required",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            ' Setup form
            ConfigureDataGridView()
            LoadServices()
            InitializeForm()

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitializeForm()
        ' Set default values
        txtDuration.Text = "60" ' Default 60 minutes
        chkActive.Checked = True
        lblStatus.Text = "Ready to manage services"

        ' Set form title with user info
        If SessionManager.CurrentSession IsNot Nothing Then
            Me.Text = $"Service Management - {SessionManager.CurrentSession.DisplayName}"
        End If
    End Sub

    Private Sub ConfigureDataGridView()
        dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvServices.MultiSelect = False
        dgvServices.ReadOnly = True
        dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvServices.AllowUserToAddRows = False
        dgvServices.AllowUserToDeleteRows = False
    End Sub

    ' Load all services with optional search
    Private Sub LoadServices(Optional searchTerm As String = "")
        Try
            Dim sql As String = "SELECT ServiceID, ServiceName, Description, Price, Duration, Active, DateCreated " &
                               "FROM Services WHERE 1=1"

            Dim parameters As New List(Of OleDbParameter)

            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                sql &= " AND (ServiceName LIKE @search OR Description LIKE @search)"
                parameters.Add(DatabaseHelper.CreateParam("@search", "%" & searchTerm & "%", OleDbType.VarChar))
            End If

            ' Only show active services by default, unless "Show All" is checked
            If chkShowActiveOnly.Checked Then
                sql &= " AND Active = True"
            End If

            sql &= " ORDER BY ServiceName"

            Dim dt = DatabaseHelper.GetDataTable(sql, parameters)
            dgvServices.DataSource = dt

            ' Format the DataGridView
            FormatServicesGrid()

            lblStatus.Text = $"Found {dt.Rows.Count} service(s)"

        Catch ex As Exception
            MessageBox.Show($"Error loading services: {ex.Message}", "Database Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatServicesGrid()
        If dgvServices.Columns.Count > 0 Then
            ' Format price column
            If dgvServices.Columns.Contains("Price") Then
                dgvServices.Columns("Price").DefaultCellStyle.Format = "R #,##0.00"
            End If

            ' Format duration column
            If dgvServices.Columns.Contains("Duration") Then
                dgvServices.Columns("Duration").DefaultCellStyle.Format = "0 'mins'"
            End If

            ' Format date column
            If dgvServices.Columns.Contains("DateCreated") Then
                dgvServices.Columns("DateCreated").DefaultCellStyle.Format = "dd MMM yyyy"
            End If

            ' Color code active status
            For Each row As DataGridViewRow In dgvServices.Rows
                If row.Cells("Active").Value IsNot Nothing Then
                    Dim isActive = Convert.ToBoolean(row.Cells("Active").Value)
                    If Not isActive Then
                        row.DefaultCellStyle.BackColor = Color.LightGray
                        row.DefaultCellStyle.ForeColor = Color.DarkGray
                    End If
                End If
            Next

            ' Hide ID column
            If dgvServices.Columns.Contains("ServiceID") Then
                dgvServices.Columns("ServiceID").Visible = False
            End If
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Exit Sub

        ' Check for duplicate service name
        If CheckServiceNameExists(txtServiceName.Text.Trim()) Then
            MessageBox.Show("Service name already exists. Please choose a different name.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServiceName.Focus()
            Return
        End If

        AddNewService()
    End Sub

    Private Function CheckServiceNameExists(serviceName As String, Optional excludeServiceId As Integer = 0) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM Services WHERE ServiceName = @ServiceName"
        If excludeServiceId > 0 Then
            sql &= " AND ServiceID <> @ServiceID"
        End If

        Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@ServiceName", serviceName, OleDbType.VarChar)
        }

        If excludeServiceId > 0 Then
            parameters.Add(DatabaseHelper.CreateParam("@ServiceID", excludeServiceId, OleDbType.Integer))
        End If

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(sql, parameters, 0)
        Return count > 0
    End Function

    Private Sub AddNewService()
        Try
            Dim serviceName As String = txtServiceName.Text.Trim()
            Dim description As String = If(String.IsNullOrWhiteSpace(txtDescription.Text), DBNull.Value, txtDescription.Text.Trim())
            Dim price As Decimal = Decimal.Parse(txtPrice.Text.Trim())
            Dim duration As Integer = Integer.Parse(txtDuration.Text.Trim())
            Dim isActive As Boolean = chkActive.Checked

            Dim sql As String = "INSERT INTO Services ([ServiceName], [Description], [Price], [Duration], [Active], [DateCreated]) " &
                               "VALUES (@ServiceName, @Description, @Price, @Duration, @Active, @DateCreated)"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@ServiceName", serviceName, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Description", description, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Price", price, OleDbType.Decimal),
                DatabaseHelper.CreateParam("@Duration", duration, OleDbType.Integer),
                DatabaseHelper.CreateParam("@Active", isActive, OleDbType.Boolean),
                DatabaseHelper.CreateParam("@DateCreated", DateTime.Now, OleDbType.Date)
            }

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogServiceActivity($"Added service: {serviceName} - Price: {FormatAmount(price)}")
                MessageBox.Show("Service added successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadServices()
                ClearForm()
            Else
                MessageBox.Show("Failed to add service. Please try again.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error adding service: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvServices.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a service to update.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateInputs() Then Exit Sub

        Dim serviceID As Integer = Convert.ToInt32(dgvServices.CurrentRow.Cells("ServiceID").Value)
        Dim originalServiceName = dgvServices.CurrentRow.Cells("ServiceName").Value.ToString()

        ' Check for duplicate service name (excluding current service)
        If CheckServiceNameExists(txtServiceName.Text.Trim(), serviceID) Then
            MessageBox.Show("Service name already exists. Please choose a different name.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServiceName.Focus()
            Return
        End If

        UpdateService(serviceID, originalServiceName)
    End Sub

    Private Sub UpdateService(serviceID As Integer, originalServiceName As String)
        Try
            Dim serviceName As String = txtServiceName.Text.Trim()
            Dim description As String = If(String.IsNullOrWhiteSpace(txtDescription.Text), DBNull.Value, txtDescription.Text.Trim())
            Dim price As Decimal = Decimal.Parse(txtPrice.Text.Trim())
            Dim duration As Integer = Integer.Parse(txtDuration.Text.Trim())
            Dim isActive As Boolean = chkActive.Checked

            Dim sql As String = "UPDATE Services SET " &
                               "ServiceName = @ServiceName, Description = @Description, " &
                               "Price = @Price, Duration = @Duration, Active = @Active, " &
                               "LastUpdated = @LastUpdated " &
                               "WHERE ServiceID = @ServiceID"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@ServiceName", serviceName, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Description", description, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Price", price, OleDbType.Decimal),
                DatabaseHelper.CreateParam("@Duration", duration, OleDbType.Integer),
                DatabaseHelper.CreateParam("@Active", isActive, OleDbType.Boolean),
                DatabaseHelper.CreateParam("@LastUpdated", DateTime.Now, OleDbType.Date),
                DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer)
            }

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogServiceActivity($"Updated service: {originalServiceName} -> {serviceName} - Price: {FormatAmount(price)}")
                MessageBox.Show("Service updated successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadServices()
                ClearForm()
            Else
                MessageBox.Show("Failed to update service. Please try again.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error updating service: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvServices.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a service to delete.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim serviceID As Integer = Convert.ToInt32(dgvServices.CurrentRow.Cells("ServiceID").Value)
        Dim serviceName = dgvServices.CurrentRow.Cells("ServiceName").Value.ToString()
        Dim price = SafeToDecimal(dgvServices.CurrentRow.Cells("Price").Value)

        ' Check if service is used in any appointments
        If IsServiceUsedInAppointments(serviceID) Then
            MessageBox.Show("Cannot delete this service because it is used in existing appointments. " &
                          "You can deactivate it instead by unchecking the 'Active' box and updating.",
                          "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim message = $"Are you sure you want to delete this service?" & vbCrLf & vbCrLf &
                     $"Service: {serviceName}" & vbCrLf &
                     $"Price: {FormatAmount(price)}" & vbCrLf & vbCrLf &
                     "This action cannot be undone."

        If MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            DeleteService(serviceID, serviceName)
        End If
    End Sub

    Private Function IsServiceUsedInAppointments(serviceID As Integer) As Boolean
        Dim sql = "SELECT COUNT(*) FROM Appointments WHERE ServiceID = @ServiceID AND Status <> 'Cancelled'"
        Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer)
        }

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(sql, parameters, 0)
        Return count > 0
    End Function

    Private Sub DeleteService(serviceID As Integer, serviceName As String)
        Try
            Dim sql As String = "DELETE FROM Services WHERE ServiceID = @ServiceID"
            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer)
            }

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogServiceActivity($"Deleted service: {serviceName}")
                MessageBox.Show("Service deleted successfully.", "Deleted",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadServices()
                ClearForm()
            Else
                MessageBox.Show("Failed to delete service. Please try again.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error deleting service: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        txtServiceName.Clear()
        txtDescription.Clear()
        txtPrice.Clear()
        txtDuration.Text = "60"
        chkActive.Checked = True
        dgvServices.ClearSelection()
        lblStatus.Text = "Form cleared - ready for new service"
        txtServiceName.Focus()
    End Sub

    Private Function ValidateInputs() As Boolean
        ' Service Name validation
        If Not ValidationHelper.IsRequired(txtServiceName.Text, 2) Then
            MessageBox.Show("Service name is required and must be at least 2 characters long.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServiceName.Focus()
            Return False
        End If

        ' Price validation
        Dim price As Decimal
        If Not Decimal.TryParse(txtPrice.Text.Trim(), price) OrElse price <= 0 Then
            MessageBox.Show("Please enter a valid price greater than 0.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPrice.Focus()
            Return False
        End If

        If price > 10000 Then
            MessageBox.Show("Price cannot exceed R 10,000.00",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPrice.Focus()
            Return False
        End If

        ' Duration validation
        Dim duration As Integer
        If Not Integer.TryParse(txtDuration.Text.Trim(), duration) OrElse duration <= 0 Then
            MessageBox.Show("Please enter a valid duration in minutes (greater than 0).",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDuration.Focus()
            Return False
        End If

        If duration > 480 Then ' 8 hours max
            MessageBox.Show("Duration cannot exceed 480 minutes (8 hours).",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDuration.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub dgvServices_SelectionChanged(sender As Object, e As EventArgs) Handles dgvServices.SelectionChanged
        If dgvServices.CurrentRow IsNot Nothing AndAlso dgvServices.CurrentRow.Index >= 0 Then
            LoadSelectedService()
        Else
            ClearForm()
        End If
    End Sub

    Private Sub LoadSelectedService()
        Try
            Dim row = dgvServices.CurrentRow

            txtServiceName.Text = SafeToString(row.Cells("ServiceName").Value)
            txtDescription.Text = SafeToString(row.Cells("Description").Value)
            txtPrice.Text = SafeToDecimal(row.Cells("Price").Value).ToString("F2")
            txtDuration.Text = SafeToString(row.Cells("Duration").Value)

            If row.Cells("Active").Value IsNot Nothing AndAlso Not Convert.IsDBNull(row.Cells("Active").Value) Then
                chkActive.Checked = Convert.ToBoolean(row.Cells("Active").Value)
            Else
                chkActive.Checked = True
            End If

            lblStatus.Text = $"Editing service: {row.Cells("ServiceName").Value}"

        Catch ex As Exception
            MessageBox.Show($"Error loading service details: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadServices(txtSearch.Text.Trim())
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub chkShowActiveOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowActiveOnly.CheckedChanged
        LoadServices(txtSearch.Text.Trim())
    End Sub

    ' Helper methods
    Private Function SafeToString(value As Object) As String
        Return If(value Is Nothing OrElse Convert.IsDBNull(value), String.Empty, value.ToString())
    End Function

    Private Function SafeToDecimal(value As Object) As Decimal
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return 0D
        Dim result As Decimal
        Return If(Decimal.TryParse(value.ToString(), result), result, 0D)
    End Function

    Private Function FormatAmount(amount As Decimal) As String
        Return String.Format("R {0:#,##0.00}", amount)
    End Function

    Private Sub LogServiceActivity(activity As String)
        Try
            Dim currentUser = If(SessionManager.CurrentSession IsNot Nothing,
                               SessionManager.CurrentSession.Username, "System")

            Dim logSql = "INSERT INTO ActivityLog (Username, Activity, ActivityDate) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", currentUser, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", $"Service Management: {activity}", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date)
            }

            DatabaseHelper.ExecuteNonQuery(logSql, logParams)

        Catch
            ' Silent fail for logging
        End Try
    End Sub

    ' Input validation for numeric fields
    Private Sub txtPrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrice.KeyPress
        ' Allow numbers, decimal point, and control characters
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

        ' Allow only one decimal point
        If e.KeyChar = "." AndAlso txtPrice.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtDuration_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDuration.KeyPress
        ' Allow only numbers and control characters
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Auto-format price on leave
    Private Sub txtPrice_Leave(sender As Object, e As EventArgs) Handles txtPrice.Leave
        If Not String.IsNullOrWhiteSpace(txtPrice.Text) Then
            Dim price As Decimal
            If Decimal.TryParse(txtPrice.Text, price) Then
                txtPrice.Text = price.ToString("F2")
            End If
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadServices()
        ClearForm()
        MessageBox.Show("Services list refreshed.", "Refresh",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class